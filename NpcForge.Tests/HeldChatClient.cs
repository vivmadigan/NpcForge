using System.Threading.Channels;
using Microsoft.Extensions.AI;

namespace NpcForge.Tests;

// A model whose calls wait, once a test says so, until the test lets each go. A test reads what the API
// has said while a call is still out, with no timer to race.
internal sealed class HeldChatClient(IChatClient inner) : DelegatingChatClient(inner)
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(10);

    private readonly Channel<HeldCall> _calls = Channel.CreateUnbounded<HeldCall>();
    private readonly List<HeldCall> _held = [];

    public bool Holding { get; set; }

    // A vendor's client may carry on after its token is cancelled.
    public bool IgnoresItsToken { get; init; }

    // The next call that was held, once it has arrived.
    public Task<HeldCall> NextAsync() => _calls.Reader.ReadAsync().AsTask().WaitAsync(Limit);

    // Holds nothing more, and lets every call go.
    public void LetGo()
    {
        Holding = false;
        lock (_held)
            _held.ForEach(call => call.Release());
    }

    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        if (Holding)
        {
            var call = new HeldCall(!NamerStandIn.IsNamer(messages), cancellationToken);
            lock (_held)
                _held.Add(call);
            _calls.Writer.TryWrite(call);
            await call.Released.WaitAsync(IgnoresItsToken ? CancellationToken.None : cancellationToken);
        }

        return await base.GetResponseAsync(messages, options, cancellationToken);
    }

    internal sealed class HeldCall(bool isTheWriters, CancellationToken ct)
    {
        private readonly TaskCompletionSource _released = new(TaskCreationOptions.RunContinuationsAsynchronously);

        // A roll calls only the namer and the writer.
        public bool IsTheWriters => isTheWriters;
        public Task Released => _released.Task;

        public void Release() => _released.TrySetResult();
        public void Fail(Exception fault) => _released.TrySetException(fault);

        public async Task<bool> WasCancelledAsync()
        {
            try
            {
                await Task.Delay(Limit, ct);
                return false;
            }
            catch (OperationCanceledException)
            {
                return true;
            }
        }
    }
}

using Microsoft.AspNetCore.Http.HttpResults;        // ProblemHttpResult
using Microsoft.AspNetCore.WebUtilities;            // ReasonPhrases

namespace NpcForge.Api;

// Faults are ASP.NET Core's problem details, and the page reads one error type for every one of them
// (ADR-019, decision 4). The routes and the forge answer through here, so a fault has one shape, whether
// it is an answer's status or a stream's `failed` event (ADR-021, decision 8).
internal static class Problems
{
    public static ProblemHttpResult Of(int status, string title, string? detail = null) =>
        TypedResults.Problem(title: title, detail: detail, statusCode: status);

    // A bug, once a stream has begun. It says what the host's own bare 500 says and never the exception's
    // message, so the page shows the same words for both.
    public static ProblemHttpResult Unexpected() =>
        Of(StatusCodes.Status500InternalServerError, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500InternalServerError));

    // A save file that will not parse is the store's InvalidDataException, and it is the only store fault
    // caught: anything else is a bug, and the host answers it as one.
    public static IResult Unreadable(InvalidDataException fault) =>
        Of(StatusCodes.Status500InternalServerError, "The saves file could not be read", fault.Message);
}

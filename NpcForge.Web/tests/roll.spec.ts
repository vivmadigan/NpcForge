import { expect, test } from './fixture';
import { ApiError, rollAndWrite, type RunResult, type RunStep } from '../src/api';

// ADR-021 decision 8: a roll's answer is a stream of events, and rollAndWrite is the one place that
// reads it. These tests call it in Node with fetch stubbed, so each can choose how the bytes arrive and
// what comes back.
const realFetch = globalThis.fetch;
test.afterEach(() => {
  globalThis.fetch = realFetch;
});

const event = (type: string, data: object) => `event: ${type}\ndata: ${JSON.stringify(data)}\n\n`;
const step = (name: RunStep) => event('step', { step: name });
// Letters of two, three and four bytes, so a cut can fall inside one.
const written: RunResult = { kind: 'written', draft: 'd1', name: 'Ærwen Vale', sheet: '# Ærwen\n\n“Aye” 🙂\n' };
const whole = step('rolling') + step('naming') + step('writing') + event('result', written);

// The API's stream in pieces of `size` bytes, then its end, or a dropped connection.
function answerWith(text: string, { size = 10_000, drops = false } = {}) {
  let bytes = new TextEncoder().encode(text);
  const body = new ReadableStream<Uint8Array>({
    pull(controller) {
      if (bytes.length > 0) {
        controller.enqueue(bytes.slice(0, size));
        bytes = bytes.slice(size);
      } else if (drops) controller.error(new TypeError('network error'));
      else controller.close();
    },
  });
  globalThis.fetch = async () => new Response(body, { headers: { 'Content-Type': 'text/event-stream' } });
}

async function faultOf(roll: Promise<RunResult>): Promise<{ status: number; message: string }> {
  const fault = await roll.then(
    () => null,
    (thrown: unknown) => thrown,
  );
  expect(fault).toBeInstanceOf(ApiError);
  const { status, message } = fault as ApiError;
  return { status, message };
}

for (const size of [1, 7, 10_000]) {
  test(`the steps come in order and then the result, ${size} bytes at a time`, async () => {
    answerWith(whole, { size });
    const heard: RunStep[] = [];
    expect(await rollAndWrite('i1', (name) => heard.push(name))).toEqual(written);
    expect(heard).toEqual(['rolling', 'naming', 'writing']);
  });
}

// One problem, once as the answer's status and once as an event after the first step. The page shows
// the same failure for both. The 500 is a bug, and the host answers one with no body at all.
for (const { status, title, detail } of [
  { status: 422, title: 'The dice refused the roll', detail: 'tone grumpy is not one of its values.' },
  { status: 500, title: 'Internal Server Error', detail: undefined },
]) {
  test(`a ${status} is the same fault as a failed event and as the answer's status`, async () => {
    globalThis.fetch = async () =>
      new Response(detail && JSON.stringify({ title, status, detail }), { status, statusText: title });
    const asStatus = await faultOf(rollAndWrite('i1', () => {}));
    expect(asStatus).toEqual({ status, message: detail ?? '500 Internal Server Error' });

    answerWith(step('rolling') + event('failed', { title, status, detail }));
    expect(await faultOf(rollAndWrite('i1', () => {}))).toEqual(asStatus);
  });
}

for (const [what, text, drops] of [
  ['ends with no result', step('rolling') + step('naming'), false],
  ['ends inside its result', whole.slice(0, -10), false],
  ['drops', step('rolling'), true],
] as const) {
  test(`a stream that ${what} is no answer from the API`, async () => {
    answerWith(text, { drops });
    expect(await faultOf(rollAndWrite('i1', () => {}))).toEqual({ status: 0, message: 'The API did not answer.' });
  });
}

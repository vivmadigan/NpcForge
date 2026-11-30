// ADR-017 decision 3: the one place a page gets data. Every function here calls one route of
// NpcForge.Api through the dev server's /api proxy (vite.config.ts), and returns the API's answer
// alone (ADR-019, decisions 3 and 8). Outcomes are returned; every fault, or no answer at all, throws
// the one ApiError, which each page shows in its failure state (decision 4). A visitor the API shuts out
// gets the door in place of the page (ADR-021 decision 3). No page imports the made-up data, which only
// the named states hold.

// A page passes an id back and never reads it.
export type InterviewId = string;
export type DraftId = string;

// The spending cap, at any model call. Nothing was saved.
export type Stopped = { kind: 'stopped'; reason: string };

// The brief's field names, in the order the roll lists them (ADR-018 decision 1). One list, and the
// type comes from it, so a .NET test can read the names as text and hold them equal to the roll's own
// (ADR-019 decision 8). Keep the list a plain array of quoted names.
export const briefFields = [
  'setting', 'playersWant', 'occupation', 'difficulty', 'characterWants', 'obstacle',
  'attitude', 'mannerism', 'weakness', 'willNotDiscuss', 'wrongAbout', 'tone', 'race',
  'nameLetter', 'nameSyllables', 'familyLetter', 'gender', 'age', 'look',
] as const;
export type BriefField = (typeof briefFields)[number];

// One field the scene settled, in the roll's order, with the value the brief will hold. null is
// "not given" (ADR-010 decision 2). A field the dice will pick has no entry. The page writes the
// sentences from these (src/sentences.ts), so no label, quote or rolled field crosses.
export type ConfirmEntry = { field: BriefField; value: string | null };

export type InterviewStep =
  | { kind: 'question'; interview: InterviewId; field: string; question: string } // a place or role is missing
  | { kind: 'confirm'; interview: InterviewId; entries: ConfirmEntry[] }
  | Stopped;

// The steps of a roll, in the order they happen, as the API names them on the wire (ADR-021 decision
// 8). One list, and the type comes from it.
export const runSteps = ['rolling', 'naming', 'writing'] as const;
export type RunStep = (typeof runSteps)[number];

// No page shows the brief, so it does not cross the seam (ADR-018 decision 9).
export type RunResult =
  | { kind: 'written'; draft: DraftId; name: string; sheet: string }
  | { kind: 'no-name'; reason: string } // no name followed the dice
  | Stopped;

// The name arrives joined, or null for an old save. The rule for joining it stays in the core.
export type ListedCharacter = {
  number: number;
  name: string | null;
  occupation: string | null;
  setting: string | null;
};
export type SavedCharacter = {
  number: number;
  name: string | null;
  sheet: string;
};

// Every fault from the API, as one type that carries the problem's detail (ADR-019 decision 4). Each
// page shows it in its failure state. A 404 for a save is not a fault the saved page shows, so
// `loadSave` reads it as "none". `status` is 0 when no answer came at all.
export class ApiError extends Error {
  constructor(
    readonly status: number,
    detail: string,
  ) {
    super(detail);
  }
}

// Why the API answers a visitor nothing (ADR-021 decision 3): nobody is signed in, or the person who is
// signed in is not on the invite list. `reason` is the API's own line, which names their address.
export type ShutOut = { kind: 'signed-out' } | { kind: 'not-invited'; reason: string };

// One listener, main.tsx, which shows the door in place of whatever page is open.
let tellShutOut: (why: ShutOut) => void = () => {};
export function onShutOut(tell: (why: ShutOut) => void): void {
  tellShutOut = tell;
}

// The API's faults are problem details, and the answer of anything in front of it, such as the dev
// server's proxy when nothing listens behind it, may have no JSON body at all. A roll's fault may also
// arrive as an event, and goes through here too, so the page shows the same words for both (ADR-021
// decision 8).
function faultOf(status: number, reason: string, problem: { detail?: unknown } | null): ApiError {
  return new ApiError(status, typeof problem?.detail === 'string' ? problem.detail : `${status} ${reason}`);
}

const noAnswer = () => new ApiError(0, 'The API did not answer.');

// fetch rejects only when no answer came, such as a dropped connection, and its error names no
// status. It becomes the same ApiError, so a page catches one type (ADR-019 decision 4, its last row).
async function request(path: string, init?: RequestInit): Promise<Response> {
  let response: Response;
  try {
    response = await fetch(path, init);
  } catch {
    throw noAnswer();
  }
  if (!response.ok) {
    const fault = faultOf(response.status, response.statusText, await response.json().catch(() => null));
    // The one place that reads these two, so any call from any page leads to the door and no page knows of
    // it. The call still throws, as it does for any fault, so a page has one way for a call to end badly.
    if (fault.status === 401) tellShutOut({ kind: 'signed-out' });
    if (fault.status === 403) tellShutOut({ kind: 'not-invited', reason: fault.message });
    throw fault;
  }
  return response;
}

async function call<Body>(path: string, init?: RequestInit): Promise<Body> {
  return (await request(path, init)).json();
}

// A request that sends a body sends it as JSON, which is what the API's minimal routes read.
const sending = (method: 'POST' | 'PUT', body?: object): RequestInit => ({
  method,
  headers: body === undefined ? undefined : { 'Content-Type': 'application/json' },
  body: body === undefined ? undefined : JSON.stringify(body),
});

// An id goes into a path, so it is escaped there, though the API makes them of letters and digits.
const at = (id: string) => encodeURIComponent(id);

// The scene in one go. Returns the next question, the confirmation, or the cap.
export async function startInterview(scene: string): Promise<InterviewStep> {
  return call('/api/interviews', sending('POST', { scene }));
}

// One answer to the last question (ADR-014: one answer in, the next step out).
export async function answer(interview: InterviewId, text: string): Promise<InterviewStep> {
  return call(`/api/interviews/${at(interview)}/answers`, sending('POST', { text }));
}

// One event of a roll's answer, as the API writes it: an `event:` line, then a `data:` line of JSON.
type RollEvent =
  | { event: 'step'; data: { step: RunStep } }
  | { event: 'result'; data: RunResult }
  | { event: 'failed'; data: { status: number; title: string; detail?: string } };

function eventOf(block: string): RollEvent {
  const [event, data] = block.split('\n');
  return { event: event.slice('event: '.length), data: JSON.parse(data.slice('data: '.length)) } as RollEvent;
}

// The yes, and "again": new dice for the same scene and answers, a name, a sheet. Saves nothing. The
// answer is a stream, and `onStep` hears each step as it begins (ADR-021 decision 8). It is read with a
// reader, because Safari cannot loop over a stream.
export async function rollAndWrite(interview: InterviewId, onStep: (step: RunStep) => void): Promise<RunResult> {
  const response = await request(`/api/interviews/${at(interview)}/characters`, sending('POST'));
  const reader = response.body!.pipeThrough(new TextDecoderStream()).getReader();
  let unread = '';
  for (;;) {
    // A read that fails and a stream that ends with no result are both no answer.
    const read = await reader.read().catch(() => null);
    if (read === null || read.done) throw noAnswer();

    // Bytes arrive cut anywhere. A blank line ends an event, and what follows the last one waits.
    const blocks = (unread + read.value).split('\n\n');
    unread = blocks.pop()!;
    for (const block of blocks) {
      const { event, data } = eventOf(block);
      if (event === 'result') return data;
      if (event === 'failed') throw faultOf(data.status, data.title, data);
      onStep(data.step);
    }
  }
}

// Keeps a written character and returns its number. A second save of one draft returns the first
// save's number and saves nothing more (ADR-019 decision 3).
export async function save(draft: DraftId): Promise<number> {
  const { number } = await call<{ number: number }>(`/api/drafts/${at(draft)}/save`, sending('PUT'));
  return number;
}

// Every save in number order. Never the text.
export async function listSaves(): Promise<ListedCharacter[]> {
  return call('/api/saves');
}

// The save under this number, or null when the API holds none.
export async function loadSave(number: number): Promise<SavedCharacter | null> {
  try {
    return await call<SavedCharacter>(`/api/saves/${number}`);
  } catch (fault) {
    if (fault instanceof ApiError && fault.status === 404) return null;
    throw fault;
  }
}

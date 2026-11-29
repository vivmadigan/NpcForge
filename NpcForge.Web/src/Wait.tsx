import { useEffect, useRef } from 'react';
import { runSteps, type RunStep } from './api';
import { Flame } from './Flame';
import type { Waiting } from './ForgePage';

// The sketch's words for the two waits (docs/design/cavern-sketch.html). A roll's steps took the place
// of its longer line.
const words = {
  reading: { title: 'READING YOUR SCENE', line: 'Working out what your scene already says.' },
  writing: { title: 'AT THE FORGE', line: 'This takes a little while.' },
};

const stepWords: Record<RunStep, string> = {
  rolling: 'Rolling the dice',
  naming: 'Finding a name',
  writing: 'Writing the character',
};

// The wait: a black screen over the whole window, a flame, a title in the pixel face, a roll's steps
// and one dim line. It is on screen exactly as long as the page is in a wait state, which is as long as
// the seam takes (ADR-018 decision 8). A state opened by name has no step to fade out from and shows
// black at once. The text sits on the screen's own flat black, so the contrast check can judge it
// (lesson 019).
export function Wait({ waiting }: { waiting: Waiting }) {
  const { title, line } = words[waiting.kind];
  // The button that started the wait is inert under it, so focus moves here and a keyboard or
  // screen reader is on the wait, not on nothing.
  const wait = useRef<HTMLDivElement>(null);
  useEffect(() => wait.current?.focus({ preventScroll: true }), []);
  return (
    <div className={waiting.from ? 'wait wait-fade' : 'wait'} role="status" tabIndex={-1} ref={wait}>
      <Flame />
      <h1 className="wait-title">{title}</h1>
      {waiting.kind === 'writing' && <Steps now={waiting.step} />}
      <p>{line}</p>
    </div>
  );
}

// The steps of a roll, marked by what the API has said and nothing else (ADR-021 decision 8): until its
// first event there is no `now`, and none is marked. The mark is a shape as well as a colour. A screen
// reader is told by a word, because a changed attribute alone is not announced.
function Steps({ now }: { now: RunStep | null }) {
  const at = now === null ? -1 : runSteps.indexOf(now);
  return (
    <ol className="steps">
      {runSteps.map((step, i) => {
        const mark = i < at ? 'done' : i === at ? 'now' : null;
        return (
          <li key={step} className={mark ? `step-${mark}` : undefined} aria-current={mark === 'now' ? 'step' : undefined}>
            {stepWords[step]}
            {mark && <span className="unseen">, {mark}</span>}
          </li>
        );
      })}
    </ol>
  );
}

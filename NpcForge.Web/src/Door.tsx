import { useEffect, useRef, type ReactElement } from 'react';
import type { ShutOut } from './api';
import { Frame, SignOut } from './Frame';

// The page in place of any other, for a visitor the API shuts out (ADR-021 decision 3). Both ways out of it
// load a page anew, so it has nothing to clear.
export function Door({ why }: { why: ShutOut }) {
  // The page it took the place of is gone, and the focus with it, so the focus moves here, as it moves to
  // each step of the forge page.
  const step = useRef<HTMLDivElement>(null);
  useEffect(() => step.current?.focus(), []);
  return (
    <Frame saved={null} door>
      <div className="step" ref={step} tabIndex={-1}>
        <div className="panel">{draw(why)}</div>
      </div>
    </Frame>
  );
}

// The return type has no `undefined` in it, so a reason with no case here fails tsc.
function draw(why: ShutOut): ReactElement {
  switch (why.kind) {
    case 'signed-out':
      return (
        <>
          <h1 className="page-title">NOT SIGNED IN</h1>
          <p>Each person here has a shelf of their own. Sign in to make characters and to read the ones you saved.</p>
          <div className="actions">
            {/* A link the browser follows, because the sign-in is a page of the API's and not one of these. */}
            <a className="button button-main" href="/api/sign-in">
              SIGN IN
            </a>
          </div>
        </>
      );
    case 'not-invited':
      return (
        <>
          <h1 className="page-title">NOT INVITED</h1>
          <p className="notice">{why.reason}</p>
          <p>Ask the person who runs this site to add it, or sign out and sign in with another address.</p>
          <SignOut main />
        </>
      );
  }
}

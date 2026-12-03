import { expect, test as base } from '@playwright/test';

// Every spec takes `test` and `expect` from here and never from '@playwright/test' (tests/checkSpecImports.mjs
// holds that). A page that throws, or leaves a promise rejected with no handler, does not fail a test
// on its own: the page carries on and the checks that follow can all pass. In epic 14 a test passed with
// the header's fault handler deleted while the page was reporting the rejection, and only a reviewer
// read it. So the page's `pageerror` events are collected for every test that uses `page`, and the
// test fails when it ends with any. A check kept in one spec alone leaves every other spec open to the
// same miss.
//
// A test that makes the page throw on purpose says so with `test.use({ allowPageErrors: true })`, at
// the top of its file or inside the `describe` that holds it. None does today.
//
// The API answers nobody who is not signed in (ADR-021 decision 3), so each test's page starts signed in as
// `local`, whose saves seedSaves.mjs puts in. A test of somebody else says who with
// `test.use({ signedInAs: 'friend' })`, and of nobody with null. Each test has a browser context of its
// own, so nothing it does to its cookie reaches another test.
export const test = base.extend<{ allowPageErrors: boolean; signedInAs: string | null }>({
  allowPageErrors: [false, { option: true }],
  signedInAs: ['local', { option: true }],

  // `page` is overridden, not wrapped in an auto fixture, so a test that never opens a page (the
  // pure-function specs) never pays for one.
  page: async ({ page, allowPageErrors, signedInAs }, use) => {
    // The form's own post, through the dev server, so the cookie is the one a visitor gets. The redirect
    // is not followed, because a 302 is how the sign-in says yes: a blank name gets the form again as a 200.
    if (signedInAs !== null) {
      const answer = await page.request.post('/api/sign-in', { form: { name: signedInAs }, maxRedirects: 0 });
      if (answer.status() !== 302) {
        throw new Error(`Signing in as "${signedInAs}" answered ${answer.status()} and not 302: ${await answer.text()}`);
      }
    }

    const errors: Error[] = [];
    page.on('pageerror', (error) => errors.push(error));

    await use(page);

    // The browser reports an error a moment after it happens, so a test that ends on the action that
    // caused it would end first. One task turn lets the report arrive. A page the test closed, or one
    // that crashed, has nothing more to report.
    if (!page.isClosed()) {
      await page.evaluate(() => new Promise((resolve) => setTimeout(resolve))).catch(() => {});
    }

    if (errors.length > 0 && !allowPageErrors) {
      const lines = errors.map((error) => `  ${error.name}: ${error.message}`).join('\n');
      throw new Error(
        `The page raised ${errors.length} uncaught error${errors.length === 1 ? '' : 's'}:\n${lines}\n` +
          'A test that makes the page throw on purpose opts out with test.use({ allowPageErrors: true }).',
      );
    }
  },
});

export { expect };

import { expect, test } from './fixture';

// Back can bring a page back whole from the browser's memory, its back-forward cache. Playwright turns that
// off, and the small headless build it runs by default has none, so this spec runs the whole Chromium with it
// on. Launch options are a worker's, so it is a spec of its own.
test.use({ channel: 'chromium', launchOptions: { ignoreDefaultArgs: ['--disable-back-forward-cache'] } });

test('after a sign-out, Back shows the door and not the page of the person who left', async ({ page }) => {
  await page.goto('/saved');
  await expect(page.getByRole('heading', { name: 'SAVED CHARACTERS' })).toBeVisible();
  await page.evaluate(() => addEventListener('pageshow', (event) => Object.assign(window, { whole: event.persisted })));

  await page.getByRole('button', { name: 'SIGN OUT' }).click();
  await expect(page.getByRole('heading')).toHaveText(['NOT SIGNED IN']);

  // No load event comes with a page that is brought back, so nothing waits for one.
  await page.goBack({ waitUntil: 'commit' });
  await expect(page).toHaveURL(/\/saved$/);
  // The control: the page came back whole. One that loads anew shows the door whatever the page does.
  await expect.poll(() => page.evaluate(() => (window as unknown as { whole?: boolean }).whole)).toBe(true);
  await expect(page.getByRole('heading')).toHaveText(['NOT SIGNED IN']);
});

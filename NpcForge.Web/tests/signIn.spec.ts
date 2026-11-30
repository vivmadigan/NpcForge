import type { Page } from '@playwright/test';
import { expect, test } from './fixture';
import { contrastFindings } from './contrast';
import { sceneBox, toConfirmation } from './forge';

// ADR-021 decision 3: the API answers only a person it has invited, and the pages show a door to anyone
// else. Tests run in parallel on one database, so a test of what a person saved looks for it by the number
// the page shows. `friend` saves nothing in any test, so that shelf is empty.
const scene = 'We want the name of a fence.';

const keepBar = (page: Page) => page.getByRole('region', { name: 'Keep, roll again or leave', exact: true });
const savedLink = (page: Page) => page.getByRole('navigation').getByRole('link', { name: /^SAVED CHARACTERS/ });
const rows = (page: Page) => page.getByRole('main').getByRole('link', { name: /^\d+ / });
const row = (page: Page, number: number) => page.getByRole('main').getByRole('link', { name: new RegExp(`^${number} `) });
const signOut = (page: Page) => page.getByRole('button', { name: 'SIGN OUT', exact: true });

// The page shows for a moment before the API's first 401, so only an answer shows that the visitor is in: the
// header's count.
const expectSignedIn = (page: Page) => expect(savedLink(page)).toHaveText(/^SAVED CHARACTERS \d+$/);

// The door is the whole page: its heading is the only one, the header leads nowhere, and there is nothing to
// press but the way in.
async function expectSignInDoor(page: Page) {
  await expect(page.getByRole('heading')).toHaveText(['NOT SIGNED IN']);
  await expect(page.getByRole('navigation')).toHaveCount(0);
  await expect(page.getByRole('button')).toHaveCount(0);
  await expect(page.getByRole('main').getByRole('link')).toHaveText(['SIGN IN']);
  expect(await contrastFindings(page)).toEqual([]);
}

// From the door, through the stand-in's own form, to the forge page.
async function signIn(page: Page, name: string) {
  await page.getByRole('link', { name: 'SIGN IN', exact: true }).click();
  await page.getByRole('textbox', { name: 'Name' }).fill(name);
  await page.getByRole('button', { name: 'SIGN IN' }).click();
  await expectSignedIn(page);
}

async function makeAndSave(page: Page): Promise<{ number: number; name: string }> {
  await toConfirmation(page, scene);
  await page.getByRole('button', { name: 'ROLL IT' }).click();
  await expect(page.getByRole('region', { name: 'Character sheet' })).toBeVisible();
  // The text itself: the heading's style shows it in capitals, and innerText reads it that way.
  const name = (await page.getByRole('heading', { level: 1 }).textContent())!;
  await keepBar(page).getByRole('button', { name: 'SAVE' }).click();
  const saved = await page.getByText(/^Saved as \d+\.$/).innerText();
  return { number: Number(saved.match(/\d+/)![0]), name };
}

async function expectListed(page: Page, { number, name }: { number: number; name: string }) {
  await savedLink(page).click();
  await expect(row(page, number)).toContainText(name);
}

test.describe('a visitor who is not signed in', () => {
  test.use({ signedInAs: null });

  // A state opened by name is no way round it.
  for (const path of ['/', '/saved', '/saved/3', '/?state=forge-written']) {
    test(`gets the door at ${path}`, async ({ page }) => {
      await page.goto(path);
      await expectSignInDoor(page);
    });
  }

  // The cavern draws in the frame after a resize, and the door can take the page's place before that frame,
  // which then has nothing to draw on. Left to chance it threw in 5 of 60 runs, so here it is made to happen:
  // the API's answer waits until a frame is asked for, and no frame runs until a cavern is taken away. The
  // shared fixture fails the test when a frame throws.
  test('gets the door in place of a page whose cavern is not drawn yet', async ({ page }) => {
    await page.addInitScript(() => {
      const frames = new Map<number, FrameRequestCallback>();
      let asked = 0;
      window.requestAnimationFrame = (frame) => {
        frames.set(++asked, frame);
        return asked;
      };
      window.cancelAnimationFrame = (frame) => frames.delete(frame);
      const holdsCavern = (node: Node) => node instanceof Element && node.querySelector('.cavern') !== null;
      new MutationObserver((changes) => {
        if (changes.some(({ removedNodes }) => [...removedNodes].some(holdsCavern))) frames.forEach((frame) => frame(0));
      }).observe(document, { childList: true, subtree: true });
      Object.assign(window, { framesAsked: () => asked });
    });
    const framesAsked = () => page.evaluate(() => (window as unknown as { framesAsked(): number }).framesAsked());
    await page.route('**/api/saves', async (route) => {
      await expect.poll(framesAsked).toBeGreaterThan(0);
      await route.continue();
    });

    await page.goto('/');
    await expect(page.getByRole('heading')).toHaveText(['NOT SIGNED IN']);
  });

  test('signs in, makes a character, saves it, signs out, signs in again and finds it', async ({ page }) => {
    await page.goto('/');
    await signIn(page, 'local');
    const character = await makeAndSave(page);

    await signOut(page).click();
    await expectSignInDoor(page);

    await signIn(page, 'local');
    await expectListed(page, character);
    await row(page, character.number).click();
    await expect(page).toHaveURL(new RegExp(`/saved/${character.number}$`));
    await expect(page.getByRole('heading', { level: 1 })).toHaveText(character.name);
  });
});

test('a second person sees none of the first one\'s characters, in the list or by number', async ({ page }) => {
  await page.goto('/');
  const character = await makeAndSave(page);
  await expectListed(page, character);

  await signOut(page).click();
  await signIn(page, 'friend');
  await savedLink(page).click();
  // Only a list that has loaded has this heading.
  await expect(page.getByRole('heading', { name: 'SAVED CHARACTERS' })).toBeVisible();
  expect(await rows(page).allInnerTexts()).toEqual([]);

  await page.goto(`/saved/${character.number}`);
  await expect(page.getByRole('main')).toHaveText(`No save numbered ${character.number}.BACK TO SAVED`);
});

test.describe('a stranger', () => {
  test.use({ signedInAs: 'stranger' });

  test('is told they are not invited, by their address, and signs out to the sign-in door', async ({ page }) => {
    await page.goto('/');
    await expect(page.getByRole('heading')).toHaveText(['NOT INVITED']);
    await expect(page.getByText('stranger@example.com is not on the invite list.')).toBeVisible();
    await expect(page.getByRole('navigation')).toHaveCount(0);
    await expect(page.getByRole('button')).toHaveText(['SIGN OUT']);
    expect(await contrastFindings(page)).toEqual([]);

    await signOut(page).click();
    await expectSignInDoor(page);
  });
});

// The count has come, so nothing but the call the click makes can bring the door.
test.describe('a cookie lost in the middle of a run', () => {
  test('shows the door when the scene is sent', async ({ page }) => {
    await page.goto('/');
    await expectSignedIn(page);
    await sceneBox(page).fill(scene);
    await page.context().clearCookies();
    await page.getByRole('button', { name: 'SEND THE SCENE' }).click();

    await expectSignInDoor(page);
    // The button is gone, so the focus is on the door and not on nothing.
    await expect(page.locator('.step')).toBeFocused();
  });

  test('shows the door in place of a roll', async ({ page }) => {
    await page.goto('/');
    await expectSignedIn(page);
    await toConfirmation(page, scene);
    await page.context().clearCookies();
    await page.getByRole('button', { name: 'ROLL IT' }).click();

    await expectSignInDoor(page);
  });
});

import { readFileSync } from 'node:fs';
import type { Page } from '@playwright/test';
import { expect, test } from './fixture';
import { bakeryCharacter, bakeryScene, marketScene } from '../src/madeUp/bakery';
import { namedStates } from '../src/madeUp/states';
import { contrastFindings } from './contrast';

// The run forge-written's character is copied from. A Windows checkout may hold it with CRLF line ends.
const runFile = readFileSync(
  new URL('../../docs/runs/raw/2026-11-08-01-epic4-bakery-roll-again.md', import.meta.url),
  'utf8',
).replace(/\r\n/g, '\n');

test('the made-up sheet is the bakery run file, byte for byte', () => {
  const { name, sheet } = bakeryCharacter;
  // The whole sheet: from the line after the writer's last `[loop] ... out` trace line to the line
  // before the console's keep question.
  const at = runFile.indexOf(` out\n${sheet}\nKeep this character?`);
  expect(at, `${name}'s sheet is in the run file, whole`).toBeGreaterThan(-1);
  // The last name the run accepted before this sheet is this character's name.
  const named = runFile.slice(runFile.lastIndexOf('[app] name ', at));
  expect(named.startsWith(`[app] name ${name} (`), `the run named this sheet's character ${name}`).toBe(true);
});

// Every step after the first keeps the GM's scene above it.
async function sceneShown(page: Page, scene: string) {
  await expect(page.getByRole('region', { name: 'Your scene' })).toContainText(scene);
}

// The wait for a roll: its title, its steps as a screen reader hears them, one line, and nothing to press.
async function stepsShown(page: Page, steps: string[]) {
  await expect(page.getByRole('heading', { name: 'AT THE FORGE' })).toBeVisible();
  await expect(page.getByRole('status').getByRole('listitem')).toHaveText(steps);
  await expect(page.getByText('This takes a little while.')).toBeVisible();
  await expect(page.getByRole('button')).toHaveCount(0);
}

// What a user sees when the state has opened, written from the requirement and not read back from
// the table. A state with no entry here still has to show something other than "No state named".
const seen: Record<string, (page: Page) => Promise<void>> = {
  'saved-empty': async (page) => {
    await expect(page.getByRole('link', { name: 'SAVED CHARACTERS 0' })).toBeVisible();
    await expect(page.getByText('Nothing saved yet.')).toBeVisible();
    await expect(page.getByRole('link', { name: 'FORGE A CHARACTER' })).toHaveAttribute('href', '/');
  },
  'saved-long': async (page) => {
    await expect(page.getByRole('list').getByRole('link')).toHaveCount(16);
  },
  'saved-open': async (page) => {
    await expect(page.getByRole('heading', { level: 1 })).toHaveText('Caladri Hollowbottle');
  },
  'saved-open-unnamed': async (page) => {
    await expect(page.getByRole('heading', { level: 1 })).toHaveText('(no name)');
    await expect(page.getByRole('region', { name: 'Character sheet' }).locator('blockquote').first()).toBeVisible();
  },
  'saved-missing': async (page) => {
    await expect(page.getByText('No save numbered 99.')).toBeVisible();
    // A page this short is exactly one window tall: the cave takes what the header leaves.
    expect(await page.evaluate(() => document.documentElement.scrollHeight <= window.innerHeight)).toBe(true);
  },
  'saved-failed': async (page) => {
    await expect(page.getByText('The saves could not be read: The API did not answer.')).toBeVisible();
    await expect(page.getByRole('link', { name: 'TRY AGAIN' })).toHaveAttribute('href', '/saved');
  },
  'forge-describe': async (page) => {
    await expect(page.getByRole('heading', { name: 'DESCRIBE YOUR SCENE' })).toBeVisible();
    await expect(page.getByRole('textbox', { name: 'DESCRIBE YOUR SCENE' })).toHaveValue('');
    await expect(page.getByRole('textbox', { name: 'DESCRIBE YOUR SCENE' })).toHaveAccessibleDescription(
      /^Where the players are/,
    );
    // The main button does nothing until the box has text.
    await expect(page.getByRole('button', { name: 'SEND THE SCENE' })).toBeDisabled();
    // The main button needs no scrolling to reach. The lava is below it.
    await expect(page.getByRole('button', { name: 'SEND THE SCENE' })).toBeInViewport({ ratio: 1 });
  },
  // A wait is the sketch's black screen: a title, one line and a flame. It has no header, no scene and
  // nothing to press.
  'forge-reading': async (page) => {
    await expect(page.getByRole('status')).toBeVisible();
    await expect(page.getByRole('heading', { name: 'READING YOUR SCENE' })).toBeVisible();
    await expect(page.getByText('Working out what your scene already says.')).toBeVisible();
    await expect(page.getByRole('button')).toHaveCount(0);
  },
  'forge-question': async (page) => {
    await sceneShown(page, 'someone is furious that the croissants keep vanishing');
    await expect(page.getByText('Your scene does not say this, and the dice cannot pick it:')).toBeVisible();
    await expect(page.getByRole('textbox', { name: 'occupation Who the character is, such as innkeeper or farmer' })).toBeVisible();
  },
  'forge-confirm': async (page) => {
    await sceneShown(page, bakeryScene);
    await expect(page.getByRole('region', { name: 'Who is being made' })).toContainText('The NPC we are building is');
    await expect(page.getByText('Shall I roll this character?')).toBeVisible();
    await expect(page.getByRole('button', { name: 'ROLL IT' })).toBeVisible();
    await expect(page.getByRole('button', { name: 'CHANGE THE SCENE' })).toBeVisible();
  },
  'forge-confirm-market': async (page) => {
    await sceneShown(page, marketScene);
    await expect(page.getByRole('region', { name: 'Who is being made' })).toContainText('spice seller');
    await expect(page.getByRole('button', { name: 'ROLL IT' })).toBeVisible();
    await expect(page.getByRole('button', { name: 'CHANGE THE SCENE' })).toBeVisible();
  },
  'forge-turned-down': async (page) => {
    await expect(page.getByText('Not rolled.')).toBeVisible();
    await expect(page.getByRole('textbox', { name: 'DESCRIBE YOUR SCENE' })).toHaveValue(bakeryScene);
  },
  'forge-rolling': (page) => stepsShown(page, ['Rolling the dice, now', 'Finding a name', 'Writing the character']),
  'forge-naming': (page) => stepsShown(page, ['Rolling the dice, done', 'Finding a name, now', 'Writing the character']),
  'forge-writing': (page) =>
    stepsShown(page, ['Rolling the dice, done', 'Finding a name, done', 'Writing the character, now']),
  'forge-written': async (page) => {
    await sceneShown(page, bakeryScene);
    await expect(page.getByRole('heading', { level: 1 })).toHaveText('AldoBun Sourdough');
    // Save, again and leave, once above the sheet and once below it, at either width.
    for (const region of ['Keep, roll again or leave', 'Keep, roll again or leave, below the sheet']) {
      const set = page.getByRole('region', { name: region, exact: true });
      for (const action of ['SAVE', 'ROLL AGAIN', 'LEAVE']) {
        await expect(set.getByRole('button', { name: action, exact: true })).toBeVisible();
      }
    }
    await expect(page.getByText('Roll again: new dice, same scene.')).toBeVisible();
  },
  'forge-no-name': async (page) => {
    await expect(page.getByText('Not written: no name followed the dice (K, 2, V)')).toBeVisible();
    await expect(page.getByText('Nothing was saved.')).toBeVisible();
    await expect(page.getByRole('button', { name: 'ROLL AGAIN' })).toBeVisible();
    await expect(page.getByRole('button', { name: 'CHANGE THE SCENE' })).toBeVisible();
  },
  'forge-cap': async (page) => {
    await expect(page.getByText(/^Stopped: Spending cap reached: .* Nothing was saved\.$/)).toBeVisible();
    // Nothing on the page asks the model for more. The header's SIGN OUT is no part of the page.
    await expect(page.getByRole('main').getByRole('button')).toHaveCount(0);
    await expect(page.getByRole('link', { name: 'OPEN THE SAVED CHARACTERS' })).toBeVisible();
  },
  'forge-failed': async (page) => {
    await sceneShown(page, bakeryScene);
    await expect(page.getByText(/^Failed: Missing user secret 'OpenAI:ApiKey'\./)).toBeVisible();
    await expect(page.getByRole('button', { name: 'BACK TO YOUR SCENE' })).toBeVisible();
    await expect(page.getByRole('button', { name: 'TRY THE SAVE AGAIN' })).toHaveCount(0);
  },
  'forge-save-failed': async (page) => {
    await sceneShown(page, bakeryScene);
    await expect(page.getByText('Failed: The API did not answer.')).toBeVisible();
    // The name only, not the sheet.
    await expect(page.getByText('AldoBun Sourdough is kept, so you can try the save again.')).toBeVisible();
    await expect(page.getByRole('region', { name: 'Character sheet' })).toHaveCount(0);
    await expect(page.getByRole('button', { name: 'TRY THE SAVE AGAIN' })).toBeVisible();
    await expect(page.getByRole('button', { name: 'BACK TO YOUR SCENE' })).toBeVisible();
  },
  'forge-saved': async (page) => {
    await expect(page.getByText('Saved as 17.')).toBeVisible();
    await expect(page.getByRole('link', { name: 'OPEN SAVE 17' })).toHaveAttribute('href', '/saved/17');
    await expect(page.getByRole('link', { name: 'OPEN THE SAVED LIST' })).toHaveAttribute('href', '/saved');
  },
  'forge-left': async (page) => {
    await expect(page.getByText('Not saved.')).toBeVisible();
    await expect(page.getByRole('textbox', { name: 'DESCRIBE YOUR SCENE' })).toHaveValue(bakeryScene);
  },
  // Every page is the door to a visitor the API shuts out, so its header has no links, and nothing to sign
  // out of but on the not-invited door, which offers it once.
  'door-signed-out': async (page) => {
    await expect(page.getByRole('heading', { level: 1 })).toHaveText('NOT SIGNED IN');
    await expect(page.getByRole('link', { name: 'SIGN IN', exact: true })).toHaveAttribute('href', '/api/sign-in');
    await expect(page.getByRole('link', { name: 'SIGN IN', exact: true })).toBeInViewport({ ratio: 1 });
    await expect(page.getByRole('navigation')).toHaveCount(0);
    await expect(page.getByRole('button')).toHaveCount(0);
  },
  'door-not-invited': async (page) => {
    await expect(page.getByRole('heading', { level: 1 })).toHaveText('NOT INVITED');
    const reason = page.getByText('a.friend.with.a.very.long.name@mail.example.com is not on the invite list.');
    await expect(reason).toBeVisible();
    // The address wraps inside its box. One that runs out of it would be text on the cavern, and the contrast
    // check does not see it there.
    expect(await reason.evaluate((box) => box.scrollWidth <= box.clientWidth)).toBe(true);
    await expect(page.getByRole('navigation')).toHaveCount(0);
    await expect(page.getByRole('button')).toHaveText(['SIGN OUT']);
    await expect(page.getByRole('button', { name: 'SIGN OUT' })).toBeInViewport({ ratio: 1 });
  },
};

// The black screen covers the header, so a wait has none to find.
const waits = ['forge-reading', 'forge-rolling', 'forge-naming', 'forge-writing'];

async function open(page: Page, path: string, name: string) {
  await page.goto(`${path}?state=${name}`);
  if (!waits.includes(name)) await expect(page.getByRole('link', { name: 'NPC FORGE', exact: true })).toBeVisible();
  await expect(page.getByText('No state named')).toHaveCount(0);
  await seen[name]?.(page);
  // A font that has not loaded changes the picture.
  await page.evaluate(() => document.fonts.ready);
}

for (const [name, { path }] of Object.entries(namedStates)) {
  test(`${name} opens and its text has AA contrast`, async ({ page }) => {
    await open(page, path, name);
    expect(await contrastFindings(page)).toEqual([]);
  });

  test(`${name} screenshot`, { tag: '@screenshots' }, async ({ page }, testInfo) => {
    await open(page, path, name);
    // The folder is relative to NpcForge.Web/, where Playwright runs.
    await page.screenshot({
      path: `../docs/design/epic-13/${name}-${testInfo.project.name}.png`,
      fullPage: true,
    });
  });
}

test('a name the table lacks shows "No state named" and not the default page', async ({ page }) => {
  await page.goto('/saved?state=no-such-state');
  await expect(page.getByText('No state named no-such-state')).toBeVisible();
  await expect(page.getByRole('heading', { name: 'SAVED CHARACTERS' })).toHaveCount(0);
});

test('a real name opened on another path than its own shows the same', async ({ page }) => {
  // Taken from the table, so a renamed state cannot leave this passing on a name that is gone.
  const name = Object.keys(namedStates).find((key) => namedStates[key].path !== '/saved')!;
  await page.goto(`/saved?state=${name}`);
  await expect(page.getByText(`No state named ${name}`)).toBeVisible();
  await expect(page.getByRole('heading', { name: 'SAVED CHARACTERS' })).toHaveCount(0);
});

// `seen` is optional for a state, so a renamed state would lose its entry without a word.
test('every state the spec describes is in the table', () => {
  expect(Object.keys(seen).filter((name) => !Object.hasOwn(namedStates, name))).toEqual([]);
});

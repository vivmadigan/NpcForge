import { readFileSync } from 'node:fs';
import { expect, test } from './fixture';
import { contrastFindings } from './contrast';

// The made-up saves are all from before the sheet of ADR-023 and ADR-024, so these two are the new shape:
// real sheets, read from the runs that wrote them. The API's answer is replaced on its way to the page,
// because no seeded save holds one. A Windows checkout may hold a run file with CRLF line ends.
function sheetFrom(run: string, name: string): string {
  const file = readFileSync(new URL(`../../docs/runs/raw/${run}`, import.meta.url), 'utf8').replace(/\r\n/g, '\n');
  const start = file.indexOf(`## ${name}\n`);
  const lastPart = file.indexOf('### Checks and results', start);
  if (start < 0 || lastPart < 0) throw new Error(`${run} holds no whole sheet for ${name}`);
  // The console's question or the end of the paste comes after the last part.
  return file.slice(start, lastPart + file.slice(lastPart).search(/\nKeep this character\?|\n```/));
}

const sheets = [
  { name: 'Tobias Volefoot', run: '2026-12-24-11-tobias-in-boxes.md', job: true },
  { name: 'Nell Fletcher', run: '2026-12-24-12-replay-rerecord.md', job: false },
];

for (const { name, run, job } of sheets) {
  test(`the new sheet of ${name} shows its parts, and the name once`, async ({ page }) => {
    await page.route('**/api/saves/1', (route) =>
      route.fulfill({ json: { number: 1, name, sheet: sheetFrom(run, name) } }),
    );
    await page.goto('/saved/1');

    const sheet = page.getByRole('region', { name: 'Character sheet' });
    await expect(sheet.getByRole('heading', { name: 'Who they are' })).toBeVisible();
    await expect(sheet.getByRole('heading', { name: 'Checks and results' })).toBeVisible();
    await expect(sheet.getByRole('heading', { name: 'The job' })).toHaveCount(job ? 1 : 0);

    // Under the weakness and inside its bullet, not a paragraph of its own further down.
    const weakness = sheet.getByRole('listitem').filter({ hasText: 'Weakness:' });
    await expect(weakness.getByText('Show it:')).toBeVisible();

    // Whatever is read aloud is in the read-aloud box: "Show it", the passage, and the pitch when there is one.
    await expect(weakness.locator('blockquote')).toHaveCount(1);
    await expect(sheet.locator('blockquote')).toHaveCount(job ? 3 : 2);

    // The page prints the name and the writer opens its sheet with it.
    await expect(page.getByRole('heading', { name })).toHaveCount(1);

    expect(await page.evaluate(() => document.documentElement.scrollWidth <= window.innerWidth)).toBe(true);
    expect(await contrastFindings(page)).toEqual([]);
  });
}

// Puts the made-up saves, which are the owner's file as it stood at commit e3ac16e, into the database of a
// container startPostgres.mjs started, each under its own number. The API must have started on it, because its
// migration makes the table. The person is the one the API serves until sign-in (NpcForge.Api/Program.cs).
import { execFileSync } from 'node:child_process';
import { readFileSync } from 'node:fs';

const [, , container] = process.argv;
if (!container) throw new Error('Usage: node seedSaves.mjs <the Postgres container>');

const saves = readFileSync(new URL('../src/madeUp/saves.json', import.meta.url), 'utf8');

// Read as json and never jsonb, which reorders keys, so each brief goes in as the file holds it (ADR-009).
const sql = `
  insert into saves (person, number, brief, syllables, family, text)
  select 'local', key::integer, value->>'brief',
    (select array_agg(syllable) from json_array_elements_text(value->'name'->'syllables') as syllable),
    value->'name'->>'family', value->>'text'
  from json_each($saves$${saves}$saves$)`;

execFileSync('docker', ['exec', '-i', container, 'psql', '-q', '-v', 'ON_ERROR_STOP=1', '-U', 'postgres', '-d', 'npcforge'], { input: sql });

// Uses the sandbox page as a visitor would, at desktop and phone width, and fails if anything does not really work.
//   node check.mjs [page address]        default http://127.0.0.1:5000
import { mkdir } from 'node:fs/promises';
import { chromium } from 'playwright';

const address = process.argv[2] ?? 'http://127.0.0.1:5000';
const sizes = [{ name: 'desktop', width: 1280, height: 900 }, { name: 'phone', width: 375, height: 812 }];
const expected = { 'HoloNET API': /greeting = \S[^]*shared score = \d/, 'HoloNET Client': /Created an avatar, ActionHash \S/, 'HoloNET ORM': /Updated and deleted\./ };
await mkdir('screenshots', { recursive: true });
const browser = await chromium.launch();
let failures = 0;

async function visit(size) {
  const context = await browser.newContext({ viewport: { width: size.width, height: size.height }, isMobile: size.name === 'phone' });
  const page = await context.newPage(), problems = [];
  page.on('pageerror', e => problems.push(`script error: ${e.message}`));
  page.on('console', m => { if (m.type() === 'error') problems.push(`console: ${m.text()}`); });
  const step = async (name, work) => {
    const began = Date.now();
    await work();
    const wide = await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);
    if (wide > 1) throw new Error(`${name}: the page is ${wide}px wider than the screen`);
    console.log(`PASS ${size.name}: ${name} (${Date.now() - began} ms)`);
  };
  const text = (selector, pattern, timeout = 60_000) => page.waitForFunction(
    ([s, p]) => new RegExp(p).test(document.querySelector(s).textContent), [selector, pattern.source], { timeout });
  try {
    await step('opens and starts', async () => {
      await page.goto(address);
      await page.click('#start');
      await text('#status-text', /^Connected to a Holochain conductor$/, 240_000);
    });
    await step('saves, reloads and deletes private data', async () => {
      await page.fill('#key', 'greeting'); await page.fill('#value', `hello from ${size.name}`);
      await page.click('#store-form [type=submit]');
      await text('#store-rows', new RegExp(`hello from ${size.name}`));
      await page.reload();                                                   // read back from the conductor, not from the page
      await text('#store-rows', new RegExp(`hello from ${size.name}`));
      await page.click('#store-rows button');
      await page.waitForFunction(() => !document.querySelector('#store-rows tr'));
    });
    await step('posts to the shared board', async () => {
      const post = `check ${size.name} ${Date.now()}`;
      await page.click('#tab-board');
      await page.fill('#board-name', 'browser check'); await page.fill('#board-text', post);
      await page.click('#board-form [type=submit]');
      await text('#board-list', new RegExp(post));
    });
    await page.click('#tab-demos');
    for (const [name, output] of Object.entries(expected)) await step(`runs the ${name} demo`, async () => {
      await page.click(`.chip:text-is("${name}")`);
      await page.click('#demo-run');
      await page.waitForFunction(() => !document.querySelector('#demo-run').disabled, null, { timeout: 120_000 });
      const error = await page.textContent('#demo-err'), shown = await page.textContent('#demo-out');
      if (error || !output.test(shown)) throw new Error(`${name}: ${error || `unexpected output: ${shown}`}`);
    });
    await step('shows a live HyperNET run', async () => {
      await page.click('#tab-hypernet');
      await page.click('#hn-run');
      await text('#hn-state', /^Live/, 120_000);
      await page.waitForFunction(() => document.querySelectorAll('#zone g').length >= 4, null, { timeout: 60_000 });
      const before = await page.getAttribute('#zone g', 'transform');
      await page.waitForFunction(b => document.querySelector('#zone g')?.getAttribute('transform') !== b, before);
      await page.screenshot({ path: `screenshots/${size.name}-hypernet.png`, fullPage: true });
      await text('#hn-state', /^(Finished|The run failed)/, 120_000);
      const error = await page.textContent('#hn-err'), log = await page.textContent('#hn-log');
      if (error) throw new Error(error);
      for (const part of ['joined the zone', 'sees that', 'round trip', 'left the zone']) if (!log.includes(part)) throw new Error(`the log has no "${part}"`);
      const rows = await page.locator('#hn-figures tr').allInnerTexts();
      if (rows.length !== 2 || rows.some(r => !/\d ms/.test(r))) throw new Error(`no measured times: ${rows.join(' / ')}`);
      console.log(rows.map(r => `  ${r.replace(/\s+/g, ' ')}`).join('\n'), '\n ', await page.textContent('#hn-messages'));
    });
    if (problems.length) throw new Error(problems.join('; '));
  } catch (e) {
    failures++;
    console.error(`FAIL ${size.name}: ${e.message}`);
    for (const id of ['status-text', 'start-err', 'store-err', 'board-err', 'demo-err', 'hn-err']) {
      const shown = await page.textContent(`#${id}`).catch(() => ''); if (shown) console.error(`  ${id}: ${shown}`);
    }
  }
  await page.screenshot({ path: `screenshots/${size.name}.png`, fullPage: true }).catch(() => {});
  await context.close();
}

for (const size of sizes) {
  if (size !== sizes[0]) await new Promise(done => setTimeout(done, 61_000));   // the sandbox allows six demo runs a minute from one address
  await visit(size);
}
await browser.close();
console.log(failures ? `${failures} of ${sizes.length} visits failed` : `${sizes.length}/${sizes.length} visits passed`);
process.exit(failures ? 1 : 0);

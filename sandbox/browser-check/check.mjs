// Uses the sandbox page as a visitor would, at desktop and phone width, and fails if anything does not really work.
//   node check.mjs [page address]        default http://127.0.0.1:5000
import { mkdir } from 'node:fs/promises';
import { chromium } from 'playwright';

const address = process.argv[2] ?? 'http://127.0.0.1:5000';
const WEB4 = 'https://dev.api.web4.oasisomniverse.one', live = !/^http:..(localhost|127)/.test(address);      // a local check never touches the WEB4 the live page uses
const sizes = [{ name: 'desktop', width: 1280, height: 900 }, { name: 'phone', width: 375, height: 812 }];
const expected = { 'HoloNET API': /greeting = \S[^]*shared score = \d/, 'HoloNET Client': /Created an avatar, ActionHash \S/, 'HoloNET ORM': /Updated and deleted\./ };
await mkdir('screenshots', { recursive: true });
const browser = await chromium.launch();
let failures = 0;

async function visit(size) {
  const context = await browser.newContext({ viewport: { width: size.width, height: size.height }, isMobile: size.name === 'phone' });
  const page = await context.newPage(), problems = [];
  if (!live) await page.route(WEB4 + '/**', route => route.abort());
  page.on('pageerror', e => problems.push(`script error: ${e.message}`));
  page.on('console', m => { if (m.type() === 'error' && (live || !m.location().url.startsWith(WEB4))) problems.push(`console: ${m.text()}`); });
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
      if (!live && size === sizes[0]) {                                        // the workflow leaves it idle until the conductor has stopped
        await text('#status-text', /^The conductor is asleep/);
        await new Promise(done => setTimeout(done, 5_000));                    // opening the page must not start it
        const state = await page.evaluate(async () => (await (await fetch('/api/sandbox/holonet/status')).json()).result.state);
        if (state !== 'stopped') throw new Error(`opening the page left the conductor ${state}`);
      }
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
    await step(live ? 'saves a record with HoloNET and reads it with WEB4' : 'says that only WEB4 mode reads a record back', async () => {
      if (!live) { if (await page.isVisible('#record-form')) throw new Error('the form is shown without WEB4'); return text('#record-about', /no WEB4 to read/); }
      await page.fill('#record-text', `record from ${size.name}`);
      await page.click('#record-form [type=submit]');
      await text('#record-out', /It is the same record/, 120_000);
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
      if (rows.length !== 3 || rows.some(r => !/\d ms/.test(r))) throw new Error(`no measured times: ${rows.join(' / ')}`);
      console.log(rows.map(r => `  ${r.replace(/\s+/g, ' ')}`).join('\n'), '\n ', await page.textContent('#hn-messages'));
    });
    if (size.name === 'desktop') await step('compares the modes', async () => {
      await new Promise(done => setTimeout(done, 61_000));                    // the demo limit again
      await page.click('#tab-compare');
      await page.click('#cmp-run');
      await page.waitForFunction(() => !document.querySelector('#cmp-run').disabled, null, { timeout: 600_000 });
      const measured = await page.locator('#cmp-out > div').evaluateAll(all => all.map(d => ({ mode: d.dataset.mode, text: d.innerText })));
      for (const m of measured) console.log(m.text.replace(/^/gm, '  '));
      const state = await page.textContent('#cmp-state'), wanted = live ? 'web4' : 'standalone';
      const mine = measured.find(m => m.mode === wanted);
      if (!mine || (mine.text.match(/ ms/g) ?? []).length < 14) throw new Error(`${wanted} was not measured: ${await page.textContent('#cmp-err')}`);
      if (measured.length === 1 && !state.startsWith('Only one mode')) throw new Error(`one mode was measured but the page says: ${state}`);
      await page.screenshot({ path: 'screenshots/desktop-compare.png', fullPage: true });
    });
    if (problems.length) throw new Error(problems.join('; '));
  } catch (e) {
    failures++;
    console.error(`FAIL ${size.name}: ${e.message}`);
    for (const id of ['status-text', 'start-err', 'store-err', 'record-err', 'board-err', 'demo-err', 'hn-err']) {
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

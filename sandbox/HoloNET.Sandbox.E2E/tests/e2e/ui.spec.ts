import { test, expect, type Page, type BrowserContext, type Route } from '@playwright/test';
import { backend, chooseMode, fakeStatus, failFirst, MODE_NAME, newPage, openMode, pace, stamp, type ModeId } from './support';
import { auditScreen } from './audit';
import { expectedKeys, screenKey, SCREENS } from './screens';
import { existsSync } from 'node:fs';

// Stages 2 and 3 of the UI test standard: every screen and state of the page, on Chromium at desktop, tablet and phone size, against the real dev backends.
// Each screen is audited by a machine (layout, spacing, type, touch targets, busy markers, axe) and compared with its approved baseline.

/** A request the page makes is held until `release()`, so a busy state can be looked at for as long as it takes, then passed to the real backend. */
async function hold(page: Page, url: RegExp, method: string) {
  let open: () => void; const gate = new Promise<void>(r => (open = r)); let held = false;
  await page.route(url, async (route: Route) => {
    if (route.request().method() !== method) return route.fallback();
    held = true; await gate; await route.fallback();
  });
  return { release: async () => { open(); await page.unroute(url); }, held: () => held };
}

async function expectBusy(page: Page, button: string, text: RegExp) {
  const b = page.locator(button);
  await expect(b).toBeDisabled(); await expect(b).toHaveText(text); await expect(b).toHaveAttribute('aria-busy', 'true'); await expect(b.locator('.spin')).toBeVisible();
}

async function shot(page: Page, mode: ModeId, id: string) {
  const size = test.info().project.name;      // engine-size, for example firefox-phone
  const def = SCREENS.find(s => s.id === id && s.modes.includes(mode));
  expect(def, `${mode}/${id} is in the inventory`).toBeTruthy();
  await page.evaluate(() => (document as any).fonts.ready);
  await page.evaluate(() => window.scrollTo({ top: 0, behavior: 'instant' }));      // the sticky bar sits over whatever has scrolled under it, so look from the top
  await page.mouse.move(0, 0); await page.evaluate(() => (document.activeElement as HTMLElement | null)?.blur());
  await page.waitForTimeout(250);
  await auditScreen(page, `${mode}/${id}`);
  // The picture for the review gallery is the real screen, with nothing masked.
  await page.screenshot({ path: `.gallery-shots/${screenKey(mode, id)}-${size}.png`, fullPage: true, animations: 'disabled', caret: 'hide' });
  await expect.soft(page).toHaveScreenshot(`${screenKey(mode, id)}.png`, {
    fullPage: true, animations: 'disabled', caret: 'hide', maxDiffPixelRatio: 0.01,
    stylePath: /^start-(waking|conductor)/.test(id) ? undefined : id === 'record-result' ? ['tests/e2e/hide-wait.css', 'tests/e2e/fix-record.css'] : id === 'compare-running' ? ['tests/e2e/hide-wait.css', 'tests/e2e/fix-compare.css', 'tests/e2e/fix-compare-running.css'] : id === 'compare-done' ? ['tests/e2e/hide-wait.css', 'tests/e2e/fix-compare.css'] : /^hypernet-(running|finished)/.test(id) ? ['tests/e2e/hide-wait.css', 'tests/e2e/fix-hypernet.css'] : 'tests/e2e/hide-wait.css',      // the screens about the wait panel are stubbed, so they keep it
    // What the real backends fill in differently every time: output, figures, times, other visitors' messages. Their boxes are still checked and shown.
    mask: ['#wait-secs', '#record-out', '#demo-out', '#hn-figures', '#hn-messages', '#hn-log', '#zone', '#board-list', '#cmp-out', '#cmp-state', ...(/^compare-(running|done)/.test(id) ? ['.status'] : [])].map(s => page.locator(s)),
  });
}

for (const mode of ['web4', 'standalone'] as ModeId[]) {
  test.describe.serial(`UI ${MODE_NAME[mode]}`, () => {
    test('screens before the sandbox is started (the status is stubbed, so nothing real is called)', async ({ browser, baseURL }) => {
      const fresh = async (stub: (route: Route) => Promise<void> | void) => {
        const { context, page } = await newPage(browser, baseURL!);
        await page.route(/\/holonet\/status/, stub); await page.goto('/'); await chooseMode(page, mode);
        return { context, page };
      };
      let s = await fresh(r => r.fulfill(fakeStatus('asleep')));
      await expect(s.page.locator('#status-text')).toContainText('The conductor is asleep'); await shot(s.page, mode, 'start-asleep'); await s.context.close();
      s = await fresh(r => r.fulfill({ status: 503, contentType: 'application/json', body: '{"isError":true,"message":"waking"}' }));
      await expect(s.page.locator('#wait-text')).toHaveText('Waking the sandbox service...', { timeout: 30_000 }); await shot(s.page, mode, 'start-waking-service'); await s.context.close();
      s = await fresh(r => r.fulfill(fakeStatus('starting')));
      await expect(s.page.locator('#wait-text')).toHaveText('Starting the Holochain conductor...', { timeout: 30_000 }); await shot(s.page, mode, 'start-conductor-starting'); await s.context.close();
      s = await fresh(r => r.fulfill({ status: 500, contentType: 'application/json', body: '{"isError":true,"message":"broken"}' }));
      await expect(s.page.locator('#status-text')).toHaveText('This mode is not available right now'); await shot(s.page, mode, 'start-unavailable'); await s.context.close();
    });

    let context: BrowserContext, page: Page, errors: string[];
    test.beforeAll(async ({ browser, baseURL }) => { ({ context, page, errors } = await newPage(browser, baseURL!)); await openMode(page, mode); });
    test.afterAll(async () => { expect(errors, 'no script errors on the page').toEqual([]); await context.close(); });
    test.afterEach(async ({}, info) => {
      if (info.status !== info.expectedStatus) await page.screenshot({ path: info.outputPath('failure.png'), fullPage: true });
    });

    test('Start: pressed, waiting, then started with nothing saved', async () => {
      await pace(mode, 1);
      const gate = await hold(page, /\/holonet\/data$/, 'GET');
      await page.locator('#start').click();
      await expectBusy(page, '#start', /Starting\.\.\./);
      await expect.poll(gate.held).toBe(true);
      await shot(page, mode, 'start-busy');
      await gate.release();
      await expect(page.locator('#status-text')).toHaveText('Connected to a Holochain conductor', { timeout: 240_000 });
      await expect(page.locator('#store-empty')).toBeVisible();
      await shot(page, mode, 'store-empty');
    });

    test('Your data: saving, saved, a failed save with Retry, an ended session', async () => {
      const key = 'greeting', value = 'Hello, Holochain!';
      const gate = await hold(page, /\/holonet\/data\/greeting$/, 'PUT');
      await page.locator('#key').fill(key); await page.locator('#value').fill(value);
      await page.locator('#store-form button[type=submit]').click();
      await expectBusy(page, '#store-form button[type=submit]', /Saving\.\.\./);
      await expect.poll(gate.held).toBe(true);
      await shot(page, mode, 'store-saving');
      await gate.release();
      await expect(page.locator('#store-rows tr', { hasText: key })).toContainText(value);
      await shot(page, mode, 'store-with-entry');

      await failFirst(page, /\/holonet\/data\/e2e-retry-/, 'PUT');
      await page.locator('#key').fill('e2e-retry-' + stamp()); await page.locator('#value').fill('after retry');
      await page.locator('#store-form button[type=submit]').click();
      await expect(page.locator('#store-err .retry')).toBeVisible();
      await shot(page, mode, 'store-error');
      await page.locator('#store-err .retry').click();
      await expect(page.locator('#store-rows tr', { hasText: 'e2e-retry-' })).toContainText('after retry');
      await page.unroute(/\/holonet\/data\/e2e-retry-/);

      await pace(mode, 1);
      let ended = true;
      await page.route(/\/holonet\/data\/e2e-ended-/, route => {
        if (route.request().method() === 'PUT' && ended) { ended = false; return route.fulfill({ status: 401, contentType: 'application/json', body: JSON.stringify({ isError: true, message: 'Your sandbox session has ended. Start a new one.' }) }); }
        return route.fallback();
      });
      await page.locator('#key').fill('e2e-ended-' + stamp()); await page.locator('#value').fill('second try');
      await page.locator('#store-form button[type=submit]').click();
      await expect(page.locator('#store-err')).toContainText('Your visitor session had ended');
      await shot(page, mode, 'store-session-ended');
      await page.unroute(/\/holonet\/data\/e2e-ended-/);
      await page.locator('#store-err').evaluate(e => (e.textContent = ''));
    });

    if (mode === 'web4') test('Save with HoloNET, read with WEB4: saving, then the two records', async () => {
      await pace(mode, 1);
      const gate = await hold(page, /\/holonet\/records$/, 'POST');
      await page.locator('#record-text').fill('Hello from the stage 2 run ' + stamp());
      await page.locator('#record-form button[type=submit]').click();
      await expectBusy(page, '#record-form button[type=submit]', /Saving\.\.\./);
      await expect.poll(gate.held).toBe(true);
      await shot(page, mode, 'record-saving');
      await gate.release();
      await expect(page.locator('#record-out')).toContainText('It is the same record.', { timeout: 120_000 });
      await shot(page, mode, 'record-result');
    });
    else test('Save with HoloNET, read with WEB4: not offered, and says why', async () => {
      await expect(page.locator('#record-form')).toBeHidden();
      await expect(page.locator('#record-about')).toContainText('only works in the "With WEB4" mode');
      await shot(page, mode, 'record-not-offered');
    });

    test('Shared board: posting, a message on the board, a failed refresh', async () => {
      await page.locator('#tab-board').click();
      const gate = await hold(page, /\/holonet\/board$/, 'POST');
      const posted = 'A message from the UI run ' + stamp();      // the wait below is for this very message, not for one an earlier run left on the shared board
      await page.locator('#board-name').fill('Stage 2'); await page.locator('#board-text').fill(posted);
      await page.locator('#board-form button[type=submit]').click();
      await expectBusy(page, '#board-form button[type=submit]', /Posting\.\.\./);
      await expect.poll(gate.held).toBe(true);
      await shot(page, mode, 'board-posting');
      await gate.release();
      await expect(page.locator('#board-list .msg', { hasText: posted }).first()).toBeVisible();
      await shot(page, mode, 'board-with-message');
      // The network is down for every board read until Retry, so a read the page starts on its own cannot clear the error while it is looked at.
      let down = true;
      await page.route(/\/holonet\/board$/, route => (down && route.request().method() === 'GET' ? route.abort('failed') : route.fallback()));
      await page.locator('#board-refresh').click();
      await expect(page.locator('#board-err .retry')).toBeVisible();
      await shot(page, mode, 'board-error');
      down = false;
      await page.locator('#board-err .retry').click();
      await expect(page.locator('#board-err')).toBeEmpty();
      await page.unroute(/\/holonet\/board$/);
    });

    test('Run a demo: each demo, running, the result, a failed run', async () => {
      await page.locator('#tab-demos').click();
      for (const [chip, id] of [['HoloNET API', 'demo-api'], ['HoloNET Client', 'demo-client'], ['HoloNET ORM', 'demo-orm']]) {
        await page.locator('#demo-chips .chip', { hasText: chip }).click();
        await expect(page.locator('#demo-chips .chip', { hasText: chip })).toHaveAttribute('aria-pressed', 'true');
        await shot(page, mode, id);
      }
      await page.locator('#demo-chips .chip', { hasText: 'HoloNET API' }).click();
      await pace(mode, 1);
      const gate = await hold(page, /\/holonet\/demos\/api$/, 'POST');
      await page.locator('#demo-run').click();
      await expectBusy(page, '#demo-run', /Running\.\.\./);
      await expect(page.locator('#demo-out')).toHaveText('Running on the conductor...');
      await expect.poll(gate.held).toBe(true);
      await shot(page, mode, 'demo-running');
      await gate.release();
      await expect(page.locator('#demo-out')).not.toHaveText('Running on the conductor...', { timeout: 120_000 });
      await expect(page.locator('#demo-err'), 'the demo run reported no error').toBeEmpty();      // so a failure names what the page was told
      await expect(page.locator('#demo-out')).toHaveText(/shared score = 9001/);
      await shot(page, mode, 'demo-result');
      await failFirst(page, /\/holonet\/demos\/api$/, 'POST');
      await page.locator('#demo-run').click();
      await expect(page.locator('#demo-err .retry')).toBeVisible();
      await shot(page, mode, 'demo-error');
      await page.unroute(/\/holonet\/demos\/api$/);
      await page.locator('#demo-err').evaluate(e => (e.textContent = ''));
    });

    test('HyperNET live: before a run, running, finished', async () => {
      await page.locator('#tab-hypernet').click();
      await shot(page, mode, 'hypernet-idle');
      await pace(mode, 1);
      await page.locator('#hn-players').selectOption('2');
      // The first poll that reports the players live is passed on; the ones after it wait, so "running" can be looked at for as long as it takes.
      let live = false, open!: () => void; const gate = new Promise<void>(r => (open = r));
      const poll = /\/holonet\/hypernet\/[^/?]+\?after=/;
      await page.route(poll, async route => {
        if (live) { await gate; return route.fallback(); }
        const res = await route.fetch(); let body: any = {}; try { body = await res.json(); } catch { /* not json: pass it on */ }
        const r = body?.result?.state ? body.result : body; if (r?.state === 'running') live = true;
        await route.fulfill({ response: res, json: body });
      });
      await page.locator('#hn-run').click();
      await expectBusy(page, '#hn-run', /Running\.\.\./);
      await expect.poll(() => live, { timeout: 120_000 }).toBe(true);
      await shot(page, mode, 'hypernet-running');
      open(); await page.unroute(poll);
      await expect(page.locator('#hn-state')).toHaveText('Finished. Everyone has left the zone.', { timeout: 240_000 });
      await expect(page.locator('#hn-run')).toBeEnabled();
      await shot(page, mode, 'hypernet-finished');
    });

    test('Compare: before a run', async () => {
      await page.locator('#tab-compare').click();
      await shot(page, mode, 'compare-idle');
      await page.locator('#tab-store').click();
      for (let left = await page.locator('#store-rows tr').count(); left > 0; left--) {      // the list is drawn again after each delete, so take the first row each time
        await page.locator('#store-rows tr').first().getByRole('button', { name: /^Delete/ }).click();
        await expect(page.locator('#store-rows tr')).toHaveCount(left - 1);
      }
    });
  });
}

test.describe('UI: compare and your own sandbox', () => {
  test('Compare: measuring, then both modes measured', async ({ browser, baseURL }) => {
    const { context, page } = await newPage(browser, baseURL!);
    await openMode(page, 'web4');
    await pace('web4', 4); await pace('standalone', 4);
    await page.locator('#tab-compare').click();
    await page.locator('#cmp-run').click();
    await expectBusy(page, '#cmp-run', /Measuring\.\.\./);
    await expect(page.locator('#cmp-state')).toHaveText(/^(With WEB4|Standalone): .* \d+ s$/);
    await shot(page, 'web4', 'compare-running');
    await expect(page.locator('#cmp-state')).toHaveText(/^(Done|Only one|Neither)/, { timeout: 9 * 60_000 });
    await expect(page.locator('#cmp-err'), 'both modes were measured').toBeEmpty();      // names the mode and the error when one could not be
    await expect(page.locator('#cmp-state')).toHaveText('Done. Both modes were measured, one after the other.');
    await expect(page.locator('#cmp-out [data-mode]')).toHaveCount(2);
    await shot(page, 'web4', 'compare-done');
    await context.close();
  });

  test('Use your own sandbox: open, and an address that is not on this computer is refused', async ({ browser, baseURL }) => {
    const { context, page } = await newPage(browser, baseURL!);
    await openMode(page, 'standalone');
    await page.locator('details summary').click();
    await shot(page, 'standalone', 'own-sandbox-open');
    await page.locator('#api-base').fill('https://example.com');
    await page.locator('#api-save').click();
    await expect(page.locator('#start-err')).toContainText('Enter an address on this computer');
    await shot(page, 'standalone', 'own-sandbox-rejected');
    await context.close();
  });

  test('Every screen in the inventory has its approved baseline and its picture for the gallery', async ({}, info) => {
    const size = info.project.name;
    const missing = expectedKeys().filter(k => !existsSync(`tests/e2e/__screenshots__/${k}-${size}-${process.platform}.png`) || !existsSync(`.gallery-shots/${k}-${size}.png`));
    expect(missing, 'screens in the inventory with no baseline or no gallery picture').toEqual([]);
  });
});

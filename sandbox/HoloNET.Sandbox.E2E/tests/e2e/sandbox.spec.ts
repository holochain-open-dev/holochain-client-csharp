import { test, expect, type Page, type BrowserContext } from '@playwright/test';
import { backend, chooseMode, CONNECTED, failFirst, fakeStatus, MODE_NAME, newPage, openMode, pace, slow, sleep, stamp, startSandbox, WEB4, type ModeId } from './support';

// Every action on the sandbox page, in both modes, against the real dev backends. A test passes only when the real result is there.
for (const mode of ['standalone', 'web4'] as ModeId[]) {
  test.describe(`${MODE_NAME[mode]}`, () => {
    let context: BrowserContext, page: Page, errors: string[];
    const label = (name: string) => `${mode}: ${name}`;

    test.beforeAll(async ({ browser, baseURL }) => { ({ context, page, errors } = await newPage(browser, baseURL!)); await openMode(page, mode); });
    test.afterEach(async ({}, info) => {
      if (info.status !== info.expectedStatus) {
        await page.screenshot({ path: info.outputPath('failure.png'), fullPage: true });
        await context.tracing.stop({ path: info.outputPath('trace.zip') }); await context.tracing.start({ screenshots: true, snapshots: true });
      }
    });
    test.afterAll(async () => { expect(errors, 'no script errors on the page').toEqual([]); await context.close(); });

    test(label('opens with the status shown, the Start button ready and every action locked'), async () => {
      await expect(page.locator('h1')).toHaveText('HoloNET Sandbox');
      await expect(page.locator('#status-text')).toHaveText(/conductor|sandbox/i);
      await expect(page.locator('#mode-about')).not.toBeEmpty();
      await expect(page.locator('#start')).toBeEnabled();
      for (const b of ['#store-form button[type=submit]', '#board-form button[type=submit]', '#board-refresh', '#demo-run', '#hn-run'])
        await expect(page.locator(b)).toBeDisabled();
    });

    test(label('Start the sandbox: busy while it starts, then connected and unlocked'), async () => {
      await pace(mode, 1);
      await page.locator('#start').click();
      await expect(page.locator('#start')).toBeDisabled();                                   // not pressable twice
      await expect(page.locator('#status-text')).toHaveText(/Starting\.\.\.|Connected|The conductor is starting/);
      await expect(page.locator('#status-text')).toHaveText(CONNECTED, { timeout: 240_000 });
      await expect(page.locator('#start')).toBeHidden();
      for (const b of ['#store-form button[type=submit]', '#board-form button[type=submit]', '#board-refresh', '#demo-run', '#hn-run'])
        await expect(page.locator(b)).toBeEnabled();
      await expect(page.locator('#start-err')).toBeEmpty();
    });

    test(label('Your data: Save shows its busy state, the entry appears, and the backend holds it'), async () => {
      const key = 'e2e-' + stamp(), value = 'Hello, Holochain! ' + stamp();
      await slow(page, /\/holonet\/data\/e2e-/, 'PUT', 1500);
      await page.locator('#key').fill(key); await page.locator('#value').fill(value);
      const save = page.locator('#store-form button[type=submit]');
      await save.click();
      await expect(save).toBeDisabled(); await expect(save).toHaveText('Saving...'); await expect(save).toHaveAttribute('aria-busy', 'true');
      await expect(save.locator('.spin')).toBeVisible();
      const row = page.locator('#store-rows tr', { hasText: key });
      await expect(row).toContainText(value);
      await expect(save).toHaveText('Save'); await expect(save).toBeEnabled();
      await expect(page.locator('#value')).toHaveValue('');
      await expect(page.locator('#store-empty')).toBeHidden();
      expect(await backend(page, mode, 'data')).toContainEqual({ key, value });             // read back from the backend itself
      await page.unroute(/\/holonet\/data\/e2e-/);
    });

    test(label('Your data: Delete shows its busy state and removes the entry from the backend'), async () => {
      const key = 'e2e-del-' + stamp();
      await page.locator('#key').fill(key); await page.locator('#value').fill('to delete');
      await page.locator('#store-form button[type=submit]').click();
      const row = page.locator('#store-rows tr', { hasText: key });
      await expect(row).toBeVisible();
      await slow(page, /\/holonet\/data\/e2e-del-/, 'DELETE', 1500);
      const del = row.getByRole('button', { name: 'Delete ' + key });
      await del.click();
      await expect(del).toBeDisabled(); await expect(del).toHaveText('Deleting...'); await expect(del.locator('.spin')).toBeVisible();
      await expect(row).toHaveCount(0);
      expect((await backend(page, mode, 'data')).map((i: any) => i.key)).not.toContain(key);
      await page.unroute(/\/holonet\/data\/e2e-del-/);
    });

    test(label('Your data: a page reload carries on as the same visitor and the saved entries are still listed'), async () => {
      const key = 'e2e-keep-' + stamp();
      await page.locator('#key').fill(key); await page.locator('#value').fill('still here');
      await page.locator('#store-form button[type=submit]').click();
      await expect(page.locator('#store-rows tr', { hasText: key })).toBeVisible();
      await page.reload(); await chooseMode(page, mode);
      await expect(page.locator('#status-text')).toHaveText(CONNECTED, { timeout: 120_000 });
      await expect(page.locator('#store-rows tr', { hasText: key })).toContainText('still here');
      await page.locator('#store-rows tr', { hasText: key }).getByRole('button', { name: 'Delete ' + key }).click();
      await expect(page.locator('#store-rows tr', { hasText: key })).toHaveCount(0);
    });

    if (mode === 'web4') {
      test(label('Save and read back: HoloNET saves, WEB4 reads the same record'), async () => {
        await pace(mode, 1);
        const text = 'record ' + stamp();
        await expect(page.locator('#record-form')).toBeVisible();
        await page.locator('#record-text').fill(text);
        const btn = page.locator('#record-form button[type=submit]');
        await btn.click();
        await expect(btn).toBeDisabled(); await expect(btn).toHaveText('Saving...');
        const out = page.locator('#record-out');
        await expect(out).toBeVisible({ timeout: 90_000 });
        await expect(out).toContainText(`Saved with HoloNET: "${text}"`);
        await expect(out).toContainText(/ActionHash \S+/);
        await expect(out).toContainText(`Read with WEB4 (`);
        await expect(out).toContainText(`"${text}"`);
        await expect(out).toContainText('It is the same record.');
        await expect(btn).toHaveText('Save and read back'); await expect(btn).toBeEnabled();
      });
    } else {
      test(label('Save and read back: not offered, and says why'), async () => {
        await expect(page.locator('#record-form')).toBeHidden();
        await expect(page.locator('#record-about')).toContainText('only works in the "With WEB4" mode');
      });
    }

    test(label('Shared board: Post shows its busy state and the message is on the board and the backend'), async () => {
      await page.locator('#tab-board').click();
      await expect(page.locator('#panel-board')).toBeVisible();
      const name = 'e2e' + stamp().slice(0, 6), text = 'hello board ' + stamp();
      await slow(page, /\/holonet\/board$/, 'POST', 1500);
      await page.locator('#board-name').fill(name); await page.locator('#board-text').fill(text);
      const post = page.locator('#board-form button[type=submit]');
      await post.click();
      await expect(post).toBeDisabled(); await expect(post).toHaveText('Posting...'); await expect(post.locator('.spin')).toBeVisible();
      const msg = page.locator('#board-list .msg', { hasText: text });
      await expect(msg).toContainText(name + ': ' + text);
      await expect(post).toHaveText('Post'); await expect(page.locator('#board-text')).toHaveValue('');
      expect(JSON.stringify(await backend(page, mode, 'board'))).toContain(text);
      await page.unroute(/\/holonet\/board$/);
    });

    test(label('Shared board: Refresh shows its busy state and keeps the messages'), async () => {
      await page.locator('#tab-board').click();
      await slow(page, /\/holonet\/board$/, 'GET', 1500);
      const refresh = page.locator('#board-refresh');
      await refresh.click();
      await expect(refresh).toBeDisabled(); await expect(refresh).toHaveText('Refreshing...');
      await expect(refresh).toHaveText('Refresh');
      await expect(page.locator('#board-list .msg').first()).toBeVisible();
      await expect(page.locator('#board-err')).toBeEmpty();
      await page.unroute(/\/holonet\/board$/);
    });

    const demos: [string, string, RegExp[]][] = [
      ['api', 'HoloNET API', [/greeting = Hello, Holochain!/, /visits = 1/, /shared score = 9001/, /missing key: IsSuccess = False/]],
      ['client', 'HoloNET Client', [/Connected to the conductor\./, /Agent \S+/, /Created an avatar, ActionHash \S+/]],
      ['orm', 'HoloNET ORM', [/Saved Ada, ActionHash \S+/, /Loaded ada; edited, changed\? True/, /Updated and deleted\./]],
    ];
    for (const [id, name, expected] of demos)
      test(label(`Run a demo: ${name} runs on the conductor and prints its real output`), async () => {
        await pace(mode, 1);
        await page.locator('#tab-demos').click();
        await page.locator('#demo-chips .chip', { hasText: name }).click();
        await expect(page.locator('#demo-chips .chip', { hasText: name })).toHaveAttribute('aria-pressed', 'true');
        await expect(page.locator('#demo-code')).not.toBeEmpty();
        const run = page.locator('#demo-run');
        await run.click();
        await expect(run).toBeDisabled(); await expect(run).toHaveText('Running...'); await expect(run.locator('.spin')).toBeVisible();
        await expect(page.locator('#demo-out')).toHaveText('Running on the conductor...');
        for (const line of expected) await expect(page.locator('#demo-out')).toHaveText(line, { timeout: 120_000 });
        await expect(page.locator('#demo-err')).toBeEmpty();
        await expect(run).toHaveText('Run this demo'); await expect(run).toBeEnabled();
      });

    test(label('HyperNET live: a run with 3 players completes with measured figures'), async () => {
      await pace(mode, 1);
      await page.locator('#tab-hypernet').click();
      await page.locator('#hn-players').selectOption('3');
      const run = page.locator('#hn-run');
      await run.click();
      await expect(run).toBeDisabled(); await expect(run).toHaveText('Running...');
      await expect(page.locator('#hn-state')).toHaveText(/Connecting a Holochain agent|Live \(/);
      await expect(page.locator('#hn-state')).toHaveText('Finished. Everyone has left the zone.', { timeout: 180_000 });
      await expect(page.locator('#hn-err')).toBeEmpty();
      await expect(page.locator('#hn-figures tr')).toHaveCount(3);
      for (const r of await page.locator('#hn-figures tr').all()) await expect(r.locator('td').nth(1)).toHaveText(/^\d+(\.\d+)? ms$/);
      const delivered = (await page.locator('#hn-messages').textContent())!.match(/^(\d+) of (\d+) messages delivered\.$/);
      expect(delivered, 'message count shown').not.toBeNull();
      expect(Number(delivered![1])).toBe(Number(delivered![2]));
      expect(Number(delivered![2])).toBeGreaterThan(0);
      await expect(page.locator('#hn-log')).toContainText('joined the zone');
      await expect(page.locator('#hn-log')).toContainText('left the zone');
      await expect(page.locator('#hn-log')).toContainText(/pings .*: \d/);
      await expect(run).toHaveText('Run with these players'); await expect(run).toBeEnabled();
    });

    test(label('Tabs: each tab shows only its own panel'), async () => {
      for (const t of ['store', 'board', 'demos', 'hypernet', 'compare']) {
        await page.locator('#tab-' + t).click();
        await expect(page.locator('#tab-' + t)).toHaveAttribute('aria-selected', 'true');
        for (const o of ['store', 'board', 'demos', 'hypernet', 'compare']) await expect(page.locator('#panel-' + o)).toBeVisible({ visible: o === t });
      }
      await page.locator('#tab-store').click();
    });

    test(label('Retry: a failed Save shows the error and Retry, and Retry saves for real'), async () => {
      const key = 'e2e-retry-' + stamp();
      await failFirst(page, /\/holonet\/data\/e2e-retry-/, 'PUT');
      await page.locator('#key').fill(key); await page.locator('#value').fill('after retry');
      await page.locator('#store-form button[type=submit]').click();
      await expect(page.locator('#store-err')).toContainText('Cannot reach the sandbox');
      await expect(page.locator('#store-form button[type=submit]')).toBeEnabled();
      await page.locator('#store-err .retry').click();
      await expect(page.locator('#store-rows tr', { hasText: key })).toContainText('after retry');
      await expect(page.locator('#store-err')).toBeEmpty();
      await page.locator('#store-rows tr', { hasText: key }).getByRole('button', { name: 'Delete ' + key }).click();
      await expect(page.locator('#store-rows tr', { hasText: key })).toHaveCount(0);
      await page.unroute(/\/holonet\/data\/e2e-retry-/);
    });

    test(label('Retry: a failed board Refresh shows Retry, and Retry loads the board'), async () => {
      // Opening the tab makes the page read the board itself. Let that read finish first, or it can answer after the failure below and clear it.
      const opened = page.waitForResponse(r => /\/holonet\/board$/.test(r.url()) && r.request().method() === 'GET');
      await page.locator('#tab-board').click(); await opened;
      await failFirst(page, /\/holonet\/board$/, 'GET');
      await page.locator('#board-refresh').click();
      await expect(page.locator('#board-err')).toContainText('Cannot reach the sandbox');
      await page.locator('#board-err .retry').click();
      await expect(page.locator('#board-err')).toBeEmpty();
      await expect(page.locator('#board-list .msg').first()).toBeVisible();
      await page.unroute(/\/holonet\/board$/);
    });

    test(label('Retry: a failed demo run shows Retry, and Retry runs the demo'), async () => {
      await pace(mode, 1);
      await page.locator('#tab-demos').click();
      await page.locator('#demo-chips .chip', { hasText: 'HoloNET API' }).click();
      await failFirst(page, /\/holonet\/demos\/api$/, 'POST');
      await page.locator('#demo-run').click();
      await expect(page.locator('#demo-err')).toContainText('Cannot reach the sandbox');
      await page.locator('#demo-err .retry').click();
      await expect(page.locator('#demo-out')).toHaveText(/shared score = 9001/, { timeout: 120_000 });
      await page.unroute(/\/holonet\/demos\/api$/);
    });

    test(label('Retry: an ended visitor session says so, gives a new one, and the next Save works'), async () => {
      await pace(mode, 1);
      await page.locator('#tab-store').click();
      let ended = true;
      await page.route(/\/holonet\/data\/e2e-ended-/, route => {
        if (route.request().method() === 'PUT' && ended) { ended = false; return route.fulfill({ status: 401, contentType: 'application/json', body: JSON.stringify({ isError: true, message: 'Your sandbox session has ended. Start a new one.' }) }); }
        return route.fallback();
      });
      const key = 'e2e-ended-' + stamp();
      await page.locator('#key').fill(key); await page.locator('#value').fill('second try');
      await page.locator('#store-form button[type=submit]').click();
      await expect(page.locator('#store-err')).toContainText('Your visitor session had ended, so you now have a new, empty one');
      await page.locator('#store-form button[type=submit]').click();
      await expect(page.locator('#store-rows tr', { hasText: key })).toContainText('second try');
      await page.locator('#store-rows tr', { hasText: key }).getByRole('button', { name: 'Delete ' + key }).click();
      await expect(page.locator('#store-rows tr', { hasText: key })).toHaveCount(0);
      await page.unroute(/\/holonet\/data\/e2e-ended-/);
    });
  });
}

test.describe('Mode switching, waiting, and starting', () => {
  test('switching modes changes what is shown and keeps a started mode started', async ({ browser, baseURL }) => {
    const { context, page } = await newPage(browser, baseURL!);
    await page.goto('/');
    await chooseMode(page, 'standalone');
    const standaloneAbout = await page.locator('#mode-about').textContent();
    await expect(page.locator('#record-form')).toBeHidden();
    await chooseMode(page, 'web4');
    await expect(page.locator('#mode-about')).not.toHaveText(standaloneAbout!);
    await expect(page.locator('#record-form')).toBeVisible();
    await expect(page.locator('#modes [data-mode=standalone]')).toHaveAttribute('aria-pressed', 'false');
    await startSandbox(page);
    await chooseMode(page, 'standalone');
    await expect(page.locator('#start')).toBeVisible();                       // this mode has not been started
    await chooseMode(page, 'web4');
    await expect(page.locator('#start')).toBeHidden();                        // this one still is
    await expect(page.locator('#status-text')).toHaveText(CONNECTED, { timeout: 60_000 });
    await context.close();
  });

  for (const mode of ['standalone', 'web4'] as ModeId[]) {
    test(`${mode}: while the conductor is starting the page shows the stage, a spinner and the seconds, then Ready`, async ({ browser, baseURL }) => {
      const { context, page } = await newPage(browser, baseURL!);
      await page.goto('/'); await chooseMode(page, mode);
      let starting = true;
      await page.route(/\/holonet\/status/, route => starting ? route.fulfill(fakeStatus('starting')) : route.fallback());
      await slow(page, /\/holonet\/data$/, 'GET', 5000);
      await pace(mode, 1);
      await page.locator('#start').click();
      await expect(page.locator('#wait')).toBeVisible({ timeout: 30_000 });
      await expect(page.locator('#wait-text')).toHaveText('Starting the Holochain conductor...');
      await expect(page.locator('#wait .spin')).toBeVisible();
      await expect(page.locator('#wait-secs')).toHaveText(/^\d+ s$/);
      starting = false;
      await expect(page.locator('#wait-text')).toHaveText('Ready', { timeout: 60_000 });
      await expect(page.locator('#status-text')).toHaveText(CONNECTED, { timeout: 120_000 });
      await context.close();
    });

    test(`${mode}: while the service itself is waking the page says so and carries on when it answers`, async ({ browser, baseURL }) => {
      const { context, page } = await newPage(browser, baseURL!);
      await page.goto('/'); await chooseMode(page, mode);
      let fails = 3;
      await page.route(/\/holonet\/status/, route => fails-- > 0 ? route.fulfill({ status: 503, contentType: 'application/json', body: '{"isError":true,"message":"waking"}' }) : route.fallback());
      await pace(mode, 1);
      await page.locator('#start').click();
      await expect(page.locator('#wait-text')).toHaveText('Waking the sandbox service...', { timeout: 30_000 });
      await expect(page.locator('#status-text')).toHaveText(CONNECTED, { timeout: 240_000 });
      await context.close();
    });

    test(`${mode}: a status error says the mode is unavailable, and Retry recovers`, async ({ browser, baseURL }) => {
      const { context, page } = await newPage(browser, baseURL!);
      let fails = 1;
      await page.goto('/');
      await expect(page.locator('#status-text')).toHaveText(/conductor/i);      // the page's own first look at the status, before the broken one
      await page.route(/\/holonet\/status/, route => fails-- > 0 ? route.fulfill({ status: 500, contentType: 'application/json', body: '{"isError":true,"message":"broken"}' }) : route.fallback());
      await chooseMode(page, mode);
      await expect(page.locator('#status-text')).toHaveText('This mode is not available right now');
      await expect(page.locator('#start-err')).toContainText('Try again, try the other mode');
      await page.locator('#start-err .retry').click();
      await expect(page.locator('#status-text')).toHaveText(/conductor/i);
      await expect(page.locator('#status-text')).not.toHaveText('This mode is not available right now');
      await expect(page.locator('#start-err')).toBeEmpty();
      await context.close();
    });
  }
});

test.describe('Use your own sandbox', () => {
  test('only an address on this computer is accepted, and it is kept and can be cleared', async ({ browser, baseURL }) => {
    const { context, page } = await newPage(browser, baseURL!);
    await page.goto('/');
    await page.locator('details summary').click();
    await page.locator('#api-base').fill('https://example.com');
    await page.locator('#api-save').click();
    await expect(page.locator('#start-err')).toContainText('Enter an address on this computer');
    await page.locator('#api-base').fill('http://localhost:5999');
    await page.locator('#api-save').click();
    await page.waitForLoadState('load');
    await expect(page.locator('#api-base')).toHaveValue('http://localhost:5999');
    await chooseMode(page, 'standalone');
    await expect(page.locator('#status-text')).toHaveText('This mode is not available right now');   // nothing runs there, and it says so
    await page.locator('details summary').click();
    await page.locator('#api-base').fill('');
    await page.locator('#api-save').click();
    await page.waitForLoadState('load');
    await expect(page.locator('#api-base')).toHaveValue('');
    await context.close();
  });
});

test.describe('Compare', () => {
  test('Run the comparison measures both modes and shows numbers for each', async ({ browser, baseURL }) => {
    const { context, page } = await newPage(browser, baseURL!);
    await page.goto('/');
    await pace('web4', 4); await pace('standalone', 4);
    await page.locator('#tab-compare').click();
    const run = page.locator('#cmp-run');
    await run.click();
    await expect(run).toBeDisabled();
    await expect(page.locator('#cmp-state')).toHaveText(/^(With WEB4|Standalone): /);
    await expect(page.locator('#cmp-state')).toHaveText('Done. Both modes were measured, one after the other.', { timeout: 9 * 60_000 });
    await expect(page.locator('#cmp-err')).toBeEmpty();
    await expect(run).toBeEnabled();
    for (const m of ['web4', 'standalone']) {
      const box = page.locator(`#cmp-out [data-mode=${m}]`);
      await expect(box).toBeVisible();
      await expect(box.locator('p.note').first()).toContainText(/\d+ processors, \d+ MB memory/);
      const rows = box.locator('tbody tr');
      expect(await rows.count()).toBeGreaterThanOrEqual(7);
      for (const r of await rows.all()) {
        await expect(r.locator('td').nth(1)).toHaveText(/^\d+(\.\d+)? ms$/);
        await expect(r.locator('td').nth(4)).toHaveText('0');
      }
      await expect(box).not.toContainText('HyperNET:');
    }
    await context.close();
  });
});

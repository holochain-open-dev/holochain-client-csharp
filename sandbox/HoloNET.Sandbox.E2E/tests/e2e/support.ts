import { resolve } from 'node:path';
import { expect, test, type Browser, type BrowserContext, type Page, type Route } from '@playwright/test';

export const WEB4 = process.env.SANDBOX_WEB4_URL ?? 'https://dev.api.web4.oasisomniverse.one';
export const PAGE = process.env.SANDBOX_PAGE ?? resolve(__dirname, '../../../HoloNET.Sandbox/wwwroot/index.html');
export type ModeId = 'web4' | 'standalone';
export const MODE_NAME: Record<ModeId, string> = { web4: 'With WEB4', standalone: 'Standalone' };
export const sleep = (ms: number) => new Promise<void>(done => setTimeout(done, ms));

// Creating a visitor and running a demo, a HyperNET run or a comparison are limited to 6 a minute per address on each host. Wait here rather than trip it.
const used: Record<string, number[]> = { web4: [], standalone: [] };
export async function pace(mode: ModeId, calls: number) {
  for (;;) {
    const now = Date.now();
    used[mode] = used[mode].filter(t => now - t < 62_000);
    if (used[mode].length + calls <= 6) { for (let i = 0; i < calls; i++) used[mode].push(now); return; }
    await sleep(used[mode][0] + 62_000 - now + 100);
  }
}

export async function newPage(browser: Browser, baseURL: string): Promise<{ context: BrowserContext; page: Page; errors: string[] }> {
  // The size comes from the project (desktop, tablet or phone), so every test runs at every size.
  const { viewport, userAgent, deviceScaleFactor, isMobile, hasTouch } = test.info().project.use;
  const context = await browser.newContext({ viewport: viewport ?? { width: 1440, height: 900 }, userAgent, deviceScaleFactor, isMobile, hasTouch, baseURL });
  // The page under test is the one in this repository, not whatever the dev service has deployed: its API calls still go to the real backends.
  await context.route(u => u.origin === new URL(baseURL).origin && (u.pathname === '/' || u.pathname === '/index.html'), r => r.fulfill({ path: PAGE, contentType: 'text/html; charset=utf-8' }));
  await context.tracing.start({ screenshots: true, snapshots: true });
  const page = await context.newPage(), errors: string[] = [];
  page.on('pageerror', e => errors.push('script error: ' + e.message));
  return { context, page, errors };
}

export async function chooseMode(page: Page, mode: ModeId) {
  await page.locator(`#modes [data-mode=${mode}]`).click();
  await expect(page.locator(`#modes [data-mode=${mode}]`)).toHaveAttribute('aria-pressed', 'true');
}

export const CONNECTED = /^Connected to a Holochain conductor$/;
// Starting may wake the service and the conductor: allow for both.
export async function startSandbox(page: Page) {
  await pace(await currentMode(page), 1);
  await page.locator('#start').click();
  await expect(page.locator('#status-text')).toHaveText(CONNECTED, { timeout: 240_000 });
  await expect(page.locator('#start')).toBeHidden();
}

export async function currentMode(page: Page): Promise<ModeId> {
  return (await page.locator('#modes [aria-pressed=true]').getAttribute('data-mode')) as ModeId;
}

export async function openMode(page: Page, mode: ModeId) {
  await page.goto('/');
  await chooseMode(page, mode);
}

/** Asks the sandbox backend directly, as this visitor, so what the page shows can be checked against what the backend holds. */
export async function backend(page: Page, mode: ModeId, path: string): Promise<any> {
  const base = mode === 'web4' ? WEB4 : new URL(page.url()).origin;
  return page.evaluate(async ([b, m, p]) => {
    const token = sessionStorage.getItem('holonet-sandbox-token-' + m);
    let data = await (await fetch(b + '/api/sandbox/holonet/' + p, { headers: { Authorization: 'Bearer ' + token } })).json();
    while (data && data.result && typeof data.result === 'object' && 'isError' in data.result) data = data.result;
    if (data.isError) throw new Error(data.message);
    return data.result;
  }, [base, mode, path]);
}

/** Holds the answer to the matching request for a while, then passes it on to the real backend. */
export async function slow(page: Page, url: string | RegExp, method: string, ms: number) {
  await page.route(url, async (route: Route) => {
    if (route.request().method() !== method) return route.fallback();
    await sleep(ms);
    await route.fallback();
  });
}

/** Breaks the first `times` matching requests (the network fails), then lets the real backend answer. */
export async function failFirst(page: Page, url: string | RegExp, method: string, times = 1) {
  let left = times;
  await page.route(url, route => {
    if (route.request().method() === method && left > 0) { left--; return route.abort('failed'); }
    return route.fallback();
  });
}

export const fakeStatus = (state: string) => ({ status: 200, contentType: 'application/json', body: JSON.stringify({ isError: false, result: { ready: false, state, message: null, expectedSeconds: null } }) });
export const stamp = () => Date.now().toString(36) + Math.random().toString(36).slice(2, 5);

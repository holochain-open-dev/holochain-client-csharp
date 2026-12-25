import { defineConfig, devices } from '@playwright/test';

// Stages 1 to 4 of the UI test rule: every action and every screen against the real dev backends, on Chromium, Firefox and WebKit at desktop, tablet and phone size.
// SANDBOX_URL: the dev sandbox service that serves the page (Standalone mode). SANDBOX_WEB4_URL: the dev WEB4 the page's With WEB4 mode calls.
export default defineConfig({
  testDir: 'tests/e2e',
  snapshotPathTemplate: '{testDir}/__screenshots__/{arg}-{projectName}-{platform}{ext}',
  workers: 1,                       // one visitor at a time: the sandbox rate limits are per address
  fullyParallel: false,
  retries: 0,                       // a real fault is a failure, never retried away
  timeout: 10 * 60_000,             // a cold conductor takes ~30 s to wake; the comparison measures for minutes
  expect: { timeout: 30_000 },
  reporter: [['list'], ['html', { open: 'never' }]],
  use: {
    baseURL: process.env.SANDBOX_URL ?? 'https://holonet-sandbox-dev.up.railway.app',
    viewport: { width: 1440, height: 900 },
    actionTimeout: 30_000,          // a click or fill that cannot happen fails with its locator, instead of hanging for the whole test
    navigationTimeout: 60_000,
  },
  // Stages 3 and 4: every test and screen at three sizes on Chromium, Firefox and WebKit. The project name (engine-size) is in the baseline path.
  // Same CSS sizes on every engine, so the screens compare: tablet 810x1080 (iPad gen 7), phone 412x915 (Pixel 7). Firefox has no mobile emulation (isMobile), so it gets the size and touch only.
  // Firefox and WebKit keep their own user agent (the iPad and Pixel 7 user agents belong to Chromium emulation). One device pixel per CSS pixel keeps the baselines and the gallery small.
  projects: [
    { name: 'chromium-desktop', use: { browserName: 'chromium' } },
    { name: 'chromium-tablet', use: { ...devices['iPad (gen 7)'], browserName: 'chromium', deviceScaleFactor: 1 } },
    { name: 'chromium-phone', use: { ...devices['Pixel 7'], browserName: 'chromium', deviceScaleFactor: 1 } },
    { name: 'firefox-desktop', use: { browserName: 'firefox' } },
    { name: 'firefox-tablet', use: { browserName: 'firefox', viewport: { width: 810, height: 1080 }, hasTouch: true, deviceScaleFactor: 1 } },
    { name: 'firefox-phone', use: { browserName: 'firefox', viewport: { width: 412, height: 915 }, hasTouch: true, deviceScaleFactor: 1 } },
    { name: 'webkit-desktop', use: { browserName: 'webkit' } },
    { name: 'webkit-tablet', use: { browserName: 'webkit', viewport: { width: 810, height: 1080 }, isMobile: true, hasTouch: true, deviceScaleFactor: 1 } },
    { name: 'webkit-phone', use: { browserName: 'webkit', viewport: { width: 412, height: 915 }, isMobile: true, hasTouch: true, deviceScaleFactor: 1 } },
  ],
});

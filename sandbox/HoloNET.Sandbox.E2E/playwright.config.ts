import { defineConfig, devices } from '@playwright/test';

// Stages 1 to 3 of the UI test rule: every action and every screen against the real dev backends, on Chromium at desktop, tablet and phone size.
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
  // Stage 3: every test and screen at three sizes, all on Chromium (Firefox and WebKit are stage 4). The project name is in the baseline path.
  projects: [
    { name: 'chromium-desktop', use: { browserName: 'chromium' } },
    { name: 'chromium-tablet', use: { ...devices['iPad (gen 7)'], browserName: 'chromium', deviceScaleFactor: 1 } },      // 810x1080, touch; one pixel per CSS pixel keeps the baselines and the gallery small, the layout is the same
    { name: 'chromium-phone', use: { ...devices['Pixel 7'], browserName: 'chromium', deviceScaleFactor: 1 } },           // 412x915, touch
  ],
});

import { defineConfig } from '@playwright/test';

// Stage 1 of the UI test rule: every action on every screen against the real dev backends, Chromium, desktop size.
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
    trace: 'retain-on-failure',
  },
  projects: [{ name: 'chromium-desktop', use: { browserName: 'chromium' } }],
});

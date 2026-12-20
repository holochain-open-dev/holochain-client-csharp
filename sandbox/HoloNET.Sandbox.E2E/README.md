# HoloNET sandbox end-to-end tests

Playwright tests that drive every action of the sandbox page (`../HoloNET.Sandbox/wwwroot/index.html`) in both modes against the real dev backends:
the dev sandbox service (Standalone) and dev WEB4 (With WEB4). Stage 1 of the UI test rule: Chromium, desktop 1440x900.

    npm ci && npx playwright install chromium && npx playwright test

`SANDBOX_URL` and `SANDBOX_WEB4_URL` override the two backends. The sandbox allows 6 creations or demos a minute per address, so the tests pace themselves (`pace` in `tests/e2e/support.ts`); a full run takes about 5 minutes.
The conductor sleeps after 10 idle minutes; the first test wakes it (about 16 s). Failure traces and screenshots go to `test-results/` and are uploaded by CI only on failure.

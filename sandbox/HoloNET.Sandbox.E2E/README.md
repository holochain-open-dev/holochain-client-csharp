# HoloNET sandbox end-to-end tests

Playwright tests for the sandbox page (`../HoloNET.Sandbox/wwwroot/index.html`), in both modes, against the real dev backends:
the dev sandbox service (Standalone) and dev WEB4 (With WEB4). Test mode only: throwaway visitors the sandbox creates itself.
The page under test is the file in this repository (the tests serve it in place of the deployed one), so a change is tested before it is deployed. `SANDBOX_PAGE` points at another file.

    npm ci && npx playwright install chromium && npx playwright test

`SANDBOX_URL` and `SANDBOX_WEB4_URL` override the two backends. The sandbox allows 6 creations or demos a minute per address, so the tests pace themselves (`pace` in `tests/e2e/support.ts`); a full run takes about 10 minutes.
The conductor sleeps after 10 idle minutes; the first test wakes it (about 16 s).

## Stage 1: every action works (`sandbox.spec.ts`)

Every action on every screen, end to end, with busy states, Retry and the backend read back. Chromium, desktop 1440x900.

## Stage 4: three engines

Every test and screen also runs on Firefox and WebKit, at the same three sizes: nine Playwright projects, `chromium-`, `firefox-` and `webkit-` plus `desktop`, `tablet` and `phone`. The sizes are the same CSS pixels on every engine so the screens compare (tablet 810x1080, phone 412x915). Firefox has no mobile emulation (`isMobile`), so its tablet and phone get the size and touch only; WebKit tablet and phone also set `isMobile`. Firefox and WebKit keep their own user agent. No rule is loosened for any engine; a fault is fixed in the page.
CI runs one job per project (engine and size), one at a time, each on its own runner: the backends limit what one address may do (WEB4 allows 20 demo avatars an hour).
The run needs dev WEB4 to stay up: every push to the OASIS `Development` branch redeploys it, which drops requests in flight and the visitors' conductor data. If a With WEB4 test fails with "Cannot reach the sandbox", check the OASIS deployments for that time and re-run the failed jobs. An approved run builds the gallery in a final job from every engine's screens; the gallery filters by mode, engine and size. Its pictures are WebP (the builder uses Chromium to encode them), which keeps the one file under GitHub's 100 MB limit.

## Stage 3: three sizes

Every test and every screen runs at three sizes, as the Playwright projects `chromium-desktop` (1440x900), `chromium-tablet` (iPad gen 7, 810x1080, touch) and `chromium-phone` (Pixel 7, 412x915, touch). Tablet and phone render one device pixel per CSS pixel to keep baselines small. All the machine checks below apply at every size; a fault is fixed in the page. The project name is in the baseline file name.

## Stage 2: general UI and UX (`ui.spec.ts`)

Every screen and state in `tests/e2e/screens.json` (the inventory), in both modes. On each screen a machine checks (`audit.ts`) and the test fails on:
sideways scrolling, cut-off or overlapping text, touch targets under 44 px, two controls closer than 8 px, padding under 12 px on a button, input, select, card or panel,
text under 16 px, line height under 1.4, a spacing value that is not on the 4/8/12/16/24/32/48 scale, a busy button without a spinner, and any axe accessibility violation.
Each busy state is checked as it happens (button disabled, `aria-busy`, spinner, stage text). Each screen is then compared with its approved baseline (`toHaveScreenshot`).

The page takes all its spacing from design tokens (`--space-4` to `--space-48`) defined once at the top of `index.html`. Never write a one-off pixel value.

### Baselines and the review gallery

Baselines are in `tests/e2e/__screenshots__`. Fonts render differently on each OS, so a baseline is kept per platform and **only the `-linux` ones are committed** (what CI renders); `-win32` and `-darwin` ones are for a local look and are git-ignored.
Areas the backend fills differently on each run (demo output, figures, times, other visitors' messages) are masked in the baseline but still checked and still shown in the gallery.

To approve changed screens: run the workflow **Sandbox E2E** by hand with *approve* ticked. It re-takes the baselines on the CI runner and builds the gallery; download the `approved-ui` artifact and commit its files
(`tests/e2e/__screenshots__/*-linux.png` and `tests/e2e/gallery/index.html`). Locally, `npx playwright test ui.spec --update-snapshots` then `npm run gallery -- win32` shows the same thing.

The review gallery is one self-contained page, `tests/e2e/gallery/index.html`, with every screen labelled by screen, mode and size, with filters for mode and size. It is overwritten by each approved run (git history keeps the earlier ones).
Failure traces, videos and screenshots go to `test-results/` and are uploaded by CI only on failure, for 30 days; they are never committed.

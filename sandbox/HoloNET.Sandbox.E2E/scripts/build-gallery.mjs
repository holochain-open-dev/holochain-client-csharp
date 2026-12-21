// Builds the review gallery: one self-contained HTML page (the screenshots are inside it) with every screen, labelled by screen, mode and size.
// The pictures are the real screens the run just took (.gallery-shots, not committed, nothing masked); the page is built from the inventory in tests/e2e/screens.json
// and fails if any screen was not captured or has no approved baseline in tests/e2e/__screenshots__.
// Usage: node scripts/build-gallery.mjs [platform]   (platform: linux, as CI renders it, or win32 for a local look)
import { readFileSync, writeFileSync, mkdirSync, existsSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = join(dirname(fileURLToPath(import.meta.url)), '..', 'tests', 'e2e');
const platform = process.argv[2] ?? 'linux', project = 'chromium-desktop';
const screens = JSON.parse(readFileSync(join(root, 'screens.json'), 'utf8'));
const modeName = { web4: 'With WEB4', standalone: 'Standalone' };
const esc = s => s.replace(/[&<>"]/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' }[c]));

const shots = join(root, '..', '..', '.gallery-shots');
const cards = [], missing = [];
for (const s of screens) for (const mode of s.modes) {
  const file = join(shots, `${mode}--${s.id}.png`), baseline = join(root, '__screenshots__', `${mode}--${s.id}-${project}-${platform}.png`);
  if (!existsSync(file) || !existsSync(baseline)) { missing.push(file + ' / ' + baseline); continue; }
  const id = `${mode}--${s.id}`, label = `${s.title}. ${modeName[mode]}, desktop 1440x900, Chromium.`;
  cards.push(`<article class="card" data-mode="${mode}" id="${id}">
  <h2>${esc(s.title)}</h2>
  <p class="meta"><span class="tag">${modeName[mode]}</span><span class="tag">Desktop 1440x900</span><span class="tag">Chromium</span></p>
  <p>${esc(s.how)}</p>
  <a class="thumb" href="#${id}"><img loading="lazy" alt="${esc(label)}" src="data:image/png;base64,${readFileSync(file).toString('base64')}"></a>
</article>`);
}
if (missing.length) { console.error('Missing screenshot or approved baseline for:\n' + missing.join('\n')); process.exit(1); }

const total = screens.reduce((n, s) => n + s.modes.length, 0), when = new Date().toISOString().slice(0, 10);
const html = `<!DOCTYPE html>
<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>HoloNET Sandbox: review gallery</title>
<style>
:root{--space-4:4px;--space-8:8px;--space-12:12px;--space-16:16px;--space-24:24px;--space-32:32px;--space-48:48px}
*{box-sizing:border-box;margin:0;padding:0}
body{background:#030714;color:#d0e4ff;font:18px/1.5 system-ui,sans-serif;padding:var(--space-32) var(--space-24) var(--space-48)}
h1{font-size:32px;margin-bottom:var(--space-12)} h2{font-size:18px;margin-bottom:var(--space-8)}
p{margin-bottom:var(--space-8)} .lead{max-width:60rem;margin-bottom:var(--space-24)}
.grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(320px,1fr));gap:var(--space-24)}
.card{border:1px solid #1f3a6e;border-radius:8px;padding:var(--space-16);background:#0a1232}
.meta{display:flex;flex-wrap:wrap;gap:var(--space-8)} .tag{border:1px solid #3b82f6;border-radius:999px;padding:var(--space-4) var(--space-12);font-size:16px}
.thumb{display:block;margin-top:var(--space-12)} .thumb img{width:100%;height:auto;display:block;border:1px solid #1f3a6e;border-radius:6px}
.card:target{grid-column:1/-1;border-color:#7fb0ff} .card:target .thumb img{width:1440px;max-width:100%}
a{color:#7fb0ff} nav{display:flex;gap:var(--space-8);margin-bottom:var(--space-24)}
nav a{padding:var(--space-12) var(--space-16);border:1px solid #3b82f6;border-radius:6px;text-decoration:none}
body:has(#f-web4:target) .card:not([data-mode=web4]){display:none} body:has(#f-standalone:target) .card:not([data-mode=standalone]){display:none}
</style></head><body>
<h1>HoloNET Sandbox: review gallery</h1>
<p class="lead">${cards.length} of ${total} screens and states, each as the run took it (stage 2: Chromium, desktop 1440x900, against the real dev backends). Times, output and other visitors' messages differ on every run. Approved ${when}. Select a picture to open it at full size in place.</p>
<nav aria-label="Filter by mode"><a id="f-all" href="#f-all">All</a><a id="f-web4" href="#f-web4">With WEB4</a><a id="f-standalone" href="#f-standalone">Standalone</a></nav>
<main class="grid">
${cards.join('\n')}
</main></body></html>
`;
const out = join(root, 'gallery');
mkdirSync(out, { recursive: true }); writeFileSync(join(out, 'index.html'), html);
console.log(`gallery: ${cards.length}/${total} screens, ${(html.length / 1048576).toFixed(1)} MB -> ${join(out, 'index.html')}`);

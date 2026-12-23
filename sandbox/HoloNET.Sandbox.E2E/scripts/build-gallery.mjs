// Builds the review gallery: one self-contained HTML page (the screenshots are inside it) with every screen, labelled by screen, mode and size.
// The pictures are the real screens the run just took (.gallery-shots, not committed, nothing masked); the page is built from the inventory in tests/e2e/screens.json
// and fails if any screen was not captured or has no approved baseline in tests/e2e/__screenshots__.
// Usage: node scripts/build-gallery.mjs [platform]   (platform: linux, as CI renders it, or win32 for a local look)
import { readFileSync, writeFileSync, mkdirSync, existsSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { chromium } from '@playwright/test';

const root = join(dirname(fileURLToPath(import.meta.url)), '..', 'tests', 'e2e');
const platform = process.argv[2] ?? 'linux';
const engines = [['chromium', 'Chromium'], ['firefox', 'Firefox'], ['webkit', 'WebKit']];
const sizes = [['desktop', 'Desktop 1440x900'], ['tablet', 'Tablet 810x1080 (iPad)'], ['phone', 'Phone 412x915 (Pixel 7)']];
const screens = JSON.parse(readFileSync(join(root, 'screens.json'), 'utf8'));
const modeName = { web4: 'With WEB4', standalone: 'Standalone' };
const esc = s => s.replace(/[&<>"]/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' }[c]));

const shots = join(root, '..', '..', '.gallery-shots');
// As PNGs the nine projects make a page over GitHub's 100 MB file limit, so each picture is re-encoded to WebP, at full size, by the browser.
const browser = await chromium.launch(), encoder = await browser.newPage();
const webp = file => encoder.evaluate(async png => {
  const image = new Image(); image.src = 'data:image/png;base64,' + png; await image.decode();
  const canvas = document.createElement('canvas'); canvas.width = image.naturalWidth; canvas.height = image.naturalHeight;
  canvas.getContext('2d').drawImage(image, 0, 0);
  const url = canvas.toDataURL('image/webp', 0.85);
  if (!url.startsWith('data:image/webp;')) throw new Error('the picture could not be encoded as WebP');
  return url;
}, readFileSync(file).toString('base64'));
const cards = [], missing = [];
for (const [engine, engineName] of engines) for (const [size, sizeName] of sizes) for (const s of screens) for (const mode of s.modes) {
  const project = `${engine}-${size}`, file = join(shots, `${mode}--${s.id}-${project}.png`), baseline = join(root, '__screenshots__', `${mode}--${s.id}-${project}-${platform}.png`);
  if (!existsSync(file) || !existsSync(baseline)) { missing.push(file + ' / ' + baseline); continue; }
  const id = `${mode}--${s.id}--${engine}-${size}`, label = `${s.title}. ${modeName[mode]}, ${sizeName}, ${engineName}.`;
  cards.push(`<article class="card" data-mode="${mode}" data-size="${size}" data-engine="${engine}" id="${id}">
  <h2>${esc(s.title)}</h2>
  <p class="meta"><span class="tag">${modeName[mode]}</span><span class="tag">${sizeName}</span><span class="tag">${engineName}</span></p>
  <p>${esc(s.how)}</p>
  <a class="thumb" href="#${id}"><img loading="lazy" alt="${esc(label)}" src="${await webp(file)}"></a>
</article>`);
}
await browser.close();
if (missing.length) { console.error('Missing screenshot or approved baseline for:\n' + missing.join('\n')); process.exit(1); }

const total = sizes.length * engines.length * screens.reduce((n, s) => n + s.modes.length, 0), when = new Date().toISOString().slice(0, 10);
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
nav{align-items:center;flex-wrap:wrap} nav button{padding:var(--space-12) var(--space-16);min-height:44px;border:1px solid #3b82f6;border-radius:6px;background:transparent;color:#7fb0ff;font:inherit;cursor:pointer} nav button[aria-pressed=true]{background:#2563eb;color:#fff}
.card[hidden]{display:none}
</style></head><body>
<h1>HoloNET Sandbox: review gallery</h1>
<p class="lead">${cards.length} of ${total} screens and states, each as the run took it (stage 4: Chromium, Firefox and WebKit at desktop, tablet and phone size, against the real dev backends). Times, output and other visitors' messages differ on every run. Approved ${when}. Select a picture to open it at full size in place.</p>
<nav aria-label="Filter by mode, engine and size">
<span>Mode</span><button type="button" data-filter="mode" data-value="all" aria-pressed="true">All</button><button type="button" data-filter="mode" data-value="web4" aria-pressed="false">With WEB4</button><button type="button" data-filter="mode" data-value="standalone" aria-pressed="false">Standalone</button>
<span>Engine</span><button type="button" data-filter="engine" data-value="all" aria-pressed="true">All</button><button type="button" data-filter="engine" data-value="chromium" aria-pressed="false">Chromium</button><button type="button" data-filter="engine" data-value="firefox" aria-pressed="false">Firefox</button><button type="button" data-filter="engine" data-value="webkit" aria-pressed="false">WebKit</button>
<span>Size</span><button type="button" data-filter="size" data-value="all" aria-pressed="true">All</button><button type="button" data-filter="size" data-value="desktop" aria-pressed="false">Desktop</button><button type="button" data-filter="size" data-value="tablet" aria-pressed="false">Tablet</button><button type="button" data-filter="size" data-value="phone" aria-pressed="false">Phone</button>
</nav>
<p id="shown" role="status"></p>
<main class="grid">
${cards.join('\n')}
</main>
<script>
var want = { mode: 'all', size: 'all', engine: 'all' };
function apply() {
  var n = 0;
  document.querySelectorAll('.card').forEach(function (c) {
    var ok = (want.mode === 'all' || c.dataset.mode === want.mode) && (want.size === 'all' || c.dataset.size === want.size) && (want.engine === 'all' || c.dataset.engine === want.engine);
    c.hidden = !ok; if (ok) n++;
  });
  document.getElementById('shown').textContent = 'Showing ' + n + ' of ' + document.querySelectorAll('.card').length + ' screens.';
}
document.querySelectorAll('nav button').forEach(function (b) {
  b.addEventListener('click', function () {
    want[b.dataset.filter] = b.dataset.value;
    document.querySelectorAll('nav button[data-filter=' + b.dataset.filter + ']').forEach(function (o) { o.setAttribute('aria-pressed', String(o === b)); });
    apply();
  });
});
apply();
</script></body></html>
`;
const out = join(root, 'gallery');
mkdirSync(out, { recursive: true }); writeFileSync(join(out, 'index.html'), html);
console.log(`gallery: ${cards.length}/${total} screens, ${(html.length / 1048576).toFixed(1)} MB -> ${join(out, 'index.html')}`);

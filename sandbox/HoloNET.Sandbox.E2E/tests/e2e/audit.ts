import { expect, type Page } from '@playwright/test';
import AxeBuilder from '@axe-core/playwright';

// The layout rules of the UI test standard, checked by a machine on every screen. Each rule returns what is wrong, by element, so a failure says where to look.
// The page is never exempted: a failure is fixed in the page.
export const SPACING_SCALE = [0, 4, 8, 12, 16, 24, 32, 48];

export async function layoutFaults(page: Page): Promise<string[]> {
  return page.evaluate((scale) => {
    const faults: string[] = [];
    const px = (v: string) => parseFloat(v) || 0;
    const name = (e: Element) => e.tagName.toLowerCase() + (e.id ? '#' + e.id : '') + (e.className && typeof e.className === 'string' ? '.' + e.className.trim().split(/\s+/).join('.') : '') + ' "' + (e.textContent || '').trim().replace(/\s+/g, ' ').slice(0, 30) + '"';
    const shown = (e: Element) => {
      const r = e.getBoundingClientRect(); if (r.width <= 1 || r.height <= 1) return false;      // a visually hidden label (1px) is not on screen
      let child: Element | null = null;
      for (let n: Element | null = e; n; child = n, n = n.parentElement) {
        const c = getComputedStyle(n); if (c.display === 'none' || c.visibility === 'hidden' || +c.opacity === 0) return false;
        if (n.tagName === 'DETAILS' && !(n as HTMLDetailsElement).open && child && child.tagName !== 'SUMMARY') return false;      // a closed section shows only its summary
      }
      return true;
    };
    const all = Array.from(document.body.querySelectorAll('*')).filter(e => shown(e) && !(e instanceof SVGElement && e.tagName !== 'text' && e.tagName !== 'svg'));

    // 1. Sideways scrolling.
    if (document.documentElement.scrollWidth > window.innerWidth) faults.push(`sideways scrolling: the page is ${document.documentElement.scrollWidth}px wide in a ${window.innerWidth}px window`);
    for (const e of all) {
      const r = e.getBoundingClientRect(); if (r.right <= window.innerWidth + 1 && r.left >= -1) continue;
      let clipped = false; for (let n = e.parentElement; n; n = n.parentElement) if (getComputedStyle(n).overflowX !== 'visible') clipped = true;
      if (!clipped) faults.push(`sideways scrolling: ${name(e)} reaches ${Math.round(r.right)}px in a ${window.innerWidth}px window`);
    }

    // 2. Cut-off text: content wider or taller than its box when the box clips it, a scrolling box that cannot be reached by keyboard, or a placeholder wider than its field.
    for (const e of all) {
      const c = getComputedStyle(e);
      if (e instanceof HTMLInputElement) {
        if (e.placeholder && !e.value) { const g = document.createElement('canvas').getContext('2d')!; g.font = c.font; const w = g.measureText(e.placeholder).width; if (w > e.clientWidth - px(c.paddingLeft) - px(c.paddingRight)) faults.push(`cut-off text: the placeholder of ${name(e)} is ${Math.round(w)}px wide in a ${e.clientWidth - px(c.paddingLeft) - px(c.paddingRight)}px field`); }
        continue;
      }
      if (e instanceof SVGElement) continue;
      const clips = (o: string) => o === 'hidden' || o === 'clip';
      if (e.scrollWidth > e.clientWidth + 1 && clips(c.overflowX)) faults.push(`cut-off text: ${name(e)} is clipped sideways`);
      if (e.scrollHeight > e.clientHeight + 1 && clips(c.overflowY)) faults.push(`cut-off text: ${name(e)} is clipped at the bottom`);
      if (c.textOverflow === 'ellipsis' && e.scrollWidth > e.clientWidth + 1) faults.push(`cut-off text: ${name(e)} ends in an ellipsis`);
      const scrolls = c.overflowX === 'auto' || c.overflowX === 'scroll' || c.overflowY === 'auto' || c.overflowY === 'scroll';
      if (scrolls && e.scrollWidth > e.clientWidth + 1) faults.push(`cut-off text: ${name(e)} scrolls sideways`);
      if (scrolls && e.scrollHeight > e.clientHeight + 1 && e.getAttribute('tabindex') !== '0') faults.push(`cut-off text: ${name(e)} scrolls but the keyboard cannot reach it`);
    }

    // 3. Overlapping text: the line boxes of two different pieces of text may not cross.
    const lines: { el: Element; r: DOMRect }[] = [];
    const walker = document.createTreeWalker(document.body, NodeFilter.SHOW_TEXT);
    for (let n = walker.nextNode(); n; n = walker.nextNode()) {
      const p = n.parentElement!; if (!n.textContent!.trim() || !shown(p) || ['SCRIPT', 'STYLE'].includes(p.tagName)) continue;
      const range = document.createRange(); range.selectNodeContents(n);
      for (const raw of Array.from(range.getClientRects())) {
        // Only the part of a line that is on screen counts: text scrolled out of a box is clipped by it, not overlapping what is beside it.
        let left = raw.left, right = raw.right, top = raw.top, bottom = raw.bottom;
        for (let a: Element | null = p; a && a !== document.body; a = a.parentElement) {
          const ac = getComputedStyle(a); if (ac.overflowX === 'visible' && ac.overflowY === 'visible') continue;
          const ar = a.getBoundingClientRect(); left = Math.max(left, ar.left); right = Math.min(right, ar.right); top = Math.max(top, ar.top); bottom = Math.min(bottom, ar.bottom);
        }
        if (right - left > 1 && bottom - top > 1) lines.push({ el: p, r: new DOMRect(left, top, right - left, bottom - top) });
      }
    }
    for (let i = 0; i < lines.length; i++) for (let j = i + 1; j < lines.length; j++) {
      const a = lines[i], b = lines[j]; if (a.el === b.el) continue;
      const w = Math.min(a.r.right, b.r.right) - Math.max(a.r.left, b.r.left), h = Math.min(a.r.bottom, b.r.bottom) - Math.max(a.r.top, b.r.top);
      if (w > 2 && h > 3) faults.push(`overlapping text: ${name(a.el)} and ${name(b.el)}`);
    }

    // 4. Touch targets, and 5. the gap between neighbours. Every control a person can press or reach by keyboard.
    const interactive = all.filter(e => e.matches('a[href],button,input:not([type=hidden]),select,textarea,summary,[role=tab],[tabindex="0"]'));
    for (const e of interactive) {
      const r = e.getBoundingClientRect();
      if (r.width < 44 - 0.5 || r.height < 44 - 0.5) faults.push(`touch target: ${name(e)} is ${Math.round(r.width)}x${Math.round(r.height)}px, under 44`);
    }
    for (let i = 0; i < interactive.length; i++) for (let j = i + 1; j < interactive.length; j++) {
      const a = interactive[i], b = interactive[j]; if (a.contains(b) || b.contains(a)) continue;
      const ra = a.getBoundingClientRect(), rb = b.getBoundingClientRect();
      const dx = Math.max(ra.left - rb.right, rb.left - ra.right), dy = Math.max(ra.top - rb.bottom, rb.top - ra.bottom);
      const gap = dx > 0 && dy > 0 ? Math.hypot(dx, dy) : Math.max(dx, dy);
      if (gap < 8 - 0.5) faults.push(`spacing: ${name(a)} and ${name(b)} are ${gap < 0 ? 'overlapping' : Math.round(gap) + 'px apart'}, under 8`);
    }

    // 6. Padding of buttons, inputs, selects, cards and panels.
    for (const e of all.filter(e => e.matches('button,input,select,textarea,.card,.panel,.wait,.where,pre,.tab,.chip,.status,.linkbtn'))) {
      const c = getComputedStyle(e);
      for (const side of ['Top', 'Right', 'Bottom', 'Left'] as const) { const v = px((c as any)['padding' + side]); if (v < 12 - 0.01) faults.push(`padding: ${name(e)} has ${v}px padding-${side.toLowerCase()}, under 12`); }
    }

    // 7. Text size and 8. line height, for every piece of text including the text inside fields and buttons.
    const textBoxes = new Set<Element>();
    for (const l of lines) textBoxes.add(l.el);
    for (const e of all) if (e instanceof HTMLInputElement || e instanceof HTMLSelectElement || e instanceof HTMLTextAreaElement) textBoxes.add(e);
    for (const e of textBoxes) {
      const c = getComputedStyle(e);
      if (e instanceof SVGElement) { const scale = (e as SVGGraphicsElement).getScreenCTM()?.a ?? 1; const size = px(c.fontSize) * scale; if (size < 16 - 0.1) faults.push(`text size: ${name(e)} is ${size.toFixed(1)}px on screen, under 16`); continue; }
      const size = px(c.fontSize); if (size < 16 - 0.01) faults.push(`text size: ${name(e)} is ${size}px, under 16`);
      const lh = c.lineHeight === 'normal' ? size * 1.2 : px(c.lineHeight);
      if (lh / size < 1.4 - 0.001) faults.push(`line height: ${name(e)} is ${(lh / size).toFixed(2)} times its size, under 1.4`);
    }

    // 9. The one spacing scale: every padding, vertical margin and gap is a value of it.
    for (const e of all) {
      const c = getComputedStyle(e);
      const side = (['paddingTop', 'paddingRight', 'paddingBottom', 'paddingLeft', 'marginTop', 'marginBottom', 'rowGap', 'columnGap'] as const);
      for (const k of side) { const v = px((c as any)[k]); if (!scale.includes(v)) faults.push(`spacing scale: ${name(e)} has ${k} ${v}px, not on the 4/8/12/16/24/32/48 scale`); }
      for (const k of ['marginLeft', 'marginRight'] as const) { const v = px((c as any)[k]); if (v <= 48 && v > 0 && !scale.includes(v)) faults.push(`spacing scale: ${name(e)} has ${k} ${v}px, not on the scale`); }
    }

    // 10. Busy markers must be complete: a button marked busy is disabled and shows a spinner; a visible wait panel has one too.
    for (const b of document.querySelectorAll('[aria-busy=true]')) {
      if (!(b as HTMLButtonElement).disabled) faults.push(`busy: ${name(b)} is busy but not disabled`);
      if (!b.querySelector('.spin')) faults.push(`busy: ${name(b)} is busy but shows no spinner`);
    }
    const w = document.getElementById('wait'); if (w && !w.hidden && !w.classList.contains('done') && !w.querySelector('.spin')) faults.push('busy: the wait panel shows no spinner');
    return Array.from(new Set(faults));
  }, SPACING_SCALE);
}

export async function axeFaults(page: Page): Promise<string[]> {
  const r = await new AxeBuilder({ page }).analyze();
  return r.violations.map(v => `axe ${v.id} (${v.impact}): ${v.help} - ${v.nodes.slice(0, 3).map(n => n.target.join(' ')).join(' | ')}`);
}

/** Fails (softly, so one run lists every fault on every screen) on any layout or accessibility fault. */
export async function auditScreen(page: Page, screen: string) {
  expect.soft(await layoutFaults(page), `${screen}: layout faults`).toEqual([]);
  expect.soft(await axeFaults(page), `${screen}: accessibility violations`).toEqual([]);
}

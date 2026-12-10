import type { ContentRequest, ExtractResult } from './messages';
import { extract, rangeOf, domPoint, caret, selection, Mapped } from './extract';

/**
 * Injected into the page on demand (toolbar, menu or shortcut, under activeTab). Reads the page into
 * blocks (extract.ts), keeps where each block's text lives in the DOM, and paints the chunk and word being read with
 * the CSS Custom Highlight API, which marks text without changing the page.
 */

const w = window as unknown as { __wtts?: boolean };
if (!w.__wtts) {
  w.__wtts = true;
  install();
}

function install(): void {
  let mapped: Mapped[] = [];
  const style = document.createElement('style');
  style.textContent = '::highlight(wtts-chunk){background-color:rgba(255,196,0,.22)}::highlight(wtts-word){background-color:rgba(255,196,0,.85);color:#1e1e1e}';
  (document.head ?? document.documentElement).appendChild(style);

  chrome.runtime.onMessage.addListener((m: ContentRequest, _sender, reply) => {
    switch (m.type) {
      case 'wtts-extract': {
        mapped = extract();
        const r: ExtractResult = { blocks: mapped.map((x) => x.block), title: document.title, url: location.href };
        reply(r);
        return;
      }
      case 'wtts-caret':
        reply(caret(mapped));
        return;
      case 'wtts-selection':
        reply(selection(mapped));
        return;
      case 'wtts-mark':
        paint('wtts-chunk', rangeOf(mapped, m.block, m.start, m.end), m.scroll);
        CSS.highlights.delete('wtts-word');
        reply(true);
        return;
      case 'wtts-word':
        paint('wtts-word', rangeOf(mapped, m.block, m.start, m.end), false);
        reply(true);
        return;
      case 'wtts-set-caret': {
        const at = domPoint(mapped, m.block, m.offset);
        if (at) window.getSelection()?.collapse(at.node, at.offset);
        reply(true);
        return;
      }
      case 'wtts-clear':
        CSS.highlights.delete('wtts-chunk');
        CSS.highlights.delete('wtts-word');
        reply(true);
        return;
    }
  });
}

/* ---------- painting ---------- */

function paint(name: string, range: Range | undefined, scroll: boolean): void {
  if (!range) {
    CSS.highlights.delete(name);
    return;
  }
  CSS.highlights.set(name, new Highlight(range));
  if (!scroll) return;
  const rect = range.getBoundingClientRect();
  const h = window.innerHeight || document.documentElement.clientHeight;
  if (rect.top < 0 || rect.bottom > h) {
    window.scrollBy({ top: rect.top - h / 3, behavior: 'smooth' });
  }
}

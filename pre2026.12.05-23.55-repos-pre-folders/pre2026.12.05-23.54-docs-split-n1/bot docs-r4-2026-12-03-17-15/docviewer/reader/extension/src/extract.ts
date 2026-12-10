import type { Block, Point, SelectionResult } from './messages';

/** Reads the page into blocks and maps offsets in each block's text back to DOM positions. */

/** A run of a block's src: a text node's characters, or a separator the page does not contain (node undefined). */
export interface Seg {
  node?: Text;
  start: number;
  end: number;
}

export interface Mapped {
  block: Block;
  segs: Seg[];
  container: Element;
}

const SKIP = new Set(['SCRIPT', 'STYLE', 'NOSCRIPT', 'TEMPLATE', 'TEXTAREA', 'INPUT', 'SELECT', 'OPTION', 'BUTTON', 'SVG', 'CANVAS', 'IFRAME', 'OBJECT', 'MATH']);
const LANDMARK_SKIP = 'nav, aside, footer, [role="navigation"], [role="banner"], [role="contentinfo"], [role="complementary"], [aria-hidden="true"], body > header';
const ROOTS = ['.markdown-body', 'article', 'main', '[role="main"]', '#content', '#main'];

/* ---------- extraction ---------- */

function articleRoot(): Element {
  for (const sel of ROOTS) {
    const el = document.querySelector(sel);
    if (el && (el.textContent ?? '').trim().length > 200) return el;
  }
  return document.body;
}

/** A raw text or Markdown file shown by the browser: one <pre> holding the whole file. */
function rawTextPre(): HTMLPreElement | undefined {
  const ct = document.contentType || '';
  if (ct.startsWith('text/html') || ct.includes('xml')) return undefined;
  const pre = document.body?.querySelector(':scope > pre');
  return pre instanceof HTMLPreElement ? pre : undefined;
}

function isBlockLevel(el: Element, cache: Map<Element, boolean>): boolean {
  let v = cache.get(el);
  if (v === undefined) {
    const d = getComputedStyle(el).display;
    v = !(d.startsWith('inline') || d === 'contents' || d === 'ruby' || d === 'none');
    cache.set(el, v);
  }
  return v;
}

function codeLanguage(pre: Element): string {
  const classes: string[] = [];
  for (let el: Element | null = pre.querySelector('code') ?? pre; el && classes.length < 12; el = el.parentElement) {
    classes.push(el.className && typeof el.className === 'string' ? el.className : '');
    if (el === pre.parentElement?.parentElement) break;
  }
  if (pre.parentElement) classes.push(String(pre.parentElement.className || ''));
  const m = /(?:language|lang|highlight-source|highlight)-([\w#+-]+)/i.exec(classes.join(' '));
  const id = (m?.[1] ?? '').toLowerCase();
  const map: Record<string, string> = {
    cs: 'csharp', csharp: 'csharp', 'c#': 'csharp',
    ts: 'typescript', typescript: 'typescript', tsx: 'typescriptreact',
    js: 'javascript', javascript: 'javascript', jsx: 'javascriptreact', mjs: 'javascript', cjs: 'javascript',
  };
  return map[id] ?? '';
}

export function extract(): Mapped[] {
  const pre = rawTextPre();
  if (pre) {
    const node = pre.firstChild;
    if (node instanceof Text) {
      return [{ block: { kind: 'markdown', src: node.data }, segs: [{ node, start: 0, end: node.data.length }], container: pre }];
    }
  }
  const root = articleRoot();
  const blockCache = new Map<Element, boolean>();
  const skipCache = new Map<Element, boolean>();
  const out: Mapped[] = [];
  let cur: Mapped | undefined;
  let curCell: Element | undefined;
  const walker = document.createTreeWalker(root, NodeFilter.SHOW_TEXT | NodeFilter.SHOW_ELEMENT, {
    acceptNode: (n) => (n.nodeType === Node.TEXT_NODE || n.nodeName === 'BR' ? NodeFilter.FILTER_ACCEPT : NodeFilter.FILTER_SKIP),
  });

  for (let n = walker.nextNode(); n; n = walker.nextNode()) {
    const parent = n.nodeType === Node.TEXT_NODE ? n.parentElement : (n as Element);
    if (!parent || skipped(parent, root, skipCache)) continue;
    const { container, cell } = containerOf(parent, root, blockCache);
    if (n.nodeName === 'BR') {
      // A line break inside the block being read: a newline in code, a space in prose.
      if (cur && cur.container === container && cur.segs.length > 0) addVirtual(cur, cur.block.kind === 'code' ? '\n' : ' ');
      continue;
    }
    const t = n as Text;
    const blank = !/\S/.test(t.data);
    if (!cur || cur.container !== container) {
      if (blank) continue;
      cur = startBlock(container);
      curCell = undefined;
      out.push(cur);
    }
    if (blank && cur.block.kind !== 'code' && /\s$/.test(cur.block.src)) continue;
    if (cur.block.kind === 'row' && cell !== curCell) {
      if (curCell) addVirtual(cur, ' | ');
      curCell = cell;
      cur.block.cells!.push({ start: cur.block.src.length, end: cur.block.src.length });
    }
    const start = cur.block.src.length;
    cur.block.src += t.data;
    cur.segs.push({ node: t, start, end: cur.block.src.length });
    if (cur.block.kind === 'row') cur.block.cells![cur.block.cells!.length - 1].end = cur.block.src.length;
  }

  const kept = out.filter((m) => /\S/.test(m.block.src));
  addTableHeaders(kept);
  return kept;
}

/** The block an element's text belongs to: inside <pre>, the <pre>; in a table cell, its row; else the nearest block-level ancestor. */
function containerOf(el: Element, root: Element, cache: Map<Element, boolean>): { container: Element; cell?: Element } {
  const pre = el.closest('pre');
  if (pre && root.contains(pre)) return { container: pre };
  const td = el.closest('td, th');
  if (td && td.parentElement && root.contains(td)) return { container: td.parentElement, cell: td };
  let c: Element = el;
  while (c !== root && !isBlockLevel(c, cache)) c = c.parentElement ?? root;
  return { container: c };
}

function skipped(el: Element, root: Element, cache: Map<Element, boolean>): boolean {
  const have = cache.get(el);
  if (have !== undefined) return have;
  let v = false;
  for (let e: Element | null = el; e && e !== root.parentElement; e = e.parentElement) {
    if (SKIP.has(e.tagName.toUpperCase())) {
      v = true;
      break;
    }
  }
  if (!v && el.closest(LANDMARK_SKIP) && !root.closest(LANDMARK_SKIP)) v = true;
  if (!v && typeof el.checkVisibility === 'function') v = !el.checkVisibility({ visibilityProperty: true } as CheckVisibilityOptions);
  cache.set(el, v);
  return v;
}

function startBlock(container: Element): Mapped {
  const tag = container.tagName.toUpperCase();
  let block: Block;
  if (tag === 'PRE') block = { kind: 'code', src: '', lang: codeLanguage(container) };
  else if (/^H[1-6]$/.test(tag)) block = { kind: 'heading', src: '' };
  else if (tag === 'TR') block = { kind: 'row', src: '', cells: [] };
  else if (container.closest('blockquote')) block = { kind: 'quote', src: '' };
  else block = { kind: 'prose', src: '' };
  return { block, segs: [], container };
}

function addVirtual(m: Mapped, text: string): void {
  const start = m.block.src.length;
  m.block.src += text;
  m.segs.push({ start, end: m.block.src.length });
}

/** Rows of a table under a header row carry the header texts; the header row is marked. */
function addTableHeaders(blocks: Mapped[]): void {
  const headers = new Map<Element, string[]>();
  for (const m of blocks) {
    if (m.block.kind !== 'row') continue;
    const table = m.container.closest('table');
    if (!table) continue;
    const tr = m.container as HTMLTableRowElement;
    const isHeader = tr.parentElement?.tagName === 'THEAD' || (tr.cells.length > 0 && Array.from(tr.cells).every((c) => c.tagName === 'TH'));
    if (isHeader && !headers.has(table)) {
      headers.set(table, (m.block.cells ?? []).map((c) => m.block.src.slice(c.start, c.end).replace(/\s+/g, ' ').trim()));
      m.block.headerRow = true;
      continue;
    }
    const h = headers.get(table);
    if (h) m.block.header = h;
  }
}

/* ---------- positions ---------- */

export function rangeOf(mapped: Mapped[], block: number, start: number, end: number): Range | undefined {
  const a = domPoint(mapped, block, start, 'forward');
  const b = domPoint(mapped, block, end, 'backward');
  if (!a || !b) return undefined;
  const r = document.createRange();
  try {
    r.setStart(a.node, a.offset);
    r.setEnd(b.node, b.offset);
  } catch {
    return undefined;
  }
  return r;
}

/** The text node and offset for an offset into a block's src, moving off separators the page does not contain. */
export function domPoint(mapped: Mapped[], block: number, offset: number, lean: 'forward' | 'backward' = 'forward'): { node: Text; offset: number } | undefined {
  const m = mapped[block];
  if (!m) return undefined;
  const real = m.segs.filter((s) => s.node && s.node.isConnected);
  if (real.length === 0) return undefined;
  for (const s of real) {
    if (offset >= s.start && offset <= s.end) return { node: s.node!, offset: offset - s.start };
  }
  if (lean === 'forward') {
    const s = real.find((x) => x.start >= offset) ?? real[real.length - 1];
    return { node: s.node!, offset: s.start >= offset ? 0 : s.end - s.start };
  }
  const before = real.filter((x) => x.end <= offset);
  const s = before[before.length - 1] ?? real[0];
  return { node: s.node!, offset: s.end <= offset ? s.end - s.start : 0 };
}

/** The block and offset of a DOM position, or the first block after it. */
function pointOf(mapped: Mapped[], node: Node, offset: number): Point | undefined {
  for (let b = 0; b < mapped.length; b++) {
    for (const s of mapped[b].segs) {
      if (s.node === node) return { block: b, offset: s.start + Math.min(offset, s.end - s.start) };
    }
  }
  let target = node;
  if (node.nodeType === Node.ELEMENT_NODE && node.childNodes[offset]) target = node.childNodes[offset];
  for (let b = 0; b < mapped.length; b++) {
    const c = mapped[b].container;
    if (c === target || c.contains(target)) return { block: b, offset: 0 };
    if (target.compareDocumentPosition(c) & Node.DOCUMENT_POSITION_FOLLOWING) return { block: b, offset: 0 };
  }
  return undefined;
}

export function caret(mapped: Mapped[]): Point | null {
  const sel = window.getSelection();
  if (!sel || sel.rangeCount === 0) return null;
  const r = sel.getRangeAt(0);
  return pointOf(mapped, r.startContainer, r.startOffset) ?? null;
}

export function selection(mapped: Mapped[]): SelectionResult {
  const sel = window.getSelection();
  if (!sel || sel.rangeCount === 0 || sel.isCollapsed) return {};
  const r = sel.getRangeAt(0);
  const from = pointOf(mapped, r.startContainer, r.startOffset);
  let to = pointOf(mapped, r.endContainer, r.endOffset);
  if (from && to && to.block < from.block) to = from;
  return { from, to };
}

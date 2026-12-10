"use strict";
(() => {
  // src/extract.ts
  var SKIP = /* @__PURE__ */ new Set(["SCRIPT", "STYLE", "NOSCRIPT", "TEMPLATE", "TEXTAREA", "INPUT", "SELECT", "OPTION", "BUTTON", "SVG", "CANVAS", "IFRAME", "OBJECT", "MATH"]);
  var LANDMARK_SKIP = 'nav, aside, footer, [role="navigation"], [role="banner"], [role="contentinfo"], [role="complementary"], [aria-hidden="true"], body > header';
  var ROOTS = [".markdown-body", "article", "main", '[role="main"]', "#content", "#main"];
  function articleRoot() {
    for (const sel of ROOTS) {
      const el = document.querySelector(sel);
      if (el && (el.textContent ?? "").trim().length > 200) return el;
    }
    return document.body;
  }
  function rawTextPre() {
    const ct = document.contentType || "";
    if (ct.startsWith("text/html") || ct.includes("xml")) return void 0;
    const pre = document.body?.querySelector(":scope > pre");
    return pre instanceof HTMLPreElement ? pre : void 0;
  }
  function isBlockLevel(el, cache) {
    let v = cache.get(el);
    if (v === void 0) {
      const d = getComputedStyle(el).display;
      v = !(d.startsWith("inline") || d === "contents" || d === "ruby" || d === "none");
      cache.set(el, v);
    }
    return v;
  }
  function codeLanguage(pre) {
    const classes = [];
    for (let el = pre.querySelector("code") ?? pre; el && classes.length < 12; el = el.parentElement) {
      classes.push(el.className && typeof el.className === "string" ? el.className : "");
      if (el === pre.parentElement?.parentElement) break;
    }
    if (pre.parentElement) classes.push(String(pre.parentElement.className || ""));
    const m = /(?:language|lang|highlight-source|highlight)-([\w#+-]+)/i.exec(classes.join(" "));
    const id = (m?.[1] ?? "").toLowerCase();
    const map = {
      cs: "csharp",
      csharp: "csharp",
      "c#": "csharp",
      ts: "typescript",
      typescript: "typescript",
      tsx: "typescriptreact",
      js: "javascript",
      javascript: "javascript",
      jsx: "javascriptreact",
      mjs: "javascript",
      cjs: "javascript"
    };
    return map[id] ?? "";
  }
  function extract() {
    const pre = rawTextPre();
    if (pre) {
      const node = pre.firstChild;
      if (node instanceof Text) {
        return [{ block: { kind: "markdown", src: node.data }, segs: [{ node, start: 0, end: node.data.length }], container: pre }];
      }
    }
    const root = articleRoot();
    const blockCache = /* @__PURE__ */ new Map();
    const skipCache = /* @__PURE__ */ new Map();
    const out = [];
    let cur;
    let curCell;
    const walker = document.createTreeWalker(root, NodeFilter.SHOW_TEXT | NodeFilter.SHOW_ELEMENT, {
      acceptNode: (n) => n.nodeType === Node.TEXT_NODE || n.nodeName === "BR" ? NodeFilter.FILTER_ACCEPT : NodeFilter.FILTER_SKIP
    });
    for (let n = walker.nextNode(); n; n = walker.nextNode()) {
      const parent = n.nodeType === Node.TEXT_NODE ? n.parentElement : n;
      if (!parent || skipped(parent, root, skipCache)) continue;
      const { container, cell } = containerOf(parent, root, blockCache);
      if (n.nodeName === "BR") {
        if (cur && cur.container === container && cur.segs.length > 0) addVirtual(cur, cur.block.kind === "code" ? "\n" : " ");
        continue;
      }
      const t = n;
      const blank = !/\S/.test(t.data);
      if (!cur || cur.container !== container) {
        if (blank) continue;
        cur = startBlock(container);
        curCell = void 0;
        out.push(cur);
      }
      if (blank && cur.block.kind !== "code" && /\s$/.test(cur.block.src)) continue;
      if (cur.block.kind === "row" && cell !== curCell) {
        if (curCell) addVirtual(cur, " | ");
        curCell = cell;
        cur.block.cells.push({ start: cur.block.src.length, end: cur.block.src.length });
      }
      const start = cur.block.src.length;
      cur.block.src += t.data;
      cur.segs.push({ node: t, start, end: cur.block.src.length });
      if (cur.block.kind === "row") cur.block.cells[cur.block.cells.length - 1].end = cur.block.src.length;
    }
    const kept = out.filter((m) => /\S/.test(m.block.src));
    addTableHeaders(kept);
    return kept;
  }
  function containerOf(el, root, cache) {
    const pre = el.closest("pre");
    if (pre && root.contains(pre)) return { container: pre };
    const td = el.closest("td, th");
    if (td && td.parentElement && root.contains(td)) return { container: td.parentElement, cell: td };
    let c = el;
    while (c !== root && !isBlockLevel(c, cache)) c = c.parentElement ?? root;
    return { container: c };
  }
  function skipped(el, root, cache) {
    const have = cache.get(el);
    if (have !== void 0) return have;
    let v = false;
    for (let e = el; e && e !== root.parentElement; e = e.parentElement) {
      if (SKIP.has(e.tagName.toUpperCase())) {
        v = true;
        break;
      }
    }
    if (!v && el.closest(LANDMARK_SKIP) && !root.closest(LANDMARK_SKIP)) v = true;
    if (!v && typeof el.checkVisibility === "function") v = !el.checkVisibility({ visibilityProperty: true });
    cache.set(el, v);
    return v;
  }
  function startBlock(container) {
    const tag = container.tagName.toUpperCase();
    let block;
    if (tag === "PRE") block = { kind: "code", src: "", lang: codeLanguage(container) };
    else if (/^H[1-6]$/.test(tag)) block = { kind: "heading", src: "" };
    else if (tag === "TR") block = { kind: "row", src: "", cells: [] };
    else if (container.closest("blockquote")) block = { kind: "quote", src: "" };
    else block = { kind: "prose", src: "" };
    return { block, segs: [], container };
  }
  function addVirtual(m, text) {
    const start = m.block.src.length;
    m.block.src += text;
    m.segs.push({ start, end: m.block.src.length });
  }
  function addTableHeaders(blocks) {
    const headers = /* @__PURE__ */ new Map();
    for (const m of blocks) {
      if (m.block.kind !== "row") continue;
      const table = m.container.closest("table");
      if (!table) continue;
      const tr = m.container;
      const isHeader = tr.parentElement?.tagName === "THEAD" || tr.cells.length > 0 && Array.from(tr.cells).every((c) => c.tagName === "TH");
      if (isHeader && !headers.has(table)) {
        headers.set(table, (m.block.cells ?? []).map((c) => m.block.src.slice(c.start, c.end).replace(/\s+/g, " ").trim()));
        m.block.headerRow = true;
        continue;
      }
      const h = headers.get(table);
      if (h) m.block.header = h;
    }
  }
  function rangeOf(mapped, block, start, end) {
    const a = domPoint(mapped, block, start, "forward");
    const b = domPoint(mapped, block, end, "backward");
    if (!a || !b) return void 0;
    const r = document.createRange();
    try {
      r.setStart(a.node, a.offset);
      r.setEnd(b.node, b.offset);
    } catch {
      return void 0;
    }
    return r;
  }
  function domPoint(mapped, block, offset, lean = "forward") {
    const m = mapped[block];
    if (!m) return void 0;
    const real = m.segs.filter((s2) => s2.node && s2.node.isConnected);
    if (real.length === 0) return void 0;
    for (const s2 of real) {
      if (offset >= s2.start && offset <= s2.end) return { node: s2.node, offset: offset - s2.start };
    }
    if (lean === "forward") {
      const s2 = real.find((x) => x.start >= offset) ?? real[real.length - 1];
      return { node: s2.node, offset: s2.start >= offset ? 0 : s2.end - s2.start };
    }
    const before = real.filter((x) => x.end <= offset);
    const s = before[before.length - 1] ?? real[0];
    return { node: s.node, offset: s.end <= offset ? s.end - s.start : 0 };
  }
  function pointOf(mapped, node, offset) {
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
    return void 0;
  }
  function caret(mapped) {
    const sel = window.getSelection();
    if (!sel || sel.rangeCount === 0) return null;
    const r = sel.getRangeAt(0);
    return pointOf(mapped, r.startContainer, r.startOffset) ?? null;
  }
  function selection(mapped) {
    const sel = window.getSelection();
    if (!sel || sel.rangeCount === 0 || sel.isCollapsed) return {};
    const r = sel.getRangeAt(0);
    const from = pointOf(mapped, r.startContainer, r.startOffset);
    let to = pointOf(mapped, r.endContainer, r.endOffset);
    if (from && to && to.block < from.block) to = from;
    return { from, to };
  }

  // src/content.ts
  var w = window;
  if (!w.__wtts) {
    w.__wtts = true;
    install();
  }
  function install() {
    let mapped = [];
    const style = document.createElement("style");
    style.textContent = "::highlight(wtts-chunk){background-color:rgba(255,196,0,.22)}::highlight(wtts-word){background-color:rgba(255,196,0,.85);color:#1e1e1e}";
    (document.head ?? document.documentElement).appendChild(style);
    chrome.runtime.onMessage.addListener((m, _sender, reply) => {
      switch (m.type) {
        case "wtts-extract": {
          mapped = extract();
          const r = { blocks: mapped.map((x) => x.block), title: document.title, url: location.href };
          reply(r);
          return;
        }
        case "wtts-caret":
          reply(caret(mapped));
          return;
        case "wtts-selection":
          reply(selection(mapped));
          return;
        case "wtts-mark":
          paint("wtts-chunk", rangeOf(mapped, m.block, m.start, m.end), m.scroll);
          CSS.highlights.delete("wtts-word");
          reply(true);
          return;
        case "wtts-word":
          paint("wtts-word", rangeOf(mapped, m.block, m.start, m.end), false);
          reply(true);
          return;
        case "wtts-set-caret": {
          const at = domPoint(mapped, m.block, m.offset);
          if (at) window.getSelection()?.collapse(at.node, at.offset);
          reply(true);
          return;
        }
        case "wtts-clear":
          CSS.highlights.delete("wtts-chunk");
          CSS.highlights.delete("wtts-word");
          reply(true);
          return;
      }
    });
  }
  function paint(name, range, scroll) {
    if (!range) {
      CSS.highlights.delete(name);
      return;
    }
    CSS.highlights.set(name, new Highlight(range));
    if (!scroll) return;
    const rect = range.getBoundingClientRect();
    const h = window.innerHeight || document.documentElement.clientHeight;
    if (rect.top < 0 || rect.bottom > h) {
      window.scrollBy({ top: rect.top - h / 3, behavior: "smooth" });
    }
  }
})();

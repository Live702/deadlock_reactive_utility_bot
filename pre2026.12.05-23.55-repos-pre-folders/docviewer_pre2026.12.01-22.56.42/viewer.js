"use strict";
/* docviewer: open a folder of Markdown, parse the header block and RM tags, show an index, search and rendered pages.
   No dependencies, no network, no build step. Files are read in this tab only. */

var docs = [];            // {path, name, text, head, tags, body, kind, stamp, theme, lower}
var byName = {};          // lookup for wiki links and relative links: lowercase name without .md, and lowercase path
var current = null;
var fromSrc = false;     // true when the folder came from ?src=
var $ = function (id) { return document.getElementById(id); };

/* ---------- parsing ---------- */

var NAME_RE = /^(\d{4}\.\d{2}\.\d{2}-\d{2}\.\d{2})_([a-z][a-z-]*)_(.+)\.md$/i;

function parseDoc(path, text) {
  text = text.replace(/^﻿/, "").replace(/\r\n?/g, "\n");
  var lines = text.split("\n"), i = 0, head = {}, order = [], tags = {}, tagOrder = [];
  // header: leading "**Key:** value" lines (blank lines tolerated), then an optional fenced tags block
  while (i < lines.length) {
    var m = /^\*\*([^:*]+):\*\*\s*(.*)$/.exec(lines[i]);
    if (m) { head[m[1].trim()] = m[2].trim(); order.push(m[1].trim()); i++; }
    else if (lines[i].trim() === "" && order.length) i++;
    else break;
  }
  if (order.length && /^```\s*tags\s*$/.test(lines[i] || "")) {
    i++;
    while (i < lines.length && !/^```\s*$/.test(lines[i])) {
      var t = /^\s*([A-Za-z0-9_.\-]+)\s*:\s*(.*)$/.exec(lines[i]);
      if (t) { tags[t[1]] = t[2].trim(); tagOrder.push(t[1]); }
      i++;
    }
    i++;
  }
  var hasHeader = order.length > 0;
  var body = hasHeader ? lines.slice(i).join("\n") : text;
  var base = path.split("/").pop();
  var nm = NAME_RE.exec(base);
  var d = {
    path: path, name: base.replace(/\.md$/i, ""), text: text, head: head, headOrder: order, tags: tags, tagOrder: tagOrder,
    body: body, hasHeader: hasHeader,
    stamp: nm ? nm[1] : "", kind: nm ? nm[2].toLowerCase() : (tags["RM.doc.kind"] || ""), theme: nm ? nm[3] : base.replace(/\.md$/i, "")
  };
  d.lower = (path + "\n" + order.map(function (k) { return k + " " + head[k]; }).join("\n") + "\n" +
    tagOrder.map(function (k) { return k + " " + tags[k]; }).join("\n") + "\n" + body).toLowerCase();
  return d;
}

/* ---------- Markdown rendering (own small renderer; every character is escaped before markup is added) ---------- */

function esc(s) { return s.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;").replace(/"/g, "&quot;"); }

function safeHref(h) {
  h = h.trim();
  if (/^(https?:|mailto:)/i.test(h)) return h;
  if (/^[a-z][a-z0-9+.\-]*:/i.test(h)) return null;       // any other scheme (javascript:, data:, ...) is refused
  return h;
}

function linkTarget(h) {
  // relative link to a Markdown file in the opened folder?
  var p = h.split("#")[0];
  if (!p || !/\.md$/i.test(p)) return null;
  var dec;
  try { dec = decodeURIComponent(p); } catch (e) { dec = p; }
  var base = dec.split("/").pop().replace(/\.md$/i, "").toLowerCase();
  return byName[base] || null;
}

function inline(s) {
  var stash = [];
  s = s.replace(/(`+)([\s\S]*?[^`])\1(?!`)/g, function (_, a, c) { stash.push("<code>" + esc(c.trim()) + "</code>"); return "\u0000" + (stash.length - 1) + "\u0000"; });
  s = esc(s);
  s = s.replace(/\[\[([^\]\n|]+)(?:\|([^\]\n]+))?\]\]/g, function (_, n, label) {
    var key = n.trim().replace(/\.md$/i, "").toLowerCase(), hit = byName[key];
    return hit ? '<a href="#' + encodeURIComponent(hit.path) + '">' + (label || n) + "</a>" : '<a class="missing" title="no such document in this folder">' + (label || n) + "</a>";
  });
  s = s.replace(/\[([^\]\n]+)\]\(((?:[^()\s]|\([^()\s]*\))+)(?:\s+&quot;[^)]*&quot;)?\)/g, function (_, text, href) {
    href = href.replace(/&amp;/g, "&");
    var safe = safeHref(href);
    if (safe === null) return text;
    var hit = linkTarget(safe);
    if (hit) return '<a href="#' + encodeURIComponent(hit.path) + '">' + text + "</a>";
    if (/^#/.test(safe)) return '<a href="' + esc(safe) + '">' + text + "</a>";
    if (/^(https?:|mailto:)/i.test(safe)) return '<a href="' + esc(safe) + '" target="_blank" rel="noopener noreferrer">' + text + "</a>";
    return '<a class="missing" title="not found in this folder">' + text + "</a>";
  });
  s = s.replace(/\*\*([^*\n]+)\*\*/g, "<strong>$1</strong>").replace(/(^|[^*\w])\*([^*\n]+)\*(?![*\w])/g, "$1<em>$2</em>");
  s = s.replace(/(^|[^_\w])_([^_\n]+)_(?![_\w])/g, "$1<em>$2</em>").replace(/~~([^~\n]+)~~/g, "<del>$1</del>");
  return s.replace(/\u0000(\d+)\u0000/g, function (_, n) { return stash[+n]; });
}

function cells(row) { return row.replace(/^\s*\|/, "").replace(/\|\s*$/, "").split("|").map(function (c) { return c.trim(); }); }

function render(md) {
  var L = md.replace(/\r\n?/g, "\n").split("\n"), out = [], i = 0;
  function isBlockStart(l) { return /^(#{1,6}\s|```|>\s?|\s*([-*+]|\d+[.)])\s|\s*(-{3,}|\*{3,}|_{3,})\s*$)/.test(l); }
  while (i < L.length) {
    var l = L[i], m;
    if (/^\s*$/.test(l)) { i++; continue; }
    if ((m = /^```\s*([\w+-]*)\s*$/.exec(l))) {
      var buf = []; i++;
      while (i < L.length && !/^```\s*$/.test(L[i])) buf.push(L[i++]);
      i++; out.push("<pre><code>" + esc(buf.join("\n")) + "</code></pre>"); continue;
    }
    if ((m = /^(#{1,6})\s+(.*?)\s*#*\s*$/.exec(l))) {
      var n = m[1].length; out.push("<h" + n + ' id="' + esc(slug(m[2])) + '">' + inline(m[2]) + "</h" + n + ">"); i++; continue;
    }
    if (/^\s*(-{3,}|\*{3,}|_{3,})\s*$/.test(l)) { out.push("<hr>"); i++; continue; }
    if (/^>\s?/.test(l)) {
      var q = [];
      while (i < L.length && /^>\s?/.test(L[i])) q.push(L[i++].replace(/^>\s?/, ""));
      out.push("<blockquote>" + render(q.join("\n")) + "</blockquote>"); continue;
    }
    if (/^\s*\|.*\|\s*$/.test(l) && i + 1 < L.length && /^\s*\|?\s*:?-{2,}:?\s*(\|\s*:?-{2,}:?\s*)*\|?\s*$/.test(L[i + 1])) {
      var hdr = cells(l), rows = []; i += 2;
      while (i < L.length && /^\s*\|.*\|\s*$/.test(L[i])) rows.push(cells(L[i++]));
      out.push("<table><thead><tr>" + hdr.map(function (c) { return "<th>" + inline(c) + "</th>"; }).join("") + "</tr></thead><tbody>" +
        rows.map(function (r) { return "<tr>" + r.map(function (c) { return "<td>" + inline(c) + "</td>"; }).join("") + "</tr>"; }).join("") + "</tbody></table>");
      continue;
    }
    if ((m = /^(\s*)([-*+]|\d+[.)])\s+/.exec(l))) {
      var ordered = /\d/.test(m[2]), items = [], base = m[1].length;
      while (i < L.length) {
        var im = /^(\s*)([-*+]|\d+[.)])\s+(.*)$/.exec(L[i]);
        if (im && im[1].length <= base + 1) { items.push([im[3]]); i++; }
        else if (/^\s+\S/.test(L[i]) && items.length) { items[items.length - 1].push(L[i].trim()); i++; }
        else break;
      }
      // nested lists are kept as plain continuation text, one level of structure only
      out.push((ordered ? "<ol>" : "<ul>") + items.map(function (it) { return "<li>" + inline(it.join(" ")) + "</li>"; }).join("") + (ordered ? "</ol>" : "</ul>"));
      continue;
    }
    var p = [l]; i++;
    while (i < L.length && !/^\s*$/.test(L[i]) && !isBlockStart(L[i])) p.push(L[i++]);
    out.push("<p>" + inline(p.join(" ")) + "</p>");
  }
  return out.join("\n");
}

function hashPath() {
  var h = (location.hash || "").slice(1);
  try { return decodeURIComponent(h); } catch (e) { return h; }
}

function slug(s) { return s.toLowerCase().replace(/[^\w\s-]/g, "").trim().replace(/\s+/g, "-"); }

/* ---------- loading ---------- */

function setDocs(list) {
  docs = list.filter(function (d) { return d; }).sort(function (a, b) { return a.path < b.path ? -1 : 1; });
  byName = {};
  docs.forEach(function (d) { byName[d.name.toLowerCase()] = d; byName[d.path.toLowerCase().replace(/\.md$/, "")] = d; });
  $("q").disabled = !docs.length;
  $("q").value = "";
  buildIndex("");
  var want = hashPath(), hit = docs.filter(function (d) { return d.path === want; })[0];
  if (hit) show(hit); else if (docs.length) { var rd = pickReadme(); if (rd && fromSrc) show(rd); else showHome(); } else $("page").innerHTML = '<p class="err">No Markdown (.md) files found in that folder.</p>';
}

function readFileList(fileList) {
  var jobs = [].slice.call(fileList).filter(function (f) { return /\.md$/i.test(f.name); }).map(function (f) {
    var path = (f.webkitRelativePath || f.name).split("/"); if (path.length > 1) path = path.slice(1);
    return f.text().then(function (t) { return parseDoc(path.join("/"), t); });
  });
  return Promise.all(jobs).then(setDocs);
}

function walkDir(handle, prefix, acc) {
  var chain = Promise.resolve();
  return (async function () {
    for await (var entry of handle.values()) {
      if (entry.kind === "file" && /\.md$/i.test(entry.name)) {
        var f = await entry.getFile(); acc.push(parseDoc(prefix + entry.name, await f.text()));
      } else if (entry.kind === "directory" && entry.name[0] !== ".") await walkDir(entry, prefix + entry.name + "/", acc);
    }
    return acc;
  })();
}

$("pick").onclick = function () {
  if (window.showDirectoryPicker) {
    window.showDirectoryPicker().then(function (h) { return walkDir(h, "", []); }).then(setDocs).catch(function (e) { if (e && e.name !== "AbortError") $("page").innerHTML = '<p class="err">' + esc(String(e)) + "</p>"; });
  } else $("files").click();
};
$("files").onchange = function (e) { readFileList(e.target.files); };
$("sampleBtn").onclick = function () {
  var names = ["2026.01.05-09.00_spec_example-header.md", "2026.01.06-10.30_plan_example-plan.md", "2026.01.07-14.15_hints_example-hints.md"];
  Promise.all(names.map(function (n) { return fetch("sample/" + n).then(function (r) { if (!r.ok) throw new Error(n + ": " + r.status); return r.text(); }).then(function (t) { return parseDoc(n, t); }); }))
    .then(setDocs).catch(function () { $("page").innerHTML = '<p class="err">The sample loads only when this page is served over http (for example <code>python3 -m http.server</code> in this folder). Opened as a file, use "Open folder" and pick the sample folder.</p>'; });
};

/* ---------- index, search, pages ---------- */

function buildIndex(query) {
  var side = $("side"), terms = query.toLowerCase().split(/\s+/).filter(Boolean), res = [];
  docs.forEach(function (d) {
    var score = 0, ok = true;
    terms.forEach(function (t) {
      var k = t.indexOf(":"), field = null;
      if (k > 0 && /^(kind|tag|name)$/.test(t.slice(0, k))) { field = t.slice(0, k); t = t.slice(k + 1); }
      if (!t) return;
      var hit = 0;
      if (field === "kind") hit = d.kind.toLowerCase() === t ? 5 : 0;
      else if (field === "tag") hit = Object.keys(d.tags).some(function (x) { return (x + ":" + d.tags[x]).toLowerCase().indexOf(t) >= 0; }) ? 4 : 0;
      else if (field === "name") hit = d.name.toLowerCase().indexOf(t) >= 0 ? 6 : 0;
      else if (d.name.toLowerCase().indexOf(t) >= 0) hit = 6;
      else if (d.lower.indexOf(t) >= 0) hit = 1 + Math.min(3, d.lower.split(t).length - 1) * 0.2;
      if (!hit) ok = false; score += hit;
    });
    if (ok) res.push({ d: d, score: score });
  });
  $("count").textContent = res.length + " of " + docs.length + " documents";
  if (terms.length) res.sort(function (a, b) { return b.score - a.score || (a.d.path < b.d.path ? -1 : 1); });
  var html = "", lastKind = null;
  res.forEach(function (r) {
    var d = r.d, group = terms.length ? "" : (d.kind || "other");
    if (!terms.length && group !== lastKind) { html += '<div class="group">' + esc(group) + "</div>"; lastKind = group; }
    html += '<a class="item' + (current === d ? " on" : "") + '" href="#' + encodeURIComponent(d.path) + '">' + esc(d.theme || d.name) +
      "<small>" + esc([d.stamp, d.kind].filter(Boolean).join(" · ") || d.path) + "</small>" +
      (terms.length ? '<span class="snip">' + snippet(d, terms) + "</span>" : "") + "</a>";
  });
  side.innerHTML = html || '<p class="hint">' + (docs.length ? "Nothing matches." : "Open a folder of Markdown files.") + "</p>";
}

function snippet(d, terms) {
  var t = terms.map(function (x) { return x.replace(/^(kind|tag|name):/, ""); }).filter(Boolean)[0];
  if (!t) return "";
  var at = d.body.toLowerCase().indexOf(t);
  if (at < 0) return esc((d.head.Purpose || "").slice(0, 120));
  var s = d.body.slice(Math.max(0, at - 50), at + 90).replace(/\s+/g, " ");
  var re = new RegExp("(" + t.replace(/[.*+?^${}()|[\]\\]/g, "\\$&") + ")", "ig");
  return esc(s).replace(re, "<mark>$1</mark>");
}

function showHome() {
  current = null;
  var kinds = {};
  docs.forEach(function (d) { kinds[d.kind || "other"] = (kinds[d.kind || "other"] || 0) + 1; });
  var noHead = docs.filter(function (d) { return !d.hasHeader; }).length;
  $("page").innerHTML = "<h1>" + docs.length + " documents</h1><p>" + Object.keys(kinds).sort().map(function (k) { return esc(k) + ": " + kinds[k]; }).join(" · ") + "</p>" +
    (noHead ? "<p>" + noHead + " without a header block (shown as plain Markdown).</p>" : "") +
    "<p class=\"hint\">Search matches file names first, then header fields, tags and text. Prefixes: <code>kind:spec</code>, <code>tag:lifecycle</code>, <code>name:plan</code>.</p>";
}

function show(d) {
  current = d;
  var meta = "";
  if (d.hasHeader) {
    meta = '<div class="meta"><dl>' + d.headOrder.map(function (k) { return "<dt>" + esc(k) + "</dt><dd>" + inline(d.head[k]) + "</dd>"; }).join("") + "</dl>";
    if (d.tagOrder.length) meta += '<div class="tags">' + d.tagOrder.map(function (k) {
      return '<span class="tag" data-q="' + esc(k + ":" + d.tags[k]) + '"><b>' + esc(k) + "</b> " + esc(d.tags[k]) + "</span>";
    }).join("") + "</div>";
    meta += "</div>";
  }
  $("page").innerHTML = '<p class="hint">' + esc(d.path) + "</p>" + meta + render(d.body);
  window.scrollTo(0, 0);
  buildIndex($("q").value);
}

$("page").addEventListener("click", function (e) {
  var t = e.target.closest && e.target.closest(".tag");
  if (t) { $("q").value = "tag:" + t.getAttribute("data-q").split(":")[0]; buildIndex($("q").value); }
});
$("q").addEventListener("input", function () { buildIndex($("q").value); });
window.addEventListener("hashchange", function () {
  var want = hashPath(), hit = docs.filter(function (d) { return d.path === want; })[0];
  if (hit) show(hit);
});

/* ---------- opening a folder by URL: ?src=<same-origin folder> ---------- */

// Returns {ok, url} (a folder URL ending in "/", each segment percent-encoded) or {ok:false, why}.
function parseSrc(search) {
  var m = /(?:^|[?&])src=([^&]*)/.exec(search || "");
  if (!m) return { ok: false, why: "none" };
  var v;
  try { v = decodeURIComponent(m[1].replace(/\+/g, " ")); } catch (e) { return { ok: false, why: "malformed" }; }
  v = v.trim();
  if (!v) return { ok: false, why: "empty" };
  if (/^[a-z][a-z0-9+.\-]*:/i.test(v) || /^\/\//.test(v) || v.indexOf("\\") >= 0) return { ok: false, why: "not same-origin (scheme or host)" };
  var segs = v.split("/").filter(function (x, i, a) { return x !== "" || i === 0; });
  var url = segs.map(function (x) { return x === ".." || x === "." ? x : encodeURIComponent(x); }).join("/");
  if (url.slice(-1) !== "/") url += "/";
  return { ok: true, url: url };
}

// Reads an http.server style directory listing; returns [{name, dir}] with names decoded.
function parseListing(html) {
  var out = [], re = /href\s*=\s*"([^"]*)"/gi, m;
  while ((m = re.exec(html))) {
    var h = m[1].replace(/&amp;/g, "&");
    if (!h || /^[?#\/]/.test(h) || /^[a-z][a-z0-9+.\-]*:/i.test(h) || h === "../" || h === "./" || h === "..") continue;
    var d; try { d = decodeURIComponent(h); } catch (e) { d = h; }
    var dir = d.slice(-1) === "/";
    if (d.indexOf("/") !== d.length - 1 && d.indexOf("/") >= 0) continue;   // only direct children
    out.push({ name: dir ? d.slice(0, -1) : d, dir: dir });
  }
  return out;
}

function encPath(p) { return p.split("/").map(encodeURIComponent).join("/"); }

function listFolder(base, rel, depth, acc) {
  return fetch(base + encPath(rel)).then(function (r) { if (!r.ok) throw new Error(base + rel + ": " + r.status); return r.text(); }).then(function (html) {
    var items = parseListing(html), subs = [];
    items.forEach(function (it) {
      var pth = rel + it.name;
      if (it.dir) { if (depth < 8) subs.push(pth + "/"); }
      else if (/\.md$/i.test(it.name)) acc.push(pth);
    });
    return subs.reduce(function (p, sub) { return p.then(function () { return listFolder(base, sub, depth + 1, acc); }); }, Promise.resolve());
  });
}

function pickReadme() {
  var r = docs.filter(function (d) { return /^00_readme\.md$/i.test(d.path); })[0] || docs.filter(function (d) { return /(^|\/)readme\.md$/i.test(d.path) && d.path.indexOf("/") < 0; })[0];
  return r || docs[0];
}

function fetchDocs(base, paths) {
  var out = [], i = 0;
  function worker() {
    if (i >= paths.length) return Promise.resolve();
    var pth = paths[i++];
    return fetch(base + encPath(pth)).then(function (r) { return r.ok ? r.text() : null; }).then(function (t) { if (t !== null) out.push(parseDoc(pth, t)); }).then(worker);
  }
  var ws = []; for (var k = 0; k < 8; k++) ws.push(worker());
  return Promise.all(ws).then(function () { return out; });
}

function loadSrc(url) {
  $("page").innerHTML = '<p class="hint">Loading ' + esc(decodeURIComponent(url)) + " ...</p>";
  return fetch(url + "manifest.json").then(function (r) { return r.ok ? r.json() : null; }, function () { return null; }).catch(function () { return null; })
    .then(function (man) {
      if (Array.isArray(man)) return man.filter(function (x) { return typeof x === "string" && /\.md$/i.test(x) && !/^[a-z][a-z0-9+.\-]*:|^\/|\.\.\//i.test(x); });
      var acc = []; return listFolder(url, "", 0, acc).then(function () { return acc; });
    })
    .then(function (paths) { fromSrc = true; return fetchDocs(url, paths); })
    .then(setDocs)
    .catch(function (e) { $("page").innerHTML = '<p class="err">Could not open that folder: ' + esc(String(e && e.message || e)) + ". It needs a manifest.json or a server directory listing, on this origin.</p>"; });
}

(function () {
  var s = parseSrc(location.search);
  if (s.ok) loadSrc(s.url);
  else if (s.why !== "none") $("page").innerHTML = '<p class="err">src rejected: ' + esc(s.why) + ". Use a folder on this same server, for example ?src=docs/.</p>";
})();

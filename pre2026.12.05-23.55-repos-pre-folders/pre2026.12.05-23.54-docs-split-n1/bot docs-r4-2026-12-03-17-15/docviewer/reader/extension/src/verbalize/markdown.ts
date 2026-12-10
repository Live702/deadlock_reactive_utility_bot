import { SpokenChunk } from './common';

/** Strips inline Markdown so the words are read, not the markup. */
export function inlinePlain(s: string): string {
  let t = s;
  t = t.replace(/\[\[([^\]]+)\]\]/g, '$1');
  t = t.replace(/!\[([^\]]*)\]\([^)]*\)/g, '$1');
  t = t.replace(/\[([^\]]+)\]\([^)]*\)/g, '$1');
  t = t.replace(/`([^`]*)`/g, '$1');
  t = t.replace(/\*\*([^*]+)\*\*/g, '$1');
  t = t.replace(/__([^_]+)__/g, '$1');
  t = t.replace(/(^|\s)\*([^*\s][^*]*)\*(?=\s|$|[.,;:])/g, '$1$2');
  t = t.replace(/(^|\s)_([^_\s][^_]*)_(?=\s|$|[.,;:])/g, '$1$2');
  t = t.replace(/<\/?[a-zA-Z][^>]*>/g, '');
  t = t.replace(/\*\*/g, '').replace(/~~/g, '');
  return t.replace(/[ \t]+/g, ' ').trim();
}

function endSentence(t: string): string {
  const u = t.trim().replace(/[,\s]+$/, '');
  if (!u) return '';
  return /[.!?:]$/.test(u) ? u : u + '.';
}

function isTableRow(line: string): boolean {
  const t = line.trim();
  return t.startsWith('|') && t.length > 2 && t.indexOf('|', 1) > 0;
}

function isTableSeparator(line: string): boolean {
  return /^\s*\|?\s*:?-{2,}:?\s*(\|\s*:?-{2,}:?\s*)*\|?\s*$/.test(line);
}

function splitRow(line: string): string[] {
  const t = line.trim().replace(/^\|/, '').replace(/\|$/, '');
  return t.split(/(?<!\\)\|/).map((c) => inlinePlain(c.replace(/\\\|/g, '|')));
}


/** Fence languages that are code, where aligned columns are not a table. */
const CODE_LANGS = new Set(['cs', 'csharp', 'c#', 'ts', 'typescript', 'tsx', 'js', 'javascript', 'jsx', 'json', 'jsonc', 'xml', 'html', 'razor', 'cshtml', 'css', 'scss', 'yaml', 'yml', 'toml', 'ini', 'sh', 'bash', 'zsh', 'shell', 'powershell', 'ps1', 'pwsh', 'cmd', 'bat', 'python', 'py', 'sql', 'go', 'rust', 'rs', 'java', 'kotlin', 'kt', 'swift', 'c', 'cpp', 'h', 'hpp', 'diff', 'patch', 'dockerfile', 'makefile', 'gradle', 'proto', 'graphql', 'regex', 'mermaid']);

interface Segment {
  start: number;
  text: string;
}

/** Pieces of a line separated by runs of two or more spaces or a tab, with where each starts. */
function segmentsOf(line: string): Segment[] {
  const out: Segment[] = [];
  const re = /[^ \t]+(?: [^ \t]+)*/g;
  let m: RegExpExecArray | null;
  while ((m = re.exec(line)) !== null) out.push({ start: m.index, text: m[0] });
  return out;
}

interface ColumnRow {
  cells: string[];
  start: number;
  end: number;
}

/**
 * An aligned column layout inside a fence: cells separated by two or more spaces, columns at offsets
 * shared by two or more lines, and an indented line continuing the cells of the row above it.
 * Returns undefined when the lines do not share interior columns, so code reads line by line.
 */
function columnTable(lines: string[], from: number, to: number): ColumnRow[] | undefined {
  const rows: { index: number; segs: Segment[] }[] = [];
  for (let k = from; k <= to; k++) {
    const segs = segmentsOf(lines[k]);
    if (segs.length > 0) rows.push({ index: k, segs });
  }
  if (rows.length < 2) return undefined;
  const starts: number[] = [];
  for (const r of rows) for (let j = 1; j < r.segs.length; j++) starts.push(r.segs[j].start);
  starts.sort((a, b) => a - b);
  // Offsets within two characters of each other are one column; a column needs two or more lines.
  const interior: number[] = [];
  for (let k = 0; k < starts.length; ) {
    let e = k;
    while (e + 1 < starts.length && starts[e + 1] - starts[k] <= 2) e++;
    if (e - k + 1 >= 2) interior.push(starts[k]);
    k = e + 1;
  }
  if (interior.length === 0) return undefined;
  const multi = rows.filter((r) => r.segs.length >= 2).length;
  if (multi * 2 < rows.length) return undefined;
  const anchors = [0, ...interior];
  const colOf = (start: number) => {
    let c = 0;
    for (let a = 0; a < anchors.length; a++) if (anchors[a] <= start) c = a;
    return c;
  };
  const out: ColumnRow[] = [];
  let cur: ColumnRow | undefined;
  for (const r of rows) {
    const continuation = r.segs[0].start > 0 && cur !== undefined;
    if (!continuation) {
      cur = { cells: new Array<string>(anchors.length).fill(''), start: r.index, end: r.index };
      out.push(cur);
    }
    r.segs.forEach((seg, j) => {
      // A gap of two spaces is a cell boundary on its own: the j-th segment of a row line is never before column j.
      const floor = continuation ? 0 : j;
      const c = Math.min(anchors.length - 1, Math.max(floor, colOf(seg.start)));
      cur!.cells[c] = cur!.cells[c] ? `${cur!.cells[c]} ${seg.text}` : seg.text;
    });
    cur!.end = r.index;
  }
  return out;
}

function isBlockStart(line: string): boolean {
  const t = line.trim();
  return !t || isTableRow(line) || /^(```|~~~)/.test(t) || /^#{1,6}\s/.test(t) || /^([-*+]|\d+[.)])\s+/.test(t) || /^>/.test(t) || /^(---|\*\*\*|___)\s*$/.test(t);
}

/**
 * Reads Markdown or plain text the way a person would: headings announced, list items one by one,
 * a table row as header and value pairs with a wrapped cell read whole, a fenced block line by line
 * with columns paused, an aligned column layout in a fence row by row with every cell read in full, and a
 * bold "Field:" line as field then value. Never merges across structure and never drops text.
 */
export function verbalizeMarkdown(source: string): SpokenChunk[] {
  const chunks: SpokenChunk[] = [];
  const lines = source.split(/\r?\n/);
  const push = (text: string, start: number, end: number) => {
    const t = endSentence(text);
    if (t) chunks.push({ text: t, startLine: start, endLine: end, startCol: 0, endCol: (lines[end] ?? '').length });
  };

  let i = 0;
  let para: string[] = [];
  let paraStart = 0;
  const flushPara = (end: number) => {
    if (para.length === 0) return;
    push(inlinePlain(para.join(' ')), paraStart, end);
    para = [];
  };

  while (i < lines.length) {
    const line = lines[i];
    const trimmed = line.trim();

    if (/^(```|~~~)/.test(trimmed)) {
      flushPara(i - 1);
      const fenceStart = i;
      const lang = trimmed.replace(/^(```|~~~)/, '').trim();
      i++;
      const bodyStart = i;
      while (i < lines.length && !/^(```|~~~)/.test(lines[i].trim())) i++;
      const bodyEnd = i - 1;
      if (lang) push(`${lang} block`, fenceStart, fenceStart);
      const table = CODE_LANGS.has(lang.toLowerCase()) ? undefined : columnTable(lines, bodyStart, bodyEnd);
      if (table) {
        // Each row is one chunk, every cell spoken in full before the next column.
        for (const row of table) push(row.cells.filter(Boolean).join('. '), row.start, row.end);
      } else {
        for (let k = bodyStart; k <= bodyEnd; k++) {
          const raw = lines[k];
          if (!raw.trim()) continue;
          const spoken = raw.trim().replace(/[ ]{2,}/g, ', ').replace(/\t+/g, ', ');
          push(spoken, k, k);
        }
      }
      i++;
      continue;
    }

    if (!trimmed) {
      flushPara(i - 1);
      i++;
      continue;
    }

    if (isTableRow(line)) {
      flushPara(i - 1);
      const header = splitRow(line);
      const headerLine = i;
      i++;
      if (i < lines.length && isTableSeparator(lines[i])) i++;
      const hasHeader = header.some((h) => h.length > 0);
      if (hasHeader) push(`table with columns ${header.filter(Boolean).join(', ')}`, headerLine, headerLine);
      while (i < lines.length && isTableRow(lines[i])) {
        const cells = splitRow(lines[i]);
        const rowStart = i;
        i++;
        // A line under the row that is not itself a row or another block continues the last cell.
        while (i < lines.length && !isBlockStart(lines[i])) {
          let last = cells.length - 1;
          while (last > 0 && !cells[last]) last--;
          cells[last] = `${cells[last]} ${inlinePlain(lines[i].replace(/\|\s*$/, ''))}`.trim();
          i++;
        }
        const parts = cells.map((c, idx) => {
          const h = header[idx] ?? '';
          if (!c) return '';
          return hasHeader && h ? `${h}: ${c}` : c;
        }).filter(Boolean);
        push(parts.join('. '), rowStart, i - 1);
      }
      continue;
    }

    const heading = /^(#{1,6})\s+(.*)$/.exec(trimmed);
    if (heading) {
      flushPara(i - 1);
      push(`heading, ${inlinePlain(heading[2])}`, i, i);
      i++;
      continue;
    }

    const field = /^\*\*([^*]+?):?\*\*:?\s*(.*)$/.exec(trimmed);
    if (field) {
      flushPara(i - 1);
      push(`${field[1].trim()}: ${inlinePlain(field[2])}`, i, i);
      i++;
      continue;
    }

    const item = /^([-*+]|\d+[.)])\s+(.*)$/.exec(trimmed);
    if (item) {
      flushPara(i - 1);
      const start = i;
      let text = item[2];
      i++;
      while (i < lines.length && lines[i].trim() && /^\s{2,}/.test(lines[i]) && !/^\s*([-*+]|\d+[.)])\s+/.test(lines[i]) && !isTableRow(lines[i]) && !/^\s*(```|~~~)/.test(lines[i])) {
        text += ' ' + lines[i].trim();
        i++;
      }
      push(inlinePlain(text), start, i - 1);
      continue;
    }

    if (/^(---|\*\*\*|___)\s*$/.test(trimmed)) {
      flushPara(i - 1);
      i++;
      continue;
    }

    const quote = /^>\s?(.*)$/.exec(trimmed);
    if (quote) {
      flushPara(i - 1);
      push(`quote, ${inlinePlain(quote[1])}`, i, i);
      i++;
      continue;
    }

    if (para.length === 0) paraStart = i;
    para.push(trimmed);
    i++;
  }
  flushPara(lines.length - 1);
  return chunks;
}

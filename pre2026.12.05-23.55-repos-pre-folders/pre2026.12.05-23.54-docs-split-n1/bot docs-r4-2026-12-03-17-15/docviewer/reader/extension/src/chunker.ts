import type { Block } from './messages';
import { verbalize, verbalizePlain, splitLong, supportedLanguage, SpokenChunk, Verbosity } from './verbalize';

/** One thing to say, and the stretch of its block's src it says. */
export interface Chunk {
  text: string;
  block: number;
  start: number;
  end: number;
  /** Code chunks highlight the statement only: their words are rewritten too much to line up. */
  code: boolean;
}

function norm(s: string): string {
  return s.replace(/\s+/g, ' ').trim();
}

/** As the Markdown verbalizer ends a chunk: a full stop unless it already ends in one. */
function endSentence(t: string): string {
  const u = t.trim().replace(/[,\s]+$/, '');
  if (!u) return '';
  return /[.!?:]$/.test(u) ? u : u + '.';
}

/** Offsets of each line start in src, for turning the verbalizer's line and column into offsets. */
function lineStarts(src: string): number[] {
  const out = [0];
  for (let i = 0; i < src.length; i++) if (src[i] === '\n') out.push(i + 1);
  return out;
}

function fromLines(b: number, src: string, chunks: SpokenChunk[], lineShift: number, code: boolean): Chunk[] {
  const starts = lineStarts(src);
  const at = (line: number, col: number) => {
    const l = Math.max(0, Math.min(starts.length - 1, line + lineShift));
    return Math.min(src.length, starts[l] + Math.max(0, col));
  };
  return chunks.map((c) => ({ text: c.text, block: b, start: at(c.startLine, c.startCol), end: Math.max(at(c.startLine, c.startCol), at(c.endLine, c.endCol)), code }));
}

/** Prose split at sentence ends into pieces of at most max characters, each with where it sits in src. */
function proseChunks(b: number, src: string, max: number, prefix = ''): Chunk[] {
  const sentences: { start: number; end: number }[] = [];
  const re = /[^]*?(?:[.!?]+(?=\s|$)|$)/g;
  let m: RegExpExecArray | null;
  while ((m = re.exec(src)) !== null) {
    if (m[0].length === 0) {
      if (re.lastIndex >= src.length) break;
      re.lastIndex++;
      continue;
    }
    if (/\S/.test(m[0])) sentences.push({ start: m.index, end: m.index + m[0].length });
  }
  const out: Chunk[] = [];
  let cur: { start: number; end: number } | undefined;
  const flush = () => {
    if (!cur) return;
    const text = norm(src.slice(cur.start, cur.end));
    const spoken = out.length === 0 && prefix ? prefix + text : text;
    for (const piece of splitLong([{ text: spoken, startLine: 0, endLine: 0, startCol: 0, endCol: 0 }], max)) {
      out.push({ text: piece.text, block: b, start: cur.start, end: cur.end, code: false });
    }
    cur = undefined;
  };
  for (const s of sentences) {
    if (cur && norm(src.slice(cur.start, s.end)).length > max) flush();
    cur = cur ? { start: cur.start, end: s.end } : { ...s };
  }
  flush();
  // Trim each chunk's range to its text, so the highlight does not start on whitespace.
  for (const c of out) {
    while (c.start < c.end && /\s/.test(src[c.start])) c.start++;
    while (c.end > c.start && /\s/.test(src[c.end - 1])) c.end--;
  }
  return out;
}

function rowChunk(b: number, block: Block): Chunk[] {
  const cells = (block.cells ?? []).map((c) => norm(block.src.slice(c.start, c.end)));
  let text: string;
  if (block.headerRow) {
    text = `table with columns ${cells.filter(Boolean).join(', ')}`;
  } else {
    const h = block.header;
    text = cells
      .map((c, i) => (!c ? '' : h && h[i] ? `${h[i]}: ${c}` : c))
      .filter(Boolean)
      .join('. ');
  }
  text = endSentence(text);
  return text ? [{ text, block: b, start: 0, end: block.src.length, code: false }] : [];
}

/** Every block of the page, in order, as chunks to say. */
export async function toChunks(blocks: Block[], verbosity: Verbosity, max: number, log: (l: string) => void): Promise<Chunk[]> {
  const out: Chunk[] = [];
  for (let b = 0; b < blocks.length; b++) {
    const block = blocks[b];
    switch (block.kind) {
      case 'heading':
        out.push(...proseChunks(b, block.src, max, 'heading, '));
        break;
      case 'quote':
        out.push(...proseChunks(b, block.src, max));
        break;
      case 'prose':
        out.push(...proseChunks(b, block.src, max));
        break;
      case 'row':
        out.push(...rowChunk(b, block));
        break;
      case 'markdown':
        out.push(...fromLines(b, block.src, splitLong(verbalizePlain(block.src), max), 0, false));
        break;
      case 'code': {
        const lang = block.lang ?? '';
        if (lang && supportedLanguage(lang)) {
          try {
            out.push(...fromLines(b, block.src, splitLong(await verbalize(block.src, lang, verbosity), max), 0, true));
            break;
          } catch (err) {
            log(`verbalize failed for ${lang}, reading line by line: ${String(err)}`);
          }
        }
        // Unknown code: the Markdown reader's fenced-block rules, line by line with columns paused.
        const fenced = '```\n' + block.src.replace(/\n$/, '') + '\n```';
        out.push(...fromLines(b, block.src, splitLong(verbalizePlain(fenced), max), -1, true));
        break;
      }
    }
  }
  return out.filter((c) => c.text.trim().length > 0);
}

/**
 * Where each spoken word sits in the chunk's src: [start, end] offsets into the block, or undefined where
 * the word has no source (words the verbalizer added, numbers said as words). Walks the source with a
 * cursor and finds each word's letters in order, as the VS Code reader does.
 */
export function mapWords(src: string, chunk: Chunk, words: { text: string }[]): ([number, number] | undefined)[] {
  const base = chunk.start;
  const text = src.slice(chunk.start, chunk.end);
  const lower = text.toLowerCase();
  const LOOKAHEAD = 240;
  const isAlnum = (ch: string) => /[\p{L}\p{N}]/u.test(ch);
  const edge = (i: number) => {
    if (i <= 0 || i >= text.length) return true;
    const a = text[i - 1];
    const b = text[i];
    if (!isAlnum(a) || !isAlnum(b)) return true;
    return a === a.toLowerCase() && b === b.toUpperCase() && /\p{L}/u.test(a) && /\p{L}/u.test(b) && a !== b;
  };
  const forward = (core: string, from: number, limit: number): number => {
    let at = lower.indexOf(core, from);
    while (at >= 0 && at - from <= limit) {
      if (edge(at) && edge(at + core.length)) return at;
      at = lower.indexOf(core, at + 1);
    }
    return -1;
  };
  const backward = (core: string, before: number): number => {
    let at = lower.lastIndexOf(core, before);
    while (at >= 0) {
      if (edge(at) && edge(at + core.length)) return at;
      if (at === 0) break;
      at = lower.lastIndexOf(core, at - 1);
    }
    return -1;
  };
  let cursor = 0;
  return words.map((w) => {
    const core = w.text.replace(/^[^\p{L}\p{N}]+|[^\p{L}\p{N}]+$/gu, '').toLowerCase();
    if (!core) return undefined;
    let at = forward(core, cursor, LOOKAHEAD);
    if (at >= 0) {
      cursor = at + core.length;
      return [base + at, base + cursor] as [number, number];
    }
    if (core.length < 3) return undefined;
    at = backward(core, cursor);
    if (at < 0) return undefined;
    return [base + at, base + at + core.length] as [number, number];
  });
}

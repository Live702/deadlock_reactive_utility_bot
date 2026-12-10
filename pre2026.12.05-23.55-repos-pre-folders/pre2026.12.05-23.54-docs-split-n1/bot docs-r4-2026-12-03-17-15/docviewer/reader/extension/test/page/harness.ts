// Runs in harness.html in a real (headless) Edge: extraction, chunking with Tree-sitter, word mapping,
// DOM ranges and selection, on the sample markup in the page. Writes a JSON report into #result.
import { extract, rangeOf, selection, caret } from '../../src/extract';
import { toChunks, mapWords } from '../../src/chunker';
import { init } from '../../src/verbalize';

interface Check {
  name: string;
  ok: boolean;
  detail?: unknown;
}

async function run(): Promise<void> {
  const checks: Check[] = [];
  const check = (name: string, ok: boolean, detail?: unknown) => checks.push({ name, ok, detail });
  await init(new URL('../../static/grammars', location.href).href);

  const mapped = extract();
  const blocks = mapped.map((m) => m.block);
  check('blocks found', blocks.length >= 8, blocks.map((b) => `${b.kind}${b.lang ? ':' + b.lang : ''}: ${b.src.slice(0, 50)}`));
  check('nav and footer skipped', !blocks.some((b) => /Site navigation|Footer text/.test(b.src)));
  check('hidden text skipped', !blocks.some((b) => /Hidden text/.test(b.src)));
  check('inline markup stays in one block', blocks.some((b) => b.kind === 'prose' && b.src.includes('The reader keeps bold and linked words in one paragraph.')));
  check('br is a space in prose', blocks.some((b) => b.src.includes('Line one Line two')), blocks.find((b) => b.src.includes('Line one'))?.src);
  const code = blocks.find((b) => b.kind === 'code' && b.lang === 'csharp');
  check('C# code block found with language', !!code, code?.src);
  const header = blocks.find((b) => b.kind === 'row' && b.headerRow);
  const row = blocks.find((b) => b.kind === 'row' && b.header);
  check('table header row and data row', !!header && !!row, { header, row });

  const chunks = await toChunks(blocks, 'normal', 600, (l) => check('log', false, l));
  const spoken = chunks.map((c) => c.text);
  check('heading spoken', spoken.some((t) => t.startsWith('heading, {other-project} Reader test page')), spoken.slice(0, 3));
  check('row spoken with headers', spoken.some((t) => t.includes('Build: O') && t.includes('Grade: C')), spoken.filter((t) => t.includes('Build')));
  check('table columns announced', spoken.some((t) => t.startsWith('table with columns Build, Grade')));
  check('C# verbalized', spoken.some((t) => /class mesh repository/i.test(t)), spoken.filter((t) => /class|method|returns/i.test(t)));
  const long = chunks.filter((c) => blocks[c.block].src.includes('Sentence 0 of a long paragraph'));
  check('long paragraph split under 600', long.length >= 2 && long.every((c) => c.text.length <= 600), long.map((c) => c.text.length));
  check('every chunk range inside its block', chunks.every((c) => c.start >= 0 && c.end <= blocks[c.block].src.length && c.start <= c.end));

  // Ranges: each non-code chunk's DOM range reads back as its src slice.
  const bad = chunks.filter((c) => !c.code).filter((c) => {
    const r = rangeOf(mapped, c.block, c.start, c.end);
    // Separators the reader adds (a space for <br>, ' | ' between cells) are not on the page.
    const squash = (t: string) => t.replace(/[\s|]+/g, '');
    return !r || squash(r.toString()) !== squash(blocks[c.block].src.slice(c.start, c.end));
  });
  check('chunk ranges read back as their text', bad.length === 0, bad.map((c) => c.text));

  // Word mapping, as Kokoro words would arrive.
  const para = chunks.find((c) => c.text.startsWith('The reader keeps bold'))!;
  const words = para.text.split(/\s+/).map((t) => ({ text: t }));
  const mappedWords = mapWords(blocks[para.block].src, para, words);
  const wordTexts = mappedWords.map((r) => (r ? rangeOf(mapped, para.block, r[0], r[1])?.toString() : null));
  check('words map to page words', wordTexts.every((t, i) => t && t.toLowerCase() === words[i].text.replace(/[^\p{L}\p{N}]/gu, '').toLowerCase()), wordTexts);
  const numbered = chunks.find((c) => c.text.includes('version 9.0.0.0'));
  if (numbered) {
    const m = mapWords(blocks[numbered.block].src, numbered, [{ text: 'version' }, { text: 'nine' }, { text: 'point' }, { text: 'Release' }]);
    check('words not on the page are skipped, later words still land', !!m[0] && !m[1] && !!m[3], m);
  }

  // Selection and caret.
  const target = document.getElementById('sel')!.firstChild as Text;
  const sel = window.getSelection()!;
  const r = document.createRange();
  r.setStart(target, 4);
  r.setEnd(target, 14);
  sel.removeAllRanges();
  sel.addRange(r);
  const s = selection(mapped);
  check('selection maps to its block', !!s.from && blocks[s.from.block].src.includes('Select within this paragraph') && s.from.offset === 4, s);
  sel.collapse(target, 7);
  const c = caret(mapped);
  check('caret maps to its block', !!c && c.offset === 7 && c.block === s.from?.block, c);

  // Highlight API present.
  check('CSS highlights available', typeof CSS !== 'undefined' && 'highlights' in CSS && typeof Highlight === 'function');

  const result = { pass: checks.filter((x) => x.name !== 'log').every((x) => x.ok), checks };
  document.getElementById('result')!.textContent = JSON.stringify(result);
}

run().catch((err) => {
  document.getElementById('result')!.textContent = JSON.stringify({ pass: false, error: String(err && (err as Error).stack || err) });
});

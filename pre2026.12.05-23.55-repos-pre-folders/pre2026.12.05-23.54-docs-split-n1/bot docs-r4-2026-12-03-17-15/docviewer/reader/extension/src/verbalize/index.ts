import Parser from 'web-tree-sitter';
import { Ctx, SpokenChunk, Verbosity } from './common';
import { csharpRules } from './csharp';
import { typescriptRules } from './typescript';
import { verbalizeMarkdown } from './markdown';

export type { SpokenChunk, Verbosity } from './common';

let initialised: Promise<void> | null = null;
const languages = new Map<string, Parser.Language>();

const GRAMMAR_FILES: Record<string, string> = {
  csharp: 'tree-sitter-c_sharp.wasm',
  typescript: 'tree-sitter-typescript.wasm',
  typescriptreact: 'tree-sitter-tsx.wasm',
  javascript: 'tree-sitter-typescript.wasm',
  javascriptreact: 'tree-sitter-tsx.wasm',
};

function joinDir(dir: string, file: string): string {
  return dir.replace(/[\\/]+$/, '') + '/' + file;
}

export function supportedLanguage(languageId: string): boolean {
  return languageId in GRAMMAR_FILES;
}

/** grammarsDir holds tree-sitter.wasm and the language wasm files: a folder path in Node, a URL in the browser. */
export async function init(grammarsDir: string): Promise<void> {
  if (!initialised) {
    initialised = Parser.init({
      locateFile: (file: string) => joinDir(grammarsDir, file),
    });
  }
  await initialised;
  (init as unknown as { dir: string }).dir = grammarsDir;
}

async function languageFor(languageId: string): Promise<Parser.Language> {
  const file = GRAMMAR_FILES[languageId];
  if (!file) throw new Error(`{other-project} Reader does not verbalize ${languageId}.`);
  const dir = (init as unknown as { dir: string }).dir;
  if (!dir) throw new Error('{other-project} Reader verbalizer is not initialised.');
  let lang = languages.get(file);
  if (!lang) {
    lang = await Parser.Language.load(joinDir(dir, file));
    languages.set(file, lang);
  }
  return lang;
}

/** Verbalize a whole document or a selection of it. Lines are zero-based, relative to `source`. */
export async function verbalize(source: string, languageId: string, verbosity: Verbosity): Promise<SpokenChunk[]> {
  const rules = languageId === 'csharp' ? csharpRules : typescriptRules;
  const lang = await languageFor(languageId);
  const parser = new Parser();
  parser.setLanguage(lang);
  const tree = parser.parse(source);
  const ctx = new Ctx(rules, verbosity, source);
  try {
    if (verbosity === 'skim') ctx.walkSkim(tree.rootNode);
    else ctx.walk(tree.rootNode);
  } finally {
    tree.delete();
    parser.delete();
  }
  return ctx.chunks;
}

/** Plain text, Markdown and unknown languages: structure-aware prose. */
export function verbalizePlain(source: string): SpokenChunk[] {
  return verbalizeMarkdown(source);
}

/** Split long chunks at sentence boundaries, then at clause boundaries, never dropping a character. */
export function splitLong(chunks: SpokenChunk[], maxChars: number): SpokenChunk[] {
  const out: SpokenChunk[] = [];
  for (const ch of chunks) {
    if (ch.text.length <= maxChars) {
      out.push(ch);
      continue;
    }
    for (const piece of splitText(ch.text, maxChars)) out.push({ ...ch, text: piece });
  }
  return out;
}

function splitText(text: string, maxChars: number): string[] {
  const pieces: string[] = [];
  const pack = (units: string[], joiner: string): string[] => {
    const packed: string[] = [];
    let acc = '';
    for (const u of units) {
      if (acc && (acc + joiner + u).length > maxChars) {
        packed.push(acc);
        acc = u;
      } else {
        acc = acc ? acc + joiner + u : u;
      }
    }
    if (acc) packed.push(acc);
    return packed;
  };
  const sentences = text.split(/(?<=[.!?])\s+(?=\S)/);
  for (const s of pack(sentences, ' ')) {
    if (s.length <= maxChars) {
      pieces.push(s);
      continue;
    }
    const clauses = s.split(/(?<=[,;:])\s+(?=\S)/);
    for (const c of pack(clauses, ' ')) {
      if (c.length <= maxChars) {
        pieces.push(c);
        continue;
      }
      const words = c.split(/\s+/);
      pieces.push(...pack(words, ' '));
    }
  }
  return pieces.map((p) => p.trim()).filter(Boolean);
}

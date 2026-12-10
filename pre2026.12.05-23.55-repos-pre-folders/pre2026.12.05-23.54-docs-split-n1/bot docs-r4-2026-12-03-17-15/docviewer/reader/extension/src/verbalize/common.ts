import type { SyntaxNode } from 'web-tree-sitter';

export type Verbosity = 'skim' | 'normal' | 'literal';

export interface SpokenChunk {
  text: string;
  startLine: number;
  endLine: number;
  startCol: number;
  endCol: number;
}

export interface LanguageRules {
  /** Node types whose named children are read as a sequence of statements or members. */
  containers: Set<string>;
  /** Node types that open a scope and get a header chunk plus an optional end chunk. */
  handlers: Record<string, (n: SyntaxNode, c: Ctx) => string | void>;
  /** Node types that are read as prose. */
  comments: Set<string>;
  /** Node types skipped entirely at normal verbosity. */
  noise: Set<string>;
}

export const OPERATORS: Record<string, string> = {
  '=': 'equals',
  '==': 'is equal to',
  '!=': 'is not equal to',
  '===': 'is identical to',
  '!==': 'is not identical to',
  '<': 'less than',
  '>': 'greater than',
  '<=': 'at most',
  '>=': 'at least',
  '&&': 'and',
  '||': 'or',
  '!': 'not',
  '??': 'or else',
  '??=': 'or else equals',
  '?.': 'if not null,',
  '?': 'then',
  ':': 'else',
  '=>': 'goes to',
  '+': 'plus',
  '-': 'minus',
  '*': 'times',
  '/': 'divided by',
  '%': 'mod',
  '++': 'plus plus',
  '--': 'minus minus',
  '+=': 'plus equals',
  '-=': 'minus equals',
  '*=': 'times equals',
  '/=': 'divided equals',
  '&': 'bitwise and',
  '|': 'bitwise or',
  '^': 'xor',
  '~': 'bitwise not',
  '<<': 'shift left',
  '>>': 'shift right',
  '>>>': 'unsigned shift right',
  '..': 'range',
  '...': 'spread',
  '::': 'colon colon',
  '->': 'arrow',
  '.': 'dot',
  '@': 'at',
  '#': 'hash',
  '$': 'dollar',
};

export const SILENT = new Set([';', '{', '}', '(', ')', '[', ']', ',', '"', "'", '`', '\\']);

export const LITERAL_NAMES: Record<string, string> = {
  ';': 'semicolon',
  '{': 'open brace',
  '}': 'close brace',
  '(': 'open paren',
  ')': 'close paren',
  '[': 'open bracket',
  ']': 'close bracket',
  ',': 'comma',
  '<': 'less than',
  '>': 'greater than',
  '"': 'quote',
  "'": 'single quote',
  '`': 'backtick',
  '\\': 'backslash',
};

const ACRONYMS: Record<string, string> = {
  id: 'I D',
  ids: 'I Ds',
  ct: 'C T',
  io: 'I O',
  ui: 'U I',
  db: 'D B',
  url: 'U R L',
  uri: 'U R I',
  api: 'A P I',
  json: 'jason',
  http: 'H T T P',
  https: 'H T T P S',
  html: 'H T M L',
  css: 'C S S',
  sql: 'S Q L',
  xml: 'X M L',
  guid: 'goo id',
  utc: 'U T C',
  hmac: 'H mac',
  sha: 'shah',
  aead: 'A E A D',
  nan: 'nan',
  vm: 'V M',
  di: 'D I',
  ok: 'okay',
  args: 'args',
  ms: 'milliseconds',
  x25519: 'X 25519',
  ed25519: 'ed 25519',
};

/** Splits an identifier into words the way a person reads it: camelCase, PascalCase, snake_case, digits, acronyms. */
export function splitIdentifier(id: string): string {
  if (/^_+$/.test(id)) return 'discard';
  const stripped = id.replace(/^_+/, '').replace(/_+$/, '');
  if (!stripped) return id;
  let s = stripped.replace(/_+/g, ' ');
  s = s.replace(/([a-z0-9])([A-Z])/g, '$1 $2');
  s = s.replace(/([A-Z]+)([A-Z][a-z])/g, '$1 $2');
  s = s.replace(/([a-zA-Z])(\d)/g, '$1 $2');
  s = s.replace(/(\d)([a-zA-Z])/g, '$1 $2');
  return s
    .split(/\s+/)
    .filter(Boolean)
    .map((w) => {
      const lower = w.toLowerCase();
      if (ACRONYMS[lower]) return ACRONYMS[lower];
      if (/^[A-Z]{2,5}$/.test(w)) return w.split('').join(' ');
      if (/^[A-Z]$/.test(w)) return w;
      return lower;
    })
    .join(' ');
}

export function speakStringLiteral(raw: string, max = 80): string {
  let inner = raw.trim();
  inner = inner.replace(/^\$?@?"""?/, '').replace(/"""?$/, '').replace(/^\$?@?"/, '').replace(/"$/, '');
  inner = inner.replace(/^'/, '').replace(/'$/, '').replace(/^`/, '').replace(/`$/, '');
  inner = inner.replace(/\$\{([^}]*)\}/g, (_m, e) => `, ${splitIdentifier(String(e).trim())}, `);
  inner = inner.replace(/\\n/g, ' new line ').replace(/\\t/g, ' tab ').replace(/\\"/g, '"').replace(/\s+/g, ' ').trim();
  if (inner.length === 0) return 'empty string';
  if (inner.length > max) inner = inner.slice(0, max) + ', and so on';
  return `string, ${inner},`;
}

export function speakNumber(raw: string): string {
  let s = raw.replace(/_/g, '').replace(/[fFdDmMlLuU]+$/, '');
  if (/^0x/i.test(s)) return `hex ${s.slice(2).split('').join(' ')}`;
  if (/^0b/i.test(s)) return `binary ${s.slice(2)}`;
  if (s.includes('.')) return s.replace('.', ' point ');
  return s;
}

/** Turns a spoken fragment list into one line with tidy spacing and punctuation. */
export function join(parts: Array<string | undefined | null>, sep = ' '): string {
  return parts
    .filter((p): p is string => typeof p === 'string' && p.trim().length > 0)
    .map((p) => p.trim())
    .join(sep)
    .replace(/\s+,/g, ',')
    .replace(/,\s*,/g, ',')
    .replace(/\s+\./g, '.')
    .replace(/\s{2,}/g, ' ')
    .trim();
}

export function article(noun: string): string {
  return /^[aeiouAEIOU]/.test(noun.trim()) || /^[A-Z]\b/.test(noun.trim()) ? `an ${noun}` : `a ${noun}`;
}

export function endSentence(s: string): string {
  const t = s.trim();
  if (!t) return t;
  const u = t.replace(/[,\s]+$/, '');
  return (/[.!?]$/.test(u) ? u : u + '.').replace(/\.{2,}$/, '.');
}

export class Ctx {
  public readonly chunks: SpokenChunk[] = [];
  public pendingPrefix = '';
  constructor(
    public readonly rules: LanguageRules,
    public readonly verbosity: Verbosity,
    public readonly source: string,
  ) {}

  text(n: SyntaxNode): string {
    return n.text;
  }

  field(n: SyntaxNode, name: string): SyntaxNode | null {
    return n.childForFieldName(name);
  }

  /** Speak one node as an inline phrase (no chunk boundary). */
  speak(n: SyntaxNode | null | undefined): string {
    if (!n) return '';
    if (this.rules.comments.has(n.type)) return this.speakComment(n);
    if (this.verbosity === 'literal') return n.childCount === 0 ? this.leaf(n) : this.children(n);
    if (this.rules.noise.has(n.type)) return '';
    const handler = this.rules.handlers[n.type];
    if (handler) {
      const out = handler(n, this);
      if (typeof out === 'string') return out;
      return '';
    }
    if (n.childCount === 0) return this.leaf(n);
    return this.children(n);
  }

  /** Speak all children inline, joined with spaces. */
  children(n: SyntaxNode, sep = ' '): string {
    const parts: string[] = [];
    for (let i = 0; i < n.childCount; i++) {
      const c = n.child(i);
      if (c) parts.push(this.speak(c));
    }
    return join(parts, sep);
  }

  /** Speak named children only, joined with a separator. */
  named(n: SyntaxNode, sep = ', '): string {
    const parts: string[] = [];
    for (let i = 0; i < n.namedChildCount; i++) {
      const c = n.namedChild(i);
      if (c) parts.push(this.speak(c));
    }
    return join(parts, sep);
  }

  leaf(n: SyntaxNode): string {
    const t = n.text;
    if (n.type === 'identifier' || /identifier$/.test(n.type) || n.type === 'name') {
      return splitIdentifier(t);
    }
    if (SILENT.has(t) || SILENT.has(n.type)) {
      return this.verbosity === 'literal' ? LITERAL_NAMES[t] ?? '' : '';
    }
    if (OPERATORS[t]) return OPERATORS[t];
    if (/^[A-Za-z_][A-Za-z0-9_]*$/.test(t)) return splitIdentifier(t);
    if (/^\d/.test(t)) return speakNumber(t);
    return t;
  }

  speakComment(n: SyntaxNode): string {
    let t = n.text.trim();
    t = t.replace(/^\/\/\/?\s?/, '').replace(/^\/\*+/, '').replace(/\*+\/$/, '').replace(/^\s*\*\s?/gm, '');
    t = t.replace(/<\/?[a-z]+>/g, '').replace(/\s+/g, ' ').trim();
    if (!t) return '';
    return this.verbosity === 'skim' ? '' : `comment, ${t}.`;
  }

  /** Emit a chunk boundary. */
  emit(text: string, n: SyntaxNode): void {
    const prefixed = this.pendingPrefix ? `${this.pendingPrefix} ${text}` : text;
    this.pendingPrefix = '';
    const t = endSentence(prefixed);
    if (!t) return;
    this.chunks.push({ text: t, startLine: n.startPosition.row, endLine: n.endPosition.row, startCol: n.startPosition.column, endCol: n.endPosition.column });
  }

  /** Walk a container: each named child becomes one or more chunks. */
  walk(n: SyntaxNode | null | undefined): void {
    if (!n) return;
    for (let i = 0; i < n.namedChildCount; i++) {
      const c = n.namedChild(i);
      if (!c) continue;
      this.statement(c);
    }
  }

  /** Read one statement or member: containers recurse, everything else is one chunk. */
  statement(n: SyntaxNode): void {
    if (this.rules.comments.has(n.type)) {
      const s = this.speakComment(n);
      if (s) this.emit(s, n);
      return;
    }
    if (this.verbosity !== 'literal' && this.rules.noise.has(n.type)) return;
    if (this.rules.containers.has(n.type)) {
      this.walk(n);
      return;
    }
    if (this.verbosity === 'literal') {
      this.literalStatement(n);
      return;
    }
    const handler = this.rules.handlers[n.type];
    if (handler) {
      const out = handler(n, this);
      if (typeof out === 'string' && out.trim()) this.emit(out, n);
      return;
    }
    const s = n.childCount === 0 ? this.leaf(n) : this.children(n);
    if (s.trim()) this.emit(s, n);
  }

  /** Literal mode: every token spoken, scopes split around their body. */
  literalStatement(n: SyntaxNode): void {
    const body = n.childForFieldName('body');
    if (body && this.rules.containers.has(body.type)) {
      const head: string[] = [];
      for (let i = 0; i < n.childCount; i++) {
        const ch = n.child(i);
        if (!ch || ch.id === body.id) continue;
        head.push(ch.childCount === 0 ? this.leaf(ch) : this.children(ch));
      }
      this.emit(join(head) + ', open brace', n);
      this.walk(body);
      this.emit('close brace', n);
      return;
    }
    const s = n.childCount === 0 ? this.leaf(n) : this.children(n);
    if (s.trim()) this.emit(s, n);
  }

  /** Header, body, footer for a scope. */
  scope(n: SyntaxNode, header: string, body: SyntaxNode | null | undefined, footer?: string): void {
    this.emit(header + ',', n);
    if (this.verbosity === 'skim') {
      if (body && this.rules.containers.has(body.type)) this.walkSkim(body);
      return;
    }
    if (!body) return;
    if (this.rules.containers.has(body.type)) this.walk(body);
    else this.statement(body);
    if (footer && this.verbosity === 'normal' && body.endPosition.row - body.startPosition.row > 3) {
      this.emit(footer, n);
    }
  }

  /** In skim, only nested declarations are read; statements are skipped. */
  walkSkim(n: SyntaxNode): void {
    for (let i = 0; i < n.namedChildCount; i++) {
      const c = n.namedChild(i);
      if (!c) continue;
      if (this.rules.containers.has(c.type)) {
        this.walkSkim(c);
        continue;
      }
      if (this.rules.skimTypes.has(c.type)) this.statement(c);
    }
  }
}

export interface LanguageRules {
  skimTypes: Set<string>;
}

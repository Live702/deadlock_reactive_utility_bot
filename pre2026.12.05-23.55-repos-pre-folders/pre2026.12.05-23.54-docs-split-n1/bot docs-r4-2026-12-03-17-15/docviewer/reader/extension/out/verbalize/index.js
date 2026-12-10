"use strict";
var __create = Object.create;
var __defProp = Object.defineProperty;
var __getOwnPropDesc = Object.getOwnPropertyDescriptor;
var __getOwnPropNames = Object.getOwnPropertyNames;
var __getProtoOf = Object.getPrototypeOf;
var __hasOwnProp = Object.prototype.hasOwnProperty;
var __export = (target, all) => {
  for (var name in all)
    __defProp(target, name, { get: all[name], enumerable: true });
};
var __copyProps = (to, from, except, desc) => {
  if (from && typeof from === "object" || typeof from === "function") {
    for (let key of __getOwnPropNames(from))
      if (!__hasOwnProp.call(to, key) && key !== except)
        __defProp(to, key, { get: () => from[key], enumerable: !(desc = __getOwnPropDesc(from, key)) || desc.enumerable });
  }
  return to;
};
var __toESM = (mod, isNodeMode, target) => (target = mod != null ? __create(__getProtoOf(mod)) : {}, __copyProps(
  // If the importer is in node compatibility mode or this is not an ESM
  // file that has been converted to a CommonJS file using a Babel-
  // compatible transform (i.e. "__esModule" has not been set), then set
  // "default" to the CommonJS "module.exports" for node compatibility.
  isNodeMode || !mod || !mod.__esModule ? __defProp(target, "default", { value: mod, enumerable: true }) : target,
  mod
));
var __toCommonJS = (mod) => __copyProps(__defProp({}, "__esModule", { value: true }), mod);

// src/verbalize/index.ts
var verbalize_exports = {};
__export(verbalize_exports, {
  init: () => init,
  splitLong: () => splitLong,
  supportedLanguage: () => supportedLanguage,
  verbalize: () => verbalize,
  verbalizePlain: () => verbalizePlain
});
module.exports = __toCommonJS(verbalize_exports);
var import_web_tree_sitter = __toESM(require("web-tree-sitter"));

// src/verbalize/common.ts
var OPERATORS = {
  "=": "equals",
  "==": "is equal to",
  "!=": "is not equal to",
  "===": "is identical to",
  "!==": "is not identical to",
  "<": "less than",
  ">": "greater than",
  "<=": "at most",
  ">=": "at least",
  "&&": "and",
  "||": "or",
  "!": "not",
  "??": "or else",
  "??=": "or else equals",
  "?.": "if not null,",
  "?": "then",
  ":": "else",
  "=>": "goes to",
  "+": "plus",
  "-": "minus",
  "*": "times",
  "/": "divided by",
  "%": "mod",
  "++": "plus plus",
  "--": "minus minus",
  "+=": "plus equals",
  "-=": "minus equals",
  "*=": "times equals",
  "/=": "divided equals",
  "&": "bitwise and",
  "|": "bitwise or",
  "^": "xor",
  "~": "bitwise not",
  "<<": "shift left",
  ">>": "shift right",
  ">>>": "unsigned shift right",
  "..": "range",
  "...": "spread",
  "::": "colon colon",
  "->": "arrow",
  ".": "dot",
  "@": "at",
  "#": "hash",
  "$": "dollar"
};
var SILENT = /* @__PURE__ */ new Set([";", "{", "}", "(", ")", "[", "]", ",", '"', "'", "`", "\\"]);
var LITERAL_NAMES = {
  ";": "semicolon",
  "{": "open brace",
  "}": "close brace",
  "(": "open paren",
  ")": "close paren",
  "[": "open bracket",
  "]": "close bracket",
  ",": "comma",
  "<": "less than",
  ">": "greater than",
  '"': "quote",
  "'": "single quote",
  "`": "backtick",
  "\\": "backslash"
};
var ACRONYMS = {
  id: "I D",
  ids: "I Ds",
  ct: "C T",
  io: "I O",
  ui: "U I",
  db: "D B",
  url: "U R L",
  uri: "U R I",
  api: "A P I",
  json: "jason",
  http: "H T T P",
  https: "H T T P S",
  html: "H T M L",
  css: "C S S",
  sql: "S Q L",
  xml: "X M L",
  guid: "goo id",
  utc: "U T C",
  hmac: "H mac",
  sha: "shah",
  aead: "A E A D",
  nan: "nan",
  vm: "V M",
  di: "D I",
  ok: "okay",
  args: "args",
  ms: "milliseconds",
  x25519: "X 25519",
  ed25519: "ed 25519"
};
function splitIdentifier(id) {
  if (/^_+$/.test(id)) return "discard";
  const stripped = id.replace(/^_+/, "").replace(/_+$/, "");
  if (!stripped) return id;
  let s = stripped.replace(/_+/g, " ");
  s = s.replace(/([a-z0-9])([A-Z])/g, "$1 $2");
  s = s.replace(/([A-Z]+)([A-Z][a-z])/g, "$1 $2");
  s = s.replace(/([a-zA-Z])(\d)/g, "$1 $2");
  s = s.replace(/(\d)([a-zA-Z])/g, "$1 $2");
  return s.split(/\s+/).filter(Boolean).map((w) => {
    const lower = w.toLowerCase();
    if (ACRONYMS[lower]) return ACRONYMS[lower];
    if (/^[A-Z]{2,5}$/.test(w)) return w.split("").join(" ");
    if (/^[A-Z]$/.test(w)) return w;
    return lower;
  }).join(" ");
}
function speakStringLiteral(raw, max = 80) {
  let inner = raw.trim();
  inner = inner.replace(/^\$?@?"""?/, "").replace(/"""?$/, "").replace(/^\$?@?"/, "").replace(/"$/, "");
  inner = inner.replace(/^'/, "").replace(/'$/, "").replace(/^`/, "").replace(/`$/, "");
  inner = inner.replace(/\$\{([^}]*)\}/g, (_m, e) => `, ${splitIdentifier(String(e).trim())}, `);
  inner = inner.replace(/\\n/g, " new line ").replace(/\\t/g, " tab ").replace(/\\"/g, '"').replace(/\s+/g, " ").trim();
  if (inner.length === 0) return "empty string";
  if (inner.length > max) inner = inner.slice(0, max) + ", and so on";
  return `string, ${inner},`;
}
function speakNumber(raw) {
  let s = raw.replace(/_/g, "").replace(/[fFdDmMlLuU]+$/, "");
  if (/^0x/i.test(s)) return `hex ${s.slice(2).split("").join(" ")}`;
  if (/^0b/i.test(s)) return `binary ${s.slice(2)}`;
  if (s.includes(".")) return s.replace(".", " point ");
  return s;
}
function join(parts, sep = " ") {
  return parts.filter((p) => typeof p === "string" && p.trim().length > 0).map((p) => p.trim()).join(sep).replace(/\s+,/g, ",").replace(/,\s*,/g, ",").replace(/\s+\./g, ".").replace(/\s{2,}/g, " ").trim();
}
function article(noun) {
  return /^[aeiouAEIOU]/.test(noun.trim()) || /^[A-Z]\b/.test(noun.trim()) ? `an ${noun}` : `a ${noun}`;
}
function endSentence(s) {
  const t = s.trim();
  if (!t) return t;
  const u = t.replace(/[,\s]+$/, "");
  return (/[.!?]$/.test(u) ? u : u + ".").replace(/\.{2,}$/, ".");
}
var Ctx = class {
  constructor(rules, verbosity, source) {
    this.rules = rules;
    this.verbosity = verbosity;
    this.source = source;
  }
  chunks = [];
  pendingPrefix = "";
  text(n) {
    return n.text;
  }
  field(n, name) {
    return n.childForFieldName(name);
  }
  /** Speak one node as an inline phrase (no chunk boundary). */
  speak(n) {
    if (!n) return "";
    if (this.rules.comments.has(n.type)) return this.speakComment(n);
    if (this.verbosity === "literal") return n.childCount === 0 ? this.leaf(n) : this.children(n);
    if (this.rules.noise.has(n.type)) return "";
    const handler = this.rules.handlers[n.type];
    if (handler) {
      const out = handler(n, this);
      if (typeof out === "string") return out;
      return "";
    }
    if (n.childCount === 0) return this.leaf(n);
    return this.children(n);
  }
  /** Speak all children inline, joined with spaces. */
  children(n, sep = " ") {
    const parts = [];
    for (let i = 0; i < n.childCount; i++) {
      const c = n.child(i);
      if (c) parts.push(this.speak(c));
    }
    return join(parts, sep);
  }
  /** Speak named children only, joined with a separator. */
  named(n, sep = ", ") {
    const parts = [];
    for (let i = 0; i < n.namedChildCount; i++) {
      const c = n.namedChild(i);
      if (c) parts.push(this.speak(c));
    }
    return join(parts, sep);
  }
  leaf(n) {
    const t = n.text;
    if (n.type === "identifier" || /identifier$/.test(n.type) || n.type === "name") {
      return splitIdentifier(t);
    }
    if (SILENT.has(t) || SILENT.has(n.type)) {
      return this.verbosity === "literal" ? LITERAL_NAMES[t] ?? "" : "";
    }
    if (OPERATORS[t]) return OPERATORS[t];
    if (/^[A-Za-z_][A-Za-z0-9_]*$/.test(t)) return splitIdentifier(t);
    if (/^\d/.test(t)) return speakNumber(t);
    return t;
  }
  speakComment(n) {
    let t = n.text.trim();
    t = t.replace(/^\/\/\/?\s?/, "").replace(/^\/\*+/, "").replace(/\*+\/$/, "").replace(/^\s*\*\s?/gm, "");
    t = t.replace(/<\/?[a-z]+>/g, "").replace(/\s+/g, " ").trim();
    if (!t) return "";
    return this.verbosity === "skim" ? "" : `comment, ${t}.`;
  }
  /** Emit a chunk boundary. */
  emit(text, n) {
    const prefixed = this.pendingPrefix ? `${this.pendingPrefix} ${text}` : text;
    this.pendingPrefix = "";
    const t = endSentence(prefixed);
    if (!t) return;
    this.chunks.push({ text: t, startLine: n.startPosition.row, endLine: n.endPosition.row, startCol: n.startPosition.column, endCol: n.endPosition.column });
  }
  /** Walk a container: each named child becomes one or more chunks. */
  walk(n) {
    if (!n) return;
    for (let i = 0; i < n.namedChildCount; i++) {
      const c = n.namedChild(i);
      if (!c) continue;
      this.statement(c);
    }
  }
  /** Read one statement or member: containers recurse, everything else is one chunk. */
  statement(n) {
    if (this.rules.comments.has(n.type)) {
      const s2 = this.speakComment(n);
      if (s2) this.emit(s2, n);
      return;
    }
    if (this.verbosity !== "literal" && this.rules.noise.has(n.type)) return;
    if (this.rules.containers.has(n.type)) {
      this.walk(n);
      return;
    }
    if (this.verbosity === "literal") {
      this.literalStatement(n);
      return;
    }
    const handler = this.rules.handlers[n.type];
    if (handler) {
      const out = handler(n, this);
      if (typeof out === "string" && out.trim()) this.emit(out, n);
      return;
    }
    const s = n.childCount === 0 ? this.leaf(n) : this.children(n);
    if (s.trim()) this.emit(s, n);
  }
  /** Literal mode: every token spoken, scopes split around their body. */
  literalStatement(n) {
    const body = n.childForFieldName("body");
    if (body && this.rules.containers.has(body.type)) {
      const head = [];
      for (let i = 0; i < n.childCount; i++) {
        const ch = n.child(i);
        if (!ch || ch.id === body.id) continue;
        head.push(ch.childCount === 0 ? this.leaf(ch) : this.children(ch));
      }
      this.emit(join(head) + ", open brace", n);
      this.walk(body);
      this.emit("close brace", n);
      return;
    }
    const s = n.childCount === 0 ? this.leaf(n) : this.children(n);
    if (s.trim()) this.emit(s, n);
  }
  /** Header, body, footer for a scope. */
  scope(n, header, body, footer) {
    this.emit(header + ",", n);
    if (this.verbosity === "skim") {
      if (body && this.rules.containers.has(body.type)) this.walkSkim(body);
      return;
    }
    if (!body) return;
    if (this.rules.containers.has(body.type)) this.walk(body);
    else this.statement(body);
    if (footer && this.verbosity === "normal" && body.endPosition.row - body.startPosition.row > 3) {
      this.emit(footer, n);
    }
  }
  /** In skim, only nested declarations are read; statements are skipped. */
  walkSkim(n) {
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
};

// src/verbalize/csharp.ts
var TYPE_WORDS = {
  int: "int",
  long: "long",
  bool: "bool",
  string: "string",
  void: "void",
  byte: "byte",
  char: "char",
  double: "double",
  float: "float",
  decimal: "decimal",
  object: "object",
  var: "var",
  dynamic: "dynamic"
};
function modifiers(n, c) {
  const mods = [];
  for (let i = 0; i < n.childCount; i++) {
    const ch = n.child(i);
    if (ch && ch.type === "modifier") mods.push(ch.text);
  }
  if (c.verbosity === "skim") return mods.filter((m) => m !== "readonly" && m !== "partial").join(" ");
  return mods.join(" ");
}
function typeOf(n, c) {
  if (!n) return "";
  switch (n.type) {
    case "predefined_type":
      return TYPE_WORDS[n.text] ?? n.text;
    case "implicit_type":
      return "var";
    case "nullable_type":
      return `nullable ${typeOf(n.namedChild(0), c)}`;
    case "array_type":
      return `array of ${typeOf(c.field(n, "type"), c)}`;
    case "generic_name": {
      const name = c.speak(n.namedChild(0));
      const args = n.namedChild(1);
      const list = [];
      if (args) for (let i = 0; i < args.namedChildCount; i++) list.push(typeOf(args.namedChild(i), c));
      return `${name} of ${list.join(" and ")}`;
    }
    case "qualified_name":
      return qualifiedName(n, c);
    case "tuple_type":
      return `tuple of ${c.named(n, " and ")}`;
    case "pointer_type":
      return `pointer to ${typeOf(n.namedChild(0), c)}`;
    default:
      return c.speak(n);
  }
}
function parameters(list, c) {
  if (!list || list.namedChildCount === 0) return "taking nothing";
  const parts = [];
  for (let i = 0; i < list.namedChildCount; i++) {
    const p = list.namedChild(i);
    if (p.type === "parameter") {
      const t = typeOf(c.field(p, "type"), c);
      const name = c.speak(c.field(p, "name"));
      const def = p.namedChildren.find((x) => x.type === "equals_value_clause");
      const mods = p.children.filter((x) => x.type === "parameter_modifier").map((x) => x.text);
      parts.push(join([mods.join(" "), t, name, def ? `defaulting to ${c.speak(def.namedChild(0))}` : ""]));
    } else {
      parts.push(c.speak(p));
    }
  }
  return `taking ${parts.join(", and ")}`;
}
function declName(n, c) {
  return c.speak(c.field(n, "name"));
}
function typeDeclaration(kind) {
  return (n, c) => {
    const mods = modifiers(n, c);
    const name = declName(n, c);
    const bases = c.field(n, "bases");
    const tparams = c.field(n, "type_parameters");
    const baseText = bases ? `, which is ${bases.namedChildren.map((b) => article(typeOf(b, c))).join(" and ")}` : "";
    const generic = tparams ? ` of ${c.named(tparams, " and ")}` : "";
    const params = c.field(n, "parameters");
    const primary = params ? `, ${parameters(params, c)}` : "";
    const header = join([mods, kind, name + generic + primary + baseText]);
    c.scope(n, header, c.field(n, "body"), `end of ${kind} ${name}`);
  };
}
var csharpRules = {
  containers: /* @__PURE__ */ new Set(["compilation_unit", "declaration_list", "block", "enum_member_declaration_list", "switch_body", "global_statement", "preproc_if", "preproc_else"]),
  comments: /* @__PURE__ */ new Set(["comment"]),
  noise: /* @__PURE__ */ new Set(["using_directive", "attribute_list", "preproc_region", "preproc_endregion", "preproc_nullable", "preproc_pragma", "preproc_define"]),
  skimTypes: /* @__PURE__ */ new Set([
    "namespace_declaration",
    "file_scoped_namespace_declaration",
    "class_declaration",
    "record_declaration",
    "record_struct_declaration",
    "interface_declaration",
    "struct_declaration",
    "enum_declaration",
    "method_declaration",
    "constructor_declaration",
    "property_declaration",
    "field_declaration",
    "event_field_declaration",
    "delegate_declaration",
    "operator_declaration"
  ]),
  handlers: {
    namespace_declaration: (n, c) => {
      c.emit(`namespace ${declName(n, c)},`, n);
      c.walk(c.field(n, "body"));
    },
    file_scoped_namespace_declaration: (n, c) => {
      const name = c.field(n, "name");
      c.emit(`namespace ${declName(n, c)}.`, n);
      for (const ch of n.namedChildren) {
        if (name && ch.id === name.id) continue;
        if (c.verbosity === "skim") {
          if (c.rules.skimTypes.has(ch.type)) c.statement(ch);
        } else {
          c.statement(ch);
        }
      }
    },
    class_declaration: typeDeclaration("class"),
    record_declaration: typeDeclaration("record"),
    record_struct_declaration: typeDeclaration("record struct"),
    interface_declaration: typeDeclaration("interface"),
    struct_declaration: typeDeclaration("struct"),
    enum_declaration: (n, c) => {
      const body = c.field(n, "body");
      const members = body ? c.named(body, ", ") : "";
      c.emit(join([modifiers(n, c), "enum", declName(n, c), "with values", members]), n);
    },
    enum_member_declaration: (n, c) => c.speak(c.field(n, "name")),
    method_declaration: (n, c) => {
      const mods = modifiers(n, c);
      const ret = typeOf(c.field(n, "returns") ?? c.field(n, "type"), c);
      const name = declName(n, c);
      const tparams = c.field(n, "type_parameters");
      const generic = tparams ? ` of ${c.named(tparams, " and ")}` : "";
      const params = parameters(c.field(n, "parameters"), c);
      const body = c.field(n, "body");
      const header = join([mods, "method", name + generic, params, ret === "void" ? "returning nothing" : `returning ${ret}`]);
      if (body && body.type === "arrow_expression_clause") {
        c.emit(join([header, "which returns", c.speak(body.namedChild(0))]), n);
        return;
      }
      if (!body) {
        c.emit(header, n);
        return;
      }
      c.scope(n, header, body, `end of method ${name}`);
    },
    constructor_declaration: (n, c) => {
      const mods = modifiers(n, c);
      const name = declName(n, c);
      const params = parameters(c.field(n, "parameters"), c);
      const init2 = n.namedChildren.find((x) => x.type === "constructor_initializer");
      const chain = init2 ? `, calling ${c.speak(init2)}` : "";
      c.scope(n, join([mods, "constructor for", name, params + chain]), c.field(n, "body"), `end of constructor`);
    },
    constructor_initializer: (n, c) => join([n.child(1)?.text ?? "base", "with", c.speak(n.namedChildren.find((x) => x.type === "argument_list") ?? null) || "nothing"]),
    property_declaration: (n, c) => {
      const mods = modifiers(n, c);
      const t = typeOf(c.field(n, "type"), c);
      const name = declName(n, c);
      const accessors = c.field(n, "accessors");
      const value = c.field(n, "value");
      if (value && value.type === "arrow_expression_clause") {
        return join([mods, "property", name, "of type", t, "which returns", c.speak(value.namedChild(0))]);
      }
      if (accessors) {
        const acc = accessors.namedChildren.map((a) => a.text.split(/[\s{;]/)[0]).filter(Boolean);
        const hasBody = accessors.namedChildren.some((a) => a.namedChildCount > 0);
        if (hasBody && c.verbosity !== "skim") {
          c.emit(join([mods, "property", name, "of type", t + ","]), n);
          for (const a of accessors.namedChildren) {
            const kind = a.text.split(/[\s{;]/)[0];
            const body = a.namedChildren.find((x) => x.type === "block" || x.type === "arrow_expression_clause");
            if (!body) {
              c.emit(`${kind},`, a);
              continue;
            }
            if (body.type === "arrow_expression_clause") c.emit(join([kind, "returns", c.speak(body.namedChild(0))]), a);
            else {
              c.emit(`${kind},`, a);
              c.walk(body);
            }
          }
          return;
        }
        return join([mods, "property", name, "of type", t, `with ${acc.join(" and ")}`, value ? `initialised to ${c.speak(value)}` : ""]);
      }
      return join([mods, "property", name, "of type", t]);
    },
    field_declaration: (n, c) => {
      const mods = modifiers(n, c);
      const decl = n.namedChildren.find((x) => x.type === "variable_declaration");
      return join([mods, "field", decl ? c.speak(decl) : ""]);
    },
    event_field_declaration: (n, c) => {
      const decl = n.namedChildren.find((x) => x.type === "variable_declaration");
      return join([modifiers(n, c), "event", decl ? c.speak(decl) : ""]);
    },
    variable_declaration: (n, c) => {
      const t = typeOf(c.field(n, "type"), c);
      const decls = n.namedChildren.filter((x) => x.type === "variable_declarator").map((d) => c.speak(d));
      if (t === "var") return decls.join(", and ");
      return decls.map((d) => `${d}, of type ${t}`).join(", and ");
    },
    variable_declarator: (n, c) => {
      const name = c.speak(n.namedChild(0));
      const eq = n.namedChildren.find((x) => x.type === "equals_value_clause");
      return eq ? `${name} equals ${c.speak(eq.namedChild(0))}` : name;
    },
    local_declaration_statement: (n, c) => {
      const decl = n.namedChildren.find((x) => x.type === "variable_declaration");
      const t = decl ? typeOf(c.field(decl, "type"), c) : "";
      const inner = decl ? c.speak(decl) : c.children(n);
      return t === "var" ? `var ${inner}` : inner;
    },
    expression_statement: (n, c) => c.speak(n.namedChild(0)),
    return_statement: (n, c) => n.namedChildCount ? `return ${c.speak(n.namedChild(0))}` : "return",
    throw_statement: (n, c) => `throw ${c.speak(n.namedChild(0))}`,
    throw_expression: (n, c) => `throw ${c.speak(n.namedChild(0))}`,
    yield_statement: (n, c) => `yield ${c.named(n, " ")}`,
    break_statement: () => "break",
    continue_statement: () => "continue",
    if_statement: (n, c) => {
      const cond = c.speak(c.field(n, "condition"));
      c.emit(`if ${cond},`, n);
      const cons = c.field(n, "consequence");
      if (cons) c.statement(cons);
      const alt = c.field(n, "alternative");
      if (alt) {
        if (alt.type === "if_statement") {
          c.emit("else,", alt);
          c.statement(alt);
        } else {
          c.emit("else,", alt);
          c.statement(alt);
        }
      }
    },
    for_each_statement: (n, c) => {
      const left = c.speak(c.field(n, "left"));
      const right = c.speak(c.field(n, "right"));
      c.scope(n, `for each ${left} in ${right}`, c.field(n, "body"), "end for each");
    },
    for_statement: (n, c) => {
      const init2 = c.speak(c.field(n, "initializer"));
      const cond = c.speak(c.field(n, "condition"));
      const upd = c.speak(c.field(n, "update"));
      c.scope(n, join(["for", init2 ? `starting with ${init2}` : "", cond ? `while ${cond}` : "", upd ? `stepping ${upd}` : ""]), c.field(n, "body"), "end for");
    },
    while_statement: (n, c) => c.scope(n, `while ${c.speak(c.field(n, "condition"))}`, c.field(n, "body"), "end while"),
    do_statement: (n, c) => {
      c.scope(n, "do", c.field(n, "body"));
      c.emit(`while ${c.speak(c.field(n, "condition"))}`, n);
    },
    try_statement: (n, c) => {
      c.emit("try,", n);
      c.walk(c.field(n, "body"));
      for (const ch of n.namedChildren) {
        if (ch.type === "catch_clause") {
          const decl = ch.namedChildren.find((x) => x.type === "catch_declaration");
          const filter = ch.namedChildren.find((x) => x.type === "catch_filter_clause");
          c.emit(join(["catch", decl ? typeOf(c.field(decl, "type"), c) : "", decl && c.field(decl, "name") ? `as ${c.speak(c.field(decl, "name"))}` : "", filter ? `when ${c.speak(filter.namedChild(0))}` : ""]) + ",", ch);
          const body = c.field(ch, "body") ?? ch.namedChildren.find((x) => x.type === "block");
          if (body && body.namedChildCount === 0) c.emit("and do nothing.", ch);
          else c.walk(body);
        } else if (ch.type === "finally_clause") {
          c.emit("finally,", ch);
          c.walk(ch.namedChildren.find((x) => x.type === "block"));
        }
      }
    },
    lock_statement: (n, c) => c.scope(n, `lock on ${c.speak(n.namedChild(0))}`, c.field(n, "body") ?? n.namedChild(1), "end lock"),
    using_statement: (n, c) => {
      const first = n.namedChild(0);
      const body = c.field(n, "body") ?? n.namedChild(n.namedChildCount - 1);
      c.scope(n, `using ${c.speak(first)}`, body === first ? null : body, "end using");
    },
    switch_statement: (n, c) => {
      c.emit(`switch on ${c.speak(c.field(n, "value") ?? n.namedChild(0))},`, n);
      const body = c.field(n, "body") ?? n.namedChildren.find((x) => x.type === "switch_body");
      if (!body) return;
      for (const section of body.namedChildren) {
        const labels = section.namedChildren.filter((x) => /switch_label$/.test(x.type)).map((l) => l.type === "default_switch_label" ? "default" : c.speak(l.namedChild(0)));
        c.emit(`case ${labels.join(", or ")},`, section);
        for (const st of section.namedChildren.filter((x) => !/switch_label$/.test(x.type))) c.statement(st);
      }
    },
    switch_expression: (n, c) => {
      const arms = n.namedChildren.filter((x) => x.type === "switch_expression_arm").map((a) => {
        const pat = c.speak(a.namedChild(0));
        const when = a.namedChildren.find((x) => x.type === "when_clause");
        const expr = a.namedChild(a.namedChildCount - 1);
        return join([`when ${pat}`, when ? `and ${c.speak(when.namedChild(0))}` : "", `then ${c.speak(expr)}`]);
      });
      return `switch on ${c.speak(n.namedChild(0))}, ${arms.join(", ")}`;
    },
    await_expression: (n, c) => `await ${c.speak(n.namedChild(0))}`,
    invocation_expression: (n, c) => {
      const fn = c.speak(c.field(n, "function"));
      const args = c.field(n, "arguments");
      const list = args ? c.named(args, ", ") : "";
      return list ? `${fn} of ${list}` : `${fn}`;
    },
    argument: (n, c) => {
      const name = c.field(n, "name");
      const mods = n.children.filter((x) => x.type === "ref" || x.type === "out" || x.type === "in").map((x) => x.text);
      const value = n.namedChild(n.namedChildCount - 1);
      return join([name ? `${c.speak(name)} colon` : "", mods.join(" "), c.speak(value)]);
    },
    member_access_expression: (n, c) => `${c.speak(c.field(n, "expression"))} dot ${c.speak(c.field(n, "name"))}`,
    conditional_access_expression: (n, c) => `${c.speak(n.namedChild(0))}, if not null, ${c.speak(n.namedChild(1))}`,
    member_binding_expression: (n, c) => `dot ${c.speak(n.namedChild(0))}`,
    element_access_expression: (n, c) => `${c.speak(c.field(n, "expression"))} at ${c.named(n.namedChild(1), ", ")}`,
    element_binding_expression: (n, c) => `at ${c.named(n, ", ")}`,
    lambda_expression: (n, c) => {
      const params = c.field(n, "parameters") ?? n.namedChild(0);
      const body = c.field(n, "body") ?? n.namedChild(n.namedChildCount - 1);
      const p = params ? params.type === "parameter_list" ? c.named(params, " and ") : c.speak(params) : "";
      const isAsync = n.children.some((x) => x.type === "async");
      const bodyText = body && body.type === "block" ? blockInline(body, c) : c.speak(body);
      return join([isAsync ? "async" : "", p || "nothing", "goes to", bodyText]);
    },
    object_creation_expression: (n, c) => {
      const t = typeOf(c.field(n, "type"), c);
      const args = c.field(n, "arguments");
      const init2 = c.field(n, "initializer");
      return join(["new", t, args && args.namedChildCount ? `of ${c.named(args, ", ")}` : "", init2 ? `with ${c.named(init2, ", ")}` : ""]);
    },
    implicit_object_creation_expression: (n, c) => {
      const args = c.field(n, "arguments");
      const init2 = c.field(n, "initializer");
      return join(["new", args && args.namedChildCount ? `of ${c.named(args, ", ")}` : "", init2 ? `with ${c.named(init2, ", ")}` : ""]);
    },
    with_expression: (n, c) => `${c.speak(n.namedChild(0))} with ${c.named(n.namedChild(1), ", ")}`,
    initializer_expression: (n, c) => c.named(n, ", "),
    collection_expression: (n, c) => n.namedChildCount ? `a list of ${c.named(n, ", ")}` : "an empty list",
    assignment_expression: (n, c) => {
      const opNode = c.field(n, "operator") ?? n.children.find((x) => x.type === "assignment_operator") ?? null;
      const op = opNode?.text ?? "=";
      const left = c.speak(c.field(n, "left"));
      const right = c.speak(c.field(n, "right"));
      if (op === "=") return `${left} equals ${right}`;
      if (op === "+=") return `add ${right} to ${left}`;
      if (op === "-=") return `subtract ${right} from ${left}`;
      if (op === "??=") return `${left} defaults to ${right}`;
      if (op === "|=") return `${left} or equals ${right}`;
      if (op === "&=") return `${left} and equals ${right}`;
      return `${left} ${opNode ? c.leaf(opNode) : op} ${right}`;
    },
    binary_expression: (n, c) => {
      const op = c.field(n, "operator");
      return join([c.speak(c.field(n, "left")), op ? c.leaf(op) : "", c.speak(c.field(n, "right"))]);
    },
    prefix_unary_expression: (n, c) => {
      const op = n.child(0)?.text ?? "";
      const operand = c.speak(n.namedChild(0));
      if (op === "!") return `not ${operand}`;
      if (op === "-") return `negative ${operand}`;
      if (op === "++") return `increment ${operand}`;
      if (op === "--") return `decrement ${operand}`;
      return join([c.leaf(n.child(0)), operand]);
    },
    postfix_unary_expression: (n, c) => {
      const op = n.child(n.childCount - 1)?.text ?? "";
      const operand = c.speak(n.namedChild(0));
      if (op === "++") return `${operand} plus plus`;
      if (op === "--") return `${operand} minus minus`;
      if (op === "!") return `${operand} not null`;
      return join([operand, op]);
    },
    conditional_expression: (n, c) => `if ${c.speak(c.field(n, "condition"))}, then ${c.speak(c.field(n, "consequence"))}, otherwise ${c.speak(c.field(n, "alternative"))}`,
    is_pattern_expression: (n, c) => `${c.speak(c.field(n, "expression"))} is ${c.speak(c.field(n, "pattern"))}`,
    is_expression: (n, c) => `${c.speak(n.namedChild(0))} is ${typeOf(n.namedChild(1), c)}`,
    as_expression: (n, c) => `${c.speak(n.namedChild(0))} as ${typeOf(n.namedChild(1), c)}`,
    cast_expression: (n, c) => `${c.speak(c.field(n, "value"))} cast to ${typeOf(c.field(n, "type"), c)}`,
    parenthesized_expression: (n, c) => c.speak(n.namedChild(0)),
    parenthesized_pattern: (n, c) => c.speak(n.namedChild(0)),
    negated_pattern: (n, c) => `not ${c.speak(n.namedChild(0))}`,
    and_pattern: (n, c) => `${c.speak(n.namedChild(0))} and ${c.speak(n.namedChild(1))}`,
    or_pattern: (n, c) => `${c.speak(n.namedChild(0))} or ${c.speak(n.namedChild(1))}`,
    relational_pattern: (n, c) => join([c.leaf(n.child(0)), c.speak(n.namedChild(0))]),
    declaration_pattern: (n, c) => join([typeOf(c.field(n, "type"), c), c.field(n, "name") ? `named ${c.speak(c.field(n, "name"))}` : ""]),
    var_pattern: (n, c) => `var ${c.named(n, " ")}`,
    property_pattern_clause: (n, c) => n.namedChildCount ? `with ${c.named(n, " and ")}` : "anything",
    recursive_pattern: (n, c) => c.children(n),
    type_pattern: (n, c) => typeOf(n.namedChild(0), c),
    constant_pattern: (n, c) => c.speak(n.namedChild(0)),
    discard: () => "anything",
    default_expression: () => "default",
    typeof_expression: (n, c) => `type of ${typeOf(n.namedChild(0), c)}`,
    sizeof_expression: (n, c) => `size of ${typeOf(n.namedChild(0), c)}`,
    tuple_expression: (n, c) => `tuple of ${c.named(n, " and ")}`,
    range_expression: (n, c) => n.namedChildCount === 2 ? `${c.speak(n.namedChild(0))} up to ${c.speak(n.namedChild(1))}` : n.namedChildCount === 1 ? n.text.startsWith("..") ? `up to ${c.speak(n.namedChild(0))}` : `from ${c.speak(n.namedChild(0))}` : "everything",
    interpolated_string_expression: (n, c) => {
      const parts = n.namedChildren.map((p) => p.type === "interpolation" ? `, ${c.speak(p.namedChild(0))}, ` : p.text);
      return speakStringLiteral(`"${parts.join("")}"`);
    },
    string_literal: (n) => speakStringLiteral(n.text),
    verbatim_string_literal: (n) => speakStringLiteral(n.text),
    raw_string_literal: (n) => speakStringLiteral(n.text),
    character_literal: (n) => `the character ${n.text.replace(/'/g, "")}`,
    integer_literal: (n) => speakNumber(n.text),
    real_literal: (n) => speakNumber(n.text),
    boolean_literal: (n) => n.text,
    null_literal: () => "null",
    this_expression: () => "this",
    base_expression: () => "base",
    generic_name: (n, c) => typeOf(n, c),
    nullable_type: (n, c) => typeOf(n, c),
    array_type: (n, c) => typeOf(n, c),
    predefined_type: (n, c) => typeOf(n, c),
    qualified_name: (n, c) => qualifiedName(n, c),
    identifier: (n) => splitIdentifier(n.text),
    modifier: (n) => n.text,
    arrow_expression_clause: (n, c) => `returns ${c.speak(n.namedChild(0))}`,
    equals_value_clause: (n, c) => `equals ${c.speak(n.namedChild(0))}`,
    type_argument_list: (n, c) => c.named(n, " and "),
    argument_list: (n, c) => c.named(n, ", "),
    parameter_list: (n, c) => parameters(n, c),
    global_statement: (n, c) => c.speak(n.namedChild(0)),
    block: (n, c) => blockInline(n, c),
    checked_expression: (n, c) => `checked ${c.speak(n.namedChild(0))}`,
    anonymous_object_creation_expression: (n, c) => `new object with ${c.named(n, ", ")}`,
    query_expression: (n, c) => c.named(n, " ")
  }
};
function qualifiedName(n, c) {
  return n.namedChildren.map((part) => part.type === "qualified_name" ? qualifiedName(part, c) : typeOf(part, c)).join(" dot ");
}
function blockInline(b, c) {
  if (b.namedChildCount === 0) return "do nothing";
  const inner = new Ctx(c.rules, c.verbosity, c.source);
  inner.walk(b);
  return inner.chunks.map((ch) => ch.text).join(" ");
}

// src/verbalize/typescript.ts
function typeOf2(n, c) {
  if (!n) return "";
  switch (n.type) {
    case "type_annotation":
      return typeOf2(n.namedChild(0), c);
    case "predefined_type":
      return n.text;
    case "type_identifier":
      return splitIdentifier(n.text);
    case "nested_type_identifier":
      return c.children(n, " ");
    case "generic_type": {
      const name = typeOf2(c.field(n, "name"), c);
      const args = c.field(n, "type_arguments");
      const list = [];
      if (args) for (let i = 0; i < args.namedChildCount; i++) list.push(typeOf2(args.namedChild(i), c));
      return `${name} of ${list.join(" and ")}`;
    }
    case "union_type":
      return n.namedChildren.map((x) => typeOf2(x, c)).join(" or ");
    case "intersection_type":
      return n.namedChildren.map((x) => typeOf2(x, c)).join(" and ");
    case "array_type":
      return `array of ${typeOf2(n.namedChild(0), c)}`;
    case "readonly_type":
      return `read only ${typeOf2(n.namedChild(0), c)}`;
    case "literal_type":
      return c.speak(n.namedChild(0));
    case "tuple_type":
      return `tuple of ${n.namedChildren.map((x) => typeOf2(x, c)).join(" and ")}`;
    case "function_type":
      return `function ${parameters2(c.field(n, "parameters"), c)} returning ${typeOf2(c.field(n, "return_type"), c)}`;
    case "object_type":
      return n.namedChildCount ? `object with ${c.named(n, ", ")}` : "empty object";
    case "parenthesized_type":
      return typeOf2(n.namedChild(0), c);
    case "type_predicate":
      return c.children(n, " ");
    case "index_type_query":
      return `key of ${typeOf2(n.namedChild(0), c)}`;
    case "lookup_type":
      return `${typeOf2(n.namedChild(0), c)} at ${typeOf2(n.namedChild(1), c)}`;
    default:
      return c.speak(n);
  }
}
function parameters2(list, c) {
  if (!list || list.namedChildCount === 0) return "taking nothing";
  const parts = [];
  for (const p of list.namedChildren) {
    const pattern = c.field(p, "pattern") ?? p.namedChild(0);
    const t = c.field(p, "type");
    const value = c.field(p, "value");
    const optional = p.type === "optional_parameter";
    const rest = pattern?.type === "rest_pattern";
    const name = pattern ? rest ? `the rest as ${c.speak(pattern.namedChild(0))}` : c.speak(pattern) : c.speak(p);
    parts.push(join([name, optional ? "optionally" : "", t ? `of type ${typeOf2(t, c)}` : "", value ? `defaulting to ${c.speak(value)}` : ""]));
  }
  return `taking ${parts.join(", and ")}`;
}
function modifiers2(n) {
  const mods = [];
  for (const ch of n.children) {
    if (ch.type === "accessibility_modifier" || ch.type === "override_modifier" || ["static", "async", "readonly", "abstract", "declare", "export", "default"].includes(ch.type)) {
      mods.push(ch.text);
    }
  }
  return mods.join(" ");
}
function functionLike(kind) {
  return (n, c) => {
    const name = c.speak(c.field(n, "name"));
    const params = parameters2(c.field(n, "parameters"), c);
    const ret = c.field(n, "return_type");
    const isAsync = n.children.some((x) => x.type === "async");
    const header = join([modifiers2(n), isAsync && !modifiers2(n).includes("async") ? "async" : "", kind, name, params, ret ? `returning ${typeOf2(ret, c)}` : ""]);
    c.scope(n, header, c.field(n, "body"), `end of ${kind} ${name}`);
  };
}
var typescriptRules = {
  containers: /* @__PURE__ */ new Set(["program", "statement_block", "class_body", "switch_body", "else_clause"]),
  comments: /* @__PURE__ */ new Set(["comment"]),
  noise: /* @__PURE__ */ new Set(["import_statement", "decorator", "hash_bang_line"]),
  skimTypes: /* @__PURE__ */ new Set([
    "function_declaration",
    "generator_function_declaration",
    "class_declaration",
    "abstract_class_declaration",
    "method_definition",
    "abstract_method_signature",
    "public_field_definition",
    "interface_declaration",
    "type_alias_declaration",
    "enum_declaration",
    "lexical_declaration",
    "variable_declaration",
    "export_statement",
    "method_signature",
    "property_signature"
  ]),
  handlers: {
    export_statement: (n, c) => {
      const decl = c.field(n, "declaration") ?? n.namedChild(n.namedChildCount - 1);
      if (decl && !["export_clause", "string"].includes(decl.type)) {
        c.pendingPrefix = n.children.some((x) => x.type === "default") ? "export default" : "export";
        c.statement(decl);
        c.pendingPrefix = "";
        return;
      }
      c.emit(`export ${c.named(n, ", ")}`, n);
    },
    function_declaration: functionLike("function"),
    generator_function_declaration: functionLike("generator function"),
    method_definition: functionLike("method"),
    method_signature: (n, c) => join([modifiers2(n), "method", c.speak(c.field(n, "name")), parameters2(c.field(n, "parameters"), c), c.field(n, "return_type") ? `returning ${typeOf2(c.field(n, "return_type"), c)}` : ""]),
    abstract_method_signature: (n, c) => join(["abstract method", c.speak(c.field(n, "name")), parameters2(c.field(n, "parameters"), c)]),
    class_declaration: (n, c) => {
      const name = c.speak(c.field(n, "name"));
      const heritage = n.namedChildren.find((x) => x.type === "class_heritage");
      const her = heritage ? heritage.namedChildren.map((h) => h.type === "extends_clause" ? `extending ${c.named(h, " and ")}` : `implementing ${c.named(h, " and ")}`).join(", ") : "";
      c.scope(n, join([modifiers2(n), "class", name, her]), c.field(n, "body"), `end of class ${name}`);
    },
    abstract_class_declaration: (n, c) => {
      const name = c.speak(c.field(n, "name"));
      c.scope(n, join(["abstract class", name]), c.field(n, "body"), `end of class ${name}`);
    },
    interface_declaration: (n, c) => {
      const name = c.speak(c.field(n, "name"));
      const body = c.field(n, "body");
      c.emit(join(["interface", name, "with"]) + ",", n);
      if (body) for (const m of body.namedChildren) c.statement(m);
    },
    property_signature: (n, c) => join([modifiers2(n), c.speak(c.field(n, "name")), n.children.some((x) => x.type === "?") ? "optional" : "", c.field(n, "type") ? `of type ${typeOf2(c.field(n, "type"), c)}` : ""]),
    public_field_definition: (n, c) => {
      const t = c.field(n, "type");
      const v = c.field(n, "value");
      return join([modifiers2(n), "field", c.speak(c.field(n, "name")), t ? `of type ${typeOf2(t, c)}` : "", v ? `equals ${c.speak(v)}` : ""]);
    },
    type_alias_declaration: (n, c) => join(["type", c.speak(c.field(n, "name")), "is", typeOf2(c.field(n, "value"), c)]),
    enum_declaration: (n, c) => {
      const body = c.field(n, "body");
      return join(["enum", c.speak(c.field(n, "name")), "with values", body ? c.named(body, ", ") : ""]);
    },
    enum_assignment: (n, c) => `${c.speak(c.field(n, "name"))} equals ${c.speak(c.field(n, "value"))}`,
    lexical_declaration: (n, c) => {
      const kind = n.child(0)?.text ?? "let";
      return `${kind} ${n.namedChildren.filter((x) => x.type === "variable_declarator").map((d) => c.speak(d)).join(", and ")}`;
    },
    variable_declaration: (n, c) => `var ${n.namedChildren.filter((x) => x.type === "variable_declarator").map((d) => c.speak(d)).join(", and ")}`,
    variable_declarator: (n, c) => {
      const name = c.speak(c.field(n, "name"));
      const t = c.field(n, "type");
      const v = c.field(n, "value");
      return join([name, t ? `of type ${typeOf2(t, c)}` : "", v ? `equals ${c.speak(v)}` : ""]);
    },
    expression_statement: (n, c) => c.speak(n.namedChild(0)),
    return_statement: (n, c) => n.namedChildCount ? `return ${c.speak(n.namedChild(0))}` : "return",
    throw_statement: (n, c) => `throw ${c.speak(n.namedChild(0))}`,
    break_statement: () => "break",
    continue_statement: () => "continue",
    empty_statement: () => "",
    if_statement: (n, c) => {
      c.emit(`if ${c.speak(c.field(n, "condition"))},`, n);
      const cons = c.field(n, "consequence");
      if (cons) c.statement(cons);
      const alt = c.field(n, "alternative");
      if (alt) {
        c.emit("else,", alt);
        c.walk(alt);
      }
    },
    for_statement: (n, c) => {
      const init2 = c.speak(c.field(n, "initializer"));
      const cond = c.speak(c.field(n, "condition"));
      const inc = c.speak(c.field(n, "increment"));
      c.scope(n, join(["for", init2 ? `starting with ${init2}` : "", cond ? `while ${cond}` : "", inc ? `stepping ${inc}` : ""]), c.field(n, "body"), "end for");
    },
    for_in_statement: (n, c) => {
      const kind = n.children.some((x) => x.type === "of") ? "of" : "in";
      const left = c.speak(c.field(n, "left"));
      const right = c.speak(c.field(n, "right"));
      c.scope(n, `for each ${left} ${kind} ${right}`, c.field(n, "body"), "end for each");
    },
    while_statement: (n, c) => c.scope(n, `while ${c.speak(c.field(n, "condition"))}`, c.field(n, "body"), "end while"),
    do_statement: (n, c) => {
      c.scope(n, "do", c.field(n, "body"));
      c.emit(`while ${c.speak(c.field(n, "condition"))}`, n);
    },
    try_statement: (n, c) => {
      c.emit("try,", n);
      c.walk(c.field(n, "body"));
      const handler = c.field(n, "handler");
      if (handler) {
        const param = c.field(handler, "parameter");
        c.emit(join(["catch", param ? `as ${c.speak(param)}` : ""]) + ",", handler);
        const body = c.field(handler, "body");
        if (body && body.namedChildCount === 0) c.emit("and do nothing.", handler);
        else c.walk(body);
      }
      const fin = c.field(n, "finalizer");
      if (fin) {
        c.emit("finally,", fin);
        c.walk(c.field(fin, "body"));
      }
    },
    switch_statement: (n, c) => {
      c.emit(`switch on ${c.speak(c.field(n, "value"))},`, n);
      const body = c.field(n, "body");
      if (!body) return;
      for (const sec of body.namedChildren) {
        if (sec.type === "switch_case") c.emit(`case ${c.speak(c.field(sec, "value"))},`, sec);
        else c.emit("default,", sec);
        for (const st of sec.namedChildren) {
          if (sec.type === "switch_case" && st === c.field(sec, "value")) continue;
          c.statement(st);
        }
      }
    },
    parenthesized_expression: (n, c) => c.speak(n.namedChild(0)),
    await_expression: (n, c) => `await ${c.speak(n.namedChild(0))}`,
    call_expression: (n, c) => {
      const fn = c.speak(c.field(n, "function"));
      const args = c.field(n, "arguments");
      if (args && args.type === "template_string") return `${fn} tagged ${c.speak(args)}`;
      const list = args ? c.named(args, ", ") : "";
      return list ? `${fn} of ${list}` : fn;
    },
    new_expression: (n, c) => {
      const args = c.field(n, "arguments");
      const list = args ? c.named(args, ", ") : "";
      return join(["new", c.speak(c.field(n, "constructor")), list ? `of ${list}` : ""]);
    },
    member_expression: (n, c) => {
      const optional = n.children.some((x) => x.type === "optional_chain");
      return `${c.speak(c.field(n, "object"))}${optional ? ", if not null," : ""} dot ${c.speak(c.field(n, "property"))}`;
    },
    subscript_expression: (n, c) => `${c.speak(c.field(n, "object"))} at ${c.speak(c.field(n, "index"))}`,
    non_null_expression: (n, c) => `${c.speak(n.namedChild(0))} not null`,
    as_expression: (n, c) => `${c.speak(n.namedChild(0))} as ${typeOf2(n.namedChild(1), c)}`,
    satisfies_expression: (n, c) => `${c.speak(n.namedChild(0))} satisfies ${typeOf2(n.namedChild(1), c)}`,
    type_assertion: (n, c) => c.speak(n.namedChild(n.namedChildCount - 1)),
    assignment_expression: (n, c) => `${c.speak(c.field(n, "left"))} equals ${c.speak(c.field(n, "right"))}`,
    augmented_assignment_expression: (n, c) => {
      const op = c.field(n, "operator")?.text ?? "";
      const left = c.speak(c.field(n, "left"));
      const right = c.speak(c.field(n, "right"));
      if (op === "+=") return `add ${right} to ${left}`;
      if (op === "-=") return `subtract ${right} from ${left}`;
      if (op === "??=") return `${left} defaults to ${right}`;
      if (op === "||=") return `${left} or equals ${right}`;
      return `${left} ${c.leaf(c.field(n, "operator"))} ${right}`;
    },
    binary_expression: (n, c) => {
      const op = c.field(n, "operator");
      const opText = op?.text;
      if (opText === "instanceof") return `${c.speak(c.field(n, "left"))} is an instance of ${c.speak(c.field(n, "right"))}`;
      if (opText === "in") return `${c.speak(c.field(n, "left"))} in ${c.speak(c.field(n, "right"))}`;
      return join([c.speak(c.field(n, "left")), op ? c.leaf(op) : "", c.speak(c.field(n, "right"))]);
    },
    unary_expression: (n, c) => {
      const op = c.field(n, "operator")?.text ?? "";
      const arg = c.speak(c.field(n, "argument"));
      if (op === "!") return `not ${arg}`;
      if (op === "-") return `negative ${arg}`;
      if (op === "typeof") return `type of ${arg}`;
      if (op === "void") return `void ${arg}`;
      if (op === "delete") return `delete ${arg}`;
      return join([c.leaf(c.field(n, "operator")), arg]);
    },
    update_expression: (n, c) => {
      const op = c.field(n, "operator")?.text ?? "";
      const arg = c.speak(c.field(n, "argument"));
      return op === "++" ? `${arg} plus plus` : `${arg} minus minus`;
    },
    ternary_expression: (n, c) => `if ${c.speak(c.field(n, "condition"))}, then ${c.speak(c.field(n, "consequence"))}, otherwise ${c.speak(c.field(n, "alternative"))}`,
    arrow_function: (n, c) => {
      const params = c.field(n, "parameters") ?? c.field(n, "parameter");
      const body = c.field(n, "body");
      const p = params ? params.type === "formal_parameters" ? params.namedChildCount ? params.namedChildren.map((x) => c.speak(c.field(x, "pattern") ?? x.namedChild(0) ?? x)).join(" and ") : "nothing" : c.speak(params) : "nothing";
      const isAsync = n.children.some((x) => x.type === "async");
      const bodyText = body && body.type === "statement_block" ? blockInline2(body, c) : c.speak(body);
      return join([isAsync ? "async" : "", p, "goes to", bodyText]);
    },
    function_expression: (n, c) => {
      const body = c.field(n, "body");
      return join(["function", parameters2(c.field(n, "parameters"), c), "that", body ? blockInline2(body, c) : ""]);
    },
    object: (n, c) => n.namedChildCount ? `object with ${c.named(n, ", ")}` : "empty object",
    object_pattern: (n, c) => `destructure ${c.named(n, ", ")}`,
    array_pattern: (n, c) => `destructure array ${c.named(n, ", ")}`,
    pair: (n, c) => `${c.speak(c.field(n, "key"))} being ${c.speak(c.field(n, "value"))}`,
    pair_pattern: (n, c) => `${c.speak(c.field(n, "key"))} as ${c.speak(c.field(n, "value"))}`,
    shorthand_property_identifier: (n) => splitIdentifier(n.text),
    shorthand_property_identifier_pattern: (n) => splitIdentifier(n.text),
    spread_element: (n, c) => `spread of ${c.speak(n.namedChild(0))}`,
    rest_pattern: (n, c) => `the rest as ${c.speak(n.namedChild(0))}`,
    array: (n, c) => n.namedChildCount ? `a list of ${c.named(n, ", ")}` : "an empty list",
    template_string: (n) => speakStringLiteral(n.text),
    string: (n) => speakStringLiteral(n.text),
    number: (n) => speakNumber(n.text),
    regex: (n) => `regex ${n.text.replace(/^\/|\/[a-z]*$/g, "").split("").join(" ")}`,
    true: () => "true",
    false: () => "false",
    null: () => "null",
    undefined: () => "undefined",
    this: () => "this",
    super: () => "super",
    identifier: (n) => splitIdentifier(n.text),
    property_identifier: (n) => splitIdentifier(n.text),
    type_identifier: (n) => splitIdentifier(n.text),
    type_annotation: (n, c) => typeOf2(n, c),
    predefined_type: (n) => n.text,
    generic_type: (n, c) => typeOf2(n, c),
    union_type: (n, c) => typeOf2(n, c),
    array_type: (n, c) => typeOf2(n, c),
    arguments: (n, c) => c.named(n, ", "),
    formal_parameters: (n, c) => parameters2(n, c),
    statement_block: (n, c) => blockInline2(n, c),
    yield_expression: (n, c) => `yield ${c.speak(n.namedChild(0))}`,
    sequence_expression: (n, c) => c.named(n, ", then "),
    labeled_statement: (n, c) => `${c.speak(c.field(n, "label"))} label, ${c.speak(c.field(n, "body"))}`,
    debugger_statement: () => "debugger"
  }
};
function blockInline2(b, c) {
  if (b.namedChildCount === 0) return "do nothing";
  const inner = new Ctx(c.rules, c.verbosity, c.source);
  inner.walk(b);
  return inner.chunks.map((ch) => ch.text).join(" ");
}

// src/verbalize/markdown.ts
function inlinePlain(s) {
  let t = s;
  t = t.replace(/\[\[([^\]]+)\]\]/g, "$1");
  t = t.replace(/!\[([^\]]*)\]\([^)]*\)/g, "$1");
  t = t.replace(/\[([^\]]+)\]\([^)]*\)/g, "$1");
  t = t.replace(/`([^`]*)`/g, "$1");
  t = t.replace(/\*\*([^*]+)\*\*/g, "$1");
  t = t.replace(/__([^_]+)__/g, "$1");
  t = t.replace(/(^|\s)\*([^*\s][^*]*)\*(?=\s|$|[.,;:])/g, "$1$2");
  t = t.replace(/(^|\s)_([^_\s][^_]*)_(?=\s|$|[.,;:])/g, "$1$2");
  t = t.replace(/<\/?[a-zA-Z][^>]*>/g, "");
  t = t.replace(/\*\*/g, "").replace(/~~/g, "");
  return t.replace(/[ \t]+/g, " ").trim();
}
function endSentence2(t) {
  const u = t.trim().replace(/[,\s]+$/, "");
  if (!u) return "";
  return /[.!?:]$/.test(u) ? u : u + ".";
}
function isTableRow(line) {
  const t = line.trim();
  return t.startsWith("|") && t.length > 2 && t.indexOf("|", 1) > 0;
}
function isTableSeparator(line) {
  return /^\s*\|?\s*:?-{2,}:?\s*(\|\s*:?-{2,}:?\s*)*\|?\s*$/.test(line);
}
function splitRow(line) {
  const t = line.trim().replace(/^\|/, "").replace(/\|$/, "");
  return t.split(/(?<!\\)\|/).map((c) => inlinePlain(c.replace(/\\\|/g, "|")));
}
var CODE_LANGS = /* @__PURE__ */ new Set(["cs", "csharp", "c#", "ts", "typescript", "tsx", "js", "javascript", "jsx", "json", "jsonc", "xml", "html", "razor", "cshtml", "css", "scss", "yaml", "yml", "toml", "ini", "sh", "bash", "zsh", "shell", "powershell", "ps1", "pwsh", "cmd", "bat", "python", "py", "sql", "go", "rust", "rs", "java", "kotlin", "kt", "swift", "c", "cpp", "h", "hpp", "diff", "patch", "dockerfile", "makefile", "gradle", "proto", "graphql", "regex", "mermaid"]);
function segmentsOf(line) {
  const out = [];
  const re = /[^ \t]+(?: [^ \t]+)*/g;
  let m;
  while ((m = re.exec(line)) !== null) out.push({ start: m.index, text: m[0] });
  return out;
}
function columnTable(lines, from, to) {
  const rows = [];
  for (let k = from; k <= to; k++) {
    const segs = segmentsOf(lines[k]);
    if (segs.length > 0) rows.push({ index: k, segs });
  }
  if (rows.length < 2) return void 0;
  const starts = [];
  for (const r of rows) for (let j = 1; j < r.segs.length; j++) starts.push(r.segs[j].start);
  starts.sort((a, b) => a - b);
  const interior = [];
  for (let k = 0; k < starts.length; ) {
    let e = k;
    while (e + 1 < starts.length && starts[e + 1] - starts[k] <= 2) e++;
    if (e - k + 1 >= 2) interior.push(starts[k]);
    k = e + 1;
  }
  if (interior.length === 0) return void 0;
  const multi = rows.filter((r) => r.segs.length >= 2).length;
  if (multi * 2 < rows.length) return void 0;
  const anchors = [0, ...interior];
  const colOf = (start) => {
    let c = 0;
    for (let a = 0; a < anchors.length; a++) if (anchors[a] <= start) c = a;
    return c;
  };
  const out = [];
  let cur;
  for (const r of rows) {
    const continuation = r.segs[0].start > 0 && cur !== void 0;
    if (!continuation) {
      cur = { cells: new Array(anchors.length).fill(""), start: r.index, end: r.index };
      out.push(cur);
    }
    r.segs.forEach((seg, j) => {
      const floor = continuation ? 0 : j;
      const c = Math.min(anchors.length - 1, Math.max(floor, colOf(seg.start)));
      cur.cells[c] = cur.cells[c] ? `${cur.cells[c]} ${seg.text}` : seg.text;
    });
    cur.end = r.index;
  }
  return out;
}
function isBlockStart(line) {
  const t = line.trim();
  return !t || isTableRow(line) || /^(```|~~~)/.test(t) || /^#{1,6}\s/.test(t) || /^([-*+]|\d+[.)])\s+/.test(t) || /^>/.test(t) || /^(---|\*\*\*|___)\s*$/.test(t);
}
function verbalizeMarkdown(source) {
  const chunks = [];
  const lines = source.split(/\r?\n/);
  const push = (text, start, end) => {
    const t = endSentence2(text);
    if (t) chunks.push({ text: t, startLine: start, endLine: end, startCol: 0, endCol: (lines[end] ?? "").length });
  };
  let i = 0;
  let para = [];
  let paraStart = 0;
  const flushPara = (end) => {
    if (para.length === 0) return;
    push(inlinePlain(para.join(" ")), paraStart, end);
    para = [];
  };
  while (i < lines.length) {
    const line = lines[i];
    const trimmed = line.trim();
    if (/^(```|~~~)/.test(trimmed)) {
      flushPara(i - 1);
      const fenceStart = i;
      const lang = trimmed.replace(/^(```|~~~)/, "").trim();
      i++;
      const bodyStart = i;
      while (i < lines.length && !/^(```|~~~)/.test(lines[i].trim())) i++;
      const bodyEnd = i - 1;
      if (lang) push(`${lang} block`, fenceStart, fenceStart);
      const table = CODE_LANGS.has(lang.toLowerCase()) ? void 0 : columnTable(lines, bodyStart, bodyEnd);
      if (table) {
        for (const row of table) push(row.cells.filter(Boolean).join(". "), row.start, row.end);
      } else {
        for (let k = bodyStart; k <= bodyEnd; k++) {
          const raw = lines[k];
          if (!raw.trim()) continue;
          const spoken = raw.trim().replace(/[ ]{2,}/g, ", ").replace(/\t+/g, ", ");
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
      if (hasHeader) push(`table with columns ${header.filter(Boolean).join(", ")}`, headerLine, headerLine);
      while (i < lines.length && isTableRow(lines[i])) {
        const cells = splitRow(lines[i]);
        const rowStart = i;
        i++;
        while (i < lines.length && !isBlockStart(lines[i])) {
          let last = cells.length - 1;
          while (last > 0 && !cells[last]) last--;
          cells[last] = `${cells[last]} ${inlinePlain(lines[i].replace(/\|\s*$/, ""))}`.trim();
          i++;
        }
        const parts = cells.map((c, idx) => {
          const h = header[idx] ?? "";
          if (!c) return "";
          return hasHeader && h ? `${h}: ${c}` : c;
        }).filter(Boolean);
        push(parts.join(". "), rowStart, i - 1);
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
        text += " " + lines[i].trim();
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

// src/verbalize/index.ts
var initialised = null;
var languages = /* @__PURE__ */ new Map();
var GRAMMAR_FILES = {
  csharp: "tree-sitter-c_sharp.wasm",
  typescript: "tree-sitter-typescript.wasm",
  typescriptreact: "tree-sitter-tsx.wasm",
  javascript: "tree-sitter-typescript.wasm",
  javascriptreact: "tree-sitter-tsx.wasm"
};
function joinDir(dir, file) {
  return dir.replace(/[\\/]+$/, "") + "/" + file;
}
function supportedLanguage(languageId) {
  return languageId in GRAMMAR_FILES;
}
async function init(grammarsDir) {
  if (!initialised) {
    initialised = import_web_tree_sitter.default.init({
      locateFile: (file) => joinDir(grammarsDir, file)
    });
  }
  await initialised;
  init.dir = grammarsDir;
}
async function languageFor(languageId) {
  const file = GRAMMAR_FILES[languageId];
  if (!file) throw new Error(`{other-project} Reader does not verbalize ${languageId}.`);
  const dir = init.dir;
  if (!dir) throw new Error("{other-project} Reader verbalizer is not initialised.");
  let lang = languages.get(file);
  if (!lang) {
    lang = await import_web_tree_sitter.default.Language.load(joinDir(dir, file));
    languages.set(file, lang);
  }
  return lang;
}
async function verbalize(source, languageId, verbosity) {
  const rules = languageId === "csharp" ? csharpRules : typescriptRules;
  const lang = await languageFor(languageId);
  const parser = new import_web_tree_sitter.default();
  parser.setLanguage(lang);
  const tree = parser.parse(source);
  const ctx = new Ctx(rules, verbosity, source);
  try {
    if (verbosity === "skim") ctx.walkSkim(tree.rootNode);
    else ctx.walk(tree.rootNode);
  } finally {
    tree.delete();
    parser.delete();
  }
  return ctx.chunks;
}
function verbalizePlain(source) {
  return verbalizeMarkdown(source);
}
function splitLong(chunks, maxChars) {
  const out = [];
  for (const ch of chunks) {
    if (ch.text.length <= maxChars) {
      out.push(ch);
      continue;
    }
    for (const piece of splitText(ch.text, maxChars)) out.push({ ...ch, text: piece });
  }
  return out;
}
function splitText(text, maxChars) {
  const pieces = [];
  const pack = (units, joiner) => {
    const packed = [];
    let acc = "";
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
  for (const s of pack(sentences, " ")) {
    if (s.length <= maxChars) {
      pieces.push(s);
      continue;
    }
    const clauses = s.split(/(?<=[,;:])\s+(?=\S)/);
    for (const c of pack(clauses, " ")) {
      if (c.length <= maxChars) {
        pieces.push(c);
        continue;
      }
      const words = c.split(/\s+/);
      pieces.push(...pack(words, " "));
    }
  }
  return pieces.map((p) => p.trim()).filter(Boolean);
}
// Annotate the CommonJS export names for ESM import in node:
0 && (module.exports = {
  init,
  splitLong,
  supportedLanguage,
  verbalize,
  verbalizePlain
});

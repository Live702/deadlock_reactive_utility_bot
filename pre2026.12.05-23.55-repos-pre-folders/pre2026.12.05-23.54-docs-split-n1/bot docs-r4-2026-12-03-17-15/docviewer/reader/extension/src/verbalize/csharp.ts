import type { SyntaxNode } from 'web-tree-sitter';
import { Ctx, LanguageRules, join, splitIdentifier, speakStringLiteral, speakNumber, article } from './common';

const TYPE_WORDS: Record<string, string> = {
  int: 'int', long: 'long', bool: 'bool', string: 'string', void: 'void', byte: 'byte', char: 'char',
  double: 'double', float: 'float', decimal: 'decimal', object: 'object', var: 'var', dynamic: 'dynamic',
};

function modifiers(n: SyntaxNode, c: Ctx): string {
  const mods: string[] = [];
  for (let i = 0; i < n.childCount; i++) {
    const ch = n.child(i);
    if (ch && ch.type === 'modifier') mods.push(ch.text);
  }
  if (c.verbosity === 'skim') return mods.filter((m) => m !== 'readonly' && m !== 'partial').join(' ');
  return mods.join(' ');
}

function typeOf(n: SyntaxNode | null, c: Ctx): string {
  if (!n) return '';
  switch (n.type) {
    case 'predefined_type':
      return TYPE_WORDS[n.text] ?? n.text;
    case 'implicit_type':
      return 'var';
    case 'nullable_type':
      return `nullable ${typeOf(n.namedChild(0), c)}`;
    case 'array_type':
      return `array of ${typeOf(c.field(n, 'type'), c)}`;
    case 'generic_name': {
      const name = c.speak(n.namedChild(0));
      const args = n.namedChild(1);
      const list: string[] = [];
      if (args) for (let i = 0; i < args.namedChildCount; i++) list.push(typeOf(args.namedChild(i), c));
      return `${name} of ${list.join(' and ')}`;
    }
    case 'qualified_name':
      return qualifiedName(n, c);
    case 'tuple_type':
      return `tuple of ${c.named(n, ' and ')}`;
    case 'pointer_type':
      return `pointer to ${typeOf(n.namedChild(0), c)}`;
    default:
      return c.speak(n);
  }
}

function parameters(list: SyntaxNode | null, c: Ctx): string {
  if (!list || list.namedChildCount === 0) return 'taking nothing';
  const parts: string[] = [];
  for (let i = 0; i < list.namedChildCount; i++) {
    const p = list.namedChild(i)!;
    if (p.type === 'parameter') {
      const t = typeOf(c.field(p, 'type'), c);
      const name = c.speak(c.field(p, 'name'));
      const def = p.namedChildren.find((x) => x.type === 'equals_value_clause');
      const mods = p.children.filter((x) => x.type === 'parameter_modifier').map((x) => x.text);
      parts.push(join([mods.join(' '), t, name, def ? `defaulting to ${c.speak(def.namedChild(0))}` : '']));
    } else {
      parts.push(c.speak(p));
    }
  }
  return `taking ${parts.join(', and ')}`;
}

function declName(n: SyntaxNode, c: Ctx): string {
  return c.speak(c.field(n, 'name'));
}

function typeDeclaration(kind: string) {
  return (n: SyntaxNode, c: Ctx): void => {
    const mods = modifiers(n, c);
    const name = declName(n, c);
    const bases = c.field(n, 'bases');
    const tparams = c.field(n, 'type_parameters');
    const baseText = bases ? `, which is ${bases.namedChildren.map((b) => article(typeOf(b, c))).join(' and ')}` : '';
    const generic = tparams ? ` of ${c.named(tparams, ' and ')}` : '';
    const params = c.field(n, 'parameters');
    const primary = params ? `, ${parameters(params, c)}` : '';
    const header = join([mods, kind, name + generic + primary + baseText]);
    c.scope(n, header, c.field(n, 'body'), `end of ${kind} ${name}`);
  };
}

export const csharpRules: LanguageRules = {
  containers: new Set(['compilation_unit', 'declaration_list', 'block', 'enum_member_declaration_list', 'switch_body', 'global_statement', 'preproc_if', 'preproc_else']),
  comments: new Set(['comment']),
  noise: new Set(['using_directive', 'attribute_list', 'preproc_region', 'preproc_endregion', 'preproc_nullable', 'preproc_pragma', 'preproc_define']),
  skimTypes: new Set([
    'namespace_declaration', 'file_scoped_namespace_declaration', 'class_declaration', 'record_declaration', 'record_struct_declaration',
    'interface_declaration', 'struct_declaration', 'enum_declaration', 'method_declaration', 'constructor_declaration',
    'property_declaration', 'field_declaration', 'event_field_declaration', 'delegate_declaration', 'operator_declaration',
  ]),
  handlers: {
    namespace_declaration: (n, c) => {
      c.emit(`namespace ${declName(n, c)},`, n);
      c.walk(c.field(n, 'body'));
    },
    file_scoped_namespace_declaration: (n, c) => {
      const name = c.field(n, 'name');
      c.emit(`namespace ${declName(n, c)}.`, n);
      for (const ch of n.namedChildren) {
        if (name && ch.id === name.id) continue;
        if (c.verbosity === 'skim') {
          if (c.rules.skimTypes.has(ch.type)) c.statement(ch);
        } else {
          c.statement(ch);
        }
      }
    },
    class_declaration: typeDeclaration('class'),
    record_declaration: typeDeclaration('record'),
    record_struct_declaration: typeDeclaration('record struct'),
    interface_declaration: typeDeclaration('interface'),
    struct_declaration: typeDeclaration('struct'),
    enum_declaration: (n, c) => {
      const body = c.field(n, 'body');
      const members = body ? c.named(body, ', ') : '';
      c.emit(join([modifiers(n, c), 'enum', declName(n, c), 'with values', members]), n);
    },
    enum_member_declaration: (n, c) => c.speak(c.field(n, 'name')),
    method_declaration: (n, c) => {
      const mods = modifiers(n, c);
      const ret = typeOf(c.field(n, 'returns') ?? c.field(n, 'type'), c);
      const name = declName(n, c);
      const tparams = c.field(n, 'type_parameters');
      const generic = tparams ? ` of ${c.named(tparams, ' and ')}` : '';
      const params = parameters(c.field(n, 'parameters'), c);
      const body = c.field(n, 'body');
      const header = join([mods, 'method', name + generic, params, ret === 'void' ? 'returning nothing' : `returning ${ret}`]);
      if (body && body.type === 'arrow_expression_clause') {
        c.emit(join([header, 'which returns', c.speak(body.namedChild(0))]), n);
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
      const params = parameters(c.field(n, 'parameters'), c);
      const init = n.namedChildren.find((x) => x.type === 'constructor_initializer');
      const chain = init ? `, calling ${c.speak(init)}` : '';
      c.scope(n, join([mods, 'constructor for', name, params + chain]), c.field(n, 'body'), `end of constructor`);
    },
    constructor_initializer: (n, c) => join([n.child(1)?.text ?? 'base', 'with', c.speak(n.namedChildren.find((x) => x.type === 'argument_list') ?? null) || 'nothing']),
    property_declaration: (n, c) => {
      const mods = modifiers(n, c);
      const t = typeOf(c.field(n, 'type'), c);
      const name = declName(n, c);
      const accessors = c.field(n, 'accessors');
      const value = c.field(n, 'value');
      if (value && value.type === 'arrow_expression_clause') {
        return join([mods, 'property', name, 'of type', t, 'which returns', c.speak(value.namedChild(0))]);
      }
      if (accessors) {
        const acc = accessors.namedChildren.map((a) => a.text.split(/[\s{;]/)[0]).filter(Boolean);
        const hasBody = accessors.namedChildren.some((a) => a.namedChildCount > 0);
        if (hasBody && c.verbosity !== 'skim') {
          c.emit(join([mods, 'property', name, 'of type', t + ',']), n);
          for (const a of accessors.namedChildren) {
            const kind = a.text.split(/[\s{;]/)[0];
            const body = a.namedChildren.find((x) => x.type === 'block' || x.type === 'arrow_expression_clause');
            if (!body) {
              c.emit(`${kind},`, a);
              continue;
            }
            if (body.type === 'arrow_expression_clause') c.emit(join([kind, 'returns', c.speak(body.namedChild(0))]), a);
            else {
              c.emit(`${kind},`, a);
              c.walk(body);
            }
          }
          return;
        }
        return join([mods, 'property', name, 'of type', t, `with ${acc.join(' and ')}`, value ? `initialised to ${c.speak(value)}` : '']);
      }
      return join([mods, 'property', name, 'of type', t]);
    },
    field_declaration: (n, c) => {
      const mods = modifiers(n, c);
      const decl = n.namedChildren.find((x) => x.type === 'variable_declaration');
      return join([mods, 'field', decl ? c.speak(decl) : '']);
    },
    event_field_declaration: (n, c) => {
      const decl = n.namedChildren.find((x) => x.type === 'variable_declaration');
      return join([modifiers(n, c), 'event', decl ? c.speak(decl) : '']);
    },
    variable_declaration: (n, c) => {
      const t = typeOf(c.field(n, 'type'), c);
      const decls = n.namedChildren.filter((x) => x.type === 'variable_declarator').map((d) => c.speak(d));
      if (t === 'var') return decls.join(', and ');
      return decls.map((d) => `${d}, of type ${t}`).join(', and ');
    },
    variable_declarator: (n, c) => {
      const name = c.speak(n.namedChild(0));
      const eq = n.namedChildren.find((x) => x.type === 'equals_value_clause');
      return eq ? `${name} equals ${c.speak(eq.namedChild(0))}` : name;
    },
    local_declaration_statement: (n, c) => {
      const decl = n.namedChildren.find((x) => x.type === 'variable_declaration');
      const t = decl ? typeOf(c.field(decl, 'type'), c) : '';
      const inner = decl ? c.speak(decl) : c.children(n);
      return t === 'var' ? `var ${inner}` : inner;
    },
    expression_statement: (n, c) => c.speak(n.namedChild(0)),
    return_statement: (n, c) => (n.namedChildCount ? `return ${c.speak(n.namedChild(0))}` : 'return'),
    throw_statement: (n, c) => `throw ${c.speak(n.namedChild(0))}`,
    throw_expression: (n, c) => `throw ${c.speak(n.namedChild(0))}`,
    yield_statement: (n, c) => `yield ${c.named(n, ' ')}`,
    break_statement: () => 'break',
    continue_statement: () => 'continue',
    if_statement: (n, c) => {
      const cond = c.speak(c.field(n, 'condition'));
      c.emit(`if ${cond},`, n);
      const cons = c.field(n, 'consequence');
      if (cons) c.statement(cons);
      const alt = c.field(n, 'alternative');
      if (alt) {
        if (alt.type === 'if_statement') {
          c.emit('else,', alt);
          c.statement(alt);
        } else {
          c.emit('else,', alt);
          c.statement(alt);
        }
      }
    },
    for_each_statement: (n, c) => {
      const left = c.speak(c.field(n, 'left'));
      const right = c.speak(c.field(n, 'right'));
      c.scope(n, `for each ${left} in ${right}`, c.field(n, 'body'), 'end for each');
    },
    for_statement: (n, c) => {
      const init = c.speak(c.field(n, 'initializer'));
      const cond = c.speak(c.field(n, 'condition'));
      const upd = c.speak(c.field(n, 'update'));
      c.scope(n, join(['for', init ? `starting with ${init}` : '', cond ? `while ${cond}` : '', upd ? `stepping ${upd}` : '']), c.field(n, 'body'), 'end for');
    },
    while_statement: (n, c) => c.scope(n, `while ${c.speak(c.field(n, 'condition'))}`, c.field(n, 'body'), 'end while'),
    do_statement: (n, c) => {
      c.scope(n, 'do', c.field(n, 'body'));
      c.emit(`while ${c.speak(c.field(n, 'condition'))}`, n);
    },
    try_statement: (n, c) => {
      c.emit('try,', n);
      c.walk(c.field(n, 'body'));
      for (const ch of n.namedChildren) {
        if (ch.type === 'catch_clause') {
          const decl = ch.namedChildren.find((x) => x.type === 'catch_declaration');
          const filter = ch.namedChildren.find((x) => x.type === 'catch_filter_clause');
          c.emit(join(['catch', decl ? typeOf(c.field(decl, 'type'), c) : '', decl && c.field(decl, 'name') ? `as ${c.speak(c.field(decl, 'name'))}` : '', filter ? `when ${c.speak(filter.namedChild(0))}` : '']) + ',', ch);
          const body = c.field(ch, 'body') ?? ch.namedChildren.find((x) => x.type === 'block');
          if (body && body.namedChildCount === 0) c.emit('and do nothing.', ch);
          else c.walk(body);
        } else if (ch.type === 'finally_clause') {
          c.emit('finally,', ch);
          c.walk(ch.namedChildren.find((x) => x.type === 'block'));
        }
      }
    },
    lock_statement: (n, c) => c.scope(n, `lock on ${c.speak(n.namedChild(0))}`, c.field(n, 'body') ?? n.namedChild(1), 'end lock'),
    using_statement: (n, c) => {
      const first = n.namedChild(0);
      const body = c.field(n, 'body') ?? n.namedChild(n.namedChildCount - 1);
      c.scope(n, `using ${c.speak(first)}`, body === first ? null : body, 'end using');
    },
    switch_statement: (n, c) => {
      c.emit(`switch on ${c.speak(c.field(n, 'value') ?? n.namedChild(0))},`, n);
      const body = c.field(n, 'body') ?? n.namedChildren.find((x) => x.type === 'switch_body');
      if (!body) return;
      for (const section of body.namedChildren) {
        const labels = section.namedChildren.filter((x) => /switch_label$/.test(x.type)).map((l) => (l.type === 'default_switch_label' ? 'default' : c.speak(l.namedChild(0))));
        c.emit(`case ${labels.join(', or ')},`, section);
        for (const st of section.namedChildren.filter((x) => !/switch_label$/.test(x.type))) c.statement(st);
      }
    },
    switch_expression: (n, c) => {
      const arms = n.namedChildren.filter((x) => x.type === 'switch_expression_arm').map((a) => {
        const pat = c.speak(a.namedChild(0));
        const when = a.namedChildren.find((x) => x.type === 'when_clause');
        const expr = a.namedChild(a.namedChildCount - 1);
        return join([`when ${pat}`, when ? `and ${c.speak(when.namedChild(0))}` : '', `then ${c.speak(expr)}`]);
      });
      return `switch on ${c.speak(n.namedChild(0))}, ${arms.join(', ')}`;
    },
    await_expression: (n, c) => `await ${c.speak(n.namedChild(0))}`,
    invocation_expression: (n, c) => {
      const fn = c.speak(c.field(n, 'function'));
      const args = c.field(n, 'arguments');
      const list = args ? c.named(args, ', ') : '';
      return list ? `${fn} of ${list}` : `${fn}`;
    },
    argument: (n, c) => {
      const name = c.field(n, 'name');
      const mods = n.children.filter((x) => x.type === 'ref' || x.type === 'out' || x.type === 'in').map((x) => x.text);
      const value = n.namedChild(n.namedChildCount - 1);
      return join([name ? `${c.speak(name)} colon` : '', mods.join(' '), c.speak(value)]);
    },
    member_access_expression: (n, c) => `${c.speak(c.field(n, 'expression'))} dot ${c.speak(c.field(n, 'name'))}`,
    conditional_access_expression: (n, c) => `${c.speak(n.namedChild(0))}, if not null, ${c.speak(n.namedChild(1))}`,
    member_binding_expression: (n, c) => `dot ${c.speak(n.namedChild(0))}`,
    element_access_expression: (n, c) => `${c.speak(c.field(n, 'expression'))} at ${c.named(n.namedChild(1)!, ', ')}`,
    element_binding_expression: (n, c) => `at ${c.named(n, ', ')}`,
    lambda_expression: (n, c) => {
      const params = c.field(n, 'parameters') ?? n.namedChild(0);
      const body = c.field(n, 'body') ?? n.namedChild(n.namedChildCount - 1);
      const p = params ? (params.type === 'parameter_list' ? c.named(params, ' and ') : c.speak(params)) : '';
      const isAsync = n.children.some((x) => x.type === 'async');
      const bodyText = body && body.type === 'block' ? blockInline(body, c) : c.speak(body);
      return join([isAsync ? 'async' : '', p || 'nothing', 'goes to', bodyText]);
    },
    object_creation_expression: (n, c) => {
      const t = typeOf(c.field(n, 'type'), c);
      const args = c.field(n, 'arguments');
      const init = c.field(n, 'initializer');
      return join(['new', t, args && args.namedChildCount ? `of ${c.named(args, ', ')}` : '', init ? `with ${c.named(init, ', ')}` : '']);
    },
    implicit_object_creation_expression: (n, c) => {
      const args = c.field(n, 'arguments');
      const init = c.field(n, 'initializer');
      return join(['new', args && args.namedChildCount ? `of ${c.named(args, ', ')}` : '', init ? `with ${c.named(init, ', ')}` : '']);
    },
    with_expression: (n, c) => `${c.speak(n.namedChild(0))} with ${c.named(n.namedChild(1)!, ', ')}`,
    initializer_expression: (n, c) => c.named(n, ', '),
    collection_expression: (n, c) => (n.namedChildCount ? `a list of ${c.named(n, ', ')}` : 'an empty list'),
    assignment_expression: (n, c) => {
      const opNode = c.field(n, 'operator') ?? n.children.find((x) => x.type === 'assignment_operator') ?? null;
      const op = opNode?.text ?? '=';
      const left = c.speak(c.field(n, 'left'));
      const right = c.speak(c.field(n, 'right'));
      if (op === '=') return `${left} equals ${right}`;
      if (op === '+=') return `add ${right} to ${left}`;
      if (op === '-=') return `subtract ${right} from ${left}`;
      if (op === '??=') return `${left} defaults to ${right}`;
      if (op === '|=') return `${left} or equals ${right}`;
      if (op === '&=') return `${left} and equals ${right}`;
      return `${left} ${opNode ? c.leaf(opNode) : op} ${right}`;
    },
    binary_expression: (n, c) => {
      const op = c.field(n, 'operator');
      return join([c.speak(c.field(n, 'left')), op ? c.leaf(op) : '', c.speak(c.field(n, 'right'))]);
    },
    prefix_unary_expression: (n, c) => {
      const op = n.child(0)?.text ?? '';
      const operand = c.speak(n.namedChild(0));
      if (op === '!') return `not ${operand}`;
      if (op === '-') return `negative ${operand}`;
      if (op === '++') return `increment ${operand}`;
      if (op === '--') return `decrement ${operand}`;
      return join([c.leaf(n.child(0)!), operand]);
    },
    postfix_unary_expression: (n, c) => {
      const op = n.child(n.childCount - 1)?.text ?? '';
      const operand = c.speak(n.namedChild(0));
      if (op === '++') return `${operand} plus plus`;
      if (op === '--') return `${operand} minus minus`;
      if (op === '!') return `${operand} not null`;
      return join([operand, op]);
    },
    conditional_expression: (n, c) => `if ${c.speak(c.field(n, 'condition'))}, then ${c.speak(c.field(n, 'consequence'))}, otherwise ${c.speak(c.field(n, 'alternative'))}`,
    is_pattern_expression: (n, c) => `${c.speak(c.field(n, 'expression'))} is ${c.speak(c.field(n, 'pattern'))}`,
    is_expression: (n, c) => `${c.speak(n.namedChild(0))} is ${typeOf(n.namedChild(1), c)}`,
    as_expression: (n, c) => `${c.speak(n.namedChild(0))} as ${typeOf(n.namedChild(1), c)}`,
    cast_expression: (n, c) => `${c.speak(c.field(n, 'value'))} cast to ${typeOf(c.field(n, 'type'), c)}`,
    parenthesized_expression: (n, c) => c.speak(n.namedChild(0)),
    parenthesized_pattern: (n, c) => c.speak(n.namedChild(0)),
    negated_pattern: (n, c) => `not ${c.speak(n.namedChild(0))}`,
    and_pattern: (n, c) => `${c.speak(n.namedChild(0))} and ${c.speak(n.namedChild(1))}`,
    or_pattern: (n, c) => `${c.speak(n.namedChild(0))} or ${c.speak(n.namedChild(1))}`,
    relational_pattern: (n, c) => join([c.leaf(n.child(0)!), c.speak(n.namedChild(0))]),
    declaration_pattern: (n, c) => join([typeOf(c.field(n, 'type'), c), c.field(n, 'name') ? `named ${c.speak(c.field(n, 'name'))}` : '']),
    var_pattern: (n, c) => `var ${c.named(n, ' ')}`,
    property_pattern_clause: (n, c) => (n.namedChildCount ? `with ${c.named(n, ' and ')}` : 'anything'),
    recursive_pattern: (n, c) => c.children(n),
    type_pattern: (n, c) => typeOf(n.namedChild(0), c),
    constant_pattern: (n, c) => c.speak(n.namedChild(0)),
    discard: () => 'anything',
    default_expression: () => 'default',
    typeof_expression: (n, c) => `type of ${typeOf(n.namedChild(0), c)}`,
    sizeof_expression: (n, c) => `size of ${typeOf(n.namedChild(0), c)}`,
    tuple_expression: (n, c) => `tuple of ${c.named(n, ' and ')}`,
    range_expression: (n, c) => (n.namedChildCount === 2 ? `${c.speak(n.namedChild(0))} up to ${c.speak(n.namedChild(1))}` : n.namedChildCount === 1 ? (n.text.startsWith('..') ? `up to ${c.speak(n.namedChild(0))}` : `from ${c.speak(n.namedChild(0))}`) : 'everything'),
    interpolated_string_expression: (n, c) => {
      const parts = n.namedChildren.map((p) => (p.type === 'interpolation' ? `, ${c.speak(p.namedChild(0))}, ` : p.text));
      return speakStringLiteral(`"${parts.join('')}"`);
    },
    string_literal: (n) => speakStringLiteral(n.text),
    verbatim_string_literal: (n) => speakStringLiteral(n.text),
    raw_string_literal: (n) => speakStringLiteral(n.text),
    character_literal: (n) => `the character ${n.text.replace(/'/g, '')}`,
    integer_literal: (n) => speakNumber(n.text),
    real_literal: (n) => speakNumber(n.text),
    boolean_literal: (n) => n.text,
    null_literal: () => 'null',
    this_expression: () => 'this',
    base_expression: () => 'base',
    generic_name: (n, c) => typeOf(n, c),
    nullable_type: (n, c) => typeOf(n, c),
    array_type: (n, c) => typeOf(n, c),
    predefined_type: (n, c) => typeOf(n, c),
    qualified_name: (n, c) => qualifiedName(n, c),
    identifier: (n) => splitIdentifier(n.text),
    modifier: (n) => n.text,
    arrow_expression_clause: (n, c) => `returns ${c.speak(n.namedChild(0))}`,
    equals_value_clause: (n, c) => `equals ${c.speak(n.namedChild(0))}`,
    type_argument_list: (n, c) => c.named(n, ' and '),
    argument_list: (n, c) => c.named(n, ', '),
    parameter_list: (n, c) => parameters(n, c),
    global_statement: (n, c) => c.speak(n.namedChild(0)),
    block: (n, c) => blockInline(n, c),
    checked_expression: (n, c) => `checked ${c.speak(n.namedChild(0))}`,
    anonymous_object_creation_expression: (n, c) => `new object with ${c.named(n, ', ')}`,
    query_expression: (n, c) => c.named(n, ' '),
  },
};

function qualifiedName(n: SyntaxNode, c: Ctx): string {
  return n.namedChildren.map((part) => (part.type === 'qualified_name' ? qualifiedName(part, c) : typeOf(part, c))).join(' dot ');
}

function blockInline(b: SyntaxNode, c: Ctx): string {
  if (b.namedChildCount === 0) return 'do nothing';
  const inner = new Ctx(c.rules, c.verbosity, c.source);
  inner.walk(b);
  return inner.chunks.map((ch) => ch.text).join(' ');
}

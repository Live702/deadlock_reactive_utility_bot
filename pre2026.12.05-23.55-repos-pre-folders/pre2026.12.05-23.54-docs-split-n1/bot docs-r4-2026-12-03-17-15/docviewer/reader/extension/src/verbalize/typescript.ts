import type { SyntaxNode } from 'web-tree-sitter';
import { Ctx, LanguageRules, join, splitIdentifier, speakStringLiteral, speakNumber } from './common';

function typeOf(n: SyntaxNode | null | undefined, c: Ctx): string {
  if (!n) return '';
  switch (n.type) {
    case 'type_annotation':
      return typeOf(n.namedChild(0), c);
    case 'predefined_type':
      return n.text;
    case 'type_identifier':
      return splitIdentifier(n.text);
    case 'nested_type_identifier':
      return c.children(n, ' ');
    case 'generic_type': {
      const name = typeOf(c.field(n, 'name'), c);
      const args = c.field(n, 'type_arguments');
      const list: string[] = [];
      if (args) for (let i = 0; i < args.namedChildCount; i++) list.push(typeOf(args.namedChild(i), c));
      return `${name} of ${list.join(' and ')}`;
    }
    case 'union_type':
      return n.namedChildren.map((x) => typeOf(x, c)).join(' or ');
    case 'intersection_type':
      return n.namedChildren.map((x) => typeOf(x, c)).join(' and ');
    case 'array_type':
      return `array of ${typeOf(n.namedChild(0), c)}`;
    case 'readonly_type':
      return `read only ${typeOf(n.namedChild(0), c)}`;
    case 'literal_type':
      return c.speak(n.namedChild(0));
    case 'tuple_type':
      return `tuple of ${n.namedChildren.map((x) => typeOf(x, c)).join(' and ')}`;
    case 'function_type':
      return `function ${parameters(c.field(n, 'parameters'), c)} returning ${typeOf(c.field(n, 'return_type'), c)}`;
    case 'object_type':
      return n.namedChildCount ? `object with ${c.named(n, ', ')}` : 'empty object';
    case 'parenthesized_type':
      return typeOf(n.namedChild(0), c);
    case 'type_predicate':
      return c.children(n, ' ');
    case 'index_type_query':
      return `key of ${typeOf(n.namedChild(0), c)}`;
    case 'lookup_type':
      return `${typeOf(n.namedChild(0), c)} at ${typeOf(n.namedChild(1), c)}`;
    default:
      return c.speak(n);
  }
}

function parameters(list: SyntaxNode | null | undefined, c: Ctx): string {
  if (!list || list.namedChildCount === 0) return 'taking nothing';
  const parts: string[] = [];
  for (const p of list.namedChildren) {
    const pattern = c.field(p, 'pattern') ?? p.namedChild(0);
    const t = c.field(p, 'type');
    const value = c.field(p, 'value');
    const optional = p.type === 'optional_parameter';
    const rest = pattern?.type === 'rest_pattern';
    const name = pattern ? (rest ? `the rest as ${c.speak(pattern.namedChild(0))}` : c.speak(pattern)) : c.speak(p);
    parts.push(join([name, optional ? 'optionally' : '', t ? `of type ${typeOf(t, c)}` : '', value ? `defaulting to ${c.speak(value)}` : '']));
  }
  return `taking ${parts.join(', and ')}`;
}

function modifiers(n: SyntaxNode): string {
  const mods: string[] = [];
  for (const ch of n.children) {
    if (ch.type === 'accessibility_modifier' || ch.type === 'override_modifier' || ['static', 'async', 'readonly', 'abstract', 'declare', 'export', 'default'].includes(ch.type)) {
      mods.push(ch.text);
    }
  }
  return mods.join(' ');
}

function functionLike(kind: string) {
  return (n: SyntaxNode, c: Ctx): void => {
    const name = c.speak(c.field(n, 'name'));
    const params = parameters(c.field(n, 'parameters'), c);
    const ret = c.field(n, 'return_type');
    const isAsync = n.children.some((x) => x.type === 'async');
    const header = join([modifiers(n), isAsync && !modifiers(n).includes('async') ? 'async' : '', kind, name, params, ret ? `returning ${typeOf(ret, c)}` : '']);
    c.scope(n, header, c.field(n, 'body'), `end of ${kind} ${name}`);
  };
}

export const typescriptRules: LanguageRules = {
  containers: new Set(['program', 'statement_block', 'class_body', 'switch_body', 'else_clause']),
  comments: new Set(['comment']),
  noise: new Set(['import_statement', 'decorator', 'hash_bang_line']),
  skimTypes: new Set([
    'function_declaration', 'generator_function_declaration', 'class_declaration', 'abstract_class_declaration', 'method_definition',
    'abstract_method_signature', 'public_field_definition', 'interface_declaration', 'type_alias_declaration', 'enum_declaration',
    'lexical_declaration', 'variable_declaration', 'export_statement', 'method_signature', 'property_signature',
  ]),
  handlers: {
    export_statement: (n, c) => {
      const decl = c.field(n, 'declaration') ?? n.namedChild(n.namedChildCount - 1);
      if (decl && !['export_clause', 'string'].includes(decl.type)) {
        c.pendingPrefix = n.children.some((x) => x.type === 'default') ? 'export default' : 'export';
        c.statement(decl);
        c.pendingPrefix = '';
        return;
      }
      c.emit(`export ${c.named(n, ', ')}`, n);
    },
    function_declaration: functionLike('function'),
    generator_function_declaration: functionLike('generator function'),
    method_definition: functionLike('method'),
    method_signature: (n, c) => join([modifiers(n), 'method', c.speak(c.field(n, 'name')), parameters(c.field(n, 'parameters'), c), c.field(n, 'return_type') ? `returning ${typeOf(c.field(n, 'return_type'), c)}` : '']),
    abstract_method_signature: (n, c) => join(['abstract method', c.speak(c.field(n, 'name')), parameters(c.field(n, 'parameters'), c)]),
    class_declaration: (n, c) => {
      const name = c.speak(c.field(n, 'name'));
      const heritage = n.namedChildren.find((x) => x.type === 'class_heritage');
      const her = heritage ? heritage.namedChildren.map((h) => (h.type === 'extends_clause' ? `extending ${c.named(h, ' and ')}` : `implementing ${c.named(h, ' and ')}`)).join(', ') : '';
      c.scope(n, join([modifiers(n), 'class', name, her]), c.field(n, 'body'), `end of class ${name}`);
    },
    abstract_class_declaration: (n, c) => {
      const name = c.speak(c.field(n, 'name'));
      c.scope(n, join(['abstract class', name]), c.field(n, 'body'), `end of class ${name}`);
    },
    interface_declaration: (n, c) => {
      const name = c.speak(c.field(n, 'name'));
      const body = c.field(n, 'body');
      c.emit(join(['interface', name, 'with']) + ',', n);
      if (body) for (const m of body.namedChildren) c.statement(m);
    },
    property_signature: (n, c) => join([modifiers(n), c.speak(c.field(n, 'name')), n.children.some((x) => x.type === '?') ? 'optional' : '', c.field(n, 'type') ? `of type ${typeOf(c.field(n, 'type'), c)}` : '']),
    public_field_definition: (n, c) => {
      const t = c.field(n, 'type');
      const v = c.field(n, 'value');
      return join([modifiers(n), 'field', c.speak(c.field(n, 'name')), t ? `of type ${typeOf(t, c)}` : '', v ? `equals ${c.speak(v)}` : '']);
    },
    type_alias_declaration: (n, c) => join(['type', c.speak(c.field(n, 'name')), 'is', typeOf(c.field(n, 'value'), c)]),
    enum_declaration: (n, c) => {
      const body = c.field(n, 'body');
      return join(['enum', c.speak(c.field(n, 'name')), 'with values', body ? c.named(body, ', ') : '']);
    },
    enum_assignment: (n, c) => `${c.speak(c.field(n, 'name'))} equals ${c.speak(c.field(n, 'value'))}`,
    lexical_declaration: (n, c) => {
      const kind = n.child(0)?.text ?? 'let';
      return `${kind} ${n.namedChildren.filter((x) => x.type === 'variable_declarator').map((d) => c.speak(d)).join(', and ')}`;
    },
    variable_declaration: (n, c) => `var ${n.namedChildren.filter((x) => x.type === 'variable_declarator').map((d) => c.speak(d)).join(', and ')}`,
    variable_declarator: (n, c) => {
      const name = c.speak(c.field(n, 'name'));
      const t = c.field(n, 'type');
      const v = c.field(n, 'value');
      return join([name, t ? `of type ${typeOf(t, c)}` : '', v ? `equals ${c.speak(v)}` : '']);
    },
    expression_statement: (n, c) => c.speak(n.namedChild(0)),
    return_statement: (n, c) => (n.namedChildCount ? `return ${c.speak(n.namedChild(0))}` : 'return'),
    throw_statement: (n, c) => `throw ${c.speak(n.namedChild(0))}`,
    break_statement: () => 'break',
    continue_statement: () => 'continue',
    empty_statement: () => '',
    if_statement: (n, c) => {
      c.emit(`if ${c.speak(c.field(n, 'condition'))},`, n);
      const cons = c.field(n, 'consequence');
      if (cons) c.statement(cons);
      const alt = c.field(n, 'alternative');
      if (alt) {
        c.emit('else,', alt);
        c.walk(alt);
      }
    },
    for_statement: (n, c) => {
      const init = c.speak(c.field(n, 'initializer'));
      const cond = c.speak(c.field(n, 'condition'));
      const inc = c.speak(c.field(n, 'increment'));
      c.scope(n, join(['for', init ? `starting with ${init}` : '', cond ? `while ${cond}` : '', inc ? `stepping ${inc}` : '']), c.field(n, 'body'), 'end for');
    },
    for_in_statement: (n, c) => {
      const kind = n.children.some((x) => x.type === 'of') ? 'of' : 'in';
      const left = c.speak(c.field(n, 'left'));
      const right = c.speak(c.field(n, 'right'));
      c.scope(n, `for each ${left} ${kind} ${right}`, c.field(n, 'body'), 'end for each');
    },
    while_statement: (n, c) => c.scope(n, `while ${c.speak(c.field(n, 'condition'))}`, c.field(n, 'body'), 'end while'),
    do_statement: (n, c) => {
      c.scope(n, 'do', c.field(n, 'body'));
      c.emit(`while ${c.speak(c.field(n, 'condition'))}`, n);
    },
    try_statement: (n, c) => {
      c.emit('try,', n);
      c.walk(c.field(n, 'body'));
      const handler = c.field(n, 'handler');
      if (handler) {
        const param = c.field(handler, 'parameter');
        c.emit(join(['catch', param ? `as ${c.speak(param)}` : '']) + ',', handler);
        const body = c.field(handler, 'body');
        if (body && body.namedChildCount === 0) c.emit('and do nothing.', handler);
        else c.walk(body);
      }
      const fin = c.field(n, 'finalizer');
      if (fin) {
        c.emit('finally,', fin);
        c.walk(c.field(fin, 'body'));
      }
    },
    switch_statement: (n, c) => {
      c.emit(`switch on ${c.speak(c.field(n, 'value'))},`, n);
      const body = c.field(n, 'body');
      if (!body) return;
      for (const sec of body.namedChildren) {
        if (sec.type === 'switch_case') c.emit(`case ${c.speak(c.field(sec, 'value'))},`, sec);
        else c.emit('default,', sec);
        for (const st of sec.namedChildren) {
          if (sec.type === 'switch_case' && st === c.field(sec, 'value')) continue;
          c.statement(st);
        }
      }
    },
    parenthesized_expression: (n, c) => c.speak(n.namedChild(0)),
    await_expression: (n, c) => `await ${c.speak(n.namedChild(0))}`,
    call_expression: (n, c) => {
      const fn = c.speak(c.field(n, 'function'));
      const args = c.field(n, 'arguments');
      if (args && args.type === 'template_string') return `${fn} tagged ${c.speak(args)}`;
      const list = args ? c.named(args, ', ') : '';
      return list ? `${fn} of ${list}` : fn;
    },
    new_expression: (n, c) => {
      const args = c.field(n, 'arguments');
      const list = args ? c.named(args, ', ') : '';
      return join(['new', c.speak(c.field(n, 'constructor')), list ? `of ${list}` : '']);
    },
    member_expression: (n, c) => {
      const optional = n.children.some((x) => x.type === 'optional_chain');
      return `${c.speak(c.field(n, 'object'))}${optional ? ', if not null,' : ''} dot ${c.speak(c.field(n, 'property'))}`;
    },
    subscript_expression: (n, c) => `${c.speak(c.field(n, 'object'))} at ${c.speak(c.field(n, 'index'))}`,
    non_null_expression: (n, c) => `${c.speak(n.namedChild(0))} not null`,
    as_expression: (n, c) => `${c.speak(n.namedChild(0))} as ${typeOf(n.namedChild(1), c)}`,
    satisfies_expression: (n, c) => `${c.speak(n.namedChild(0))} satisfies ${typeOf(n.namedChild(1), c)}`,
    type_assertion: (n, c) => c.speak(n.namedChild(n.namedChildCount - 1)),
    assignment_expression: (n, c) => `${c.speak(c.field(n, 'left'))} equals ${c.speak(c.field(n, 'right'))}`,
    augmented_assignment_expression: (n, c) => {
      const op = c.field(n, 'operator')?.text ?? '';
      const left = c.speak(c.field(n, 'left'));
      const right = c.speak(c.field(n, 'right'));
      if (op === '+=') return `add ${right} to ${left}`;
      if (op === '-=') return `subtract ${right} from ${left}`;
      if (op === '??=') return `${left} defaults to ${right}`;
      if (op === '||=') return `${left} or equals ${right}`;
      return `${left} ${c.leaf(c.field(n, 'operator')!)} ${right}`;
    },
    binary_expression: (n, c) => {
      const op = c.field(n, 'operator');
      const opText = op?.text;
      if (opText === 'instanceof') return `${c.speak(c.field(n, 'left'))} is an instance of ${c.speak(c.field(n, 'right'))}`;
      if (opText === 'in') return `${c.speak(c.field(n, 'left'))} in ${c.speak(c.field(n, 'right'))}`;
      return join([c.speak(c.field(n, 'left')), op ? c.leaf(op) : '', c.speak(c.field(n, 'right'))]);
    },
    unary_expression: (n, c) => {
      const op = c.field(n, 'operator')?.text ?? '';
      const arg = c.speak(c.field(n, 'argument'));
      if (op === '!') return `not ${arg}`;
      if (op === '-') return `negative ${arg}`;
      if (op === 'typeof') return `type of ${arg}`;
      if (op === 'void') return `void ${arg}`;
      if (op === 'delete') return `delete ${arg}`;
      return join([c.leaf(c.field(n, 'operator')!), arg]);
    },
    update_expression: (n, c) => {
      const op = c.field(n, 'operator')?.text ?? '';
      const arg = c.speak(c.field(n, 'argument'));
      return op === '++' ? `${arg} plus plus` : `${arg} minus minus`;
    },
    ternary_expression: (n, c) => `if ${c.speak(c.field(n, 'condition'))}, then ${c.speak(c.field(n, 'consequence'))}, otherwise ${c.speak(c.field(n, 'alternative'))}`,
    arrow_function: (n, c) => {
      const params = c.field(n, 'parameters') ?? c.field(n, 'parameter');
      const body = c.field(n, 'body');
      const p = params ? (params.type === 'formal_parameters' ? (params.namedChildCount ? params.namedChildren.map((x) => c.speak(c.field(x, 'pattern') ?? x.namedChild(0) ?? x)).join(' and ') : 'nothing') : c.speak(params)) : 'nothing';
      const isAsync = n.children.some((x) => x.type === 'async');
      const bodyText = body && body.type === 'statement_block' ? blockInline(body, c) : c.speak(body);
      return join([isAsync ? 'async' : '', p, 'goes to', bodyText]);
    },
    function_expression: (n, c) => {
      const body = c.field(n, 'body');
      return join(['function', parameters(c.field(n, 'parameters'), c), 'that', body ? blockInline(body, c) : '']);
    },
    object: (n, c) => (n.namedChildCount ? `object with ${c.named(n, ', ')}` : 'empty object'),
    object_pattern: (n, c) => `destructure ${c.named(n, ', ')}`,
    array_pattern: (n, c) => `destructure array ${c.named(n, ', ')}`,
    pair: (n, c) => `${c.speak(c.field(n, 'key'))} being ${c.speak(c.field(n, 'value'))}`,
    pair_pattern: (n, c) => `${c.speak(c.field(n, 'key'))} as ${c.speak(c.field(n, 'value'))}`,
    shorthand_property_identifier: (n) => splitIdentifier(n.text),
    shorthand_property_identifier_pattern: (n) => splitIdentifier(n.text),
    spread_element: (n, c) => `spread of ${c.speak(n.namedChild(0))}`,
    rest_pattern: (n, c) => `the rest as ${c.speak(n.namedChild(0))}`,
    array: (n, c) => (n.namedChildCount ? `a list of ${c.named(n, ', ')}` : 'an empty list'),
    template_string: (n) => speakStringLiteral(n.text),
    string: (n) => speakStringLiteral(n.text),
    number: (n) => speakNumber(n.text),
    regex: (n) => `regex ${n.text.replace(/^\/|\/[a-z]*$/g, '').split('').join(' ')}`,
    true: () => 'true',
    false: () => 'false',
    null: () => 'null',
    undefined: () => 'undefined',
    this: () => 'this',
    super: () => 'super',
    identifier: (n) => splitIdentifier(n.text),
    property_identifier: (n) => splitIdentifier(n.text),
    type_identifier: (n) => splitIdentifier(n.text),
    type_annotation: (n, c) => typeOf(n, c),
    predefined_type: (n) => n.text,
    generic_type: (n, c) => typeOf(n, c),
    union_type: (n, c) => typeOf(n, c),
    array_type: (n, c) => typeOf(n, c),
    arguments: (n, c) => c.named(n, ', '),
    formal_parameters: (n, c) => parameters(n, c),
    statement_block: (n, c) => blockInline(n, c),
    yield_expression: (n, c) => `yield ${c.speak(n.namedChild(0))}`,
    sequence_expression: (n, c) => c.named(n, ', then '),
    labeled_statement: (n, c) => `${c.speak(c.field(n, 'label'))} label, ${c.speak(c.field(n, 'body'))}`,
    debugger_statement: () => 'debugger',
  },
};

function blockInline(b: SyntaxNode, c: Ctx): string {
  if (b.namedChildCount === 0) return 'do nothing';
  const inner = new Ctx(c.rules, c.verbosity, c.source);
  inner.walk(b);
  return inner.chunks.map((ch) => ch.text).join(' ');
}

import { test } from 'node:test';
import assert from 'node:assert/strict';
import { fileURLToPath } from 'node:url';
import path from 'node:path';
import { createRequire } from 'node:module';

const require = createRequire(import.meta.url);
const here = path.dirname(fileURLToPath(import.meta.url));
const { verbalizePlain, splitLong } = require(path.join(here, '..', 'out', 'verbalize', 'index.js'));

const header = `**Interface:** 2026.01.27-08.47_interface_header.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.09.03-12.55_other-project
**Created:** 2026.09.04-13.14
**PII Exposure:** 0

# The reconciled Spine: classes, cryptography, topology

## 0. How to read this

This document describes the code. It is a reading, not a run.
Second line of the same paragraph.

- first item with \`code\` and **bold**
- second item
  continued on the next line

| Primitive | Implementation | Used for |
|---|---|---|
| Ed25519 | BouncyCastle | Every signature |
| X25519 | BouncyCastle \`X25519PrivateKeyParameters\` | Keybox agreement |

\`\`\`
MeshForum.Core            records, events, seams, read models        depends on: nothing
MeshForum.App.CapabilityTests   xunit, 112 facts                       depends on: Capability, Spine, App sources by reference
OtherProjectProvisioner, _enroll_tool  desktop genesis tooling               depends on: Capability
\`\`\`
`;

test('markdown header fields read as field then value, one per line', () => {
  const chunks = verbalizePlain(header);
  const text = chunks.map((c) => c.text);
  console.log(text.join('\n'));
  assert.equal(text[0], 'Interface: 2026.01.27-08.47_interface_header.md (Last known at file-time, leaf dominant, root truth).');
  assert.equal(text[1], 'Author: /mnt/c/Users/{username}/source/context/2026.09.03-12.55_other-project.');
  assert.equal(text[3], 'PII Exposure: 0.');
});

test('headings, paragraphs, list items, tables and fences are read whole', () => {
  const chunks = verbalizePlain(header);
  const text = chunks.map((c) => c.text);
  assert.ok(text.includes('heading, The reconciled Spine: classes, cryptography, topology.'));
  assert.ok(text.includes('heading, 0. How to read this.'));
  assert.ok(text.includes('This document describes the code. It is a reading, not a run. Second line of the same paragraph.'));
  assert.ok(text.includes('first item with code and bold.'));
  assert.ok(text.includes('second item continued on the next line.'));
  assert.ok(text.includes('table with columns Primitive, Implementation, Used for.'));
  assert.ok(text.includes('Primitive: Ed25519. Implementation: BouncyCastle. Used for: Every signature.'));
  assert.ok(text.includes('Primitive: X25519. Implementation: BouncyCastle X25519PrivateKeyParameters. Used for: Keybox agreement.'));
  assert.ok(text.includes('MeshForum.Core. records, events, seams, read models. depends on: nothing.'));
  assert.ok(text.includes('MeshForum.App.CapabilityTests. xunit, 112 facts. depends on: Capability, Spine, App sources by reference.'));
  assert.ok(text.includes('OtherProjectProvisioner, _enroll_tool. desktop genesis tooling. depends on: Capability.'));
  assert.ok(!text.some((t) => /[*`#|]/.test(t)), 'no markup survives');
});

test('splitLong never drops a character, even around dotted names', () => {
  const s = 'MeshForum.App.CapabilityTests xunit, 112 facts. Version 2.5.1 and 26.4.0 both. A second sentence here that is long enough to matter.';
  const out = splitLong([{ text: s, startLine: 0, endLine: 0, startCol: 0, endCol: 0 }], 40);
  assert.equal(out.map((c) => c.text).join(' '), s);
  assert.ok(out.length >= 3);
  const noBoundary = 'a.b c.d e.f ' + 'x'.repeat(30) + ' y.z';
  const out2 = splitLong([{ text: noBoundary, startLine: 0, endLine: 0, startCol: 0, endCol: 0 }], 20);
  assert.equal(out2.map((c) => c.text).join(' '), noBoundary);
});


test('an aligned column layout in a fence reads each cell in full, continuation lines included', () => {
  const md = [
    '```',
    'MeshForum.Core            records, events, seams, read models          depends on: nothing',
    'MeshForum.Capability      CapabilityCrypto partials, ratchet, clock,   depends on: BouncyCastle 2.5.1, NSec 26.4.0',
    '                          taxonomy, convergence, platform seam',
    'MeshForum.App.CapabilityTests   xunit, 112 facts                       depends on: Capability, Spine',
    '```',
  ].join('\n');
  const chunks = verbalizePlain(md);
  assert.equal(chunks.length, 3);
  assert.equal(chunks[0].text, 'MeshForum.Core. records, events, seams, read models. depends on: nothing.');
  assert.equal(chunks[1].text, 'MeshForum.Capability. CapabilityCrypto partials, ratchet, clock, taxonomy, convergence, platform seam. depends on: BouncyCastle 2.5.1, NSec 26.4.0.');
  assert.equal(chunks[1].startLine, 2);
  assert.equal(chunks[1].endLine, 3);
  assert.equal(chunks[2].text, 'MeshForum.App.CapabilityTests. xunit, 112 facts. depends on: Capability, Spine.');
});

test('a code fence with indentation still reads line by line', () => {
  const md = ['```cs', 'if (x) {', '    return y;', '    // done', '}', '```'].join('\n');
  const texts = verbalizePlain(md).map((c) => c.text);
  assert.deepEqual(texts, ['cs block.', 'if (x) {.', 'return y;.', '// done.', '}.']);
});

test('a wrapped pipe-table cell is read with its row', () => {
  const md = ['| name | notes |', '|---|---|', '| alpha | first half', 'second half |', '| beta | short |'].join('\n');
  const texts = verbalizePlain(md).map((c) => c.text);
  assert.equal(texts[1], 'name: alpha. notes: first half second half.');
  assert.equal(texts[2], 'name: beta. notes: short.');
});

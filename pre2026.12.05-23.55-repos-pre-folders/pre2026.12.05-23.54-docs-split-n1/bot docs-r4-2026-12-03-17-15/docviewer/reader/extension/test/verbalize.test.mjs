import { test } from 'node:test';
import assert from 'node:assert/strict';
import { fileURLToPath } from 'node:url';
import path from 'node:path';
import { createRequire } from 'node:module';

const require = createRequire(import.meta.url);
const here = path.dirname(fileURLToPath(import.meta.url));
const { init, verbalize, splitLong } = require(path.join(here, '..', 'out', 'verbalize', 'index.js'));

const grammars = path.join(here, '..', 'static', 'grammars');
await init(grammars);

const csharp = `
using System;

namespace MeshForum.Spine;

public sealed class MeshRepository : IMeshRepository
{
    private readonly AppendOnlyEventStore _store;
    public event EventHandler? Changed;

    /// Appends locally, rebuilds, and broadcasts what was new.
    private async Task<IReadOnlyList<MeshEvent>> AppendLocalBatchAsync(IEnumerable<MeshEvent> events, CancellationToken ct)
    {
        var appended = await _store.AppendRangeAsync(events, ct).ConfigureAwait(false);
        if (appended.Count > 0)
        {
            var snapshot = _store.Snapshot();
            _trustProjection.Rebuild(snapshot);
            Changed?.Invoke(this, EventArgs.Empty);
            if (_gossip is not null)
            {
                await _gossip.BroadcastEventsAsync(appended, ct).ConfigureAwait(false);
            }
        }

        return appended;
    }

    public Task<MeshWriteResult> DetrustKeycardAsync(string authId, CancellationToken ct = default)
    {
        _ = authId;
        return Task.FromResult(MeshWriteResult.Fail("detrust requires an authority-signed kickwarrant"));
    }

    private static string VoteKey(string targetId, string voterAuthId) => $"{targetId}|{voterAuthId}";
}
`;

const typescript = `
import * as vscode from 'vscode';

export class NanFragmentFramer {
  public static readonly MaxFrameBytes = 255;
  private readonly partials = new Map<string, PartialMessage>();

  public tryAccept(frame: Uint8Array, now: number): boolean {
    if (frame.length < HeaderBytes || !this.magicMatches(frame)) {
      return false;
    }
    const messageId = toHex(frame.subarray(7, 19));
    let partial = this.partials.get(messageId) ?? null;
    if (!partial) {
      partial = { createdAt: now, count: readUInt16(frame, 21), received: 0 };
      this.partials.set(messageId, partial);
    }
    for (const id of this.expired(now)) {
      this.partials.delete(id);
    }
    return partial.received === partial.count;
  }
}

async function sendAsync(peerId: string, payload: Uint8Array, ct?: AbortSignal): Promise<void> {
  const peer = peers.find(p => p.id === peerId);
  if (!peer) throw new Error("Selected NAN peer is no longer available.");
  try {
    await radio.connect(peer);
  } catch (err) {
    log(\`connect failed: \${err}\`);
  }
}
`;

test('C# normal reads like a person', async () => {
  const chunks = await verbalize(csharp, 'csharp', 'normal');
  const text = chunks.map((c) => c.text).join('\n');
  console.log('--- C# normal ---\n' + text);
  assert.match(text, /namespace mesh forum dot spine/i);
  assert.match(text, /class mesh repository, which is an I mesh repository/i);
  assert.match(text, /method append local batch async/i);
  assert.match(text, /var appended equals await store dot append range async of events, C T dot configure await of false/i);
  assert.match(text, /if appended dot count greater than 0/i);
  assert.match(text, /changed, if not null, dot invoke of this, event args dot empty/i);
  assert.match(text, /comment, Appends locally/);
  assert.doesNotMatch(text, /[{};]/);
  assert.match(text, /string, detrust requires/);
});

test('C# skim reads signatures only', async () => {
  const chunks = await verbalize(csharp, 'csharp', 'skim');
  const text = chunks.map((c) => c.text).join('\n');
  console.log('--- C# skim ---\n' + text);
  assert.match(text, /method append local batch async/i);
  assert.doesNotMatch(text, /var appended/);
});

test('C# literal speaks punctuation', async () => {
  const chunks = await verbalize('int x = a[0];', 'csharp', 'literal');
  const text = chunks.map((c) => c.text).join('\n');
  console.log('--- C# literal ---\n' + text);
  assert.match(text, /open bracket|semicolon/);
});

test('TypeScript normal reads like a person', async () => {
  const chunks = await verbalize(typescript, 'typescript', 'normal');
  const text = chunks.map((c) => c.text).join('\n');
  console.log('--- TS normal ---\n' + text);
  assert.match(text, /export class nan fragment framer/i);
  assert.match(text, /public static readonly field max frame bytes equals 255/i);
  assert.match(text, /method try accept taking frame of type uint 8 array, and now of type number returning boolean/i);
  assert.match(text, /if frame dot length less than header bytes or not this dot magic matches of frame/i);
  assert.match(text, /let partial equals this dot partials dot get of message I D or else null/i);
  assert.match(text, /for each I D of this dot expired of now/i);
  assert.match(text, /async function send async taking peer I D of type string/i);
  assert.match(text, /peers dot find of p goes to p dot I D is identical to peer I D/i);
  assert.doesNotMatch(text, /import/);
  assert.doesNotMatch(text, /[{};]/);
});

test('splitLong splits at sentence boundaries', () => {
  const out = splitLong([{ text: 'One. Two. Three. Four.', startLine: 0, endLine: 0 }], 10);
  assert.ok(out.length >= 2);
  assert.equal(out.map((c) => c.text).join(' '), 'One. Two. Three. Four.');
});

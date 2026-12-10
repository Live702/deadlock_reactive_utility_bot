import { init } from './verbalize';
import type { Verbosity } from './verbalize';
import { toChunks, mapWords, Chunk } from './chunker';
import { KokoroHost, Synth, WordTime, Priority, ServiceStatus } from './host';
import type { Block, ContentRequest, ExtractResult, PanelCommand, Point, SelectionResult } from './messages';

/**
 * The side panel: the session (chunks, index, prefetch, Back and Forward, Pause and Read), the player
 * (big word, audio, word clock) and the engines (Kokoro through the native host; Edge's offline voices
 * as the fallback). Ported from the VS Code reader's extension.ts and player.ts.
 */

const DEBOUNCE_MS = 250;
const PREFETCH_DELAY_MS = 1000;
const PREFETCH = 3;
const CHUNK_MAX = 600;
const VERBOSITIES: Verbosity[] = ['skim', 'normal', 'literal'];

interface Settings {
  rate: number;
  pace: number;
  verbosity: Verbosity;
  voice: string;
  device: 'auto' | 'cpu' | 'cuda';
  highlight: boolean;
  wordMax: number;
}

const settings: Settings = { rate: 1, pace: 1.3, verbosity: 'normal', voice: 'af_heart', device: 'auto', highlight: true, wordMax: 110 };

type Engine = 'kokoro' | 'browser';

interface InFlight {
  promise: Promise<Synth>;
  ctrl: AbortController;
}

interface Session {
  tabId: number;
  blocks: Block[];
  chunks: Chunk[];
  /** A selection read stays inside the selection. */
  fixed: boolean;
  index: number;
  playId: number;
  paused: boolean;
  engine: Engine;
  synth: Map<number, InFlight>;
  debounce?: number;
  prefetchTimer?: number;
  wordRanges: ([number, number] | undefined)[];
  /** Where the reading has reached: the last highlighted word with a source position. */
  reached?: Point;
}

/* ---------- elements ---------- */

const $ = <T extends HTMLElement>(id: string) => document.getElementById(id) as T;
const audio = $<HTMLAudioElement>('a');
const word = $('word');
const wordText = $('wordText');
const now = $('now');
const pos = $('pos');
const notice = $('notice');
const enableBtn = $<HTMLButtonElement>('enable');
const rateInput = $<HTMLInputElement>('rate');
const rateText = $('rateText');
const pauseBtn = $<HTMLButtonElement>('pause');
const startBtn = $<HTMLButtonElement>('start');
const backBtn = $<HTMLButtonElement>('back');
const forwardBtn = $<HTMLButtonElement>('forward');
const svcState = $('svcState');
const svcBtn = $<HTMLButtonElement>('svcBtn');
const verbosityBtn = $<HTMLButtonElement>('verbosity');
const paceInput = $<HTMLInputElement>('pace');
const voiceInput = $<HTMLInputElement>('voice');
const hlInput = $<HTMLInputElement>('hl');
audio.preservesPitch = true;

/* ---------- state ---------- */

let session: Session | undefined;
let playIds = 0;
let beginning = false;
let serviceStatus: ServiceStatus = 'stopped';
let serviceDetail = '';
let verbalizerReady: Promise<void> | undefined;

function log(line: string): void {
  console.log(`[wtts] ${line}`);
}

const host = new KokoroHost((s, detail) => {
  serviceStatus = s;
  serviceDetail = detail;
  render();
}, log);

function say(text: string): void {
  notice.textContent = text;
}

/* ---------- the page ---------- */

async function activeTabId(): Promise<number | undefined> {
  const [tab] = await chrome.tabs.query({ active: true, currentWindow: true });
  return tab?.id;
}

async function inject(tabId: number): Promise<boolean> {
  try {
    await chrome.scripting.executeScript({ target: { tabId }, files: ['content.js'] });
    return true;
  } catch (err) {
    log(`inject failed: ${String(err)}`);
    say('{other-project} Reader cannot reach this page yet. Click the WTTS toolbar button or press Alt+Shift+R on the page, then try again. Browser pages (edge://, the store) cannot be read.');
    return false;
  }
}

function toPage<T>(tabId: number, m: ContentRequest): Promise<T | undefined> {
  return chrome.tabs.sendMessage(tabId, m).catch((err: unknown) => {
    log(`page message ${m.type} failed: ${String(err)}`);
    return undefined;
  }) as Promise<T | undefined>;
}

/* ---------- engines ---------- */

function localVoice(): SpeechSynthesisVoice | undefined {
  const voices = speechSynthesis.getVoices().filter((v) => v.localService);
  return voices.find((v) => v.lang.startsWith('en') && v.default) ?? voices.find((v) => v.lang.startsWith('en')) ?? voices[0];
}

async function chooseEngine(): Promise<Engine | undefined> {
  try {
    await host.start(settings.voice, settings.device);
    return 'kokoro';
  } catch (err) {
    log(`kokoro unavailable: ${String(err)}`);
    const v = localVoice();
    if (!v) {
      say(`Kokoro is not available (${String(err)}) and Edge has no offline voice to fall back to.`);
      return undefined;
    }
    say(`Kokoro is not available (${String(err)}). Reading with the offline Windows voice ${v.name} for now; Read tries Kokoro again.`);
    return 'browser';
  }
}

/* ---------- session ---------- */

function chunkIndexAt(s: Session, p: Point): number {
  for (let i = 0; i < s.chunks.length; i++) {
    const c = s.chunks[i];
    if (c.block > p.block || (c.block === p.block && c.end > p.offset)) return i;
  }
  return Math.max(0, s.chunks.length - 1);
}

async function begin(mode: 'top' | 'cursor' | 'selection', tabId?: number): Promise<void> {
  if (beginning) {
    log(`begin ${mode} ignored: a begin is already in flight`);
    return;
  }
  beginning = true;
  try {
    await beginNow(mode, tabId);
  } finally {
    beginning = false;
  }
}

async function beginNow(mode: 'top' | 'cursor' | 'selection', tabIdGiven?: number): Promise<void> {
  stop();
  say('');
  const tabId = tabIdGiven ?? (await activeTabId());
  if (tabId === undefined) return;
  setBusy(true, 'reading the page');
  try {
    if (!(await inject(tabId))) return;
    const page = await toPage<ExtractResult>(tabId, { type: 'wtts-extract' });
    if (!page || page.blocks.length === 0) {
      say('Nothing to read on this page.');
      return;
    }
    verbalizerReady ??= init(chrome.runtime.getURL('grammars'));
    await verbalizerReady.catch((err) => log(`verbalizer init failed: ${String(err)}`));
    let chunks = await toChunks(page.blocks, settings.verbosity, CHUNK_MAX, log);
    let index = 0;
    let fixed = false;
    if (mode === 'selection') {
      const sel = await toPage<SelectionResult>(tabId, { type: 'wtts-selection' });
      if (sel?.from && sel.to) {
        const { from, to } = sel;
        chunks = chunks.filter((c) => (c.block > from.block || (c.block === from.block && c.end > from.offset)) && (c.block < to.block || (c.block === to.block && c.start < to.offset)));
        fixed = true;
      }
    } else if (mode === 'cursor') {
      const at = await toPage<Point | null>(tabId, { type: 'wtts-caret' });
      if (at) index = chunkIndexAt({ chunks } as Session, at);
    }
    if (chunks.length === 0) {
      say('Nothing to read there.');
      return;
    }
    setBusy(true, 'starting the Kokoro service');
    const engine = await chooseEngine();
    if (!engine) return;
    const s: Session = { tabId, blocks: page.blocks, chunks, fixed, index, playId: 0, paused: false, engine, synth: new Map(), wordRanges: [] };
    session = s;
    log(`session ${chunks.length} chunks from ${index + 1}, engine ${engine}, ${page.url}`);
    await playCurrent(s);
  } finally {
    if (!session) setBusy(false);
  }
}

function synthAt(s: Session, i: number, priority: Priority): Promise<Synth> {
  const have = s.synth.get(i);
  if (have) return have.promise;
  const ctrl = new AbortController();
  const promise = host.synthesize(s.chunks[i].text, settings.pace, priority, ctrl.signal);
  const entry: InFlight = { promise, ctrl };
  s.synth.set(i, entry);
  promise.then(
    (r) => log(`${r.cached ? 'cache' : 'kokoro'} ${i + 1}/${s.chunks.length} ${priority} · ${r.words.length} words`),
    () => {
      if (s.synth.get(i) === entry) s.synth.delete(i);
    },
  );
  return promise;
}

function cancelInFlight(s: Session): void {
  for (const f of s.synth.values()) f.ctrl.abort();
  s.synth.clear();
  if (s.prefetchTimer) {
    clearTimeout(s.prefetchTimer);
    s.prefetchTimer = undefined;
  }
}

function schedulePrefetch(s: Session, playId: number): void {
  if (s.engine !== 'kokoro') return;
  if (s.prefetchTimer) clearTimeout(s.prefetchTimer);
  s.prefetchTimer = window.setTimeout(() => {
    s.prefetchTimer = undefined;
    if (session !== s || s.playId !== playId || s.paused) return;
    for (let k = s.index + 1; k <= Math.min(s.chunks.length - 1, s.index + PREFETCH); k++) void synthAt(s, k, 'prefetch').catch(() => undefined);
  }, PREFETCH_DELAY_MS);
}

async function playCurrent(s: Session): Promise<void> {
  if (session !== s) return;
  const i = s.index;
  const playId = ++playIds;
  s.playId = playId;
  s.paused = false;
  const chunk = s.chunks[i];
  now.textContent = chunk.text;
  setBusy(true);
  render();
  if (s.engine === 'browser') {
    s.wordRanges = [];
    playBrowser(playId, chunk.text);
    return;
  }
  try {
    const synth = await synthAt(s, i, 'current');
    if (session !== s || s.playId !== playId) return;
    s.wordRanges = chunk.code ? [] : mapWords(s.blocks[chunk.block].src, chunk, synth.words);
    s.reached = { block: chunk.block, offset: chunk.start };
    playAudio(playId, synth.audio, chunk.text, synth.words);
  } catch (err) {
    if (session !== s || s.playId !== playId) return;
    if (String(err).includes('cancelled')) return;
    log(`synthesis failed: ${String(err)}`);
    say(`{other-project} Reader: ${String(err)}`);
    finish();
  }
}

function onPlaying(playId: number): void {
  const s = session;
  if (!s || s.playId !== playId) return;
  const c = s.chunks[s.index];
  setBusy(false);
  if (settings.highlight) void toPage(s.tabId, { type: 'wtts-mark', block: c.block, start: c.start, end: c.end, scroll: true });
  render();
  schedulePrefetch(s, playId);
}

function onEnded(playId: number): void {
  const s = session;
  if (!s || s.playId !== playId || s.paused) return;
  if (s.index + 1 < s.chunks.length) {
    s.index += 1;
    void playCurrent(s);
  } else {
    finish();
  }
}

function onWord(playId: number, index: number): void {
  const s = session;
  if (!s || s.playId !== playId) return;
  const r = s.wordRanges[index];
  if (!r) return;
  const c = s.chunks[s.index];
  s.reached = { block: c.block, offset: r[0] };
  if (settings.highlight) void toPage(s.tabId, { type: 'wtts-word', block: c.block, start: r[0], end: r[1] });
}

/** Back or Forward: move at once and show the chunk; synthesis waits until the clicks stop. */
function step(delta: number): void {
  const s = session;
  if (!s) return;
  s.index = Math.max(0, Math.min(s.chunks.length - 1, s.index + delta));
  s.playId = 0;
  s.paused = false;
  cancelInFlight(s);
  stopAudio();
  const c = s.chunks[s.index];
  now.textContent = c.text;
  s.reached = { block: c.block, offset: c.start };
  if (settings.highlight) void toPage(s.tabId, { type: 'wtts-mark', block: c.block, start: c.start, end: c.end, scroll: true });
  setBusy(true);
  render();
  if (s.debounce) clearTimeout(s.debounce);
  s.debounce = window.setTimeout(() => {
    s.debounce = undefined;
    if (session === s) void playCurrent(s);
  }, DEBOUNCE_MS);
}

/** Pause while playing; otherwise Read: from the chunk at the page's caret (where a pause left it, or a click). */
async function pauseOrRead(tabId?: number): Promise<void> {
  const s = session;
  if (!s) {
    await begin('cursor', tabId);
    return;
  }
  if (!s.paused && s.playId !== 0) {
    s.paused = true;
    s.playId = 0;
    if (s.debounce) clearTimeout(s.debounce);
    if (s.prefetchTimer) clearTimeout(s.prefetchTimer);
    s.debounce = s.prefetchTimer = undefined;
    stopAudio();
    const at = s.reached ?? { block: s.chunks[s.index].block, offset: s.chunks[s.index].start };
    void toPage(s.tabId, { type: 'wtts-set-caret', block: at.block, offset: at.offset });
    setBusy(false);
    render();
    return;
  }
  if (s.engine === 'browser') {
    const engine = await chooseEngine();
    if (session !== s) return;
    if (engine === 'kokoro') {
      s.engine = 'kokoro';
      say('');
    }
  } else if (host.status !== 'ready') {
    try {
      await host.start(settings.voice, settings.device);
    } catch (err) {
      say(`Kokoro is not available: ${String(err)}`);
      return;
    }
  }
  const at = await toPage<Point | null>(s.tabId, { type: 'wtts-caret' });
  if (at) s.index = chunkIndexAt(s, at);
  await playCurrent(s);
}

function finish(): void {
  const s = session;
  if (s) {
    if (s.debounce) clearTimeout(s.debounce);
    if (s.prefetchTimer) clearTimeout(s.prefetchTimer);
    void toPage(s.tabId, { type: 'wtts-clear' });
  }
  session = undefined;
  stopAudio();
  setBusy(false);
  setWord('{other-project} Reader', true);
  render();
}

function stop(): void {
  if (session) {
    cancelInFlight(session);
    host.cancelAll();
  }
  finish();
}

/* ---------- player ---------- */

let current: { playId: number; url: string; words: WordTime[]; label: string } | undefined;
let raf = 0;
let lastWordIdx = -1;
let awaitingGesture = false;

function fitWord(): void {
  const availW = word.clientWidth - 8;
  const availH = word.clientHeight - 4;
  if (availW <= 0 || availH <= 0) return;
  const MIN = 14;
  let lo = MIN;
  let hi = Math.max(MIN, Math.min(settings.wordMax, Math.floor(availH / 1.1)));
  word.style.fontSize = hi + 'px';
  if (wordText.scrollWidth <= availW) return;
  while (hi - lo > 1) {
    const mid = (lo + hi) >> 1;
    word.style.fontSize = mid + 'px';
    if (wordText.scrollWidth <= availW) lo = mid;
    else hi = mid;
  }
  word.style.fontSize = lo + 'px';
}

function setWord(text: string, dim: boolean): void {
  wordText.textContent = text;
  word.classList.toggle('dim', dim);
  fitWord();
}

function setBusy(on: boolean, label?: string): void {
  word.classList.toggle('busy', on);
  if (!on && !session) word.classList.add('dim');
  if (label) now.textContent = label;
  for (const b of [startBtn, backBtn, forwardBtn]) b.disabled = on && !session;
}

function revoke(): void {
  if (current) URL.revokeObjectURL(current.url);
}

function stopAudio(): void {
  audio.pause();
  revoke();
  current = undefined;
  audio.removeAttribute('src');
  audio.load();
  if (raf) cancelAnimationFrame(raf);
  raf = 0;
  speechSynthesis.cancel();
}

function tick(): void {
  if (!current || audio.paused) {
    raf = 0;
    return;
  }
  const t = audio.currentTime;
  let idx = -1;
  for (let i = 0; i < current.words.length; i++) {
    if (t >= current.words[i].start) idx = i;
    else break;
  }
  if (idx !== lastWordIdx && idx >= 0) {
    lastWordIdx = idx;
    setWord(current.words[idx].text, false);
    onWord(current.playId, idx);
  }
  raf = requestAnimationFrame(tick);
}

function playAudio(playId: number, wav: Blob, label: string, words: WordTime[]): void {
  revoke();
  current = { playId, url: URL.createObjectURL(wav), words, label };
  startCurrent();
}

function startCurrent(): void {
  const c = current;
  if (!c) return;
  audio.src = c.url;
  audio.playbackRate = settings.rate;
  audio.currentTime = 0;
  lastWordIdx = -1;
  if (c.words.length === 0) setWord(c.label, false);
  audio.play().then(
    () => {
      awaitingGesture = false;
      enableBtn.classList.remove('show');
      onPlaying(c.playId);
      if (!raf) raf = requestAnimationFrame(tick);
    },
    (err: unknown) => {
      if (String(err).includes('NotAllowedError')) {
        awaitingGesture = true;
        enableBtn.classList.add('show');
        setBusy(false);
        setWord('click Enable audio once', true);
        return;
      }
      log(`play failed: ${String(err)}`);
    },
  );
}

audio.addEventListener('ended', () => {
  const id = current?.playId;
  revoke();
  current = undefined;
  if (raf) cancelAnimationFrame(raf);
  raf = 0;
  if (id !== undefined) onEnded(id);
});
audio.addEventListener('play', () => {
  if (!raf) raf = requestAnimationFrame(tick);
});

/** The fallback: Edge's offline voice, with word boundaries from the speech engine. */
function playBrowser(playId: number, text: string): void {
  speechSynthesis.cancel();
  const u = new SpeechSynthesisUtterance(text);
  const v = localVoice();
  if (v) u.voice = v;
  u.rate = Math.min(10, Math.max(0.1, settings.rate * settings.pace));
  const tokens: { start: number; text: string }[] = [];
  for (const m of text.matchAll(/\S+/g)) tokens.push({ start: m.index ?? 0, text: m[0] });
  const s = session;
  if (s) {
    const c = s.chunks[s.index];
    s.wordRanges = c.code ? [] : mapWords(s.blocks[c.block].src, c, tokens);
  }
  u.onstart = () => onPlaying(playId);
  u.onboundary = (e) => {
    if (e.name !== 'word') return;
    let idx = -1;
    for (let i = 0; i < tokens.length; i++) if (tokens[i].start <= e.charIndex) idx = i;
    if (idx < 0) return;
    setWord(tokens[idx].text, false);
    onWord(playId, idx);
  };
  u.onend = () => onEnded(playId);
  u.onerror = (e) => {
    if (e.error !== 'interrupted' && e.error !== 'canceled') log(`speech error ${e.error}`);
  };
  speechSynthesis.speak(u);
}

/* ---------- ui ---------- */

function render(): void {
  const s = session;
  const reading = !!s && !s.paused && s.playId !== 0;
  pauseBtn.textContent = reading ? 'Pause' : 'Read';
  pauseBtn.className = reading ? 'yellow' : 'green';
  const status = !s ? 'idle' : s.paused ? 'paused' : reading ? 'playing' : 'loading';
  pos.textContent = (s ? `chunk ${s.index + 1} of ${s.chunks.length} · ${s.engine} · ` : '') + `${settings.verbosity} · ${status}`;
  svcState.textContent = `kokoro: ${serviceStatus}${serviceDetail ? ` (${serviceDetail})` : ''}`;
  const up = serviceStatus === 'ready' || serviceStatus === 'starting';
  svcBtn.textContent = up ? 'End service' : 'Start service';
  svcBtn.className = up ? 'red' : 'green';
  rateInput.value = String(settings.rate);
  rateText.textContent = settings.rate.toFixed(2) + 'x';
  verbosityBtn.textContent = settings.verbosity;
}

function flash(b: HTMLButtonElement): void {
  b.classList.add('flash');
  setTimeout(() => b.classList.remove('flash'), 220);
}

function save(): void {
  void chrome.storage.local.set({ settings });
}

enableBtn.addEventListener('click', () => {
  enableBtn.classList.remove('show');
  if (awaitingGesture) {
    awaitingGesture = false;
    startCurrent();
  }
});
startBtn.addEventListener('click', () => void begin('top'));
pauseBtn.addEventListener('click', () => void pauseOrRead());
backBtn.addEventListener('click', () => {
  flash(backBtn);
  step(-1);
});
forwardBtn.addEventListener('click', () => {
  flash(forwardBtn);
  step(1);
});
svcBtn.addEventListener('click', () => {
  if (serviceStatus === 'ready' || serviceStatus === 'starting') {
    stop();
    host.stop();
  } else {
    host.start(settings.voice, settings.device).catch((err) => say(`Kokoro did not start: ${String(err)}`));
  }
});
rateInput.addEventListener('input', () => {
  settings.rate = Number(rateInput.value);
  audio.playbackRate = settings.rate;
  rateText.textContent = settings.rate.toFixed(2) + 'x';
});
rateInput.addEventListener('change', save);
verbosityBtn.addEventListener('click', () => {
  settings.verbosity = VERBOSITIES[(VERBOSITIES.indexOf(settings.verbosity) + 1) % VERBOSITIES.length];
  save();
  render();
});
paceInput.addEventListener('change', () => {
  const v = Number(paceInput.value);
  if (v >= 0.5 && v <= 2) settings.pace = v;
  save();
});
voiceInput.addEventListener('change', () => {
  settings.voice = voiceInput.value.trim() || 'af_heart';
  save();
  host.stop();
});
hlInput.addEventListener('change', () => {
  settings.highlight = hlInput.checked;
  save();
  if (!settings.highlight && session) void toPage(session.tabId, { type: 'wtts-clear' });
});
window.addEventListener('resize', fitWord);
new ResizeObserver(fitWord).observe(word);

/* ---------- commands from the page, menu and keyboard ---------- */

function run(cmd: PanelCommand): void {
  log(`command ${cmd.action}`);
  switch (cmd.action) {
    case 'begin':
      void begin('top', cmd.tabId);
      break;
    case 'read':
      void pauseOrRead(cmd.tabId);
      break;
    case 'selection':
      void begin('selection', cmd.tabId);
      break;
    case 'pause':
      void pauseOrRead(cmd.tabId);
      break;
    case 'back':
      step(-1);
      break;
    case 'forward':
      step(1);
      break;
  }
}

chrome.runtime.onMessage.addListener((m: PanelCommand) => {
  if (m?.type === 'wtts-command') {
    void chrome.storage.session.remove('pending');
    run(m);
  }
});

chrome.tabs.onUpdated.addListener((tabId, info) => {
  if (session && tabId === session.tabId && info.status === 'loading') {
    log('the page navigated; stopping');
    stop();
  }
});
chrome.tabs.onRemoved.addListener((tabId) => {
  if (session && tabId === session.tabId) stop();
});

void (async () => {
  const stored = (await chrome.storage.local.get('settings')).settings as Partial<Settings> | undefined;
  Object.assign(settings, stored ?? {});
  paceInput.value = String(settings.pace);
  voiceInput.value = settings.voice;
  hlInput.checked = settings.highlight;
  render();
  // A command that opened the panel arrives before the panel can listen; it waits in session storage.
  const pending = (await chrome.storage.session.get('pending')).pending as PanelCommand | undefined;
  if (pending && Date.now() - pending.at < 10_000) {
    await chrome.storage.session.remove('pending');
    run(pending);
  }
})();
speechSynthesis.getVoices();

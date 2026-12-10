/** The native port to the bridge (host/bridge.py), which runs the Kokoro service in WSL. */

export const HOST_NAME = 'com.other-project.wtts';

export interface WordTime {
  text: string;
  start: number;
  end: number;
}

export interface Synth {
  /** The WAV, whole. */
  audio: Blob;
  words: WordTime[];
  duration: number;
  cached: boolean;
}

export type ServiceStatus = 'stopped' | 'starting' | 'ready' | 'error';
export type Priority = 'current' | 'prefetch';

interface Pending {
  resolve: (s: Synth) => void;
  reject: (e: Error) => void;
  /** Set once the done message arrives; parts follow it. */
  done?: { words: WordTime[]; duration: number; cached: boolean; parts: string[]; expected: number };
}

type HostMessage =
  | { type: 'status'; status: ServiceStatus; detail: string }
  | { type: 'pong'; status: ServiceStatus }
  | { type: 'done'; id: number; ok: boolean; cancelled?: boolean; error?: string; words?: WordTime[]; duration?: number; cached?: boolean; parts?: number }
  | { type: 'part'; id: number; index: number; data: string };

export class KokoroHost {
  private port: chrome.runtime.Port | undefined;
  private ids = 0;
  private readonly pending = new Map<number, Pending>();
  private starting: Promise<void> | undefined;
  private startWaiters: { resolve: () => void; reject: (e: Error) => void }[] = [];
  status: ServiceStatus = 'stopped';

  constructor(
    private readonly onStatus: (s: ServiceStatus, detail: string) => void,
    private readonly log: (l: string) => void,
  ) {}

  private setStatus(s: ServiceStatus, detail: string): void {
    this.status = s;
    this.onStatus(s, detail);
    if (s === 'ready') {
      for (const w of this.startWaiters) w.resolve();
      this.startWaiters = [];
      this.starting = undefined;
    } else if (s === 'error' || s === 'stopped') {
      for (const w of this.startWaiters) w.reject(new Error(detail || `kokoro ${s}`));
      this.startWaiters = [];
      this.starting = undefined;
    }
  }

  private connect(): chrome.runtime.Port {
    if (this.port) return this.port;
    const port = chrome.runtime.connectNative(HOST_NAME);
    this.port = port;
    port.onMessage.addListener((m: HostMessage) => this.receive(m));
    port.onDisconnect.addListener(() => {
      const why = chrome.runtime.lastError?.message ?? 'host closed';
      this.log(`native host disconnected: ${why}`);
      this.port = undefined;
      for (const p of this.pending.values()) p.reject(new Error(why));
      this.pending.clear();
      this.setStatus(this.status === 'stopped' ? 'stopped' : 'error', why);
    });
    return port;
  }

  /** Starts the bridge and the Kokoro service; resolves when the service says ready (about 8 to 14 s cold). */
  start(voice: string, device: string): Promise<void> {
    if (this.port && this.status === 'ready') return Promise.resolve();
    if (this.starting) return this.starting;
    this.starting = new Promise<void>((resolve, reject) => {
      this.startWaiters.push({ resolve, reject });
      try {
        this.connect().postMessage({ type: 'start', voice, device });
      } catch (err) {
        this.setStatus('error', String(err));
      }
    });
    return this.starting;
  }

  /** Ends the service and the bridge with it. */
  stop(): void {
    this.cancelAll();
    const port = this.port;
    this.port = undefined;
    this.status = 'stopped';
    try {
      port?.postMessage({ type: 'stop' });
      port?.disconnect();
    } catch {
      // already gone
    }
    this.setStatus('stopped', '');
  }

  synthesize(text: string, speed: number, priority: Priority, signal: AbortSignal): Promise<Synth> {
    if (signal.aborted) return Promise.reject(new Error('cancelled'));
    const port = this.port;
    if (!port || this.status !== 'ready') return Promise.reject(new Error('kokoro is not running'));
    const id = ++this.ids;
    return new Promise<Synth>((resolve, reject) => {
      const onAbort = () => {
        if (!this.pending.delete(id)) return;
        try {
          port.postMessage({ type: 'cancel', ids: [id] });
        } catch {
          // gone
        }
        reject(new Error('cancelled'));
      };
      signal.addEventListener('abort', onAbort, { once: true });
      this.pending.set(id, {
        resolve: (s) => {
          signal.removeEventListener('abort', onAbort);
          resolve(s);
        },
        reject: (e) => {
          signal.removeEventListener('abort', onAbort);
          reject(e);
        },
      });
      port.postMessage({ type: 'synth', id, text, speed, priority });
    });
  }

  cancelAll(): void {
    const ids = [...this.pending.keys()];
    for (const p of this.pending.values()) p.reject(new Error('cancelled'));
    this.pending.clear();
    if (ids.length && this.port) {
      try {
        this.port.postMessage({ type: 'cancel', ids });
      } catch {
        // gone
      }
    }
  }

  private receive(m: HostMessage): void {
    switch (m.type) {
      case 'status':
        this.log(`kokoro ${m.status} ${m.detail}`);
        this.setStatus(m.status, m.detail);
        return;
      case 'pong':
        return;
      case 'done': {
        const p = this.pending.get(m.id);
        if (!p) return;
        if (!m.ok) {
          this.pending.delete(m.id);
          p.reject(new Error(m.cancelled ? 'cancelled' : m.error || 'kokoro failed'));
          return;
        }
        p.done = { words: m.words ?? [], duration: m.duration ?? 0, cached: !!m.cached, parts: [], expected: m.parts ?? 0 };
        if (p.done.expected === 0) this.finish(m.id, p);
        return;
      }
      case 'part': {
        const p = this.pending.get(m.id);
        if (!p || !p.done) return;
        p.done.parts[m.index] = m.data;
        if (p.done.parts.filter((x) => x !== undefined).length === p.done.expected) this.finish(m.id, p);
        return;
      }
    }
  }

  private finish(id: number, p: Pending): void {
    this.pending.delete(id);
    const d = p.done!;
    const chunks = d.parts.map((b64) => {
      const bin = atob(b64);
      const bytes = new Uint8Array(bin.length);
      for (let i = 0; i < bin.length; i++) bytes[i] = bin.charCodeAt(i);
      return bytes;
    });
    p.resolve({ audio: new Blob(chunks, { type: 'audio/wav' }), words: d.words, duration: d.duration, cached: d.cached });
  }
}

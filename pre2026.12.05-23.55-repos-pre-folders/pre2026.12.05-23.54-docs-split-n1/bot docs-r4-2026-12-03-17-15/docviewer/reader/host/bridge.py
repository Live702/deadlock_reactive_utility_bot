"""{other-project} Reader for Edge: the native messaging bridge.

Edge starts this (through wtts-host.bat, wsl.exe and wtts-host.sh) when the extension opens a native port,
and ends it when the port closes. It speaks Edge's framing on stdin and stdout (a 4-byte little-endian
length, then UTF-8 JSON) and the Kokoro service's JSON lines on the service's pipes. The service is
kokoro_service.py, unchanged from the VS Code reader, started on demand with this interpreter.

  in : {"type": "start", "voice": "af_heart", "device": "auto"}
  in : {"type": "synth", "id": 1, "text": "...", "speed": 1.3, "priority": "current" | "prefetch"}
  in : {"type": "cancel", "ids": [1, 2]}
  in : {"type": "stop"}
  out: {"type": "status", "status": "starting" | "ready" | "stopped" | "error", "detail": "..."}
  out: {"type": "done", "id": 1, "ok": true, "cached": false, "duration": 3.2, "words": [...], "parts": 2}
       then "parts" messages {"type": "part", "id": 1, "index": 0, "data": "<base64 of a WAV slice>"}
  out: {"type": "done", "id": 1, "ok": false, "cancelled": true} or {..., "error": "..."}

A message to Edge is capped at 1 MB, so audio goes in slices of 524,286 bytes (a multiple of 3, so the
base64 parts concatenate into the base64 of the whole file). Audio and word times are cached by
voice, speed and text under ~/.cache/other-project-reader-edge.
"""
import base64
import hashlib
import json
import os
import struct
import subprocess
import sys
import threading
import time

HERE = os.path.dirname(os.path.abspath(__file__))
SERVICE = os.path.join(HERE, "kokoro_service.py")
CACHE = os.path.join(os.path.expanduser("~"), ".cache", "other-project-reader-edge")
WORDS_FORMAT = 3
SLICE = 524286

os.makedirs(CACHE, exist_ok=True)
_log = open(os.path.join(CACHE, "bridge.log"), "a", buffering=1, encoding="utf-8")
_out = sys.stdout.buffer
_out_lock = threading.Lock()


def log(msg):
    _log.write(f"{time.strftime('%Y-%m-%d %H:%M:%S')} {msg}\n")


def send(obj):
    data = json.dumps(obj).encode("utf-8")
    with _out_lock:
        _out.write(struct.pack("<I", len(data)))
        _out.write(data)
        _out.flush()


def read_message():
    head = sys.stdin.buffer.read(4)
    if len(head) < 4:
        return None
    (n,) = struct.unpack("<I", head)
    body = sys.stdin.buffer.read(n)
    if len(body) < n:
        return None
    return json.loads(body.decode("utf-8"))


def cache_key(voice, speed, text):
    return hashlib.sha256(f"kokoro|words{WORDS_FORMAT}|{voice}|{speed}|{text}".encode("utf-8")).hexdigest()


def send_audio(rid, wav, words, duration, cached):
    with open(wav, "rb") as f:
        audio = f.read()
    parts = [audio[i:i + SLICE] for i in range(0, len(audio), SLICE)]
    send({"type": "done", "id": rid, "ok": True, "cached": cached, "duration": duration, "words": words, "parts": len(parts)})
    for i, p in enumerate(parts):
        send({"type": "part", "id": rid, "index": i, "data": base64.b64encode(p).decode("ascii")})


class Service:
    """The Kokoro service process, its reader thread, and the requests waiting on it."""

    def __init__(self):
        self.proc = None
        self.status = "stopped"
        self.voice = "af_heart"
        self.lock = threading.Lock()
        self.waiting = {}  # id -> (wav, sidecar)

    def set_status(self, status, detail=""):
        self.status = status
        send({"type": "status", "status": status, "detail": detail})
        log(f"service {status} {detail}")

    def start(self, voice, device):
        with self.lock:
            if self.proc and self.proc.poll() is None:
                send({"type": "status", "status": self.status, "detail": ""})
                return
            self.voice = voice or "af_heart"
            env = dict(os.environ, OTHER_PROJECT_KOKORO_VOICE=self.voice, OTHER_PROJECT_KOKORO_DEVICE=device or "auto")
            self.set_status("starting", "launching")
            self.proc = subprocess.Popen([sys.executable, SERVICE], stdin=subprocess.PIPE, stdout=subprocess.PIPE,
                                         stderr=_log, env=env, text=True, bufsize=1)
        threading.Thread(target=self.read, args=(self.proc,), daemon=True).start()

    def read(self, proc):
        for line in proc.stdout:
            line = line.strip()
            if not line.startswith("{"):
                continue
            try:
                msg = json.loads(line)
            except json.JSONDecodeError:
                log(f"unparsed: {line}")
                continue
            if msg.get("event") == "ready":
                self.set_status("ready", f"{msg.get('device')} in {msg.get('load_seconds')}s")
                continue
            if msg.get("event") == "fatal":
                self.set_status("error", msg.get("error", "fatal"))
                continue
            rid = msg.get("id")
            with self.lock:
                entry = self.waiting.pop(rid, None)
            if entry is None:
                continue
            wav, side = entry
            if msg.get("ok") and os.path.exists(wav):
                words, duration = msg.get("words") or [], msg.get("duration") or 0
                try:
                    with open(side, "w", encoding="utf-8") as f:
                        json.dump({"words": words, "duration": duration}, f)
                except OSError:
                    pass
                send_audio(rid, wav, words, duration, False)
            else:
                send({"type": "done", "id": rid, "ok": False, "cancelled": bool(msg.get("cancelled")),
                      "error": msg.get("error", "")})
        code = proc.wait()
        with self.lock:
            failed = list(self.waiting)
            self.waiting.clear()
            current = proc is self.proc
            if current:
                self.proc = None
        for rid in failed:
            send({"type": "done", "id": rid, "ok": False, "error": f"service exited {code}"})
        if current:
            self.set_status("stopped" if code in (0, None, -15) else "error", "" if code in (0, None, -15) else f"exited {code}")

    def synth(self, rid, text, speed, priority):
        text = " ".join((text or "").split())
        key = cache_key(self.voice, speed, text)
        wav = os.path.join(CACHE, key + ".wav")
        side = wav + ".json"
        if os.path.exists(wav) and os.path.getsize(wav) > 44 and os.path.exists(side):
            try:
                with open(side, encoding="utf-8") as f:
                    s = json.load(f)
                send_audio(rid, wav, s.get("words") or [], s.get("duration") or 0, True)
                return
            except (OSError, ValueError):
                pass
        with self.lock:
            proc = self.proc
            if not proc or proc.poll() is not None:
                send({"type": "done", "id": rid, "ok": False, "error": "service not started"})
                return
            self.waiting[rid] = (wav, side)
        self.write(proc, {"id": rid, "text": text, "output_file": wav, "speed": speed, "voice": self.voice, "priority": priority})

    def cancel(self, ids):
        with self.lock:
            proc = self.proc
        if proc and ids:
            self.write(proc, {"cancel": ids})

    def write(self, proc, obj):
        try:
            proc.stdin.write(json.dumps(obj) + "\n")
            proc.stdin.flush()
        except (OSError, ValueError) as e:
            log(f"write failed: {e!r}")

    def stop(self):
        with self.lock:
            proc = self.proc
        if proc and proc.poll() is None:
            try:
                proc.stdin.close()
                proc.terminate()
            except OSError:
                pass


def main():
    log(f"bridge up, python {sys.executable}, args {sys.argv[1:]}")
    svc = Service()
    while True:
        try:
            msg = read_message()
        except (ValueError, OSError) as e:
            log(f"bad message: {e!r}")
            break
        if msg is None:
            break
        kind = msg.get("type")
        if kind == "start":
            svc.start(msg.get("voice"), msg.get("device"))
        elif kind == "synth":
            svc.synth(msg.get("id"), msg.get("text"), float(msg.get("speed") or 1.0), msg.get("priority") or "prefetch")
        elif kind == "cancel":
            svc.cancel(msg.get("ids") or [])
        elif kind == "stop":
            svc.stop()
        elif kind == "ping":
            send({"type": "pong", "status": svc.status})
    log("port closed, bridge exiting")
    svc.stop()
    return 0


if __name__ == "__main__":
    sys.exit(main())

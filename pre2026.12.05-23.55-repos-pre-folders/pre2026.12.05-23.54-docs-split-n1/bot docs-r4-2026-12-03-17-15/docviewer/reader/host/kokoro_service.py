"""{other-project} Reader Kokoro service.

One long-lived process. Reads JSON lines on stdin, writes JSON lines on stdout.

  in : {"id": 1, "text": "...", "output_file": "/mnt/c/...wav", "speed": 1.0, "voice": "af_heart",
        "priority": "current" | "prefetch"}
  in : {"cancel": [1, 2, 3]}     drop queued ids; an id in progress is abandoned at the next sentence
  out: {"id": 1, "ok": false, "cancelled": true}
  out: {"id": 1, "ok": true, "file": "...", "duration": 3.21, "sample_rate": 24000,
        "words": [{"text": "hello", "start": 0.00, "end": 0.31}, ...]}
  out: {"id": 1, "ok": false, "error": "..."}

On start it prints {"event": "ready", "device": "cpu|cuda", "voice": "...", "load_seconds": n}.
Word times come from Kokoro's own alignment (misaki tokens carry start_ts / end_ts).
"""
import collections
import json
import os
import re
import sys
import threading
import time

os.environ.setdefault("TOKENIZERS_PARALLELISM", "false")

# The protocol owns fd 1. Everything else that thinks it is printing to stdout, including
# libraries that shell out to pip, lands on stderr instead.
_PROTOCOL_FD = os.dup(1)
os.dup2(2, 1)
sys.stdout = sys.stderr
_protocol = os.fdopen(_PROTOCOL_FD, "w", buffering=1)


def emit(obj):
    _protocol.write(json.dumps(obj) + "\n")
    _protocol.flush()


def log(msg):
    sys.stderr.write(f"[kokoro-service] {msg}\n")
    sys.stderr.flush()


SPLIT_PATTERN = r"(?<=[.!?;:])\s+|\n+"


def split_token(w, st, en):
    """A path or snake_case name arrives from misaki as ONE token spanning every second it takes
    to read. Split it into pieces on / and _ (and on - inside long pieces), keeping each separator
    on the piece that follows it so slashes stay visible, and share the time by character count."""
    if "/" in w or "_" in w:
        pieces = [p for p in re.findall(r"[/_]*[^/_]+|[/_]+", w) if p]
        out = []
        for p in pieces:
            if len(p) > 16 and "-" in p:
                out.extend(q for q in re.findall(r"-*[^-]+|-+", p) if q)
            else:
                out.append(p)
        pieces = out
    else:
        return [(w, st, en)]
    total = sum(len(p) for p in pieces) or 1
    span = max(0.0, en - st)
    res = []
    t = st
    for p in pieces:
        d = span * len(p) / total
        res.append((p, t, t + d))
        t += d
    if res:
        res[-1] = (res[-1][0], res[-1][1], en)
    return res


def main():
    t0 = time.time()
    try:
        import numpy as np
        import soundfile as sf
        import torch
        from kokoro import KPipeline
    except Exception as e:  # noqa: BLE001
        emit({"event": "fatal", "error": f"import failed: {e!r}"})
        return 2

    device = "cuda" if torch.cuda.is_available() and os.environ.get("OTHER_PROJECT_KOKORO_DEVICE", "auto") != "cpu" else "cpu"
    lang = os.environ.get("OTHER_PROJECT_KOKORO_LANG", "a")
    default_voice = os.environ.get("OTHER_PROJECT_KOKORO_VOICE", "af_heart")
    def build(offline):
        # Offline first: the model and voice are cached, and a Hub round trip can stall for a long time.
        # Anything missing from the cache raises, and the second attempt goes online for it.
        os.environ["HF_HUB_OFFLINE"] = "1" if offline else "0"
        pl = KPipeline(lang_code=lang, device=device, repo_id="hexgrad/Kokoro-82M")
        for _ in pl("{other-project} reader ready.", voice=default_voice, speed=1.0):
            pass
        return pl

    try:
        pipeline = build(offline=True)
    except Exception as e1:  # noqa: BLE001
        log(f"offline build failed ({e1!r}); retrying online")
        try:
            pipeline = build(offline=False)
        except Exception as e:  # noqa: BLE001
            emit({"event": "fatal", "error": f"pipeline failed: {e!r}"})
            return 3

    emit({"event": "ready", "device": device, "voice": default_voice, "lang": lang, "load_seconds": round(time.time() - t0, 2)})

    # The queue. A reader thread takes every line off stdin the moment it arrives, so the loop below
    # always knows what is waiting and can take the newest "current" request ahead of older prefetches,
    # and a cancel can drop a request before it starts or abandon one between sentences.
    cond = threading.Condition()
    queued = collections.OrderedDict()   # id -> request, arrival order
    cancelled = set()
    state = {"eof": False, "active": None}

    def reader():
        for raw in sys.stdin:
            raw = raw.strip()
            if not raw:
                continue
            try:
                req = json.loads(raw)
            except json.JSONDecodeError as e:
                emit({"ok": False, "error": f"bad json: {e}"})
                continue
            with cond:
                if "cancel" in req:
                    for cid in req.get("cancel") or []:
                        if cid in queued:
                            queued.pop(cid)
                            emit({"id": cid, "ok": False, "cancelled": True})
                        elif cid == state["active"]:
                            cancelled.add(cid)
                else:
                    rid = req.get("id")
                    queued[rid] = req
                cond.notify()
        with cond:
            state["eof"] = True
            cond.notify()

    threading.Thread(target=reader, name="stdin-reader", daemon=True).start()

    def pick():
        for rid, req in queued.items():
            if req.get("priority") == "current":
                return queued.pop(rid)
        _, req = queued.popitem(last=False)
        return req

    while True:
        with cond:
            while not queued and not state["eof"]:
                cond.wait()
            if not queued:
                return 0
            req = pick()
            state["active"] = req.get("id")
        rid = req.get("id")
        text = (req.get("text") or "").replace("\r", " ").replace("\n", " ").strip()
        out = req.get("output_file")
        speed = float(req.get("speed") or 1.0)
        voice = req.get("voice") or default_voice
        if not text or not out:
            emit({"id": rid, "ok": False, "error": "text and output_file are required"})
            continue
        try:
            t1 = time.time()
            audio_parts = []
            words = []
            offset = 0.0
            abandoned = False
            # Sentence-sized segments, so a cancel lands within a sentence and word times stay per segment.
            for result in pipeline(text, voice=voice, speed=speed, split_pattern=SPLIT_PATTERN):
                with cond:
                    if rid in cancelled:
                        abandoned = True
                if abandoned:
                    break
                audio = result.audio
                if audio is None:
                    continue
                a = audio.detach().cpu().numpy() if hasattr(audio, "detach") else np.asarray(audio)
                seg_len = len(a) / 24000.0
                toks = []
                for t in (result.tokens or []):
                    w = (t.text or "").strip()
                    if not w or not any(ch.isalnum() for ch in w):
                        continue
                    st = float(t.start_ts) if t.start_ts is not None else None
                    en = float(t.end_ts) if t.end_ts is not None else None
                    toks.append([w, st, en])
                # Tokens the aligner could not time (paths, symbols, unknown words) take the gap
                # between their timed neighbours, split evenly when several sit together.
                i = 0
                while i < len(toks):
                    if toks[i][1] is not None and toks[i][2] is not None:
                        i += 1
                        continue
                    j = i
                    while j < len(toks) and (toks[j][1] is None or toks[j][2] is None):
                        j += 1
                    left = toks[i - 1][2] if i > 0 and toks[i - 1][2] is not None else 0.0
                    right = toks[j][1] if j < len(toks) and toks[j][1] is not None else seg_len
                    if right <= left:
                        right = min(seg_len, left + 0.25 * (j - i))
                    step = (right - left) / max(1, j - i)
                    for k in range(i, j):
                        toks[k][1] = left + step * (k - i)
                        toks[k][2] = left + step * (k - i + 1)
                    i = j
                for w, st, en in toks:
                    for pw, pst, pen in split_token(w, st, en):
                        words.append({"text": pw, "start": round(offset + pst, 3), "end": round(offset + pen, 3)})
                audio_parts.append(a)
                offset += seg_len
            if abandoned:
                emit({"id": rid, "ok": False, "cancelled": True})
                continue
            if not audio_parts:
                emit({"id": rid, "ok": False, "error": "no audio produced"})
                continue
            full = np.concatenate(audio_parts).astype(np.float32)
            tmp = out + ".part"
            sf.write(tmp, full, 24000, format="WAV", subtype="PCM_16")
            os.replace(tmp, out)
            emit({
                "id": rid,
                "ok": True,
                "file": out,
                "duration": round(len(full) / 24000.0, 3),
                "sample_rate": 24000,
                "seconds": round(time.time() - t1, 3),
                "words": words,
            })
        except Exception as e:  # noqa: BLE001
            emit({"id": rid, "ok": False, "error": repr(e)})
        finally:
            with cond:
                cancelled.discard(rid)
                state["active"] = None
    return 0


if __name__ == "__main__":
    sys.exit(main())

"""Drives the bridge the way Edge does: framed JSON on its stdin and stdout.

Usage: python3 -I test_bridge.py <command...>   e.g.  python3 -I test_bridge.py sh wtts-host.sh
Starts the service, synthesizes one short and one long text, checks the audio arrives whole and is a WAV,
asks a third time to see the cache answer, cancels nothing, and closes the port.
"""
import base64
import json
import struct
import subprocess
import sys
import time

p = subprocess.Popen(sys.argv[1:], stdin=subprocess.PIPE, stdout=subprocess.PIPE)


def send(obj):
    data = json.dumps(obj).encode("utf-8")
    p.stdin.write(struct.pack("<I", len(data)) + data)
    p.stdin.flush()


def recv():
    head = p.stdout.read(4)
    if len(head) < 4:
        raise SystemExit("bridge closed")
    (n,) = struct.unpack("<I", head)
    assert n < 1024 * 1024, f"message of {n} bytes crosses Edge's 1 MB cap"
    return json.loads(p.stdout.read(n))


def synth(rid, text):
    t = time.time()
    send({"type": "synth", "id": rid, "text": text, "speed": 1.3, "priority": "current"})
    while True:
        m = recv()
        if m.get("type") == "done" and m["id"] == rid:
            break
    assert m["ok"], m
    data = "".join(recv()["data"] for _ in range(m["parts"]))
    audio = base64.b64decode(data)
    assert audio[:4] == b"RIFF" and audio[8:12] == b"WAVE", "not a WAV"
    print(f"id {rid}: {len(audio)} bytes in {m['parts']} parts, {m['duration']} s, {len(m['words'])} words, "
          f"cached {m['cached']}, {time.time() - t:.2f} s; first words {[w['text'] for w in m['words'][:5]]}")
    return m


send({"type": "ping"})
print("ping:", recv())
t = time.time()
send({"type": "start", "voice": "af_heart", "device": "auto"})
while True:
    m = recv()
    print("status:", m.get("status"), m.get("detail"))
    if m.get("status") in ("ready", "error"):
        break
print(f"start took {time.time() - t:.1f} s")
stamp = str(time.time())
synth(1, f"{other-project} Reader for Edge, bridge test {stamp}.")
long = " ".join(f"Sentence {i} of the long test, which runs past the one megabyte message cap." for i in range(30))
synth(2, long + " " + stamp)
synth(3, f"{other-project} Reader for Edge, bridge test {stamp}.")
p.stdin.close()
print("exit code", p.wait(timeout=20))

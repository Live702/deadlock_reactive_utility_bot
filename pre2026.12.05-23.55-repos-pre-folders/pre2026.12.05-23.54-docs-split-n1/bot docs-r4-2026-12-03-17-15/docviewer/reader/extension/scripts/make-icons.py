"""Draws the WTTS loudspeaker icon at 16, 32, 48 and 128 px as PNG, with no imaging library.

Usage: python3 -I scripts/make-icons.py <out_dir>
"""
import math
import os
import struct
import sys
import zlib

AMBER = (255, 184, 0)
DARK = (30, 30, 30)


def inside(x, y):
    """Shape in a unit square: a dark rounded tile, an amber speaker and two amber sound arcs."""
    r = 0.18
    cx, cy = min(max(x, r), 1 - r), min(max(y, r), 1 - r)
    if (x - cx) ** 2 + (y - cy) ** 2 > r * r:
        return None
    if 0.16 <= x <= 0.32 and 0.38 <= y <= 0.62:
        return AMBER
    if 0.32 <= x <= 0.52:
        half = 0.12 + (x - 0.32) / 0.20 * 0.20
        if abs(y - 0.5) <= half:
            return AMBER
    d = math.hypot(x - 0.50, y - 0.5)
    ang = abs(math.atan2(y - 0.5, x - 0.50))
    if ang < 0.85 and (0.17 <= d <= 0.24 or 0.31 <= d <= 0.38):
        return AMBER
    return DARK


def png(size, path):
    ss = 4
    rows = []
    for py in range(size):
        row = bytearray([0])
        for px in range(size):
            acc = [0, 0, 0, 0]
            for sy in range(ss):
                for sx in range(ss):
                    c = inside((px + (sx + 0.5) / ss) / size, (py + (sy + 0.5) / ss) / size)
                    if c:
                        acc[0] += c[0]; acc[1] += c[1]; acc[2] += c[2]; acc[3] += 255
            n = ss * ss
            a = acc[3] // n
            if a:
                cov = acc[3] // 255
                row += bytes([acc[0] // cov, acc[1] // cov, acc[2] // cov, a])
            else:
                row += bytes([0, 0, 0, 0])
        rows.append(bytes(row))

    def chunk(kind, data):
        c = kind + data
        return struct.pack(">I", len(data)) + c + struct.pack(">I", zlib.crc32(c) & 0xFFFFFFFF)

    raw = b"".join(rows)
    out = b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", size, size, 8, 6, 0, 0, 0)) + chunk(b"IDAT", zlib.compress(raw, 9)) + chunk(b"IEND", b"")
    with open(path, "wb") as f:
        f.write(out)


out_dir = sys.argv[1]
os.makedirs(out_dir, exist_ok=True)
for s in (16, 32, 48, 128):
    png(s, os.path.join(out_dir, f"{s}.png"))
print("icons written")

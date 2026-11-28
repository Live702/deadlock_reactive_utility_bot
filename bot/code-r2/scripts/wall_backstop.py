"""Wall-clock backstop and effective-rate receipt (n2 2026.11.27-23.57, after run 105).

Run 105 (1x) ran at about 0.77x real time, so the old wall deadline (cap + 180 s) killed it at game
40:43 during a base push. The game itself already stops on the GAME clock: FirstBot quits when game
time reaches N5_RUN_SECONDS or the game ends natively. The launcher's wall deadline is only a backstop
for a hung server, so it must allow slower-than-real play: cap / MIN_RATE + MARGIN wall seconds."""
import json
from pathlib import Path
MIN_RATE=0.6
MARGIN_SECONDS=300

def backstop_seconds(cap_game_seconds):
    return cap_game_seconds/MIN_RATE+MARGIN_SECONDS

def last_clock(diagnostics_path,tail_bytes=4_000_000):
    """Return (gameTime, hostTimescale) from the last N5_CLOCK_READBACK row, or None."""
    p=Path(diagnostics_path)
    if not p.exists():return None
    with p.open('rb') as f:
        size=f.seek(0,2);f.seek(max(0,size-tail_bytes));data=f.read().decode('utf-8','replace')
    for line in reversed(data.splitlines()):
        if line.startswith('N5_CLOCK_READBACK '):
            try:v=json.loads(line[18:]);return float(v['gameTime']),v.get('hostTimescale')
            except (ValueError,KeyError,TypeError):continue
    return None

def effective_rate_receipt(diagnostics_path,wall_seconds):
    c=last_clock(diagnostics_path)
    if c is None or not wall_seconds or wall_seconds<=0:return dict(status='UNKNOWN: no clock readback or wall time',wallSeconds=wall_seconds)
    return dict(gameTimeAtEnd=c[0],hostTimescale=c[1],wallSeconds=round(wall_seconds,1),effectiveRate=round(c[0]/wall_seconds,3),
                scope='last N5_CLOCK_READBACK game time over launcher wall seconds since process start; startup included')

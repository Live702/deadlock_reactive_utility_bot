# Numeric-semantics audit (n7, n1 rule A): ValveMovement, PushLane, Objectives, Director, ZiplineTasks

The replica is checked against the decode for float32 versus double, cvttss2si truncation, 2-D versus 3-D, < versus ≤, and the ×360 literal. Each item is **fixed** (with its test), **matches** the decode as written, or is **open** pending n8's re-read.

| # | Site | Was | Decode | Status |
|---|---|---|---|---|
| N-1 | ReplicaStuck timers, attempt window, comparisons | double | game time is float32 (GlobalVars.CurTime) | **fixed**: float32 inside; `StuckTimersAreFloat32GameTime` |
| N-2 | ZiplineHoldGate elapsed ≤ 0.175 | double, 0.175 | float elapsed ≤ 0.175f | **fixed**; `TheHoldGateComparesFloat32ElapsedAgainst0Point175f` |
| N-3 | ValveLaneAssigner last-change / notify times | double | float32 | **fixed** |
| N-4 | steering yaw → view basis | double Math.Cos/Sin | float | **fixed** (MathF); `SteeringUsesFloatTrig` |
| N-5 | SafeSpot radii 6 m / 7 m | × 39.3701 | ÷ 0.0254 (spec 3) | **fixed**; `SafeSpotDividesByPoint0254…` |
| N-6 | LaneFront pull-back | × 39.3701 | × 39.3701 (spec 3) | matches |
| N-7 | Priority truncation | (int) cast, which saturates in .NET | cvttss2si: NaN or out of range gives INT_MIN | **fixed**; I-1 |
| N-8 | Priority at R = 0, distance 0 | returned 0 | NaN, then INT_MIN (ranks below 0) | **fixed**, faithful (I-1 CONFIRMED) |
| N-9 | SafeSpot sampling | polar, 2 draws per sample | square offset, 4 draws per sample (x, y, discarded, coin) | **fixed** (I-2 CORRECTED); the four-draw test |
| N-10 | zipline-from-base enemy distance | 3-D | 2-D, strict | **fixed** (I-4 CORRECTED) |
| N-11 | base-threat test | 2-D, ≤ 3000 | 2-D, strict, radius 0 (always false) | **fixed** (I-7 CORRECTED); `BaseThreatIsDeadStrictAnd2D_I7Corrected` |
| N-12 | riding attack range | < (distance supplied by the host) | strict, 2-D | **fixed**: a 2-D overload (I-8 CONFIRMED) |
| N-13 | stuck: > 32 u 2-D; > 30 s; > 30 attempts; > threshold | — | as decoded | matches |
| N-14 | recovery: score ≥ 0.2 and random ≥ 0.3 | — | as decoded | matches |
| N-15 | traversal: wp.z > own.z + step | — | as decoded | matches |
| N-16 | LaneGoal: d (2-D) > 1300 leg; ≥ 250 push; leg step 3-D | — | as decoded | matches |
| N-17 | late game: > 18 × 360 (float) | — | the ×360 literal | matches (`StrictnessAsDecoded`) |
| N-18 | ChangeLane: < 40 s keeps | — | as decoded | matches |
| N-19 | front: r = floor(minutes)/8 in float; P0 = S − 5·r·d; flow dot > 0 blends | — | Valve's minutes are an int (cvttss2si); identical for t ≥ 0 | matches (`StrictnessAsDecoded`) |
| N-20 | O: first node with 3-D distance ≥ sight range | — | as decoded | matches |
| N-21 | S: the farthest by 3-D distance² | ties: first in list | ties: Valve's list order | **open** (the list order is not reproduced) |
| N-22 | F: 3-D ≤ 787 u | inference | not stated | **open**, needs n8 |
| N-23 | follower arrival ≤ 32 u, 2-D | inference (I-10) | not decoded | **open** |
| N-24 | RETURN_IDOL: the nearest reachable site | inference (I-3) | maybe the first reachable in list order | **open** |
| N-25 | front P0 height (I-5) | P0 as computed | only x and y are written | **open**: z = the slot's prior value |
| N-26 | recovery probe ties (I-9) | first best | not re-read | **open** |

| N-27 | SafeSpot pick | the first safe and reachable sample | the BEST-scoring sample (n8 16:57; float score, host-supplied until the curve is decoded) | **fixed**: all samples drawn and scored, strict > (tie open); `SafeSpotKeepsTheBestScoringSample…` |

**Faithfulness note:** with N-9, the replica's SafeSpot stream is draw-aligned with Valve's (four draws per sample). Identity still needs Valve's own draw values (USER condition 5).

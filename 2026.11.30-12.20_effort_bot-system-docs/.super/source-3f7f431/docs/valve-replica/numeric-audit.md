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
| N-21 | S: the farthest by 3-D distance² | stable sort | strict > from 0 over the structure list in index order: ties keep the earlier entry; distance 0 never chosen (n8 17:21) | **fixed**; `SNeverPicksADistanceZeroTower…`. The caller must pass Valve's registration order (not exposed: INTERPRETED order) |
| N-22 | F: 3-D ≤ 787 u | inference | a partition query: radius 787 (÷ 0.0254), mask 0xc, count > 0; read as a sphere (n8 17:21 PARTIAL) | **open**: the metric and the mask meaning are unverified |
| N-23 | follower arrival ≤ 32 u, 2-D | inference (I-10) | tolerance = VData m_flNavGoalTolerance (authored 32, constructor 64); the comparison is in the CAI navigator, not decoded (n8 17:21 PARTIAL) | **open**: 2-D vs 3-D and < vs ≤ unverified. `N5_NATIVE_PATH_GOAL` logs successRadius for a runtime check |
| N-24 | RETURN_IDOL | the nearest REACHABLE site | the NEAREST (strict <, earlier on ties, disabled skipped), then ONE reachability test, else no claim; target z + 32 (I-3 CORRECTED, n8 17:21) | **fixed**; `ReturnIdolTakesTheNearestSite…` |
| N-25 | front height (I-5) | P0 / blend as computed | both branches compute (x, y, z), then z + 128, then drop to ground (0xc66160) (I-5 CORRECTED) | **fixed**; `TheFrontIsRaised128ThenDroppedToGround…`. Offline, the ground is the nearest lane node's z (INTERPRETED) |
| N-26 | recovery probes (I-9) | best from −∞, wrap [0, 360) | best starts at 0, strict >: ties to the first; all zero keeps the start angle and mantles; start = RandomFloat(0, 360); angles in [−180, 180] (I-9 CONFIRMED) | **fixed**: best from 0, [−180, 180], `RecoverDraw`; `ProbeTiesGoToTheFirst…` |

| N-27 | SafeSpot pick | the first safe and reachable sample | the best score starts at score(S); a sample replaces it only if strictly greater; unreachable samples skipped; nothing better means S; coin 0 = snap the sample to the nearest lane node first (n8 16:57, 17:21) | **fixed**; `SafeSpotKeepsTheBestScoringSample…`, the four-draw test. The score and the lane snap are host-supplied |

**Faithfulness note:** with N-9, the replica's SafeSpot stream is draw-aligned with Valve's (four draws per sample). Identity still needs Valve's own draw values (USER condition 5).

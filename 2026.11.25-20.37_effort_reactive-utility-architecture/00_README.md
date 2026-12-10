# Reactive utility architecture effort

Opened 2026.11.25-20.37 on USER's go: "you're free to begin organizing the work however you'd like ... focus directly on creating a reference architecture first and checking best practice first."

Governing documents, read before any work here:
1. `../2026.11.24-18.48_user-thinking_deadlock-bot-project.md` (goal: rapidly prototype a reactive utility bot; SME acceptance)
2. `../2026.11.25-20.32_user-thinking_why-reactive-utility.md`
3. `../2026.11.25-20.32_user-thinking_developing-architecture-and-strategy.md` (the method this effort follows)
4. `../2026.11.24-21.01_user-thinking_deadlock-meta.md` and `../2026.11.25-00.28_user-thinking_deadlock-roaming-rules.md`

## Order of work

Phase A runs in parallel. Phase B starts when A's documents exist.

**Phase A: understanding**
- `research/`: best-in-class practice and prior art, each finding cross-checked against our environment (established technique, feasible here, open question).
  - R1 utility AI (n6)
  - R2 behaviour trees and hybrids (n6)
  - R3 state models, theory of mind, believability (n6)
  - R4 heuristics to initial weights, and the data science of fitting and evaluating them (n1)
- `environment/`: what is accomplishable here (n5). Native observations, controls, events and their costs; the frame budget; perception rules; the input owner; which existing components carry forward, with file paths, and which decision code is retired.
- `meta-breakdown/`: every meta behaviour mapped to the decisions, considerations, perception and memory needed to produce it (n2).

**Phase B: design**
- `architecture/`: the end-to-end reference architecture and implementation guide (n1 drafts, n2 attacks, n6 reviews against research). Decision taxonomy, utility engine, state model and lifecycle (enter, tick with rethink, exit hook), behaviour-tree execution, memory, schemas, interfaces, methods, the weight pipeline, and performance in our environment. Cross-checked against `meta-breakdown/` and `environment/`.

**Phase C: prototype and analysis**
- `prototype/`: a broad prototype across all behaviour classes, built to the reference (n5).
- `scenarios/`: narrow test circumstances and the analysis method against the meta (n2, n5).

## Rules
- The heuristic is not high value: never code, polish or gate heuristics.
- Ad hoc decision code is paused until the reference architecture exists. Existing infrastructure is kept.
- Proportion: no check heavier than the claim it supports. SME review is the acceptance.
- Docs here are typed (Alphalisk header). Originals stay where they are; copy in, never move.

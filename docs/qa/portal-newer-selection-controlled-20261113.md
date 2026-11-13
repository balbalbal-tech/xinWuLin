# Portal selection during an outstanding walk, 2026-11-13

## One production predicate

Fixed integration base: `65ea64faefd4e3bbc92e4ffab2fffa49e6905d8a`, Main SHA-256 `a96f9adbbb910314f4b21b18cca4407434b29b2f5648782ebdec205f78a676e2`. Only SelectPortal changes:
```csharp
if(commandRevision is not null||!PortalContactReady(p))Move(p.X,p.Z,preservePortal:true);
```
All other latest Main bytes, including the NPC accept change, are retained. Existing accepted movement is not cancelled or cleared by this selection; the existing one-slot queue retains the newest portal target. There is no new retry/timer or broader travel admission.

Previously, selecting B while the last known position was in contact but an older walk was outstanding cleared the queue and scheduled no approach. A supplied newer same-epoch position away from B then left a pending intent outside contact with no return movement. The controlled baseline reproduces this source-state trace; it is not a live-server reproduction.

## New actual controlled result

At 2026-11-13 06:08:11–06:08:13 UTC, baseline and candidate exact-method fixtures were separately compiled and run using the same Program. All four stages exited 0. Compiler stdout/stderr and managed stderr were empty. Original stdout logs contain 14 snapshots each across six groups; the exact expected-trace comparison passed.

Coverage includes the baseline gap/candidate queue, supplied later contact with one travel, newer C replacing B, cancellation preserving the old command, existing guards, near/far paths and retirement. The runner reported 2.399 seconds and all four process groups closed. The elapsed number is a receipt snapshot, not an independently timed final-write measurement. Source/RSP/executed-artifact hashes were retained; no raw PE/PDB or loaded-MVID decoding is claimed.

The [test package](../../tests/PortalNewerSelectionChecks/README.md) contains exact compiled sources, complete original logs, comparison, source bindings and a prepare-only offline recipe. No SDK, binaries or private coordination records are committed. r1 remains an unrun fixture naming-conflict HOLD; r2 changed only the controlled parameter, not the production fragment.

## Limits and tradeoffs

Only the four real method bodies and explicit assignment/cancellation fragments execute inside controlled hosts. Contact, health, UI, valid position delivery and transport are controlled, not real Main/AcceptPosition, server behavior, navigation, InputEvent/modal lifecycle or Godot. Group 2 explicitly supplies contact to both variants rather than pretending a server responded to movement.

The new route through existing Move additionally clears local point-walk feedback, cancels local click-attack intent, repeats task-navigation cancellation and calls CloseNpc. Those calls are counted, not validated against actual UI/task/health integrations. If the older walk already ends at B, a redundant return-to-B move may be queued. Real movement completion and visual interaction remain integration checks.

The latest four methods, command-clear, cancellation and retirement fragments were compared to the tested baseline before applying the single predicate. The source-binding check must be repeated if those dependencies change. These focused checks do not establish full-client, engine, server or CI success.

# NEW exact three-target received-hit chase

Candidate base: `f627009d05aa185a68afa4756f8dd948427ca9ce`, tree `241f23bc1c41d5560021b04c0cffb7d2580793f0` in `balbalbal-tech/xinWuLin`. This is an incremental overlay on the validated single28732 Chase and accepted Density Wander/HP work. The original24-file Chase freeze remains unchanged.

## Independent admission

`CombatDensityChase` / `--mobile-combat-density-chase true` is separately negotiated and defaults to false. Both client and Host require Chase plus Density Wander, retaining their existing Wander, Density, Retaliation and Practice prerequisites. False is omitted from AuthRequest, ResumeRequest and AuthResult. An enabled server rejects an older peer without the new acceptance at saved-map8 selection and before a25→8 portal proposal. No silent capability upgrade or downgrade is allowed.

Only actual source definitions28732,28733,28734 on map8, prototype1183/model4058, are eligible. The selection uses the closed three-definition set with Field excluded. Field Wander's other26 NPCs never gain Chase from this option. With this new option off, the established single28732 Chase remains the eligible domain.

## One execution chain, two ownership locks

All three NPCs use the same already reconstructed actual root/registry/creation lookup, liveStop, same-region navigation, FIFO/command2,215/217 publication and whole-persist701 consumer. There are no three copied combat implementations, fake positions or alternate damage formulas.

The existing actor-keyed pending Retaliation dictionary allows only one outstanding cause per actor across all NPCs. A new NPC-UID-keyed ownership dictionary references that same exact context, allowing only one actor to own a given NPC. Both are manipulated under the Host gate. Capture checks both locks before stopping any route or acquiring ownership. A hit by another actor cannot replace an existing NPC owner. A pending actor cannot claim a second NPC. A retired creation does not permit an older context to stop a replacement root.

On arrival, cancellation, expiry or selection retirement, both indexes release only if they still reference that exact context. Live stop likewise validates the captured UID, creation and actual root, and, outside initial capture, the current NPC-owner context. Wander suspension and stop-clock updates use the captured NPC's own UID; other targets' RNG streams and clocks are untouched.

The existing actor-wide observed CastSequence high water still consumes rejected/cancelled causes. The persisted Retaliations ledger is not split by NPC. Its last CastSequence must remain strictly smaller before execution and again while staging the701 receipt. No cancelled/rejected older cause is backfilled later.

## Actual movement and bounded cancellation

The first actual positive persisted received hit on a live target can capture its real Player attacker. This is NEW received-hit behavior, not recovered AI4 proactive Player search; AI4's corpse/object search is not reinterpreted as aggro.

The existing bounded planner examines at most16 points on a2.5m ring around the actual captured Player position, at most once per six accepted source frames. Every route retains the original navigation, source-region and queue-admission guards. Arrival is still checked against actual server positions at range≤3m. Only after real liveStop clears the FIFO/current command/route and publishes217 may the unchanged original701L2 damage path commit and publish176/85.

The20s monotonic expiry and death, leave/disconnect, lease/runtime/root replacement, map/instance/registry/world mismatch, NPC creation change and route rejection gates remain in force. A current matching live NPC has its real route cleared before capture release. A new creation is never stopped by a stale context. No cross-map pursuit, teleport or enlarged damage range is introduced.

## Verified bounded run, 2026-10-17

The incrementally integrated tree retains Field29 Wander and HP31 shortcut. Host plus all production Networking C# compiled with zero warnings/errors; Godot C# compiled with zero warnings/errors. All processes returned natural exit0.

Actual fresh-save TCP runs (one per selected target):

-28732 hit:87 checks; GS35 first positive root90, targetHP54; actual701L2 receipt8 damage, Hero100→92.
-28733 hit:88 checks; GS35 first positive root90, targetHP54; actual701L2 receipt8 damage, Hero100→92.
-28734 hit:88 checks; GS35 first positive root90, targetHP54; actual701L2 receipt8 damage, Hero100→92.
-Old Chase+DensityWander peer without DensityChase:62 checks; actual map25→8 portal refused before root replacement; stays map25, no NPC owner created.
-Actual PowerShell launcher functions:29 checks; defaults, strict JSON booleans, both prerequisite dependencies, dual-end forwarding, retained Field29/HP31 switches.

Each hit uses actual authentication, character creation, original261 reward, manual level-up, original35/46 learning, portal,47/49 movement, and187 GS35. All three observe one actor/NPC capture pair and real NPC movement; actual215 then217 precedes original701 hurt publication, and FIFO/current command/current route are cleared without retiring the root. The three receipts each use CastSequence1, so their trivial per-save order assertion is not evidence of cross-NPC ordering under contention.

The test-only approach adapter reuses Field's read-only actual source planner to choose among real navigable4m Hero points having at least one of the unchanged16 production2.5m near endpoints. Actual47/49 still moves the Hero. In the resulting28732/28733 runs the raw Hero point was `source_region_crossing`; legitimate near endpoints succeeded.28734's raw Hero point was ready but still used the same2.5m policy. No source-region/occupancy/navigation gate, HP, RNG, position, owner, damage range or ledger was overridden.

Evidence: `integration/validation/density-chase-server-build-first.log`, `density-chase-godot-build-first.log`, `density-chase-tcp-hit-{28732,28733,28734}-first.log`, `density-chase-tcp-capability-28732-first.log`, and `density-chase-launcher-first.log`. Each run has its own fresh persisted save.

Scope limits: no new expiry/leave/death/recreation or multi-actor contention matrix was run for this extension. The previous single-target73/71/69 run belongs to its earlier frozen code and is not counted as extension validation. Default-off and strict parser behaviour were checked, but the old single-target consumer was not rerun. Cancellation and global high-water/ledger branches are retained and source-reviewed; simultaneous competing actors, same-actor hits on another NPC, and cross-NPC delayed ledger cases are not runtime-proven here.

## Integration

This candidate deliberately does not edit Field Wander or HP shortcut work trees. Common client/protocol/bootstrap/launcher leaves must be merged incrementally against their later accepted afterimages; do not overlay an old full file and roll those features back. The only shared gameplay changes are UID-parameterized Chase lookup/diagnostics and exact ownership release in Retaliation. Source pins, per-leaf old/new hashes and the unified incremental patch accompany the candidate.

## Revision 21 parser correction

Static integration review found the older Density parser treated the new child flag as a malformed Density prefix. It now excludes only the exact known DensityChase flag; unknown prefixes still fail closed. The fixture covers the same ordered Density → DensityWander → DensityChase parser chain used by Godot, rather than only testing the new parser in isolation. The full ordered parser checks ran in the bounded TCP fixture and passed; production compilation and actual launcher validation also passed.

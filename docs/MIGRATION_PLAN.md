# Jianxia2 → Godot client and local authoritative server

## Current checkpoint (2026-11-15, through `ec658696`)

- Published ordinary NEW retaliation has a separate [source/AI boundary](ordinary-practice-retaliation/SOURCE-BOUNDARY.md); it is not recovered GS aggro or natural respawning.
- [Published single-encounter lethal training](ordinary-lethal-training/README.md) adds explicit NEW death and one HP0→1, LifeSequence1→2 revival, scoped to a new ordinary character and new save.
- [Published early Gas recovery](ordinary-early-gas/README.md) adds one explicit NEW Gas0→10 credit while skill35 is L1; it does not reset or increase the shared 32-cast limit, change the default Configured mode, or establish original GS recovery mechanics or real gameplay acceptance.
- The existing ordinary NPC/task and recipe-1 crafting flow gains [NEW surplus-loaf disposal](ordinary-loaf-discard/README.md) only after verified task282 completion: explicitly read the current bag, select one uniquely crafted singleton, and confirm permanent removal with no refund or healing. Original task-consumed items remain protected; this does not add an EmptyMove vacancy witness or restore original GS item-use/disposal rules.
- Seven explicit read entry points now refresh the actor projection: [item, early Gas and quest reads](read-authority-sync/README.md) and [retaliation, lethal training and sparring reads](training-read-authority-sync/README.md). This is a source-reviewed synchronization fix, not acceptance of all entry points or real gameplay.
- These entries require the explicit ordinary Business profile; they are not the default Configured gameplay mode.
- Source review, bounded pure checks and type compilation do not establish real Host/Store/network/Godot/native acceptance or original GS death penalties and resurrection locations.
- The Phase 4 acceptance gates are not claimed as passed. The fixed implementation snapshot and historical evidence below are preserved, not reclassified as current end-to-end verification.

## Source of truth

Source repository: `balbalbal-tech/jianxia2`, commit `10997606fbcb870f23762487239e6a5fa9f7db72`. Destination: private `balbalbal-tech/xinWuLin`. The source is not modified.

The checked-out baseline has 146,183 tracked files / 4,818,884,045 bytes and no LFS pointer files. It is an incomplete Unity 2021.3 reconstruction; historical documents also describe a larger original export that is not in this repository. We preserve and test actual implemented behavior, explicitly list source stubs, and implement missing server functionality as new, documented behavior rather than claim original-server parity.

No `worlddb.bin`, `script.bin`, or `text.bin` is present. The user subsequently supplied `balbalbal-tech/gs`; its pinned Linux executable/configuration repository was statically inspected (see REFERENCE_STATIC_AUDIT.md), never executed. Exact original balance, drop tables, quests, economy, persistence schema, and original network compression remain unverified.

## Architecture decision

Implemented architecture: Godot 4.6.3 .NET / C# client and a standalone .NET 8 server, with shared bounded binary codecs and data contracts. This keeps the source language and makes protocol tests usable by both ends. Unity-specific presentation, lifecycle, input, materials, animation and navigation are adapted to Godot rather than hidden behind a pretend Unity runtime. Asset conversion is deterministic and traceable back to source GUID/path/commit.

Only loopback/isolated development servers are launched. No embedded production endpoint is contacted. Secrets, auth configuration, account saves, temporary downloads and runtime logs remain outside published content or ignored. Unknown reference executables are statically inspected first and cannot be run without separate approval.

## Phases and evidence gates

1. Inventory and provenance
   - Pin source and check destination; enumerate files, size, references, missing data, licensing/third-party notices, actual protocol handlers and existing source stubs
   - Produce coverage matrix that separates implemented source behavior, missing source behavior, migrated behavior and tests
   - Gate: full local source, exact commit and documented input gaps
2. Asset and rendering conversion
   - Index Unity GUIDs, sprites/atlas rectangles, transforms, meshes/materials, character skeletons and animation curves
   - Convert source maps and source character visuals to Godot-native assets with reproducible conversion logs and unresolved-reference reports
   - Preserve the original UI artwork and map arrangement; verify real screenshots, camera, depth ordering, collision/navigation and animation
   - Gate: scene/model import without missing references for supported content and visual verification in actual Godot
3. Network and server foundation
   - Port actual framing/endianness/string variants and validate every read/write length
   - Implement a real isolated TCP listener, authenticated sessions, character ownership, create/list/select plus reversible archive/restore, world membership and reconnect
   - Persist authoritative account/character state atomically. Mark newly defined account bootstrap or unsupported legacy contracts explicitly
   - Gate: independently tested fragmented/coalesced/malformed frames, live socket login flow, invalid credentials, ownership rejection and restart persistence
4. World and gameplay
   - Server owns time, movement bounds/rate, combat eligibility/cooldowns/resources/damage, inventory mutations and chat routing
   - Client uses source-derived map/character/skill visuals and consumes server results; unknown original numeric rules are configured and marked as development defaults
   - Existing source placeholder-only features remain clearly identified until implemented and tested. No UI button claims functionality unless its flow works
   - Gate: two-client world/movement/combat/chat tests, reconnect and negative/security tests on our isolated server
5. Regression and delivery
   - Build cleanly; run protocol tests, server integration tests, actual Godot input tests and screenshot/video review
   - Test a fresh checkout/build/run and document commands, prerequisites, coverage and remaining limitations
   - Recheck destination state, publish only verified source/assets with credentials excluded, verify remote commit and any exact-commit CI
   - Gate: evidence-backed delivery. Unfinished scope is reported instead of silently omitted or labelled complete

## Explicit boundaries

- A socket server emitting canned fixture packets is not considered a completed server
- A dispatch array of 708 slots is not evidence of 708 working handlers
- The source's pass-through LZ4 stub does not establish the original desktop-server compression contract
- Original protocol bytes that cannot be inferred are not invented under legacy opcode numbers
- No claims of mobile compatibility, original gameplay balance, production readiness or binary-server compatibility without actual verification

## Phase 4 implementation snapshot (2026-11-15)

The phases above remain acceptance gates, not a claim that all gates have passed. The following published increments now provide concrete implementations and recorded compilation evidence; they do not establish original-server equivalence or completion of the real gameplay acceptance gates.

- Ordinary practice ([8f47afe0](https://github.com/balbalbal-tech/xinWuLin/commit/8f47afe044549630291fa68aa6116ed7e7867037)): explicit NEW basic-only repeat encounters, generation-specific receipts and capped 100 EXP per practice death. The ten locations, first-round admission and subsequent five-second wait are NEW policies, not recovered natural respawning. Skill targeting and resource refill are not granted by this feature. See [scope and evidence](../qa/ordinary-practice-20261115/README.md).
- Headgear ([40ee4224](https://github.com/balbalbal-tech/xinWuLin/commit/40ee42240f825696ecffc76c11fcf3a263ef068a)): finite ordinary-owner equipment authority and a NEW +5 attack input are implemented. Original item metadata is not proof of a restored player-defense formula or damage reduction. See [feature boundaries](new-headgear-focus-20261114/README.md).
- NPC continuation history ([652e0152](https://github.com/balbalbal-tech/xinWuLin/commit/652e0152a0b665444b9b584ae739c7aeb87829a7)) and its explicit HUD selection ([8a21c1a0](https://github.com/balbalbal-tech/xinWuLin/commit/8a21c1a038f60af85cf228e7f88af8a0fb103c82)) provide read-only projections of confirmed task receipts. These displays do not grant task acceptance/completion, establish missing original NPC dispatch, or prove every displayed task is currently playable.
- World-map local waypoint markers ([b1db7904](https://github.com/balbalbal-tech/xinWuLin/commit/b1db7904e1bad5c37fc45e7e756763fcbf69a5f4)) and explicit coordinate-list copying ([bcec64ed](https://github.com/balbalbal-tech/xinWuLin/commit/bcec64edc6fc3a3c9cd2e0895b183359950c17cf)) are local presentation/convenience features. They do not introduce automatic navigation, persistent routes or new travel permission. See [marker limits](qa/world-map-waypoint-markers/README.md) and [copy limits](qa/world-map-waypoint-copy/README.md).

For these increments, compilation and the specific bounded checks recorded by each feature must remain distinct from actual Godot layout/input, real network/save/reconnect behavior and a complete fresh-character playthrough. Those broader checks were not performed by this snapshot update. Historical test results elsewhere are not reclassified as fresh acceptance evidence, and unfinished original-source or world-admission dependencies remain separate work.

## Recovery checkpoint (2026-11-16, through `5c2e4171`)

- Published additions include [original-record NPC names](task-journal-source-contacts/README.md), [read-only bag-space snapshots](qa/bag-readonly-space-summary/README.md), stale press-intent cleanup, and [explicit NEW training-HUD pause controls](qa/2026-11-16-training-hud-pause.md). These are client behavior and presentation changes, not restored GS AI or new task, inventory or combat authority; pause still requires server confirmation.
- Earlier feature records describe the 01:09:58 UTC type compilation on 2026-11-16. A later check begun at 05:44:07 UTC compiled an explicitly enumerated Client source collection with ten frozen candidate overlays against official Godot API types using direct `csc`, without source generators or substitute facades. It is a combined-candidate type check, not an exact-main build. These checks do not establish exhaustive MSBuild project-glob coverage (including source under assets), generated Godot glue, resource packaging or a full project build/run. They are recorded results, not a new build performed for this document update.
- No native layout/input, original GS, real Host/Store/network/save acceptance is added by this checkpoint. Unpublished candidates are not counted among the published feature additions listed above; the earlier snapshot and Phase 4 acceptance gates remain unchanged.


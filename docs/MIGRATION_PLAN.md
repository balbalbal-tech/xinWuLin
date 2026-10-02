# Jianxia2 → Godot client and local authoritative server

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

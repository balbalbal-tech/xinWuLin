# Original passive NPC body and props — 2026-10-29

The source-derived NPC presentation now supports a previously supported body with typed original static weapon props. It does not add a map, spawn or prototype allowlist. Unknown or unsupported positive prop IDs do not silently admit a bare body. Existing two-argument `SetSourceProps` remains unchanged; the explicitly named NPC method preserves imported root scale while resetting only root position/rotation. Original internal transforms and clips are retained, and NPC ownership grants idle only, not Monster combat roles.

## Actual verification

- Combined Client full compile: 0 warnings/errors, 115.136 seconds. Client SHA256 `336bd48998d33a0fa3cff0369d7fc971b509c51f73c1ea9c6711d4465945695c`; Shared `021efd577c92036fc5077ffb1e3d43c136d183a4fc8d6030187ada511c3086e5`.
- Policy component: 129 checks, including missing/unsupported original positive prop exports refusing NPC admission.
- Headless native: **48 ordered checks passed in 5.666 seconds**, build/engine exit 0. Actual loaded assembly metadata matched pinned copied DLLs; source and copy hashes matched before/after; no warning/error output; all owned process groups terminated and both locks released.
- Real retained rows: map93 完颜阿骨打 (prototype1667/model1536/right4410) and 完颜娄室 (1691/4177/left3083/right3082). A real zero-prop NPC1159/npc10100 is the control. These are test representatives, not admission lists.
- Actual source closure, original prop root scale/internal transforms versus independent source instances, exact hand socket, native idle, passive/Monster ownership separation and attack denial passed. Fresh owners were invalidated by prop reparenting, inner transform changes or stale epoch; restoring the mutation did not revive the retired owner.

This is actual Actor/source-owner evidence, not a full-map, navigation, Host, dialogue, GPU screenshot or Windows test. It does not claim that every possible prop hierarchy is supported. Current source socket capability requires the verified original direct-parent-joint structure; unsupported structures remain explicit capability failures.

The earlier wolf constant-track correction remains in the combined product. Its prior a551 original-source pose parity evidence is separate; the NPC48 run does not repeat or replace it.

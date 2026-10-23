# Source knockback pre-probe: isolated prefix, not a movement implementation

This adds a pure supplied-input adapter for the mode0 prefix of original helper5bc02c through its terrain-result branch. No existing caller, skill allowlist, world position, occupancy, queue, counter, save, network message or default mode changes. GS52/56 remain unenabled. A supplied input is not proof of live actor authority. Z9 is not interpreted as meters or milliseconds.

## Exact scope

- Mode0 suppression uses A[a8]&2 or flags1448&400000 before step/region/probe; its source return1 does not mean movement occurred.
- Nonpositive step and negative region produce original early return0. Positive step caps at31.
- Direction is the signed low byte of the original operand. State5/9 proposes the opposite facing byte before querying terrain. This proposal remains on blocked/unknown terrain. Movement uses the original direction, not the facing proposal.
- The actual existing SourceDirectionMath64 literal component tables and Recovered_MovementProbe are used. The original native accessor returns-1 outside0..63; this adapter explicitly reports Unsupported for those directions rather than silently wrapping or claiming full-byte support. The already-provable earlier facing proposal is preserved.
- Actual probe0/4 permits only continuation to the UNIMPLEMENTED commit tail. Static shape can also yield4; neither result is an identity-based ignore-self permission. Other source codes return0, while unknown/invalid supplied data remains Unsupported, never a fabricated original rejection.
- flags138&400 and flags1448&400 are not pre-probe suppression gates. Their later effects are not performed.
- Query normalization uses >=32768; later native position commit uses strictly>32768. Probe.Target is diagnostic query coordinates, not committed position. Large steps clamp before delta calculation; invalid offsets such as65536 are rejected instead of normalized into invented positions.

Every result reports CommitExecuted=false and PostHelperStateKnown=false. ContinueToUnimplementedCommit has no SourceReturn success value. Region transfer/rollback, actual occupancy ownership and mutation, positive attributeB9 state removal, trigger scripts and synchronization are unexecuted. The ordinary action1 FiniteWalkStep planner is NOT used, since its authority, direction, obstacle, stop and tail semantics differ.

## Tests and source proof

The new console test references the real WalkStep project and its real MovementProbe dependencies. A synthetic stable terrain implements the production read-only interface; it is not a fake probe-result implementation or a live world. Coverage includes all signed low-byte directions, source ordering, checked extreme integers, step cap, negative offsets/deltas, exact32768, invalid65536, static-shape matrix, occupancy precedence, missing/unknown neighbor, source255, unknown overlays, source4 and non0/4 facing preservation. No native code, server, listener or game is run.

SOURCE_KNOCKBACK_PREPROBE_PROOF.json records exact main source blobs, original ELF range hashes and independent equality of both64-element direction tables. Only hashes/addresses/derived semantics are included, not original binary slices. SOURCE_KNOCKBACK_PREPROBE_VALIDATION.json records the actual build/run and its bounded source snapshot; this is not a whole-current-main game test.

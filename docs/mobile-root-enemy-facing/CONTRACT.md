# Single28732 committed facing feedback (NEW)

Base: sealed163 Root medicine; original13 skills, ordinary attacks, life, chase, inventory and receipts stay unchanged. No native701 timing/AI recovery is claimed.

## Exact gap and source
`BusinessServer.MobileRootEnemyCombat.cs` takes the current owner metric after the actual accepted Core step, checks currentNPC/target identities and3m, and actually Stops the chase FIFO before a counter. It previously sent only2966/176/85. Both public messages have no positions/direction. `FiniteOrdinaryChase.StopOrdinaryChase` deliberately preserves facing; a target walking behind an idleNPC does not force a route.

Original mobile63 is GUID+floatVec3 direction (`MobileObjectFaceCodec`). The original `LocatableController.FaceRealTransform` assigns DirectionReal; current registry `ApplyObjectFace` persists the XZ direction and PathHeadingDegrees, consumed by ordinary projection every frame. The next real215/217 can replace this projection; refresh/new82 creates or resets its presentation fields. Original `UnitController.FaceToTarget` subtracts actual transforms and calls SetDirection, but supplies no proven zero guard. Original command9 immediate-facing mathematics exists in a walkDemo-only Core adapter; it is not native701 and is not opened by this batch.

## NEW minimal feedback
Only after the existing counter wholecommit and health apply succeed, use the same Gate's stoppedNPC position and current owner metric position. For finite XZ distance>=0.00001, normalize the two-point difference to original63 floatXYZ, then enqueue63→2966→176→85 in one existing visible ordered batch. This is committed visual feedback, not attack admission, a cast direction, a pre-hit windup, Core heading mutation or an additional source RNG sample. No native64 direction quantization is asserted. For zero or smaller vectors, NEW policy omits63 and retains projected heading; original codec's zero semantics stay unchanged.

Only existing enemy-cap recipients with current same-instance/current-known NPC and target receive the batch. The original source/target held scope, generation, creation and current writer tickets/FIFO ordering are retained.63 itself has no epoch: do not claim it identifies a delayed old packet arriving after a new sameGUID82. Existing ordered creation/publication boundaries are required. Client Root63 checks exact enabled map8/28732/1183/4058 live current identity; late dead/unknown updates are ignored. New movement/stop replaces heading; death/refresh/retirement follows original lifecycle.

## Bounds
No Core/Store/recipe/profile changes;40s/32attempts/1000ms and the one-owner engagement are unchanged. No new capability or opcode, no29-NPC expansion, no autonomous retargeting. Added server63 outbound permission exists only for the negotiated Root enemy domain.

## Actual finite validation

Host first naturally built0/ran0 with76 total checks, already including4 sameGate checks and3 private vector/schema checks. The original medicine163 shape2projects/85inputs/538 result was reused only after exact original input/project/external/log checks; there was no164 pure run.

Two real TCP recipients entered the current map8. Real47 finite normalized same-region navigation placed the owner behind28732 within the existing source35 range. At most two accepted35 roots/Gas2/MP0 were allowed; the live log records the natural result. Exactly one existing701 counter committed, then explicit Leave retired the engagement. Both wire streams showed63→2966→176→85 and matching current two-point direction. Four sameGate checks preserved the original private owner/observer domains and actual stopped emptyFIFO. The observer's heading remained through subsequent idle projections while server Core position/heading did not change. No second counter was committed after departure. Actual counter damage=8, elapsed=1058ms.

This is NEW committed feedback, not native701 facing/windup, a Core turn, a new source clock, or a new ledger event. Zero/tiny direction and exact63float schema are private checks. New path/stop/death/refresh behavior belongs to the original consumer/actor tests. No death/medicine/cold/old13 matrix was run. Logs, natural exits, immutable inputs and the explicit cross-release shape reuse receipt are in HOST_VALIDATION_RECEIPT.json.

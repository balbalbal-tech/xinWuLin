# Next source missile retirement slice: implementation plan

Status: this is the original source review/design plan. P2 has subsequently been implemented and passed135 focused combination checks, documented separately in missile-retirement-dispatch.md; the remaining owner/physical-release blockers below are unchanged. The preceding expiry-dispatch candidate has now passed its first bounded component validation; see missile-expiry-dispatch.md.

## P1: completed focused expiry validation

Validated component files are `components/MissileCreationSlice/MissileExpiryDispatch.cs` and `tests/MissileExpiryDispatch`. Any later run remains allowed only when the original2.25GiB startup preflight and exclusive runtime lock permit it. Keep the current120s/1024MiB/768MiB and disk/output guards; do not use available working-tree space as permission to lower them. The first run compiled two source components and rechecked existing retained assembly byte pins, not original GS execution or a Host closure.

## P2: implement e275c4 without pretending it frees a missile

The full214-byte body is retained at `docs/reverse/gs-ai/phase2/payload/evidence/e275c4.asm`; fixed SHA256 `0d472892a10b732486c8d56bc48595d755d15546764d7fd742f3877963a5c298` is recorded by `docs/feature-gaps/missile-retirement-phase-20261108/SOURCE_PINS.json`. No new ELF read is needed.

Proposed source component behavior:

- Interpret force using its low byte. Values256/-256 therefore take the nonforced path, while257/-1 take the forced path; testing a full int against zero is wrong.
- Forced path captures missile slot2C, then reads signed world3C, chooses that world's message owner and calls6d85f4(command0xFA1,slot,0,0). It does not write phase3, read byte38, inspect selector48 or dispatch a child.
- Nonforced path uses argument when nonzero, otherwise signed byte38; write phase8C=3 before querying live skill30 virtual18(selector48,argument). Positive result re-reads skill30 and calls the actual existing successor component with stage2. The selector call can mutate the skill; do not cache it across that call.
- A normally returned successor attempt does not prove emission, damage or release. Throwing dependency calls do not undo the earlier phase write and do not synthesize later calls.

Proposed focused tests: low-byte force matrix, signed argument fallback, forced read ordering and exact world/message fields, selector negative/zero/positive, live skill replacement inside selector, stage2 offset0x1B8 reached through actual successor code, rejected successor admission, and exceptions preserving already-written phase. These are planned, not passed.

## P3: bind a real finite world queue and lifecycle owner

`MissileWorldMessageSlice` already owns a real managed intrusive queue; `TryAppend` is capacity-bounded NEW behavior, not native malloc semantics. An adapter must select the exact world queue rather than use one global queue, record capacity failure explicitly, and must not claim the native request happened when append was rejected. Queue consumption and release remain distinct events.

The existing `MissileCreationSlice.ReleaseOwned` explicitly rejects template20==1 or any nonzero skill pointer30 as `AssociationCleanupUnsupported`. New expiry skills necessarily need a skill observation; there is currently no proven general association-cleanup bridge. Do not clear pointer30, substitute a null skill, force template20 to zero, or treat rejection as success to get a passing integration test. The missing steps are actual NPC/skill association cleanup, exact current world/slot/creation binding and physical release ordering. These need separate source/owner work before admitting a full combat effect.

The existing §221 association audit also separates two producers:6b5190 writes the raw selector0-keyed owner+2E0 container via4f5058, while6b5524 maps the key through5d739c and only a positive result enters owner+310. The4f5058 wrapper has no deduplication check. Preserve these as separate contracts; do not use one idempotent HashSet or infer reciprocal deletion from insertion. The excluded `npc-linked-tree-release-20261108` draft has not been used as evidence or an implementation dependency. Exact source references and limits are in `docs/feature-gaps/missile-owner-association-boundary-20261109/README.md`.

## P4: one actual player/monster skill

Choose one candidate only after actual template50 and selectors47/48 are known at its admitted level. Prove the expiry/child branches excluded, or bind their real owners. Then test the actual current combat owner, interruption/death/map retirement, accepted damage and physical release as separate outcomes. Existing BasicAttack/Daxumi timings and source-stationary scope stay unchanged until this admission is demonstrated.

The directional-windup/Godot resource target remains frozen. Neither this plan nor future small source-component tests substitute for its failed integrated scene validation.

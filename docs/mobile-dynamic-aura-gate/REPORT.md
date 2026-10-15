# Dynamic self aura13 movement admission

2026-10-15. Follow-on to the local path-start gate. Two production files only; no server producer, wire-layout change, combat/buff execution or UI work.

## Source closure

Fixed mobile source: jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8. Source identities rehashed in ORIGINAL_PINS.json.

GameSessionHandler.cs4441/4443 register84 and86. Lines978–1004 resolve the received GUID's object, then call ObjectProperty.LoadUpdateValue32FromPacket / LoadUpdateOneValue32FromPacket respectively. ObjectProperty.cs169–198 writes raw I32 slots: masked84 broadcasts each changed property index, single86 writes with no broadcast. Unit.IsOutOfMove (961–964) calls HasOneOfFlag(13,117512160), and ObjectProperty245–248 reads the current stored value each time. Therefore a creation-only gate becomes stale after either update. In particular,86 has no notification but still must change subsequent input permission.

UnitController206–212 subscribes to13 for RestAbnormalState; Unit567 onward uses that to update abnormal-state effects. This patch preserves generic property notification semantics only. It does not implement those visual effects, buff execution, icon refresh or PK UI refresh.

## Data and profile boundaries

Hero creation has38 I32 and80 I64 slots. Previously only TwoPlayer profiles retained mutable32 overlay; ownerHP fixture retains64-only. Now Godot movement profiles also initialize a fresh MobileAttributeState from the admitted82 arrays. The immutable creation arrays remain untouched.

- TwoPlayer: existing self84/86 speed slots9/10 plus raw aura13; existing self85/87 health3/4 unchanged.
- Other Godot one/repeated movement profiles: newly allow only self84/86 slot13. They do not gain self speed/turn9/10 or health85/87. Calls use explicit auraOnly validation, not an inference from overlay presence.
- ownerHP fixture: unchanged64-only storage and original health domain. Its constructor cannot enable movement;86 aura remains rejected.
- Headless nonpresentation paths: unchanged creation-only movement gate and no new aura wire support. They have no Godot presentation identity/overlay, and are not silently assigned one.
- Raw13 accepts all32 bits, including high/sign bit. Only the established117512160 mask influences local permission. No float interpretation, PC flag mapping or unknown-bit execution.

The input gate reads the current active32 overlay when present, otherwise the current82 creation value; death still uses explicit82 IsDead, never HP==0. Both repeated and one-path checks happen before TryWalk/prediction and writer enqueue. Stop49 remains available. This change neither stops an already active prediction on new aura nor invents a terminal acknowledgment/correction; it recovers the requested local input permission, not the full Unit.UpdateTurnAndMove/abnormal-action lifecycle.

## Ownership and retirement

Existing facade/connection/map/creation guards cover new updates.43 retires the dynamic overlay immediately;44 also retires/reset through map scope. Queued84/86 during AwaitingLoad/Loading are fully decoded then ignored, never seeds for a later82. Before creation, malformed packets and unsupported ownership/slot domains remain rejected. New82 initializes an independent overlay; old roots cannot block a new alive/unrooted creation.84 keeps its existing atomic-commit then notification policy and guards against callback-triggered retirement before republishing.86 stays silent.

All HeroAttributes/OwnerHpFixture usages in the current client were reviewed. No external non-null test grants HP/velocity update capability. Snapshot reads the same82 health initial values in newly overlaid profiles; OwnerHpFixture stays false. Packet feature/slot guards still own capability admission.

## Verification and integration

Production facade/dependencies compiled with zero warnings/errors;81 assertions passed. Coverage includes the prior39 start-gate assertions plus actual84/86 wire decode, initial-root解除 and new-root refusal, silent high-bit86, notification count, no speed/HP widening in aura-only profiles, truncated/trailing input rejection without mutation,43/44 and pre82 behavior, new creation replacement, TwoPlayer retained speed, callback-disconnect nonresurrection, and ownerHP original87 behavior.

The first test run exposed a fixture-only nullable byte[] to ReadOnlyMemory? conversion which supplied an empty mask to a single86 serializer; the production codec correctly rejected it. The helper now omits the mask parameter for singles; the corrected full run passed. No production change was required for that fixture error.

Tests use production HandleWorld, overlay and input code with a held writer task, not a live server or visual engine run. Full Godot integration remains the coordinated writer's responsibility. Source controller sends no new producer in this patch, so supplied84/86 tests prove receive/application support rather than a live status-affliction feature.

Preimages were read back from official main: Client blob0454e73cc0010a987dde01194a9159d03428f8e8 (published localmove postimage), AttributeState blob2f341565fdfdec5b7ee0c8b66c7aeccd53b1ba1d. PREIMAGES/PUBLISH_FILES carry exact SHA256 guards. Apply serially after localmove and preserve unrelated later commits.

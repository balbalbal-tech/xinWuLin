# Detached table5 common-loop prefix

Base: `ab0702dc524f4a69440417612f34db5369c86f30` (registry ownership module). The original GS ELF is read statically only, SHA-256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Function ranges, vtable bytes and every implemented write PC are pinned in `SOURCE_PINS.json`.

## Executed step

The new opt-in `DispatchWithCommonPrefixAt58B392` follows the existing owned registry3 / borrowed EF8 schedule. At the source virtual call `58b41b`, table5's stored address point `1c25ad0` plus virtual `10` resolves `e09052`. The symbol start remains `1c25ac0`, not a stored vptr. The old `DispatchScheduleAt58B392` keeps its previous unsupported boundary.

Only a NEW detached owner stores observed fields. Unknown stays unknown. An observed owner-virtual-10 result is required: `e0907c` calls the **owner's** virtual, not the AI virtual again. The original KNpc table (`1c22560` symbol, `1c22570` address point) resolves it to `5d74e8`, which returns1. The detached owner does not establish that it is a live KNpc and therefore does not silently substitute1.

Implemented native branches:

- Owner virtual result0 returns1 before reading any owner scalars.
- Signed `NPC+f64 > 0` reads the common-loop global frame and global config `+126f94`. The timeout compares signed, wrapping int32 `(frame-f64) > config*18`. This differs from the enclosing unsigned strict-greater scheduling predicate. Nonpositive f64 never reads those globals.
- Timeout first calls existing baseline restoration `58b2a4`, including the old-current virtual30 no-op. Then the exact source order is f64=0, efc=0, f00=0, f24=1, f5c=0. It returns1. Even a null baseline is valid; the receipt retains the original callback `this` rather than the newly assigned current pointer.
- Without expiry, a nonzero efc reaches actual held member `AI+a0`: token `c1`, adjustor0, virtual offset `c0`, entry `e0b0fa`. Its body is still unsupported.
- With zero efc and positive signed f08, this class's constructor-null member90 skips object-pool lookup and clears f08 then f04, then returns1.
- With zero efc and nonpositive f08, constructor-null members60/70 skip their calls. Held member50 token79, adjustor0 resolves virtual78 to `e0a656`. Execution stops before this search body because original current region/pool/relation producers are not wired.

Member resolution reads copied known scalar bytes from the registry allocation and checks the published class descriptor. No caller-provided callback or token is accepted. Offsets `a0` and `50` are strategy-object fields, while efc/f64/etc are NPC fields. Shared strategy state is not populated with per-NPC target state.

## Unknown observations and NEW guards

Each unknown read stops at its source PC without reaching a later write or successful stamp. A callback that has already returned can have performed real **detached projection** writes before the second schedule frame observation is found unknown. In that case the NEW checked continuation holds the return receipt and blocks callback replay, interval/owner/strategy mutation. `ResumeCommonPrefixStampAt58B427` resumes only the original second-frame store. An unknown resumed read keeps the continuation; a completed continuation cannot be reused. NEW disposal may explicitly discard the detached projection. This continuation mechanism is recovery safety infrastructure, not an original game feature.

The projected registry can be released after a callback has returned; resuming its already completed return only stamps and never dereferences the old strategy. Before any new callback, existing released/foreign registry guards still apply.

## Scope and next boundary

No live server/client entry is changed. No held `Recovered_NpcFreshConstruction`, root write capability, world scan, region/pool lookup, actor registration or native pointer is supplied. No command3, target capture, movement, attack or success feedback is executed. Existing target body `e0b0fa` and proactive search body `e0a656` remain explicit unsupported boundaries. A pure search decision elsewhere cannot substitute for their original producers. This batch does not add or reclassify test-map NPCs.

## Validation

The first build and first fixture run completed on 2026-10-17 UTC in the isolated compile-input tree. Build exited naturally0 with 0 warnings / 0 errors. The fixture exited naturally0 with **19 checks**. No source or test repair was required. These checks cover the new gate, signed timer wrap/equality, ordered timeout and object clears, actual held member token/adjustor resolution, preserved callback identity after null-baseline restore, and single-use post-return continuation. They also verify the old schedule API retains its explicit 58b41b boundary.

Exact inputs are the five candidate code/project files plus six unchanged source/project dependencies, recorded in the external validation receipt. Logs are `active-ai-common-prefix/validation/build-first.log` and `run-first.log`; both natural exit files contain0. This is a small detached fixture, not live NPC/tick, scene, multiplayer, whole-server, client or command3 validation. Ownership54 was not rerun and is not counted here. All candidate code/project bytes remained unchanged after the first build; this final scope update is documentation only.

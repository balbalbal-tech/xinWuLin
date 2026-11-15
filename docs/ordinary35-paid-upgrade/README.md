# Ordinary GS35 L1 → L2: finite NEW teaching

Finite implementation and verification scope; not a claim of reachable level-15 gameplay.

## Scope

The same fresh ordinary character must have completed both existing free lessons, then manually confirm a single GS35 upgrade at the martial teacher. Required player level: 15. Consume exactly 1500 experience and 750 cash. No resource grants, repeated upgrade, GS36 upgrade, Mobile ownership, default enablement change or new target-selection authority.

The source teacher/helper supplies level 15 and the current-L1 costs. Original `Calfroskill` returns success for an already learned skill: skill34 is not an original repeated L1→L2 prerequisite. NEW differences are this local teacher route instead of original Route4 entry, the two-lesson ordering, and the finite one-upgrade scope. Original child dispatch uses its supplied dispatch-time level; this ordinary contract explicitly freezes the admitted level for root/child replay. Existing L1 casts remain L1 and GS36 remains L1.

The current finite ordinary reward sources are insufficient even to reach level 11. Level 15 and this upgrade are foundations, not currently reachable gameplay. This change supplies no XP source and does not unlock GS39/42.

## Persistence boundaries

The receipt captures the exact pre-upgrade player, NPC actor and combat owner, command and three revisions, contact fence, cast cut and cash/XP before/after. It does not rewrite the earlier lessons or casts. A detached whole-state candidate is validated and sent through the existing fenced ordinary-lesson writer. Same request/intent replay must not debit twice.

The activated NPC cash producer history is anchored to the upgrade receipt. Post-upgrade ordinary task cash checkpoints bind original task receipts and actual actor/player revisions. Authenticated NPC and task changes merge on the same actor revision clock; unexplained before/after balance differences and repeated mutation revisions are rejected. Non-cash gaps do not become invented cash events. This is not a universal wallet ledger.

Supported domain is finite ordinary tasks plus existing NPC learning payments/refunds. Explicit Wanted assignment/turn-in/lifecycle profiles are excluded; each existing import validator rejects only an already upgraded owner before publishing its detached proposal. Existing non-upgraded Wanted flows are unchanged. The isolated combat skill QA preparation already requires level 1, sect 0, zero XP and an empty bag, incompatible with this paid level-15 owner.

## Verification so far

- Real Shared 282-source compile passed, with one pre-existing informational diagnostic and no warnings/errors. No artifact loaded.
- Initial real Online type compile found one namespace/member-name collision, now corrected with a fully qualified type. That failed run is not a pass. Corrected real Online 941-source compile passed with zero warnings/errors and one pre-existing informational diagnostic. Real Client 1650-source compile also passed with zero warnings/errors and twelve pre-existing informational diagnostics. Its combined input includes independent NPC continuation-HUD and map-coordinate-copy candidates; neither is included in this change.
- Fifteen checks using the actual ingress envelopes, event receipt helper and Shared DTO passed: open/commit projections, L2 with historical L1 events, monotone receipt projection, common keyboard/mouse ownership predicates, rejected future marker, mismatched level, GS36 L2 and stale state. This does not execute UI input or authenticate a server.
- Eleven checks execute the actual production ordered-cash helper: task/NPC interleaving, payment/refund positions, non-cash gaps, unknown balance changes, duplicate/future/skipped revisions and negative cash. Producer authentication, full transaction save/restore and cross-feature gameplay were not run.

Native client layout/keyboard, real server transactions, native Lua and end-to-end fresh-character learning/save/reload are not verified. No Host, Store, game or engine application was executed.

## Exact runs (2026-11-15 UTC)

Shared: 02:10:14.565, 9.048 seconds, input manifest `98ac099a`, DLL `e960ba7b`. Corrected Online: 02:21:30.099, 31.958 seconds, manifest `d13aa2bd`, DLL `cfdda337`. Final combined Client: 02:26:04.178, 57.676 seconds, manifest `5b67ffd9`, DLL `c4a1cab9`. All compiler processes terminated with unchanged inputs; generated applications were not executed.

Final projection check: 02:25:36.593, 1.383 seconds, manifest `58775ba1`, 15 assertions. Ordered-cash check: 02:20:13.894, 0.981 seconds, manifest `6ee51c88`, 11 assertions. Both compiled and ran successfully with no diagnostics and unchanged inputs. Earlier 14-assertion projection results are superseded for the changed envelope.

The two small check programs are separate executables, not one combined entry point. Projection checks compile the production `OrdinaryCombatEnvelope`, `ActiveSkillEnvelope` and `ActiveSkillEventReceipts` with the real Shared DTO assembly. `ProjectionBoundary` supplies only the exact `AdventureEnvelope.Object` slice and actual visual-contract constants, not a game/service implementation. Cash checks compile the production `Ordinary35CashOrder` directly. Standard System/collections/IO/Linq imports are needed. These value checks do not instantiate business services.

# Quest283 whole-store transaction: internal infrastructure

Status: isolated candidate; no BusinessServer registration,283 opcode, client view, actual玄慈 contact,10007 or warp is enabled. The acceptance and finish methods are called only by tests until those live authority dependencies are completed. The earlier prerequisite-only slice remains documented in README.

## Durable domain and original obligations

`StoredAdventurePlayer.Quest283` is optional. Its absence keeps old task-domain validation and all v2 progression meanings. The new domain requires an actual ordinary male261–282 chain validated by the existing global validators. Accept283 atomically occupies one active slot, leaves EXP and faction unchanged, sets3359=21, and stores exactly one `MainTask_SL_B` statistic increment (source969). Finish clears that slot and its three auxiliaries, sets3017 bit8, applies bounded requested500EXP (source251), then stagesSect1/Route0 (source783). It changes neither HP nor inventory, cash, skills, level or earned potential.

Profile version3 records the actual0–11 completed growth prefix. Zero history remains null; no empty growth object, free upgrades or fabricated receipts are installed. Legacy version2 retains9–11 receipts and its existing profile method and default identity. The new pure faction staging does not increment revisions. The transaction alone advances actor/player once and binds its completion and v3 adoption to those same expected/final revisions.

The source level disjunction is `(rebirth*100+level >=10) OR completed282`. This candidate supports only the narrower completed282 ordinary subdomain. A source-qualified level10 without282 is not backfilled. The original completion condition is empty; no level10 recheck is introduced at finish. Source500EXP remains accumulation, not automatic upgrade.

## Commit and live authority contract

`Quest283Transaction` receives the real BusinessStore and trusted callbacks. The future host must own the same synchronous serialization gate across the call. `authorize` checks live authenticated selected ownership and current movement/combat/interaction state; `contact` checks the actual authoritative NPC required by the action. `otherSaved` covers every other service and explicitly excludes this transaction's own store hold. None of these callbacks may mutate canonical state.

A preparation is not authorization. Accept consumes the prerequisite object's exact full-state fingerprint. Each operation clones once, stages the full transition, globally validates and checks capacity, preallocates success, rechecks authority/contact/saved/preimage, and uses `WritePreparedWholeTransition` for one durable replacement. Publication retains the live OnlineState/player/actor/inventory/economy identities and explicitly updates tasks,EXP,Sect,progression,283receipt and revisions.

The reentry guard precedes every authority/contact/clock callback. Same-request exact replays return without any effect; request/action/generation/revision conflicts reject. Replays still require current owner authentication. Contact is unnecessary for a replay because no new quest action occurs.

Definite pre-replace failures preserve before and release only the transaction's hold, permitting retry. Once replacement was attempted, any uncertain/unpublished result latches recovery-required regardless of exception type. The failed service rejects later operations and the store refuses checkpoint writes. Cold reload sees the complete durable after and exact request replay does not repeat rewards. Existing raw store memory retained before publication is diagnostic only; a future host must add an explicit283 fault gate covering all gameplay reads and writes. Existing store write protection and a `Saved=false` view do not by themselves prove that all current BusinessServer read paths are blocked. This all-host read gate is not implemented or tested in this unregistered slice. It is implemented in a separate HostUnpublishedRecovery candidate whose reviewed v2 complete TCP suite passes 188 checks. Both v2 patches now passed together in one combined server tree, alongside this 564-check atomic suite. The transaction is still unregistered.

## History and scope limits

The two receipts bind their full fields by unkeyed SHA256, link finish to acceptance and bind existing282 consumption plus real growth prefixes. They detect local inconsistencies, missing rewards and changed receipt links; they are not native GS signatures and do not defend against rewriting an entirely self-consistent local file.

Current EXP is derived from the acceptance balance plus the explicit finish reward and subsequent actual rabbit-death/manual-upgrade events. This admits legitimate growth instead of permanently freezing the balance. Another EXP source must add a real event adapter before it is admitted; silently accepting arbitrary new EXP is not supported. The283 domain currently excludes combat/active-skill ownership, a disclosed NEW narrower compatibility limit.

Completed growth prefixes must finish before the relevant quest timestamp/revisions; later growth must start at or after its quest event. Existing282 completion has no timestamp, so only its revision ordering is proven. No original GS clock monotonicity guarantee is inferred.

## Tests and disclosure

`tests/Quest283Atomic` consumes exact private fresh TCP earned checkpoints from the prerequisite suite; it verifies their digest before opening BusinessStore. L1,L9,L10 inputs carry actual282 consumption and real0/8/9 growth receipts. The isolated transaction tests explicitly inject trusted owner/contact callbacks. Those callbacks do not stand in for a live玄慈 implementation and their success must never be described as283 gameplay being available.

The final focused suite passes 564 checks covering warm/cold exact replay, one revision per operation, all live publication fields, no other rewards, original v2 cold read, pre/post-replace failure recovery, contact/owner loss around replacement, reentry from authority/contact/clock, pending timer refusal, current-EXP tampering even with raised revisions and real OrdinaryGrowthService/pinned modernLua purchases/timers between/after283. EXP-cap cases separately disclose test-only balance arrangements. They do not run originalGS or Lua4.

The first build failed solely because an unused test contact hook was diagnosed under warnings-as-errors. A real contact-callback reentry negative case now consumes that hook. The complete build and suite then passed together; production warning strictness remains unchanged. Raw build failure, final zero-warning/error build, test log, and sanitized result are retained in `atomic-verification/`. No credentials or account/save fixture bytes are included.

## Reviewed v2 canonical identity correction

A full-state hash proves values, not canonical object identity. Independent review found that a trusted internal test hook could replace a player with a value-equal clone, letting the former implementation persist a new snapshot and publish into the now-detached old player. The exact frozen v1 implementation actually returned success while the canonical player retained its old revision, the detached player and canonical actor changed, and cold-required remained false. This counterexample is retained and the v1 payload was never published. Ordinary clients cannot invoke these hooks.

The transaction now captures OnlineState, Gameplay, the relevant ownership/player/actor dictionaries, the exact held player/actor, and the child objects it promises to preserve. Each whole-store Fence checks ReferenceEquals before and after trusted callbacks. Before replacement, an identity mismatch denies the operation without changing durable bytes; a fresh synchronous call binds the current canonical graph. After replacement, mismatch retains unpublished/cold-required, never publishes into detached objects, and never clears the store write barrier. Cold reload recovers the complete durable after and replays exactly once.

The 72 new cases cross accept/finish, pre/post replacement, and 18 identity targets, including root state, gameplay, dictionaries, player, actor, inventory, inventory items, economy, skills, travel, growth/history list, tasks, and ownership records. Every replacement explicitly asserts equal full-state values before testing the fence. The aggregate unpublished callback is also evaluated only after entering the reentry guard, with an explicit recursive negative check. Normal positive behavior and all earlier tests rerun together.

The final builds and both complete suites use the exact combined source index in atomic-verification/SOURCE_INPUTS.json. This proves compiled composition and the bounded tests; it does not prove actual283 NPC contact, wire registration, enabled-path gameplay, Godot UI, or originalGS execution. The original v1 build warning and 131-check history are superseded by the final combined result, not presented as v2 evidence. ATOMIC_FROZEN_V1_FROM_V2.patch is solely an isolated negative-control reconstruction; never apply it to a serving host.

# Exit, disconnect and map-transfer ordering review

Read-only, 2026-10-15. Fixed current main00189128097a3e2aba52569b9e09268f82665692. No implementation edits, SDK execution or new runtime-pass claim.

## Result

No reliable small defect was established in an already-enabled exit/transfer path. Do not repeat ingress/fatal-world work or add another broad disconnect suite. The remaining source-fidelity gap is the explicitly deferred native transfer business sequence, not proof that the current bounded network-only transfer violates its declared contract.

## Current committed implementation

BusinessServer.cs, MobilePortalTravel.cs, MobileTwoPlayers.cs and MobilePlayerBinding.cs were fetched at the fixed commit through the GitHub connector. The inspected Bootstrap and MobileBootstrapClient hashes are recorded in PINS.json; the later active-aura change is outside this historical snapshot.

- Normal CharacterLeave/Logout call Unselect before success Result. EOF uses the same Unselect from Run finally. RetireMobileSelection publishes departure to exact known other-recipient scopes, retires typed membership/receiver ownership and connection lease/runtime, removes sample membership and clears the departing MobileWorld. Explicit self exclusion is already present; owner83 is not invented.
- Normal release and portal are separate paths. Portal prepares target and validates the exact old owner before replacement. After replacement it revokes old publication authority, detaches old membership and connection scope, commits the bounded same-Player/NPC transfer, establishes the target scope and completes publication. Other observers' deferred83 is then published; owner43/44 follow under fresh publication authority. No cross-connection delivery-order guarantee is inferred from this execution order.
- Original43 clears world/movement state; original44 clears ordinary scene objects while Hero identity has separate lifetime. The current client43 stops and retires old movement and awaits44;44 clears the old presentation scope before new42/82. Its managed presentation lifetime differs intentionally from the original persistent Hero object. Authoritative82 reloads the supported fields. Existing source comparison has not found supported gameplay data lost by that reconstruction.
- Known same-connection empty45 ambiguity remains documented. Neither original45 nor local scope epochs carry a wire generation; no static ordering review can manufacture such information. Current code already scopes/cancels locally queued45. No new epoch field or guessed reject rule is proposed.

## Exact source boundary that remains

Fixed GS ELF ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf:

Release wrapper4ca520 detaches its receiver before final4ca7df ->4ca324. Cleanup4db5de precedes pool release4d5136 at4ca7b0/4ca7cb; cleanup unlinks actual P+5fa0 when linked. The existing transferred-lifecycle test already checks terminal node unlink and fresh reconnect ownership. Current managed teardown does not claim the complete native cleanup graph.

Cross-world6406da preserves the same Player/NPC: old object/occupancy removal and old-AOI intent precede location writes; target object/occupancy attach precedes immediate13 at640ded; old/new Player receiver migration follows at640e48/640e7e. Finally, calls640f0a/640f58/640f9e/640fec perform old-map trigger, leave event, new-map trigger, enter event on that same Player. They are not optional simply because the supported transfer is currently idle.

The live bounded portal explicitly defers native immediate13/preparation/map-event business. It has an actual idle/empty-FIFO predicate and never represents those callbacks as completed. Binding just a recovered action-zero helper here would falsely skip earlier companion/common-prefix effects and later map events. Moving full logout cleanup into portal would instead destroy the persistent source lifetime, contradicting the original.

## Executable next step and missing evidence

The narrow next research unit is the first post-transfer map trigger at640f0a and its paired640f9e call, not another network patch:

1. Direct-call identity is already pinned by transfer6406da.asm: both640f0a and640f9e call8014f6 with receiver P+51c8, type2, the same actual P, fresh world+10 map ID, and direction0/1 respectively. Recover8014f6's complete FDE and reached helpers next; do not re-discover those callers.
2. Compare that callee with existing Player callback/event storage owners. Establish whether the reached call enumerates listeners, dispatches script, mutates registration, or may early-exit. Preserve fresh-read/callback mutation order and failure prefix.
3. Recover only this finite dispatch body with mandatory real providers if the data ownership is closed. Keep Host hookup disabled until event_player_leave_map and event_player_enter_map invocation/context and the earlier immediate13 sequence are also supplied.

Missing evidence for a safe live change: exact8014f6 trigger-dispatch body and listener lifetime/context, actual positive-Player event dispatcher/script binding for both named map events, and a complete live provider chain for earlier transfer effects. Existing event-fire-dispatch-next already studies D6D774 and runs isolated Lua dispatch, but explicitly leaves live positive-Player/switch/GS-global ownership unsupported; reuse that work rather than create a duplicate event runtime. Existing function-name strings and current managed map IDs alone do not establish them. This is a bounded actionable source investigation; no proposed successful no-op hook, new protocol, synthetic acknowledgement or new gameplay feature follows from this review.

Inputs reused: player-native-transfer-plan-next/overlay/docs/player-native-transfer-plan/NOTE.md; player-transfer-lifetime-study/NOTE.md; client-transfer-lifetime-study/REPORT.md; map-transition-isolation-study/REPORT.md; player-transferred-lifecycle-next/overlay/docs/player-transferred-lifecycle/NOTE.md. Earlier suite outcomes are historical evidence only and were not rerun.

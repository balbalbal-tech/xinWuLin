# Ordinary profile migration infrastructure (2026-10-08)

## Status and honest boundary

This isolated candidate adds bounded profile migration infrastructure. It does **not** activate quest283, implement quest completion, travel to204, grant500EXP, give items, grant skills, change to route4, allocate attributes, or implement302/reset. `BusinessServer` does not instantiate `OrdinaryProgressionService`; there is no new network opcode or client command. No original GS executable, Godot, stopped NPC16 parser branch, or stopped Lua4 stderr/rehash branch was used.

The only admitted next profile is an ordinary male with a known creation identity, actual source growth receipt history through10–12, Sect0/Route0, HP≤100, MaxHP100, no resources or QA combat/active ownership, and all historical2024 callbacks completed. Female v1 saves remain accepted and unchanged; attempting this finite Shaolin profile returns `ordinary_progression_shaolin_unavailable` rather than changing sex or picking another faction.

The level10–12 migration requirement is a deliberately narrower NEW infrastructure domain for the planned endpoint. The recovered283 acceptance expression contains `(level≥10 OR task282 complete)`; this code does not claim that the original acceptance condition always required level10. Supporting a different source-legal lower-level arrival would require a separately admitted extension, not fabricated growth receipts.

## NEW policy and persistence

- `StoredAdventurePlayer.OrdinaryProgression` is optional. Absence preserves the exact old reader domain and serializer output. Unknown/imported or higher-level no-growth histories are not backfilled. Existing v1 growth schema rules have not been broadly relaxed.
- Profile domain version2 is independently identified by `new-ordinary-growth-compatibility-shaolin-profile-v2`. Creation policy/provenance and `StoredOrdinaryGrowth` policy/version/source/module hashes remain v1, unchanged.
- The migration receipt records generation, original creation hash, immutable original gtask_prize source identity, request ID, expected actor/player revisions, time, exact source/destination sect/route, historical receipt count/digest, historical earned potential, and zero allocated potential.
- The receipt-prefix digest is a consistency checksum over canonical stored JSON, **not a cryptographic authentication signature**. Authority comes from the server's selected-owner callback and durable owning transaction. As elsewhere in this store, an attacker who can rewrite every trusted save field is outside that trust boundary.
- All original historical receipts, request IDs, costs, gains, logical timer handles, completion revisions/times and growth source hashes are untouched. Full historical serialized bytes are checked before/after adoption and after later growth.
- Before-adoption receipts must be completed and fit the adoption's time/revision fence. After-adoption receipts must start after that revision fence and no earlier than its time. A changed historical receipt fails its prefix digest; the original complete growth validator still runs on all old/new receipts.
- Only Sect1/Route0/MaxHP100/null resources/no QA owners are admitted by version2. Missing/wrong version or identity, route4, MaxHP120, inserted resources, missing growth history, unknown creation, or nonzero allocation all reject. Future passive/resource/route/allocator domains require a new evidenced version; nothing here anticipates permission by weakening checks.
- Earned potential remains the sum of actual v1 growth receipts. Version2 admits allocated=0 only and current unspent=earned. It records the earned pool at adoption but does not invent baseline attributes or claim that ResetProperty exists.

## Commit, timer and replay

`AdoptShaolinProfile` is an internal infrastructure harness/service. It checks authenticated owner, generation, expected actor/player revisions, external admission/save gates, the bounded profile, and no pending growth timer. It clones the complete state, stages the profile, validates the whole proposal, checks protected snapshot and actor capacities, rechecks the owner/save/revision gates, writes the complete durable proposal, then publishes while retaining held player/actor identities. It changes only Sect, the new receipt, and actor/player revisions.

- Pending2024 deliberately **defers** migration. Its complete receipt, original handle, generation and2048-byte snapshot reservation remain intact. Cold reconnect completes that original timer once; only then can migration be attempted.
- Pre-replacement write/replace failure leaves both disk and live state unchanged. The same request can retry.
- Ambiguous or omitted publication faults closed. The owning host must compose `Faulted` into `BusinessStore.HasUnpublishedDurableSnapshot` and all cross-feature save/admission gates, as shown by the test harness; it must cold-reload before further writes. This service is not yet host-wired.
- Replayed migration requests return replay without mutation. Conflicting reused IDs and competing transitions reject. Every original growth request still replays after migration and cold load without charging EXP, raising level/potential, or scheduling another timer.
- Continued source growth10→12 preserves current HP/MaxHP/cash, invokes the existing OnLevelUp/2024 Lua path, and retains the existing FightState0 availability rule. Adoption itself does not change fight state.

## Integration seam and remaining283 work

`StageShaolinProfile` mutates **only a private proposal**. A future283 owner must validate its real accepted quest, male eligibility, source route condition, actual verified204玄慈 contact/range, stale-menu/competing-request fences, and the pending-timer/save gates, then include ordered quest500EXP, completion flags, and this profile transition in **one** durable proposal. Calling the standalone profile commit followed by a second quest commit would be wrong. Its revision increment must be composed with the quest transaction, not independently checkpointed. The source prize hash identifies prize783 only; this infrastructure receipt does not assert quest completion.

Task-domain ownership remains separate: this candidate leaves the creation task whitelist and actual task dictionary unchanged. The parallel novice-hunting candidate owns the explicit3017 adoption required by280–282. It can be integrated orthogonally because this profile validator does not impose its own exact task dictionary. A later3360/293–302 owner needs its own versioned task-domain evidence; adding3360 to this candidate alone rejects.

No real283 playable-flow claim can be made until that integration, real earned279–282 EXP, resource-closed source travel204 and contact, atomic500EXP+completion+faction tests, and client presentation are complete. Allocation/reset and302 remain later work.

## Verification

See `validation/profile-migration-final-verification/OrdinaryProgression.json`, `validation/profile-migration-final-verification/OrdinaryGrowth.json`, and `validation/profile-migration-host-r2/report.json`. The final manifest identifies their exact checksums.

Domain tests deliberately start with funded ordinary creation fixtures to exercise level10–12. They are not evidence of earning that EXP through279–282. A separate fresh TCP test registers real male/female characters and earns261–278 rewards, actual owned items, manual1→8, source timers, reconnects and cold reloads. Private generated authentication/save data is exported only outside this candidate under owner-only access; it is excluded from deliverables.

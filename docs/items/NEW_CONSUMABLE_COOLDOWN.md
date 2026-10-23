# NEW consumable cooldown configuration

This is a temporary NEW rule, not restored native cooldown behavior. It applies only to the eight currently admitted immediate medicines through the existing generic `use-potion` consumer. It adds no medicines, grants, healing effects, action states, or repeated stock refill allowance.

`new-consumable-cooldown.v1.json` independently defines profile, clock, unit, duration and grouping. Default duration remains 1000 milliseconds on Unix time, sharing by positive source effect ID. Recognized duration range 1..60000 is a NEW bounded configuration domain, not an original-engine limit. Only this profile/clock/unit/grouping is implemented; unknown, duplicate, missing and extra properties fail closed. Adding another grouping requires a new implemented policy, not a guessed fallback.

Native `SourceCooldownFrames`, source PK cells, effect IDs and source-table hashes remain unchanged. Native five actor-local clocks, their mode-dependent selection, ordered three-key lookup and special adjustment events are not replaced by Unix time and are not claimed restored.

## Identity and persistence

The complete JSON bytes are SHA256-bound, including whitespace. The compiled embedded snapshot must equal the deployment resource at policy construction. `StoredCombatTestItems.CooldownPolicySha256` and every `StoredCombatTestItemUse.CooldownPolicySha256` are required persisted fields initialized from that trusted embedded snapshot.

The same immutable snapshot supplies use admission, deadline writes, displayed group deadlines, request time limits and the Store validator's receipt-ordered historical recomputation. Saving/loading rejects wrong identities, missing required fields and reconstructed-deadline mismatches. Replay first checks authenticated owner/request, then validates the existing item history before returning the original receipt. Initial unrelated commands create no item ledger merely because this validation is present.

No overall save-schema version is changed. This DOES NOT imply old-save compatibility: old item ledgers missing either required digest are rejected. No migration or old-save testing is performed; development saves must be new. A changed trusted configuration intentionally rejects ledgers created under different bytes.

## Tests

`tests/ConfiguredConsumableCooldown` uses real `CombatTestService`, item policy and `BusinessStore`. Damage and resource expenditure come from actual skill/retaliation commands. It checks all eight medicines, same-effect sharing, different-effect isolation, duration-1 and exact-duration boundaries, replay without stock/deadline changes, full-resource/stale-instance failures, owner/request ordering, persistence reopen, and missing/tampered identities and deadlines.

A second separately compiled trusted test variant changes only its isolated JSON to 2500ms and executes the same actual consumers. This is not a production configuration change, a mutable runtime override or a parser-only demonstration. Production candidate JSON remains 1000ms. Fresh build and run receipts accompany the frozen manifest.

Verified results: default 1000ms 463 checks; isolated 2500ms 465 checks (including refusal of a genuine 1000ms saved ledger); previous eight-medicine suite 307 checks. Final builds report zero warnings/errors. Save-failure rollback and successful retry are exercised on each legacy potion group.

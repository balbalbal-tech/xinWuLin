# Single-Mount manifest snapshot reuse

Four Client source files add a lazy manifest-document context owned by one synchronous presentation Mount. Only successfully read, AssetFile-validated and JSON-parsed documents are reused, keyed by canonical root and exact allowed manifest path. This does not certify model contracts in advance: model identity, roles/props, closure file IO, binding and instance validation still execute through their existing paths. Read/parse failures are not cached. The context is disposed at Mount exit; the next Mount reads anew. Callers without a context retain their original read/parse/dispose behavior. No negative cache, profiler, Host/schema/navigation change or fallback-policy change is included.

## Paired actual Main observation

Both runs start from independent copies of the same lawful map-5 record-218 terminal and use the same Host and final QA probe. Baseline Client `7f23b9ab…` passes 38 checks in 58.360 seconds; candidate `947fd100…` passes 38 in 25.953 seconds. Destination map-36 last-Roster-to-last-ACK is 21.211961 versus 3.427448 seconds. These are one sequential baseline-then-candidate observation, with OS cache/order uncontrolled—not a statistical benchmark or universal speedup. Main duration includes interaction/admission and separately measured GET snapshot work; it is not pure function time.

All 942 destination actor static snapshots are byte-identical (SHA recorded, zero differences/ignored fields); these actors use fallback. The snapshot includes choices/model paths/scales/material paths/surface and skin-bind counts/bone hierarchy/animation names, not vertex arrays, skin-bind matrices, animated poses or pixels. Store comparison separately verifies complete source prefixes and semantic state equivalence: eight expected random transaction/instance/hash differences are explicitly retained, not presented as byte-identical Store files.

## Successful contracts and independent gameplay supplements

- Actual production verifier APIs first passed an authentic-model data-contract fixture (baseline 11 / candidate 19 checks). That synthetic presentation identity is not an actual spawned actor.
- The later API test uses the actual retained map-1 row (prototype 1087 / model 4000), including original KnownResource/Resolve admission: baseline 12 / candidate 20 checks, exact cross-process legacy closure summaries. Corrupted model files are still rejected after manifest reuse; restoration succeeds. A new context rejects a malformed duplicate-field manifest, then succeeds after repair. Tests use isolated copies; production character assets are reverified unchanged.
- Separate actual map-1 Main passes 24 checks / 23.953 seconds. It observes 210 real source 1087/4000 actors with non-fallback Catalog choice, actual `monster_10001` model and no missing-body flag, alongside 65 fallback actors. Strict relay and complete Store audit pass with no gameplay mutation beyond normal Resume.
- Separate map-3 Main passes 23 checks / 12.456 seconds: 40 existing legacy-bound actors, 129 fallback actors and **zero Catalog actors**; one legal Move and one explicit Attack commit 25 damage (target HP 75, player HP 100). This validates a different mixed legacy/fallback scope, not successful Catalog rendering on map 3.

## Preserved failures and coverage limits

Three earlier failures remain in the original evidence: (1) baseline QA probe compilation failed on direct access to an internal property before Host/Main execution, later fixed only in the QA GET probe; (2) Wulai's initial Catalog-success API expectation failed with `configured_catalog_body_scope`, retained rather than modifying assets/contracts to force success; (3) the first map-3 window failed its strict Catalog-count-positive requirement, with 0 Catalog / 40 legacy / 129 fallback actors and no Attack. The later differently scoped windows do not turn that original test into a PASS.

The candidate's actual map coverage here is **1, 3, 5 and 36 only**. The previously published 31-map admission matrix remains evidence for the older `7f23b9ab…` Client / unchanged `9a1e58c4…` Host combination; it is not retroactively upgraded to the new Client. Headless node/contract/state tests are not pixel-renderer acceptance; renderer remains HOLD. This package does not claim all maps, combat types, quests, asset updates during a Mount or visual fidelity are verified.

Production source files match the actual candidate stage byte-for-byte. The 20 original evidence files are retained unchanged in `paired/`, `contracts/` and `supplements/`; no raw saves, credentials or private role values are published. Independent diagnostic profiler packages are not included, and publication itself is not a CI pass.

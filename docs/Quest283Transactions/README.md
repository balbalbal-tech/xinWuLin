# Quest283: real ordinary-state prerequisite boundary

This first slice is deliberately read-only. It is compiled into the real Online host and consumes `BusinessStore.State`, rather than converting synthetic Detached283 snapshots. It does not construct a new service in `BusinessServer`, add an opcode, change any save schema, accept283, writeStat969, award500EXP, adopt a faction, or enable玄慈/10007/warp.

## Consumer contract

`Quest283Admission.PrepareAccept(store, characterId, request, now)` validates the entire real `OnlineState` through `BusinessStore.Validate`. It then requires a fresh ordinary male, Sect0/Route0, an actual valid sequential261–282 history, actual consumed craft backing282, existing null-or-real growth history, completed growth/craft timers, room3/weight50 and bounded revisions. It rejects a whole-store unpublished/held transition.

The returned `PreparedQuest283Prerequisites` retains only immutable fields: whole-before fingerprint, request/revisions,282 receipt digest, actual growth-history digest/count and earned potential. It never references or rewrites mutable receipt collections. The next transaction can call `RequireUnchanged` under the server gate and pass `BeforeSha256` into the existing `WritePreparedWholeTransition` fence. Its one next actor/player revision is calculated but is not applied.

This preparation is NOT owner authorization, NPC contact proof, a durable receipt, or a migration/signature. The future transaction still must check the authenticated selected owner, generation, all-business-saved state, movement and interaction gates, authoritative contact, capacity and context again immediately before the one durable replace. Unkeyed hashes detect changed/inconsistent inputs; they do not authenticate a save against someone able to rewrite a complete internally consistent file.

## Original versus NEW

The fixed originalGS source is `5988037fa7f800370581c30c23d3b12a37655a9c`. Task283 is 野叟→玄慈. Conditions347 OR302 mean `(rebirth * 100 + level >= 10) OR completed282`; the remaining original predicate also requires male, no valid route and3359≤20. Accept prizes969/1098 record `MainTask_SL_B +1` and set3359=21. Finish prizes251/783 request500EXP followed by `SetPlayerFaction(1)`. Completion clears active/auxiliary slots and sets3017 bit8. The source does not require a second level10 check at finish or automatically manufacture upgrades.

The adapter intentionally supports the narrower NEW sequential ordinary male261–282 domain, level1–12 with actual0–11 growth receipts. Level10 with no282 satisfies the original level disjunction but this adapter still requires282. Existing v2 progression's9–11 receipt rule is unchanged; no new v3 profile exists in this slice. L1 preserves `OrdinaryGrowth=null`, with the digest of `[]` only in the non-persisted preparation. EXP is not used to fill missing history or auto-level.

The original full byte sources are verified by `scripts/verify-detached-shaolin-source.py`. The prior reviewed Detached283327+22 candidate remains design evidence only; its synthetic snapshots are never loaded by this code.

## Reproduction

Build `tests/Quest283Transactions/Quest283Transactions.Tests.csproj` with the same reviewed .NET8 and pinned modernLua growth native library as the host. Run its `Jianxia2.BusinessHost.Tests.dll` with repository root, verified `maps_s.pak`, a fresh report directory and `male`.

Set `JX2_STORAGE_EARNED_FIXTURE_DIR` to a new empty/private mode0700 direct `/tmp` child. The source-linked existing `OrdinaryStorageHost` suite then completes fresh TCP registration/create/select,261–282, actual rabbit deaths/tail pickup/consumption, actual recipe1 craft and nine explicit growth purchases/timers. It performs real cold login and exports the exact committed bytes privately before storage stress. No historical user save or imported completed profile is used.

Only three optional partial observation calls were added to `OrdinaryStorageHost/Hunting.cs`. The regular storage project has no implementation, so C# erases those calls. The283 project links the same test sources and implements the hook to cold-open each actual checkpoint with `BusinessStore`. The optional private fixture directory also retains exact L1–L10/pending checkpoint bytes and digest manifests for the subsequent whole-transaction tests. Reports retain only sanitized outcomes/numbers; a partial checkpoint report is not a final full-journey pass. Never publish the private save, credentials, transport tokens or raw account fields.

## Tested boundary and next step

The checks cover actual L1–L10 earned282 states, real pending L2–L10 growth timers, revision/generation mismatch, consumed282 craft/receipt corruption, null-versus-empty growth, timestamp floor, unchanged preimage and unpublished whole-store fences. They do not prove L11/12, live283 authenticated sessions, capacity of a future larger proposal,283 accept/finish persistence, v3 migration, actual玄慈 contact,10007 assets or gameplay. The next slice must implement one whole-store accept/finish transaction with stat/reward/faction receipts and compatible v3 historical profile; it must not chain two separately saved services.

Additional focused checks: `tests/Quest283Boundaries/Quest283Boundaries.Tests.csproj` takes the private earned male fixture directory and a fresh report filename. It verifies the exported bytes against their manifest, cold-opens two private copies, then covers prepared-whole and pending-map fences, both revision exhaustion limits and equal bytes in a different store. Equal preimages alone may match; `ProductionAdmission=false` remains explicit and never authenticates an owner.282's existing completion receipt has a revision but no absolute timestamp; the adapter does not claim to prove that event's absolute wall-clock order.

## Verified result (2026-10-09 UTC)

- Full fresh earned TCP journey at5579c35:3720 assertions, including239283 prerequisite checks and19 exact L1–L10/pending cold checkpoints; nine actual manual upgrades, real282 craft consumption and final cold login. The existing counters `committedHits/committedDeaths` describe273 training; ten rabbit deaths and five tail consumption are separately asserted by the source-linked hunting journey.
- Latest843de348 (includes published EastStorage NPC): full host/source-linked test build and68 focused boundary checks, cold-loading all19 exact earned checkpoints without rewriting their bytes. No claim that the843 full NPC-walking TCP journey was rerun.
- Both builds:0 warnings/0 errors. Eleven complete originalGS files passed static source identity checks. OriginalGS/Lua4 was not executed.
- The initial run stopped atL9 because a test expected a generic schema error while the new adapter correctly returned its specific missing-growth-history error. Only the assertion was corrected. The initial failure log is retained; the final complete pass is a separate fresh run, not stitched partial results.

See verification/RESULT.json for boundaries, verification/INPUTS.json for pinned source inputs and verification/*.log for raw runs. No private account, save or authentication export is included.

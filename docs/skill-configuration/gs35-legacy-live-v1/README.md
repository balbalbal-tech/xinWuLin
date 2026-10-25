# Legacy GS35/L1: original-bound live operands, fixed replay witness retained

Base: `d691463087b51dc7c6570d24c1e686123504ce97`. Original GS: `5988037fa7f800370581c30c23d3b12a37655a9c`.

This is the explicitly authorized **live-only** option from [the historical boundary note](../gs35-legacy-qa-binding-boundary.md), not full live/replay closure. Five production files bind the existing primary-only QA consumer's X95, damage probability vector and fetter PX25. No level, ownership, cost, state, stage, target or network capability is added. Existing 400/1400/2000ms clocks, RNG schedule, gas1, fixture stats, receipt witnesses and schemas remain unchanged.

## Source and ownership

`LegacyGs35OriginalParameters` owns one private original-only `Lazy`, independent of `RuntimeSkillCostSource`, `MobileSkillRuntimeConfiguration` and caller/saved records. Its independently deployed `CombatSkills/Resources/legacy-gs35/35.lua` is an exact copy of the original `script/skill/少林武僧/罗汉拳.lua`: 1,319 bytes, SHA256 `43cf934188f3603fe8d9838f789fdb1d48466772c3b33ac7d168eda96c1ed734`, Git blob `89b36bfea8d85595879d0c98f68e0df9b5d726eb`.

The reader also length/SHA-seals existing independent `native/skills.txt` and `native/skillfunctions.lua`, checks exact physical master row35/ID35/MaxLevel7/Type1/Series7, then uses **nonexecuting** `SourceSkillLiteralReader.ReadLevel`. It defensively copies and checks all six ordered records before compiling immutable parameters:

| Category / index | Exact L1 record |
|---|---|
| BASE / 1 | `skill_burst_time,12` |
| BASE / 2 | `skill_effect_persist_time,2` |
| BASE / 3 | `skill_nextskill_wait_time,9` |
| MISSLE / 1 | `skill_missle_num,1` |
| DAMAGE / 1 | `damage_life,0,0,0,0,0,0,0,95,0,0,0,20,0,100,100` |
| STATE / 1 | `state_fetter,0,0,0,0,0,0,0,0,0,1,0,0,0,100,25` |

COST and IMME categories are empty. Authored X95/PB20/PX100 and fetter Z1/PX25 remain distinct from helper defaults, including PD100. Z1, source persist2, burst12, next9 and missile1 are complete-snapshot witnesses, not newly executed rules. Master gas1 and NEW cost profiles are not parameters of this owner. Full pins and row identity are in `scope-proof.json`.

## First-use loading and mutation safety

- **Existing legacy owners:** the constructor retains the old missing-seed error first, then loads the source **before** any world assignment or save callback. Empty and whole-only services do not load this legacy source. It can now fail on source IO/identity/parser errors before later old state-validation errors; this operational change is intentional, not claimed to preserve every previous failure combination.
- **Fresh legacy preparation:** every old lifecycle, identity, gas, owner-count and capacity guard runs first. The source is fully loaded before the first player/actor/owner/world write. `deferCommit=true` does not bypass this requirement.
- **Whole preparation:** the old public/internal `PrepareIsolatedQa` signature remains. A private core takes an explicit mode flag; only the existing `PrepareWholeQa` call bypasses the legacy source preparation. The flag is not inferred from `deferCommit`, supplied by a network caller, or persisted.
- **Live execution:** a private per-service field caches the prepared immutable parameters. If another service instance prepared the same state, a no-IO bridge retrieves only the already successful static snapshot (`IsValueCreated` first); cold/in-progress/failed Lazy states never access `Value`. `Cast` and `Tick` check its presence before `Checkpoint`; their operand accessors cannot read files or parse. This also fails a manually introduced/unprepared ownership invariant before expiry, earlier-owner processing or save. No new lazy IO occurs at the damage/fetter expression sites.
- **Failure caching:** the original-source `Lazy` caches failure. There is no fallback to literals or cost-profile data and no attempt to repair/reload during a live transition. Successful preparation keeps its immutable snapshot even if a deployed file later changes; the startup preflight independently seals deployed bytes.

Atomicity claims concern the supplied active-service graph and its save callback from the tested constructor/Prepare entry boundary. Existing outer checkpoints in `BusinessServer.ActiveSkills.cs:23` and `BusinessServer.cs:575` can run before service Cast; “before Checkpoint” above means the new service-local order only, not the entire server call chain. They do not claim rollback of unrelated services that ran earlier during overall server startup, or repair pre-existing save-callback failures.

## Explicit replay/API boundary

The entire `Validate` and `ValidateCastSchedule` source prefix is byte-identical. `BusinessStore` open/save validation remains its fixed receipt witness, including probability100, damage49/factor95 and fetter25. It has no dependency on the new loader. The standalone `ActiveSkillArithmetic.ResolvePrimary` API is also untouched. Live calls use the existing `ResolveFactor` with authenticated X95 and exactly the same remaining default operands; no new arithmetic handler is introduced.

Thus persisted schema/receipts remain compatible, but replay is **not source-parameter-bound** in this packet. No two-phase validation refactor, extra replay pass or claim of full GS35 parity is made.

## Focused verification

The isolated Host component compiled with **0 warnings / 0 errors**, using a 6.8MB C# snapshot plus existing compiled dependencies/resources, not a full source-tree copy. It contains the root's stable three-lane predecessor changes; its DLL is not presented as the final root graph build.

**57 checks passed:**
- 27 checks: exact static six-record parsing, wrong ID/level/three source identities, record changes/count/order, pure factor/probability equivalence and private-owner loading despite deliberately unusable NEW cost configuration plus a changed runtime-script alias. No claim that this deliberately invalid NEW profile is admitted.
- 20 checks: first source failure leaves serialized state and save count unchanged for existing legacy construction with/without a world and fresh preparation with both deferred/nondeferred commit. Old missing-seed/admission errors remain first. Empty construction and the old invalid-whole-profile first guard do not load the legacy source. After a failed Lazy, moving away the isolated original file still yields a null prepared cache and the original unprepared guard, without reading Value.
- Eight cross-instance checks: construct two services over the same `OnlineState`, prepare with the second, then move the isolated original file away. The first getter bridges and caches the same already-loaded immutable object, without graph/save changes. A cold getter with its file absent rejects without initializing the Lazy.
- Two successful, zero-cast preparations match fixed V14 Host `fbf27212be12f29c05149147c6398da7bfbeed087336f680cb17d427f08f2fc9` output **byte-for-byte**, including state and save count.

Only constructor/admission paths with zero casts and an intentionally invalid whole profile's first guard were executed. No `Cast`, `Tick`, `Resolve`, cast-receipt replay, original Lua/GS, RNG, listener, store or gameplay execution occurred. Complete live trace equivalence is supported here by closed operand equality and unchanged call/draw order, not by an unperformed combat test. The successful whole-profile path was inspected, not executed, because its existing validation invokes Resolve/RNG.

The original unpublished 13-file candidate (manifest SHA `a5afcd6cad49b21320797140a4a3649c9f44670276f939067ffa4cb588ad2871`) is preserved, not rewritten. Independent review found that its per-instance-only cache rejected a service created before another instance prepared the shared state. A getter-only reproducer confirms that defect against the frozen old component. This revision changes only the successful-cache bridge in production and adds the focused cases above. The old parent DLL `469107a6…` and its V15 result are superseded and are not evidence for this revision. Root must rebuild. Earlier local compile failures remain recorded in the frozen old packet; no shared source was reverted.

## V15 integration

V1–V14 artifacts remain historical. V15 appends five reviewed source pins and one independently deployed original script, retaining all prior data pins/observations. Expected totals: **84 reviewed / 43 resources / 29 runtime sources / 26 cost rows**, 14 independent deployed seals, **89 output lines / 86 old noncheckpoint observations unchanged**. New observations are `legacyGs35LiveParameters` (explicitly `replayBound:false`) and `legacyGs35OriginalSources`.

The runner only loads/serializes parameters; it does not construct the legacy service. Root must perform the actual graph build/PDB verification, deployed preflight, isolated new-script tamper rejection and exact checkout-byte protections listed in `preflight-lock-delta.v15.json`. These are pending until additive parent evidence is supplied. No Git or shared-source writes were performed by this packet.

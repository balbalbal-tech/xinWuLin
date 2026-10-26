# Configured click-approach reach: independent bounded review

Reviewed on 2026-10-26. **No remaining source-review blocker found.** This is NEW test-map endpoint planning, not original NPC AI, autonomous repeated attacks, new skill admission or server cast authority.

## Exact snapshot and file scope

Frozen component manifest: `npc-configured-click-reach-20261026/manifest.json`, SHA-256 `b61c726b33e48cebdc2a2299a32e664df12251239ee119ee381970879a50a6cd`. All 16 explicit output hashes/byte counts/Git blobs and all nine retained production preimage hashes/blobs were independently verified.

The nine production files are:

- `shared/CombatTestProtocol.cs`.
- `server-business/Online/BusinessServer.CombatTestIntegration.cs` and `BusinessServer.CombatTestWorldSync.cs`.
- `client/Business/BusinessMain.CombatTestClickAttack.cs`, `CombatTestAttackPlanner.cs`, `CombatTestClickAttackIntent.cs`, `CombatTestEnvelope.cs` and `CombatTestWorldSyncBuffer.cs`.
- `client/World/MapLoader.CombatTestAttack.cs`.

The final-combination proof manifest SHA-256 is `33a583b6fc5289b42d957bc8264607a9ebd857bd9f2ae70e4f0314098d6d7037`; every listed proof hash and its link to the frozen component manifest were checked. Earlier component build evidence is not substituted for this final combination.

## Protocol, defaults and scope

The nullable hint is omitted from default JSON, and replies without it remain V1. Only a finite effective reach in `.1 <= reach < .5` uses V2. New envelope parsing rejects explicit null, malformed/duplicate fields, out-of-domain values and wrong version/hint combinations. Old strict clients reject narrow-range V2; deploying a matching client is an explicit compatibility requirement, not backward compatibility. Requests, opcodes, skill-stream versions, rules identity and save schema are unchanged.

The existing fresh query/open/command path and reconstructed cached-reply path both call `SendCombatTestWorldReply`, whose sole reply send follows `PrepareCombatTestWorldReply`. The preparation validates reach and selects V1/V2 before full-envelope capacity measurement or row omission. No alternate state-bearing reply send was found in the inspected server source. Null-state replies remain V1. The sender's existing ticket, ownership, recovery and save gates are unchanged.

The hint is the minimum existing `TargetRangeLimit` over all positively learned, catalog-known, server-executable skills, not merely the visible page or selected skill. Including a currently weapon-incompatible executable skill can only make the minimum more conservative. Unknown/passive/unlearned entries do not create a cast capability; an empty contributing set returns null. Actual casts and ledger validation still independently enforce their own skill, learned level, weapon, resources, revisions, navigation and range. The hint cannot widen them.

Server and client world-sync scope comparisons include reach. A changed hint prevents reuse of omitted old rows. A click intent captures its planning reach, retires on change, and checks arrival against the captured value. Existing owner, target, movement sequence, saved/stopped position, timeout and one-shot dispatch gates remain. Intent retirement still precedes dispatch; an uncertain command is not retried.

Null reach retains the old float maximum and candidate rings. Narrow planning reserves `.05` below the authoritative bound, keeps the existing center-exclusion disk and full navigation/path checks, and has at most 48 candidate endpoints. Extremely narrow values are refused locally rather than widening the server limit. The existing no-move case can retain an already overlapping actor; it does not create a new movement segment or claim to repair that overlap. Actual runtime map admission remains client 10008 / GS 105; fixtures on other maps do not admit them.

## Evidence separation

- The recorded 52 pure checks cover default wire bytes, explicit V2/old-client rejection, learned-range calculation, envelope/domain guards, cache scope, original navigation, quantized arrival and one-shot intent dispatch. The independent 645 navigation assertions are algorithm checks on pinned geometry, not live movement or engine acceptance.
- Final-combination records use actual Host `a4f67c6c67e57276555acd9f4f7a24b409dab357aedd6c70314f41cf723ff952`, Shared `baadea8c86a0b6d8eb21be23d95f6dd6ff7cabbc09f1460741a343f2f6b674f6`, and complete verification client `97a865138c1ff931ac94e58444fdeb6891d74aef5c76411fd6a44d8644ee0af1`.
- The parent Host proof records 689 source documents / zero mismatches; Shared records 174 / zero. This review independently matched the two changed server files and changed Shared protocol to those exact PDB hashes. The final client proof records 1,112 source inputs, 1,115 physical documents, 2,105 virtual Godot-generated documents and zero mismatches; all six changed client files were independently matched to its source-input and PDB records.
- The parent and fixture execution supplied compilation and 52-check results. This reviewer checked their recorded hashes and source correspondence but did **not** rerun builds, checks, services or engine operations. The complete verification client adds friend metadata for the pure checker and is not the distributed client binary.
- The 801-byte default wire golden matches its recorded SHA-256 `dc122debc790ce6b2633d5f8299bbd8a1ca2ff8a4eceba24ba902345c46c4210`. It contains no CR or LF. None of the nine production paths intersects active V19 reviewed source pins.

No cast/damage/RNG, original Lua/GS, network, user save, engine, animation, GPU or end-to-end gameplay acceptance is established by this review. Default parity and pure planning evidence do not establish original AI restoration.

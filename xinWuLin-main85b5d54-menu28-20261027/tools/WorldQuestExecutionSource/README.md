# Worlddb quest execution preparation v1

This independent source audit and pure NEW model do **not** enable the current read-only NPC Host or mutate its save. The previous 59-file population/source pack remains frozen.

## What the source actually closes

- 844 `quest_prototype` rows and 1,062 condition rows have strict field/type/enum validation against pinned original client schemas.
- Of 229 single-TalkNPC tasks, only 28 have explicit NPC=2 (spawn) or NPCPt=4 (prototype) identities. The other 201 have absent IDs or contextual/unsupported object type 0; their targets must not be guessed from the verifier/name.
- 602 tasks have other or mixed conditions; 13 have no static conditions. Absence of static conditions is not automatic eligibility.
- 484 tasks have both publisher and verifier source targets within the current 31-map profile. Source presence, map admission and executable quest rules are different gates.
- 15 tasks are headless. The static catalog preserves them without making visible or executable buttons.
- Original client available-status is received from the server. Accept/submit/TalkNPC-finished are requests, and source reward UI is not an authoritative grant implementation. Server instance packets may override conditions, rewards, dialogues and verifier.

`source-chain-review/` preserves 37 exact original code blobs and their relevant call-chain symbols. `capability_catalog.py` also pins the repeat/currency/status enums, current cbfb NEW-save source, source worlddb through the existing matrix validator, and the current scene configuration. A field or enum existing in source never constitutes a generic execution capability.

## Consumable artifacts

- `config/quest-execution-capabilities.v1.json`: per-quest requirements, source identity targets, conditional-dialogue references, reward fields, required implementation capabilities and explicit Host denial. The exact uncompressed bytes are published; the adjacent pin retains historical gzip provenance and the current JSON hash.
- `config/quest1201-new-policy.v1.json`: exact source quest 1201, two source NPC identities/positions, four accept-dialogue rows and one TalkNPC-dialogue row, plus explicitly NEW compatibility decisions. SHA-256 `84efbffc911021c21bb663d14679bfa3ed72e1648a9c1941c733b285db9b9bb7`.
- `pure-model/`: separately reusable C# proposal model and console tests. Its pure-test receipt is distinct from engine/UI/network/persistence acceptance. It is not wired to a running Host.
- `NEW-POLICY-DIFFERENCES.md` and `INTEGRATION-GATES.md`: approval and compatibility boundaries that remain mandatory even if the pure model passes.

## First candidate only: 1201《不平静的江湖》

Map 1 publisher spawn 13154 / prototype 1001 (少林方丈玄慈), verifier spawn 13420 / prototype 1002 (少林俗家首座玄悲). One TalkNPC condition: type 1, IDs `[1002]`, args `[4,1201200]`, count 1, flags `[false,false]`. Prototype 1002 resolves to that one retained NPC. The condition dialogue is not the same as the accept-stage dialogue 1201100.

The source declares min level 1, career value 2, question `{0,1}`, no prerequisite quests/items/scripts, and an Exp-type reward of 70 with `isExtra=false, chance=0`. Career mask, zero sentinels, capacity flags and chance semantics are not proven original-server predicates. Their bounded NEW choices are documented, not silently assumed. Cancellation cost ID 0 / value 10 remains source data; cancellation is disabled.

## Reproduce offline

From this directory in the audit workspace:

```sh
python3 -B capability_catalog.py --audit-workspace /workspace/scratch/82170c2f696a validate config/quest-execution-capabilities.v1.json
python3 -B -m unittest -v test_capability_catalog.py
python3 -B capability_catalog.py host-decision config/quest-execution-capabilities.v1.json --quest-id 1201
```

The last command intentionally denies Host execution even for the NEW pure-model candidate. It lists concrete missing adapters rather than returning a false success. Validators rebuild source truth; callers cannot pass their own expected catalog. Source scripts/C# are parsed as evidence, never executed by this Python audit. No original upload, worlddb.bin, token, actual save or build output needs to accompany the small configuration artifact.

Current source-context matrix remains pinned to 561a84f; current scene profile is cbfb4bf. Neither pin asserts that these new quest capabilities have run in the game. Engine, original-server and real user interaction validation are not credited by offline tests.

## Verified results

32 Python field/enum/catalog tests PASS. Strict capability validation PASS; 1201 Host decision remains DENY. The pure C# model passes 104/104 tests with zero build warnings/errors; an independent copy of the frozen source was rebuilt and rerun, producing a byte-identical test report. The happy path ends at 70 XP, including replay tests that cannot award again.

Independent review found and fixed a restore-budget edge: a valid dictionary repeated in genesis plus three receipts exceeded the original 2 MiB parser limit. The final bounded contract is 16 KiB requests and 16 MiB snapshots with preflight serialization checks. Full-chain 4,095-entry/128-UTF-16-unit key tests restore ASCII snapshots of 2,330,430 bytes and CJK/valid-surrogate snapshots of 12,814,031 bytes byte-for-byte. Invalid isolated surrogates are rejected. These are NEW serialization limits, not original bag rules.

The test report explicitly marks real CAS persistence, capability-token issuance, dialogue-completion adapter, Host integration and engine execution **false**. Simulated commit failure and restore tests must not be described as deployed storage guarantees.

2026-10-27 uncompressed publication: the capability JSON is byte-identical to the decompressed historical input. External audit-workspace matrix/runtime gzip sources were not part of this publication and remain unchanged. Python tests can set `capability_catalog.WORKSPACE` to the audit workspace before loading the suite; engine/Host and C# tests were not rerun for this format-only change.

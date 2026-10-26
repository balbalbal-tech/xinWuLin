# Frozen NPC source preview bundle v1

This is a **NEW read-only source-inspection dataset**, not a quest executor, eligibility evaluator, original menu reconstruction, or evidence of engine/GPU interaction.

`npc-readonly-source.v1.json.gz` is frozen. `bundle-manifest.json` pins compressed and decoded bytes. Consumers should verify both SHA-256 values before parsing; enforce limits of 1 MiB compressed and 12 MiB decoded for this specific artifact. Reject unexpected profile/schema and unsupported execution-policy flags. Runtime map admission remains a separate Host responsibility: the bundle contains all 1,152 retained source NPCs, including source-only maps, not merely the 31 admitted scenes.

## Exact source joins

- QuestObjType NPC (2) means `spawnId`; NPCPt (4) means `prototypeId`. Names are never identity keys.
- 1,581 source publisher/verifier edges become 1,563 preview choices after suppressing 18 headless edges. Nine headless tasks remain as explicit suppressed references.
- 200 per-NPC function declarations reference 193 original function rows. Their labels are **NEW audit labels**, not asserted original menus, and their parameters must not execute.
- Quest names come from `string_text_list` key `(15 << 32) + questId`; dialogue bodies from `(32 << 32) + dialogueId`; named speakers from type 9. TextMgr, STRING_TEXT_TYPE and StringDef source blobs establish these rules. `stringCN` is an explicit NEW preview-language choice, not a claim about the original selected UI language.
- QuestWhenType is Accept=0, Finish=1, Failed=2, Cancel=3, Submit=4. Before/after arrays retain those phases but **do not establish current eligibility or choose the active conversation**.
- Dialogue rows follow original DialogueForm sorted `dialogueId` lower-bound + contiguous matching `groupId` sequence. `title` is retained only as provenance, never as body fallback. Preserve raw `type`, `who`, `keep`, `param` and placeholders without executing behavior or substituting fabricated names.
- Global missing group 1 is referenced by quests 1284 and 1305, before/after Submit (four occurrences); neither has an NPC publisher/verifier binding. Do not inject these into NPC menus.

## Contract

Top-level pins include sourceRevision, sourceContextCommit, worlddbSha256, populationDecodedSha256 and acceptanceMatrixGzipSha256. Source context remains published 561a84f, not a claim that the later 170 scene build ran this dataset. NPCs carry entityId/spawnId/prototypeId/mapId/sourceRecordSha256/sourcePosition. Choices have stable `quest:<id>:publisher|verifier` or `function:<id>` keys, source fields and source text provenance. Every choice has `executionStatus=unsupported-read-only`; no acceptance, submission, rewards, scripting or function execution is enabled. Map 168 and 170 contain no retained original NPC rows; NEW guide nodes must not be treated as original NPCs.

Source fields can be large. Page menus by stable choice index/key; do not send every NPC/source field in one response. The maximum NPC has 59 choices. Only authenticated, map/epoch/identity/range-checked requests should disclose the current NPC's selected source preview. Displaying these previews is not proof that original quest conditions or rewards work.

## Reproduce offline

Run from this directory in the source audit workspace:

```sh
PYTHONDONTWRITEBYTECODE=1 python -B build_runtime_source.py --audit-workspace /workspace/scratch/82170c2f696a validate npc-readonly-source.v1.json.gz
PYTHONDONTWRITEBYTECODE=1 python -B -m unittest -v test_runtime_source.py
```

The builder imports the parent `acceptance_catalog.py`, revalidates its frozen matrix and all input pins, redecodes the real source worlddb, and verifies four additional original-code blob pins. External audit inputs are not redistributed in this bundle; the parent README describes their locations. No original C# or source scripts execute during this validation. All tests are offline; none starts an engine or listener.

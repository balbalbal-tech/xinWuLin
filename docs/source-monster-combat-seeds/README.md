# Six NPC combat initialization seeds

## What this adds

`SourceMonsterCombatSeeds.ReadTemplate(catalog, exactSourceRowId)` exposes an immutable, authenticated source-template view of **HP, level and four defense fields**. It fills the all-template configuration gap without changing the narrower `SourceBoundTemplate` stationary-planning policy or the existing `SourceNpcDefenseInitialWrites` arithmetic helper. There are no changes to shared code, previous NPC readers or unified-query files.

The view distinguishes:

1. Exact authored field/key/header/text.
2. The existing bounded numeric getter's parsed int32 and status.
3. Native **template** storage width and unsigned bit pattern.
4. Conditional constructor direct-store bit patterns or attribute-call arguments, under the explicitly stated unchanged-template-seed assumption.

These are not current actor values or effective attributes. Every result has `RuntimeEnabled=false`; the view has `OriginalTemplateLoadingEstablished=false` and `CurrentActorValuesAvailable=false`. Attribute arguments have `EffectiveAttributeValueAvailable=false`. No actor, attribute writer, AI, RNG, modifier, scaling, damage or transaction is executed.

Two real source edge cases are now visible instead of silently normalized:

- Six `内功防御` cells authored as **99000** narrow to template WORD **33464**, then sign-extend to **−32072** as the argument to attribute **0x1a**. This is a source call operand, **not proof that effective defense is negative**.
- `东方不败`, physical line4948, authors HP **50000000000**. This exceeds the existing signed-int32 projection domain. The parsed value, template bit pattern and HP initialization arguments all remain **unknown**, not zero or fallback1. No platform-specific overflow behavior is invented.

## Source provenance and bounded evidence

Original repository/revision: `balbalbal-tech/gs` at `5988037fa7f800370581c30c23d3b12a37655a9c`.

- `settings/npcs.txt` retained source SHA256: `914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47`.
- Authenticated derived ELF SHA256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
- Producer FDE: `[0x5f6eec,0x5f7db2)`.
- Conditional initialization FDE: `[0x5ad3f6,0x5ae3ed)`.

`native-pins.json` records six exact windows, containing-FDE hashes and eight exact direct calls to `0x60abe0`. Four assembly files are reproducible with the supplied static pin script; nearest-symbol labels are stripped. Only bytes, ELF metadata and disassembly were read. No original executable or Lua was run.

## Exact field widths and consumers

The following columns are **one-based**, while the API's `Field.ColumnIndex` remains zero-based.

| Column/header | Producer | Template storage | Conditional constructor operand |
|---|---|---|---|
| 5 `生命` | numeric getter call `0x5f71db` | DWORD `+0x48` | positive seed, otherwise constant1, for actor DWORD `+0x1808` and mode0 attribute1/2 call arguments |
| 40 `等级` | numeric getter call `0x5f78a6` | DWORD `+0x5c` | low WORD for actor `+0xd6`, **only on the observed actor-kind !=5 branch** |
| 19 `物理防御` | WORD store `0x5f7515` | WORD `+0x72` | signed WORD → mode0 attribute `0x1b`, call `0x5ad7ee` |
| 20 `物理防御百分数` | WORD store `0x5f7557` | WORD `+0x74` | signed WORD → mode0 attribute `0x9e`, call `0x5ad816` |
| 21 `内功防御` | WORD store `0x5f7599` | WORD `+0x76` | signed WORD → mode0 attribute `0x1a`, call `0x5ad851` |
| 22 `内功防御百分数` | WORD store `0x5f75db` | WORD `+0x78` | signed WORD → mode0 attribute `0x9d`, call `0x5ad879` |

All six numeric getters supply default0. For HP/level, the getter writes directly into the native template DWORD; the API does **not** prematurely narrow that field to WORD. Level's later actor WORD is separately represented. Blank level therefore has parsed/template0 and conditional lowWORD0 in this source-only view; the distinct stationary-planning policy's minimum1 is not imported as a supposed native rule.

### HP branch, repeated reads and fallback

`0x5ad715` reads template DWORD `+0x48` and the source tests signed `>0`. Positive continuation rereads the template field separately for the direct actor store and each attribute call:

- direct store: `0x5ad727` → actor DWORD `+0x1808`;
- attribute1/mode0 call: `0x5ad74e`;
- attribute2/mode0 call: `0x5ad774`.

The nonpositive branch writes/passes literal1 at direct store `0x5ad77f`, attribute1 call `0x5ad7a5`, and attribute2 call `0x5ad7c6`.

The API is a source declaration projection, **not a simulation of those repeated reads**. `InitialArgumentAssumption` explicitly requires reaching each native window and each template read observing the retained source seed. It does not assert actual template stability, native execution, successful `0x60abe0` mutation or current/max HP. Unknown parsed HP does not satisfy the nonpositive test and is never supplied as fallback1.

### Level's constructor gate is an actor observation, not the template kind

At `0x5ad5a6–0x5ad5af`, the source reads actor `+0x15c`, compares with5 and branches around the level store when equal. On the other path, `0x5ad5e7` reads the full DWORD from template `+0x5c`; `0x5ad5f0` stores its low WORD at actor `+0xd6`.

`LevelStoreArgument.Condition` preserves this gate. A source row does not supply the observed actor kind, establish that the gate passed, determine any missing actor state or become an enemy/faction classification. The stored actor WORD is exposed as a bit pattern, not a claimed current level, signed getter result or level-scaling policy.

### Four defense operands reuse existing arithmetic

The implementation calls the unchanged `Jianxia2.Shared.SourceNpcDefenseInitialWrites.Project` and preserves its four attribute IDs and signed-WORD conversion. Unsupported individual fields remain null; internal placeholders do not escape as argument0 and do not suppress independent known fields.

Additional constructor cache writes (`+0x1820`, `+0x181c`, packed `+0x1822`) are not part of this cohort. Neither the values written by `0x60abe0`, later attribute recalculation, percentages as damage formulas, nor buffs/modifiers are inferred from these call arguments.

The six actual narrowed/signed examples are physical lines1272 (`杨延德`),1274 (`唐喜`),1275 (`黄正一`),1276 (`古墨`),4803 (`兰花BOSS`) and4804 (`英子BOSS`), all in zero-based column20. Their raw99000 remains unchanged; template33464 and call argument−32072 remain separate.

## Parsing, identity and boundaries

The unchanged `SourceMonsterSkillReferenceReader.ReadInteger` provides the source-pinned numeric-getter subset: at most31 copied characters before `atoi`, ASCII/no NUL, raw length≤4096, signed-int32 parsed prefix. Unsupported text/overflow remains unknown. The combat adapter consumes its **pre-narrowing** integer; the helper's temporary16-bit storage projection is discarded, then this view applies the independently proven actual template width. No second parser or expanded acceptance domain is introduced.

`ReadTemplate` uses the existing strict imported bundle and marks `ImportedRowOwnershipChecked=true`. `ReadLexical` is explicitly unauthenticated, marks false, reprojects raw cells and ignores caller-supplied integer annotations. All lists are immutable snapshots. Exact row identity remains `npcs:<table SHA>:<physical line>:<raw row SHA>`. It is not a placement origin, actor ID, client model or live admission token. Descriptive/empty-name source rows remain in the catalog without claiming native loader insertion.

Still unavailable: native template lookup/selection and load success, initialization reachability, actual repeated template reads, observed actor-kind gate, attribute-writer effects/results, current health/level/defense, level scaling, modifier ordering and damage. Packed attack-range/XP/random paths are deliberately excluded rather than assigned guessed semantics.

## Verification

Actual isolated Host against real existing project-reference outputs, no stubs: **0 warnings / 0 errors**. Dedicated checker: **0 warnings / 0 errors**, checked arithmetic enabled.

The necessary configuration-integrity pass covers every authenticated source row and the new fields only:

- **4,952** imported rows / **29,712** field projections.
- **222,992** assertions, including21 synthetic parser/width/fallback cases, partial unknown preservation, exact source keys, headers and immutable collections.
- **9,273** empty/default-zero fields; **1** unsupported HP overflow.
- **1,283** known nonpositive HP seeds; these are conditional fallback descriptors, not a count of actors.
- No actual-corpus level WORD truncations; six defense WORD truncations/signed-negative arguments.
- Independent Python/C# digest: `8288e531ecfe9abc3a8cf2a55fc87a1774bd9e3ded59fa6185ca0ef5a35f5697`.
- All five generated static-evidence files reproduced byte-identically.

```sh
dotnet build tools/source-monster-combat-seed-check/SourceMonsterCombatSeedCheck.csproj -c Release -m:1 -p:UseSharedCompilation=false
dotnet tools/source-monster-combat-seed-check/bin/Release/net8.0/SourceMonsterCombatSeedCheck.dll /absolute/npcs.original.txt /absolute/config-root
python3 tools/source-monster-combat-seed-check/audit_source.py /absolute/npcs.original.txt checker-result.json
python3 tools/source-monster-combat-seed-check/pin_native.py /path/to/authenticated-derived-ELF /separate/evidence-output
```

Not run: broad regressions, unchanged selector/caller or earlier seed audits, Host startup, original GS/Lua, actor/attribute operations, gameplay or GPU tests. No shared mirror or Git writes. No dependency on the previous five-seed production file; it remains frozen.

Possible later query exposure: a separate `npc/combat-seeds` view calling `SourceMonsterCombatSeeds.ReadTemplate` with the existing exact template key and authenticated catalog. Do not expose it as `npc-placement` or convert it into live combat stats. No unified-query API or pin is changed by this packet.

# NPC template native seeds and initialization dispatch

## Scope

`SourceMonsterTemplateSeeds` adds five source-backed, read-only numeric projections. `SourceMonsterAiInitializationPolicy` adds independent address-local initialization branch descriptors. No existing reader, shared mirror, unified query, runtime or selector is changed.

The main closed gap is **AI-processing interval is not the caller's attack interval operand**: one-based NPC column25 seeds actor `+0xf14`, while column43 (`攻击速度`) seeds `+0xf18`. The already-published caller reads `+0xf18` twice. **2,716** of the pinned source rows have different projected values. Neither initial value is substituted for the caller's explicit current-state observations.

All outputs keep `RuntimeEnabled=false`. Seeds keep `CurrentActorValuesAvailable=false` and `OriginalTemplateLoadingEstablished=false`; branch descriptors keep `InvocationOrAdmissionEstablished=false`. This work does not create an actor, resolve/allocate/attach AI, read current state, own RNG, run callbacks, execute Lua, issue commands or establish natural-loop invocation.

Source: `balbalbal-tech/gs`, revision `5988037fa7f800370581c30c23d3b12a37655a9c`. Original NPC table SHA256 `914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47`; authenticated derived ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Original bytes were only read, hashed and disassembled.

## Five source-to-consumer links

Columns below are **one-based**; API `Field.ColumnIndex` is zero-based. All five numeric-column getter calls supply default0 and store the indicated low bits. The documented consumer is conditional on native initialization reaching that window; it is not evidence that any current actor was initialized or has the value.

| Source column/header | Producer store | Template storage | Conditional consumer |
|---|---|---|---|
| 2 `Npc类型` | `0x5f711c` | BYTE `+0x44` | zero-extended into actor DWORD `+0x15c` at `0x5ad588`, only on the negative observed actor `+0x1840` branch |
| 23 `视野` | `0x5f761d` | WORD `+0x7a` | sign-extended into actor DWORD `+0xf10` at `0x5adafc` |
| 24 `AI类型` | `0x5f765f` | WORD `+0x7c` | sign-extended switch operand at `0x5add90`; **not an actor field write** |
| 25 `AI处理时间间隔(游戏祯数)` | `0x5f76a1` | WORD `+0x7e` | sign-extended into actor DWORD `+0xf14` at `0x5adb11` |
| 43 `攻击速度` | `0x5f795b` | WORD `+0x58` | sign-extended into actor DWORD `+0xf18` at `0x5ae059` |

Producer windows belong to FDE `[0x5f6eec,0x5f7db2)`; consumer windows belong to `[0x5ad3f6,0x5ae3ed)`. `native-pins.json` includes exact window/containing-FDE hashes, jump-table bytes, exact registry-immediate/direct-call bytes, the numeric getter vtable entry, and the global relocation. The allocation call target has exact-address `_Znwm`/`_Znam` symbols, not a nearest-symbol-label inference. Nearest-symbol disassembly labels are removed from the retained assembly.

The existing `SourceMonsterSkillReferenceReader.ReadInteger` remains the only numeric parser used. Its source-pinned KTabFile getter (`vtable+0x50 → 0xf5afd8`, cell copy `0xf5b6f0`) copies at most31 bytes before `atoi`. Its deliberate NEW projection domain is ASCII/no NUL, at most4096 raw characters, representable signed int32 parsed prefix. Empty cells default0. Unsupported raw text stays unknown; this is **not** an original loader rejection rule. Parsed integer, stored low bits and signed/unsigned consumer operand remain separate.

Seven values remain unsupported because the raw descriptive cells contain Chinese text: two `Npc类型` cells on physical lines2/3 and five `AI类型` cells on lines2–6. Even if a leading ASCII digit is present, the existing bounded parser does not silently broaden its accepted domain. The catalog includes descriptive/empty-name rows as source evidence; source catalog inclusion does not assert native insertion. Loader name eligibility and actual manager selection are outside this API.

`ReadTemplate(configuration, exactSourceRowId)` uses the strict imported bundle and records `ImportedRowOwnershipChecked=true`. `ReadLexical(behavior)` records false, reprojects raw text afresh and does not trust caller-provided `IntegerValue`. It is deliberately not source authentication. Both retain original field keys, raw values and headers; their result lists are immutable snapshots.

Template identity is the complete `npcs:<table SHA>:<physical line>:<raw row SHA>` key. It is never a placement origin, client/model identifier, live actor ID or faction/enemy classification. The kind column alone does not identify an enemy.

## Address-local initialization dispatch

`InspectLocalDispatch` represents only scalar branches beginning `0x5add51`. Local reachability is an explicit nullable observation. Actor `+0x1840>=0` skips this binding block; it does not prove anything about the rest of initialization or an existing binding.

On a negative actor `+0x1840`, the source separately reads actor `+0x15c`:

1. First read at `0x5add67`: if negative, skip the upper-bound read.
2. Otherwise read again at `0x5add79`: if <=4, enter the signed template-WORD switch.
3. The other branch separately reads at `0x5adfee`: value6 requests registry index0; other values reach the explicit-null binding boundary.

All three reads are separate API parameters. No stability assumption collapses them, and no template kind seed supplies a missing actor observation. Unknown required observations stop at their first boundary; unnecessary observations are not requested.

`InspectTableAi` is also available independently as a conditional switch descriptor. It does **not** establish the outer actor gates. The source sign-extends the template WORD, then uses unsigned `>8` to choose the default. Negative values therefore select default, not a negative jump-table index.

| Signed table AI | Jump-table target | First modeled boundary |
|---:|---|---|
| 0 | `0x5adfca` | explicit-null pointer passed to `0x58b1bc` at `0x5adfe1`, call unexecuted |
| 1 | `0x5addbe` | registry lookup index1, call `0x5addd1` |
| 2 | `0x5addf6` | registry lookup index5, call `0x5ade09` |
| 3 | `0x5ade2e` | registry lookup index6, call `0x5ade41` |
| 4 | `0x5ade66` | registry lookup index4, call `0x5ade79` |
| 5 | `0x5ade9e` | registry lookup index3, call `0x5adeb1`; existing table5 mapping preserved |
| 6 | `0x5aded6` | registry lookup index7, call `0x5adee9` |
| 7 | `0x5adf19` | registry lookup index10, call `0x5adf2c` |
| 8 | `0x5adf51` | **allocation boundary** `0x5adf56`; registry22 is only documented as later continuation |
| negative or >8 | default | explicit-null binding boundary `0x5adfe1` |

The nine-entry relative jump table starts at `0x13876f0`. `0x4f2eee` checks the registry receiver then reads `registry[index]`; the caller passes `g_GlobalVariable+0x1308e8`. The actual pointer can be null and is **not resolved by this API**. Registry numbers are not table-AI numbers, class identities, capabilities or success results.

For table6, the later source writes actor byte `+0x18f2=1` after the binding call. For table8, the source requests0x88 bytes, calls `0x5d7716`, writes actor pointer `+0x1a28`, then looks up registry22 and calls the binder. Those effects are neither executed nor treated as successful. Allocation exceptions/constructor behavior and actual ownership remain outside the projection. Table8's `RegistryIndex` is null; only `LaterRegistryIndexAfterAllocation=22` is documentary.

The pinned corpus contains known table-AI counts: 0:1546, 1:24, 2:183, 3:18, 4:17, 5:3030, 6:22, 32:107; five descriptive AI cells are unsupported. The107 table-AI32 rows would take default **only if** the outer branch reaches the switch. No runtime attachment or enemy conclusion is inferred from that count.

## Verification and reproduction

- Actual isolated Host compiled against real existing project-reference outputs, no stubs: **0 warnings / 0 errors**. The checker also compiled with checked arithmetic and zero warnings/errors.
- Necessary configuration integrity only: all **4,952** authenticated imported rows, **24,760** fields; **344,424** assertions including all **65,536** signed-WORD switch inputs and **4,096** local branch combinations, unknown/read-order boundaries, parser/narrowing boundaries and immutable outputs.
- **6,147** empty/default-zero cells, **7** unsupported cells; no pinned-corpus narrowing or sign-change values. Synthetic cases explicitly exercise both.
- Independent Python and C# projection digest: `33150cd9d0b293881832726654bd94c3a7b54683e289ba0fc4cd5bfbd1102756`.
- Existing selector/caller, broad regressions, Host startup, original GS/Lua and gameplay/GPU tests were **not run**. No parent/shared file or Git writes.

```sh
dotnet build tools/source-monster-template-seed-check/SourceMonsterTemplateSeedCheck.csproj -c Release -m:1 -p:UseSharedCompilation=false
dotnet tools/source-monster-template-seed-check/bin/Release/net8.0/SourceMonsterTemplateSeedCheck.dll /absolute/npcs.original.txt /absolute/config-root
python3 tools/source-monster-template-seed-check/audit_source.py /absolute/npcs.original.txt checker-result.json
python3 tools/source-monster-template-seed-check/pin_native.py /path/to/authenticated-derived-ELF /separate/evidence-output
```

Suggested future unified-query view: `npc --view native-seeds`, calling `SourceMonsterTemplateSeeds.ReadTemplate` with the existing exact row key and already authenticated bundle. Keep it in the **NPC template namespace**, not `npc-placement`; do not call `InspectLocalDispatch` with invented actor observations. No existing query pin/API changed here.

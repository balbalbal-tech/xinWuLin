# Five existing L1 child providers consume pinned source configuration

Jiaye **179 / 180**, Weituo **182**, and Wenshu **184 / 185** no longer rebuild their scalar/magic fields from parallel numeric literals. The existing providers now consume a **5,327-byte sealed embedded snapshot** through the same pure child-row factory already used by Luohan 177/178. This removes the last five duplicated child-stage row declarations in that provider family. It does not admit a new skill, source level, ownership, effect, target, runtime-cost row, or gameplay path.

## Actual source and narrow level domain

Original GS commit: `5988037fa7f800370581c30c23d3b12a37655a9c`. `source-evidence.json` records all five exact script paths, Git blobs, SHA-256 values, byte counts, relevant authored lines, and master-row identities. Every original byte input passed SHA-256 **and Git blob** checks. The existing project's bounded literal reader reproduces all **21 records** by statically interpreting literal configuration, without running the original Lua or GS.

| Source ID | Original maximum (metadata only) | Consumed level | Sub P / F | Persist raw | Damage X / PB / PX | Fetter Z / PX |
|---|---:|---:|---|---:|---|---|
| 179 | 7 | 1 | 0 / 0 | 2 | 75 / 20 / 100 | 1 / 25 |
| 180 | 7 | 1 | legacy 0 / 0 | 2 | 105 / 0 / 100 | 0 / 100 |
| 182 | 9 | 1 | 0 / 0 | 1 | 80 / 20 / 100 | 1 / 10 |
| 184 | 9 | 1 | 0 / 0 | 2 | 70 / 20 / 100 | 1 / 20 |
| 185 | 9 | 1 | legacy 0 / 0 | 2 | 120 / 0 / 100 | 0 / 100 |

The original helper's `GetSkillLevelData` at lines 187–237 is controlling for record construction. It preserves factor order A..F, M, X, Y, Z, PA..PX; absent magic factors use the helper's declared zero defaults except PD/PX=100. Thus 180/185 retain an authored `state_fetter` record with Z=0 and PX=100; the record is not deleted, reclassified, or treated as native proof that a state is applied. Those scripts omit subskill P/F records, so the row factory's prior explicit zero values remain legacy behavior—not newly inferred native defaults.

The source maxima remain **7 / 9**, while the new snapshot contains exactly **one level per source**. The old provider guards and errors remain verbatim. The new snapshot binder independently rejects all other IDs and levels. ID 183's separate alias to the root script is not added or substituted.

## Binding and retained boundaries

`SourceExistingChildL1Snapshot` verifies its exact SHA-256 before parsing, has a 16 KiB input ceiling, validates the five source identities and L1-only shape, and returns detached immutable values. Its binder joins every row's ID, original source line, raw-row SHA-256, literal script path and maximum with the existing sealed embedded master coverage. Missing/corrupt input fails closed; no fallback to literals is retained.

`SourceChildStageParameters` recognizes the five additional IDs' exact existing shapes, reusing the original scalar/vector compiler. The old Luohan snapshot loader, 177/178 identity gates and levels 1–7 are byte-unchanged. Their original sealed resource is untouched.

Range, UseAR and missile wait continue through the existing sealed table reader. Burst=0, next-wait=0 and missile-count=1 remain the child factory's explicit legacy values. No blank-cell/default behavior is generalized. Provider arithmetic, selection RNG order, clocks (including Jiaye's explicit NEW millisecond clock), ownership/registry topology, costs and save/receipt identities remain unchanged. Fuhu 46's different root/magic shape is not silently passed through this child compiler.

The V1–V4 literal artifacts, unified query and optional table-default diagnostics are untouched, as are 19 unsupported unique-script levels, 19 missing-exact-path rows and five null original maxima. This snapshot is a consumed configuration closure for existing provider rows, not a change in their source-readability totals.

## Focused verification

```sh
dotnet run --project tools/existing-child-l1-parameter-integrity/ExistingChildL1ParameterIntegrity.csproj -c Release -- <repository-root>
```

The tool accepts either the published canonical batch-02 source bundle or its `.gz` form (the optional second argument supplies an explicit materialized bundle path). It verifies original master/helper/script bytes, matches all five original table rows against the embedded catalog, statically reproduces 21 records, and calls the actual production binder/factory. All five complete rows and serialized JSON bytes equal frozen pre-change provider expressions. The 14 prior Luohan rows remain unchanged; 89 malformed/seal/domain cases reject. The tool links production classes directly, without Host/signature stubs.

Standalone compilation passed with zero warnings/errors. Actual isolated Host compilation is recorded in the handoff manifest; no Host entry point, cast, RNG, gameplay, Unity/GPU, listener, or original executable/Lua ran. The new resource requires one explicit `ConfiguredChildLevels.ExistingL1` EmbeddedResource line in the Host project. Publication/integration and configuration preflight source-lock updates remain parent-owned.

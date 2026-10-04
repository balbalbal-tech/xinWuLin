# NPC template first integer field

This is a finite executable extension of the owned template **fragment**. The new API reads source column 2 with the already published Tab integer getter, default 0, then stores the low byte at template offset `+0x44`. Its source continuation is **0x5f7122**, before column 3. The existing name/row-only 4096 and 8192 APIs retain their behavior.

## Executable API and state

`New_NpcTemplateQueryFragment.New_ImportFirstIntegerFragment8192(bytes, ConfirmedPlainBytes, limits)` privately creates the same concrete query owner, private NEW RB index, copied values, and owned zero fallback as the previous fragment. There is no caller-provided initialized flag, callback, candidate value or writable template state.

For each source-name-qualified row, in order:

1. Read column 1 with the source 128-byte string buffer semantics; retain the existing empty/overlong-name guards, original byte-name hash and row provenance
2. Execute `Recovered_GetInteger(row, 2, 0)`; ignore its returned status as the source does and truncate its output to a byte, without a gameplay-range clamp
3. Apply first-value selection within this explicitly partial imported container, including parsing duplicate rows before deciding to retain the earlier value
4. For a new key, copy row/name and this one known byte through the already proved pair-copy operations into the actual held value, then publish its private index entry

The new byte is not a sidecar that disagrees with `Value.ReadByte`, `CopySourceObservations` or repeated lookup. All those read the same held storage. `FirstIntegerFieldAvailable` and `FirstIntegerContinuationAddress` describe this import boundary. The old APIs report false/null and leave `+0x44` unknown.

Each imported value has exactly **69 known bytes**: row/name `[0,0x44)` plus byte `0x44`. The other **295 bytes within the represented 364-byte value** remain unmodeled. This is not a claim about native padding or `sizeof`. In particular, a DWORD read beginning at `+0x44` remains unknown because the following three bytes are unknown. The specific separately owned source fallback is still all-zero, and all misses return that same object with `FoundInFragment=false`.

`OriginalLoaderCompleted`, `OriginalGlobalStartupCompleted` and `FullTemplateFieldsAvailable` stay false. The real source map insertion at `0x5f7d16` has **not** been reached. This private partial-container import is a NEW controlled operation; it does not bypass the pending source continuation or authenticate/activate an NPC. No root, pool, world, template-application or network path is changed.

## Exact source order and next boundaries

The whole loader-like function is bounded by its FDE at `0x5f6eec..0x5f7db2`. Its actual method name is not established; nearest-symbol labels in disassembly are not names for it. `0x4bab46` merely returns the held table pointer. The actual KTab vtable `+0x50` entry resolves to `0xf5afd8`, the already published integer getter.

The following first twelve calls were audited. **Only the first is implemented by the new entry point.** All defaults are 0 and no return-status branch occurs between each getter and output assignment.

| Order | Column | Template offset | Store width | Getter call | Local store |
|---:|---:|---:|---:|---:|---:|
| 1 | 2 | 0x44 | byte | 0x5f7114 | 0x5f711c |
| 2 | 3 | 0x4c | byte | 0x5f7155 | 0x5f715d |
| 3 | 4 | 0x4d | byte | 0x5f7196 | 0x5f719e |
| 4 | 5 | 0x48 | DWORD | 0x5f71db | getter output pointer |
| 5 | 6 | 0x4e | byte | 0x5f7210 | 0x5f7218 |
| 6 | 7 | 0x4f | byte | 0x5f7251 | 0x5f7259 |
| 7 | 8 | 0x50 | byte | 0x5f7292 | 0x5f729a |
| 8 | 9 | 0x51 | byte | 0x5f72d3 | 0x5f72db |
| 9 | 10 | 0x54 | DWORD | 0x5f7318 | getter output pointer |
| 10 | 13 | 0x60 | WORD | 0x5f734d | 0x5f7355 |
| 11 | 14 | 0x62 | WORD | 0x5f738f | 0x5f7397 |
| 12 | 15 | 0x64 | WORD | 0x5f73d1 | 0x5f73d9 |

The next source call after the implemented boundary is column 3 at `0x5f7155`. After the twelve-call inventory, column 16 is read as a string at `0x5f741b`, followed by the unclosed `0x4b3a3a` parser at `0x5f7431`. That parser includes `strcpy`, semicolon handling and imported `atoi`. It is not silently replaced with a resource lookup or hash.

The local later destination inventory does not overlap these 21 early integer bytes. That local write-set fact does **not** prove every unclosed callee's complete side effects or make early observations final template values. The temporary `memset(0,0x16c)` at `0x5f6fda` is deliberately not imported as knowledge for later unclosed fields.

## Real input results and the scope correction

The two complete original inputs are tested without deleting, changing, filtering out eligible rows, or clamping data:

- Pack `settings_s.pak` SHA-256 `3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0`; own managed package reader produces `\settings\npcs.txt`, SHA-256 `2d61bb7a0cddbacbc56c52c9dc8982565e6442e7535e544da6412a59b5f2196a`
- Loose `npcs.txt` SHA-256 `914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47`

The implemented first-field entry imports the full Pack **3,811 distinct keys** and full loose **4,672 distinct keys**. It makes column-2 calls on all 3,855 / 4,945 qualified name rows, respectively, including duplicates. Defaults are used on 3 / 247 such calls. The same held value retains the first row/name/byte at a repeated hash.

A separate test audits all twelve columns directly through the unchanged getter: 46,260 Pack calls and 59,340 loose calls. It exposes the concrete reasons the attempted larger group was narrowed before publication:

- Pack row 6, name byte `31` (ASCII `1`), columns 3 and 4 contain `34 3d 48 e1 61`. The name guard accepts this row. The conservative ASCII-only getter refuses the high-byte suffix; the earlier source column is 3. The high byte lies after ASCII `=`, so this is a known limitation of our current getter domain, not evidence that the original GS necessarily failed or that the source cannot be decoded
- Loose row 4948, column 5 is exactly `50000000000`, outside the published signed32 parser domain. It is not changed, discarded or silently converted into an alleged original HP value

The attempted twelve-column import first failed at those cells, before returning a usable owner. That attempted entry point is **not shipped**. The currently tested API only imports the completed first field. Numeric suffix/overflow semantics require a separate source/runtime-contract task before extending the held state. Tests retain these unsupported cells as explicit diagnostics, not assertions that the whole native getter returned an error.

## NEW safety, ownership and failure boundaries

The managed query uses the previous explicit 8192 profile and logical value/index budgets. Its old 4096 limits, private tree implementation, native-allocation boundary and scalar-copy rules are unchanged. Accounting remains requested logical held storage, not CLR heap estimates. CLR allocation, imported native allocation hooks, native unwind and original loader cleanup are not claimed equivalent.

New getter-domain refusal returns no owner and performs normal bounded owner cleanup. The result includes the row/column, NEW reason, underlying raw-cell status and cleanup accounting. The raw-cell status 1 is not a successful complete native integer-getter return. Refusal on a duplicate row is not swallowed. Value/index allocation failures, exact budgets, immutable input/output, same-node lookup, wrong-owner access, double disposal and use-after-release remain tested. Actual CLR OOM does not acquire a newly invented strong cleanup/receipt guarantee.

## Reproduction and integration

Baseline: published `69c78da01353c67fbccad39e51e192994b7f0b52`.

Only existing shared file changed:

`server/GS/NpcTemplateQuery/New_NpcTemplateQueryFragment.cs`

Its before/after hashes and exact diff are in `evidence/shared-delta.json` and `evidence/query.cs.diff`; the full before bytes are retained. The numeric getter, tree and node sources are exact pinned dependencies. The independently published INI addition is tracked in `evidence/dependency-upgrade.json`; it is only an input dependency, never a shared source shipped by this slice. Its exact earlier bytes are retained so historical builds still use the 69c78da baseline. No parent server project or runtime startup is modified.

```sh
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
python -B tools/gs_template_initial_integers/run_checks.py \
  --dependency-root "$GS_REPO" --elf "$GS_ELF" \
  --settings "$GS_SETTINGS_PAK" --loose-npcs "$GS_LOOSE_NPCS"
```

The verifier only reads ELF bytes, decodes instructions, and performs bounded symbolic argument/write checks. It never executes or emulates original code. The preparation tool checks all baseline bytes before creating private historical/current dependency trees under root `runtime`; tests and output never enter the server's source glob. It rejects any unapproved additional source change.

The unchanged old Query, Capacity and Tab C# test files run in Debug and Release against both exact before and current assemblies. Historical manifests are retained as history, not rewritten to erase previous hashes. A historical checker that pins the older shared source is expected to reject the current additive source; exact before-byte preservation plus the new one-file overlay contract distinguish those claims.

All code execution is our own managed code and tests. No original GS, native library, Lua, credentials, worlddb or derived Unity table is used.

## Frozen validation

- Debug and Release: **17 scenarios / 2,718,597 assertions each**
- **19** independent static/negative-delta tests
- Unchanged old Query **18 / 26,141**, Capacity **11 / 4,063,518**, Tab **14 / 39,023**, each in both configurations against historical and current assemblies
- Final current-combination rerun uses the independently published INI dependency `087212d3f55b433747ea8f3fd9f6c5a556489e52`; historical before-byte results remain separate
- Every reported build completed with zero warnings/errors; detailed compact logs are in `evidence/validation.txt` and `evidence/historical-validation.txt`

The sole shared source after SHA-256 is `56d3ffc059fcc07d0b3923c8bf23d99123a5a71522d1ad3caeb97b194d16d4b9`; before SHA-256 is `100cb9d2201b75830842ba4822a9da77819602a45c179824b1ee3fe6920341d9`.

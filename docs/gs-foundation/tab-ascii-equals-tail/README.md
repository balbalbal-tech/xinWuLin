# NEW Tab ASCII-digits / equals-tail compatibility entry

This independently named entry adds one deliberately narrow managed conversion domain. It is **not recovery of the original deployed libc**. The strict `Recovered_GetInteger` implementation remains byte-for-byte unchanged.

## API

```csharp
New_TabReferenceIntegerResult KTabFile.New_GetIntegerWithAsciiEqualsTail(
    int row, int column, int defaultValue);
```

The readonly result contains `CellStatus`, `Value` and `Route`:

- `ExistingStrictGetter`: every actually observed byte is ASCII. The method invokes the unchanged strict getter and preserves its status/default/value/error behavior
- `NewAsciiDigitEqualsTail`: the observed cell contains a high byte, begins at byte zero with one or more ASCII digits, and the first following byte is exactly ASCII `=`. Only those digits are converted; the observed suffix after `=` is ignored

The route is explicit conversion provenance. Neither route means a native function was executed, a template is ready, or a caller has any entity authority. `CellStatus` describes the cell observation, not a recovered original-libc return.

Both routes observe the existing fixed 32-byte-buffer contract: at most **31 logical data bytes**. Classification occurs only after that truncation. A high byte at source byte index 31 is outside the observation and does not enable the new route. The immutable table permits the intentional second observation when delegating to the old strict getter; this wrapper does not claim to reproduce original instruction counts or buffer-write footprints.

## Supported and rejected boundaries

Examples below refer to the observed bytes, not a Unicode-decoded string:

- `34 3d 48 e1 61` becomes 4 through `NewAsciiDigitEqualsTail`
- `0=...` and leading ASCII zero digits are permitted, within signed32 range
- With observed high bytes, leading whitespace, a plus/minus sign, a high byte before `=`, no initial digit, or a different first terminator remains rejected
- Pure ASCII signed/whitespace inputs retain whatever the old strict getter already supports. There is no expansion of signed or locale-sensitive high-byte parsing
- `2147483648=...` and `50000000000=...` remain rejected. Pure ASCII `50000000000` also remains rejected through the old strict route
- Other ASCII terminators are deliberately not generalized. For example `4x=<high byte>` and `4 <high byte>` are still refused

The new route passes only the already recognized digits to the unchanged bounded signed32 parser. It does not guess libc `long` narrowing, change HP, clamp source values, set locale, change the source table, or execute the rest of the NPC loader.

Rejected readable cells retain `Recovered_TabIntegerDomainException.SourceCellStatus == 1` with `NonAsciiBuffer` or `SignedDecimalOverflow`. An exception has no completed native-getter return/output claim. No output pointer or mutable output object is exposed; results are owned value types.

## Actual source evidence

The separate [atoi / locale audit](../atoi-runtime-contract/README.md), published as `06532a64ea8c2d4ad998d7ac2a847cb1180c1ec1`, records the original unresolved import and runtime-locale boundary. GNU reference material supports initial decimal-prefix parsing, but it does not identify the old GS runtime. This limited NEW policy was chosen explicitly rather than silently relabeling a reference implementation as the original library.

Real fixtures are unchanged:

- Original Pack package SHA-256 `3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0`; extracted `settings/npcs.txt` SHA-256 `2d61bb7a0cddbacbc56c52c9dc8982565e6442e7535e544da6412a59b5f2196a`
- Original loose `npcs.txt` SHA-256 `914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47`

For each name-qualified row, tests call the getter directly for columns 2–10 and 13–15. Pack has **46,260 diagnostic calls**; only row 6 columns 3 and 4 use the new route, each yielding 4 from exact bytes `34 3d 48 e1 61`. The strict getter still rejects both cells. Loose has **59,340 diagnostic calls**, no uses of the new route, and its one known overflow at **row 4948 column 5, `50000000000`**, remains rejected.

These are getter diagnostics. **No twelve-column template importer is added.** The existing first-field template import is rerun unchanged and still knows only its published first-field prefix.

## Exact shared delta and compatibility bridge

Only `server/GS/Configuration/KTabFile.cs` is changed. Before SHA-256:

`10d452271091e10eb580d31321f4a938656bb056b132ba6d028a3d6999a26d4d`

After SHA-256:

`78ac8cde59d278f823709b9b2ca2ff6e94db40fc969d7f5012f6a4042799e1a2`

The new method and result/route types are marked additions. Removing exactly those two additions must reproduce the complete before file byte for byte. The exact diff and before copy are retained. KIniFile, Recovered_ByteContract, template query, General rule, projects and original test assertions are unmodified dependencies.

The test dependency baseline is published `2b0247815ca27d89ee9970692a6312fc0f35fa12`; all 30 required source/test bytes were independently checked against that Git tree. The original start baseline `b6a4c200d2c6393c7ba38bce0b3e579b9a4d93eb` is retained in provenance. Its KTab before bytes are identical.

The already published General manifest still pins the old strict KTab source. It is preserved unchanged as historical evidence, not rewritten to accept this delta. Our bridge checks the exact before file and one permitted additive after file, then runs the **unmodified General C# tests against both historical and current assemblies in Debug and Release**. The same two-assembly/two-configuration checks cover strict Tab, base Configuration, INI Momentum getters and the first template integer field. Historical strict hash commands are not falsely described as accepting modified current source.

## Reproduction

```sh
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
python -B tools/gs_tab_ascii_equals_tail/run_checks.py \
  --dependency-root "$GS_REPO" \
  --settings "$GS_SETTINGS_PAK" --loose-npcs "$GS_LOOSE_NPCS"
```

The checker validates the one-source delta and exact dependency hashes before preparing private historical/current trees under root `runtime`. Delivery scope comes from `docs/gs-foundation/tab-ascii-equals-tail/FILES.sha256` in an installed checkout, or root `FILES.sha256` in sparse delivery staging. The manifest-selected `server/` payload must be exactly KTab; every selected file hash is checked. Existing unrelated repository files are deliberately outside this delivery scope. It refuses an unapproved additional change to INI, the shared parser, template importer, General module or old tests. SDK output paths are outside server-source globs.

Coverage includes real anomaly cells, all high-byte values 128–255, first-byte/sign/whitespace/terminator refusals, 31-byte truncation boundaries, signed32 overflow, 13,000 randomized independent BigInteger-oracle cases, immutable input/output, repeated/concurrent reads, indices/defaults and explicit route/result shape. Every original assertion in the five old suites is retained.

No original GS/native library/Lua, unknown library download/install, network port, worlddb or deployment credential is involved.

## Frozen results

- New suite: Debug and Release each **16 scenarios / 224,854 assertions**
- Exact-delta / negative checks: **24 passed**
- Historical and current assemblies, each in both configurations: strict Tab **14 / 39,023**; base Configuration **953**; INI Momentum getters **16,731**; first template field **17 / 2,718,597**; General rule **2,373**
- Pack and loose diagnostic counts: **46,260 / 59,340**; only the two exact Pack anomaly cells use the new route; the exact loose overflow remains rejected
- All **22** reported builds: zero warnings and errors

The General historical manifest remains unchanged. The full packaged aggregate was executed after adding its regression. Compact final logs are retained in `evidence/validation.txt`.

## Full-checkout reproduction correction

The first sparse-staging validation passed, but parent reproduction found that the old payload test enumerated every repository `server/**/*.cs` file and incorrectly required the entire checkout to contain only KTab. That assertion was a packaging-test error. Production KTab and all shared dependencies remain unchanged by this correction.

The corrected test validates only the explicit frozen delivery manifest. It rejects an extra production path even when its file hash is correct, a missing KTab entry, duplicate or noncanonical paths, malformed lines, and tampered hashes. A separate case proves that existing unrelated checkout sources are allowed until maliciously added to this delivery. All original shared-source/dependency checks remain intact.

Validation is repeated with the test script's actual `ROOT` inside a complete isolated archive of published checkout `52c9f229018204924e50ea61e6006b64a3247ca2`, overlaid with this exact delivery and the current target server C# snapshot: all **137 paths and bytes** matched (134 non-generated files plus 3 existing generated files). The snapshot is a test-only copy, not additional delivery content. This is distinct from merely using a full checkout as `--dependency-root` while executing a sparse-staging script. See `evidence/validation.txt` for the final run and counts. The installed manifest is not required to describe or hash the rest of the repository.

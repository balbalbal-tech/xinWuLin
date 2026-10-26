# Manifest-group original configuration: literal-only reader

Base published commit: `a09d50d3fa5269a6555d15861471a16699a0139f`. This packet adds one internal API to `TumoSourceConfig`; it does **not** switch consumers, initialize Host, or alter a preflight lock. Integration and caller substitutions belong to the parent task.

```csharp
TumoSourceConfiguration ReadOriginalLiteral(string group, int skillId, int level,
    ReadOnlySpan<byte> functions, ReadOnlySpan<byte> script)
```

## Preserved authority and data domain

The method calls the existing `PrepareGroup` unchanged: exact group/skill membership, declared level, source master-table lookup/path/maximum, original helper and script byte count/SHA-256, and the whole manifest's schema/identity/query-budget validation still gate every read. All eight legacy `Read*` wrappers, their `ReadGroup` VM path, `PrepareDachengOriginal`, manifest loading, and byte-identity code remain byte-for-byte unchanged. Removing the single added method reproduces the complete preimage exactly (SHA-256 `eedaeb2f7ecf16f87bb62bb0a00547bfa8f2a9eccf914a55b32fd412f9958dc7`).

Only verified bytes reach `SourceSkillLiteralReader.ReadLevel`. The existing v4 bounded literal parser reproduces the pinned helper's category order, numeric curves/flooring, magic factors/defaults, and supported named-field semantics. It does not run Lua. No final skill values are hardcoded in the added method. Raw configuration numbers keep signed Int32 support. The existing pure `ReadManaPointCost` is reused with minimum 0 and maximum `int.MaxValue`: missing mana stays null, zero stays zero, and values through 2147483647 remain valid. Negative, malformed, or duplicate mana costs remain rejected; “signed Int32” does not authorize negative mana consumption.

No group membership, source maximum, parsed record, damage/state value or mana cost grants a new runtime level, cast, effect, ownership, or resource admission. No runtime-cost-profile substitution is introduced.

## Query/sentinel capability

`OriginalManaBatch.ReadLevel` queries each category ordinally through its declared budget and must observe the helper's `-1` terminator **within** that budget. Therefore a category with N dense literal records needs N+1 queries: success requires `recordCount < categoryQueryBudget`, not `<=`. The new method checks all six categories in original order and throws `InvalidDataException("mana_source_unterminated")` when no sentinel slot remains.

All 13 current manifest entries pass. Most category budgets are 3. The exact exceptions are Damo source172 BASE budget6 (five records) and Dacheng source30 STATE budget4 (three records). No budget is expanded to the parser's general 64-query limit. `source-authority.json` records every original category count and declaration, including empty categories.

## Deliberate operational difference

This new path has no native Lua availability/load/query requirement. Native-library absence, VM construction, Lua instruction-budget, load, and runtime-query failures are **not** preserved for the new method. The legacy APIs retain that behavior and were not invoked during validation.

The static reader adds `literal_skill_unsupported:*` failures for unsupported executable expressions/trailing code, table/curve shape, numeric domain, or parser limits. It also has its existing helper/byte/level guards. It parses the complete bounded literal input before the per-category sentinel checks, so malformed or over-parser-budget syntax can fail before a category's old query-limit failure. For example, 64 literal category records produce `literal_skill_unsupported:record_shape_or_budget`, while 63 valid records with budget63 produce `mana_source_unterminated`. This is not a claim of identical historical exception order or failure equivalence for arbitrary scripts. Whole-manifest and identity errors precede parsing through unchanged `PrepareGroup`.

## Focused verification, not gameplay

The portable check source-links the actual candidate, current literal reader, current master-table loader and `OriginalManaBatch`, embeds the current master/coverage resources, and references only the immutable managed `Jianxia2.Shared.dll`/`Jianxia2.BusinessScripts.dll` with `Private=false`. No DLL tree is copied. A managed assembly resolver loads those references from the supplied baseline directory. An import resolver rejects any attempted native call; all verified runs report zero imports.

The check covers all 13 original L1 manifests with complete ordered records, master/source provenance, all identity mutations, illegal levels/groups, pure null/zero/full-nonnegative-Int32 cost handling, and `PrepareDachengOriginal`'s defensive budget copy. Separate child processes exercise six independent sentinel boundaries; empty budget1; 63 records/budget64 vs budget63; the parser's 64-record rejection; unsupported expressions/trailing code; actual negative fractional-floor extrapolation and signed Int32 minimum; synthetic cost extremes/duplicates; and malformed manifest budgets/path/level/identity/schema fields. Synthetic fixtures re-pin **only the test executable's isolated manifest**, never production data, and do not claim original-source authority. The real source files are read only.

See `validation.json` for the exact final check count, cases, complete original outputs and execution flags. Successful focused checks are not an actual Host build, deployment, V21 preflight, VM equivalence run, gameplay, RNG, cast/tick, replay, or save test.

Reproduce after integration (existing managed baseline, .NET 8):

```sh
dotnet build tools/group-original-literal-integrity/GroupOriginalLiteralIntegrity.csproj \
  -c Release --disable-build-servers -m:1 \
  -p:BaselineHostDirectory=/absolute/immutable-managed-baseline

dotnet tools/group-original-literal-integrity/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll \
  /absolute/repository /absolute/immutable-managed-baseline
```

For a thin overlay, set `RepositoryRoot` to the shared read-only source mirror and `EditedSourceFile` to the candidate file. Run this test executable serially within its own output directory because isolated child cases temporarily replace, then restore, its local test manifest. Do not run the original Lua APIs as a comparison oracle.

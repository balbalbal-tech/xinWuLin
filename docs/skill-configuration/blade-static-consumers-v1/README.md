# Blade private original-source consumers — static reader v1

## Result and exact scope

Eight existing private consumers now bind exactly nine pinned L1 original-source reads to `TumoSourceConfig.ReadOriginalLiteral`: tumo 2359, wubu 2360, zhanmo 24, ranmu 27, fengmo 25, wuchang 28/1910, damo 31/172. The change affects only those call expressions. `inverse-diff-proof.json` records original/final file identities and exact substitutions; reversing them restores all eight files byte-for-byte.

The portable **focused component** test passes **168 checks**, including **nine complete ordered original configurations** and **90 exact negative error assertions**. Build: **0 warnings / 0 errors**. Native import attempts: **0**; resolvers reject native loads from the managed Host and BusinessScripts assemblies. No legacy VM read, Lua/GS execution, factor evaluation, damage, RNG, cast, receipt, deployment, save or user-computer operation is part of this test.

This is **not actual private-consumer/full-Host acceptance**. The component source-links the static core, literal parser and unchanged typed parsers against an existing immutable managed Host baseline. It does not compile or invoke the complete eight private consumer classes. Actual Host build, consumer binding and V21 preflight remain separate integration gates.

## Evidence and unchanged boundaries

- `focused-results.json` contains all original complete ordered records, hashes and tested exceptions. Expected records are independently transcribed from original literal L1 points and the pinned `skillfunctions.lua` factor ordering/defaults; no VM oracle is used.
- **2359/2360's original `BladeRootFactor.Parse` guard is narrow:** ID/L1/MP and the single damage record/vector. It does not validate every other category. The full ordered-record comparison here is independent test evidence, not a claim that this guard validates the complete sequence.
- The other seven root/continuation validators retain their existing exact complete-sequence checks. Every typed validator body is unchanged. This change neither strengthens nor weakens them.
- 1910/172 keep null cost and existing damage parameter parsing/cap checks. 1910 PB remains 0, not parent PB20. 172 retains all five BASE records and the vertigo PX15 state record. No sibling record is executed.
- The private `Lazy`/dictionary cache shapes, original helper/script paths, groups, IDs, L1 domain, arithmetic/RNG/receipt bodies, post-parse errors and execution admission remain unchanged.
- Native VM-loading failures are intentionally removed from these nine reads and are not claimed as equivalent behavior. New static literal-grammar fences use `literal_skill_unsupported:<reason>`, with existing literal byte/level limits. Manifest category budgets include the terminating sentinel; counts reaching a budget reject `mana_source_unterminated`. Unsupported original syntax must fail closed, never fall back to Lua or a NEW cost tree.
- `source-authority.json` identifies the tested core/parser/typed source, pinned originals, master rows, complete configurations and managed baseline assembly hashes. `scope-proof.json` separates component checks from full Host integration.

## Reproduce

Requires .NET SDK 8 and an existing compatible managed Host baseline with the recorded assemblies (no dependency DLL copy is performed). `RepositoryRoot` is the repository root containing `server-business`, not the tool directory. Pass the same source and baseline directories to both build and execution:

```bash
REPOSITORY_ROOT=/absolute/path/to/repository
BASELINE_HOST_DIRECTORY=/absolute/path/to/immutable/managed-host-output
PROJECT="$REPOSITORY_ROOT/tools/blade-static-consumer-integrity/BladeStaticConsumerIntegrity.csproj"

dotnet build "$PROJECT" -c Release \
  --configfile "$REPOSITORY_ROOT/tools/blade-static-consumer-integrity/NuGet.Config" \
  -p:RepositoryRoot="$REPOSITORY_ROOT" \
  -p:BaselineHostDirectory="$BASELINE_HOST_DIRECTORY"

dotnet "$REPOSITORY_ROOT/tools/blade-static-consumer-integrity/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll" \
  "$REPOSITORY_ROOT" "$BASELINE_HOST_DIRECTORY"
```

`CoreCandidate` defaults to the production `TumoSourceConfig.cs` under `RepositoryRoot`. For an isolated pre-integration candidate, override it explicitly with `-p:CoreCandidate=/absolute/path/to/candidate/TumoSourceConfig.cs`; the recorded candidate SHA-256 is `749cf50a2b352c27cc8cfa379f8e8e9a7d8e5b0d4a5fdc680471acc52f0e40b6`.

The final portable tool was actually built and run with explicit source/baseline directories and this isolated candidate override. It reproduced the prior 168-check result byte-for-byte. Its output/temporary files were kept outside the publication overlay. The project marks baseline references `Private=false`, reads original scripts directly from the source directory, and copies only the small existing source-manifest JSON required by the core's `AppContext.BaseDirectory` contract. No DLL/bin/obj artifacts or copied resource tree belong to this package.

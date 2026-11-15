# Ordinary root-skill range hints (NEW)

The existing selected-target HUD feedback now shows the last confirmed root-skill admission-distance evaluation for learned skills 35/36. This is not cast permission, hit probability, child-stage range or an original-engine distance-unit claim. It does not change targeting, costs, the 32-cast limit, Gas, requests or persisted receipts.

The server captures the original Q16 player/dummy positions and revision/learned-level context alongside the snapshot. Rabbit positions come from the same canonical target directory. The existing WholeInRange integer/float calculation is unchanged. UseRange is read only from an already successfully prepared source-table cache, using the actual learned skill ID/level. Unprepared caches yield unknown; displaying a hint never triggers first-use resource parsing. Casting retains its original strong validation.

RootRanges is an optional top-level wire projection. Its kind/index resolves only within that same parent snapshot, inheriting complete target life references and revisions. Existing target record equality and saved types remain unchanged. Disabled rabbit directories also remove their hints. Business accepts display data only for the current owner, selected life, stopped/saved movement and matching revisions; missing or stale data displays unknown. Selection/UI setter callbacks use current-render fences to avoid continuing a retired update.

Compatibility is one-way: the new Client accepts older replies with RootRanges absent. The old Client uses a strict state-field allowlist and rejects replies containing the new field, so deploy this Client and Server change together. A large reply that happens to omit hints through the size fallback is not an old-Client compatibility guarantee.

At the final Send boundary, only four explicit carriers with non-null hints receive a size check: active state/reply and ordinary-combat state/reply. If the complete serialized payload exceeds 65531 bytes, only RootRanges is omitted. All old fields, events and catalogs remain intact; an oversized original payload still fails through the existing frame encoder. This fallback is not history truncation.

## Verification

Independent source reviews covered provider/cache-only behavior, raw-position capture, target-life/catalog binding, UI lifecycle fences, and wire/persistence separation. Actual bounded csc checks passed with unchanged inputs and empty compiler process groups:

- Shared: 2026-11-15 11:12:29.987032 UTC, 9.353149 s; 292 sources / 459 pins, one existing information diagnostic. Input SHA256 `66ff210783abc6c68bf8ddb21e0ce723b6d1c5b3c2a3a36638594ebcb8e84aea`; DLL `7c8f10530645158cf65901c910588bc6615ad0744858e0d2e1ca58c91e1bd8bf`.
- Online: 11:16:52.977416 UTC, 30.867890 s; 989 sources / 1245 pins, two existing information diagnostics. Input SHA256 `d9778f6325e13fa56f1d26a784afa9daf033a8f7377d4ef3bc52cfc8145ec551`; DLL `4b4244653efa2221d7d4c345d034c972366e0c40b23bf460b8ee6d088ebaf2a7`.
- Client: 11:18:26.630074 UTC, 64.316947 s; 1686 sources / 1859 pins, twelve existing information diagnostics. Input SHA256 `11fe945fbb8e3fc8414c6638d4ea4371cd4e2f6041585d04a38d2d9c3e34e5d0`; DLL `c3a5b0b4c5e4e6325369d6922bfafded1e60d4e44af540eacc4a345d0a17237c`.

All three compiles had zero warnings/errors and empty stderr. Application artifacts were not executed. A separate pure program completed at 11:16:08.418201 UTC in 1.091841 s with compile/check exit 0, 30 passing assertions, unchanged 175 input pins and both process groups empty. It used real Shared serialization/frame encoding, the exact wire helper and text formatter. Its synthetic directories, events and padding exercise four carrier sizes, exact-limit/overflow behavior, preservation of all old fields, missing hints and formatter boundaries. They are not valid full gameplay histories and do not prove full Host/Store, cold-root, live network or native UI behavior. No such applications were run.

## Reusing the small checks

`checks/Program.cs` and `Outer.cs` are the exact pure-check inputs. Outer exposes only the static wire helper, not a Host instance. The small .NET 8 project links only the two production helper files and references an already built matching Shared assembly; it has no Host/Client project reference or Godot dependency. From the repository root, supply an absolute Shared assembly path:

```sh
dotnet run --project docs/recovery/ordinary-skill-range-hints/checks/RangeWireChecks.csproj -p:SharedAssembly=/absolute/path/to/Jianxia2.Shared.dll
```

The supplied Shared assembly must include this change. The standalone project is provided for reuse but was not itself built or run during this validation; the recorded checks used the bounded csc-only-plus-pure-program harness. No private paths, build products or execution logs are included.

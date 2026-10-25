# Reuse one authenticated equipment source snapshot

`ConfiguredEquipmentDirectory.Verify` now loads the six-table `GsFullItemCatalog` once per verification call, then passes that immutable snapshot to all three existing definition chunks and the default grant plan. Previously each of those four checks decoded and authenticated the same six files separately.

`ConfiguredCombatTestItemCatalog.VerifySources(registry, catalog)` requires the exact existing `CanonicalSourceManifestSha256`, then runs the unchanged per-entry tuple/source-cell/raw-row identity verifier, derivation and equality comparison. The original manifest-plus-source overload remains supported and delegates to the same verifier. No global cache, relaxed source pin, first-row duplicate selection, formula change, new definition, grant or runtime mechanism is added.

## Compile and schema verification

Base source: `a594960770f8e20b3ec2750d26ce72e9b6a2f5ee`; GS pin unchanged at `5988037fa7f800370581c30c23d3b12a37655a9c`.

- New actual `tools/equipment-source-binding/EquipmentSourceBinding.csproj` builds with .NET 8.0.415, zero warnings/errors, using real production sources/contracts/resources, no substitutes.
- A separately compiled unmodified baseline and the new directory verify against the same exact six source files. Recovered canonical source cells reconstruct those files only after their whole-file byte counts, SHA-256 and Git blobs match the pinned six-table manifest.
- Full 87-definition directory, all 28 default-plan definitions, directory and plan identities/revision, page shape, per-key presentation and grant eligibility are unchanged. Both versions yield snapshot SHA-256 `b8b125dbc3dc52096bedab92fe01520f6077dba114807fa16d90874b9100668a`.
- An instrumented source dictionary records 24 source accesses in the unmodified baseline and six in the new directory verifier. This is a measured access/decode-count reduction, not a latency or memory benchmark.
- Three negative schema checks reject a changed canonical manifest, corrupted source bytes, and a valid catalog loaded under a different manifest digest passed to the new overload.
- Mutation attempts against the catalog's row collection and a row's headers/cells throw `NotSupportedException`. Catalog construction owns private lists/arrays and exposes read-only wrappers; existing entry verification does not mutate them.

Reproduce:

`dotnet run --project tools/equipment-source-binding/EquipmentSourceBinding.csproj -- <verified-source-directory>`

The source directory must contain the exact six `settings/item/{cap,cloth,ring,shoe,usable,weapon}.txt` files. The schema tool does not instantiate players/inventory, grant items, execute effects, start a listener, or launch a game.

No gameplay regression, GS binary, GUI/desktop, default launch, or full Host/client build was performed. Source/item/presentation policies and configuration resources are unchanged. This change is independent of the canonical SourceItemCatalog policy-provider migration.

# Canonical six-source equipment view

## Production wiring

`ConfiguredCombatTestItemCatalog` now validates its unchanged deployment selection and constructs the six-table equipment evidence catalog from `SourceItemConfiguration.Current.Document`, with the fixed `SourceItemConfiguration.TrustedRawSha256`. It no longer opens the six duplicate `original/settings/item/*.txt` files. The equipment directory verifies its existing three chunks and default plan against that one authenticated immutable catalog.

This does not call `SourceItemCatalog.Shipping`. `SourceItemConfiguration.Current` loads only the pinned configuration document and creates a deferred pet metadata reader; it does not initialize the equipment directory or grant catalog. Thus the new path introduces no circular Shipping initialization.

The adapter takes JSON plus an explicit deployment-trusted expanded-document digest, keeping `GsFullItemCatalog` independent of the SourceItems types. A self-claimed source hash is insufficient: the complete canonical document is authenticated before rows are used. The constructor passes the fixed production digest, never a client/save-provided value.

## Exact original-byte provenance

`GsFullItemCatalog.LoadCanonical` reuses the existing manifest/table validators and requires the same six paths, source commit, mode, encoding, column schema and source identities. It validates physical-line ordering and exact field boundaries, derives tuples with the unchanged numeric parser, and keeps every row in source order, including nonnumeric rows and duplicate tuples.

Canonical row strings are strictly re-encoded as GB18030, without replacement or normalization. Each result must match the retained raw-byte row SHA-256. The first row must additionally match the pinned raw-byte header SHA-256 and exact columns. The adapter reconstructs only the original parser's admitted CRLF layout, with or without the final CRLF as determined by byte length, and accepts it only when the entire file matches its pinned byte length, SHA-256 and Git blob. Canonical data therefore cannot replace unknown original bytes with guessed metadata.

Rows are constructed directly from canonical fields and immutable wrappers; the adapter does not decode the reconstructed files through the raw parser. The original whole-byte `Load` remains available for independent verification. This hash convention intentionally differs from `SourceItemCatalog`'s legacy decoded-UTF8 row identities.

## Compile/schema evidence

Base: `a5c2660c6fb7d6182f674a6f0ebaaef30c8c2b8e`.

- Separately compiled unmodified base raw reader, retained raw reader and new canonical adapter yield the same complete 15,710-data-row catalog snapshot, including origins, raw-row hashes, headers, cells, tuples and capability flags:
  `653ee78a51444fc485ac90d900e39ebf92d45e8e929c30cfac25ccf6058d8297`.
- All 87 definitions, 28 default-plan definitions, identities/revision, page shape, presentation metadata and grant eligibility match the independently established baseline directory snapshot:
  `b8b125dbc3dc52096bedab92fe01520f6077dba114807fa16d90874b9100668a`.
- The actual production constructor succeeds against a temporary directory containing only the exact deployment selection. No original source files are present there; no inventory, grant, effect or gameplay operation is created.
- Ten negative schema cases cover canonical/manifest trust digests, commit, missing table, opaque table, physical line, raw-row identity, control delimiters, full-source identity and duplicate-key ambiguity.
- A bounded synthetic six-source fixture retains 12 duplicate data rows and produces identical canonical/raw-parser snapshots; RequireUnique explicitly rejects ambiguity. Synthetic fixtures supply their own trusted test digests and cannot change the production pins.
- Both actual tools (`equipment-canonical-binding` and the updated `equipment-source-binding`) compile with .NET 8.0.415, zero warnings/errors and real dependencies. The previous shared-source schema probe still passes with six source accesses through its explicitly retained raw-verification route.

Reproduce with:

`dotnet run --project tools/equipment-canonical-binding/EquipmentCanonicalBinding.csproj -- <verified-source-directory>`

The independent comparison input contains the exact six source files. This directory is a verification input only, not a production equipment dependency. The existing shared-source tool's compile links and embedded canonical resources were updated for the constructor dependency; the other raw-catalog tool consumers do not acquire a SourceItems dependency.

## Non-changes and limits

All configuration resources, manifests, admitted profiles, quantities, damage/stat formulas, appearance mappings and grant policies remain unchanged. No opaque encoding, unproved stat, new item use or gameplay mechanism is inferred. No gameplay regression, GS binary, listener, default launch, desktop, or full Host/client build was run. This is configuration construction, compile and schema/identity verification, not gameplay acceptance or a latency/memory benchmark.

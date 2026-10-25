# Canonical item policy binding

## Production change

`SourceItemCatalog.Shipping` now passes the authenticated `SourceItemConfiguration.Current` into `LoadDirectory`. Only the existing trusted capability-policy file is read there; grant/bag/equipment-location definitions are constructed from canonical rows, rather than reading and decoding duplicate `weapon.txt` and `other.txt` deployment files before comparing them to canonical data.

`LoadFromConfiguration` validates source repository/commit, path, import status, encoding, byte length, whole-source SHA-256, Git blob and header identity against the unchanged capability policy. It preserves physical row order and empty physical lines, rejects embedded tab/CR/LF cell boundaries, and passes those exact source fields into the shared existing policy admission validator. No permissive fallback reads original files when canonical binding fails.

The original whole-byte loader remains available for independent integrity checks. Both providers share the same metadata restrictions, numeric parsing, full-tuple ambiguity rejection, grant quantities, argument tails and equipment-location checks. SourceItemOrigin continues to hash decoded UTF-8 lines; it is intentionally not replaced by canonical raw-GB18030 row hashes. Non-admitted descriptors stay data, not permissions.

## Verified schema evidence

Base: `a594960770f8e20b3ec2750d26ce72e9b6a2f5ee`. GS source: `5988037fa7f800370581c30c23d3b12a37655a9c`.

- Actual new schema-check project compiled with .NET SDK 8.0.415: zero warnings/errors, real production readers and shared contracts, no dependency substitutes.
- All 32 canonical chunks, manifest, combined gzip and expanded-document SHA-256 pins verified. Coverage remains 195 exact-byte sources / 180 decoded / 15 opaque / 94,425 physical rows / 38,339 numeric descriptors.
- Original policy source files reconstructed from retained exact cells and line endings and accepted only after their whole-file byte counts, SHA-256 and Git blobs matched the existing source policy: 2,589,024 bytes total. This does not guess opaque encodings.
- All 10,620 parsed policy-source rows, every origin/header/cell/key/diagnostic, both admitted grant definitions and all their exposed metadata/capabilities match between the canonical loader and original-byte loader. A separately compiled unmodified base loader produces the identical complete-catalog digest:
  `07bdb4a44cdc222857678ab1be508f73e1946b504a2ae1db58ad40b0766f26dc`.
- Thirteen negative schema checks cover trust pin, source authority and table identity, header identity, grant row identity, quantity/use/equipment-policy expansion, opaque source admission, duplicate admitted tuple and embedded newline cell boundaries.
- The two actual policy tables have zero duplicate-key groups. A synthetic authenticated schema fixture verifies that adding a duplicate admitted tuple is rejected, not resolved first/last-wins. Unrelated canonical duplicate tuples are unchanged.
- Loading from a policy-only temporary directory confirms that the canonical path does not require duplicated original source files. No grant/equip/use operation is invoked.

Reproduce with:

`dotnet run --project tools/item-canonical-binding/ItemCanonicalBinding.csproj -- <repository-root> <verified-source-directory>`

The source directory must contain the policy's exact `settings/item/weapon.txt` and `settings/item/other.txt`. The probe authenticates their whole-source identities through the retained loader. Synthetic schema fixtures explicitly supply test digests; shipping still uses unchanged manifest/chunk/expanded-document pins.

## Boundaries

This changes the production configuration provider, not gameplay policy. The two existing source-item grant definitions retain one location-only equipment capability; the separate 87 equipment definitions and 28 default test grants are untouched. Unknown fields remain raw; no item-use effects, combat stats, formulas, summon behavior, new runtime mechanisms, or opaque decoding are introduced. No listener, GS binary, gameplay regression, default launch, desktop execution, or full Host/client build was run. This is compile/configuration-schema verification only.

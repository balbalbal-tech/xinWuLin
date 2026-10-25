# Separate native initializer item-key declaration view

This adds a read-only, fixed-corpus declaration view for the **29 common-loader paths** in the existing 30-call initializer. It does not change canonical item `sourceKey`, the exact drop-to-item query, the grant/equipment catalogs, or runtime admission. `surface.txt` calls a different loader and is excluded, not declared universally unusable.

## Source and instruction bounds

Source repository `balbalbal-tech/gs`, revision `5988037fa7f800370581c30c23d3b12a37655a9c`; derived data-only ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Existing `native-initializer/evidence.json`, `initializer.asm`, `loader-open-key.asm`, `loader-map.asm`, and the existing native-lookup evidence are pinned by SHA256/Git blob in `evidence-pins.json`. The original executable was not run.

- Initializer `0x78a040` contains 30 ordered calls; 29 use `0x78a288`, while `surface.txt` uses `0x78c11e`.
- Common-loader positional reads use physical columns **2 / 3 / 4**, set at `0x78a3b9 / 0x78a40a / 0x78a45b`. Header labels do not control these reads.
- Parsed output is read as DWORD from `[rbp-0x2c4]` at `0x78a3d0 / 0x78a421 / 0x78a472` and stored as **BYTE / BYTE / WORD** at `0x78a3d6 / 0x78a427 / 0x78a478`.
- Reader return status is separately saved to `[rbp-0x28]`; the negative-status branches at `0x78a3ca / 0x78a41b / 0x78a46c` skip the row. **This is not rejection of a negative parsed value.** Signed-value syntax/overflow behavior of the reader has not been generalized here.
- The physical row argument is counter + 1, beginning at row 2; the 29 headers are retained separately from the data-row declarations. The map probe/insertion-attempt evidence at `0x78bfd1 / 0x78c08b` does not establish load success, eligibility or duplicate outcome.
- Downstream lookup `0x78c5c2` narrows first, then forces Particular to 1 for narrowed `(Genre,Detail)=(2,14)` or `(1,6)`. That is a **lookup** projection, not a change to the initializer's stored key.

## Explicitly separate representations

`SourceNativeItemTemplateKeyConfiguration.Current` exposes all data rows in initializer-call order, then physical-row order. Each row retains exact table path/length/SHA256/Git blob, initializer call, physical row number, raw-row SHA256, original canonical JSON, and raw positional source fields. Each field has nullable signed-int32 parsed storage and an explicit supported/unsupported status.

The admitted textual domain is intentionally only nonempty ASCII digits fitting signed int32: no sign, whitespace, prefixes, locale digits, overflow fallback or missing-cell default. This domain covers the pinned numeric declarations. Unsupported textual forms remain **unknown**, not “rejected by the native loader.” A partially supported row retains known individual fields but has no complete parsed/stored/lookup tuple; it is never zero-filled.

Three distinct views are available:

1. `ParsedInt32Tuple`: the complete raw numeric declaration, only where all three fields are supported.
2. `InitializerStoredKey`: explicit byte/byte/ushort values representing the initializer stores.
3. `DownstreamLookupProjection`: what the separately proven downstream lookup-key construction would do with that numeric tuple. It is diagnostic only and is not used as the declaration's insertion key.

`exactQuery.ReadNativeInitializerKeys()` retains `ExactQuery` and every `ExactReference` object. It exposes two independent candidate lists:

- `ExactParsedDeclarations`: raw complete drop tuple equals the positional parsed declaration.
- `LookupStoredKeyDeclarations`: normalized **drop lookup key** equals the initializer's **stored key**. The declaration side is not lookup-normalized again.

Neither list picks a winner, filters the original canonical candidates, or declares an item available. Order and all matches are retained even if future authenticated evidence contains duplicates. `LoadSuccess`, `RowEligibility` and `NativeDuplicateOutcome` remain `Unknown`; every runtime-enabled flag is false. Absence means only no supported declaration in these 29 fixed common-loader tables.

## Independently verified coverage

| Measure | Count |
|---|---:|
| Common-loader tables | 29 |
| Physical rows including headers | 30,372 |
| Physical data rows, beginning at line 2 | 30,343 |
| Supported complete numeric declarations | 30,216 |
| Unsupported data rows retained | 127 |
| Supported rows whose canonical `sourceKey` remains null | 84 |
| Raw duplicate groups / narrowing collision groups | 0 / 0 |
| Rows changed by narrowing | 0 |
| Rows meeting downstream Particular-forcing branch | 2 |

The 84 additional declarations are `cape.txt` **17**, `foot.txt` **14**, `badge.txt` **17**, and `activity_item.txt` **36**. Their nonstandard headers and canonical null keys are unchanged. Whole-table reconstruction independently confirms **28 CRLF tables** and **`left_pearl.txt` LF**, all with a final line ending. The new view does not modify the existing CRLF-only `CanonicalItemSourceBytes` helper.

Across **383** drop INIs / **2,115** rows, all **2,672** exact canonical candidates retain identity/order and all **13** canonical unmatched rows remain unmatched. The two independent initializer declaration joins each have **2,100** matches. None of the +84 new declarations resolves a currently unmatched drop reference. For drop027 tuple 2/1/11, canonical `other.txt` and `other1.txt` candidates both remain; this view reports only the listed `other.txt` declaration without turning it into a canonical/native winner.

## Reproducible pure checks

The Python audit authenticates the existing canonical manifest/chunks, expanded corpus, all original row bytes, all 29 source SHA256/Git blobs, exact line endings, complete key coverage, unsupported-row identities and collisions. The C# checker independently reconstructs numeric fields/keys/source bytes, checks unsupported forms and per-field null behavior, validates indexes, and verifies all 383 exact-query/candidate identities. Nine additional synthetic typed-query cases exercise signed inputs, narrowing, forced-Particular branches and unchanged canonical-candidate lists; they are not authenticated source declarations. It does not invoke original GS, Lua, AI, live drops, item allocation, grants, save or gameplay.

```sh
python tools/source-native-item-template-key-check/audit_source.py . > source-audit.json
dotnet build server-business/Online/Jianxia2.BusinessHost.csproj -c Release --no-restore -m:1 -p:BuildProjectReferences=false -p:UseSharedCompilation=false
dotnet build tools/source-native-item-template-key-check/SourceNativeItemTemplateKey.Check.csproj -c Release -m:1 -p:UseSharedCompilation=false
dotnet tools/source-native-item-template-key-check/bin/Release/net8.0/SourceNativeItemTemplateKey.Check.dll \
  /absolute/path/to/complete-pinned-bundle-directory/referenced-content-index.v1.json source-audit.json
```

The index must be colocated with all 20 named bundles (index SHA256 `751b45eee5d4a10c1c442fe0d3c3b18f6797ba6ce8b5a00c5a17d1f4ab90936d`). The local verified set was `cloudlane-npc-reference-index/schema/bundles`, not the index-only overlay directory. Actual Host compilation used existing real dependencies, no stubs. Recorded final checker output is `configuration-check-result.json`; builds had zero warnings/errors. These are bounded configuration checks, not gameplay/runtime validation.

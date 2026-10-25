# V2: conditional common-loader getter prelude for the 127 unsupported rows

**No new item key is added.** The published V1 declarations, canonical `sourceKey`, exact drop queries and initializer-key joins are unchanged. This separate V2 view explains the first source-defined negative-status branch for the **127 V1-unsupported data rows**, assuming KTabFile successfully parses the exact pinned, untransformed source bytes. It does not claim actual file loading, whole-row eligibility, map insertion, a native winner, or gameplay availability.

## Result

| Earliest prelude skip | Rows | Integer conversion reached |
|---|---:|---:|
| Empty column 1/name; return status -1; skip at `0x78a385` | 123 | 0 |
| Nonempty name, empty column 2/Genre; return status -1; skip at `0x78a3ca` | 4 | 0 |
| New stored key or promoted V1 declaration | 0 | 0 |

The four Genre-default rows are `weapon.txt` physical **252 / 727 / 973** (`空行填充`) and `ring.txt` physical **60** (`(下面一个是特殊用途)`). The integer getter does write its supplied default **0**, but its **return status remains -1**. The caller tests that status and skips before the first BYTE key store. Therefore this is not a zero-valued key and cannot create tuple 0/0/0.

The book/weapon/armory noncanonical numeric annotations all belong to the 123 empty-name rows. Their key getters are **not reached**; no `atoi` interpretation of those annotations is needed or claimed. No sign-bearing unsupported key field needs interpretation in this slice. More generally, a negative *conversion output* is not a negative *getter return status*: the wrapper returns the cell-retrieval status independently. This does not broaden the V1 textual integer domain or introduce a generic `atoi` emulation.

## Exact native binding

Fixed GS revision `5988037fa7f800370581c30c23d3b12a37655a9c`; verified data-only ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. `native-pins.json` records bounded function hashes, table slots, relocation bindings, PLT import bytes and the empty-name-default literal. The original executable was never run.

Existing factory/constructor closure in `docs/item-configuration/native-restrictions/CLOSURE_PINS.json` connects `0xf5a0d4` → `0xf5a37e`/`0xf5bdd8` → constructor `0xf5a27a`. That constructor loads GOT `0x1e8c8e8`, relocated to `_ZTV8KTabFile` at `0x1c269a0`, and installs its address point at +0x10 (`0x1c269b0`). Reverified concrete slots are:

| Vtable offset | Target | Role |
|---|---|---|
| +0x28 | `0xf5a89a` | Returns row count at object +0x0c |
| +0x38 | `0xf5add4` | 1-based string getter used for name |
| +0x50 | `0xf5afd8` | 1-based integer getter used for columns 2/3/4 |

`0x4bab46` supplies the table pointer to the loader's virtual calls. The existing `native-initializer/loader-open-key.asm` supplies the caller sequence, and `loader-map.asm` supplies the final loop increment/comparison. The name caller uses column 1, maximum length 32, and an empty-string default at **`0x13ef177`**, whose pinned byte is `00`. Integer callers use columns 2/3/4 and supplied integer default 0.

### Retrieval status is not parsed output

The wrappers subtract 1 from the supplied row and column and call `0xf5b6f0`:

- Bounds failure returns **0** (`0xf5b72e`), not -1.
- An in-range metadata entry of length zero writes an empty buffer and returns **-1** (`0xf5b77f`–`0xf5b78b`).
- A populated cell copies up to the requested buffer size, terminates at at most byte 31 for these callers, and returns **1** (`0xf5b7ec`).
- Integer wrapper `0xf5afd8` calls imported `atoi@GLIBC_2.2.5` **only when retrieval status is 1**. Otherwise it writes the supplied default at `0xf5b046`. Its return at `0xf5b048` is the original retrieval status, not the output integer.
- String wrapper `0xf5add4` similarly writes the caller's default when status is not 1, but returns the original status at `0xf5ae51`.
- The common loader skips only on negative return status at `0x78a385 / 0x78a3ca / 0x78a41b / 0x78a46c`. An out-of-range status 0 would therefore differ from an empty-cell status -1. **None of the 127 observed early reads is out of range.**

Consequently, merely seeing a default write does not prove the loader accepts the row. Conversely, seeing a negative output from conversion would not by itself prove the loader skips it.

## Physical-row / column proof and remaining loading boundary

`0xf5a8ac` calls parser `0xf5a90c` twice: pass 0 computes dimensions; pass 1 zero-initializes the complete row×column metadata array and records cell offsets/lengths. The bounded parser scans bytes until TAB (`09`), CR (`0d`), LF (`0a`) or length bound. It does not interpret CSV quotes or trim text. CRLF is consumed as one row boundary. LF-only tables are supported by the same branches.

The independent Python state-machine audit reconstructs and SHA256/Git-blob-verifies all 29 exact tables, scans every byte cell, verifies every dimension, and checks all missing-in-range metadata entries as zero-length cells. This confirms **30,372 physical rows including 29 headers**, with common-loader row arguments **2 through height inclusive** (30,343 data rows). Table width is the maximum parsed row width, not a count inferred only from a short row. A short physical row does not make its missing columns globally out of range; its pre-zeroed in-range entries are empty. The one short physical row therefore does not create a default-success key.

The factory/load function `0xf5a394` has an optional transformation path. This slice does not establish actual file availability, transformation state, allocation success or runtime loading. Accordingly every V2 observation carries the explicit precondition:

`if_KTabFile_parses_these_exact_pinned_untransformed_bytes_successfully_not_a_runtime_load_claim`

No original load or `atoi` execution was used to derive these results. Insertion `0x792ad6` is not investigated: all 127 rows already have a proven earlier conditional skip, so insertion precedence is irrelevant to this slice.

## API and non-destructive boundaries

`SourceNativeItemKeyPreludeV2.Read(SourceNativeItemTemplateKeyConfiguration.Current)` returns:

- `LegacyDeclarations`: the same V1 configuration instance.
- `TableShapes`: independently byte-validated fixed-domain height/width and loader row bounds.
- `Rows`: exactly the 127 original unsupported declaration objects, in unchanged initializer/physical-row order.
- Four ordered `GetterSequence` observations per row, with separate raw source cell, reached/not-reached status, nullable return status, nullable output integer, default-write flag, bounded string output, getter address and caller branch.

Unreached key getters remain explicitly unreached; raw numeric fields are not represented as observed getter outputs. `KeyStoresReached` is false. Original V1 unsupported status and null tuples remain unchanged. Full `RowEligibility`, `LoadSuccess` and `NativeDuplicateOutcome` remain `Unknown`; runtime-enabled flags are false.

## Checks

- Actual Host compilation against existing real dependencies: **0 warnings / 0 errors**, no stubs.
- V2 checker: **41,002 assertions**; raw V1 identity/content preserved for all 30,343 data rows.
- Independent exact-byte parser audit: 29 table shapes and all raw cells, 123 name skips + 4 Genre skips, no numeric conversions/new keys.
- All **383** drop INIs / **2,115** rows preserve **2,672** canonical candidates, **13** unmatched rows and **2,100** V1 initializer declaration matches.
- No original binary, Lua, AI, live drops, grants, saves or gameplay execution. No parent source edits or Git writes in this overlay.

Reproduce from the repository root, using the original-derived data file only as bytes:

```sh
python tools/source-native-item-key-prelude-v2-check/pin_native.py /path/to/verified-derived.data /tmp/native-key-prelude-pins
python tools/source-native-item-key-prelude-v2-check/audit_prelude.py . \
  docs/source-monster-drop-item-reference/native-template-keys/source-audit.json > /tmp/key-prelude-source-audit.json
dotnet build server-business/Online/Jianxia2.BusinessHost.csproj -c Release --no-restore -m:1 -p:BuildProjectReferences=false -p:UseSharedCompilation=false
dotnet build tools/source-native-item-key-prelude-v2-check/SourceNativeItemKeyPreludeV2.Check.csproj -c Release -m:1 -p:UseSharedCompilation=false
dotnet tools/source-native-item-key-prelude-v2-check/bin/Release/net8.0/SourceNativeItemKeyPreludeV2.Check.dll \
  /tmp/key-prelude-source-audit.json /absolute/path/to/complete-bundles/referenced-content-index.v1.json
```

# Exact-byte item source recovery, 2026-10-24

The canonical full configuration now inventories and retains all 195 files at GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`: 180 decoded tables, 15 opaque byte payloads, no unavailable files, 94,425 physical rows including headers, and 38,339 numeric descriptor rows.

The two supplied originals match the pinned inventory exactly:

- `settings/item/item_use_add.ini`: 1,673 bytes, Git blob `13ba90c9293e558b479e60d8c154fea362b8042d`. Strict lossless decoding is unavailable, so all original bytes are retained as opaque Base64. No guessed INI meanings or replacement characters are introduced.
- `settings/item/pet_summon.txt`: 1,198 bytes, Git blob `0592b5900113290a74d67b4ebd1177e622e98c78`. Lossless GB18030 decoding yields 30 physical rows including the header, 14 columns, and no source-item tuple descriptors.

The other 193 table objects and their ordering are byte-identical under canonical JSON serialization. Runtime admission, issuance plans, grant/equipment/use policies, and client asset bindings are unchanged. `SourceItemCatalog.Shipping` still binds the original `SourceItemConfiguration.Current` reader. There is no runtime overlay or second configuration format.

## Reproduction

`recover_uploads.py` takes an original authenticated base checkout, the directory containing the two witness files, and a new output directory:

```sh
python tools/item-configuration/recover_uploads.py BASE_CHECKOUT WITNESS_DIRECTORY NEW_OUTPUT_DIRECTORY
```

`BASE_CHECKOUT` must contain the original full configuration from xinWuLin commit `e1dcc2d25a4f8c0b70b2170de32457fdeac437a7` (or the identical base files in the source-witness commit `21b59d2238269d335acb34c61bd1cc6e8fbe9d25`). Run the recovery script from this revision against that checkout. It authenticates the old manifest, every chunk, compressed/expanded hashes, missing-source identities and original witnesses. It invokes the same `export.py` for the two recovered sources, preserves all other table objects, and writes the usual canonical chunk format. It deliberately refuses an already updated or unrelated base. The witness directory can be this revision's `config/item-configuration/source-witnesses`.

Two independent runs produced identical 32 chunks and manifest. The new expanded hash is `a4f4073cfd22aee0d745783259a505680ece0322a80fe8c52d5c3d2a92c7bed7`; compressed hash is `3482eed7f3144270cf319b7ba764e6304df8f1d6353b314bd10b7b370f81b45c`; manifest hash is `c15d2af720c5aad5af93bd374f32f0538cbe29e40801f0e15ae28fdbc218efed`.

## Verification scope

.NET SDK 8.0.415 compilation passed for the actual reader, actual Shipping catalog and required source dependencies, plus the actual item configuration CLI source, with zero warnings/errors. The actual embedded reader loaded the final 32 chunks and verified all hashes, rows, tuple bindings and coverage. Independent review proved all 193 unaffected table objects unchanged. Python syntax and deterministic regeneration checks passed.

No functional gameplay regression was executed, and this work does not claim a full BusinessHost rebuild or complete semantic support for the 15 opaque sources. Full byte coverage is not capability admission.

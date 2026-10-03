# Unity runtime database recovery

This directory records reproducible, read-only recovery of the user-supplied Unity runtime databases. It is separate from the GS binaries and from the independently authored Godot server rules. The original Unity repository is unchanged.

## Verified checkpoint

- `worlddb.bin`: 3,607,550 bytes, SHA-256 `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7`
- 197 named blocks with exact offsets, stored lengths, unique names and whole-file EOF
- 196 source-schema-validated tables, 270,298 decoded rows; declared/decoded counts match, hash/sort keys are unique, each table reaches exact EOF
- **One opaque block:** `auto_shitu_quest`, 8 declared rows, 105 inflated bytes. No corresponding table schema exists in the supplied Unity source. Its raw payload is preserved as hex, but its row boundaries, keys and field meanings are **not validated**. It is not used for gameplay
- `script.bin`: 907 uniquely named UTF-8 Lua files, 640,739 inflated bytes, exact per-file lengths and pack EOF. All contents are treated as text; none were executed
- `text.bin`: 38 rows, 3,728 inflated bytes, decoded with the source `string_text_list` reader
- The supplied `hotfix.txt` MD5/size entries match all three supplied binaries. Entries for other files are labelled `not_supplied`, not asserted present
- 25 decoder tests pass, including original-input decoding twice, exact deterministic equality, malformed framing, counts, duplicates, unsafe script paths and source null semantics

These are data-recovery checks, not a game-engine or networking acceptance test.

## Source authority and uncertainty

Source repository `balbalbal-tech/jianxia2`, commit `10997606fbcb870f23762487239e6a5fa9f7db72` is the schema authority. `decoder-provenance.json` lists input hashes and the reader source hashes. Each world table catalogue entry names and hashes its exact source file.

`DBMgr.ReadAllDBTableIndex` supplies the byte-length table names, uint7 stored lengths, zero index terminator and contiguous block offsets. `Utils0.Decompress` supplies raw Deflate / GZip / uncompressed fallback. `CTableCache.LoadData` and each row's `LoadFromBuffer` define the row layout. Primitive widths follow `NetBuffer` on the original little-endian runtime. Strings, variable sequences and byte arrays with zero lengths are **null**, matching `BinaryHelper`; fixed arrays have constructor-specified sizes.

The Python tool extracts only declarative C# field declarations and a strict allowlist of load calls. It does not compile or execute C#, Lua or any uploaded application. Unrecognized load statements and ambiguous required schemas fail closed. `DBMgr` registrations resolve duplicate table-name classes where exactly one registered type is authoritative.

The original `script.bin` loading implementation is absent from this source snapshot. Its framing is independently established by exact correspondence with the source DBMgr index format and all 907 file payload boundaries. This is not presented as a recovered script engine. The `text.bin` data matches the available `string_text_list` layout exactly.

The recovered parser intentionally tightens error handling relative to the client: it checks declared row counts, duplicate index names, all framing boundaries, decompression tails, UTF-8, non-finite floats, and final EOF. It does not invent fields to make a damaged or unsupported table parse.

## Reproduce

Run from the recovered target checkout; substitute actual input/source locations:

```sh
python tools/decode_unity_worlddb.py \
  --source-root ../source/jianxia2 \
  --worlddb ../inputs/runtime-db/db/worlddb.bin \
  --allow-opaque auto_shitu_quest \
  --catalogue docs/runtime-data/worlddb-catalogue.json \
  --tables-dir /tmp/unity-tables

python tools/decode_unity_runtime_text.py \
  --source-root ../source/jianxia2 \
  --input-dir ../inputs/runtime-db/db \
  --catalogue docs/runtime-data/runtime-text-catalogue.json \
  --text-output /tmp/unity-bootstrap-text.json \
  --scripts-dir /tmp/unity-scripts

UNITY_SOURCE_ROOT="$PWD/../source/jianxia2" \
UNITY_RUNTIME_DB="$PWD/../inputs/runtime-db/db" \
python -m unittest discover -s tools/tests -p 'test_unity_decoders.py' -v
```

Omit `--allow-opaque` to require a source schema for every block; the known absent schema then produces an explicit error. The optional raw table and script output directories are for inspection, not execution. Full raw rows are not required in the game checkout; gameplay exports select and retain native records and provenance separately.

## Contents

- `worlddb-catalogue.json`: complete framing, hashes, row validation and the one explicit opaque block
- `runtime-text-catalogue.json`: every script path/hash/offset and text/manifest checks
- `decoder-provenance.json`: inputs and exact authoritative reader files
- `decoder-tests.txt`: focused unit and original-input regression result
- `../../tools/decode_unity_worlddb.py`: source-driven bounded table decoder
- `../../tools/decode_unity_runtime_text.py`: non-executing script/text decoder
- `../../tools/tests/test_unity_decoders.py`: standard-library regression tests

## Native gameplay exports

The next verified slice is described in [NATIVE_EXPORTS.md](NATIVE_EXPORTS.md): 68 NPCs, 70 roles, the original starter quest chain, native items, a complete source study/action skill selection, 907 preserved inert script texts and literal tables, and original enemy1087 spawns. The combined suite now has 44 passing checks with the supplied inputs.

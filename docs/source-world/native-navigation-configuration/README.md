# Pinned single-map native navigation configuration

`tools/convert_native_navigation.py` now supports a configuration-driven CLI path
that does not require an already-converted `map.json` or a guessed road spawn.
It uses the existing Unity serialized-v22 / VAND-v16 decoder and polygon exporter.
The existing `--maps-root` flow remains available and unchanged.

Run:

```
python tools/convert_native_navigation.py --source SOURCE_ROOT \
  --request request.json --request-sha256 SHA256_OF_REQUEST \
  --output NEW_OUTPUT_DIRECTORY
```

The output directory must not exist, and its parent must exist. Request mode
cannot be combined with `--maps-root` or `--maps`. Only after all input and spawn
checks pass does it create the output directory. An I/O failure during writing
can leave a partial new directory; no READY marker or runtime activation is emitted.

The bounded (16 KiB) JSON request requires exactly these fields:

- `schemaVersion`: integer 1.
- `sourceCommit`: `10997606fbcb870f23762487239e6a5fa9f7db72`, the decoder's source pin.
- `map`: source scene basename without `.unity`, for example `10009_quanzhoufubei`.
- `sceneSha256`: exact scene bytes SHA256.
- `navAsset`: basename of the matching `.asset` under `Assets/NavMeshData`.
- `navAssetSha256`: exact native asset bytes SHA256.
- `navMetaSha256`: exact `.asset.meta` bytes SHA256.
- `spawn`: two finite numeric client-native X/Z coordinates, not GS coordinates.
- `spawnPolicy`: explicit `NEW-...` provenance/policy identifier for that choice.

The scene is resolved under `Assets/AssetUse/Scene`. The scene must contain
exactly one supported NavMeshData reference and the meta exactly one matching
GUID. Source bytes are hash-checked and bounded before parsing; the native asset
is decoded from that same immutable byte snapshot. Path traversal, escaped
source paths, duplicate JSON keys, unrecognized fields, mismatched hashes,
non-finite or boolean spawn coordinates, unsupported binary layouts and existing
output directories are rejected. The supplied spawn must pass the existing
native polygon containment test (including its existing numerical tolerance).
Unlike the legacy road-spawn path, a nearest-boundary adjustment is rejected.

Outputs are `<map>/navigation.json.gz` and `native-navigation-manifest.json`.
They include request, scene, meta and native asset evidence hashes and retain
deterministic gzip bytes. No input asset or existing output is modified.

## Boundary: not third-map runtime readiness

This removes one concrete authoring dependency: native navigation can now be
converted and validated independently of scenery conversion. It does not invent
GS-to-mobile-map associations, source-coordinate projections, scene resources,
spawn coordinates, or gameplay rules. GS108/worlddb map9 remains a name-matched
candidate, not a demonstrated historical foreign key. It does not change supported
runtime maps 8/25, configure a third runtime map, recover optional missing regions,
or claim all 624 GS inventory maps are ready.

The source client chain is network MAPID -> map_info.sceneId ->
resource_model.strFile. Scene resource numbers are not GS map foreign keys.
The source geometry converter `tools/convert_maps.py` remains reusable for
scenery; its full dependency closure and integrated visual QA remain separate.
The existing `NewSourceSpawnDisplayProjection.ExplicitAffine` is reusable only
with an explicit justified configuration; no GS108 affine values were invented.

## Tests

```
python -m unittest discover -s tests/NativeNavigationConfiguration -v
python -m py_compile tools/convert_native_navigation.py
```

Tests construct a clearly synthetic, bounded native asset and execute the real
CLI, serialized header parser, tile parser and exporter. They cover deterministic
output, legacy byte/path decoder equivalence, source/reference/request pin
failures, malformed binary, strict configuration, outside-mesh spawn, conflicting
CLI modes and no overwrite. They do not validate real GS108 assets or rendering.

Final focused run (r2): 18 tests pass. The pinned-main legacy CLI was also executed on
this same synthetic fixture and compared byte-for-byte against the modified CLI:

- navigation gzip SHA256: `06e18aac13542288e0fbeb5acf39175f181c17078cc553f3f9490be3baf6efbb`
- manifest SHA256: `409c29369f9397d0b9a8b0694a685a443e2b7e4441dfa4da7eed43ea86e82722`

The regression includes every missing/null request field, containment boundary
and existing tolerance behavior, a source path escape, mutation of the asset file
after the pinned byte snapshot has been read, and a simulated manifest-write I/O
failure. The last case intentionally demonstrates the documented partial-output
contract: navigation may exist, the manifest/READY do not, and retry at that
existing output directory is refused. Native Unity source assets for GS100/105/108
were not available locally, so no real-map native asset conversion is claimed.

Revision r2 enforces every request/scene/meta/native-asset read with
`read(limit + 1)` and validates the actual consumed snapshot length before hashing
or parsing. `stat` is only an early rejection, not the bound. Tests cover ordinary
oversize inputs and files growing between stat and open, including a request whose
externally supplied hash correctly matches its grown, over-budget contents.
The legacy baseline bytes now reproduce exact Git blob
`24e7307ee4cdf5d8a2d8192e0a3fc11a7fed6134`, not a newline-normalized copy.

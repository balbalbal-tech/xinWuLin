# Map41: narrow static source dependency closure

Adds one declared exported-byte-closed set: 21 closed + 5 partial. This is not whole-scene semantics, original shader/runtime binding, rendering acceptance, Addressables association or map activation. Prior map35 retains its explicit exact-input adapter mode; no mode label or evidence is changed.

4,858 original files (2,430 payloads + 2,428 metas), 65,087,734 bytes; no material supplements or auxiliary inputs. All 1,120 converted PNGs (31,722,804 bytes) were independently retrieved and compared with actual original bytes. No shared transport or staging. 15 default clips, 7 Tilemap arrays and 1,270 Sprite→texture edges verified. The 4,476 source/map/export sprite ID sets exactly match the serialized enabled/hierarchy-active set; zero null Sprite pointers, unexported nonnull sprites or extra original texture paths. All 80 meshes are disabled, one own GameObject locally inactive; no future-inactivity inference.

The unchanged checker runs directly within its original limits: map 64 MiB, compressed rendering 4 MiB, decoded rendering 64 MiB and source scene 64 MiB. No adapter, global budget raise, original code execution or runtime settings changes. Reproduced audit SHA256: `553c3279f64a2ad451685043737248e80fd4a3be350069f4d8eb325e42c8a3a5`.

## Prerequisites and reproduction

Python 3 and existing PyYAML; the complete prior published map configuration/tool tree; frozen `map41-source-recovery-20261025` including original/converted witnesses and map/render payloads; pinned conversion/render manifests and all-scene association index referenced by its frozen layout. `$TOOLS` denotes the repository tools/source-map-relations directory, `$REPO` the complete repository root. Run from the original recovery workspace root. Write new outputs, never frozen files.

```sh
python "$TOOLS/closure_audit.py" --workspace "$PWD" \
 --input-layout map41-source-recovery-20261025/audit/input-layout.final.json \
 --maps 41 --output /tmp/map41-rederived.json
python "$TOOLS/verify_map41_original_witnesses.py" \
 --raw-root map41-source-recovery-20261025 --output /tmp/map41-original-review.json
MAP_CLOSURE_FIXTURE_ROOT="$PWD" PYTHONPATH="$TOOLS" python -m unittest test_closure_audit.Parser.test_map41_explicit_association
python "$TOOLS/verify_map41_static_closure.py" --config-root "$REPO/config"
python "$TOOLS/verify_map41_unified_passthrough.py" --root "$REPO"
```

For shipped-shard rederivation, create a new layout with absolute resolved input paths, changing ONLY sourceReceiptIndex/convertedReceiptIndex to the shipped logical files under `config/source-map-render-closure-map41`; preserve their logical SHA pins. The bounded chunk reader reassembles declared <=128 KiB parts. Missing or corrupt declared parts fail closed; only whole-bundle absence is optional. Raw witnesses are backup prerequisites, not duplicated in publication.

Full index schemas and all referenced original bytes were decoded/rehashed; all actual converted PNG bytes matched. Known URL/credential-marker checks are scoped, not a universal secret detector. No signed URLs or credentials are published. Zero raw retrieval failures/retries are recorded in the original report; absence of pending material GUIDs in this map's 2,428 verified metas is only bounded evidence, not global absence. The map4 project-version auxiliary remains separate and does not establish runtime/UnityCG equivalence.

Selected new41/prior39 unified query payloads equal the direct reader. All 25 previous map query objects remain unchanged. Only the unified map-reader pin changes; all other views/pins remain intact. No broad gameplay regression or renderer test is represented by these checks.

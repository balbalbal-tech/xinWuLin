# Map39: narrow static source dependency closure

Adds one declared exported-byte-closed set: 20 closed + 5 partial. This is not whole-scene semantics, original shader/runtime binding, rendering acceptance, Addressables association or map activation. Prior map35 retains its explicit exact-input adapter mode; no mode label or evidence is changed.

4,834 original files (2,418 payloads + 2,416 metas), 52,203,534 bytes; no material supplements or auxiliary inputs. All 1,007 converted PNGs (24,181,128 bytes) were independently retrieved and compared with actual original bytes. No shared transport or staging. 16 default clips, 7 Tilemap arrays and 1,360 Sprite→texture edges verified. The 2,167 source/map/export sprite ID sets exactly match the serialized enabled/hierarchy-active set; zero null Sprite pointers, unexported nonnull sprites or extra original texture paths. All 20 meshes are disabled, one own GameObject locally inactive; no future-inactivity inference.

The unchanged checker runs directly within its original limits: map 64 MiB, compressed rendering 4 MiB, decoded rendering 64 MiB and source scene 64 MiB. No adapter, global budget raise, original code execution or runtime settings changes. Reproduced audit SHA256: `166833d52842200ab07a4e18cbdde203899313e088750b2e6591ee0509ad2c36`.

## Prerequisites and reproduction

Python 3 and existing PyYAML; the complete prior published map configuration/tool tree; frozen `map39-source-recovery-20261025` including original/converted witnesses and map/render payloads; pinned conversion/render manifests and all-scene association index referenced by its frozen layout. `$TOOLS` denotes the repository tools/source-map-relations directory, `$REPO` the complete repository root. Run from the original recovery workspace root. Write new outputs, never frozen files.

```sh
python "$TOOLS/closure_audit.py" --workspace "$PWD" \
 --input-layout map39-source-recovery-20261025/audit/input-layout.final.json \
 --maps 39 --output /tmp/map39-rederived.json
python "$TOOLS/verify_map39_original_witnesses.py" \
 --raw-root map39-source-recovery-20261025 --output /tmp/map39-original-review.json
MAP_CLOSURE_FIXTURE_ROOT="$PWD" PYTHONPATH="$TOOLS" python -m unittest test_closure_audit.Parser.test_map39_explicit_association
python "$TOOLS/verify_map39_static_closure.py" --config-root "$REPO/config"
python "$TOOLS/verify_map39_unified_passthrough.py" --root "$REPO"
```

For shipped-shard rederivation, create a new layout with absolute resolved input paths, changing ONLY sourceReceiptIndex/convertedReceiptIndex to the shipped logical files under `config/source-map-render-closure-map39`; preserve their logical SHA pins. The bounded chunk reader reassembles declared <=128 KiB parts. Missing or corrupt declared parts fail closed; only whole-bundle absence is optional. Raw witnesses are backup prerequisites, not duplicated in publication.

Full index schemas and all referenced original bytes were decoded/rehashed; all actual converted PNG bytes matched. Known URL/credential-marker checks are scoped, not a universal secret detector. No signed URLs or credentials are published. Zero raw retrieval failures/retries are recorded in the original report; absence of pending material GUIDs in this map's 2,416 verified metas is only bounded evidence, not global absence. The map4 project-version auxiliary remains separate and does not establish runtime/UnityCG equivalence.

Selected new39/prior35 unified query payloads equal the direct reader. All 24 previous map query objects remain unchanged. Only the unified map-reader pin changes; all other views/pins remain intact. No broad gameplay regression or renderer test is represented by these checks.

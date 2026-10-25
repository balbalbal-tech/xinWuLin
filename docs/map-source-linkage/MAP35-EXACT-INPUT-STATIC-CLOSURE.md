# Map35: exact-input static dependency audit

This adds one narrow declared exported-byte-closed set (19 closed + 5 partial), not rendering acceptance, Addressables binding, authoring-pipeline completeness or runtime activation. Existing sets are unchanged.

4,842 original files (2,422 payloads + 2,420 metas), 108,640,040 bytes; no material supplements. 1,065 converted PNG witnesses: 1,064 independent and one explicitly shared staged payload, never two independent downloads. 18 default clips, 11 tile arrays, 1,309 Sprite→texture edges. All 6,326 serialized source/map/export sprite IDs agree. No null pointers or extra original textures. Both meshes are disabled; one GameObject is locally inactive. Excluded disabled-mesh material GUID `66948ff6349ca4641a423429d0284a60` remains outside exported closure; no global absence or future inactivity claim.

## Exact-input adapter, not an unchanged invocation

The unchanged runner rejects map.json (69,552,168 bytes) at its 64 MiB read cap and rendering gzip (4,732,697 bytes) at 4 MiB. The approved portable adapter verifies BOTH exact resolved paths, lengths, SHA256 and Git blob identities before payload parsing, then permits only these inputs at 80 MiB and 8 MiB respectively. The decoded gzip 64 MiB cap, scene/source limits, original parser, hashes and relationship logic remain unchanged. A same-basename different path receives no exception. No global cap or runtime configuration changes.

`audit_map35_exact_payloads.py` pins its sibling `closure_audit.py` to `f7ea9ed41092c48c707fcdd7d455ffde291b9da6b3f246a21df13b10a65654de`. Historical direct failures, authorization, original adapter proof and original guards are retained separately from the new portable adapter proof. Historical pending status describes the original failure time, not current authorization. Current result rederived exactly: `567d418ff28ad85e5c4bb35f78deefcfff97bc18c56b9bcdae58c83f1a8baac2`.

## Reproduction prerequisites and commands

Python 3 and the existing PyYAML dependency; complete prior published map configuration/tool tree; frozen `map35-source-recovery-20261025` with its original and converted witness roots, map/render payloads and frozen layout; pinned conversion/render manifests and all-scene association index at the layout's relative paths. No original game code is executed. Run from the recovery workspace root, writing NEW result files, never frozen inputs. `$TOOLS` is the reviewed repository `tools/source-map-relations` directory; `$REPO` its repository root.

```sh
python "$TOOLS/audit_map35_exact_payloads.py" --workspace "$PWD" \
  --input-layout map35-source-recovery-20261025/audit/input-layout.final.json \
  --input-layout-sha256 166b28c7acc763bb562f6b7fd8c3552f2a2a17913c6fd4050d08c9e920f9f52b \
  --output /tmp/map35-rederived.json --proof-output /tmp/map35-proof.json
python "$TOOLS/verify_map35_original_witnesses.py" \
  --raw-root map35-source-recovery-20261025 --output /tmp/map35-original-review.json
(cd "$TOOLS" && python -m unittest test_map35_exact_payloads)
MAP_CLOSURE_FIXTURE_ROOT="$PWD" PYTHONPATH="$TOOLS" python -m unittest test_closure_audit.Parser.test_map35_explicit_association
python "$TOOLS/verify_map35_static_closure.py" --config-root "$REPO/config"
python "$TOOLS/verify_map35_unified_passthrough.py" --root "$REPO"
```

To rederive from shipped shards rather than raw witness indexes, make a new layout using absolute resolved paths for existing source inputs, changing ONLY `sourceReceiptIndex` to the shipped logical `config/source-map-render-closure-map35/source-witnesses.v1.json.gz` and `convertedReceiptIndex` to `converted-texture-witnesses.v1.json`. Keep both logical SHA pins unchanged. Review and pin that new layout's exact SHA, then pass it to the adapter. No logical raw file is required: the unchanged chunk reader reassembles <=128 KiB declared parts and fails closed for corruption/missing chunks.

The mandatory budget companion is hash-pinned by the existing map reader. Missing/corrupt declared chunks or companion fail; only the whole bundle absent is optional. Full decoded schemas and all original byte hashes are reviewed; known URL/credential marker checks are scoped, not a universal secret-detection assertion. No signed URL, credentials or original raw payload duplicates are published. The unified entry changes only the map-reader SHA; all other pins/views are preserved.

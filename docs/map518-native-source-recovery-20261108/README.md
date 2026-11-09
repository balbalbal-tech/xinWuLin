# Tianlao 518: real original bundle and native navigation recovery

Independent branch `cloud/map518-native-source-recovery-20261108`, base main
`b40e2c87871573553ad2340f415fc12a3b67d7a2`. No map-image or UI branch dependencies.
**SOURCE_ONLY_NOT_INSTALLED_NOT_OPEN**. No runtime map or portal configuration changed.

## Newly recovered original inputs

Official Git LFS retrieved exactly the two map518 inputs already pinned by
`tools/MissingWorldBundleCollector/missing-eight-scene-bundles.json`, in a new
isolated cloud repository. One fetch, one concurrent transfer, automatic retries
zero, no overwrite of old inputs. This was not a pointer-only API success.

Original repository: `balbalbal-tech/jx2Res`, revision
`80d85636b0cd82bd5f334a2a6a360f507f4abdb7`, directory
`vn.adnx.jx2/assets/aa/Android/`. Exact payload bytes now committed under
`tools/map518-source-recovery/input/`:

- `scene_scenes_10518_tianlao.bundle`: 593839 bytes,
  SHA256 `57de9d86c141cc45e5c73c85a8c6688926d92b307b4600241ada0520b3abe882`.
- `37b79cc81a4f760e00a53924468da54a_unitybuiltinshaders.bundle`: 125978 bytes,
  SHA256 `225c8109be59b85790b1415d9ec4c97dc7e7ce6716b298807893d0ae924bf948`.

Both begin with UnityFS, fully parsed as data only. No Unity/GS/game scripts run.
The other missing-eight-map payloads were not downloaded in this subfeature.

## Typed source identity and native geometry

UnityPy 1.25.4 reads the original Unity 2019.4.40f1 serialized v21 files. This is
not the v22 standalone NavMeshData asset schema accepted by the existing tool's
read_asset function; no schema check was weakened. Instead the new adapter:

1. Verifies exact bundle size/SHA before parsing, rejects pointers or corruption.
2. Requires the exact `Assets/AssetUse/Scene/10518_tianlao.unity` container.
3. Resolves scene NavMeshSettings pathID3569's actual PPtr to sharedAssets
   NavMeshData pathID161, rather than assuming a numeric filename equals a map ID.
4. Requires identity transform and no heightmap/heightmesh/off-mesh arrays.
5. Sends the 50 original VAND v16 tile byte arrays through the unchanged existing
   strict tile parser and geometry exporter, retaining original agent parameters.
6. Explicitly records correct jx2Res/v21/bundle provenance, replacing that geometry
   exporter's default standalone-v22 provenance before writing the artifact.

Result `navigation.source.json`: 50 tiles, 301 polygons, 508 triangles, 332 links,
zero unmatched external edges. Native agent radius ~0.05, height2, slope45,
climb~0.4. Source raw NavMeshData-object SHA256:
`6387e13f67887ca515f8aaf0242ae15cc1caa2599fc5bda0d8c4cd4da16fde7f`.
Bounds X18.300001..68.683334, Z32.383335..56.483337 are decoded from native geometry,
not generated from the image. No spawn/entry coordinates were invented.

The parsed bundle also contains 1731 SpriteRenderers, 73 textures, 73 sprites,
55 animators and other source records. Object presence is not a rendered closure
or source-visual acceptance. Built-in Unity resource references still need review.

## Tests and remaining work

Nine tests passed: pinned originals, correct v21 provenance/PPtr ownership, native
counts and indexed geometry/link bounds, unchanged runtime unavailability/no spawn,
repeat deterministic recovery and committed-output equality, same-size corruption,
truncation/LFS pointer rejection, source object counts. Guard unchanged:
120s, 2048MiB group, 1536MiB process. Recovery 1.76s/94616KiB, tests1.50s/119884KiB.
`git diff --check` passed; >2GiB disk reserve. Logs/results adjacent.

Install `tools/map518-source-recovery/requirements.txt` in an isolated Python
environment, then run under the existing resource guard:

```
python3 tools/map518-source-recovery/recover.py --output docs/map518-native-source-recovery-20261108/navigation.source.json
python3 tools/map518-source-recovery/test_recover.py
```

No navigation is installed in client/server config; map518 still lacks runtime
navigationSha256/entry coordinates. Before opening: recover/verify rendering
resource closure and scene transform correspondence, define a verified entry policy,
then integrate host/client navigation and run appropriate engine/transfer/visual QA.
No large compile, Godot run or gameplay acceptance performed in this task.

## Other source investigation

At pinned jianxia2 revision10997606, the direct Scene subtree has90 entries and
NavMeshData subtree58. The root recursive API was truncated and is **not** evidence
of repository-wide absence. The complete jx2Res tree at the pinned revision has6374
entries and no named scene bundle for map6/10/11/17. jian2Code at28a9d045 and gs
at5988037fa7f800370581c30c23d3b12a37655a9c were inspected read-only as source trees;
GS Region_S data are a different namespace, not permission to assign Unity map IDs.
No absent source was replaced with similarly numbered NavMesh files.

## Integration

This independent source-only commit does not touch runtime C#, map calibration,
asset manifests or configured-world profiles. It adds a historical-status correction
to the older bundle collector README; future recovery branches should preserve it
and add their own receipts instead of marking all12 original inputs recovered.

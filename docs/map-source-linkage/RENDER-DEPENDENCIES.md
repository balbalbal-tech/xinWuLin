# Physical renderer dependencies: maps25/8, explicit partial closure

Existing `author_relations.py query` now returns optional
`resourceEvidence.sourceRenderDependencyEvidence` for maps25/8. The other187 maps
return null (not inspected), rather than inheriting readiness from a similar name.
All Addressables-key binding, renderer readiness, full raw dependency closure and
activation flags remain false. Existing GS associations are unchanged.

## Reuse before retrieval

The pinned existing converter `tools/convert_maps.py`, Git blob
`694ed9c4374e7ff0a53b295535f26d8e72d5f2e3`, builds its original GUID index from actual
`.meta` files. The full in-memory index was not persisted, but its exported
`client/assets/maps/conversion-manifest.json` (blob
`6636adc21aa232ca0891e8c92fa47c63b04812ff`,5,562,925bytes) preserves20,337 texture
GUID→source path/SHA declarations. These are reused, not reconstructed from filenames.
`convert_source_rendering.py` blob `0693cac935b7f53fc476d2e3b60b3badb5aced61` supplies
the documented renderer selection and output schema. Neither importer was executed.

The manifest and both compressed/decoded rendering payloads were byte-verified;
source scene bytes match their pinned source hashes and Git identities.
All7,005 emitted sprite draws match the exact scene component fileID, source sprite
GUID and material GUID. All2,439 emitted tilemap draws match actual Tilemap component
fileIDs; this does **not** independently validate every tile's geometry/texture chain.

| Map | Sprite draws | Tilemap batches | Direct sprite GUIDs | Export texture GUIDs | Exact complete sample chains |
|---|---:|---:|---:|---:|---:|
|25|5,475|1,490|394|887|1|
|8|1,530|949|151|382|1|

The source has233/25 MeshRenderer components respectively, **all disabled**;
no mesh draw is emitted. This is a source fact, not a missing-renderer repair request.
Both exported material dictionaries contain only the Unity builtin sprite material
`0000000000000000e000000000000000`; that is not treated as a missing external .mat.
Map25 has one additional SpriteRenderer without an emitted sprite draw; the checker
verifies emitted references and does not claim complete selection/geometry equivalence.

## Two independently proven physical chains

1. Map25 source sprite GUID `f876cf961aa113d4e9d3bf9e4f31a987` → exact
   `Assets/Sprite/2552-1_0.asset.meta`/`.asset` → texture GUID
   `187d02de7ec9aa7439817c6f128bb10d` → exact
   `Assets/Texture2D/2552-1_0.png.meta`/PNG → Godot GUID-named PNG.
   Original and converted PNGs are identical16,440bytes, SHA-256
   `35504094a2aeaca19e8cd16a12b17c82065d36f16c3bc621051bb164c46818ce`.
2. Map8 source sprite GUID `f84a25e1a08f2fa4fa3c98f29df12c69` → exact
   `Assets/Sprite/2449-1_4.asset.meta`/`.asset` → texture GUID
   `bf739a7922a0fc646b6091be218efe0c` → exact
   `Assets/Texture2D/2449-1_4.png.meta`/PNG → Godot GUID-named PNG.
   Original and converted PNGs are identical327,149bytes, SHA-256
   `6b2378e1f82d339f811a240b2a4c2a52242f9c86387453fb3fffae7ea4168792`.

All22 bounded source/export witness files carry exact Git blob, SHA-256 and size in
`config/source-map-render-dependencies/witness-index.v1.json`.
The naive names `2552-1.asset` and `2449-1.asset` actually have different GUIDs. They
were rejected as candidates; suffix files above were accepted only after exact meta
GUID verification. Names alone are not asset identity.

## Remaining uncertainty

Full original Sprite/Texture2D Git-tree reads returned `Transport closed`; the alternate
Texture2D Contents directory response contained only1,000entries and is not a complete
index. Mesh (5,200entries) and Material (8,512entries) trees were available untruncated.
No absence upstream is inferred from the retrieval limits. No bulk .meta download was
attempted. The exported texture index provides declarations, **not** independent current
byte witnesses for every texture. Most sprite meta/payloads, animation frame chains,
tile sprite chains and texture payloads remain unverified. The snapshot reports exact
unverified counts under their narrow definitions and never promotes a sample to full closure.

## Reusable offline checker

`render_dependency_audit.py` takes `--unity-root`, `--client-root`, `--witness-index`,
`--conversion-manifest`, `--render-manifest`, `--scene-index` and create-new `--output`.
The client root contains `client/assets/maps/...`; original root contains `Assets/...`.
All indices/manifests are pinned; source reads are bounded64MiB per scene and2MiB per
small witness, with bounded gzip decoding. It performs data-only lexical reference
checks, not Unity import/YAML object construction or game execution. Offline roots are
caller-controlled inputs, not a hardened runtime filesystem. New witnesses require a
reviewed index/snapshot/pin refresh.

`verify_render_dependencies.py --config-root config` checks189 queries, null uninspected
maps, optional snapshot absence, tamper rejection and detached results. Existing1,723
query identity checks plus resource/readiness/GUID validators also pass. No GUI, Host,
client, listener, gameplay or deployment was run.

# SceneInventory / catalog audit publication, 2026-10-26

The authoritative current interpretation is **43 unique scene bundle names:
29 retained baseline + 10 configured recovery candidates + 4 catalog-only**.
This packet newly admits **zero** scenes. It is not evidence that all scenes
are playable, GPU-rendered or backed by recovered native navigation.

Read [COUNTING-SCOPE-CORRECTION.md](COUNTING-SCOPE-CORRECTION.md) and
[SCENE-INVENTORY.md](SCENE-INVENTORY.md) before the older catalog report.
The earlier catalog report predates the typed-reader packet: its statement that
TextAsset/container objects were not yet parsed is historical. The separate
typed-reader evidence now proves one AssetBundle plus one catalog TextAsset,
not scene/NavMesh objects.

The earlier `CATALOG-VERIFIED.md` shorthand “519–522” means catalog-only name
candidates, **not proven original map/scene IDs**. Their original map references
are nullable; numeric keys 519–522 address Texture2D mapbound entries. Likewise,
150 is a pinned-tree name-set difference, not 150 missing normal game maps or an
automatic acquisition/development target. Exact absence reasons remain unknown.

## Included and deliberately omitted

The reports, compact summaries and call-chain/counting evidence are copied
byte-for-byte. `SOURCE-LATEST.json` preserves the original scratch index; its
paths are archival references, not claims that every file is in this packet.
The 338 KB exact inventory snapshot and unchanged 33-test tool are under
[`tools/jx2res-scene-inventory`](../../../tools/jx2res-scene-inventory/README.md).
The adapter's explicit external-input manifest records all prerequisite hashes.

Not included: original uploads or bundles, `worlddb.bin`, raw/decoded script
payloads, 8.54 MB exact catalog JSON, 17 MB catalog index, 3.58 MB map matrix,
venvs/wheels, game assemblies, runtime/save files, tokens or caches. Large data
remains external; the tool fails closed without its exact prerequisites.

## Reverification and provenance boundary

This integration reruns the original SceneInventory 33 tests, catalog 25 tests,
and source-matrix 17 tests against retained pinned inputs, and separately tests
the published relocation adapter with the same 33 original tests. Those passes
must not be summed as distinct new coverage. The catalog/matrix suites remain
external-workspace tests; only the SceneInventory adapter is newly packaged here.
The input SHA checks preserve the source 29-map baseline without rerunning it.

The separate pointer packet retains its actual engine run at world commit
`703a35ef583f58390e02f07d037593750535a3ee`, client DLL SHA256
`8a55654f58e0206ee67b50dedc84614ca1e2719603a2de6646287246f7322991`.
Neither this audit nor frozen-packet verification executes main
`a6e24dcf6a4d7c3c2e7689a2213c23720beb9260` or credits it with that runtime run.

Fresh integration logs and all exact reproduction commands are in
[`docs/publication-evidence-integration-20261026`](../../publication-evidence-integration-20261026/README.md).

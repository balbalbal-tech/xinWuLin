# all31 independent expected coverage

Frozen input: integrated manifest `b7aa79afea00b2d5311ef54a6cf707d1b407b6836d8d9ecd8f490973f2e03a9e`. This package does not alter it or run the engine.

## Results

- 31 maps: 29 native navigation, 168/170 explicit NEW source-road radius-0 point navigation.
- 748 retained source NPCs, 6097 retained source monsters, 78 retained source portal carriers; 31 separate NEW guides.
- 6088 eligible, 9 readonly, 6077 auto-respawn, 11 eligible source-respawn-false.
- 11 source-monster-zero maps: 2,12,22,25,29,33,38,71,107,168,170.
- 12 eligible-zero maps: above plus 67. Map67 has one readonly source monster; it MUST remain mounted.
- Map36: 930 source/eligible monsters, 30 health pages at32. Eligible-zero maps still emit one empty health page (not registry source-budget zero pages).
- Physical consumed map closure: 20671 unique files / 1430838425 bytes. Every map/ground/render/native-or-NEW-navigation payload and referenced PNG is present with exact integrated staging and content pins. Rendering draw→material/mesh/animated-frame→texture links, consumed array indices, PNG headers/dimensions, source scene/revision joins and selected navigation hashes verified.

`expected-coverage.json` is deterministic, with requested per-map ID sets and monster source flags. `resource-closure.json` binds each map's actual consumed files. No source files/outputs or assets are copied into this fixture package.

## QA consumption

Import `scripts/verify.py` with this package's scripts directory first in `sys.path`.

`verify_map(observation, fixture)` requires:
- `mapId`, `runtimeMapId`
- `actorEntityIds`: recursive current `ConfiguredWorld_<id>` actual `Actor_<id>` node IDs, INCLUDING hero1, source NPC, all source monsters (readonly too), and NEW guide.
- `portalCarrierSpawnIds`: recursive actual `PortalNpc_<spawn>` IDs; source carriers plus one NEW guide.
- `hpEntityIds`: actual actors owning their admitted original combat HP control; existence, NOT current visible or HP>0. NPC, hero, guides and readonly monsters must not have it.
- `healthEntityIds`, `healthPageCount`: complete admitted wire health snapshot. Root QA must separately verify all page indices/hash/epoch/instance/life; ID coverage alone does not authenticate wire data.

`verify_all(observations, fixture)` requires exact31 distinct maps; accepts reordered observations but rejects duplicates and omissions. Optional role-specific ID fields, if supplied, are compared exactly too. Runtime changes in death/respawn do not remove expected actor identities. Fixture `respawnEntityIds` is source-authorized capability, not observed revival.

`verify_resource_manifest(closure, project_root)` rehashes consumed assets and fails as `staging_dependency_missing` for absent files. It never concludes original resources are missing. Exact source portal presence does not establish live navigation/contact availability. The NEW worldmap route is selection/approach/contact/Travel, not arbitrary authorization.

Run `python3 scripts/test_coverage.py` from anywhere. Synthetic positive observations are tests of the verifier, NOT actual engine results. All engine, visual/pixel, Windows and gameplay acceptance remain NOT_RUN by this lane. Original GS completeness, dynamic spawns, original balance, and full native road equivalence are not claimed. Known NPC models absent only from this staging retain the product's explicit Wulai fallback.

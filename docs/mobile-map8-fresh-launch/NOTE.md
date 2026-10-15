# Explicit fresh mobile Map8 launch

This adds a user-selectable fresh-session map bundle to the repeated mobile profiles. Defaults remain Map25. It does not implement live 43/44 cross-map travel.

Use the existing repeated server arguments plus `--mobile-map 8 --mobile-navigation <repo>/client/assets/maps/10008_quanzhoufuxi/navigation.json.gz`, with a new absolute `--data-dir`. Keep the existing Quanzhou `--adventure-navigation` and checked bootstrap projection: those support the independent legacy catalog and Hero appearance; their Map25 NPC is never admitted in Map8. Client retains its repeated/ordinary profile flags and selects resources from received44.

The Map8 save marker appends `/fresh-mobile8-scene8-resource10008-gs105-v1` to the existing profile. Map8 creation atomically stores the player, business actor and binary64 metric record. Wrong-map markers and save domains are rejected. Existing Map25 saves are not migrated.

## Evidence and explicit NEW policy

The original `worlddb.bin` SHA256 `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7` has MapInfo8/type1/sceneId8, SceneInfo8 `worlds/maincity/10008_quanzhoufuxi`, and ResourceModel8 `10008_quanzhoufuxi`. The existing native navigation export is48,208 bytes, SHA256 `554b8fee65899f0d2719b07ccbf88c0ef31923591c63219510ca8590ba57bb47`, with1225 polygons.

Business GS105 identity uses the already-existing NEW metric bridge: Unity anchor(43.047934,50.666993) maps to business(1000,1000), scale(.32,-.16). Walkability uses the actual Unity polygon provider. This is not an original GS coordinate conversion. Original GS105 `.wor` has inclusive regions(85,87)..(101,101); the original trap's NewWorld(105,1594,3198) shifts each script coordinate left5, giving(51008,102336). Neither is substituted for the NEW Unity arrival.

Map8 initially admits only the Hero, with repeated movement and durable position. It does not transplant Map25's 野叟 or invent Map8 NPC positions. Historical native construction seed is not current spatial authority; metric binding clears native location/context and exposes the selected metric world policy.

Validation is a bounded paired client/server TCP test and Debug compilation. Full Map8 geometry/textures, Windows execution and runtime cross-map travel are outside this check. Existing repository resources must be present when the actual Godot client loads Map8.

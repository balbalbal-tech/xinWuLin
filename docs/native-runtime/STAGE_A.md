# Source-backed native NPC / role / item host

The opt-in `--unity-runtime` mode uses the freshly decoded Unity source exports pinned to `10997606fbcb870f23762487239e6a5fa9f7db72`. The existing independent reconstruction remains a separate `demo-fixture` mode. Native saves have an explicit `unity-source` identity; opening demo saves in source mode fails instead of silently converting inventories or progression.

## Runtime contract

- Requires `--catalog client/assets/maps/catalog.json` and native navigation sidecars; no road-only fallback for source mode
- Loads all 68 original neutral NPC spawns: 65 on native map25/client10025, three on native map1/client10001
- Stable neutral identity is the native spawn ID plus `unity:<nativeMap>:<spawn>` source key, never role- or model-ID substitution
- NPC positions/headings remain original Unity XYZ/degrees, including positions outside walkable navmesh. Only player movement uses navigation
- Model IDs/resource names, original prefab default animation, model scale and left/right props are transmitted independently
- Native service rows retain their type/parameters with `Supported=false`. Merchant names never authorize an invented transaction
- Only verified role1011 is enabled in this slice: career1, size1/Man_1, original hair/face/body/legs1135/1136/1137/1138, birth(-21.2317008972,0,-29.5210895538)
- Item1001戒刀×1 begins unequipped. Its UIItem icon joins native `itemIconId=10001` through `auto_resource_texture` to exact `UI_Item/wea_bla_003a0`; model3009/wea_knife_5, hand2, attach11 come from the source equipment row
- Equipping is an authoritative inventory operation; it does not invent a native attack formula
- Native experience is a separate durable long-valued cheque balance. No old demo0/30 XP curve, leveling, loot, skill fees, mount grant, forge or item-effect fallback
- HP1/MP0 are explicit non-combat host sentinels, not recovered combat attributes. `CombatStatus=native_combat_host_unavailable` exposes this limit. Source combat configuration is a separate slice
- The existing map-travel opcode is retained as an explicit reconstruction inspection facility. It is not represented as an original NPC carriage/teleport service
- New protocol fields default safely for old demo callers. Authentication advertises `RuntimeMode` before character creation

## Source anchors

- `Character/PlayerController.cs:890–917`: missing-equipment fallback reads index1 of each original role body-part list
- `Character/Item.cs:225–228`: icon lookup uses the native item prototype icon ID
- `Character/Creature.cs:14–40`: original spawn identity and neutral interaction test
- `Data/CharSpawnPoint.cs`, `Data/CharPrototype.cs`, `Data/NPCFunction.cs` and decoded exports preserve original spawn/model/service fields
- `docs/runtime-data/NATIVE_EXPORTS.md` and `ITEM_ICONS.md`: exact schema, join evidence, source hashes and limits

The stricter authoritative interaction gate currently uses the source `interactiveBestDist` (1 unit for these rows) as its distance cap. This is an explicitly implemented gate, not a claim that the missing original server used the same maximum distance.

## Validation

Fresh native TCP run: **2/2 scenarios, 487 assertions passed**. Existing fast demo suite: **29/29 scenarios, 2,409 assertions passed** (real-clock timeout scenario intentionally excluded by the existing `--skip-timeouts` option; not claimed here). The first test run caught a test harness waiting for “within0.1” while asserting exact final position; the harness now waits for exact arrival and stopped movement before restart. No existing TCP assertions were changed.

`tests/NativeRuntime` uses real framed TCP connections to a running GameServer. It checks complete source population/XYZ/heading/model identity, original role creation, icon/model/inventory, invalid and cross-map NPC interactions, authoritative equip, explicit unsupported operations, restart/relogin preservation, source data failure and save-mode separation. Existing demo test assertions are unchanged.

Run with .NET8:

```
dotnet run --project tests/NativeRuntime -- "$PWD"
```

No Lua or uploaded GS executable is run. All export JSON remains data; no source callback is executed.

# NEW source-bound combat client + quest1202 adapter

Ten production source files in `overlay/client`, layered over the frozen quest1201 client. They do not modify the frozen package. Root owns engine acceptance and Git integration.

## Dependencies and integration

1. Frozen `new-world-quest1201-host-20261026` actual client source/resource baseline.
2. Latest `new-world-combat-host-20261026/overlay/shared` typed wire declarations and client `Business/New_ConfiguredWorldLaunchOptions.cs`, `New_ConfiguredWorldClientInputs.cs` (or exact filenames in that overlay). Host mode/registry handshake must match before any combat packets are admitted.
3. All three production UI classes from `new-world-quest1202-ui-20261026/overlay/client/UI`, plus its six pinned existing TaskForm resource dependencies. Original task1202 is 血战天阴教, three prototype1087 kills, 200Exp preview. Missing source description remains explicit.
4. Exact registry `new-world-authoritative-combat-core-20261026/config/monster1087-registry.v1.json`, SHA256 `9cce02369e903265a499a791a8ca6454b3f4058590aa92fea0a758788c1c8073`.
5. Exact Wulai/HP-atlas runtime closure pins (4 actual files) are in `evidence/runtime-resource-pins.json`. Existing Wulai model `res://assets/characters/monster_10019.gltf` and original overhead health atlas bg_0033/bg_0038. Atlas failure is an explicit error, never fabricated graphics.

`build/prepare.py` materializes its own physical full client/shared compile snapshots and rewrites generated/actual input evidence paths, avoiding writes to frozen proofs. It imports root UI directly rather than copying ownership. No executable engine run, GPU scene, Windows package or playable acceptance is claimed by this build.

## Behavior and boundaries

- NPC menu labels and notices use a combat-only1202 inspection context. Default31-map read-only and1201-only wording/authority remain unchanged. Menu selection never directly accepts/submits; the separate authenticated TaskForm does.
- Combat opt-in mode is map1-only. Worldmap uses server playable IDs plus map1 guard; other catalog maps remain reference/unavailable. Normal 31-map mode unchanged.
- Portal > NPC > source Monster > ground click ordering. Worldmap/NPC/task1201/task1202 UI capture prevents incidental attacks. NPC1202 source menu choice opens fresh server Inspect only; Accept/Submit require explicit original TaskForm button and current opaque server capability.
- Attacks contain only version/request sequence/epoch/world revision/entity/generation/target revision. No client HP, damage, kills, XP, death or respawn claims; no automatic attack retry.
- Health uses seven complete hash-validated ordered pages of 210 targets. No partial publication. Initial source roster hash, position, role, generation/alive must match; later committed generation advance is independent of stale initial roster. Fresh global combat revision0 is supported; actual core target revision starts1.
- Exact same-revision refresh is idempotent; changed content, rollback, foreign instance, mixed pages, invalid source, same-life HP increase, unknown entity all fail closed.
- Only server complete health drives original bars and NEW dead-hidden/respawn-visible presentation. No original attack/death animation claim: Wulai remains explicit placeholder, NEW disappearance is not recovered original FX.
- 1202 correlated response requires exact mode/registry/source quest/source NPC identity, current connection/epoch/world/instance, monotonic store revision/hash. Progress cannot open a panel or grant capability. Inspect historical receipt never becomes current reward; only successful correlated Submit maps matching persisted +200 receipt.
- Session/profile/map invalidation, focus loss, close, timeout clear UI/capabilities; uncertain commit never retries automatically. Server remains authorization authority.

## Verification

Pure suite and static boundaries are in `evidence/`. Pure suite consumes actual Host-produced genesis roster/health fixtures in addition to negative mutation fixtures. Full actual GodotSharp client compile log is `evidence/client-build.log`. Tests do not prove actual pointer hit regions or scene rendering; root actual engine QA remains required.

Commands from workspace root:

```
source cumulative-compile-20261025/env.sh
python new-world-combat-client-20261026/scripts/check_boundaries.py
python new-world-combat-client-20261026/build/prepare.py
dotnet build new-world-combat-client-20261026/tests/Tests.csproj --configfile new-world-combat-client-20261026/build/NuGet.Config -m:1 --disable-build-servers -p:UseSharedCompilation=false
dotnet new-world-combat-client-20261026/tests/bin/Debug/net8.0/Tests.dll "$PWD/new-world-authoritative-combat-core-20261026/config/monster1087-registry.v1.json"
```

1201 historical receipt wording now says that the receipt records70 experience, not that the character currently has70. Only two exact strings differ from frozen1201; proof is `evidence/quest1201-wording-only-proof.json`. No numeric or authorization change.

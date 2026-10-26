# NEW map 168 playable entry

This adds one explicitly experimental scene to the configured-world entry, using original scene art and source road geometry. It is not recovery of the original NavMesh, actor-radius clearance, dynamic obstacles, original gameplay, or original GS map pairing.

## Entry and saves

Use the existing BAT menus, option 26. The configured-world launcher selects `config/configured-world/maps.NEW168.v1.json` and `runtime/new-configured-world-road168-v1-save` on both server and client. No save is deleted or migrated. The advanced `-NativeOnly` PowerShell option retains the original 29-map catalog and its original separate save. Server and client must use the same choice. Old menu 1–25 behavior is unchanged.

168 uses an explicit radius-zero point-agent rule and a NEW entry at (17.777938801303524, 0, 8.04623803528476). All 29 prior maps retain native navigation. Its source population contains no retained NPC/monster/portal rows; the visible guide and destination choices are NEW convenience rules, not fabricated original population.

## Actual verification

Cloud Godot 4.6.3 Mono headless run `20261026T151929Z` passed 25 → 168 → 25 through the actual UI and TCP host. 32 injected mouse clicks, 162 authoritative samples, 578 rendered samples and 575 render segments were audited. Real detours, invalid-target rejection, repeated clicks and stale cross-map pointers passed. 6,094 original renderers and 98 original textures were mounted. Engine and offline navigation audit exited 0; all owned processes stopped. 1,117 repeated assertion executions are not 1,117 independent features.

Final runtime client SHA256: be8a87aecd7f75c3d8866f0c15fd427926e5fe1fb69f8b76cb6f6fdee50f4167. Its 1,126 product source inputs are byte-identical to the frozen integration; a physical-layout rebuild was required because the earlier external `Compile Include` layout generated nonlocal Godot script paths. The first failed harness run is retained. The corrected PDB audit verifies all 3,257 physical documents and assembly identity, with zero mismatches. The older simple proof tool incorrectly assumed every PDB hash used SHA256; generated documents use SHA1 and were checked with the algorithm-aware auditor instead.

Server TCP tests independently passed authentication rejection, movement, boundary rejection, 168 ↔ 25 travel, stale epoch rejection and reconnect persistence. This is not Windows PowerShell execution, a physical mouse test, GPU pixel verification, or complete battle/quest/AI acceptance. Native Windows launcher checks remain static.

## Scope and remaining work

There are now 30 admitted maps in this opt-in NEW catalog, not 30 out of a proven 189-map game total. 189 counts configuration references, not distinct shipped playable scenes. Other scenes remain pending until their own resource, navigation and runtime checks pass. Original lighting/opaque LightingDataAsset recovery is not claimed.

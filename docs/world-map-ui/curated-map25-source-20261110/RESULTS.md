# Restored-source curated NPC helper: map25 partial scope

PASS481 pure-component checks, first attempt. This is a matching/sorting helper and frozen source evidence, not yet UI integration. The existing all-directory defaults remain unchanged. No gameplay/request/permission code is added.

## Verified source rule and actual data

Original RoleMapForm at docs/qa/map-availability-source-audit-20261030/original/RoleMapForm.cs first filters CreatureSpawn by selected map and nonplaceholder, then CharPrototype.isShowMinimap; it joins spawn.entry to MapNpcshow.Id and includes show=true, ordered by inorder. The visible name comes from character-name text, not MapNpcshow.name. It does NOT join the table's mapid: actual map25 spawn22611/prototype1138 has MapNpcshow.mapid2 and is correctly included. Three actual equal-order pairs are tested (29:22611/24873,43:24843/24887,26:24868/24876). Original comparison returns-1 on equality; NEW spawn-ID tie ordering is explicit, preserves every instance and does not claim original stable ordering.

754 actual MapNpcshow rows were decoded from original worlddb SHA53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7 using the verified source schema. The single-table stored/decoded SHA, row count, duplicate and unread-byte evidence is retained in source-mapnpcshow.json; schema is archived here. The existing server/data/unity_npcs.json is a68-NPC partial export (map25 has65, map1 has3), NOT a full original population. Joining those exact existing source records yields51 map25 candidates. verify-source.py recomputes these from all754 table rows and the68 exported NPCs on every test run.

## Helper and consistency scope

WorldMapCuratedNpc supports only map25. Current catalog rows must match source spawn/prototype/name/X/Z and be SourceNpc/nonmonster. Matching returns the original current catalog references; it neither invents absent rows nor caches previous-owner objects. Unknown map returns empty, with all-directory search still intact. Existing query matching is reused; rejected source identity/coordinate/role changes and unmatched queries do not broaden results. No new navigation authorization is derived from source flags or table membership.

Bounded decompression of the actual committed population.packed.v1.json, checked against compressed/decoded length/SHA and original worlddb identity, found65 current map25 NPCs and all51 exact matches. The test mirrors Main's plain NPC-to-catalog projection; it does not execute Main or its production loader. Decompression has a24MiB ceiling and never writes the20.8MB unpacked payload to disk.481 includes repetitive per-candidate checks, not481 maps or scenarios. Source4 PE/PDB compiled identities and11 input pins are checked.

## Resource and publication boundaries

First execution3.52s, group345092KiB/process194300KiB, peak610304B, exit0/no limit trigger; build0 warnings/errors. Original60s/group768MiB/process512MiB/32MiB guard and shared lock, preflight2415919104B/stop2281701376B retained. Inputs unchanged and lock independently reacquired/released. No Godot, Main, Host, original Unity/GS executable, network or save mutation.

No source worlddb binary, packed population copy, DLL/PDB, cache, player save or credentials is published. Original compiled binaries remain local; SHA identities are included. Tests use fixed local source paths and the existing committed data. The two source-basis files preserve the original closure if later UI enum/filter integration changes them. Coordinator must install the exact tested helper to client/UI/WorldMapCuratedNpc.cs; this helper alone does not create a visible UI mode.

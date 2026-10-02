# Reference server audit: balbalbal-tech/gs

Inspected 2026-10-02 UTC. Read-only static inspection through the connected GitHub connector; no binary or server execution, no CLI authentication, no production connection, no binary patching.

## Conclusion

This is useful reference material for the Godot + independent .NET 8 server migration. It contains **8,802 Lua files** and extensive readable gameplay/configuration data, alongside an opaque server executable. It does not establish exact compatibility with the current Unity client, nor supply verified native server source. The new server can proceed with explicitly chosen rules; the reference is a source of candidate schemas and balancing data rather than a dependency on recovering the original executable.

- Confirmed JX2 / 剑侠 lineage; exact release/build and compatibility are **unverified**
- Confirmed 19,392 files, 246,723,585 bytes (235.29 MiB) from complete, non-truncated subtree metadata
- Readable NPC, skill, item, map-index, progression, spawn-limit, loot and event-script structures exist
- No C/C++/C#/Go/Rust native/server source files found by extension in the full pinned manifest
- Licensing/provenance for redistribution remains unresolved
- Binary format/architecture/build ID/imports/stripping are **not independently verified** in this inspection

## Pin and reproducibility

| Field | Value |
|---|---|
| Repository | [balbalbal-tech/gs](https://github.com/balbalbal-tech/gs) |
| Visibility | Private |
| Branch | main |
| Commit | [5988037fa7f800370581c30c23d3b12a37655a9c](https://github.com/balbalbal-tech/gs/commit/5988037fa7f800370581c30c23d3b12a37655a9c) |
| Commit timestamp | 2026-10-02T15:48:13Z |
| Root tree | 7857f58738cf8ab9cc1715514162e8eb5d423481 |
| Commit parents | None, initial import |
| Client reference | jianxia2 at 10997606fbcb870f23762487239e6a5fa9f7db72 |

The commit message and `_size_report.txt` say 19,387 files. The actual committed tree has 19,392. The exact five-file cause was not audited; import-generated root metadata is present. Repository API size was 0 at inspection time and is stale/inadequate for sizing this newly imported repository.

Root-recursive metadata initially exceeded the connector/transport capacity. Inventory was completed by enumerating root, settings, script, data, each map region, and both log subtrees; each successful subtree reported `truncated=false`. No full clone was needed.

## Inventory

| Area | Files | Logical bytes | Important contents |
|---|---:|---:|---|
| settings | 1,588 | 28,809,127 | 698 TXT, 600 INI, 290 Lua |
| script | 8,562 | 56,956,665 | 8,512 Lua plus backups, tables and small images |
| maps | 9,203 | 120,458,830 | 9,111 DAT, 35 INI, 32 WOR, 25 JPG |
| data | 5 | 30,700,082 | 3 PAK files and 2 small text files |
| logs | 8 | 433,208 | Excluded from migration |
| _GAMESVR_LOG_ | 2 | 7,952 | Excluded from migration |
| Root blobs | 24 | 9,357,721 | Executables, scripts, configs, import metadata |
| **Total** | **19,392** | **246,723,585** | **235.29 MiB** |

Full-extension totals: 9,111 DAT; 8,802 Lua; 719 TXT; 650 INI; 37 WOR; 30 JPG; 13 BAK; 10 LOG; 3 PAK; 2 LU; 1 each JSON/ERR/PY/SH; 11 extensionless files.

Map payload is uneven: 北区 alone contains 6,749 files / 106,263,862 bytes. Avoid blindly cloning or expanding all assets in a storage-constrained workspace.

### Key packaged files

| File | Bytes | Git blob SHA |
|---|---:|---|
| data/maps_s.pak | 27,162,910 | ef81bca6a2989c585b2456036b11f3bec0ad2337 |
| data/settings_s.pak | 3,532,496 | a88deccfd26eadf9faa1763faf4c8dfa9e959aa5 |
| data/serverlist.pak | 4,673 | c51b3b7c8752449ccce96001720ff4adf8198770 |

PAK headers, compression, index layouts, integrity and parity with loose files were not verified. [server_package.ini](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/server_package.ini) also lists `update_s.pak` and `script_s.pak`, which do not exist in the inspected data tree. Runtime fallback/precedence is unknown.

### Root operational manifest

These are identities, not instructions to run them.

| File | Bytes | Git blob SHA |
|---|---:|---|
| `SO2GameSvrD` | 4,940,324 | `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc` |
| `bstart` | 150 | `b464cee45057c36215b2ea72a49c76ac797239e9` |
| `gdb.txt` | 90 | `8e60d6545b80561046cd81a21c3ca714a0e5c351` |
| `gdb_gs.ini` | 732 | `57631546603e5df60adcd59c413cf60b6c39975c` |
| `gs.err` | 40 | `763003e5a6766f23296cafef8d6c6e7edd61f7f3` |
| `license` | 416 | `7e698e9f15ecf1a48952d63be22172ed85dce5c6` |
| `nstart` | 379 | `313119ef705b7de88a5997dfb95c6e198f47913a` |
| `patch.py` | 169 | `6f1c2a8eb3bdba825bc3b7afb96aa4c9da6bf2b8` |
| `profile` | 1,059 | `76e52e076068c147a2a227e0d5bea1468572a6e9` |
| `resort` | 4,261 | `49afccef74315c681f563fe73bd297f2585cb725` |
| `run.sh` | 1,244 | `eec5aa91115b9fb022beeaff70d574f1f06cea98` |
| `server_package.ini` | 105 | `20fc8de0b302164bf2761324cf6e0f92e3d65319` |
| `servercfg.ini` | 424 | `a8507773f55d0ee9de33b3a6931e5787b150df3e` |
| `start` | 58 | `6a743bab00f636d9599535ec2c977b805cc3bd14` |
| `startgs` | 576 | `9e44ffc935b6eacfb29dac9d2f401b0a0d716aa9` |
| `verify_up2date` | 3,268,641 | `54510e3d954e0154bec248683a9c847f7e4d4692` |
| `verify_up2date_list.txt` | 1,130,461 | `43ac317a702500171b7a5a0aa485caec0cf75512` |
| `verify_up2date_ver.ini` | 1,576 | `6a822d4c641db882a1c4690699af56373adf4bb0` |
| `version.ini` | 20 | `7761c48509532be02fd8bb7fd17df60d11a67867` |

## Game identity and version evidence

1. [run.sh](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/run.sh) self-identifies as “Gamer Server JX2 2021 by Eopi” and invokes `SO2GameSvrD`
2. [maps/map_list.ini](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/maps/map_list.ini) points to the image named 剑侠大地图2 and lists 泉州、桃花岛、龙泉村 etc.
3. [settings/item/weapon.txt](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/item/weapon.txt) includes 少林、武当 and their routes; map/script trees include 藏剑山庄, 明教 and other JX2-related locations/systems
4. The initial import is labeled 三国 and includes a 三国势力 script directory. This could reflect customization/import labeling; it does not identify the complete game's official version
5. [settings/gs_version.ini](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/gs_version.ini) contains `GameSvrVerion=666`; [version.ini](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/version.ini) contains `Upper=1`
6. [verify_up2date_ver.ini](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/verify_up2date_ver.ini) carries updater app version 2.0.0 [2018-05-02], a gs manifest date in November 2018, and different auxiliary-component dates. These are updater manifest fields, not proof of the active server executable's build

**Confidence:** high for JX2 lineage; insufficient evidence for exact product release, locale, matching client build, or original-rule parity. Chinese content and Vietnamese startup/customization paths coexist.

The existing client's `Docs/服务端还原开发流程.md` describes a same-size GS executable and claims ELF64/stripped and “only socket+调度+校验.” These are pre-existing, unverified assertions. Matching size does not prove hash identity, architecture or division of native versus Lua logic. Do not repeat those claims as findings from this audit.

## Candidate data and migration use

| Domain | Verified source | What can be extracted | Required normalization |
|---|---|---|---|
| Map identity | [maps/map_list.ini](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/maps/map_list.ini) | Numeric map ID, name, relative map path, map position, drop-file reference | Use maps/map_list for identity; settings/map_list contains display points and is a different schema |
| Map topology/markers | [settings/map_traffic.ini](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/map_traffic.ini), [settings/map_links.ini](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/map_links.ini) | Map-specific point, target point, target index, labels/icons; map-link UI rectangles | Distinguish visual markers/hotspots from actual authorized traversal; validate against map geometry |
| Region bounds | [maps/江南区/明教.wor](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/maps/%E6%B1%9F%E5%8D%97%E5%8C%BA/%E6%98%8E%E6%95%99.wor) | Text MAIN section, rect, color, wind and version field | Rect is in legacy region units; not Godot world coordinates |
| NPC templates | [settings/npcs.txt](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/npcs.txt) | Template name/type, elemental series, HP, speed, frame timings, respawn, resource name, hit/crit/evasion, physical/internal defense, AI, four skill slots, loot, level and XP | Explanatory rows follow headers; name-based template keys; map IDs/resource IDs require explicit mapping |
| NPC behavior | [settings/npc/npc_settings.ini](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/npc/npc_settings.ini) | Idle regen delay, chase/give-up/escape times, pickup limit | Seconds versus frames must be retained; policy is implemented in new authoritative server |
| Spawn limits | [maps/江南区/龙泉村.ini](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/maps/%E6%B1%9F%E5%8D%97%E5%8C%BA/%E9%BE%99%E6%B3%89%E6%9D%91.ini) | Template name, level range, population limit | Does not by itself provide spawn coordinates, collision or navigation |
| Skill definitions | [settings/skill/skills.txt](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/skill/skills.txt) | ID/name, levels, faction/route/series, target/weapon constraints, range/radius, timing, projectile IDs, level-script paths | Retain stable source IDs separately; resolve legacy units and script references |
| Skill curves | [script/skill/skillfunctions.lua](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/skill/skillfunctions.lua) and [script/skill/普通攻击/普通攻击.lua](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/skill/%E6%99%AE%E9%80%9A%E6%94%BB%E5%87%BB/%E6%99%AE%E9%80%9A%E6%94%BB%E5%87%BB.lua) | Piecewise level curves and declarative damage/state factors | Parse an allowlisted data subset or manually port selected formulas; do not execute arbitrary repository scripts |
| Equipment | [settings/item/weapon.txt](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/item/weapon.txt) and settings/item/{cloth,cap,shoe,ring,horse,...}.txt | Genre/detail/particular, requirements, durability, damage, visuals, scripts, trade/discard flags | Composite item keys; comments and localization are not IDs; map resource names to exported Godot assets |
| Consumables | [settings/item/usable.txt](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/item/usable.txt) | Stack limit, recovery attributes, duration, cooldown, visual/script links | Frame-based durations, blank/default values, effect stacking and item IDs require explicit rules |
| Loot | [settings/droprate/blueboss/npcdroprate1-10.ini](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/droprate/blueboss/npcdroprate1-10.ini) | RandRange, rates, level limits, composite item references | Validate referenced items and weight denominator; do not infer probability semantics solely from field names |
| Progression | [settings/uplevel.txt](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/uplevel.txt), settings/player/* | Level/XP/potential points and player configuration | Define cumulative-versus-per-level XP and movement scale explicitly before adopting |
| Lifecycle/events | [script/global/main.lua](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/global/main.lua) | Server/login/logout/death/daily/weekly callback registration and module organization | Native callbacks and bindings still need independently implemented semantics |

### Small verified examples, not adopted production defaults

- `npcs.txt` has 狐狸 HP 855, movement 10, respawn 720 game frames; 木人桩 HP 5 and 木人桩2 HP 100,000,000. This variation emphasizes validating a selected gameplay slice rather than assuming balanced defaults
- Skill 1 is 空手普通攻击. Its row gives UseRange 96 and references the ordinary-attack Lua script; the script declares `damage_life` with 100% basic-attack factor
- The curve helper documents piecewise level-based attributes, default linear interpolation, and damage factors combining stats, weapon damage and constants
- NPC settings specify a 15-second idle recovery delay, 15-second chase duration, 10-second give-up duration and 3-second escape duration
- Player settings give Walk 5 and Run 14 in legacy units; they are not directly Godot units/second
- Uplevel starts level 2 at 10 XP, level 3 at 20, level 4 at 40; exact accumulation semantics remain unverified
- 龙泉村 lists fox level 1–5 / population 80, 草寇 level 8–10 / population 70, 白雕 level 8–10 / population 40

## Proven limitations and validation hazards

1. **Config inconsistency:** 龙泉村 declares `NpcSorts=2` but has NpcSort0, NpcSort1, and NpcSort2. It is unknown whether the runtime ignores the last section or treats the count differently
2. **Missing referenced loose file:** maps/map_list references `settings/droprate/npcdroprate10.ini`; the pinned settings tree has no such file, and its direct fetch returned 404. It may exist in a PAK or be stale; neither possibility was verified
3. **Mixed/legacy text decoding:** many fetched Chinese files decode usefully; settings/player/life_level_inc.txt is visibly corrupted by the connector's text decoding. Even requested base64 of line-selected content encoded the already-corrupted text. Do not ingest these decoded bytes as canonical data. A future byte-preserving, authorized fetch must verify actual encoding and blob hashes
4. **Duplicate families:** settings/cap.txt and settings/item/cap.txt have different hashes, likewise cloth variants. Do not silently choose one as authoritative
5. **Loose versus PAK precedence unknown:** an apparent loose-file edit may not be loaded by the original server; no runtime was started to test it
6. **Map geometry opaque:** Region DAT metadata is available, but bytes/layout/navigation/collision were not inspected. Images or WOR rectangles alone cannot establish walkable areas
7. **Native bindings remain opaque:** Lua calls include event registration, player/item/task functions and SendScript2VM. Readable scripts do not implement their host functions, packet transport, persistence, RNG or all combat semantics
8. **Client mismatch risk:** the inspected client uses binary-serialized ItemPrototype/SpellPrototype structures, not these text schemas directly. Neither source IDs nor payload layouts should be equated without a mapping
9. **Operational scripts are unsafe migration inputs:** nstart/bstart contain process-kill commands; nstart invokes privileged shells; run.sh rewrites a deployment IP. They were read, never run, and must not be copied into the new startup path
10. **Operational/private material exists:** deployment endpoints, logs, import metadata and a credential-named artifact are present. Exclude them from public output, generated templates, new config and source-control commits. No credential value or deployment address is included here

## Licensing and binary boundary

The only root license-named file is 416 bytes. Text fetch fails with a non-UTF-8 error. It is not evidence of an open-source license or redistribution permission. No readable LICENSE/COPYING/NOTICE grant was found by filename in the complete tree. A gameplay file called notice.lua is unrelated.

The user's reference authorization enables inspection in the authorized task, but does not establish rights to redistribute third-party code, assets or a legacy server binary. Keep the new implementation and demonstrator's original code separate from imported/reference material. Resolve provenance and permitted use before public publication or bundling.

The server binary's size and Git blob hash are verified. ELF class, CPU architecture, interpreter, dependencies, build ID, symbol table and encryption/compression are not. The connected text fetch route cannot provide a reliable binary inspection here. Private binary retrieval through a separately authenticated CLI route would need expanded authorization for this repository; it was neither requested nor attempted, and is **not needed to continue the independent prototype**.

## Recommended use in the current migration

1. Continue the independent server's documented transport and authority model: server-owned movement bounds, target/range checks, cooldowns, HP/death, loot and inventory mutations
2. Keep a small original ruleset for the first playable loop. Use the reference's schemas to structure data, without claiming original-server parity
3. For a later authorized data-import slice, choose one map, one NPC, one skill and one item; preserve source commit/path/blob SHA plus source key in a separate mapping record
4. Validate encoding, header/comment rows, defaults, duplicate keys, cross-references, integer ranges, time/coordinate units, and output determinism
5. Convert validated selected data to explicit UTF-8 JSON/CSV for .NET/Godot. Do not embed a general legacy Lua VM or execute arbitrary scripts for the first slice
6. Keep binaries, operational scripts, logs, credentials, serverlist and license artifacts out of runnable artifacts. The original server need not be started
7. Only after requirements demand it and authorization exists, retrieve a limited binary sample for static ELF/PAK/Region inspection. No live-service contact, protection bypass or original-server execution is required for this report

## Verification status

- Passed: pinned branch/commit/tree metadata, complete subtree inventory, size totals, selected readable schema/script inspection, local client-document comparison
- Not run: executable, startup scripts, Lua VM, original server, PAK extractor, networking against a production service
- Not established: exact game release, original packet compatibility, ELF details, full data consistency, legal redistribution rights
- No files changed except this report; no reference binary downloaded; no full clone


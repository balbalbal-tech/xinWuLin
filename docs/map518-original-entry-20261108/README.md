# Tianlao518 original teleport candidate, not runtime admission

This increment depends on `9ebbbbce94cf9ba368ee9eba179d4f9e7de41ac8`. It supplies an original-data-backed entrance candidate and a fail-closed verifier. No configured-world profile, runtime map roster, travel eligibility or player save is modified.

## Exact sources

Original `balbalbal-tech/jx2Res` commit80d85636b0cd82bd5f334a2a6a360f507f4abdb7, `vn.adnx.jx2/assets/worlddb.bin`:3607550bytes, SHA25653a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7. The actual LFS payload was retrieved once through normal Git LFS and matched its pointer. This equals the historical project configuration source hash.

The source witness contains only the three exact compressed table blocks (23004bytes before base64), their offsets, lengths and SHA256. It avoids duplicating the full binary. All five original reader-support/schema files are pinned to the exact Git blobs and SHA256 from `balbalbal-tech/jianxia2` commit10997606fbcb870f23762487239e6a5fa9f7db72. They are parsed declaratively by the existing safe Python decoder; no original client code is executed.

The verifier decodes complete map_info, scene_info and teleport_point tables, checking row boundaries, duplicate keys and unread tails before selecting map518. It refuses ambiguous/missing destination rows, mismatched IDs/map types/scenes, nonfinite or out-of-scene coordinates, and points outside the original navigation polygons. It never replaces an invalid source position with a nearby walkable point.

## Correct identity and coordinates

- teleport_point **Id759**, name天牢, destination **map_id518**, map_type1: `(26.525400161743164, 0, 35.26380157470703)`, orientation0, radius0, trait0.
- Teleport Id518 is a different record: destination map108, 古阳洞一层-龙门镇. Matching record ID to map ID would be incorrect.
- MapInfo518 identifies scene518 and type1; the scene resource is `worlds/maincity/10518_tianlao`.
- MapInfo518 `pop_map_id=2` and its pop position describe a destination in map2, not an entrance to518.
- Source XZ lies strictly inside native polygon49. Godot source coordinates are `(x, y, -z)`. Original y0 is retained; the native flat navigation surface is y0.009411288425326347. The candidate records this vertical difference rather than silently overwriting the original value.

A genuine teleport-point record does not by itself establish who can use it, the original enabling NPC/script, cooldowns, server permissions or prison/release logic. Those remain unverified. The output deliberately says NOT_INSTALLED_NOT_OPEN.

## Formal integration blockers, inspected without bypassing them

`client/World/MapLoader.cs` loads `map.json`, `navigation.json.gz`, `ground.json.gz`, and `rendering.json.gz`. The isolated glTF and NavigationMesh `.tres` produced by preceding work do not automatically satisfy that loader's resource contract.

`shared/New_ConfiguredWorldNavigationPolicy.cs:RequireRuntimeAdmission` rejects maps without NavigationReady unless a specifically supported experimental profile is selected. Map518 still has SourceReferenceConversionFailed and null navigation/entry fields in the shared configured-world and source registry snapshots. Simply changing the flag would skip required asset and navigation identity integration; this increment does not do that.

The original entrance evidence removes one unknown. Client-format scene conversion, original animation/sorting behavior, original travel activation conditions, authoritative server navigation integration and an isolated actual-client acceptance test remain separate tasks. This is not proof of map opening.

## Reproduce

`python3 tools/map518-entry-recovery/recover_entry.py --output <report.json>`

`python3 -m unittest discover -s tools/map518-entry-recovery -p test_entry.py -v`

Use the existing resource guard for validation. The input is the committed, hash-pinned original table witness; no network, account data, player storage or engine launch is needed.

## Actual verification

Complete189 MapInfo rows,189 SceneInfo rows and652 TeleportPoint rows decoded with zero duplicate keys and zero unread bytes. Four tests pass, including six rejection cases for wrong teleport ID, destination map, map type, scene bounds, original navigation bounds and nonfinite coordinates. Original guard exit0 in0.25seconds; no guard trigger. The200KiB sampled peak is a short-process sampling artifact, not a meaningful memory-peak claim. No engine/client/Host was launched, and the runtime window was released after validation.

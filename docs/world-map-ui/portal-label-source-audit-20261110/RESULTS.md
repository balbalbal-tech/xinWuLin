# Default map 25 original portal map labels: read-only source result

First bounded audit completed exit0 in0.75s, group/process peak43044KiB, no guard stop. It decoded only the pinned string_text_list compressed segment to11525512 bytes/130767 rows and the separately pinned retained source to9546223 bytes, each below its16MiB hard cap, verifying exact SHA and EOF/tails. No decoded table was saved. Runtime output65536B;13 files preserved byte-for-byte; after preservation143360B. Shared lock released and reacquired to verify.

All3 static portal rows in default map25 match the existing production-projection fixture and original nonplaceholder/isShowMinimap/teleportPointID rules:

|Spawn|Current projected name (type13)|Original map label (type11)|
|---|---|---|
|281|泉州-罗浮山|罗浮山|
|282|泉州-泉州府北|泉州府北|
|283|泉州-泉州府西|泉州府西|

This is an original short-label difference, not proof the current object names are erroneous. Current View portal icons only expose names through tooltips; original RoleMapForm assigned the map text to nameLbl. This result supports considering a separate display-only short-label addition, not permission or destination changes. No production/UI changed here.

Exact identity comparison covered map/spawn/prototype/current type13 name/X/Z/static entityId. Current sourceRecordSha was preserved and validated for format, not independently rederived from original binary rows. The current fixture is a frozen real population projection used by the444native test, not live roster or admission authority. This audit did not validate default server portal availability, paths, movement or teleport. Same names do not merge distinct spawns; source keys and static identity duplicates are rejected. No11-label fallback to13/remark occurred. Only default map25 was joined; other maps remain unaudited.

The carrier retains9/13 textNames only, so it cannot answer type11 absence. Type11 was read from the existing pinned original worlddb string table using the fixed original schema/enum/TextMgr. This does not rerun old parse targets or decode the whole worlddb. The harness has absolute local source paths and binary inputs retained separately; textual publication alone is not advertised as clean-clone reproducible.

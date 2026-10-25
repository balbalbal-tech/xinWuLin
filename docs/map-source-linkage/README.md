# Original client map → resource-model identity chain

This closes an actual original-data gap, not another fixed map wrapper. The supplied
`worlddb.bin` (3,607,550 bytes; SHA-256
`53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7`) was recovered
and decoded using the pinned original declarative schemas and existing decoder.
The new catalog preserves all **1,679 `auto_resource_model` rows**, including every
original field, plus the **189 map → scene → resource-model joins**. All 189 resource
foreign keys resolve, and all 189 scene-info filename checks agree. No source row is
invented or normalized into an admitted gameplay map.

## Source-proven rule

At `balbalbal-tech/jian2Code` revision `28a9d045635b830e32b03ef55364de13c1c4f6d8`:

1. `GameSessionHandler.cs:595–612,4409`: protocol 44 (`HandlePlayerLoadMap`) reads
   `InstGUID` and passes its `MAPID` directly to `tblMapInfo.GetEntry`.
2. `InstGUID.cs:12–13`: `MAPID` is a `ushort` at byte offset 4 in the instance GUID.
3. `LoadingForm.cs:275–289,306–325`: `MapInfo.sceneId` becomes `AppState.SceneId`.
4. `AppState.cs:31–45`: that ID selects **`auto_resource_model.Id`**. The scene-load
   address is `Path.GetFileNameWithoutExtension(ResourceModel.strFile)`.
   `scene_info.strSceneFile` is separately checked by basename for consistency;
   it is not itself the actual load-address producer.

The same resource lookup and filename rule were independently read in
`jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72`,
`Assets/Scripts/Assembly-CSharp/Core/AppState.cs` (blob
`9d12f17410d39978958350cc1b6cc3833a3dce3f`). Its original ResourceModel schema is blob
`81ee5372f734c91b4829211c9b202eba88f9c822`. MapInfo and SceneInfo schemas match
jian2Code exactly after CRLF normalization. Full byte receipts and code anchors are
in `evidence.json`; no Unity code or server executable was executed.

For maps 8, 9, 25, the actual original `ResourceModel.strFile` values are respectively
`10008_quanzhoufuxi`, `10009_quanzhoufubei`, `10025_quanzhou`. The earlier relation
catalog's `worlds/maincity/...` strings remain preserved scene metadata; they should
not be mistaken for a validated physical asset path or the actual loading key.

## GS boundary remains unresolved

This rule starts with the **mobile protocol's** map ID, not a legacy GS map ID.
Original GS `settings/map_search.ini` calls 100/105/108 泉州/泉州府西/泉州府北;
the raw mobile database calls the same numeric IDs 天池/华山/龙门镇. Numeric identity
is therefore not a valid general cross-version join. GS `settings/map_list.ini` and
`map_links.ini` also describe legacy marker coordinates/targets, not a mobile foreign key.
Their exact GBK byte identities were verified; names alone never promote a candidate.

The exact missing producer is the **original mobile server's protocol-44
InstGUID.MAPID construction and source map registry**, or a separately evidenced original
legacy-GS→mobile conversion table. The inspected consumer performs no such conversion.
The known explicit NEW pairings remain unchanged; the other **691 associations remain
unknown**. Physical addressable assets, navigation, native-coordinate projection and
safe entry remain separate unverified requirements. Nothing here activates a map.

## Configuration tooling

The catalog is `config/source-map-resource-chain/catalog.v1.json.gz`, SHA-256
`46b8ac15b46fdc883ec942fa99ed57ed8f8cbc5650a0362af127f149a948b69a`.
Source identities always include the exact revision; no inferred prefix arithmetic is used.

    python tools/source-map-resource-chain/chain.py query --catalog config/source-map-resource-chain/catalog.v1.json.gz --namespace client-map --key 10997606fbcb870f23762487239e6a5fa9f7db72:25
    python tools/source-map-resource-chain/chain.py query --catalog config/source-map-resource-chain/catalog.v1.json.gz --namespace resource --key 10997606fbcb870f23762487239e6a5fa9f7db72:25
    python tools/source-map-resource-chain/verify_query.py config/source-map-resource-chain/catalog.v1.json.gz

Source export/re-import requires exact original bytes and the existing pinned decoder:

    python tools/source-map-resource-chain/chain.py verify --catalog config/source-map-resource-chain/catalog.v1.json.gz --decoder tools/decode_unity_worlddb.py --source-root UNITY_SOURCE_ROOT --worlddb WORLDDB_PATH

Use `export` instead of `verify` with a new output path to regenerate. Authoring paths
are caller-supplied locators, not runtime trusted paths. Source inputs are byte-pinned
and copied into a bounded schema view. The catalog reader requires its explicit full
SHA-256 and enforces 2 MiB compressed / 8 MiB expanded budgets, duplicate/NaN rejection,
and canonical revision-qualified query keys. Gzip timestamp and OS marker are fixed.

Configuration export/re-import passed. Query integrity checked all 189 joins, eight
sample queries, and six malformed/foreign/missing/tampered inputs. No gameplay, Host,
listener, GUI, client build or deployment ran. No new GS mapping or admission was added.

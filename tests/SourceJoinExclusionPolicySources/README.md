# Real source-only join policy tests

This test invokes the real GS package/VFS/catalog reader, SourceSpawnMapIdentity and SourceJoinExclusionPolicy.Compile/RequireCatalog. It uses the existing Jianxia2.BusinessHost.Tests friend assembly, not reflection, simulated policy code or a fake catalog. It does NOT invoke the dynamic runtime planner, allocate native entities, open a listener or activate maps.

Prerequisites: .NET 8; full project with the Host compilation fixes; original GS source revision 5988037fa7f800370581c30c23d3b12a37655a9c available locally. Original bytes are not included. Build this project normally. Run its DLL with exactly two absolute arguments: cases.json and an existing source preparation envelope whose four base LooseFiles and MapsPackageSha256 match the actual source snapshot. Its visual/nav fields are not consumed by this source-only test, and the envelope is never rewritten or deployed.

cases.json is an array. Each object has mapId, maps (absolute maps_s.pak path), loosePath (absolute original map INI path), virtualPath (canonical original backslash path), looseSha256, excludeIni (integer array) and excludeDat (integer array). For the four verified fixtures:

- GS106 龙泉村: virtualPath is backslash maps backslash 江南区 backslash 龙泉村.ini. Original INI SHA256 f63f9e9872409be63b42cae8052a3370a2769489f88a83a0cd49efeb08acc560. excludeIni is empty; excludeDat is [2].
- GS328 鬼门回廊: virtualPath is backslash maps backslash 中原二区 backslash 鬼门回廊.ini. SHA256 528019251ac9bf19c5ce89fbc930474e2c8b981acc58b609ef270d26036713b8. excludeIni [0,1]; excludeDat empty.
- GS600 王旗部落: obtain the exact original virtualPath from the already published source-closure report, not from the display name. SHA256 d53f45d652854a73457742035fb2114e58a229663f9bbebace059c68ac723d5b. excludeIni [0,1,4]; excludeDat empty.
- GS207 二龙山: obtain the exact original virtualPath from the already published source-closure report. SHA256 ea762f4246678e399fbf5d127e61101ca8e6d7b49d3faa12202c8a6f7999a10c. excludeIni empty; excludeDat [3].

The exact portable test case template beside this README contains all canonical paths; replace only the local absolute paths with your own verified source files. JSON backslashes must be escaped. These exclusions are explicit test-only NEW choices, not original GS equivalence, deployment defaults or authority to activate four maps. No source row is renamed or silently included.

The test checks source pins, deterministic exclusion ordering, RequireCatalog, mismatched inventory/INI/DAT rejection, exclusion of valid resolved sorts, removal of DAT still referenced by retained sorts, and duplicates. Every case must contain a retained resolved sort. The four real fixtures produced 56 assertions in the actual cloud run. Inputs are read only; JSON results go to stdout. No raw source bytes are printed or uploaded.

Scope: the full SourceJoinExclusionIntegration deployment suite is separate and has only been compiled, not run. It needs actual valid prior launch pins plus ready visual/binding/navigation cases, which these source-only fixtures do not provide. Passing these 56 checks is not evidence of map playability or runtime placement.

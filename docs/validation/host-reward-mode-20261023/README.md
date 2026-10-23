# Host reward and reader-mode integration

This cloud-only code verification pins commit `dd80a8a8dc8609b06d8ca8588d06c3ef328875e9`, then applies the exact frozen training reward candidate `d4e5a3b513fabd8846012fa9358c115a3877cd20a40735d959e6027ffa6eb17f` (9 paths, 4 production files) and Town cold Store candidate `2ec3e02eb32826a5fc926d374dfcb4bba3296d65623640fd2b4db2db9f2914d4` (4 test/document paths). It does not claim later main was separately built.

.NET SDK 8.0.426. From the isolated source root:

```sh
dotnet build server-business/Online/Jianxia2.BusinessHost.csproj -c Release -m:1 -nodeReuse:false -p:UseSharedCompilation=false
# Repeat these exact build flags for each tests/<name>/<name>.csproj below.
dotnet tests/StarterTrainingRewardPlan/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll "$PWD"
dotnet tests/StarterTownRewardPlan/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll "$PWD"
dotnet tests/MissingNpcSortsHostIdentity/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll "$SOURCE_SPEC" "$GS100_LAUNCH" "$PREPARE_ENVELOPE" "$GS100_NAVIGATION" "$NEW_OUTPUT_DIRECTORY"
```

The test process environment included the existing audited project Lua bridge path in test-only `LD_LIBRARY_PATH`; its hash is in RESULT.json. This records the environment, not evidence that the fixtures loaded or required the bridge. The NPC test uses the same exact verified local inputs as its published r2 validation, never generated substitutes except the explicitly labelled GS100 missing-key test copy. No original resource/binary bytes are included in this record.

Host and all three test builds: zero warnings/errors. Training 71, Town 95, NPC identity 1741 checks passed, total 1907. Both reward tests include fresh-process missing/tampered resource rejection, Lazy cached failure, restored-resource fresh-process recovery, and save-byte preservation. NPC result equals the independent r2 result, including unchanged default identities and complete synthetic missing-key preparation/load/revalidation.

Source identities were checked before and after execution: 1527 initial selected closure inputs, 3322 present tracked/overlay inputs after test expansion, zero drift. Host restore used 71 actual projects. Copies were isolated from other builds and old saves. No listeners, Godot, gameplay, original GS execution, original native entity allocation, or deployment. This is not game acceptance or proof that the 35 restored map catalogs are runtime-ready.

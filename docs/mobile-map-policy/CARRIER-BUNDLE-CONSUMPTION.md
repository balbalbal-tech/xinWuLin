# NEW carrier bundle identity consumption

## Actual gap and implementation

At baseline 54e9d6bdcb3a63c94831be1ca7f6f0931b8a1331, `client/Business/MobileBootstrapAssets.cs::VerifyGeometry` checked map identity but merely read the three sidecars. `client/World/MapLoader.cs::LoadMap` then consumed navigation, ground and rendering independently. A well-formed sidecar from another map was not rejected by cross-file identity checks.

Both real consumers now call `shared/New_MapBundleIdentityContract.cs`. The preflight retains existing AssetFile path/symlink/format/size admission and aggregate 80 MiB budget. Its map identity check remains. The actual MapLoader parses each sidecar once with the existing bounded NavigationMesh decoder (64 MiB compressed/decoded ceiling), validates those parsed snapshots, then consumes the SAME documents. Rendering is no longer reread/rechecked after validation. Preflight is not treated as authorization for later changed bytes: actual load independently validates its current snapshots. Texture, font, model, navigation-native, ground-policy and renderer schema checks remain; identity equality replaces none of them.

Real schemas differ deliberately:
- map: schemaVersion/id/name/sourceCommit and sources[scene] digest;
- navigation: schemaVersion plus navigation.kind and navigation.source.scene/commit (no invented scene-hash field);
- ground/rendering: schemaVersion, sourceCommit and sourceSceneSha256.

Required identities must exist, have the correct shape, and agree. Duplicate consumed identity fields and malformed sidecar payloads fail closed. Runtime historical digest locks are NOT added: consistently edited source-digest metadata can satisfy this equality contract but does NOT prove original-byte authenticity. The existing source-byte audits are distinct evidence, not admission inferred from this check.

## Unchanged authority/defaults

`OriginalGsPairingRecovered=false`. No original GS pairing or 691 unknown relationship is inferred. No new carrier is admitted, no portals/entries/spawns/protocols/saves are modified, no unknown plot is enabled. 25 and 8 retain existing modes; 9 remains diagnostic/domain-plan only and `MobileMapDefinition.Resolve(9)` still rejects. The change is NEW fail-closed consistency policy for converted asset consumption, not a recovered original-client rule. No map-query evidence, original data, configuration values or .csproj resources are changed.

## Checks and explicit limits

The pure C# contract compiles with .NET8 and actual shared assembly APIs. Three reviewed real payload sets (25/8/9) pass. Sixteen focused checks include swapped navigation/ground/rendering, one-sided digest change, consistent digest change, missing metadata, wrong revision/id/explicit carrier, duplicate identity, malformed gzip and map9 non-admission. Consistent digest editing proves equality ONLY, never authenticity.

Thin client compilation passed with cloud GodotSharp4.6.3: the complete changed MapLoader file; exact extracted VerifyGeometry/VerifyGeometryIdentity method bodies; current AssetFile source; exact extracted TrainingAssets.Font constant; and the new shared contract. Other public client API references come from the existing diagnostic client assembly. An initial attempt to include the whole unrelated TrainingAssets class failed because that older assembly lacks SourceModelLoader.HasExactLoadedSource. No shim for that API was added: the thin scope was explicitly limited to the changed geometry methods and their font constant.

**Historical initial boundary (now superseded by the full build below):** no complete latest client source checkout was materialized. Thin API/method compilation is not full-client build, GPU execution, renderer acceptance or gameplay validation. No Godot process, scene rendering, original code or user computer was executed.

## Reproduce contract checks

In a complete repository with .NET8 and its existing project dependencies:

```sh
dotnet run --project tools/map-bundle-identity-integrity/MapBundleIdentityIntegrity.csproj -- tools/map-bundle-identity-integrity/reviewed-bundles.json
```

The small fixture layout contains relative paths and exact SHA256 pins for the reviewed 12 payload files already in the repository; it contains no asset copies. Altered local assets must not silently be relabeled as the reviewed fixture. To test new coherent local edits, provide a separately reviewed fixture layout; runtime does not consume these test pins. Full client compilation requires the normal current Godot C# project and complete source/dependencies and was an initial downstream integration boundary, since completed below. No deployment is performed.

## Additional actual-project integration verification

The pinned full client csproj references `../shared/Jianxia2.Shared.csproj`. The pinned full shared csproj uses Microsoft.NET.Sdk default Compile items; only its three protocol subtrees are removed. There are no Directory.Build.props/targets in the pinned repository root/client/shared directory metadata. MSBuild evaluation explicitly includes `New_MapBundleIdentityContract.cs`; no project repair is needed. See `carrier-project-integration.json` for full project texts, exact Git/SHA pins and evaluation facts.

The actual unchanged shared csproj was built with all 176 existing current source/resource files plus the new contract: 0 warnings/errors. Subsequently BOTH complete changed client classes, including the original MobileBootstrapAssets namespace/usings/fields/all methods, compiled against that actual resulting shared assembly. This second build does NOT manually include the helper source. Its genuine current SourceModelLoader/TrainingAssets/NewTaskNpcVisualCatalog/AssetFile dependencies and exact original generated OrdinaryNpc presentation block were used, with remaining public APIs referenced from the old diagnostic client DLL. Result: 0 errors, 18 unsuppressed CS0436 warnings selecting current source types over old DLL types. No fake API was supplied.

This historical intermediate check strengthened the method-only check but was not yet a full latest Godot client build. Godot SDK is available; the remaining boundary is the complete current client source/resource/dependency tree not compiled together, not an SDK or permission denial. Normal full-repository follow-up commands are `dotnet build shared/Jianxia2.Shared.csproj` and `dotnet build client/Jianxia2.Client.csproj`; only the former actual project and the stated full-class subset are verified here. The 16 contract checks were not rerun for these integration-only supplements. Production code and behavior are unchanged from the reviewed 9-file candidate.

## Actual full client project build — final evidence

The complete fixed-ref client code directories and actual csproj inputs were materialized without large map/model/texture assets: 1,109 Git-verified C# files, the actual project/project.godot and seven explicit embedded JSON files. 843 exact inputs reused local bytes; 275 exact network inputs supplied the remaining code/resources. One read disconnected before any target/transfer file existed; one bounded retry succeeded. Protocol inputs were 34 exact local files. The original project and production three-file change were not modified to make compilation pass.

`dotnet restore client/Jianxia2.Client.csproj --disable-parallel -p:BuildInParallel=false -m:1 -nr:false --ignore-failed-sources`, followed by `dotnet build client/Jianxia2.Client.csproj --no-restore -m:1 -nr:false -p:BuildInParallel=false --nologo`, succeeded using actual Shared/WorldProtocol/AttributeProtocol project references and Godot.NET.Sdk4.6.3. **0 errors; 1 NU1900 warning**, retained: package-vulnerability metadata cache pointed to a read-only /home/agent path. No warning suppression, old diagnostic DLL, class extraction, fake API or asset substitute is used in this full build.

Portable PDB verification matched all 1,109 current physical C# source hashes plus 3 SDK-generated physical documents; 2,099 Godot-generated virtual documents are separately classified. Both complete changed client classes are in the PDB, and assembly references have no old/self client reference. DLL/PDB hashes, input counts, scope and retained log are in `carrier-full-client-build.json` and `.log`. Client/shared Git trees are identical between source baseline54e9 and publication based691. Asset metadata was scoped: characters and smaller branches have no extra C#; the very large flat maps/textures tree metadata transfer returned Transport closed, so no universal asset-file absence claim is made. No large assets were downloaded, and the actual source project build completed independently of that metadata transfer.

The earlier pending/thin-build descriptions above are historical, superseded for compilation by this completed actual-project build. No 16-test replay, game/GPU run, rendering acceptance, map admission, save change or deployment occurred. At completion 2.1GiB disk remained, exceeding the 1GiB reserved minimum.

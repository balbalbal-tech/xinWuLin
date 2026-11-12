# Whole Manual Control: real frame processing and HUD

Accepted isolated result on 2026-11-12: **4 cases, 17 assertions**, no production changes. The complete real Manual Control, state, View and helpers are compiled. Official Godot 4.6.3 mono SceneTree invokes _Ready/_Process; the fixture does not call those methods or TryRead directly. `case-output.txt` is the actual captured native log. `result.json` records the separate accepted compile/native identities, scope and accounting.

## Actual coverage

- Coalesced refresh while processing is disabled, then real frames issue one Read. A correlated schema 14 reply updates the actual Label text, authority metadata and real source FontFile.
- Enabled/issue callback gating drives actual visibility/disabled state, preserving a queued refresh until actual processing can send it.
- Invalidate clears actual authority metadata and resets Label text/entry state.
- QueueFree completes before success; the component and its actual children, including the complete View, are invalid.

Sender, current context, enable/permission callbacks and supplied schema 14 replies are doubles. This is not full Main, live communication, Host/TCP, server persistence, OS focus or GPU-pixel proof. The actual Manual form View.Show is not exercised. Its complete implementation is compiled, but its JSON/UTM resources are intentionally outside this HUD-only fixture. Only the original simhei font is required at runtime; system fallback is disabled and exact font metadata is checked.

## Preserved source recipe

These are actual fixture/project source files and a dependency recipe, not a claim that normal MSBuild, restore or a one-command runner was tested. No binaries, large assets, generated output or execution machinery are included.

1. Use the 15 repository-relative production sources listed in `dependencies.json` and the 6 C# files here, 21 explicit inputs. Keep production bytes unchanged. Map the official `New_ConfiguredManualLevelClient.cs` bytes to project-relative `client/Business/NewConfiguredManualLevelClient.cs` so its Godot script filename matches its class. This is a test deployment filename mapping, not a production edit.
2. Compile the ManualControlHud library using pinned .NET 8.0.428 compiler/net8.0 references and the official Godot 4.6.3 source generator. The 165 references are 163 framework assemblies, Release GodotSharp and real Shared, with no GodotSharpEditor compile reference. Shared retains 271 source documents and 11 resources.
3. Use C# 12, nullable, portable PDB, source embedding, SHA256 source checksums, deterministic library compilation, optimization disabled and Godot tools/platform symbols. Configure generator project paths consistently. Validate the actual new generated files. This accepted build produced 47 generated sources and 68 total PDB/EmbeddedSource entries: 21 input SHA256 declarations, 47 generated SHA1 declarations, with independent SHA256 and exact embedded bytes for every generated document.
4. Verify actual AssemblyHasScripts/ScriptPath registrations for Bootstrap, ManualHudProbe, NewConfiguredManualLevelClient, NewManualLevelView and SourcePrefabView. Preserve complete input identity as private ManualControlHud.InputIdentity. Verify PE/reference PE/PDB linkage, emitted references, all source/resource identities and Shared closure independently. Future builds must derive new identities rather than reuse these historical hashes.
5. Assemble an isolated project with supplied scene/project/deps/runtimeconfig, new component/Shared artifacts, official Debug runtime modules and the one original font. Construct the exact absolute-path contract consumed by SuccessorIdentity.Contract for that new deployment. Independently bind it to all files, expected absent items, resolver directory, argv/cwd/env, official runtime and actual compile receipt. An application-generated self-consistent JSON alone is insufficient. Bootstrap checks the contract and font before constructing ManualHudProbe.
6. The actual tools-enabled engine hosted from its official Debug GodotPlugins.runtimeconfig, using LatestPatch against fixed 8.0.34. The component runtimeconfig does not select the initial host. Do not alter official configuration or infer Release/Debug API equivalence from static metadata. No native run of another build is implied here.

## Identity and historical boundary

The component and typed Shared are observed in the same official noncollectible Godot PluginLoadContext, with metadata/resources matching controlled deployment. This does not prove their actual backing path or every loaded IL byte. GodotSharp, GodotPlugins and CoreLib keep actual-location checks. No last-loaded-path witness or general empty-location exemption is used.

An earlier command had a mistyped manifest argument and failed before acquiring the execution lock or starting any stage/SDK. Its 12288 bytes of evidence remain preserved; the later corrected compile and this independently authorized native result do not rewrite that failure.

Before this native run, retained execution evidence totaled 147718144 bytes. This run added 23351296 bytes, including 21520384 mirror, 1273856 native/cache/logs, 548864 supervisor and 8192 external evidence, totaling 171069440 bytes. Preparations are separate. Actual native duration was about9 seconds, with peak sampled group RSS 257843200 bytes, clean terminal scans and lock release. Results apply only to this fixture and exact accepted artifacts.

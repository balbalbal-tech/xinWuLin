# Real inventory view return boundaries

This batch preserves the actual isolated Godot UI fixture accepted on 2026-11-12: **7 cases, 196 assertions**. Production code was not changed. `case-output.txt` contains the exact final case lines; `result.json` records the actual artifact identities and scope. The source dependency blobs were rechecked at commit `04aa25a2da05e1197a9216c7fec49e6c29094b11`.

## What actually ran

Official Godot 4.6.3 mono, headless dummy rendering, a 960×540 viewport, real inventory/training Control trees and client states. Clicks use `Viewport.PushInput`, actual mouse motion, `GuiGetHoveredControl`, and real button press/release. They do not directly emit the target signal. Every scenario checks the real 1009 icon texture; all 16 original assets are checked before any CASE. Both views must actually become invalid after QueueFree before final PASS.

Owner/world/reply/route/transport behavior is explicitly supplied by fixture doubles. Local 12-row pagination is not protocol fragmentation. The clock is zero and does not test TTL. This is not a full Main scene, live communication, Host, Store, TCP, OS-input, GPU or pixel-rendering test.

The seven cases cover detail return preserving filters/page while rebinding; hidden-detail input retirement; refresh and page clamping; training return opening a fresh default bag; stale leases after reopening; owner replacement; and pending/prepared/unknown replies not resetting the bag. Read `Probe.cs` for exact operations and doubles.

## Pointer correction and retained failed attempt

The earlier native attempt exited 1 before any CASE PASS at `pointer_target_inside_viewport:ReadonlyItemDetailsBack`. Its runtime rectangle was not recorded, so the failed predicate does not establish the exact old geometry.

Only the test Click helper was corrected. Ordinary controls still require full viewport containment. The exception is narrowly restricted to the actual ItemTips `$closeBg` SourceDepthButton: choose an interior point in the intersection with the viewport, check clipping/visibility/disabled state and the control's hit-test, then require the actual hovered control to be that exact button. No production layout was changed. New diagnostics observed bounds `[-544.5,-703,2000,2000]`, viewport `[0,0,960,540]`, and a successful real hover/click at `[480,270]`. These observations apply only to the corrected run, not retrospectively to the failed attempt.

## Source and dependency recipe

This is a preserved fixture and dependency recipe, **not a claim that a normal MSBuild command was tested**. No project file or one-command runner is supplied. The accepted assembly was built with the official C# compiler and Godot generator directly. A new build/run needs its own generated identities and deployment contract; the historical hashes are not reusable approval for another artifact.

1. Take the 27 repository-relative production files listed in `dependencies.json`, plus the six C# files in this directory, as the explicit 33 compiler inputs. Do not include full Client/Main or replace real view classes with stubs. The assembly name is `InventoryReturnSuccessor`.
2. Use .NET SDK 8.0.428 / runtime 8.0.34, net8.0 reference assemblies, the official Godot 4.6.3 Release GodotSharp API, and Jianxia2.Shared. The accepted reference closure contains 165 references. Shared must retain its 271 source documents and 11 embedded resources. The official Godot.SourceGenerators package identity is in the dependency manifest.
3. Compile C# 12, nullable enabled, library target, portable PDB, source embedding, SHA256 input checksums, optimization disabled, and the Godot tools/platform symbols. Configure the official generator with the project root and its base64 form. Preserve the source paths at `res://Bootstrap.cs` and `res://Probe.cs`; verify both in actual generated AssemblyHasScripts and ScriptPath registrations. The accepted build produced 59 generated sources, not a hard-coded reusable list. Its 92 PDB documents/EmbeddedSource entries were checked: 33 SHA256 inputs and 59 generator SHA1 declarations, with independent SHA256 and exact embedded-byte checks for every generated source.
4. Preserve the complete input identity as the private resource expected by `SuccessorIdentity.cs`. Independently check emitted PE/reference PE/PDB identities, generated registrations, resources and references. The accepted artifacts are listed in `result.json`; neither binaries nor generated output are bundled here.
5. Build an isolated deployment with this `project.godot` and `Bootstrap.tscn`, the resulting component and Shared assemblies, supplied deps/runtimeconfig, and the 16 assets at their `target_relative` paths. Asset source paths are repository-relative; do not copy the whole client. The asset payload is 37,159,913 raw bytes and is intentionally not bundled.
6. Before launch, construct and independently validate the exact absolute-path contract consumed by `SuccessorIdentity.Contract`, including all module/file/resource identities and a fresh receipt path. Bind the project/config/deps, official runtime, command, environment, resolver directories and immutable deployment externally. An application-generated self-consistent contract is not sufficient verification. Bootstrap checks identity/assets before constructing Probe.
7. The actual run used the official Debug runtime APIs and `DOTNET_ROLL_FORWARD=LatestPatch` against a fixed 8.0.34 installation. The official tools-enabled engine initially hosts from GodotPlugins.runtimeconfig, not the component runtimeconfig. Do not edit the official runtimeconfig or infer Release/Debug API equivalence from static metadata. The observed native result establishes only this component's exercised behavior.

## Loaded identity boundary

Bootstrap and Probe are registered in the same component assembly. The component and typed Shared assembly are checked within the official noncollectible Godot PluginLoadContext. Their loaded metadata and resources correspond to a fixed controlled deployment mapping. This **does not prove their actual backing path or every loaded IL byte**. GodotSharp, GodotPlugins and CoreLib retain their actual-location identity checks. No last-loaded-path witness or general empty-location exemption is used.

Historical and corrected execution artifacts were preserved separately. The retained prior execution allocation was 69,484,544 bytes; the corrected run added 50,921,472, for 120,406,016 cumulative bytes. Preparation materials are excluded from those execution totals. This repository batch includes source and a compact result, not machine-specific execution machinery or large retained evidence directories.

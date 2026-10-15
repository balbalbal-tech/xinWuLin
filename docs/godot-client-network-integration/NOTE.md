# Actual Godot C# network integration build

2026-10-15: fixed xinWuLin commit4e877e904c14f5182f3f21e2b487df9ff328bfc8 successfully built the real client/Jianxia2.Client.csproj with Godot.NET.Sdk4.6.3 and .NET8.0.425, Debug, single MSBuild node and shared compilation disabled. Driver25517 naturally exited0 at19:32:54Z; elapsed1:34.87, zero warnings and errors. RESULT.json records output hashes.

This includes current Hero/remotePlayer/NPC86/87 consumers, remote64 route preservation and the final receive-deadline/keepalive correction. It is an integration compile of the actual Godot project and its source generators, not just Godot-free console fixtures. No production source changes were required by this build.

Inputs: official root tree and all ten client source-directory subtrees at parent2df41639b7a4d782cf164bb8233f1508ed4b7aed, plus the entire shared subtree. Source subtrees were non-truncated. Local cached bytes were admitted only on exact Git blob OID match. The final commit was officially reread: its sole parent is2df4163 and only three client source files changed; those bytes were verified and overlaid. Final input count742 comprises736 C# files, five project files and project.godot; every input SHA256 was rechecked unchanged after compilation. The build references the three production shared projects; the additional MobileMovementProtocol project is present but excluded/unreferenced by the real project definitions.

Root and checked source/shared trees contain no Directory.Build.props/targets, Directory.Packages.props, global.json or NuGet.config. The actual csproj files were unmodified; their project references are included, and there are no custom Compile Include or Import entries. The explicit offline NuGet feed is the locally verified official Godot4.6.3 bundled packages. No package versions or build definitions were substituted.

Scope limit: client/assets recursive metadata retrieval returned Transport closed. Asset files/import caches were not materialized, and this task does not attest to their completeness. No scene or texture import, Godot engine execution, TCP scenario, visual correctness or video capture was performed. Passing this compile does not establish runtime renderer behavior or a complete release package.

Reproduction: dotnet build client/Jianxia2.Client.csproj -c Debug --configfile <official Godot bundled offline feed config> -m:1 -nr:false -p:UseSharedCompilation=false, using the fixed commit's C# source and project bytes.

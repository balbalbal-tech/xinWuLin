# Default server compilation boundary

This isolated candidate starts from `candidate-female-story-20261007` and changes only `server/Jianxia2.Server.csproj` in production source. It preserves all 17 top-level server C# files, including `Program.cs`, `GameServer.cs`, demo gameplay, Unity modes and the `--business-runtime` dispatch. The existing Shared, BusinessHost and SetupSendLinuxX64 project references are unchanged.

The original SDK recursive Compile glob excludes only six named GS directories. The remaining independent GS modules, including their generated C# under nested `obj` directories, consequently enter the default server assembly. Their own project references and compilation boundaries do not apply when their files are absorbed this way. This explains both duplicate assembly attributes and missing types from incomplete archive units.

The patch excludes `GS/**/*.cs` and nested `**/bin/**/*.cs` / `**/obj/**/*.cs` from the default assembly. Required GS foundation code remains compiled by its existing project and is reached through the unchanged references. No source file, feature, warning or compiler error is suppressed or deleted. The default server is still the explicitly labeled legacy demo, with business mode selected through its existing option; this change does not establish original GS startup readiness.

`project-closure.json` lists the 19 projects reachable from the default server. Only this closure, its resources, top-level server source and the original BusinessHost tests are copied here. No missing projects have been restored. The source manifest records the original hashes. Unrelated archived units and paused investigations are outside the candidate.

## Verification

Run the three steps serially while holding the parent task's dotnet lease:

```sh
python3 tests/ServerBuildBoundaries/verify.py boundary
python3 tests/ServerBuildBoundaries/verify.py regression
python3 tests/ServerBuildBoundaries/verify.py entry
```

The script uses the existing `ADVENTURE_TOOLS.json` configuration and checks the pinned native bridge and map archive hashes. It does not install tools or execute the original GS.

- `boundary` captures actual SDK Compile items before and after the patch in this candidate, checks that all default source, project references and content items remain intact, and builds the real default server. Three temporary C# `#error` files prove that an independent GS module and nested bin/obj outputs cannot enter the default assembly. They are removed afterward, even on failure.
- `regression` builds and runs the original BusinessHost suite against this default-server project. It includes real loopback authentication, business interactions, faults, source arithmetic and the existing legacy-demo create/save/reload case.
- `entry` checks demo help, compares routed business help byte-for-byte with the standalone host, and starts the actual default-server executable on an ephemeral loopback port with a fresh save. SIGTERM must yield a clean shutdown and a demo-mode save.

## Verified result, 2026-10-07

All three steps passed under the serial lease. Both the actual default-server build and original BusinessHost test build completed with **0 warnings and 0 errors**. The unchanged BusinessHost suite passed **20 scenarios and 683 assertions**, including the legacy default authentication, character creation and save/reload case. Both CLI help paths passed, routed business help exactly matched the standalone host, and actual default CLI startup and graceful shutdown saved the original demo schema.

The SDK item audit in this minimal candidate changed 41 Compile items to the 17 unchanged top-level server sources. The 24 exclusions include the three deliberately invalid temporary probe files; this count describes this isolated closure, not every archived unit in the full source candidate. Required foundation modules still compiled through the unchanged references. No dependency restoration was needed.

The final source hash audit confirms only `server/Jianxia2.Server.csproj` differs from the copied baseline; all copied source files in the baseline remain unchanged. Active visual candidates and display were untouched. The result fixes default compilation boundaries and preserves tested entry behavior; Unity gameplay modes and original full GS startup were not exercised here.

Detailed evidence is in `boundary-result.json`, `business-host-results/report.json`, `entry-result.json`, command records and build logs beside this file. `verification-summary.json` records the complete result and artifact hashes.

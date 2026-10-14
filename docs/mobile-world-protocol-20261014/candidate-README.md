# Mobile world codec candidate

Changes are limited to a new `shared/MobileWorldProtocol/` project and its standalone test harness. No existing Shared.csproj, Host, gameClient, historical bridge, Git or Library state changed.

Production sources: Common.cs, WorldModels.cs, NestedWorldCodec.cs, MobileWorldCodec.cs. Contract and integration caveats: shared/MobileWorldProtocol/MOBILE_WORLD_CONTRACT.md.

Tests: tests/MobileWorldProtocol/MobileWorldProtocol.Tests.csproj. Frozen source-independent fixtures and their manual writer reside beside the harness. FIXTURE_FREEZE.sha256 uses paths relative to tests/MobileWorldProtocol. Evidence: artifacts/restore.log, build-checked.log, test-checked.log, build-release.log, test-release.log and decoded-semantics.json.

Offline reproduction (only after obtaining current SDK ownership): set DOTNET_CLI_HOME and NUGET_PACKAGES to writable local directories, DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 and DOTNET_CLI_TELEMETRY_OPTOUT=1. Use the provided NuGet.Config with no package sources, restore with --disable-parallel, build with --no-restore -m:1 and optionally -p:CheckForOverflowUnderflow=true, then execute the test DLL. No package download is required.

Initial SDK launch failed before restore because default /home/agent/.dotnet was read-only. It was corrected by setting DOTNET_CLI_HOME to this candidate's .dotnet-home. Subsequent offline restore and both builds/tests passed. SDK ownership was released to root after the final runs.

Formal reproduction: `python tests/MobileWorldProtocol/reproduce.py --dotnet /approved/path/dotnet`, after obtaining SDK ownership. Direct dotnet/csproj runs are runtime tests only; use this entrypoint for fixed coverage verification. The guard is independently runnable without SDK: `python tests/MobileWorldProtocol/check_frozen_fixtures.py`. Guard and five mutation rejections passed; wrapper orchestration is not re-executed since SDK release.

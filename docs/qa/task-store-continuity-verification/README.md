# Actual Store task continuity verification

No new production defect was demonstrated in this pass. This commit records a
real Core/Store regression result rather than inventing a gameplay change.

## What ran

The unchanged `tests/NormalGenericKillCoordinatorSmoke/Program.cs` was compiled
against the previously successful formal Host Release output and its86 dependency
DLLs. It was not a fake backend or a rewritten coordinator. A fresh isolated store
was created by the test's existing legitimate API; no user save was touched.

24 checks passed, including actual task1204 acceptance, cross-map view retirement,
stale capability cancellation isolation, real stored HP0 admission refusal,
dead-entry/reconnect deferral, revival RootResume and preservation of the accepted
task after reconnect. The test deliberately uses permissive navigation geometry.
It does not complete the kill/submit chain and is not TCP, Main or visual evidence.

## Dependency/build evidence

- The prior formal Host Release build succeeded at base
  `b40e2c87871573553ad2340f415fc12a3b67d7a2`; this route's changes since that base are
  in client presentation/coordinators, tests and documentation, not Host inputs.
- 8384 tracked source/resource files were compared against that successful build's
  source tree. No non-test dependency differences were found. The Host's explicit
  linked `tests/ExportSkillManaDefinitions/OriginalManaBatch.cs` and the executed
  test source are unchanged.18 other changed test files are listed separately and
  are not Host dependencies. DLL and source SHA256 records are included.
- Only the existing test source was compiled, with AssemblyName
  `Jianxia2.BusinessHost.Tests` and direct references to the verified Host output
  DLLs. There were no ProjectReferences and **Host was not recompiled**. The test
  build had zero warnings/errors. No source analyzers or build limits were disabled.
- Existing `tests/qa/active-click-current/run_bounded.py` was used unchanged with
  the already established Store-test limits: build120s, run180s, total1024MiB and
  process768MiB. The existing .NET heap cap remained active. Neither guard fired.
- Build:3.01seconds, peak group335148KiB / peak process182956KiB.
  Run:3.26seconds, peak group/process425252KiB. Both exit0.
- More than32GB free remained, well above the2GB reserve. Compilation slots were
  coordinated; no previously denied or resource-stopped operation was retried.

## Reproduction shape

Use a fresh isolated directory and verified matching formal Host Release DLLs.
Build a net8 console project containing only the existing smoke Program.cs, with
ImplicitUsings/Nullable/TreatWarningsAsErrors enabled, EnableDefaultCompileItems
false, AssemblyName `Jianxia2.BusinessHost.Tests`, and Reference Include pointing
to the verified Host output `*.dll`. Do not use ProjectReference for this check.

    python3 tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log <build.log> -- dotnet build <test-project.csproj> -c Release -m:1 -nodeReuse:false /p:UseSharedCompilation=false --nologo
    python3 tests/qa/active-click-current/run_bounded.py --timeout 180 --total-mib 1024 --process-mib 768 --log <run.log> -- dotnet <test-output>/Jianxia2.BusinessHost.Tests.dll <repository-root> <nonexistent-fresh-store-directory>

Stop on a guard failure; this report is not permission to relax limits. Do not
substitute binaries from another source revision without a fresh dependency audit.
Exact commands, logs and limits from this run are in the result JSON files.

This is validation of unchanged server task continuity, not proof that the recent
client modifications have been integrated into a full Client/Host run.

Branch stacks on `talk-task-source-prelude-20261108` at
`a418b2cffa97d7bb188218cadce4e668a0519d0e`, not directly on main.

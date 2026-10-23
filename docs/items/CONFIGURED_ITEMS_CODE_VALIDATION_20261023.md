# Configured items: real C# validation, 2026-10-23

## Exact tested variant

Base: `33c856e9999b960bbd437238292e8d8e6b68c57f`.

Host compilation overlays (seven files): manifests `5a9f5161e3ab51ba321eca031ff6ddd47d560b58ebd0f1ddd04c67144123e3f7`, `78fb157738e0054416c41c2635eba0efa222d11e76ee6a6f9c6fc9ade3e2de95`, `618065f21edef2130218b516269cf3ccb83c8c31f9a7c0f4efb454440ae17eb2`.

The source-only copy was made independently without bin/obj. All seven overlays were verified against their SHA256 values. All six complete GS item tables were independently verified against the embedded source manifest (GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`). No missing source was replaced by stubs.

SDK: official .NET 8.0.426. Release builds used `-m:1 -p:UseSharedCompilation=false`.

## Results

- ConfiguredConsumables: build succeeded with 0 warnings/0 errors; 23 real parser/source checks passed.
- ConfiguredEquipment.Policy: build succeeded with 0 warnings/0 errors; 143 real production Policy checks passed.
- ConfiguredEquipment.Service: build succeeded with 0 warnings/0 errors; 215 Service/Store checks passed **after the test-only correction below**.

Total: 381 checks. These are separate console test counts, not a claim of complete system or GUI coverage.

The full Service run includes actual nine-turn medicine grant, real skill MP debit followed by recovery, source-bound receipt identity, consumed stack 1 to 0, replay/refusal, old 990-stock grant isolation, normal Store save and reopen, and Guanyin Lotus 66% / legacy 60% shared effect-199 cooldown in both directions at the NEW 1000ms boundary. It does not convert original cooldown fields 5400 or 18 into milliseconds.

## Test-only correction and preserved failures

Original Program.cs line 97 set `Authenticated=false` before `Fixture.Request`. Request obtains a real Service.View; revoked authentication correctly makes that view null. The fixture therefore threw NullReferenceException at Fixture.cs line 37 before testing Command.

The one-line correction builds the request while authenticated, then revokes authentication and submits that same request. The existing assertions still require `revoked` and byte-equivalent state. No production permission, Service.View behavior, or validation was weakened.

Original Program.cs Git blob: `1096db982eb11bf464062d9e4ef7bad8d87cc08c`.
Corrected source SHA256: `9b05eaca56f04eeafd26d4470f3f6cb006f48825fb4622b165007b5023c4456e`.

Two initial invocation failures also remain recorded: Policy and Service were mistakenly given the `Resources/original` directory instead of `Resources`, causing catalog.json FileNotFoundException. Correcting arguments required no code or resource changes. Those failed attempts are not included as passing runs.

## Reproduce in an authorized code-test environment

Build each actual project in an isolated source snapshot with the listed Host corrections and this test correction:

- tests/ConfiguredConsumables/ConfiguredConsumables.csproj
- tests/ConfiguredEquipment/Policy/ConfiguredEquipment.Policy.Tests.csproj
- tests/ConfiguredEquipment/Service/ConfiguredEquipment.Service.Tests.csproj

Each uses its own output folder despite sharing the test assembly name Jianxia2.BusinessHost.Tests.dll.

Run the source parser test with one argument: `<snapshot>/server-business/Online/CombatTestItems/Resources/original`.

Run the Policy test with one argument: `<snapshot>/server-business/Online/CombatTestItems/Resources`.

Run Service with three arguments: `<new-save-parent> <snapshot> <snapshot>/server-business/Online/CombatTestItems/Resources`. The test creates a new GUID child directory, only reopens saves created during that run, and does not delete or migrate old saves.

The test process may use the separately verified official Lua 5.5.1 + this project's exact native bridge through a process-local LD_LIBRARY_PATH. The approved bridge output SHA256 is `b85d8e2898743fb2125ca3919f85660ac37c26c10040e96f7afb9263217d1426`; all 64 files in its build receipt were independently reverified before these runs. No original GS executable was run or loaded, and no native library was installed system-wide.

## Boundaries

No network listener, game client/server loop, GUI, original GS binary, deployment, or old save was used. Test authentication/contact predicates and legal-cell positioning are test fixtures, not real client proximity/movement acceptance tests. Policy isolated-state checks do not replace the separate whole Store validation. The Service pass does exercise the latter through actual Store APIs.

Local evidence is retained in the isolated code-check workspace: each build/run log, the original failure logs, source-table and native receipt verification, new test saves, and VALIDATION_REPORT.json. This document does not publish save contents or credentials.

# NEW endurance camp layout configuration

This migrates an existing test-gameplay layout, not an original GS spawn table. The deployed default retains all 28 ordered records (11 fields each, four float bit patterns), the policy NEW-menu25-near-portal-passive-camp-v2, catalog version 2, and the 29-target maximum including the separate original root target. The already present 24-entry 5–6m pool is not a feature added by this change. No drop support or new creature capability is enabled.

## Actual consumers and identity

The Shared assembly embeds shared/Resources/endurance-camp-layout-v2.json as Jianxia2.EnduranceCampLayout.v2. MobileBladeEnduranceCampContract loads it once during type initialization. Both Host and client use the same contract. Host BusinessServer.MobileBootstrap still selects each camp definition, checks the actual map navigation domain, and creates the existing projected target with exact 1440 health. Activation flags, ID capability, legacy 540 accepted-frame constraints, source attributes, damage, lifecycle and save-marker checks are not changed.

The parser requires exact schema, PolicyId and CatalogVersion, 28 rows, and the ordered identity capability of the existing field catalog excluding its root. UID, map, prototype, model, name and weapon fields must match that capability. X/Z may vary within the NEW defensive finite ±4096 ceiling; Y and heading remain zero; duplicate positions are rejected. The coordinate ceiling is not an original GS distance or navigation guarantee. Layout bytes are limited to 16384 and JSON depth to 4. Unknown, duplicate or missing properties, duplicate/out-of-order UIDs, non-finite values and unsupported identity changes fail closed. Default golden tests compare every original record, not merely counts. No configuration SHA is newly hard-coded, and no existing policy/version identity is changed.

A full non-truncated current tests tree contains 1177 project/props/targets paths backed by 722 unique exact blobs. Every path was expanded after content verification. Three direct shared-root wildcard consumers require their own matching embedded resource: CombatTestAreaClient, CombatTestAreaSingleRegression, and Task273Navigation. The first two share identical project bytes but are distinct consumers. An initial unique-blob-only summary missed CombatTestAreaClient; this was corrected before final freezing. External overrides of project root properties are outside this repository-input audit.

Those three project files also include two existing real SourceWorld protocol files needed by shared-root source links. Task273Navigation explicitly includes six existing client dependency files. These are compile-closure corrections only: no business source, warning suppression, fake type or broad all-client glob was added. Their input bytes were matched to the exact baseline provider blobs.

## Verification and boundaries

The new real Shared project and EnduranceCampLayout console test built with .NET 8 in Release, warnings-as-errors and checked arithmetic, with zero warnings/errors; its 119 checks passed. The three older consumer projects are compile-only checks and are not executed. No listener, Godot, game, original GS binary, user save or deployment is run.

Earlier logs remain local: the new test first had a string-escaping syntax mistake; it was fixed before the successful build. Task273Navigation initially lacked Program.cs only in the reduced cloud snapshot, not in the repository; the exact original Program was fetched before diagnosing dependencies. The old source-link projects then exposed real missing protocol/client compile dependencies (including the initial six missing-type errors). Only their project include lists were repaired. Failed attempts are not counted as passing runs.

Reproduce the pure checks with dotnet build tests/EnduranceCampLayout/EnduranceCampLayout.csproj -c Release, then dotnet run --project tests/EnduranceCampLayout/EnduranceCampLayout.csproj -c Release --no-build. Do not substitute the older projects' run commands for compile-only verification. A malformed deployed embedded layout causes type initialization to fail; its exception remains cached for that process, requiring a corrected rebuild/new process. This change is not a repair of an unknown scene-transition exception and not a full-map spawn rollout.

## Independent full client compilation

The final eight code/config paths were overlaid on exact aca2c7e client/shared/config inputs and independently compiled: complete client zero warnings/errors; pure Camp 119 passed again; all three direct-link consumers built with zero warnings/errors and were not run. The 1462 verified baseline/overlay inputs had no post-build drift. PE metadata auditing (without loading the Godot assembly) confirmed the new 7140-byte resource under its exact LogicalName, all three old Shared resources and seven client resources unchanged. This check did not rebuild Host or run a game/listener.

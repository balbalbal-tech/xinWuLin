# Explicit join exclusion configuration integration

Requires the core published at f562580ccac69ed717985259247f5a77a5c9d7e0. This batch adds the optional `joinExclusions` launch/preparation field. It is accepted only with `planVersion: 2` and `inputPinMode: "explicit-source-v2"`. No provided map configuration enables it.

The configuration has required fields version (1), profile (NEW-source-join-exclusions-v1), sourceGsMapId, sourceInventorySha256, iniSourceSha256, datSourceSha256, excludedIni and excludedDat. INI entries require iniSortIndex, iniNameLine, sourceName and reason. DAT entries require datRecordIndex, recordSha256 and reason. Missing numeric fields do not default to zero: JsonRequired and the existing strict production JSON loader reject them. Unknown members, duplicate properties and noninteger numeric inputs remain rejected by that loader. The normal 64 KiB input budget and maximum 256 policy entries still apply.

Startup compiles the policy against the same verified source catalog/map used by the planner, then passes that exact policy to both dynamic compilation and the combined v2 wrapper. Revalidate explicitly compares policy identities as well as the existing plan/public-contract identities. Changes to the policy require fresh expected hashes and public contracts; old preview capabilities cannot be reused as equivalent identities. Original source bytes remain in the inventory. No NEW exclusion policy claims original GS equivalence.

Preparation emits join-exclusions-receipt.json only for a nonnull policy. It includes the actual compiled digest, source file hashes, sorted exact exclusions and dynamic identity, under the existing per-file budget and atomic directory publication. The original null-path launch serialization omits the new field, and the original preparation receipt/files are unchanged. V2 live diagnostics add an optional exclusion summary; this is a diagnostic shape extension, not a wire-format change. V1 diagnostics are unchanged. No native allocation, listener or save was added.

## Real C# API tests (source provided, NOT executed here)

Run the tests/SourceJoinExclusionIntegration project on a development machine with .NET 8 and the complete project, supplying an absolute cases.json path. It uses the already established Jianxia2.BusinessHost.Tests friend assembly and a Host ProjectReference. No reflection, business stub, fake catalog or new access grant is used.

The local cases file is an array with input, maps, navigation (all absolute paths) and optional legacyLaunch boolean. Provide at least:
- An existing accepted launch with legacyLaunch true and its prior expectedPlanSha256 retained. The test MUST NOT regenerate that legacy expected hash. Its source, visual and geometry inputs must all be available.
- A valid explicit-v2 preparation envelope containing exact exclusions for at least one unresolved INI sort.
- A valid explicit-v2 preparation envelope containing exact exclusions for at least one extra DAT record. At least one policy case must retain an originally resolved sort.

Each preparation input must reference real pinned original sources, visuals and navigation, including any necessary loose overlay. Expected derived plan hashes in preparation envelopes must remain omitted as required by the production preparer. These source inputs are not bundled or uploaded by this test. Existing GS106/207/328/600 source reports alone are NOT complete runnable inputs; missing visual or binding inputs must be supplied before a case can pass. Tests refuse to report success when any required coverage category is missing.

Tests invoke actual PrepareBundle, Load, Revalidate, original catalog reader, policy Compile, dynamic planner and combined wrapper constructors. They check the old pinned identity with explicit null, policy canonical ordering and actual input hashes, wrong source hashes, both marker omission directions and a changed marker, valid-sort exclusion rejection, undeclared mismatch rejection, v1/nonexplicit rejection, missing JSON numeric member rejection, and runtime overrides targeting an excluded sort. Successful preparation output is consumed by normal Load. Native/game functions are never invoked. Temporary test output is retained for inspection at the printed location rather than deleting user inputs.

The test sources have not been built or run in this cloud environment; there is no SDK. They are intended to close real API coverage when the complete source inputs and SDK are available. Python core models and static source checks are not substitutes for that run. No generated C# policy digest, validated launch, map readiness or playability is claimed by this batch.

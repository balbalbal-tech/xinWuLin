# Finite authoritative walk application

Base commit: b38720b4a95f20bd23a07b2692d6908f76895a15.

The independent TEST_VALIDATION.json records final actual Debug and Release runs: 27 authority cases/510 assertions, unchanged WalkDispatch 225 assertions, and unchanged WalkStep 7278 checks/75 plans in each configuration. Build and run logs are included beside that report, with hashes. REVIEW.md is an independent static review, not a substitute for runtime results. EVIDENCE.json retains the implementation author's historical no-SDK boundary; TEST_VALIDATION.json supplies the later independent execution result.

SOURCE_BINDINGS.json contains 127 unique effective inputs verified against the neutral test tree. Its source paths and COMMANDS.txt preserve the actual cloud run; those temporary absolute directories need not exist for reproduction. The root NuGet.Config entry is validation-only offline scaffolding, identical to the included tests/GsWalkAuthority/NuGet.Config, and is not a modification to the repository root. Test project references use repository-relative defaults. Use an installed .NET 8 SDK to restore and run tests/GsWalkAuthority/GsWalkAuthority.Tests.csproj in Debug and Release; no external test packages are required. Baseline project paths are tests/GsWalkDispatch and tests/GsWalkStep.

The primary test changes the same supplied managed authoritative root from native x31 to x33 and the owned occupancy cells from1 to0 and0 to1 after a genuine single far command. It is synthetic managed data at an explicitly already-reached command boundary. This release does not wire production mobile movement, complete the original NPC heartbeat, or execute original GS. The standalone historical raw queue test project was unavailable; it is explicitly not claimed run.

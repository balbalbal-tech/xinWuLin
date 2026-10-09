# Isolated original vector-correction math

This subset adds only `SourcePathCorrection`, the engine-independent `SourcePathStepper`, an original-source regression oracle, and evidence. It has no protocol/Host/Godot dependency and does not register, attach, or activate movement. No existing client file or locomotion asset is changed by the subset.

Canonical source is [jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8 SmoothMoveComponent](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SmoothMoveComponent.cs). The vector algorithm uses the server-provided index, source `dot > .9` and `dot > -.1` tests, one possible corner increment, and source scalar time correction. It does not replace those branch inputs with whole-polyline remaining distance. `SOURCE_EVIDENCE.json` records the fresh pinned-source check and exact syntax-only normalization for the test oracle.

The stepper preserves the previously isolated `.125s` Hero frame cap, path-segment budget consumption and stop correction model. Original turn-time, keepDistance, off-mesh/attachment/ride/special movement and full engine behavior remain outside this extraction. A primitive shim is not a Unity-runtime equivalence test.

    dotnet run --project tests/SourcePathCorrection/SourcePathCorrection.Tests.csproj

The separate integration package owns negotiated session recovery, strict transport, Godot input/pose/camera hooks and a default-off gate. Publishing this mathematical subset alone does not activate or validate that integration. Executed results and exact source hashes must accompany any validation claim.

## Executed independent verification

2026-10-09: the portable project above compiled with default analyzers, zero warnings/errors, and passed 9,060 assertions. Its 3,017 source-oracle geometries exercised all four branches: same-side 546, advance-corner 991, retain-corner 345, final-segment 1,135. Raw [build output](BUILD.log) and [run output](RUN.log) are included unchanged. This is algorithm-only evidence; player movement remains on the previously accepted production controller.

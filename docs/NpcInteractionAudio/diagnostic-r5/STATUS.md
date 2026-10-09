# R5 diagnosis and final contract

R5 ordinary build and the normal, missing, normal-qa-gc diagnostics exited0 without ObjectDB or ERROR output. Production was unchanged. The source driver was extended before build for a missing-source branch; the old PROPOSED_DIAGNOSTIC.json was not regenerated and is preserved as a historical proposal, not executed input evidence. FINAL_DIAGNOSTIC_BINDING.json binds exact executed snapshots, actual DLL/PDB, three run logs/reports and Portable PDB document SHA256. The normal and missing runtime source/DLL/PDB identities are identical.

Observed application ownership was empty after StopAudio and Exit: no cached source, callback or actor/target ownership, Playing=false and player.Stream=null. All observed native owner/player/actor/target Nodes became invalid after QueueFree. In the natural normal run all three source native IDs remained valid at the recorded boundary, with managed wrappers already disposed (NativeInstance=0). In the separate controlled-GC run, before GC the legacy ID was already invalid and both NPC IDs remained valid; after one QA GC/finalizer phase plus frames all three IDs and weak wrappers were gone. Missing mode allocated no NPC source/player and performed no GC.

This identifies an invalid QA assumption, not an exact hidden-engine retention mechanism: natural source-ID invalidation within2s is not a C# resource-ownership API guarantee. It also does not prove global absence of leaks. R6 asserts application-owned refs released, source wrappers disposed, all observed owned Nodes freed, records the natural per-ID phase, then separately requires no residue in the observed three-source batch after exactly one controlled QA finalizer phase. Fault modes explicitly require zero allocation and never borrow the legacy fixture as retirement proof. Production has no GC, foreign Dispose or Unreference workaround.

Original pinned source references for deferred lifetime semantics:
- https://raw.githubusercontent.com/godotengine/godot/4.6.3-stable/modules/mono/glue/runtime_interop.cpp
- https://raw.githubusercontent.com/godotengine/godot/4.6.3-stable/modules/mono/glue/GodotSharp/GodotSharp/Core/GodotObject.base.cs
- https://raw.githubusercontent.com/godotengine/godot/4.6.3-stable/servers/audio/audio_server.cpp

R1–R4 failure evidence remains intact. R5 is a diagnostic, not a final acceptance pass. R6 normal build and complete regression run have now exited0 with no ObjectDB/ERROR output (normal build0 warnings0 errors, component40, native84, missing-native9, fault-components11 each and all recorded legacy regressions). Exact15 source/scene files match the build INPUTS;13 C# compiler PDB documents also match. Publication still requires the independent frozen-manifest review.

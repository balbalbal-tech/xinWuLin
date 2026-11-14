# Recorded task NPC destination preview

Adds the exact source NPC name, map ID and fixed X/Z location to a current recorded-task detail. The displayed position is not a live position, verified route or task permission. Existing navigation gating, selection and commands are unchanged. Guide/kill rows without a resolved NPC produce no invented destination.

The bound callback receives the current displayed snapshot and row at render time, and checks current owner, identical current snapshot, row membership and deployment before resolving. Closing or retiring the panel clears the callback.

Validation on 2026-11-14: complete new production description partial and verbatim DisplayDurationText/RenderDetail slices compiled against .NET 8.0.34 and actual GodotSharp 4.6.3; seven bounded description checks passed. No Godot object, engine, network or game Main was executed. Explicit business/protocol/source-resolver and SourcePrefab/scroll facades are provided. This is not full-client compilation, resolver validation or native-layout acceptance. The original TaskJournal Open call wiring was source-checked, not compiled as a complete partial.

Check sources: Checks.cs contains the seven cases; Facades.cs marks substitutions; RenderSlice.cs is the exact display-method slice for this revision. Compile these plus the production New_ConfiguredWorldMain.TaskNavigationDescription.cs with .NET 8 reference assemblies and GodotSharp.dll. Do not substitute this bounded compile for the full client build. One compilation warning was CS2023 because /noconfig was placed in the response file; both compile and check process exited 0. Tests cover names/coordinates, pending, old snapshot, dynamic replacement snapshot/target, deployment mismatch, unresolved source and retired owner. Native input/layout remains for later acceptance.

A second compile placed /noconfig on the direct compiler command line and used a separate output. It exited 0 with empty stdout/stderr; sources and checks were unchanged. The seven runtime checks were not repeated, and the original warning and result were retained.

# Reproducing the client respawn checks

## Required source and resources

Apply this client change together with the field-respawn shared/server change.
The exact tested Shared CombatTestCombatProtocol.cs has SHA256
4290bf5bb9048d5bd92a64e755bc6df0d9a830b2c6afce9c4a8e37c272363ce6.
The test baseline was formal main838cdcf5eea3f37e1b1ae51ccc0b77b81cbc14ab
plus these client files and that Shared source. The actual build used a recovered
3046-file testable resource/source subset; it was not a fresh full checkout or
an end-user UI session. Existing original1011 and five monster model closures,
fonts and prior target-feedback/receipt code are dependencies, not replacements
included in this small package.

Use official .NET SDK8.0.425 and Godot4.6.3 mono. Restore configuration must resolve
the repository's Godot.NET.Sdk package from the configured official/local source.
Do not reuse an old Client or Shared DLL. Build Client with its project references,
then build tests/CombatTestRespawnClient/CombatTestRespawnClient.csproj against
that same Shared. The checked test project links18 real client source files; it is
not an independently reimplemented protocol.

From the repository root the logical sequence is:

1. Rebuild client/Jianxia2.Client.csproj in Debug, portablePDB, deterministic,
   warnings-as-errors, single MSBuild node, no build servers/shared compilation.
   Keep BuildProjectReferences enabled so the changed Shared is rebuilt.
2. Rebuild tests/CombatTestRespawnClient/CombatTestRespawnClient.csproj in Debug
   with BuildProjectReferences=false, preserving the new Shared identity.
3. Run the freshly produced CombatTestRespawnClient.dll. Require the exact56
   ordered labels and successful JSON summary in PURE_CONTRACT.json.
4. Set JIANXIA_COMBAT_RESPAWN_OUTPUT to a fresh absolute output directory. Run
   Godot with --headless --path client --audio-driver Dummy and
   res://QA/CombatRespawnProbe.tscn. Require every637 ordered label and result.json
   matching NATIVE_CONTRACT.json. Headless execution does not produce screenshots.

The actual guarded run allowed600/300/60/300 seconds respectively, with at least
30 seconds after each natural stage release, a3GiB owned-process RSS ceiling and
no parallel SDK task. Each stage checked exact source/tool identities and the
new Compile-to-PE/PDB document closure. Post-build expectations were5 physical
pairs/2 assemblies, then8 pairs/3 assemblies after the pure fixture, with all4
final Shared copies identical. Every output producer must be matched to actual
new PE SHA/MVID rather than accepting its self-reported JSON alone.

This document is a bounded reproduction recipe, not a portable copy of the local
execution environment. Full server timing and real TCP respawn tests belong to
the separately published server fixture. Neither their counts nor unrelated
visual/equipment checks should be added to this fixture's637 assertions.

# Combat-test NPC client checkpoint

Run from a repository checkout with .NET 8 and Godot 4.6.3 Mono installed from official sources. The existing repository Godot SDK version is unchanged. This patch includes the SourcePrefabView dependency required by the NPC panel; its bytes match the actual successful Client producer.

```sh
dotnet run --project tests/CombatTestEnvelope/CombatTestEnvelope.csproj
dotnet build client/Jianxia2.Client.csproj
mkdir -p artifacts/combat-test-npc
COMBAT_TEST_NPC_OUTPUT="$PWD/artifacts/combat-test-npc" godot --headless --audio-driver Dummy --path client res://QA/CombatTestNpcRebuildProbe.tscn
```

Use the actual path/name of your Godot Mono executable if it is not called `godot`. Keep the original repository assets listed in `docs/combat-test-npc-client-20261010/RESOURCE_DEPENDENCIES.json`. There is no live Host dependency for this fixture. It creates a short-lived loopback listener and synthetic owner/incoming protocol data; it creates no account or saved character.

Expected output: `COMBAT_TEST_ENVELOPE_PASS 104`, then `COMBAT_TEST_NPC_REBUILD PASS checks=30`, with an exit code of zero and a PASS result JSON. The Godot fixture records the current runtime assembly's module ID and verifies it against the built disk PE before reporting its hash. A rebuilt assembly need not have the historical module ID in the acceptance report.

The checked-in test and project bytes match the successful checkpoint. Build/run paths are repository-relative. Text files can be checked out with either LF or CRLF; compiler/PDB checks, when performed, must compare the actual current compilation bytes rather than treating a historical LF hash as a build requirement.

This scope covers envelope admission, exact request ownership, revision watermarks, original NPC widgets, late Open navigation, one pending intent across button aliases, and terminal state application after the panel closes. It does not cover authenticated Host gameplay, native scene Ready, name pixels, map105 travel, skill effects or backpack actions. The fifth NPC option remains disabled until the next independently tested integration.

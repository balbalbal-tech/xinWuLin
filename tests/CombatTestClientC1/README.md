# C1 reproduction

Prerequisites: .NET SDK 8 and official Godot 4.6.3 .NET. Run from the repository root. Keep the original resources listed in `docs/combat-test-client-c1-20261010/RESOURCE_DEPENDENCIES.json`; missing fonts, model catalogs, image bytes or map sidecars are failures, not reasons to bypass readiness. Shared and all QA source files are real production dependencies, without stubs.

Build and pure tests:

```sh
dotnet build client/Jianxia2.Client.csproj
dotnet run --project tests/CombatTestEnvelope/CombatTestEnvelope.csproj
dotnet run --project tests/CombatTestWorldContract/CombatTestWorldContract.csproj
```

The pure decoders expect 104 checks each. Set `GODOT` to the official .NET executable path. For each native scene below, use a separate empty output directory, set the indicated variable, and run:

```sh
"$GODOT" --headless --audio-driver Dummy --path client res://QA/SCENE.tscn
```

Run these entries sequentially. A scene must exit 0, have no engine errors or orphan diagnostics, and print its exact terminal marker with the independently counted assertions. `RESULT.json` (lowercase `result.json` for the monster scene) records actual runtime MVID / on-disk PE MVID and SHA256. The original NPC regressions emit their terminal counts directly.

| Scene | Output variable | Expected checks |
|---|---|---:|
| CombatTestLifecycleProbe | COMBAT_TEST_LIFECYCLE_OUTPUT | 32 |
| NpcApproachProbe | none | NPC_RING 109 and NPC_APPROACH 62 |
| NpcPathOwnershipProbe | none | NPC_PATH_BOUNDARY 159 |
| CombatTestNpcRebuildProbe | COMBAT_TEST_NPC_OUTPUT | 30 |
| CombatTestMonsterViewProbe | COMBAT_TEST_MONSTER_OUTPUT | 57 |
| CombatTestRecoveryProbe | COMBAT_TEST_RECOVERY_OUTPUT | 23 |
| CombatTestSkillBridgeProbe | COMBAT_TEST_SKILL_BRIDGE_OUTPUT | 96 |
| SkillUiRebuildProbe | COMBAT_TEST_SKILL_UI_OUTPUT | 1861 |

For example:

```sh
mkdir -p "$PWD/test-output/c1-lifecycle"
COMBAT_TEST_LIFECYCLE_OUTPUT="$PWD/test-output/c1-lifecycle" "$GODOT" --headless --audio-driver Dummy --path client res://QA/CombatTestLifecycleProbe.tscn
```

The published scene/project/source bytes are the exact bytes used for the recorded checkpoint. A new checkout/build is a new producer and must record its own PE/PDB identity. PDB checks compare unique normalized project-relative paths and SHA256 of actual compiled source bytes; they do not require a previous machine's absolute directory or claim that prior binaries prove a changed checkout. Default project import/analyzer behavior is preserved.

The recorded execution used one inherited CPU, a 600-second Client compile bound and 300-second other-stage bounds, 4 GiB startup available memory, 2 GiB runtime available-memory floor and 3 GiB total owned RSS ceiling. These are reproducibility/resource controls, not gameplay delays. Gameplay request timeout, authority checks and nonce semantics are unchanged. Do not equate these fixtures with authenticated production Host gameplay or rendered-pixel validation. No credentials or gameplay saves are part of this test package.

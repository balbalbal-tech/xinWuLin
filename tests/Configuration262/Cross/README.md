# 262 current-configuration regression tests

These are isolated tests against already built production assemblies. They do not build or patch production. No old-save or old-client compatibility is promised. Run from a complete checkout with .NET 8 and the existing native Lua library; commands below are Linux shell commands.

## Inputs and preparation

Set FINAL_SOURCE_ROOT to the absolute checkout path, MAPS to the existing maps_s.pak, DOTNET to the .NET 8 executable, NATIVE_LUA_DIR to the directory containing the existing native Lua library, and optionally NUGET_PACKAGES. Build production separately following the repository instructions. The historical binary hashes are recorded under docs/releases/262/evidence; a different build has its own identity and must not be presented as that historical run.

Use a fresh copied test directory outside the checkout for execution. The scripts intentionally write private runtime data beside themselves and refuse reuse of deployment labels. Neither private runtime data nor binary dependencies are source deliverables.

```sh
cp -R tests/Configuration262/Cross "$CROSS_WORK"
cd "$CROSS_WORK"
python3 prepare_final.py "$FINAL_SOURCE_ROOT/server-business/Online/bin/Debug/net8.0" "$FINAL_SOURCE_ROOT/client/.godot/mono/temp/bin/Debug"
bash build_test.sh RootCurrent root-build
bash build_test.sh TaskCurrent task-build
bash build_test.sh NpcCurrent npc-build
python3 deploy_test.py RootCurrent root-a
python3 deploy_test.py RootCurrent root-b
python3 create_source_variant.py equipment262-deployment-root-a "$FINAL_SOURCE_ROOT" '40;80' > evidence/root-a-source.json
python3 create_source_variant.py equipment262-deployment-root-b "$FINAL_SOURCE_ROOT" '200;400' > evidence/root-b-source.json
mkdir -p runs
bash run_test.sh root-a "$FINAL_SOURCE_ROOT" "$MAPS" "$PWD/runs/root-a"
bash run_test.sh root-b "$FINAL_SOURCE_ROOT" "$MAPS" "$PWD/runs/root-b"
python3 deploy_test.py TaskCurrent task-positive
python3 deploy_test.py TaskCurrent task-production
bash run_test.sh task-positive "$FINAL_SOURCE_ROOT" "$MAPS" "$PWD/runs/task-positive" "$FINAL_SOURCE_ROOT/server-business/ModernLua/data/mobile-growth/growth" "$FINAL_SOURCE_ROOT/server-business/ModernLua/data/mobile-growth/experience" "$FINAL_SOURCE_ROOT/server-business/Online/StarterStory/Resources"
bash run_test.sh task-production "$FINAL_SOURCE_ROOT" "$MAPS" "$PWD/runs/task-production" "$FINAL_SOURCE_ROOT/server-business/ModernLua/data/mobile-growth/growth" "$FINAL_SOURCE_ROOT/server-business/ModernLua/data/mobile-growth/experience" "$FINAL_SOURCE_ROOT/server-business/Online/StarterStory/Resources" production
python3 deploy_test.py NpcCurrent npc-default
python3 deploy_test.py NpcCurrent npc-third
bash run_test.sh npc-default "$FINAL_SOURCE_ROOT" "$MAPS" "$PWD/runs/npc-default" 2 lifecycle-default
bash run_test.sh npc-third "$FINAL_SOURCE_ROOT" "$MAPS" "$PWD/runs/npc-third" 3 lifecycle-third
```

The public package records the exact historical commands in cross-commands.json. Check the TaskCurrent argument contract before rerunning if repository resource locations change. Each run must have exit code 0 and its FINALPASS marker; retain failed logs, too. BuildProjectReferences=false prohibits a hidden production rebuild. RuntimeBindings verifies DLL/PDB identity and on-disk source checksums; virtual Godot-generated PDB documents are listed separately.

Root tests use real registration/creation, fresh catalog46/world56, actual TCP equip/cast and a separate cold TCP process. A/B use identical DLLs and change only source-table physical cell9. Trusted Store admission, not client selection, grants configured items. A runtime-created PRIVATE_LOGIN.json is used only by the isolated normal-entry tests; never commit or upload it. Task +37 EXP is an explicitly synthetic in-memory catalog. NPC tests use separate supported profiles and exact deadlines, not root-world monster expansion. Counts include per-frame assertions.

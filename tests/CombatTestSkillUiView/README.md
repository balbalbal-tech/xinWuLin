# Run the actual skill UI fixture

Prerequisites: complete original client resources listed in `docs/CombatTest/SkillUi/ORIGINAL_RESOURCE_BINDINGS.json`, .NET8, official Godot .NET4.6.3, and the dependency implementations listed in `DEPENDENCIES.json`. Use the real Client/Shared projects; do not substitute UI or protocol stubs.

From the repository root, use a writable temporary output directory. Build with default analyzers and the original compile includes:

```sh
dotnet build client/Jianxia2.Client.csproj -t:Rebuild --disable-build-servers -m:1   -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false   '-p:CscEnvironment=DOTNET_GCHeapHardLimit=0x60000000' -p:NuGetAudit=false
COMBAT_TEST_SKILL_UI_OUTPUT=/absolute/writable/output   DOTNET_PROCESSOR_COUNT=1 DOTNET_GCHeapHardLimit=0x40000000   "$GODOT_DOTNET_4_6_3" --headless --path client res://QA/SkillUiRebuildProbe.tscn
```

Use the vendor's GodotSharp/Tools/nupkgs feed if offline; do not copy an environment-specific NuGet path into the repository. Set HOME and XDG_DATA_HOME/XDG_CONFIG_HOME/XDG_CACHE_HOME to writable per-test locations in restricted environments. The actual recorded execution additionally used one-CPU affinity, process-tree ownership/reaping, resource guards and source/tool hashes; the manual commands alone do not implement those guards. Allow at least30s after confirmed process release before another guarded stage.

Success requires process exit0 plus RESULT.json status PASS and its exact assertion count, not a stdout substring alone. The published run had1861 checks and records the actual producer identity. The fixture writes HUD_POINTER_EVENTS.json to distinguish root/icon GUI delivery. It does not start a Host, write user saves or prove rendered pixels. A new compilation has its own MVID/hash and needs its own result; the historical producer identity is not reusable as a new PASS.

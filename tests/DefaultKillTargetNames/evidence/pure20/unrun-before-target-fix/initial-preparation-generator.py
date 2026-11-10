from pathlib import Path
import json,hashlib,difflib
r=Path('/workspace/scratch/82170c2f696a');old=r/'main-integration-validation-20261109/task-tracker-local-stop-20261110';t=r/'main-integration-validation-20261109/default-kill-target-names-20261110';repo=r/'xinwulin-clean-clone-20261108'
for f in ['owner_run.py','OutPaths.props','check_inputs.py']:(t/f).write_text((old/f).read_text().replace(str(old),str(t)).replace('stop-first01','names-first01'))
s=(old/'Proof.cs').read_text();a=s.index('  var own=');b=s.index('  string file=');s=s[:a]+'''  var own=typeof(Jianxia2.Client.Business.NewKillTaskTargetNames).Assembly;
  if(typeof(Jianxia2.Shared.ConfiguredWorld.NewConfiguredEntity).Assembly!=own)throw new Exception("not_actual_contract");
'''+s[b:];s=s.replace('ACTUAL_STOP_ORIGINAL_GATE_CONTRACT_POPULATION_SOURCES_PDB_VERIFIED; peripheral Main fields/cancel/present are spies','ACTUAL_NAME_HELPER_AND_POPULATION_CONTRACT_PDB_VERIFIED; no coordinator/Main/UI');(t/'Proof.cs').write_text(s)
s=(t/'Probe.cs').read_text().replace(' static void Main()\n {',' static void Main()\n {\n  Proof.Verify();');(t/'Probe.cs').write_text(s)
sources=[t/'candidates/New_KillTaskTargetNames.cs',repo/'shared/New_ConfiguredPopulationContract.cs',t/'Probe.cs',t/'Proof.cs']
s=(old/'AdapterHarness.csproj').read_text();s=s[:s.index('<ItemGroup>')]+'<ItemGroup>'+''.join(f'<Compile Include="{p}" />' for p in sources)+'</ItemGroup></Project>\n';(t/'NamesHarness.csproj').write_text(s)
env={'HOME':'home','TMPDIR':'tmp','TMP':'tmp','TEMP':'tmp','DOTNET_CLI_HOME':'cli-home','NUGET_PACKAGES':'nuget-packages','NUGET_HTTP_CACHE_PATH':'nuget-http','NUGET_PLUGINS_CACHE_PATH':'nuget-plugins','NUGET_SCRATCH':'nuget-scratch','XDG_DATA_HOME':'user-data','XDG_CONFIG_HOME':'user-config','XDG_CACHE_HOME':'user-cache','XDG_RUNTIME_DIR':'runtime-dir'}
s=f'''#!/bin/bash
set -euo pipefail
source {r}/cloud-toolchain-20261108/env.sh
s={t}
[[ "$1" == first && "$2" == names-first01 && "$(pwd -P)" == "$s" ]]
[[ -f "$s/reserved-$2" && ! -e "$s/started-$2" ]]; touch "$s/started-$2"
export TRACKER_MANIFEST="$s/manifest.json" POPULATION_INPUT="{repo}/config/new-configured-world/population.packed.v1.json"
'''+''.join(f'export {k}="$s/{v}"\n' for k,v in env.items())+'''export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE=true
mkdir -p "$TMPDIR" "$XDG_RUNTIME_DIR"; chmod 700 "$XDG_RUNTIME_DIR"
python - <<'CHECK'
import os,pathlib
root=pathlib.Path(os.environ['TRACKER_MANIFEST']).parent
'''+f'paths={env!r}\n'+'''for key,leaf in paths.items():
 assert pathlib.Path(os.environ[key])==root/leaf,key
 print('BOUNDED_CACHE',key,os.environ[key])
v=os.environ.get('DOTNET_GCHeapHardLimit','');assert int(v,16)==402653184;print('ACTUAL_MANAGED_HEAP_BYTES',int(v,16))
CHECK
python "$s/check_inputs.py"
dotnet build "$s/NamesHarness.csproj" -m:1 -p:DirectoryBuildPropsPath="$s/OutPaths.props" -p:UseSharedCompilation=false -p:BuildInParallel=false -v:minimal
dotnet "$s/build/out/NamesHarness.dll"
''';(t/'run.sh').write_text(s)
(t/'NuGet.Config').write_text('<configuration><packageSources><clear /></packageSources></configuration>\n')
for p in (t/'base').iterdir():
 (t/(p.name+'.diff')).write_text(''.join(difflib.unified_diff(p.read_text().splitlines(True),(t/'candidates'/p.name).read_text().splitlines(True),fromfile='base/'+p.name,tofile='candidate/'+p.name)))
h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
inputs=[p for p in t.rglob('*') if p.is_file() and p not in sources and p.name!='manifest.json']+[repo/'config/new-configured-world/population.packed.v1.json',r/'inventory-armor-work-20261108/tests/qa/active-click-current/run_bounded.py',r/'cloud-toolchain-20261108/env.sh']
(t/'manifest.json').write_text(json.dumps({'sources':{str(p):h(p) for p in sources},'inputs':{str(p):h(p) for p in inputs}},indent=2)+'\n')
print('pins',len(sources)+len(inputs),'prep',sum(p.stat().st_blocks*512 for p in t.rglob('*') if p.is_file()),'manifest',h(t/'manifest.json'))

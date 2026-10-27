from pathlib import Path
import json,hashlib
T=Path(__file__).resolve().parents[1];R=T.parent
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
files=[]
for pat in ['overlay/**/*.cs','tests/Program.cs','tests/Tests.csproj','scripts/*.py','README.md','build/prepare.py','evidence/pure-build.log','evidence/pure-tests.log','evidence/shared-build.log','evidence/client-build.log','evidence/static-boundaries.log','evidence/runtime-resource-pins.json','evidence/quest1201-wording-only-proof.json']:
 for p in sorted(T.glob(pat)):files.append({'path':p.relative_to(T).as_posix(),'bytes':p.stat().st_size,'sha256':sha(p)})
deps=[]
for name in ['new-configured-world-npc-interaction-20261026/overlay/shared/New_ConfiguredNpcReadProtocol.cs','new-world-quest1202-ui-20261026/manifest.json','new-world-combat-host-20261026/overlay/shared/New_ConfiguredCombatProtocol.cs','new-world-combat-host-20261026/overlay/shared/New_ConfiguredWorldContract.cs','new-world-combat-host-20261026/overlay/client/Business/New_ConfiguredWorldLaunchOptions.cs','new-world-combat-host-20261026/overlay/client/Business/New_ConfiguredWorldClientInputs.cs','new-world-authoritative-combat-core-20261026/config/monster1087-registry.v1.json','new-world-combat-host-20261026/results/actual-genesis-health.json','new-world-combat-host-20261026/results/actual-genesis-roster.json']:
 p=R/name;deps.append({'path':name,'bytes':p.stat().st_size,'sha256':sha(p)})
for p in sorted((R/'new-world-quest1202-ui-20261026/overlay/client/UI').glob('*.cs')):deps.append({'path':p.relative_to(R).as_posix(),'bytes':p.stat().st_size,'sha256':sha(p)})
obj={'kind':'NEW-source-world-combat-client-and-quest1202-adapter','productionFiles':10,'files':files,'dependencies':deps,'compileSourceSnapshot':{'path':'build/source-snapshot.json','sha256':sha(T/'build/source-snapshot.json')},'verification':{'pureTests':128,'staticBoundaries':11,'actualGodotSharpClientCompile':'0 warnings, 0 errors','actualEngine':'not run; root QA required','windows':'not run'},'restrictions':['Root only Git/engine9007','Frozen1201 untouched','map1-only combat; ordinary31map mode unchanged','No predicted HP/death/kills/rewards','Wulai placeholder; no recovered original combat animation claim']}
p=T/'manifest.json';p.write_text(json.dumps(obj,ensure_ascii=False,indent=2)+'\n');print(len(files),'files',sum(v['bytes'] for v in files),'bytes','manifest SHA256',sha(p))

from pathlib import Path
import json,hashlib
T=Path(__file__).resolve().parents[1];R=T.parent
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
files=[]
for pattern in ['overlay/**/*.cs','tests/Program.cs','tests/Tests.csproj','README.md','scripts/*.py','build/prepare.py','evidence/pure-build.log','evidence/pure-tests.log','evidence/shared-build.log','evidence/client-build.log','evidence/static-boundaries.log','evidence/actual-host-guide-replies.json']:
 for p in sorted(T.glob(pattern)):files.append({'path':p.relative_to(T).as_posix(),'bytes':p.stat().st_size,'sha256':sha(p)})
deps=[]
for name in ['new-world-combat-client-20261026/manifest.json','new-world-quest1203-ui-20261026/manifest.json','new-world-quest1203-ui-20261026/evidence/asset-dependencies.json','new-world-quest1203-host-20261026/overlay/shared/New_ConfiguredGuide1203Protocol.cs','new-world-quest1203-host-20261026/overlay/shared/New_ConfiguredWorldContract.cs','new-world-quest1203-host-20261026/overlay/client/Business/New_ConfiguredWorldLaunchOptions.cs','new-world-quest1203-host-20261026/overlay/client/Business/New_ConfiguredWorldClientInputs.cs']:
 p=R/name;deps.append({'path':name,'sha256':sha(p),'bytes':p.stat().st_size})
for p in sorted((R/'new-world-quest1203-ui-20261026/overlay/client/UI').glob('*.cs')):deps.append({'path':p.relative_to(R).as_posix(),'sha256':sha(p),'bytes':p.stat().st_size})
obj={'kind':'NEW-independent-quest1203-actual-client-integration','productionOverlayFiles':5,'files':files,'dependencies':deps,'sourceSnapshotSha256':sha(T/'build/source-snapshot.json'),'verification':{'pureTests':127,'staticChecks':23,'sharedSources':189,'clientSources':1151,'actualGodotSharpCompile':'0warnings/0errors','actualEngine':'NOT_RUN_rootonly','windows':'NOT_RUN'},'enablement':'explicit GuideMode plus matching authenticated Join only; default31/frozen1202off','serverAssemblyReferences':False}
p=T/'manifest.json';p.write_text(json.dumps(obj,ensure_ascii=False,indent=2)+'\n');print(len(files),'files',sum(f['bytes'] for f in files),'bytes','manifestSHA256',sha(p))

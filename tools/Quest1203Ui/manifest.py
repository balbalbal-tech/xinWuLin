from pathlib import Path
import hashlib,json
T=Path(__file__).resolve().parent
files=[]
for pattern in ['overlay/client/UI/*.cs','README.md','manifest.py','NuGet.Config','tests/Program.cs','tests/Tests.csproj','tests/*log','compile/QuestViewCompile.csproj','compile/build.log','evidence/*.py','evidence/*.json','evidence/*log']:
 for p in sorted(T.glob(pattern)):files.append({'path':str(p.relative_to(T)),'bytes':p.stat().st_size,'sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
obj={'status':'PURE_RELOCATED_SOURCE_AND_GODOTSHARP_PASS_NOT_ENGINE','productionFiles':4,'pureTests':93,'relocatedTests':93,'sourceChecks':7,'files':files,'runtimeAssetDependencies':json.loads((T/'evidence/asset-dependencies.json').read_text()),'policyId':'NEW-quest1203-guide2-explicit-confirm-v1','sourceQuestRowSha256':'eccd59896f8d0f3474ef558a38d2135609a0ce6507d53b1d3c0a08ee26efe5e0','authorityDependency':'new-world-quest1203-authority-adapter-20261026/src/Wire.cs (coordinator mapping, not directly linked)','unverified':['Actual Godot rendering and pointer interactions','Authenticated Host integration','Windows playability','Original剧情/战斗/过场 not restored']}
p=T/'manifest.json';p.write_text(json.dumps(obj,ensure_ascii=False,indent=2)+'\n');print(len(files),'files',sum(f['bytes'] for f in files),'bytes; manifest SHA256',hashlib.sha256(p.read_bytes()).hexdigest())

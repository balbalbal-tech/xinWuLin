from pathlib import Path
import json,hashlib
W=Path.cwd();T=W/'new-world-combat-host-20261026';B=W/'new-world-quest1201-host-20261026'
def info(p):return dict(path=str(p.relative_to(W)),bytes=p.stat().st_size,sha256=hashlib.sha256(p.read_bytes()).hexdigest())
files=[]
for p in sorted((T/'overlay').rglob('*')):
 if p.is_file():
  row=info(p);row['sourcePath']=row.pop('path');row['path']=p.relative_to(T/'overlay').as_posix();files.append(row)
for folder,prefix in [(W/'new-world-combat-host-bridge-20261026/src','server-business/Online/CombatBridge'),(W/'new-world-combat-health-replication-20261026/src','server-business/CombatHealthReplication')]:
 for p in sorted(folder.iterdir()):
  if p.suffix not in ['.cs','.csproj'] or p.name=='WorldCombatHostBridge.csproj':continue
  row=info(p);row['sourcePath']=row.pop('path');row['path']=prefix+'/'+p.name;files.append(row)
runtime=[]
for folder in [T/'build/server/bin/Release/net8.0',T/'build/shared/bin/Release/net8.0',T/'build/client/.godot/mono/temp/bin/Release',T/'build/client/.godot/mono/temp/bin/Debug']:
 for p in sorted(folder.iterdir()):
  if p.is_file() and p.suffix in ['.dll','.pdb','.json']:runtime.append(info(p))
proofs=[info(T/'results'/n) for n in ['shared-pdb-proof.json','server-pdb-proof.json','client-pdb-proof.json','script-path-proof.json','debug-stage.json','pure-tests.json','resource-stage-proof.json','frozen1201-integrity.json']]
assets=json.load(open(T/'results/resource-stage-proof.json'))['rows']
manifest=dict(kind='NEW-worlddb-combat1202-host-v1',files=files,runtime=runtime,proofs=proofs,sourceInputs=info(T/'source-inputs.json'),physicalClientProject=str((T/'build/client').relative_to(W)),clientPackage=info(W/'new-world-combat-client-20261026/manifest.json'),corePackage=info(W/'new-world-combat-restore-20261026/manifest.json'),aggregatePackage=info(W/'new-world-combat-quest-aggregate-20261026/manifest.json'),existingAssetDependencies=assets,engineAccepted=False,windowsExecution='NOT_RUN',newSaveOnly=True,defaultReadonly31Preserved=True,combatPlayableMaps=[1],onlyQuestIds=[1201,1202],actualTcp=info(Path(json.load(open(T/'results/latest-tcp-run.json'))['directory'])/'restart-receipt.json'))
(T/'manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n');print(json.dumps(info(T/'manifest.json')))

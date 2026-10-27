from pathlib import Path
import json,hashlib
W=Path.cwd();T=W/'new-world-quest1203-host-20261026';B=W/'new-world-combat-host-20261026'
def info(p):return dict(path=str(p.relative_to(W)),bytes=p.stat().st_size,sha256=hashlib.sha256(p.read_bytes()).hexdigest())
files=[]
for p in sorted((T/'overlay').rglob('*')):
 if not p.is_file():continue
 row=info(p);row['sourcePath']=row.pop('path');row['path']=p.relative_to(T/'overlay').as_posix();base=B/'overlay'/row['path'];row['baselineSha256']=info(base)['sha256'] if base.is_file() else None;row['changedFromCombatBaseline']=not base.is_file() or base.read_bytes()!=p.read_bytes();files.append(row)
runtime=[]
for folder in [T/'build/server/bin/Release/net8.0',T/'build/shared/bin/Release/net8.0',T/'build/client/.godot/mono/temp/bin/Release',T/'build/client/.godot/mono/temp/bin/Debug']:
 for p in sorted(folder.iterdir()):
  if p.is_file() and p.suffix in ['.dll','.pdb','.json']:runtime.append(info(p))
proofs=[info(T/'results'/n) for n in ['shared-pdb-proof.json','server-pdb-proof.json','client-pdb-proof.json','script-path-proof.json','debug-stage.json','pure-tests.json','compat1202-tests.json','resource-stage-proof.json','frozen-baselines-integrity.json']]
manifest=dict(kind='NEW-worlddb-guide1203-host-v1',files=files,runtime=runtime,proofs=proofs,sourceInputs=info(T/'source-inputs.json'),physicalClientProject=str((T/'build/client').relative_to(W)),baselineCombat=info(B/'manifest.json'),clientPackage=info(W/'new-world-quest1203-client-20261026/manifest.json'),uiPackage=info(W/'new-world-quest1203-ui-20261026/manifest.json'),corePackage=info(W/'new-world-combat-restore-20261026/manifest.json'),oldAggregatePackage=info(W/'new-world-combat-quest-aggregate-20261026/manifest.json'),guideAggregatePackage=info(W/'new-world-quest1203-aggregate-namespaced-20261026/manifest.json'),guideAuthorityPackage=info(W/'new-world-quest1203-authority-readonly-20261026/manifest.json'),existingAssetDependencies=json.load(open(T/'results/resource-stage-proof.json'))['rows'],engineAccepted=False,windowsExecution='NOT_RUN',originalEscortOrCombatRecovered=False,newSaveOnly=True,defaultReadonly31Preserved=True,oldCombat1202Preserved=True,guidePlayableMaps=[1],onlyQuestIds=[1201,1202,1203],actualTcp=info(Path(json.load(open(T/'results/latest-tcp-run.json'))['directory'])/'restart-receipt.json'),compat1202Tcp=info(Path(json.load(open(T/'results/latest-compat1202-tcp-run.json'))['directory'])/'restart-receipt.json'))
manifest['independentMovementReview']=info(W/'new-world-quest1203-movement-independent-review-20261026/manifest.json')
manifest['movementReadCancelTcp']=info(Path(json.load(open(T/'results/latest-raw_movement_read_cancel_probe.json'))['directory'])/'process-receipt.json')
manifest['foregroundCapabilityTcp']=info(Path(json.load(open(T/'results/latest-raw_foreground_capability_probe.json'))['directory'])/'process-receipt.json')
(T/'manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n');print(json.dumps(info(T/'manifest.json')))

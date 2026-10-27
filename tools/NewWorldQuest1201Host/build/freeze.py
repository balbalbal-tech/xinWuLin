from pathlib import Path
import json,hashlib,xml.etree.ElementTree as E
W=Path.cwd();T=W/'new-world-quest1201-host-20261026';B=W/'new-configured-world-npc-interaction-20261026'
def info(p):return dict(path=str(p.relative_to(W)),bytes=p.stat().st_size,sha256=hashlib.sha256(p.read_bytes()).hexdigest())
base=json.load(open(B/'source-inputs.json'));lookup={('server-business/Online/' if k=='server' else k+'/')+r['link']:Path(r['source']) for k,rows in base.items() for r in rows}
files=[]
for p in sorted((T/'overlay').rglob('*')):
 if not p.is_file():continue
 rel=p.relative_to(T/'overlay').as_posix();row=info(p);row['sourcePath']=row.pop('path');row['path']=rel
 prior=B/'overlay'/rel
 if not prior.exists():prior=lookup.get(rel)
 row['operation']='update' if prior is not None and prior.exists() else 'add';row['baseSha256']=info(prior)['sha256'] if row['operation']=='update' else None
 if row['operation']=='update':row['basePath']=str(prior.relative_to(W))
 files.append(row)
runtime=[]
for folder in [T/'build/server/bin/Release/net8.0',T/'build/shared/bin/Release/net8.0',T/'build/client/.godot/mono/temp/bin/Release',T/'build/client/.godot/mono/temp/bin/Debug']:
 for p in sorted(folder.iterdir()):
  if p.is_file() and p.suffix in ['.dll','.pdb','.json']:runtime.append(info(p))
proofs=[info(T/'results'/n) for n in ['shared-pdb-proof.json','server-pdb-proof.json','client-pdb-proof.json','script-path-proof.json','debug-stage.json','frozen-baselines-integrity-rechecked.json','pure-tests.json']]
manifest=dict(kind='NEW-worlddb-quest1201-host-activation-v1',baselineMain='445022bcaef95735f706a373f5c6e4fe390af35f',files=files,physicalClientProject=str((T/'build/client').relative_to(W)),runtime=runtime,proofs=proofs,sourceInputs=info(T/'source-inputs.json'),persistencePackage=info(W/'new-world-quest1201-persistence-20261026/delivery-manifest.json'),engineAccepted=False,windowsExecution='NOT_RUN',readonlyDefaultPreserved=True,newSaveOnly=True,onlyQuestId=1201,sourcePolicySha256='84efbffc911021c21bb663d14679bfa3ed72e1648a9c1941c733b285db9b9bb7',productionProjectPatch=info(W/'quest1201-main-integration-20261026/overlay/server-business/Online/Jianxia2.BusinessHost.csproj'),actualTcp=info(Path(json.load(open(T/'results/latest-tcp-run.json'))['directory'])/'restart-receipt.json'))
manifest['existingAssetDependencies']=json.load(open(T/'results/ui-asset-stage-proof.json'))['rows']
manifest['runtimeAssetMaterialization']=info(W/'quest1201-main-integration-20261026/runtime-ui-materialization.json')
manifest['existingMainAssetVerification']=info(W/'quest1201-main-integration-20261026/existing-ui-assets-verified.json')
manifest['runtimeAssetStageProof']=info(T/'results/ui-asset-stage-proof.json')
(T/'manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n');print(json.dumps(info(T/'manifest.json')))

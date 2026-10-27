#!/usr/bin/env python3
"""Pin final physical product and QA inputs; never runs engine/listeners."""
import argparse,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parent.parent;Q=Path(__file__).resolve().parent;I=ROOT/'new-world-all31-source-motion-integrated-20261026';P=I/'build/client'
def sha(p):
 with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--manifest-sha',required=True);ap.add_argument('--client-sha',required=True);a=ap.parse_args();assert sha(I/'manifest.json')==a.manifest_sha
 data=json.loads((I/'manifest.json').read_text());hashes={}
 def pin(path,expected=None):
  p=Path(path);p=p if p.is_absolute() else ROOT/p
  assert p.is_file() and not any(x.is_symlink() for x in (p,*p.parents)),str(p)
  digest=sha(p);assert expected is None or digest==expected,str(p);hashes[p.relative_to(ROOT).as_posix()]=digest
 def scan(value):
  if isinstance(value,dict):
   if 'sha256' in value:
    path=value.get('sourcePath',value.get('runtimePath',value.get('path')))
    if path and (ROOT/path).is_file():pin(path,value['sha256'])
   for child in value.values():scan(child)
  elif isinstance(value,list):
   for child in value:scan(child)
 pin(I/'manifest.json');scan(data)
 for base in (P/'assets',P/'.godot/mono/temp/bin/Release',P/'.godot/mono/temp/bin/Debug',I/'build/server/bin/Release/net8.0'):
  for p in base.rglob('*'):
   if p.is_file():pin(p)
 for pattern in ('*.cs','*.csproj','*.tscn'):
  for p in P.rglob(pattern):pin(p)
 for p in I.glob('source-inputs.json'):
  pin(p)
  rows=json.loads(p.read_text())
  if isinstance(rows,dict):rows=[r for group in rows.values() for r in group]
  for row in rows:pin(row['compilePath'],row['sha256'])
 for name in ('project.godot','Business/Business.tscn'):pin(P/name)
 for p in (I/'results').glob('*proof.json'):pin(p)
 config=str((I/'inputs/runtime/maps.v1.json').relative_to(ROOT));source=str((I/'inputs/runtime/npc-readonly-source.v1.json.gz').relative_to(ROOT));policy=str((I/'inputs/runtime/quest1201-new-policy.v1.json').relative_to(ROOT));registry=str((I/'inputs/runtime/all31-monster-registry.v1.json').relative_to(ROOT));population=str((I/'inputs/runtime/population.packed.v1.json').relative_to(ROOT))
 for p in (config,source,policy,registry,population,'new-world-all31-combat-registry-20261026/config/registry.v1.json','experimental-road170-profile-integration-20261026/overlay/config/configured-world/maps.NEW168-170.v1.json'):pin(p)
 plan=json.loads((Q/'qa/plan.json').read_text());plan['status']='READY_FROZEN_FOR_ROOT_ONLY_NOT_EXECUTED';(Q/'qa/plan.json').write_text(json.dumps(plan,ensure_ascii=False,indent=2)+'\n')
 for p in Q.iterdir():
  if p.is_file() and p.suffix in ('.py','.md','.json') and p.name!='runtime-pins.json':pin(p)
 for dependency in ('capability_redaction.py','health_evidence_all31.py','replay_all31_wire.py','replay_guide_wire.py','coverage-plan.json'):
  pin(ROOT/'new-world-all31-normal-input-qa-20261026'/dependency)
 for folder in ('qa','coverage-fixture','motion-source','motion-import-r2'):
  for p in (Q/folder).rglob('*'):
   if p.is_file() and '__pycache__' not in p.parts:pin(p)
 client=P/'.godot/mono/temp/bin/Release/Jianxia2.Client.dll';shared=P/'.godot/mono/temp/bin/Release/Jianxia2.Shared.dll';server=I/'build/server/bin/Release/net8.0/Jianxia2.BusinessHost.dll'
 assert sha(client)==a.client_sha
 pins={'frozen':True,'status':'READY_FROZEN_FOR_ROOT_ONLY_NOT_EXECUTED','integrationManifestSha256':a.manifest_sha,'clientSha256':sha(client),'sharedSha256':sha(shared),'serverSha256':sha(server),'configPath':config,'sourcePath':source,'policyPath':policy,'registryPath':registry,'populationPath':population,'frozenFiles':hashes}
 (Q/'runtime-pins.json').write_text(json.dumps(pins,indent=2)+'\n');print(json.dumps({'status':pins['status'],'files':len(hashes),'runtimePinsSha256':sha(Q/'runtime-pins.json'),'engineStarted':False,'listenersStarted':False}))
if __name__=='__main__':main()

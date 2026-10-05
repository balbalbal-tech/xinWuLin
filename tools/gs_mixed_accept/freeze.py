#!/usr/bin/env python3
"""Freeze only this approved source/evidence tree; no runtime, target write or Git."""
import hashlib,json
from pathlib import Path
from check_whitelist import files
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/mixed-accept'
def main():
 if (DOC/'MANIFEST.sha256').exists():raise SystemExit('Already frozen; do not overwrite')
 base=json.loads((DOC/'baseline.json').read_text());shared=base['permittedProductionEdits'];new=base['permittedProductionNew'];unchanged=[r for r in base['dependencies'] if r['path'] not in shared]
 dep={r['path'] for r in unchanged};rows=[];payload=[]
 for rel,p in sorted(files(ROOT).items()):
  if rel in ['docs/gs-foundation/mixed-accept/whitelist.json','docs/gs-foundation/mixed-accept/MANIFEST.sha256']:continue
  if p.suffix.lower() in ['.dll','.pdb','.so','.elf','.tar','.gz','.zip']:raise ValueError('unexpected binary/archive '+rel)
  row={'path':rel,'bytes':p.stat().st_size,'sha256':hashlib.sha256(p.read_bytes()).hexdigest()};rows.append(row)
  if rel not in dep:payload.append(rel)
 bypath={r['path']:r for r in rows};overlay=[]
 for rel in list(shared)+new:
  item=dict(bypath[rel]);item['beforeSha256']=shared.get(rel);overlay.append(item)
 w={'status':'Frozen worker source/evidence; parent independent acceptance and publication not claimed','baseline':base['baselineCommit'],'productionOverlay':overlay,'beforeChecks':base['dependencies'],'unchangedDependencies':unchanged,'payload':payload,'files':rows,'excluded':'All path components named runtime or __pycache__; .pyc; no DLL/native inputs'}
 (DOC/'whitelist.json').write_text(json.dumps(w,indent=2)+'\n')
 manifest=''.join(hashlib.sha256(p.read_bytes()).hexdigest()+'  '+rel+'\n' for rel,p in sorted(files(ROOT).items()))
 (DOC/'MANIFEST.sha256').write_text(manifest)
 print(json.dumps({'files':len(rows)+2,'payload':len(payload)+2,'unchangedDependencies':len(unchanged),'productionOverlay':overlay,'manifestSha256':hashlib.sha256((DOC/'MANIFEST.sha256').read_bytes()).hexdigest()}))
if __name__=='__main__':main()

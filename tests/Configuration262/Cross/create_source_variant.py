#!/usr/bin/env python3
"""Prepare a NEW physical-cell9-only full GS source in a private test deployment.
Does not modify original source, C# pins, binaries, or grant any gameplay item.
"""
import hashlib,json,pathlib,sys
root=pathlib.Path(sys.argv[2]).resolve()
deploy=pathlib.Path(sys.argv[1]).resolve()
if not deploy.name.startswith('equipment262-deployment-'):raise ValueError('private_deployment_directory_required')
manifest=json.loads((root/'config/ordinary/weapon-capabilities.v2.json').read_text())
source=deploy/'CombatTestItems/Resources/original/settings/item/weapon.txt'; raw=source.read_bytes()
sha=lambda b:hashlib.sha256(b).hexdigest()
if sha(raw)!=manifest['sourceSha256']:raise ValueError('original_full_source_sha')
lines=raw.split(b'\r\n'); found=[]
for n,line in enumerate(lines[1:],1):
 if not line:continue
 cells=line.decode('gbk',errors='strict').split('\t')
 if len(cells)!=30:raise ValueError('column_count')
 if cells[1:4]==['0','3','10005']:found.append((n,cells))
if len(found)!=1:raise ValueError('non_unique_source_identity')
n,cells=found[0]; prior=cells[9];cells[9]=sys.argv[3] if len(sys.argv)>3 else '200;400';line='\t'.join(cells).encode('gbk',errors='strict');lines[n]=line;changed=b'\r\n'.join(lines)
# Byte-level proof, not just decoded equivalence.
old=raw.split(b'\r\n');new=changed.split(b'\r\n')
assert len(old)==len(new)
for i,(a,b) in enumerate(zip(old,new)):
 if i!=n:assert a==b
 else:
  aa=a.split(b'\t');bb=b.split(b'\t');assert len(aa)==len(bb)==30
  assert all(a==b for j,(a,b) in enumerate(zip(aa,bb)) if j!=9)
entry=dict(manifest['templates'][0]);assert entry['particular']==10005;entry['rowSha256']=sha(line)
identity=sha(changed);directory=deploy/'CombatTestItems/Resources/configured-sources-v3';(directory/'tables').mkdir(parents=True,exist_ok=True)
(directory/'tables'/f'{identity}.txt').write_bytes(changed)
registry={'version':3,'sources':[{'sourceSha256':identity,'derivedFromSha256':manifest['sourceSha256'],'provenance':'NEW-full-GS-physical-cell9-derivative','path':f'tables/{identity}.txt','grantEnabled':True,'templates':[entry]}]}
(directory/'registry.json').write_text(json.dumps(registry,ensure_ascii=False,indent=2)+'\n')
print(json.dumps({'sourceSha256':identity,'rowSha256':entry['rowSha256'],'physicalLine':n+1,'before':prior,'after':cells[9],'onlyRawCell9Changed':True,'bytes':len(changed)}))

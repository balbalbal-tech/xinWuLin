from pathlib import Path
import json,hashlib,runpy
B=Path('recovery-2350');H=B/'guide1206-paired-release';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
accept=json.loads((H/'FINAL_ACCEPTANCE.json').read_text());assert accept['mainPass'] and accept['storeAuditPass']
runpy.run_path(str(H/'prepare-final41.py'))
m=json.loads((H/'CANDIDATE_MANIFEST.json').read_text());rows={r['path']:r for r in m['files']}
for name in accept['manifests']:
 p=Path(name);v=json.loads(p.read_text());files=v if isinstance(v,list) else v['files']
 for r in files:
  f=Path(r['source']);assert sha(f)==r['sha256'] and f.stat().st_size==r['bytes'],str(f)
  if r['path'] in rows:assert rows[r['path']]['sha256']==r['sha256'],r['path']
  rows[r['path']]=r
p=H/'SOURCE_RECONCILIATION.json';v=json.loads(p.read_text());v['status']='PASS final41 source, full builds, final Main and independent Store audits';v['validationBoundary']='Original40 8195/53fa failures preserved as negative controls. Final41 9fb3/efc4 slow07=102, submit08=162, cold09=28 all PASS. Admission21.420s < unchanged30s. Actual final memo0c80 Store74 PASS; perf f017 is separate build of same3 sources.';v['finalAcceptance']=accept;p.write_text(json.dumps(v,indent=2)+'\n')
for p,r in rows.items():
 f=Path(r['source'])
 if f==H/'SOURCE_RECONCILIATION.json':r['sha256']=sha(f);r['bytes']=f.stat().st_size
 else:assert sha(f)==r['sha256'] and f.stat().st_size==r['bytes'],str(f)
for n in ['FINAL_ACCEPTANCE.json','finalize.py']:
 f=H/n;rows['docs/qa/guide1206-paired-final41-20261030/'+n]={'path':'docs/qa/guide1206-paired-final41-20261030/'+n,'source':str(f),'sha256':sha(f),'bytes':f.stat().st_size}
prod=[r for p,r in rows.items() if not p.startswith(('docs/','tests/')) and p!='README.md'];assert len(prod)==41
expected=json.loads((B/'server/ordinary-guide1206-paired/PRODUCT_INPUTS_FINAL41.json').read_text())['files'];assert {r['path']:r['sha256'] for r in prod}=={r['path']:r['sha256'] for r in expected}
p=H/'FINAL_MANIFEST.json';p.write_text(json.dumps({'scope':'Final41 paired1206 source+components+historical negative controls+final actual Main102/162/28+independent audits. No binaries, runtime credentials, or Windows execution claim.','files':list(rows.values())},indent=2)+'\n');print(json.dumps({'files':len(rows),'productFiles':len(prod),'sha256':sha(p),'bytes':sum(r['bytes'] for r in rows.values())},indent=2))

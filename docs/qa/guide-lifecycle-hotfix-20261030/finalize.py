from pathlib import Path
import json,hashlib,runpy
B=Path('recovery-2350');H=B/'guide-lifecycle-hotfix-release';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
a=json.loads((H/'FINAL_ACCEPTANCE.json').read_text());assert a['mainPass'] and a['storeAuditPass'] and a['secretScanPass']
runpy.run_path(str(H/'prepare.py'));rows={r['path']:r for r in json.loads((H/'CANDIDATE_MANIFEST.json').read_text())['files']}
for name in a['manifests']:
 p=Path(name);m=json.loads(p.read_text());rs=m if isinstance(m,list) else m['files']
 for r in rs:
  f=Path(r['source']);assert sha(f)==r['sha256'] and f.stat().st_size==r['bytes'],str(f)
  if r['path'] in rows:assert rows[r['path']]['sha256']==r['sha256']
  rows[r['path']]=r
p=H/'SOURCE_RECONCILIATION.json';v=json.loads(p.read_text());v['status']='PASS exact single-source hotfix, actual Host32/Main44+62, independent Store audits';v['pending']=None;v['finalAcceptance']=a;p.write_text(json.dumps(v,indent=2)+'\n')
for r in rows.values():
 f=Path(r['source'])
 if f==p:r['sha256']=sha(f);r['bytes']=f.stat().st_size
 else:assert sha(f)==r['sha256'] and f.stat().st_size==r['bytes']
for n in ['FINAL_ACCEPTANCE.json','finalize.py']:
 f=H/n;path='docs/qa/guide-lifecycle-hotfix-20261030/'+n;rows[path]={'path':path,'source':str(f),'sha256':sha(f),'bytes':f.stat().st_size}
f=B/'store/guide-lifecycle-main-audit/SECRET_REVIEW.json';path='docs/qa/guide-lifecycle-main-store-audit/SECRET_REVIEW.json';rows[path]={'path':path,'source':str(f),'sha256':sha(f),'bytes':f.stat().st_size}
assert len([r for p,r in rows.items() if not p.startswith(('docs/','tests/')) and p!='README.md'])==1
p=H/'FINAL_MANIFEST.json';p.write_text(json.dumps({'scope':'Single existingHost/two successful-transition readiness retirements; actualHost32+Main44/62+Store audits PASS. Historical QA failures retained. Goal7/UI2 excluded. No binaries/credentials/Windows execution claim.','files':list(rows.values())},indent=2)+'\n');print(json.dumps({'files':len(rows),'sha256':sha(p),'bytes':sum(r['bytes'] for r in rows.values())},indent=2))

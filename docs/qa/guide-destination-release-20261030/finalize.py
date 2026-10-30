from pathlib import Path
import json,hashlib,runpy
B=Path('recovery-2350');H=B/'guide-destination-release';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
a=json.loads((H/'FINAL_ACCEPTANCE.json').read_text());assert a['mainPass'] and a['storeAuditPass'] and a['mainSecretScanPass']
runpy.run_path(str(H/'prepare.py'));rows={r['path']:r for r in json.loads((H/'CANDIDATE_MANIFEST.json').read_text())['files']}
for name in a['manifests']:
 p=Path(name);m=json.loads(p.read_text());files=m if isinstance(m,list) else m['files']
 for r in files:
  f=Path(r['source']);assert sha(f)==r['sha256'] and f.stat().st_size==r['bytes'],str(f)
  if r['path'] in rows:assert rows[r['path']]['sha256']==r['sha256'],r['path']
  rows[r['path']]=r
for f,path in [(H/'README.md','README.md'),(H/'FINAL_ACCEPTANCE.json','docs/qa/guide-destination-release-20261030/FINAL_ACCEPTANCE.json'),(H/'finalize.py','docs/qa/guide-destination-release-20261030/finalize.py'),(B/'store/guide-destination-owner-audit/MAIN55_SECRET_REVIEW.json','docs/qa/guide-destination-owner-audit/MAIN55_SECRET_REVIEW.json')]:
 rows[path]={'path':path,'source':str(f),'sha256':sha(f),'bytes':f.stat().st_size}
prod=[r for p,r in rows.items() if not p.startswith(('docs/','tests/')) and p!='README.md'];assert len(prod)==9
for r in rows.values():
 f=Path(r['source']);assert sha(f)==r['sha256'] and f.stat().st_size==r['bytes'];assert not r['path'].lower().endswith(('.dll','.pdb','.exe'))
p=H/'FINAL_MANIFEST.json';p.write_text(json.dumps({'scope':'Goal9 Client-only NEW separate source location action; fullClient/pure84/UI29/server12/Main91/independent Store PASS. Cancel retires local intent only. Hosthotfix6d99 unchanged. Death-during-Goal actual Main not run. Historical failures and earlier scope documents retained.','files':list(rows.values())},indent=2)+'\n');print(json.dumps({'files':len(rows),'products':len(prod),'sha256':sha(p),'bytes':sum(r['bytes'] for r in rows.values())},indent=2))

from pathlib import Path
import json,hashlib,os,difflib
B=Path('recovery-2350');H=B/'guide-lifecycle-hotfix-release';BASE=B/'server/ordinary-guide1206-paired/stage';S=B/'server/guide-goal-host/stage';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
p=B/'server/guide-lifecycle-hotfix/PUBLICATION_MANIFEST.json';m=json.loads(p.read_text());rows={r['path']:r for r in m['files']}
for r in rows.values():
 f=Path(r['source']);assert sha(f)==r['sha256'] and f.stat().st_size==r['bytes']
product=[r for p,r in rows.items() if not p.startswith(('docs/','tests/'))];assert len(product)==1
key='server-business/Online/New_ConfiguredWorldHost.cs';assert product[0]['path']==key
baseline=json.loads((B/'guide1206-paired-release/FINAL_MANIFEST.json').read_text())['files'];baseline={r['path']:r for r in baseline};assert sha(BASE/key)==baseline[key]['sha256']
new=(S/key).read_text();old=(BASE/key).read_text();assert sha(S/key)==product[0]['sha256']
a='fieldEntryUncertain=false;normalGeneric?.BeginRoster();';b='fieldEntryUncertain=false;'
c='all31=next;old?.Dispose();normalGeneric?.BeginRoster();quest?.Dispose();';d='all31=next;old?.Dispose();quest?.Dispose();'
assert new.count(a)==new.count(c)==1;assert new.replace(a,b).replace(c,d)==old
changed=[];added=[];equal=0
for directory,dirs,files in os.walk(S):
 dirs[:]=[x for x in dirs if x not in {'bin','obj','.godot','.git','node_modules','build-artifacts'}]
 for name in files:
  f=Path(directory)/name;r=f.relative_to(S).as_posix()
  if r.startswith(('docs/','tests/','client/assets/maps/')):continue
  base=BASE/r
  if not base.exists():added.append(r)
  elif sha(f)!=sha(base):changed.append(r)
  else:equal+=1
assert changed==[key] and not added,(changed,added)
for r in json.loads((B/'server/ordinary-guide1206-paired/PRODUCT_INPUTS_FINAL41.json').read_text())['files']:
 if r['path']!=key:assert sha(S/r['path'])==r['sha256']
client=BASE/'client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll';assert sha(client)=='9fb3d85b1234b13cff629ec96a7d920f4d17a74cef1fdd1e36e626dffaf1d0ba'
review={'status':'PASS source / HOLD actual Main and final Store audit','publishedBaselineReportedByParent':'79618','baselineProductManifestSha256':sha(B/'guide1206-paired-release/FINAL_MANIFEST.json'),'productChanges':[key],'exactSuccessfulTransitionInsertions':2,'wholeStage':{'changed':changed,'new':added,'unchanged':equal},'otherFinal41ProductsExact':40,'clientUnchangedSha256':sha(client),'stage':str(S),'sourceOrder':[key],'scope':'Retire old normalGeneric readiness before first successful-transition State; normal complete roster ACK rebinds. No Guidegoal source/UI, no Store validation relaxation.','staticReview':'BeginRoster clears ready, disposes old sessions and clears acknowledgedEpoch/journal. Repeated call inside Roster is safe. CancelContact checks old journal currentness before Store cancellation. Invalid Travel Prepare/Validate precedes retirement.','pending':'Actual Main transition regression + completed independent Store audit.'}
(H/'SOURCE_RECONCILIATION.json').write_text(json.dumps(review,indent=2)+'\n');(H/'PRODUCT.diff').write_text(''.join(difflib.unified_diff(old.splitlines(True),new.splitlines(True),fromfile='published79618/'+key,tofile='hotfix/'+key)))
def add(f,path):rows[path]={'path':path,'source':str(f),'sha256':sha(f),'bytes':f.stat().st_size}
for n in ['SOURCE_RECONCILIATION.json','PRODUCT.diff','prepare.py','RELEASE.md']:
 if (H/n).exists():add(H/n,'docs/qa/guide-lifecycle-hotfix-20261030/'+n)
if (H/'README.md').exists():add(H/'README.md','README.md')
(H/'CANDIDATE_MANIFEST.json').write_text(json.dumps({'scope':'HOLD actual Main and final Store audit; only one existing Host product, two insertions; Goal candidate excluded.','files':list(rows.values())},indent=2)+'\n');print(len(rows),sha(H/'CANDIDATE_MANIFEST.json'),equal)

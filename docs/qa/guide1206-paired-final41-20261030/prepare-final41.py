from pathlib import Path
import json,hashlib,os,difflib
B=Path('recovery-2350');H=B/'guide1206-paired-release';S=B/'server/ordinary-guide1206-paired/stage';BASE=B/'integration-selection-worldmap/stage'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
original=['server/ordinary-guide1206','store/ordinary-guide1206','server/ordinary-guide1206-client','ui-guide1206','server/ordinary-guide1206-paired']
updates=['server/ordinary-guide1206-reading-lease','store/guide-recovery-memo','ui-guide1206/guidance-compact']
extras=['store/ordinary-guide1206-negatives','store/ordinary-guide1206-paired-evidence','store/ordinary-guide1206-reading-store','store/guide-open-profile','store/ordinary1206-main-chain-audit','store/guide-open-cache-negatives']
allowed={'shared/New_ConfiguredGuide1206Protocol.cs','server-business/Online/OrdinaryGuide1206/NewGuide1206Session.cs','server-business/All31ManualLevelAggregate/store/FreshCombatQuestStore.cs','server-business/All31ManualLevelAggregate/store/GenericRootTransactions.cs','client/Business/New_Guide1206ClientCoordinator.cs'}
rows={};order=[];replacements=[]
for package in original+updates+extras:
 p=B/package/'PUBLICATION_MANIFEST.json';m=json.loads(p.read_text());order.append({'manifest':str(p),'sha256':sha(p),'files':len(m['files'])})
 for r in m['files']:
  src=Path(r['source']);assert sha(src)==r['sha256'] and src.stat().st_size==r['bytes'],str(src)
  if r['path'] in rows and rows[r['path']]['sha256']!=r['sha256']:
   assert package in updates and r['path'] in allowed,r['path']
   replacements.append({'path':r['path'],'oldSha256':rows[r['path']]['sha256'],'newSha256':r['sha256'],'package':package})
  rows[r['path']]=r
p=B/'server/ordinary-guide1206-reading-lease/EVIDENCE_MANIFEST.json'
m=json.loads(p.read_text());order.append({'manifest':str(p),'sha256':sha(p),'files':len(m['files'])})
for r in m['files']:
 src=Path(r['source']);assert sha(src)==r['sha256'] and src.stat().st_size==r['bytes']
 assert r['path'] not in rows
 rows[r['path']]=r
assert {r['path'] for r in replacements}==allowed
prod={p:r for p,r in rows.items() if not p.startswith(('docs/','tests/')) and p!='README.md'}
expected=json.loads((B/'server/ordinary-guide1206-paired/PRODUCT_INPUTS_FINAL41.json').read_text())['files'];assert len(prod)==len(expected)==41
for r in expected:assert prod[r['path']]['sha256']==r['sha256']==sha(S/r['path']),r['path']
changes=[];new=[];unchanged=0;diff=[]
for directory,dirs,files in os.walk(S):
 dirs[:]=[x for x in dirs if x not in {'bin','obj','.godot','.git','node_modules','build-artifacts'}]
 for name in files:
  f=Path(directory)/name;p=f.relative_to(S).as_posix()
  if p.startswith(('docs/','tests/','client/assets/maps/')):continue
  old=BASE/p
  if not old.exists():new.append(p)
  elif f.read_bytes()!=old.read_bytes():changes.append(p)
assert set(changes+new)==set(prod),(set(changes+new)-set(prod),set(prod)-set(changes+new))
for r in json.loads((B/'integration-selection-worldmap/inputs.json').read_text()):
 p=r['path']
 if p.startswith(('docs/','tests/')) or p in prod:continue
 assert sha(S/p)==sha(BASE/p),p
 unchanged+=1
for p in sorted(prod):
 old=BASE/p;diff.extend(difflib.unified_diff(old.read_text().splitlines(True) if old.exists() else [],(S/p).read_text().splitlines(True),fromfile='baseline/'+p,tofile='final41/'+p))
def rank(p):
 if p.startswith(('shared/','config/')):return 0
 if p.startswith('server-business/GenericQuestCore/'):return 1
 if p.startswith('server-business/All31ManualLevelAggregate/'):return 2
 if p.startswith('server-business/Online/') and p!='server-business/Online/New_ConfiguredWorldEntry.cs':return 3
 if p.startswith('client/Business/New_Guide1206Client') and not p.endswith('View.cs'):return 4
 if p in ['client/Business/New_Guide1206ClientView.cs','client/UI/NewGuide1206DialogueView.cs']:return 5
 return 6
sourceorder=[{'group':label,'files':sorted(p for p in prod if rank(p)==i)} for i,label in enumerate(['shared/config3','GenericCore9','Store5','Host foundation9','client adapter2','original UI2','paired default/Main/launcher11'])]
assert [len(x['files']) for x in sourceorder]==[3,9,5,9,2,2,11]
review={'status':'SOURCE PASS / FINAL MAIN HOLD','baselineProductCommit':'3c18c8e652360c2d0ac0af3f581741beca24b2cd','stage':str(S),'uniqueProductCount':41,'sourceFrozen':True,'wholeStageDiff':{'changed':len(changes),'new':len(new),'exact41NoUnexpectedProduct':True},'unchangedBaselineNonTestFiles':unchanged,'orderedReplacements':replacements,'newlyTouchedByMemo':'server-business/All31ManualLevelAggregate/store/LevelTransactions.cs','sourceOrder':sourceorder,'compactGuidanceIncluded':True,'originalGuidance64ceExcluded':True,'noGitWrites':True,'validationBoundary':'Original 40-source 8195/53fa chain retains failures. Final 41-source 9fb3/efc4 full builds pass; slow07/08/09 actual Main and independent final Store audits pending. Benchmark f017 is not final 0c80ee18 All31ManualLevelAggregate binary (QuestStore af8b is a separate assembly); three memo sources exact. No 30s timeout relaxation.','readingLease':'Guide-only absolute 300s final ACK admission; fresh Core mutation cap remains10s; no renewal/autoACK','memoBoundary':'Open-local successful content-validated snapshots only, narrow ordinary Guide configuration, 512 max; laterOpen rereads; sameOpen duplicate dependencies not reread.','defaultDirectory':'runtime/characters-ordinary-guide1206-named-v2','freshMarker':'NEW-generic-root-guide1206-fresh-v2-20261030','oldDataMigration':False}
def write(n,o):(H/n).write_text(json.dumps(o,indent=2)+'\n')
write('SOURCE_RECONCILIATION.json',review);write('SOURCE_ORDER.json',sourceorder);write('COMPONENT_ORDER.json',order);write('PRODUCTION_MANIFEST.json',{'files':list(prod.values())});(H/'PRODUCTION.diff').write_text(''.join(diff))
def add(src,path):rows[path]={'path':path,'source':str(src),'sha256':sha(src),'bytes':src.stat().st_size}
for src in sorted((H/'baseline40-build').iterdir()):add(src,'docs/qa/guide1206-paired-source-20261030/'+src.name)
for n in ['BUILD_RESULT_FINAL41.json','PRODUCT_INPUTS_FINAL41.json','host-build2.log','host-build2.log.result.json','client-build2.log','client-build2.log.result.json']:
 src=B/'server/ordinary-guide1206-paired'/n;assert src.exists(),str(src);add(src,'docs/qa/guide1206-paired-final41-20261030/'+n)
for n in ['SOURCE_RECONCILIATION.json','SOURCE_ORDER.json','COMPONENT_ORDER.json','PRODUCTION.diff','RELEASE.md','prepare-final41.py']:add(H/n,'docs/qa/guide1206-paired-final41-20261030/'+n)
add(H/'README.md','README.md')
write('CANDIDATE_MANIFEST.json',{'scope':'HOLD final41: exact source and full builds PASS; final slow07/08/09 actual Main and audits PENDING. Historical failures preserved.','files':list(rows.values())})
print(json.dumps({'files':len(rows),'products':len(prod),'changed':len(changes),'new':len(new),'unchanged':unchanged,'manifestSha256':sha(H/'CANDIDATE_MANIFEST.json')},indent=2))

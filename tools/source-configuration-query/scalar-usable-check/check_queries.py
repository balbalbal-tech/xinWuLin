"""Focused additive-view/direct API and prior-view parity checks. Usage: PACKET_ROOT."""
from pathlib import Path
import importlib.util,json,hashlib,subprocess,sys,gzip,tempfile,shutil
r=Path(sys.argv[1]).absolute();src=r/'src';inputs=r/'query-input-root';v=r/'verification'
reader=src/'tools/source-configuration-query/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll'
baseline=r/'baseline-reader/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll'
resources=src/'server-business/Online/StarterStory/Resources'
def module(path,name):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
q=module(src/'tools/source-configuration-query/query.py','current');old=module(r/'base/tools/source-configuration-query/query.py','old')
checks=0;cases=[]
def check(ok,label):
 global checks
 checks+=1
 if not ok:raise AssertionError(label)
def digest(x):return hashlib.sha256(json.dumps(x,ensure_ascii=False,sort_keys=True,separators=(',',':')).encode()).hexdigest()
def read(dll,kind,view,key,expected_exit=0,resource_root=None):
 args=[kind,view,*map(str,(key if kind=='item' else [key]))]
 if kind=='npc':args.append(str(inputs/'config'))
 if kind=='task':args.append(str(resource_root or resources))
 p=subprocess.run(['dotnet',str(dll),*args],capture_output=True)
 check(p.returncode==expected_exit,'reader exit '+kind+'/'+view+':'+p.stderr.decode())
 data=json.loads(p.stdout);check(data['runtimeAcceptance']=='not-evaluated-not-implied','no runtime admission');return data
snapshot=json.loads((v/'direct-api.json').read_text())
for c in snapshot['task']:
 x=read(reader,'task','scalar-prizes',c['id']);result=x['readerResult']
 check(result['tasks']==c['direct'],'task exact producer output '+str(c['id']))
 check(result['catalogDeclarationCount']==95 and result['helperDocumentSha256']=='2bc3f7c1ab77174760b28a7677874d7dbf6e63f7efd2edec63eb781f7b2da4ae' and not result['runtimeEnabled'] and not result['transactionAuthority'],'task full cohort/globalfunctions pin/no authority')
 wrapped=q.execute(inputs,'task',dict(id=str(c['id']),view='scalar-prizes',resource_root=resources),reader)
 check(wrapped['readerResult']==result,'task exact wrapper pass-through')
 declarations=[d for t in result['tasks'] for e in t['expressions'] for reference in e['references'] for d in reference['scalarDeclarations']]
 for d in declarations:
  if d['kind']=='Activity':check(d['conditionalCalls']==[] and d['sourceBehavior']=='NoActiveGrantCall','Activity not converted to award')
  if d['argumentStatus']=='LevelExpressionUnevaluated':check(d['literalAmount'] is None and d['conditionalCalls'][0]['literalAmount'] is None,'level expression remains unevaluated')
  if d['kind']=='Score':check([a['callee'] for a in d['conditionalCalls']]==['ModifyPlayerCurWeekScore','ModifyTongCurWeekScore'],'two ordered conditional Score calls')
 cases.append(dict(kind='task',id=c['id'],view='scalar-prizes',resultSha256=digest(x)))
for c in snapshot['item']:
 key=[c['key'][k] for k in ('genre','detail','particular')]
 x=read(reader,'item','usable-initial-writes',key);result=x['readerResult']
 for field in ['exactParsedInitialWrites','exactRepresentableStoredKey','exactStoredInitialWrites','exactParsedDeclarations','exactStoredDeclarations','excludedGenre2ParsedDeclarations','excludedGenre2StoredDeclarations','canonicalCandidates']:
  check(result[field]==c[field],'exact item producer output/order '+str(key)+'/'+field)
 projected=bool(c['exactParsedInitialWrites'] or c['exactStoredInitialWrites'])
 check(result['projectionAvailable']==projected and result['coverage']['inDomainRows']==477 and result['coverage']['excludedGenre2Rows']==3,'477/3 scope and explicit projection availability')
 check(result['selectedWinner'] is None and result['laterFinalState']=='Unknown' and not result['runtimeEnabled'],'no selected native winner/final state')
 if c['excludedGenre2ParsedDeclarations']:
  check(x['status']=='SourceDataAvailable' and not projected and result['cohortStatus']=='matched-excluded-genre2-source-declaration','excluded rows retained as source, not projected or missing')
 opts=dict(zip(('genre','detail','particular'),map(str,key)),view='usable-initial-writes')
 check(q.execute(inputs,'item',opts,reader)['readerResult']==result,'item exact wrapper pass-through')
 cases.append(dict(kind='item',key=c['key'],view='usable-initial-writes',projected=projected,resultSha256=digest(x)))
check(read(reader,'task','scalar-prizes',2147483647)['status']=='NotFoundInPinnedScope','unknown task remains scoped not-found')
check(q.execute(inputs,'task',dict(id='0',view='scalar-prizes'),reader)['status']=='InvalidQuery','invalid task ID rejected')
x=read(reader,'item','usable-initial-writes',[2147483647]*3)
check(x['status']=='NotFoundInPinnedScope' and x['readerResult']['exactRepresentableStoredKey'] is None and not x['readerResult']['projectionAvailable'],'out-of-range tuple not narrowed or projected')
check(read(reader,'item','usable-initial-writes',[-1,0,0],2)['status']=='InvalidQuery','negative tuple rejected')
# Newly consumed helper bytes cannot be substituted; original manifest and scalar
# source factory remain fail closed. No original helper is loaded or executed.
with tempfile.TemporaryDirectory(prefix='scalar-source-byte-reject-') as tmp:
 target=Path(tmp)/'resources';shutil.copytree(resources,target);file=target/'original/script/lib/globalfunctions.lua';data=bytearray(file.read_bytes());data[0]^=1;file.write_bytes(data)
 check(read(reader,'task','scalar-prizes',48,2,target)['status']=='ConfigurationIntegrityRejected','tampered helper source rejected')
for view in ('raw','restrictions','native-keys','native-initial-writes'):
 check(read(reader,'item',view,[1,0,32])==read(baseline,'item',view,[1,0,32]),'prior item exact JSON parity '+view)
for task_id,view in ((924,'finish-plan'),(102,'prize-targets')):
 check(read(reader,'task',view,task_id)==read(baseline,'task',view,task_id),'prior task exact JSON parity '+view)
with gzip.open(src/'tools/source-configuration-query/native-seeds-check/direct-api.v1.json.gz','rb') as f:npc=json.load(f)
key13=next(c['key'] for c in npc['cases'] if c['physicalLine']==13)
for view in ('raw','combat-seeds','motion-seeds'):
 check(read(reader,'npc',view,key13)==read(baseline,'npc',view,key13),'prior NPC exact JSON parity '+view)
check(q.PINS==old.PINS,'all existing reader/source pins preserved')
opts=dict(namespace='client-map',key=q.UNITY+':22');x=q.execute(inputs,'map',opts)
check(x==old.execute(inputs,'map',opts) and x['status']=='SourceDataAvailable' and not x['gameplayExecuted'] and not x['grantsRuntimeAdmission'],'prior map22 exact source-only JSON parity')
check(q.VIEWS['item']==old.VIEWS['item']+['usable-initial-writes'] and q.VIEWS['task']==old.VIEWS['task']+['scalar-prizes'],'two additive views only')
for kind in old.VIEWS:
 if kind not in ('item','task'):check(q.VIEWS[kind]==old.VIEWS[kind],'other views unchanged '+kind)
report=dict(status='PASS',checks=checks,cases=cases,baseCommit=json.loads((r/'preimages.json').read_text())[0]['ref'],mapReaderPin=q.PINS['tools/source-map-relations/query_configuration.py'],consumables=snapshot['consumables'],originalGsOrLuaExecuted=False,hostStarted=False,broadTestsReplayed=False,gameplayExecuted=False,currentActorObserved=False,effectAdmissionChanged=False)
(v/'query-checks.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n');print(json.dumps(dict(status='PASS',checks=checks,taskCases=len(snapshot['task']),itemCases=len(snapshot['item']))))

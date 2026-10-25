"""Selected new view/direct API comparisons plus unchanged-view parity; not gameplay or a broad suite.
Usage: check_queries.py PACKET_ROOT (after builds and Program.cs snapshot)."""
from pathlib import Path
import importlib.util,json,hashlib,subprocess,sys
r=Path(sys.argv[1]).absolute();src=r/'src';inputs=r/'query-input-root';v=r/'verification'
reader=src/'tools/source-configuration-query/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll'
baseline=r/'baseline-reader/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll'
def module(path,name):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
q=module(src/'tools/source-configuration-query/query.py','current');old=module(r/'base/tools/source-configuration-query/query.py','old')
checks=0;cases=[]
def check(ok,label):
 global checks
 checks+=1
 if not ok:raise AssertionError(label)
def digest(x):return hashlib.sha256(json.dumps(x,ensure_ascii=False,sort_keys=True,separators=(',',':')).encode()).hexdigest()
def read(dll,kind,view,key,expected_exit=0):
 args=[kind,view,*map(str,(key if kind=='item' else [key]))]
 if kind=='npc':args.append(str(inputs/'config'))
 if kind=='task':args.append(str(src/'server-business/Online/StarterStory/Resources'))
 p=subprocess.run(['dotnet',str(dll),*args],capture_output=True)
 check(p.returncode==expected_exit,'reader exit '+kind+'/'+view+':'+p.stderr.decode())
 data=json.loads(p.stdout);check(data['runtimeAcceptance']=='not-evaluated-not-implied','no runtime admission');return data
snapshot=json.loads((v/'direct-api.json').read_text())
for c in snapshot['npc']:
 x=read(reader,'npc','combat-seeds',c['key']);check(x['readerResult']==c['direct'],'exact NPC producer output '+str(c['physicalLine']))
 wrapped=q.execute(inputs,'npc',dict(key=c['key'],view='combat-seeds'),reader)
 check(wrapped['readerResult']==c['direct'] and wrapped['entity']['namespace']=='source-npc-template','exact wrapper output and template namespace')
 cases.append(dict(kind='npc',physicalLine=c['physicalLine'],view='combat-seeds',resultSha256=digest(x)))
for c in snapshot['item']:
 key=[c['key'][k] for k in ('genre','detail','particular')]
 x=read(reader,'item','native-initial-writes',key);result=x['readerResult']
 for field in ['exactParsedDeclarationWrites','exactRepresentableStoredKey','exactStoredDeclarationWrites','canonicalCandidates']:
  check(result[field]==c[field],'exact item producer output/order '+c['label']+'/'+field)
 check(result['selectedWinner'] is None and result['laterFamilyHelperPreservation']=='Unknown' and result['nativeDuplicateOutcome']=='Unknown' and not result['runtimeEnabled'],'unknown native selection/preservation, disabled')
 check(result['coverage']['canonicalInitialWriteRows']==30132 and result['coverage']['nativeOnlyInitialWriteRows']==84 and result['coverage']['unsupportedKeyRows']==127,'separate corpus coverage')
 opts=dict(zip(('genre','detail','particular'),map(str,key)),view='native-initial-writes')
 check(q.execute(inputs,'item',opts,reader)['readerResult']==result,'item wrapper exact pass-through')
 cases.append(dict(kind='item',label=c['label'],key=c['key'],parsedRows=len(c['exactParsedDeclarationWrites']),storedRows=len(c['exactStoredDeclarationWrites']),resultSha256=digest(x)))
missing='npcs:'+'0'*64+':48:'+'0'*64
check(read(reader,'npc','combat-seeds',missing)['status']=='NotFoundInPinnedScope','unknown NPC scoped missing')
for bad in (snapshot['npc'][0]['rawTemplateName'],snapshot['ambiguousPlacement']['originKey']):
 check(q.execute(inputs,'npc',dict(key=bad,view='combat-seeds'),reader)['status']=='InvalidQuery','display-name/placement not a template identity')
a=snapshot['ambiguousPlacement']
check(q.execute(inputs,'npc-placement',dict(map_id=str(a['sourceGsMapId']),origin=a['originKey'],view='combat-seeds'),reader)['status']=='InvalidQuery','template view not placement view')
for key in ([2147483647]*3,[256,0,0]):
 x=read(reader,'item','native-initial-writes',key)
 check(x['status']=='NotFoundInPinnedScope' and x['readerResult']['exactRepresentableStoredKey'] is None and x['readerResult']['exactStoredDeclarationWrites']==[],'no implicit stored-key narrowing or global missing claim')
check(read(reader,'item','native-initial-writes',[-1,0,0],2)['status']=='InvalidQuery','negative raw tuple rejected')
# Compare prior published reader on the identical newly built Host: only view additions may change.
key=[snapshot['item'][4]['key'][k] for k in ('genre','detail','particular')]
for view in ('raw','restrictions','native-keys'):
 check(read(reader,'item',view,key)==read(baseline,'item',view,key),'prior item exact JSON parity '+view)
for view in ('raw','native-seeds'):
 check(read(reader,'npc',view,snapshot['npc'][1]['key'])==read(baseline,'npc',view,snapshot['npc'][1]['key']),'prior NPC exact JSON parity '+view)
for task_id,view in ((924,'finish-plan'),(102,'prize-targets')):
 check(read(reader,'task',view,task_id)==read(baseline,'task',view,task_id),'prior task exact JSON parity '+view)
check(q.PINS==old.PINS and q.PINS['tools/source-map-relations/query_configuration.py']=='544e30825c82faf04ed001db76c4c67ad21ceefde234486f225dcdc9c41cca3e','all source pins preserved including map22')
opts=dict(namespace='client-map',key=q.UNITY+':22')
x=q.execute(inputs,'map',opts);check(x==old.execute(inputs,'map',opts),'prior map22 exact JSON parity')
check(x['status']=='SourceDataAvailable' and not x['gameplayExecuted'] and not x['grantsRuntimeAdmission'],'map22 stays source-only')
check(q.VIEWS['item']==old.VIEWS['item']+['native-initial-writes'] and q.VIEWS['npc']==old.VIEWS['npc']+['combat-seeds'],'two additive views only')
for kind in old.VIEWS:
 if kind not in ('item','npc'):check(q.VIEWS[kind]==old.VIEWS[kind],'other views unchanged '+kind)
report=dict(status='PASS',checks=checks,cases=cases,baseCommit='e4b9ac4f3fa76e173887eaa8a9dd788e360fd011',mapReaderPin=q.PINS['tools/source-map-relations/query_configuration.py'],originalGsOrLuaExecuted=False,hostStarted=False,broadTestsReplayed=False,gameplayExecuted=False,currentActorObserved=False,finalPriceWeightClaimed=False)
(v/'query-checks.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n');print(json.dumps(dict(status='PASS',checks=checks,npcCases=len(snapshot['npc']),itemCases=len(snapshot['item']))))

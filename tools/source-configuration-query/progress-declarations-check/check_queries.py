"""Selected source-only query/ownership/failure/parity checks; no full Host build.
Usage: PACKET_ROOT SOURCE_ROOT INPUT_ROOT"""
from pathlib import Path
import json,hashlib,subprocess,sys,importlib.util,tempfile,shutil,gzip,base64
r,source,inputs=map(lambda p:Path(p).absolute(),sys.argv[1:]);resource=source/'server-business/Online/StarterStory/Resources'
reader=r/'reader/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll';baseline=r/'baseline-reader/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll'
snapshot=json.loads((r/'verification/inventory.json').read_text());checks=0;cases=[]
def check(v,m):
 global checks
 checks+=1
 if not v:raise AssertionError(m)
def load(path,name):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
q=load(r/'overlay/tools/source-configuration-query/query.py','current');old=load(r/'base/tools/source-configuration-query/query.py','old')
def read(dll,id,view='progress-declarations',resources=resource,exitcode=0):
 p=subprocess.run(['dotnet',str(dll),'task',view,str(id),str(resources)],capture_output=True)
 check(p.returncode==exitcode,'reader exit '+p.stderr.decode());v=json.loads(p.stdout);check(v['runtimeAcceptance']=='not-evaluated-not-implied','no runtime authority');return v
sha=lambda x:hashlib.sha256(json.dumps(x,ensure_ascii=False,sort_keys=True,separators=(',',':')).encode()).hexdigest()
def without_adapter_identity(x):
 x=json.loads(json.dumps(x));x['provenance'].pop('hostReaderPath',None);x['provenance'].pop('hostReaderSha256',None);return x
for c in snapshot['cases']:
 x=read(reader,c['id']);v=x['readerResult'];check(v['tasks']==c['directTasks'],'exact original index output '+str(c['id']))
 check(v['catalogCounts']==dict(triggerDeclarations=512,killerDeclarations=470,killDefinitions=800,typeZeroTriggers=482,uniqueDefinitionLinks=464,ambiguousDefinitionLinks=18,unsupportedTypeTokens=30),'full original counts')
 check(not v['runtimeEnabled'] and not v['transactionAuthority'] and not v['currentProgressAvailable'],'no live progress state')
 wrapped=q.execute(inputs,'task',dict(id=str(c['id']),view='progress-declarations',resource_root=resource),reader)
 check(wrapped['readerResult']==v,'unified wrapper exact forwarding')
 refs=[r for t in v['tasks'] for e in t['expressions'] for r in e['references']]
 check(all(r['selectedKillDefinition'] is None for r in refs),'no candidate winner selected')
 cases.append(dict(id=c['id'],resultSha256=sha(x)))
check(read(reader,2147483647)['status']=='NotFoundInPinnedScope','unknown main scoped missing')
check(q.execute(inputs,'task',dict(id='0',view='progress-declarations'),reader)['status']=='InvalidQuery','invalid task ID rejected')
# Valid NEW override changes the existing EffectiveTables cache, but this view
# must retain byte-identical ORIGINAL output. No runtime or task state is used.
with tempfile.TemporaryDirectory(prefix='task-progress-original-only-') as tmp:
 resources=Path(tmp)/'resources';shutil.copytree(resource,resources)
 (resources/'task-content-overrides.json').write_text(json.dumps(snapshot['overrideFixture'],ensure_ascii=False))
 for c in snapshot['cases']:
  x=read(reader,c['id'],resources=resources)
  check(x['readerResult']==read(reader,c['id'])['readerResult'],'NEW override cannot replace original declarations '+str(c['id']))
 (resources/'task-content-overrides.json').unlink()
 path=resources/'source-kill-trigger.v1.json';doc=json.loads(path.read_text());data=bytearray(base64.b64decode(doc['sourceBase64']));data[0]^=1;doc['sourceBase64']=base64.b64encode(data).decode();path.write_text(json.dumps(doc))
 check(read(reader,snapshot['cases'][0]['id'],resources=resources,exitcode=2)['status']=='ConfigurationIntegrityRejected','kill source tamper fails closed')
for id,view in [(48,'scalar-prizes'),(102,'prize-targets'),(924,'finish-plan'),(snapshot['cases'][0]['id'],'references')]:
 check(read(reader,id,view)==read(baseline,id,view),'prior task view exact JSON parity '+view)
itemopts=dict(genre='1',detail='0',particular='32',view='usable-initial-writes')
check(without_adapter_identity(q.execute(inputs,'item',itemopts,reader))==without_adapter_identity(old.execute(inputs,'item',itemopts,baseline)),'prior usable view exact JSON parity')
check(q.PINS==old.PINS and q.VIEWS['task']==old.VIEWS['task']+['progress-declarations'],'all pins preserved and only additive task view')
for kind in old.VIEWS:
 if kind!='task':check(q.VIEWS[kind]==old.VIEWS[kind],'other view lists unchanged '+kind)
with gzip.open(source/'tools/source-configuration-query/native-seeds-check/direct-api.v1.json.gz','rb') as f:npc=json.load(f)
key=next(c['key'] for c in npc['cases'] if c['physicalLine']==13)
opts=dict(key=key,view='motion-seeds');check(without_adapter_identity(q.execute(inputs,'npc',opts,reader))==without_adapter_identity(old.execute(inputs,'npc',opts,baseline)),'prior NPC motion exact JSON parity')
opts=dict(namespace='client-map',key=q.UNITY+':7');check(q.execute(inputs,'map',opts)==old.execute(inputs,'map',opts),'prior map7 exact JSON parity')
host=json.loads((r/'host-reference.json').read_text());sha_file=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
for folder in ('reader','baseline-reader','check'):
 check(sha_file(r/folder/'bin/Release/net8.0/Jianxia2.BusinessHost.dll')==host['sha256'],'same captured real Host assembly '+folder)
report=dict(status='PASS',checks=checks,cases=cases,hostReference=host,originalTablesOverrideIsolation=True,sourcePinsUnchanged=True,newProductionCode=False,fullHostBuilt=False,originalExecuted=False,gameplayExecuted=False,liveProgressEvaluated=False)
(r/'verification/query-checks.json').write_text(json.dumps(report,indent=2)+'\n');print(json.dumps(dict(status='PASS',checks=checks,cases=len(cases))))

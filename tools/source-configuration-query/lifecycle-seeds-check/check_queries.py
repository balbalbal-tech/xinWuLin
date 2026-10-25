"""Focused lifecycle forwarding/default identity checks and old-view parity.
Usage: check_queries.py PACKET_ROOT. No actor state, scheduling, gameplay or broad tests.
"""
from pathlib import Path
import importlib.util,json,hashlib,subprocess,sys
r=Path(sys.argv[1]).absolute();src=r/'src';inputs=r/'query-input-root';v=r/'verification';resource=Path(json.loads((r/'host-reference.json').read_text())['sourceRoot'])/'server-business/Online/StarterStory/Resources'
reader=src/'tools/source-configuration-query/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll';baseline=r/'baseline-reader/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll'
def module(path,name):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
q=module(src/'tools/source-configuration-query/query.py','lifecycle_current');old=module(r/'base/tools/source-configuration-query/query.py','lifecycle_base');checks=0;cases=[]
def check(ok,label):
 global checks
 checks+=1
 if not ok:raise AssertionError(label)
def digest(x):return hashlib.sha256(json.dumps(x,ensure_ascii=False,sort_keys=True,separators=(',',':')).encode()).hexdigest()
def read(dll,kind,view,key,expected_exit=0):
 args=[kind,view,*map(str,key if isinstance(key,list)else[key]),str(resource if kind=='task'else inputs/'config')]
 p=subprocess.run(['dotnet',str(dll),*args],capture_output=True,timeout=90);check(p.returncode==expected_exit,'adapter exit '+view+':'+p.stderr.decode());data=json.loads(p.stdout);check(data['runtimeAcceptance']=='not-evaluated-not-implied','no admission');return data
snapshot=json.loads((v/'direct-api.json').read_text())
for c in snapshot['selected']:
 x=read(reader,'npc','lifecycle-seeds',c['key']);check(x['readerResult']==c['result'],'direct Host API equality '+str(c['line']))
 wrapped=q.execute(inputs,'npc',dict(key=c['key'],view='lifecycle-seeds'),reader);check(wrapped['readerResult']==c['result'],'wrapper exact forwarding')
 check(wrapped['entity']['namespace']=='source-npc-template'and wrapped['entity']['rawKeys']['sourceRowId']==c['key'],'exact template identity')
 check(wrapped['status']=='SourceDataAvailable'and not wrapped['grantsRuntimeAdmission']and not wrapped['gameplayExecuted'],'source-only result')
 f=wrapped['readerResult'];check(f['respawnDuration']['emptyCellDefault']==0 and f['hpRegenerationSetting']['emptyCellDefault']==1,'distinct field defaults remain')
 if c['line']in(4870,4871):check(f['hpRegenerationSetting']['getterInteger']==(58 if c['line']==4870 else 90),'no Boolean normalization')
 cases.append(dict(physicalLine=c['line'],view='lifecycle-seeds',readerResultSha256=digest(c['result'])))
missing='npcs:'+'0'*64+':48:'+'0'*64;x=read(reader,'npc','lifecycle-seeds',missing);check(x['status']=='NotFoundInPinnedScope'and x['readerResult']is None,'missing key never manufactures blank/default seed')
p=snapshot['placement']
for bad in ['木人桩',p['originKey']]:check(q.execute(inputs,'npc',dict(key=bad,view='lifecycle-seeds'),reader)['status']=='InvalidQuery','name/placement not a template key')
check(q.execute(inputs,'npc-placement',dict(map_id=str(p['mapId']),origin=p['originKey'],view='lifecycle-seeds'),reader)['status']=='InvalidQuery','no template view on placement identity')
parity=[]
for view in ['raw','behavior','skill-references','signed-slots','native-seeds','combat-seeds','motion-seeds']:
 key=snapshot['selected'][1]['key'];check(read(reader,'npc',view,key)==read(baseline,'npc',view,key),'old NPC envelope parity '+view);parity.append('npc/'+view)
for view in ['raw','script']:
 key=[p['mapId'],p['originKey']];check(read(reader,'npc-placement',view,key)==read(baseline,'npc-placement',view,key),'placement parity '+view);parity.append('npc-placement/'+view)
check('progress-declarations'in old.VIEWS['task'],'fresh base includes task progress publication')
check(read(reader,'task','progress-declarations',920)==read(baseline,'task','progress-declarations',920),'newly published task progress envelope parity');parity.append('task/progress-declarations/920')
check(q.PINS==old.PINS,'all pins retained');check(q.PINS['tools/source-map-relations/query_configuration.py']=='b1d9aba3350c2574dfd7a0f2c63d1a8215b7ce1de7295ac8039645236ef5876c','map4 PIN preserved')
for mid in[4,7]:
 opts=dict(namespace='client-map',key=q.UNITY+':'+str(mid));a=q.execute(inputs,'map',opts);check(a==old.execute(inputs,'map',opts),'map exact envelope parity '+str(mid));check(a['status']=='SourceDataAvailable'and not a['gameplayExecuted']and not a['grantsRuntimeAdmission'],'map source-only result '+str(mid));parity.append('map/client-map/'+str(mid))
check(q.VIEWS['npc']==old.VIEWS['npc']+['lifecycle-seeds'],'one additive NPC view')
for kind in old.VIEWS:
 if kind!='npc':check(q.VIEWS[kind]==old.VIEWS[kind],'other catalog unchanged '+kind)
host=json.loads((r/'host-reference.json').read_text())
for folder in[src/'tools/source-configuration-query',src/'tools/source-configuration-query/lifecycle-seeds-check',r/'baseline-reader']:
 check(hashlib.sha256((folder/'bin/Release/net8.0/Jianxia2.BusinessHost.dll').read_bytes()).hexdigest()==host['sha256'],'same captured actual Host in each binary output')
report=dict(status='PASS',checks=checks,cases=cases,oldExactJsonParity=parity,mapReaderPin=q.PINS['tools/source-map-relations/query_configuration.py'],allOtherReaderPinsUnchanged=True,taskProgressViewPreserved=True,integratedHostProducer=True,newFullHostBuiltByThisLane=False,largeSourceTreeCopied=False,originalExecuted=False,hostStarted=False,gameplayExecuted=False,currentActorObserved=False,schedulerInvoked=False)
(v/'query-checks.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n');print(json.dumps(dict(status='PASS',checks=checks,selected=len(cases),oldParity=len(parity))))

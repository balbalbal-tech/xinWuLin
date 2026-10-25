"""Selected exact script descriptor forwarding and old-view parity; no runtime actions.
Usage: check_queries.py PACKET_ROOT.
"""
from pathlib import Path
import importlib.util,json,hashlib,subprocess,sys
r=Path(sys.argv[1]).absolute();src=r/'src';inputs=r/'query-input-root';v=r/'verification';resource=Path(json.loads((r/'host-reference.json').read_text())['sourceRoot'])/'server-business/Online/StarterStory/Resources'
reader=src/'tools/source-configuration-query/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll';baseline=r/'baseline-reader/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll'
def module(path,name):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
q=module(src/'tools/source-configuration-query/query.py','script_current');old=module(r/'base/tools/source-configuration-query/query.py','script_base');checks=0;cases=[]
def check(ok,label):
 global checks
 checks+=1
 if not ok:raise AssertionError(label)
def digest(x):return hashlib.sha256(json.dumps(x,ensure_ascii=False,sort_keys=True,separators=(',',':')).encode()).hexdigest()
def read(dll,kind,view,key,expected_exit=0):
 args=[kind,view,*map(str,key if isinstance(key,list)else[key])]
 if kind!='item':args.append(str(resource if kind=='task'else inputs/'config'))
 p=subprocess.run(['dotnet',str(dll),*args],capture_output=True,timeout=90);check(p.returncode==expected_exit,'adapter exit '+view+':'+p.stderr.decode());data=json.loads(p.stdout);check(data['runtimeAcceptance']=='not-evaluated-not-implied','no admission');return data
snapshot=json.loads((v/'direct-api.json').read_text())
for c in snapshot['selected']:
 x=read(reader,'npc','script-initial-hash',c['key']);check(x['readerResult']==c['result'],'direct Host API equality '+str(c['line']))
 wrapped=q.execute(inputs,'npc',dict(key=c['key'],view='script-initial-hash'),reader);check(wrapped['readerResult']==c['result'],'wrapper exact forwarding')
 check(wrapped['entity']['namespace']=='source-npc-template'and wrapped['entity']['rawKeys']['sourceRowId']==c['key'],'exact template identity')
 check(wrapped['status']=='SourceDataAvailable'and not wrapped['grantsRuntimeAdmission']and not wrapped['gameplayExecuted'],'source-only result')
 f=wrapped['readerResult'];call=f['onCreateCall'];check(call['actualActorArgumentBits']is None and call['gateReadPc']!=call['argumentRereadPc'],'unknown actor argument and separate actual reads')
 if c['line']==2:check(not f['passesNamePreludeOnly']and f['initialTemplateBitsIfNamePreludePasses']is None,'descriptive row retained but excluded by name gate')
 if c['line']==48:check(f['scriptField']['emptyDefaultFallback']and f['scriptField']['initialTemplateBitsIfProducerReached']==0 and not call['hashGatePassesIfSeedUnchanged'],'empty direct zero')
 if c['line']in(4277,4396):check(f['scriptField']['hashCallIfProducerReached']and call['hashGatePassesIfSeedUnchanged'],'both AI32 and AI2 declarations survive')
 cases.append(dict(physicalLine=c['line'],view='script-initial-hash',readerResultSha256=digest(c['result'])))
missing='npcs:'+'0'*64+':48:'+'0'*64;x=read(reader,'npc','script-initial-hash',missing);check(x['status']=='NotFoundInPinnedScope'and x['readerResult']is None,'missing key never manufactures blank hash')
p=snapshot['placement']
for bad in ['蝶衣',p['originKey']]:check(q.execute(inputs,'npc',dict(key=bad,view='script-initial-hash'),reader)['status']=='InvalidQuery','name/placement not a template key')
check(q.execute(inputs,'npc-placement',dict(map_id=str(p['mapId']),origin=p['originKey'],view='script-initial-hash'),reader)['status']=='InvalidQuery','no template view on placement identity')
parity=[]
for view in ['raw','behavior','skill-references','signed-slots','native-seeds','combat-seeds','motion-seeds','lifecycle-seeds']:
 key=snapshot['selected'][1]['key'];check(read(reader,'npc',view,key)==read(baseline,'npc',view,key),'old NPC envelope parity '+view);parity.append('npc/'+view)
for view in ['raw','script']:
 key=[p['mapId'],p['originKey']];check(read(reader,'npc-placement',view,key)==read(baseline,'npc-placement',view,key),'placement parity '+view);parity.append('npc-placement/'+view)
check(read(reader,'task','progress-declarations',920)==read(baseline,'task','progress-declarations',920),'task progress envelope parity');parity.append('task/progress-declarations/920')
check(read(reader,'item','genre2-script-initial-writes',[2,1,1])==read(baseline,'item','genre2-script-initial-writes',[2,1,1]),'published item script view and fixed Host selection preserved');parity.append('item/genre2-script-initial-writes/2:1:1')
check(q.PINS==old.PINS,'all reader pins retained');check(q.PINS['tools/source-map-relations/query_configuration.py']=='5ea479bf80e4573033e53c961b43ee8b575af5c916b6ea8ebc59dd7a82442724','map37 PIN preserved')
for mid in[36,37]:
 opts=dict(namespace='client-map',key=q.UNITY+':'+str(mid));a=q.execute(inputs,'map',opts);check(a==old.execute(inputs,'map',opts),'map exact envelope parity '+str(mid));check(a['status']=='SourceDataAvailable'and not a['gameplayExecuted']and not a['grantsRuntimeAdmission'],'map source-only result '+str(mid));parity.append('map/client-map/'+str(mid))
check(q.VIEWS['npc']==old.VIEWS['npc']+['script-initial-hash'],'one additive NPC view')
for kind in old.VIEWS:
 if kind!='npc':check(q.VIEWS[kind]==old.VIEWS[kind],'other catalog unchanged '+kind)
host=json.loads((r/'host-reference.json').read_text())
for folder in[src/'tools/source-configuration-query',src/'tools/source-configuration-query/script-initial-hash-check',r/'baseline-reader']:
 check(hashlib.sha256((folder/'bin/Release/net8.0/Jianxia2.BusinessHost.dll').read_bytes()).hexdigest()==host['sha256'],'same captured actual Host in each output')
proj='tools/source-configuration-query/HostReader.csproj';check((src/proj).read_bytes()==(r/'base'/proj).read_bytes(),'published reader project preserved exactly')
check('<AssemblySearchPaths>{HintPathFromItem};{TargetFrameworkDirectory};{RawFileName}</AssemblySearchPaths>'in(src/proj).read_text(),'explicit published Host resolution fix retained')
report=dict(status='PASS',checks=checks,cases=cases,oldExactJsonParity=parity,mapReaderPin=q.PINS['tools/source-map-relations/query_configuration.py'],allOtherReaderPinsUnchanged=True,publishedHostAssemblySearchPathsPreserved=True,integratedHostProducer=True,newFullHostBuiltByThisLane=False,largeSourceTreeCopied=False,originalExecuted=False,hostStarted=False,gameplayExecuted=False,currentActorObserved=False,scriptLookupOrExecutionInvoked=False)
(v/'query-checks.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n');print(json.dumps(dict(status='PASS',checks=checks,selected=len(cases),oldParity=len(parity))))

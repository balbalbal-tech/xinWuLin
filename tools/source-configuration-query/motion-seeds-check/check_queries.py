"""Selected immutable motion outputs and old NPC/placement/map parity, not a broad suite.
Usage: check_queries.py PACKET_ROOT after actual builds/direct snapshot and latest-base rebase.
"""
from pathlib import Path
import importlib.util,json,hashlib,subprocess,sys
r=Path(sys.argv[1]).absolute();src=r/'src';inputs=r/'query-input-root';v=r/'verification'
reader=src/'tools/source-configuration-query/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll';baseline=r/'baseline-reader/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll'
def module(path,name):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
q=module(src/'tools/source-configuration-query/query.py','motion_current');old=module(r/'base/tools/source-configuration-query/query.py','motion_base');checks=0;cases=[]
def check(ok,label):
 global checks
 checks+=1
 if not ok:raise AssertionError(label)
def digest(x):return hashlib.sha256(json.dumps(x,ensure_ascii=False,sort_keys=True,separators=(',',':')).encode()).hexdigest()
def read(dll,kind,view,key,expected_exit=0):
 args=[kind,view,*map(str,key if isinstance(key,list)else[key]),str(inputs/'config')]
 p=subprocess.run(['dotnet',str(dll),*args],capture_output=True,timeout=90)
 check(p.returncode==expected_exit,'adapter exit '+view+':'+p.stderr.decode());data=json.loads(p.stdout)
 check(data['runtimeAcceptance']=='not-evaluated-not-implied','no admission');return data
snapshot=json.loads((v/'direct-api.json').read_text())
for c in snapshot['selected']:
 x=read(reader,'npc','motion-seeds',c['key']);check(x['readerResult']==c['result'],'direct API equality '+str(c['line']))
 wrapped=q.execute(inputs,'npc',dict(key=c['key'],view='motion-seeds'),reader)
 check(wrapped['readerResult']==c['result'],'wrapper exact forwarding')
 check(wrapped['entity']['namespace']=='source-npc-template' and wrapped['entity']['rawKeys']['sourceRowId']==c['key'],'exact template identity retained')
 check(wrapped['status']=='SourceDataAvailable' and not wrapped['grantsRuntimeAdmission'] and not wrapped['gameplayExecuted'],'source-only envelope')
 check(all(x['value']is None for x in wrapped['readerResult']['kindFiveGlobalBoundaries']),'no kind5 globals fabricated')
 cases.append(dict(physicalLine=c['line'],view='motion-seeds',readerResultSha256=digest(c['result'])))
missing='npcs:'+'0'*64+':48:'+'0'*64
check(read(reader,'npc','motion-seeds',missing)['status']=='NotFoundInPinnedScope','missing exact key remains scoped')
p=snapshot['placement']
for bad in ['木人桩',p['originKey']]:
 check(q.execute(inputs,'npc',dict(key=bad,view='motion-seeds'),reader)['status']=='InvalidQuery','name/placement cannot replace template key')
check(q.execute(inputs,'npc-placement',dict(map_id=str(p['mapId']),origin=p['originKey'],view='motion-seeds'),reader)['status']=='InvalidQuery','no template view in placement domain')
oldparity=[]
for view in ['raw','behavior','skill-references','signed-slots','native-seeds','combat-seeds']:
 key=snapshot['selected'][2]['key'];new=read(reader,'npc',view,key);prior=read(baseline,'npc',view,key)
 check(new==prior,'old NPC exact envelope parity '+view);oldparity.append('npc/'+view)
for view in ['raw','script']:
 key=[p['mapId'],p['originKey']];check(read(reader,'npc-placement',view,key)==read(baseline,'npc-placement',view,key),'old placement exact parity '+view);oldparity.append('npc-placement/'+view)
check(q.PINS==old.PINS,'all reader pins retained');check(q.PINS['tools/source-map-relations/query_configuration.py']=='d8159ee0b176d14d416fec62da0bc6effa1ebff2987f9d00c9fafdb9d40aa7c0','map7 pin not stale map22')
for mid in [7,22]:
 opts=dict(namespace='client-map',key=q.UNITY+':'+str(mid));a=q.execute(inputs,'map',opts);b=old.execute(inputs,'map',opts)
 check(a==b,'map exact JSON parity '+str(mid));check(a['status']=='SourceDataAvailable' and not a['gameplayExecuted'] and not a['grantsRuntimeAdmission'],'map source-only result '+str(mid));oldparity.append('map/client-map/'+str(mid))
check(q.VIEWS['npc']==old.VIEWS['npc']+['motion-seeds'],'one additive NPC view')
for kind in old.VIEWS:
 if kind!='npc':check(q.VIEWS[kind]==old.VIEWS[kind],'other view catalog unchanged '+kind)
report=dict(status='PASS',checks=checks,selectedCases=cases,oldExactJsonParity=oldparity,mapReaderPin=q.PINS['tools/source-map-relations/query_configuration.py'],allOtherReaderPinsUnchanged=True,sourceProjectionReimplemented=False,originalGsOrLuaExecuted=False,hostStarted=False,broadTestsReplayed=False,gameplayExecuted=False,currentActorObserved=False,kindFiveGlobalValueSupplied=False)
(v/'query-checks.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n');print(json.dumps(dict(status='PASS',checks=checks,selected=len(cases),oldParity=len(oldparity))))

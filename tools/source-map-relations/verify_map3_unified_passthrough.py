#!/usr/bin/env python3
"""Two selected offline map queries only; no other consumer or runtime replay."""
import argparse,importlib.util,json,pathlib,sys,hashlib
p=argparse.ArgumentParser();p.add_argument('--root',type=pathlib.Path,required=True);a=p.parse_args();root=a.root.resolve();sys.path.insert(0,str(root/'tools/source-map-relations'))
import query_configuration as direct
spec=importlib.util.spec_from_file_location('selected_unified_map',root/'tools/source-configuration-query/query.py');unified=importlib.util.module_from_spec(spec);spec.loader.exec_module(unified)
reader='tools/source-map-relations/query_configuration.py';assert unified.PINS[reader]==hashlib.sha256((root/reader).read_bytes()).hexdigest();index=direct.MapConfiguration(root/'config');results=[]
for mid in (3,29):
 key=direct.UNITY+':'+str(mid);expected=index.query('client-map',key);actual=unified.execute(root,'map',{'namespace':'client-map','key':key})
 assert actual['readerResult']==expected
 assert actual['status']=='SourceDataAvailable' and actual['sourceData']['available']
 assert actual['runtimeAcceptance']=='not-evaluated-not-implied' and not actual['grantsRuntimeAdmission'] and not actual['gameplayExecuted']
 e=expected['resourceEvidence']['sourceStaticClosureEvidence'];assert e['declaredRenderingSourceDependenciesByteClosed']==(mid==3)
 if mid==29:assert e['sourceInactiveTilemapBoundaryEvidence']['activityEvidenceScope']=='SerializedInitialStateOnly'
 results.append({'clientMapId':mid,'exactDirectReaderPassThrough':True,'declaredSetByteClosed':e['declaredRenderingSourceDependenciesByteClosed']})
s=index.summary()['sourceStaticClosureSummary'];assert s['sourceDependencyClosedMaps']==11
print(json.dumps({'status':'PASS','selectedMapQueries':results,'mapReaderSha256':unified.PINS[reader],'closedDeclaredSets':11,'runtimeAcceptance':'not-evaluated-not-implied','otherConsumersReplayed':False}))

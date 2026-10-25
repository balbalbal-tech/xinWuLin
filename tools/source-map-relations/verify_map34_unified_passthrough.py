#!/usr/bin/env python3
"""Two selected offline map queries only; no other consumer or runtime replay."""
import argparse,importlib.util,json,pathlib,sys,hashlib
p=argparse.ArgumentParser();p.add_argument('--root',type=pathlib.Path,required=True);a=p.parse_args();root=a.root.resolve();sys.path.insert(0,str(root/'tools/source-map-relations'))
import query_configuration as direct
spec=importlib.util.spec_from_file_location('selected_unified_map',root/'tools/source-configuration-query/query.py');unified=importlib.util.module_from_spec(spec);spec.loader.exec_module(unified)
reader='tools/source-map-relations/query_configuration.py';assert unified.PINS[reader]==hashlib.sha256((root/reader).read_bytes()).hexdigest();index=direct.MapConfiguration(root/'config');results=[]
for mid in (34,1):
 key=direct.UNITY+':'+str(mid);expected=index.query('client-map',key);actual=unified.execute(root,'map',{'namespace':'client-map','key':key})
 assert actual['readerResult']==expected
 assert actual['status']=='SourceDataAvailable' and actual['sourceData']['available']
 assert actual['runtimeAcceptance']=='not-evaluated-not-implied' and not actual['grantsRuntimeAdmission'] and not actual['gameplayExecuted']
 e=expected['resourceEvidence']['sourceStaticClosureEvidence'];assert e['declaredRenderingSourceDependenciesByteClosed'] is (mid==34)
 results.append({'clientMapId':mid,'exactDirectReaderPassThrough':True,'declaredSetByteClosed':e['declaredRenderingSourceDependenciesByteClosed']})
s=index.summary()['sourceStaticClosureSummary'];assert s['sourceDependencyClosedMaps']==13
print(json.dumps({'status':'PASS','selectedMapQueries':results,'mapReaderSha256':unified.PINS[reader],'closedDeclaredSets':13,'runtimeAcceptance':'not-evaluated-not-implied','otherConsumersReplayed':False}))

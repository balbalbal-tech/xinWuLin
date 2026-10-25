#!/usr/bin/env python3
"""Focused exact NPC seed pass-through, namespace and fail-closed checks; no AI policy execution."""
import importlib.util,json,subprocess,sys,tempfile
from pathlib import Path
root,host,direct_path,output=map(lambda x:Path(x).absolute(),sys.argv[1:5]);old=Path(sys.argv[5]).absolute() if len(sys.argv)>5 else None
spec=importlib.util.spec_from_file_location('native_query',root/'tools/source-configuration-query/query.py');q=importlib.util.module_from_spec(spec);spec.loader.exec_module(q)
direct=json.loads(direct_path.read_text());checks=0;results=[]
def check(v,label):
 global checks
 checks+=1
 if not v:raise AssertionError(label)
def reader(kind,view,key,config=None,reader_host=host,map_id=None):
 argv=['dotnet',str(reader_host),kind,view]
 argv += [str(map_id),key] if kind=='npc-placement' else [key]
 done=subprocess.run([*argv,str(config or root/'config')],capture_output=True,check=False)
 check(done.returncode in (0,2),'typed exit');value=json.loads(done.stdout)
 check(value['runtimeAcceptance']=='not-evaluated-not-implied','runtime never implied');return value
for case in direct['cases']:
 value=reader('npc','native-seeds',case['key'])
 check(value['readerResult']==case['direct'],'exact direct API object, no rewritten fields')
 wrapped=q.execute(root,'npc',dict(key=case['key'],view='native-seeds'),host)
 check(wrapped['readerResult']==case['direct'] and wrapped['status']=='SourceDataAvailable','wrapper exact direct equality')
 check(wrapped['entity']['namespace']=='source-npc-template','template namespace')
 check(wrapped['grantsRuntimeAdmission'] is False and wrapped['gameplayExecuted'] is False,'no gameplay/admission')
 results.append(dict(key=case['key'],physicalLine=case['physicalLine'],status=value['status']))
first=direct['cases'][0]['key'];segments=first.split(':')
for label,key in [('wrong-table-sha',':'.join([segments[0],'0'*64,*segments[2:]])),('wrong-row-sha',':'.join([*segments[:3],'0'*64])),('missing-physical-line',':'.join([*segments[:2],'2147483647',segments[3]]))]:
 value=reader('npc','native-seeds',key);check(value['status']=='NotFoundInPinnedScope' and value['readerResult'] is None,label)
for label,key in [('duplicate-name-not-an-identity',direct['duplicateName']),('placement-origin-not-template',direct['ambiguousPlacement']['originKey'])]:
 value=reader('npc','native-seeds',key);check(value['status']=='InvalidQuery' and value['readerResult'] is None,label)
 value=q.execute(root,'npc',dict(key=key,view='native-seeds'),host);check(value['status']=='InvalidQuery',label+' wrapper')
placement=direct['ambiguousPlacement']
check('native-seeds' not in q.VIEWS['npc-placement'],'no placement native-seed view')
value=reader('npc-placement','native-seeds',placement['originKey'],map_id=placement['sourceGsMapId'])
check(value['status']=='InvalidQuery','no ambiguous placement converted to one template')
if old:
 for view in ('raw','behavior','skill-references','signed-slots'):
  check(reader('npc',view,first)==reader('npc',view,first,reader_host=old),'existing NPC JSON exact '+view)
 for view in ('raw','script'):
  before=reader('npc-placement',view,placement['originKey'],reader_host=old,map_id=placement['sourceGsMapId'])
  after=reader('npc-placement',view,placement['originKey'],map_id=placement['sourceGsMapId'])
  check(before==after,'existing ambiguous placement JSON exact '+view)
  if view=='raw':check(after['readerResult']['selectedTemplateKey'] is None and len(after['readerResult']['candidateTemplateKeys'])>1,'all ambiguous placement candidates unchanged')
with tempfile.TemporaryDirectory(prefix='native-seed-query-') as temp:
 absent=Path(temp)/'absent';partial=Path(temp)/'partial';(partial/'source-monster-authoring').mkdir(parents=True)
 check(reader('npc','native-seeds',first,absent)['status']=='BundleUnavailable','whole bundle absent')
 v=reader('npc','native-seeds',first,partial);check(v['status']=='ConfigurationIntegrityRejected' and v['sourceAvailable'] is None,'partial bundle not absence/default')
 (partial/'source-monster-authoring/manifest.json').write_text('{}')
 v=reader('npc','native-seeds',first,partial);check(v['status']=='ConfigurationIntegrityRejected' and v['sourceAvailable'] is None,'tampered manifest does not fallback')
check(q.VIEWS['task'][-1]=='prize-targets','preceding task view preserved')
report=dict(status='PASS',checks=checks,cases=results,directApiChecks=direct['checks'],existingNpcAndAmbiguousPlacementJsonParity=old is not None,
            runtimeEnabled=False,gameplayExecuted=False,aiPolicyEvaluated=False,mutationExecuted=False,
            scope='selected exact template results, missing/ambiguous identity fences and backward-compatible NPC/placement JSON only')
output.write_text(json.dumps(report,indent=2)+'\n');print(json.dumps(dict(status='PASS',checks=checks,cases=len(results))))

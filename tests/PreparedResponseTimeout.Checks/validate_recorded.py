#!/usr/bin/env python3
"""Read recorded evidence and exact source bindings. Never launches or writes."""
from pathlib import Path
import argparse,hashlib,json,copy
T=Path(__file__).resolve().parent
h=lambda b:hashlib.sha256(b).hexdigest()
get=lambda n:json.loads((T/n).read_text())
def check(repo=None,record=None):
 r=get('RECORDED.json')if record is None else record
 b=get('SOURCE-BINDINGS.json')
 assert r['status']=='CONTROLLED_AND_KNOWN_API_PASS'
 assert r['production_changes']==1 and r['threshold_ms']==30000 and r['protocol_preparation_ms']==300
 assert r['controlled']['before_gap']==4 and r['controlled']['candidate']==17
 assert r['controlled']['pins']==387 and r['controlled']['seconds']==2.706
 assert r['api']['pins']==2234 and r['api']['seconds']==37.106 and r['api']['Client_cs']==1535
 assert r['api']['generated_count']==2480 and r['api']['diagnostics']==dict(info=12,warnings=0,errors=0)
 assert r['product_default_enabled']is False and r['fixture_disabled_is_explicit_setting']is True
 assert r['native']is False and r['full_resource_completeness']is False and r['real_Fail_cleanup']is False
 for name,sha in r['documents'].items():assert h((T/name).read_bytes())==sha,name
 for row in b['compile_files']:
  p=T/row['file'];raw=p.read_bytes();assert len(raw)==row['bytes']and h(raw)==row['sha256'],row['file']
 before=(T/'fixture/BeforePrepared.cs').read_bytes()
 candidate=(T/'../../client/Business/New_ConfiguredWorldMain.PreparedStrike.cs').read_bytes()
 assert before.count(b['old_line'].encode())==1
 assert before.replace(b['old_line'].encode(),b['new_line'].encode())==candidate
 assert len(b['compile_sources']['before'])==len(b['compile_sources']['candidate'])==7
 for kind,stages,whole in [('controlled',4,120),('api',1,90)]:
  receipt=get(kind+'/RECEIPT.json');plan=get(kind+'/PLAN.json');calls=get(kind+'/CALLS.json')
  raw=r[kind]['raw_files']
  assert receipt['status']=='PASSED'and receipt['protected_inputs_unchanged']is True
  assert receipt['plan_sha256']==raw['PLAN.json']and receipt['runner_sha256']=='25177f4a3c9f38583732d2acb28dd7eec0fb6772e6dfe6c4220624e9ce59dad8'
  assert len(receipt['commands'])==len(plan['commands'])==stages and plan['whole_timeout_seconds']==whole
  assert receipt['seconds']==r[kind]['seconds']
  assert receipt['outputs']==r[kind]['outputs']
  assert calls['raw_sha256']==raw['ACTUAL-TOOL-CALLS.json']
  assert calls['projection']=='path-token projection; execution-policy fields omitted; NOT byte-identical raw calls'
  cs=calls['calls'];assert cs[0]['result']['session_id']==cs[-1]['arguments']['session_id']
  assert cs[-1]['result']['exit_code']==0
  term=json.loads(cs[-1]['result']['output'])
  assert term['status']=='PASSED'and term['sha256']==raw['MANAGED-RECEIPT.json']and term['seconds']==receipt['seconds']
  for stage,cmd in zip(receipt['commands'],plan['commands']):
   assert stage['name']==cmd['name']and stage['argv']==cmd['argv']and stage['exit_code']==0
   assert stage['termination_reason']is None and stage['process_group_closed']is True
   assert 0<=stage['seconds']<=cmd['timeout_seconds']
   for stream in ['stdout','stderr']:
    f='logs/'+kind+'/'+stage['name']+'.'+stream+'.log';data=(T/f).read_bytes()
    if kind=='controlled':assert len(data)==stage[stream+'_bytes']and h(data)==stage[stream+'_sha256']
    else:
     x=r['api']['projected_logs'][f]
     assert len(data)==x['bytes']and h(data)==x['sha256']
     assert stage[stream+'_sha256']==x['raw_sha256']and stage[stream+'_bytes']==x['raw_bytes']
 if True:
  p=get('controlled/PLAN.json');pins=get('controlled/INPUTS.json');rec=get('controlled/RECEIPT.json')
  assert len(pins)==len({x['path']for x in pins})==387
  assert [x['timeout_seconds']for x in p['commands']]==[30,15,30,15]
  assert p['environment']['DOTNET_GCHeapHardLimit']=='10000000'
  for variant,count in [('before',4),('candidate',17)]:
   for ext in ['stdout','stderr']:assert(T/'logs/controlled'/(variant+'_compile.'+ext+'.log')).read_bytes()==b''
   assert(T/'logs/controlled'/(variant+'_checks.stderr.log')).read_bytes()==b''
   expected=['PASS '+x for x in b[variant+'_labels']]+['RESULT '+('before_gap=4 native=false'if variant=='before'else'candidate=17 native=false production_delta_lines=1')]
   assert(T/'logs/controlled'/(variant+'_checks.stdout.log')).read_text().splitlines()==expected
   ix=0 if variant=='before'else 2
   assert rec['commands'][ix+1]['executed_input_sha256']==r['controlled']['outputs'][ix]['sha256']
 api=get('api/SUMMARY.json')
 assert api['source_graph']['known_files']==1841 and api['source_graph']['Client_cs']==1535 and api['source_graph']['Shared_cs']==302
 assert api['source_graph']['fixed_ref']=='4a58e6a3d03f4e07eba09ee023925611363aeff3'
 assert api['source_graph']['candidate_delta']==['client/Business/New_ConfiguredWorldMain.PreparedStrike.cs']
 assert api['scope']['raw_PDB_binding_proof']is False and api['scope']['output_DLL_executed']is False
 p=get('api/PLAN.json');assert p['environment']['DOTNET_GCHeapHardLimit']=='80000000'
 assert p['commands'][0]['timeout_seconds']==60
 text=(T/'logs/api/client_compile_only.stdout.log').read_text()
 assert len(text.splitlines())==12 and all(': info CS9258:'in x for x in text.splitlines())
 assert(T/'logs/api/client_compile_only.stderr.log').read_bytes()==b''
 bridges=get('api/GENERATED-BRIDGES.json')
 for name,args in [('TickPreparedStrike',0),('RetirePreparedStrike',0),('HandlePreparedStrikeShortcut',1)]:
  x=bridges['bridges'][name]
  assert h(x['declaration'].encode())==x['declaration_sha256']and h(x['dispatch'].encode())==x['dispatch_sha256']
  assert 'StringName @'+name+' = "'+name+'";'in x['declaration']
  assert 'if (method == MethodName.@'+name+' && args.Count == '+str(args)+') {'in x['dispatch']
  assert '@'+name+'('in x['dispatch']
 if repo is not None:
  for row in b['production_bindings']:
   data=(repo/row['path']).read_bytes();assert len(data)==row['bytes']and h(data)==row['sha256'],row['path']
  main=(repo/'client/Business/New_ConfiguredWorldMain.cs').read_text()
  x=b['process'];assert main.count(x['start'])==main.count(x['end'])==1
  a=main.index(x['start']);part=main[a:main.index(x['end'],a)]
  assert h(part.encode())==x['sha256']
  clock=(repo/'client/Business/New_ConfiguredWorldMain.FieldAi.cs').read_text()
  assert [x for x in clock.splitlines(True)if 'private double FieldAiNow=>'in x]==[b['clock_line']]
  assert(T/'fixture/MainMethods.cs').read_text()==b['prefix']+part+b['clock_line']+b['suffix']
  opts=(repo/'client/Business/New_ConfiguredWorldLaunchOptions.cs').read_text()
  assert 'public bool PreparedStrikeEnabled { get; init; }'in opts
  assert 'bool preparedStrike=values.TryGetValue("--configured-world-prepared-strike",out var preparedMode);'in opts
  assert 'if(preparedStrike&&(preparedMode!=NewConfiguredPreparedStrikeProtocol.Mode||!lobby||!manual||!all31||fieldAi||playerHealth))'in opts
  assert 'public const int PreparationMilliseconds=300;'in(repo/'shared/New_ConfiguredPreparedStrikeProtocol.cs').read_text()
 return dict(recorded='PASS',fixed_source='PASS'if repo else'UNCHECKED',before_expected_gap=4,candidate=17,known_API_compile_only=True,production_changes=1,native=False,real_Fail_cleanup=False,portable_execution='NOT_RUN')
if __name__=='__main__':
 a=argparse.ArgumentParser();a.add_argument('--repo',type=Path);a.add_argument('--models',action='store_true');x=a.parse_args()
 result=check(x.repo)
 if x.models:
  original=get('RECORDED.json')
  for path,value in [(('threshold_ms',),30),(('protocol_preparation_ms',),30000),(('controlled','candidate'),16),(('api','generated_count'),2479),(('native',),True),(('product_default_enabled',),True)]:
   r=copy.deepcopy(original);target=r
   for k in path[:-1]:target=target[k]
   target[path[-1]]=value
   try:check(x.repo,r)
   except AssertionError:pass
   else:raise AssertionError('bad record accepted '+str(path))
  result['models']='1 positive + 6 negative, not C# execution'
 print(json.dumps(result,sort_keys=True))

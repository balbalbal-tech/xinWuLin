#!/usr/bin/env python3
"""Read recorded evidence and optional fixed-revision source. Never launches or writes."""
from pathlib import Path
import argparse,hashlib,json
T=Path(__file__).resolve().parent
def h(b):return hashlib.sha256(b).hexdigest()
def get(name):return json.loads((T/name).read_text())
def extract(s,x):
 assert s.count(x['start'])==s.count(x['end'])==1
 a=s.index(x['start']);return s[a:s.index(x['end'],a)]
def check(repo=None,record=None):
 r=get('RECORDED.json')if record is None else record
 b=get('SOURCE-BINDINGS.json');receipt=get('RECEIPT-RECORDED.json')
 plan=get('PLAN-RECORDED.json');pins=get('INPUTS-RECORDED.json');calls=get('CALLS-RECORDED.json')
 assert r['status']=='RECORDED_CONTROLLED_PASS'and r['groups']==6 and r['production_changes']==0
 assert r['source_ref']=='2c2812df9bf76f7223501eedb24ed5546d9828be'
 assert r['publication_base']=='db8584b2fc6b8f5dca9004b35c61d86536125c71'
 assert r['input_pins']==381 and r['seconds']==1.418 and r['compiler_diagnostics']==dict(warning=0,error=0,info=0)
 for name,sha in r['documents'].items():assert h((T/name).read_bytes())==sha,name
 assert len(b['compile_sources'])==6
 for x in b['compile_sources']:
  raw=(T/x['file']).read_bytes();assert h(raw)==x['sha256']and len(raw)==x['bytes'],x['file']
 assert r['raw_files']['PLAN.json']=='75f476d94b5227cc703243f5d38440f2b8961001fc52d934227dfee1e71eda5d'
 assert r['raw_files']['MANAGED-RECEIPT.json']=='37b21e67cb9bd5108854d653e698309c6515f54e6474e54628ad83760e9d9e89'
 assert receipt['plan_sha256']==r['raw_files']['PLAN.json']and receipt['runner_sha256']=='25177f4a3c9f38583732d2acb28dd7eec0fb6772e6dfe6c4220624e9ce59dad8'
 assert receipt['status']=='PASSED'and receipt['protected_inputs_unchanged']is True and receipt['seconds']==r['seconds']
 assert len(pins)==381 and len({x['path']for x in pins})==381
 assert plan['inputs_manifest']=='INPUTS-RECORDED.json'and plan['whole_timeout_seconds']==90
 assert [x['timeout_seconds']for x in plan['commands']]==[30,15]
 assert plan['environment']['DOTNET_GCHeapHardLimit']=='10000000'
 assert len(receipt['commands'])==2
 for a,e in zip(receipt['commands'],plan['commands']):
  assert a['argv']==e['argv']and a['name']==e['name']and a['exit_code']==0
  assert a['termination_reason']is None and a['process_group_closed']is True and a['seconds']<=e['timeout_seconds']
  for stream in ['stdout','stderr']:
   raw=(T/'logs'/(a['name']+'.'+stream+'.log')).read_bytes()
   assert h(raw)==a[stream+'_sha256']and len(raw)==a[stream+'_bytes']
 assert (T/'logs/compile.stdout.log').read_bytes()==(T/'logs/compile.stderr.log').read_bytes()==(T/'logs/checks.stderr.log').read_bytes()==b''
 expected=['PASS '+kind+'_processing_tick_'+str(ms)for ms in [29999,30000]for kind in ['complete','partial','rejected']]
 expected+=['RESULT groups=6 production_changes=0 network_arrival_time=false native=false']
 assert (T/'logs/checks.stdout.log').read_text().splitlines()==expected
 assert receipt['outputs']==r['outputs']and len(r['outputs'])==2
 assert r['outputs'][0]['sha256']=='3ab4e106f9f3d4f0bd256cf0815b1608b13619e5e0b558f02b13c6c0ccd463a3'
 assert r['outputs'][1]['sha256']=='0d19968e50c2e514699e801100159da1f7247d3d768082edef1530d8391b59d3'
 assert receipt['commands'][1]['executed_input_sha256']==r['outputs'][0]['sha256']
 assert calls['projection']=='path-token projection; execution-policy fields omitted; NOT byte-identical raw calls'
 assert calls['raw_sha256']==r['raw_files']['ACTUAL-TOOL-CALLS.json']and len(calls['calls'])==2
 a,z=calls['calls']
 assert a['arguments']['cmd']=='python -B @RUNNER@ @WINDOW@/PLAN.json '+r['raw_files']['PLAN.json']
 assert a['arguments']['workdir']=='@WINDOW@'
 assert a['result']['session_id']==z['arguments']['session_id']==44409
 assert z['result']['exit_code']==0
 terminal=json.loads(z['result']['output'])
 assert terminal['status']=='PASSED'and terminal['seconds']==1.418 and terminal['sha256']==r['raw_files']['MANAGED-RECEIPT.json']
 if repo is not None:
  for x in b['production_sources']:
   raw=(repo/x['path']).read_bytes()
   assert h(raw)==x['sha256']and len(raw)==x['bytes'],x['path']
  slices=[extract((repo/x['source']).read_text(),x)for x in b['methods']]
  for part,x in zip(slices,b['methods']):assert h(part.encode())==x['sha256']
  assert (T/'fixture/MainMethods.cs').read_text()==b['slice_prefix']+''.join(slices)+b['slice_suffix']
  for file,source in [('All31State.cs','client/Business/All31/NewAll31CombatClientState.cs'),('Dispatcher.cs','client/Networking/ConnectionReceiveDispatcher.cs')]:
   assert (T/'fixture'/file).read_bytes()==(repo/source).read_bytes()
 return dict(recorded='PASS',fixed_source='PASS'if repo else'UNCHECKED',groups=6,production_changes=0,processing_ticks_only=True,real_disconnect_cleanup=False,native=False)
if __name__=='__main__':
 a=argparse.ArgumentParser();a.add_argument('--repo',type=Path);a.add_argument('--models',action='store_true');args=a.parse_args()
 result=check(args.repo)
 if args.models:
  import copy
  original=get('RECORDED.json')
  mutations=[('groups',5),('production_changes',1),('seconds',30),('input_pins',380),('compiler_diagnostics',dict(warning=1,error=0,info=0))]
  for key,value in mutations:
   changed=copy.deepcopy(original);changed[key]=value
   try:check(args.repo,changed)
   except AssertionError:pass
   else:raise AssertionError('record consumer accepted '+key)
  result['record_models']='1 positive + 5 negative; not C# re-execution'
 print(json.dumps(result,sort_keys=True))

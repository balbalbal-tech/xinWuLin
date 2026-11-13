"""Read-only exact source and recorded evidence checks. No C# execution."""
from pathlib import Path
import json,hashlib,argparse,copy,re
T=Path(__file__).resolve().parent
get=lambda n:json.loads((T/n).read_text())
h=lambda b:hashlib.sha256(b).hexdigest()
def gate(before,candidate,helper,patch):
 assert before.count(patch['old'])==1
 assert candidate==before.replace(patch['old'],patch['replacement'])
 assert 'if(RejectObservedPreparedDeadline())return;' in candidate
 a=candidate.index(' private void AcceptObservedPreparedStrike(');part=candidate[a:candidate.index(' private void RetireObservedPreparedStrike()',a)]
 assert part.index('if(RejectObservedPreparedDeadline())return;')<part.index('if(!OrdinaryPlayerLifeAllowsAction')<part.index('bool wasOpened=')<part.index('var state=observedPreparedClient.Accept(')<part.index('if(!observedPreparedClient.Busy)observedPreparedWaiting=false;')<part.index('if(state is null)')
 assert 'observed_prepared_client_unknown_locked' in helper and 'if(reply.RequestId!=0&&reply.RequestId!=pendingRequest)return null;' in helper
 assert 'owner=current;Enabled=true;Code="Opening";return Request(NewObservedPreparedStrikeOperation.Open,null,null);' in helper
 assert 'if(!reply.Accepted&&reply.Code=="Rejected:server_disabled"&&reply.Scope is null){Enabled=false;Code=reply.Code;return null;}' in helper
 assert 'Opened=true;Code="Opened";return null;' in helper
 assert 'if(terminal)return null; // Never import a duplicate terminal result into the ordinary reservation twice.' in helper
 assert 'nowMilliseconds-sentMilliseconds>=ResponseTimeoutMilliseconds' in helper
def record_gate(r,receipt,plan,kind):
 assert r['status']=='CONTROLLED_AND_KNOWN_API_PASS'
 assert (r['controlled']['before_gap'],r['controlled']['candidate'],r['controlled']['pins'])==(3,13,382)
 assert r['api']['pins']==4103 and r['api']['known_files']==1843 and r['api']['Client_cs']==1537
 assert r['api']['diagnostics']==dict(info=12,warnings=0,errors=0)
 assert not r['native'] and not r['real_All31'] and not r['full_resource_completeness']
 assert r['portable']['status']=='PREPARED_NOT_RUN' and r['portable']['pins']==367 and r['portable']['actual_preparation']['API_recompile'] is False
 assert r['dependency_history']['whole_status']=='FAILED' and r['dependency_history']['stage_exit_codes']==[0,0,0,-6]
 assert receipt['status']=='PASSED' and receipt['protected_inputs_unchanged'] is True
 assert receipt['plan_sha256']==r[kind]['raw_files']['PLAN.json']
 assert receipt['runner_sha256']==r['runner_sha256']
 assert receipt['seconds']==r[kind]['seconds'] and 0<receipt['seconds']<=plan['whole_timeout_seconds']
 assert len(receipt['commands'])==len(plan['commands'])==(4 if kind=='controlled' else 1)
 assert receipt['outputs']==r[kind]['outputs']
 for c,p in zip(receipt['commands'],plan['commands']):
  assert c['argv']==p['argv'] and c['name']==p['name']
  assert c['exit_code']==0 and c['termination_reason'] is None and c['process_group_closed'] is True
  assert 0<=c['seconds']<=p['timeout_seconds']
def check(repo=None,models=False):
 r=get('RECORDED.json');b=get('SOURCE-BINDINGS.json');patch=get('PATCH.json')
 for name,x in r['documents'].items():
  raw=(T/name).read_bytes();assert (len(raw),h(raw))==(x['bytes'],x['sha256']),name
 assert set(r['documents'])=={p.relative_to(T).as_posix() for p in T.rglob('*') if p.is_file()}-{'RECORDED.json'}
 for x in b['compile_files']:
  raw=(T/x['file']).read_bytes();assert (len(raw),h(raw))==(x['bytes'],x['sha256'])
 pins={x['path']:x for x in get('controlled/INPUTS.json')}
 assert len(pins)==382
 for x in b['compile_files']:
  assert (x['bytes'],x['sha256'])==(pins[x['historical_path']]['bytes'],pins[x['historical_path']]['sha256'])
 before=(T/'fixture/BeforeObserved.cs').read_text();candidate=(T/'../../client/Business/New_ConfiguredWorldMain.ObservedPreparedStrike.cs').read_text()
 helper=(T/'fixture/ObservedState.cs').read_text()
 gate(before,candidate,helper,patch)
 assert (T/'fixture/Facade.cs').read_text().count(b['recoverable_method'])==1
 for x in b['official_reads'][:2]:
  raw=(T/('fixture/BeforeObserved.cs' if x['path']==patch['path'] else 'fixture/ObservedState.cs')).read_bytes()
  assert (len(raw),h(raw),hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest())==(x['bytes'],x['sha256'],x['git_blob'])
 if repo is not None:
  assert (repo/patch['path']).read_text()==candidate
  assert (repo/'client/Business/NewObservedPreparedStrikeClientState.cs').read_text()==helper
 assert r['runner_sha256']==h((T/'minimal_managed_v3.py').read_bytes())=='25177f4a3c9f38583732d2acb28dd7eec0fb6772e6dfe6c4220624e9ce59dad8'
 for kind in ['controlled','api']:
  receipt=get(kind+'/RECEIPT.json');plan=get(kind+'/PLAN.json');calls=get(kind+'/CALLS.json')
  record_gate(r,receipt,plan,kind)
  assert calls['raw_sha256']==r[kind]['raw_files']['ACTUAL-TOOL-CALLS.json']
  assert calls['projection']=='path-token projection; execution-policy fields omitted; NOT byte-identical raw calls'
  cs=calls['calls'];assert cs['exec']['result']['session_id']==cs['polls'][-1]['arguments']['session_id']
  assert cs['polls'][-1]['result']['exit_code']==0
  term=json.loads(cs['polls'][-1]['result']['output'])
  assert term['status']=='PASSED' and term['sha256']==r[kind]['raw_files']['MANAGED-RECEIPT.json'] and term['seconds']==receipt['seconds']
  assert cs['exec']['arguments']['cmd'].endswith(r[kind]['raw_files']['PLAN.json'])
  for stage in receipt['commands']:
   for stream in ['stdout','stderr']:
    name=stage['name']+'.'+stream+'.log';meta=r[kind]['logs'][name];raw=(T/'logs'/kind/name).read_bytes()
    assert (len(raw),h(raw))==(meta['bytes'],meta['sha256'])
    assert (stage[stream+'_bytes'],stage[stream+'_sha256'])==(meta['raw_bytes'],meta['raw_sha256'])
 cp=get('controlled/PLAN.json');cr=get('controlled/RECEIPT.json')
 assert [x['timeout_seconds']for x in cp['commands']]==[30,15,30,15] and cp['whole_timeout_seconds']==120
 assert cp['environment']['DOTNET_GCHeapHardLimit']=='10000000'
 for variant,count in [('before',3),('candidate',13)]:
  for stream in ['stdout','stderr']:assert (T/'logs/controlled'/(variant+'_compile.'+stream+'.log')).read_bytes()==b''
  assert (T/'logs/controlled'/(variant+'_checks.stderr.log')).read_bytes()==b''
  tail='RESULT before_gap=3 native=false' if variant=='before' else 'RESULT candidate=13 native=false production_files=1'
  assert (T/'logs/controlled'/(variant+'_checks.stdout.log')).read_text().splitlines()==['PASS '+s for s in b[variant+'_labels']]+[tail]
  ix=0 if variant=='before' else 2
  assert cr['commands'][ix+1]['executed_input_sha256']==cr['outputs'][ix]['sha256']
 ap=get('api/PLAN.json');summary=get('api/SUMMARY.json');gb=get('api/GENERATED-BRIDGES.json')
 assert ap['whole_timeout_seconds']==90 and ap['commands'][0]['timeout_seconds']==60 and ap['environment']['DOTNET_GCHeapHardLimit']=='80000000'
 assert summary['generated_count']==2480 and summary['references']==167 and summary['wrapper_sources']==1
 assert summary['scope']==dict(raw_PDB_binding=False,output_executed=False,native=False,full_resources=False)
 assert (T/'logs/api/client_compile_only.stderr.log').read_bytes()==b''
 lines=(T/'logs/api/client_compile_only.stdout.log').read_text().splitlines()
 assert len(lines)==12 and all(': info CS9258:' in s for s in lines)
 for name,args in [('TickObservedPreparedStrike',0),('RetireObservedPreparedStrike',0),('HandleObservedPreparedStrikeShortcut',1)]:
  x=gb['bridges'][name]
  assert h(x['declaration'].encode())==x['declaration_sha256'] and h(x['dispatch'].encode())==x['dispatch_sha256']
  assert 'StringName @'+name+' = "'+name+'";' in x['declaration']
  assert 'if (method == MethodName.@'+name+' && args.Count == '+str(args)+') {' in x['dispatch']
  assert '@'+name+'(' in x['dispatch']
 assert 'ConvertTo<global::Godot.InputEvent>(args[0])' in gb['bridges']['HandleObservedPreparedStrikeShortcut']['dispatch']
 rel=get('PUBLICATION-RELATION.json');head=rel['source_ref']
 for step in rel['chain']:
  assert step['parent']==head
  assert not {patch['path'],'client/Business/NewObservedPreparedStrikeClientState.cs'} & set(step['changed_paths'])
  head=step['commit']
 assert head==rel['compared_ref']=='5246461b7d861ad968caa92a8900a1adea98e744'
 assert rel['API_fixed_ref']==rel['compared_ref'] and rel['new_head_full_graph_tested'] is False
 neg=0
 if models:
  for changed,hs in [(before,helper),(candidate.replace('bool wasOpened=observedPreparedClient.Opened,wasEnabled=observedPreparedClient.Enabled;','bool wasOpened=true,wasEnabled=false;'),helper),(candidate.replace('if(RejectObservedPreparedDeadline())return;',''),helper),(candidate.replace('if(!observedPreparedClient.Busy)observedPreparedWaiting=false;','observedPreparedWaiting=false;'),helper),(candidate,helper.replace('Enabled=true;Code="Opening"','Enabled=false;Code="Opening"')),(candidate,helper.replace('if(reply.RequestId!=0&&reply.RequestId!=pendingRequest)return null;',''))]:
   try:gate(before,changed,hs,patch)
   except (AssertionError,ValueError):neg+=1
   else:raise AssertionError('bad source accepted')
  for key in ['status','closed','old_oom','count','native']:
   rr,rc,pp=copy.deepcopy((r,get('controlled/RECEIPT.json'),cp))
   if key=='status':rc['status']='FAILED'
   elif key=='closed':rc['commands'][0]['process_group_closed']=False
   elif key=='old_oom':rr['dependency_history']['whole_status']='PASSED'
   elif key=='count':rr['controlled']['candidate']=7
   else:rr['native']=True
   try:record_gate(rr,rc,pp,'controlled')
   except AssertionError:neg+=1
   else:raise AssertionError('bad recorded evidence accepted '+key)
 return dict(status='RECORDED_AND_EXACT_SOURCE_VERIFIED',before_gap=3,candidate=13,controlled_pins=382,api_pins=4103,known_API_only=True,live_repo_checked=repo is not None,negative_models=neg,portable_execution='NOT_RUN',native=False)
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--repo',type=Path);p.add_argument('--models',action='store_true');a=p.parse_args()
 print(json.dumps(check(a.repo,a.models),sort_keys=True))

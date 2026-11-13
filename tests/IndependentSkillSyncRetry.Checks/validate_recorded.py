"""Read-only recorded evidence and exact source consumer. Never starts C# or network."""
from pathlib import Path
import json,hashlib,argparse,copy,re
T=Path(__file__).resolve().parent
get=lambda n:json.loads((T/n).read_text())
h=lambda b:hashlib.sha256(b).hexdigest()
def patch_gate(before,after,p):
 x=before
 for r in p['replacements']:
  assert x.count(r['before'])==1
  x=x.replace(r['before'],r['after'])
 assert x==after
def record_gate(r,receipt,plan,kind):
 assert r['status']=='CONTROLLED_AND_KNOWN_API_PASS'
 assert (r['controlled']['before_gap'],r['controlled']['candidate'],r['controlled']['pins'])==(2,14,392)
 assert r['controlled']['diagnostics']==dict(before=dict(warning=5,error=0,info=0),candidate=dict(warning=5,error=0,info=0))
 assert r['api']['pins']==4125 and r['api']['known_files']==1843 and r['api']['Client_cs']==1537
 assert r['api']['diagnostics']==dict(info=12,warnings=0,errors=0)
 assert not r['native']and not r['full_resource_completeness']and not r['raw_PDB_binding']
 assert r['portable']['execution']=='NOT_RUN'
 assert r['dependency_history']['whole_status']=='FAILED'and r['dependency_history']['stage_exit_codes']==[0,0,0,-6]
 assert receipt['status']=='PASSED'and receipt['protected_inputs_unchanged']is True
 assert receipt['plan_sha256']==r[kind]['raw_files']['PLAN.json']and receipt['runner_sha256']==r['runner_sha256']
 assert receipt['seconds']==r[kind]['seconds']and 0<receipt['seconds']<=plan['whole_timeout_seconds']
 assert len(receipt['commands'])==len(plan['commands'])==(4 if kind=='controlled'else 1)
 assert receipt['outputs']==r[kind]['outputs']
 for c,p in zip(receipt['commands'],plan['commands']):
  assert c['name']==p['name']and c['argv']==p['argv']
  assert c['exit_code']==0 and c['termination_reason']is None and c['process_group_closed']is True
  assert 0<=c['seconds']<=p['timeout_seconds']
def check(repo=None,models=False):
 r=get('RECORDED.json');b=get('SOURCE-BINDINGS.json');p=get('PATCH.json');e=get('EXPECTED.json')
 for name,m in r['documents'].items():
  raw=(T/name).read_bytes();assert (len(raw),h(raw))==(m['bytes'],m['sha256']),name
 assert set(r['documents'])=={x.relative_to(T).as_posix()for x in T.rglob('*')if x.is_file()}-{'RECORDED.json'}
 before=(T/'fixture/Before.cs').read_text();after=(T/'fixture/Candidate.cs').read_text()
 patch_gate(before,after,p)
 assert h(before.encode())==p['before_sha256']and h(after.encode())==p['candidate_sha256']
 pins={x['path']:x for x in get('controlled/INPUTS.json')};assert len(pins)==392
 for x in b['compile_files']:
  assert (x['bytes'],x['sha256'])==(pins[x['historical_path']]['bytes'],pins[x['historical_path']]['sha256'])
  if 'file'in x:
   raw=(T/x['file']).read_bytes();assert (len(raw),h(raw))==(x['bytes'],x['sha256'])
  if repo is not None and 'repo_path'in x:
   raw=(repo/x['repo_path']).read_bytes();assert (len(raw),h(raw))==(x['bytes'],x['sha256'])
 if repo is not None:assert (repo/p['path']).read_text()==after
 for x in b['assembled_members']:assert (T/'fixture/SourceMembers.cs').read_text().count(x['text'])==1
 assert h((T/'minimal_managed_v3.py').read_bytes())==r['runner_sha256']=='25177f4a3c9f38583732d2acb28dd7eec0fb6772e6dfe6c4220624e9ce59dad8'
 for kind in ['controlled','api']:
  receipt=get(kind+'/RECEIPT.json');plan=get(kind+'/PLAN.json');calls=get(kind+'/CALLS.json')
  record_gate(r,receipt,plan,kind)
  assert calls['raw_sha256']==r[kind]['raw_files']['ACTUAL-TOOL-CALLS.json']
  assert calls['projection']=='path-token projection; execution-policy fields omitted; NOT byte-identical raw calls'
  cs=calls['calls'];assert cs['exec']['result']['session_id']==cs['polls'][-1]['arguments']['session_id']
  assert cs['polls'][-1]['result']['exit_code']==0
  term=json.loads(cs['polls'][-1]['result']['output'])
  assert term['status']=='PASSED'and term['sha256']==r[kind]['raw_files']['MANAGED-RECEIPT.json']and term['seconds']==receipt['seconds']
  assert cs['exec']['arguments']['cmd'].endswith(r[kind]['raw_files']['PLAN.json'])
  for stage in receipt['commands']:
   for stream in ['stdout','stderr']:
    name=stage['name']+'.'+stream+'.log';m=r[kind]['logs'][name];raw=(T/'logs'/kind/name).read_bytes()
    assert (len(raw),h(raw))==(m['bytes'],m['sha256'])
    assert (stage[stream+'_bytes'],stage[stream+'_sha256'])==(m['raw_bytes'],m['raw_sha256'])
 cp=get('controlled/PLAN.json');cr=get('controlled/RECEIPT.json')
 assert [x['timeout_seconds']for x in cp['commands']]==[30,15,30,15]and cp['whole_timeout_seconds']==120
 assert cp['environment']['DOTNET_GCHeapHardLimit']=='10000000'
 for mode,n in [('before',2),('candidate',14)]:
  text='\n'.join((T/'logs/controlled'/(mode+'_compile.'+s+'.log')).read_text()for s in ['stdout','stderr'])
  counts={k:len(re.findall(r'\b'+k+r'\s+[A-Z]+\d+\b',text,re.I))for k in ['warning','error','info']}
  assert counts==r['controlled']['diagnostics'][mode]
  assert (T/'logs/controlled'/(mode+'_checks.stderr.log')).read_bytes()==b''
  footer='RESULT '+json.dumps(dict(status='PASS',checks=n,mode=mode),separators=(',',':'))
  assert (T/'logs/controlled'/(mode+'_checks.stdout.log')).read_text().splitlines()==['PASS '+x for x in e[mode+'_labels']]+[footer]
  ix=0 if mode=='before'else 2
  assert cr['commands'][ix+1]['executed_input_sha256']==cr['outputs'][ix]['sha256']
 ap=get('api/PLAN.json');summary=get('api/SUMMARY.json');gb=get('api/GENERATED-BRIDGES.json')
 assert ap['whole_timeout_seconds']==90 and ap['commands'][0]['timeout_seconds']==60 and ap['environment']['DOTNET_GCHeapHardLimit']=='80000000'
 assert summary['generated_count']==2480 and summary['references']==167 and summary['wrapper_sources']==1
 assert summary['source_graph']['fixed_ref']=='11a7272396c3af9a31af766ad5b3c8ca80c68a12'
 assert summary['source_graph']['candidate_delta']==[p['path']]
 assert summary['scope']==dict(raw_PDB_binding=False,output_executed=False,native=False,full_resources=False)
 assert (T/'logs/api/client_compile_only.stderr.log').read_bytes()==b''
 lines=(T/'logs/api/client_compile_only.stdout.log').read_text().splitlines()
 assert len(lines)==12 and all(': info CS9258:'in x for x in lines)
 sig={'ResetIndependentSkillSync':[],'RetireCombatTestSkillSync':['bool'],'RequestIndependentSkills':['bool'],'FailIndependentSkills':['string','bool'],'ResyncIndependentSkills':['string'],'ProcessIndependentSkills':[],'RejectIndependentSkills':['string']}
 assert set(gb['bridges'])==set(sig)
 for name,types in sig.items():
  x=gb['bridges'][name]
  for k in ['declaration','dispatch','registration','availability']:assert h(x[k].encode())==x[k+'_sha256']
  assert 'StringName @'+name+' = "'+name+'";'in x['declaration']
  assert 'if (method == MethodName.@'+name+' && args.Count == '+str(len(types))+') {'in x['dispatch']
  arguments=', '.join('global::Godot.NativeInterop.VariantUtils.ConvertTo<'+t+'>(args['+str(i)+'])'for i,t in enumerate(types))
  assert '@'+name+'('+arguments+');'in x['dispatch']
  assert 'methods.Add(new(name: MethodName.@'+name+','in x['registration']
  assert 'if (method == MethodName.@'+name+') {'in x['availability']
 assert gb['nonvariant_no_bridge']==['HandleIndependentSkillPacket','IndependentSkillFailure']
 compat=get('COMPATIBILITY.json')
 assert compat['old_results_modified']is False and compat['old_tests_executed']is False and compat['repository_wide_exhaustiveness']is False
 assert len(compat['fixed_directories'])==2 and sum(len(x['files'])for x in compat['fixed_directories'])==5
 assert r['portable']['execution']=='NOT_RUN'
 if r['portable']['status']=='PREPARED_NOT_RUN':
  assert r['portable']['result']['status']=='PREPARED_NOT_RUN'and r['portable']['result']['original_window']is False
  assert r['portable']['result']['inputs']==370 and r['portable']['result']['original_pins']==392 and r['portable']['result']['API_recompile']is False
 else:assert r['portable']['status']=='NOT_YET_PREPARED'
 neg=0
 if models:
  for x in [before,after.replace('_pending.Count >= 32','_pending.Count > 32'),after.replace('p.Sent >= 5000','p.Sent >= 5001'),after.replace('++_skillSyncTransientRetries <= 3','++_skillSyncTransientRetries <= 4')]:
   try:patch_gate(before,x,p)
   except AssertionError:neg+=1
   else:raise AssertionError('mutant accepted')
  for name in ['status','closed','old_oom','count','native','warning','portable']:
   rr,rc,pp=copy.deepcopy((r,cr,cp))
   if name=='status':rc['status']='FAILED'
   elif name=='closed':rc['commands'][0]['process_group_closed']=False
   elif name=='old_oom':rr['dependency_history']['whole_status']='PASSED'
   elif name=='count':rr['controlled']['candidate']=7
   elif name=='warning':rr['controlled']['diagnostics']['candidate']['warning']=0
   elif name=='portable':rr['portable']['execution']='PASSED'
   else:rr['native']=True
   try:record_gate(rr,rc,pp,'controlled')
   except AssertionError:neg+=1
   else:raise AssertionError('bad record accepted')
 return dict(status='RECORDED_AND_EXACT_ARCHIVE_VERIFIED',before_gap=2,candidate=14,controlled_warnings=[5,5],api_info=12,api_warnings=0,negative_models=neg,live_repo_checked=repo is not None,portable_execution='NOT_RUN',native=False)
if __name__=='__main__':
 a=argparse.ArgumentParser();a.add_argument('--repo',type=Path);a.add_argument('--models',action='store_true');x=a.parse_args()
 print(json.dumps(check(x.repo,x.models),sort_keys=True))

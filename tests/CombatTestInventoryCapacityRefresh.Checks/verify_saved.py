"""Read saved evidence; optional exact-source binding. Never starts a runtime."""
from pathlib import Path
import argparse,copy,hashlib,json,re
ROOT=Path(__file__).resolve().parent
h=lambda b:hashlib.sha256(b).hexdigest()
def read(name):return json.loads((ROOT/name).read_text())
def validate_objects(c,b,a,r,api,server):
 assert c['variants']['before']['groups']==b['groups'] and c['variants']['candidate']['groups']==a['groups']
 for kind,x,count,assertions in [('before',b,1,4),('candidate',a,10,28)]:
  expected=c['variants'][kind]
  assert x['schema']==1 and x['variant']==kind and x['status']=='PASSED' and x['error']is None
  assert x['details']==expected['details'] and x['group_count']==count==len(x['groups'])
  assert x['assertions']==assertions==len(x['details'])==sum(g['Assertions']for g in x['groups'])
  assert x['scope']==c['scope']
 assert r['status']=='PASSED' and r['protected_inputs_unchanged']is True
 assert r['plan_sha256']=='5bf223d78b8d9df104459434bb133714648e931ad7b933878518680883909801'
 assert r['runner_sha256']=='25177f4a3c9f38583732d2acb28dd7eec0fb6772e6dfe6c4220624e9ce59dad8'
 assert [x['name']for x in r['commands']]==['before-csc','before-run','candidate-csc','candidate-run']
 assert r['seconds']==2.562 and len(r['outputs'])==6
 for x,limit in zip(r['commands'],[30,10,30,15]):
  assert x['exit_code']==0 and x['termination_reason']is None and x['process_group_closed']is True and 0<=x['seconds']<=limit
 assert api['receipt']['status']=='PASSED' and api['receipt']['protected_inputs_unchanged']is True
 assert len(api['receipt']['commands'])==1 and api['receipt']['commands'][0]['exit_code']==0
 assert api['receipt']['commands'][0]['process_group_closed']is True and api['receipt']['commands'][0]['termination_reason']is None
 assert api['receipt']['seconds']==43.453 and api['receipt']['commands'][0]['seconds']<=60
 assert api['compile']['fixed_base']=='11a7272396c3af9a31af766ad5b3c8ca80c68a12'
 assert api['compile']['warning_count']==api['compile']['error_count']==0 and api['compile']['generated_count']==2480
 assert len(api['compile']['diagnostics'])==12 and all(x['severity']=='info'for x in api['compile']['diagnostics'])
 assert api['first_consumer']['exit_code']==1 and 'AssertionError: ObserveCombatTestItems' in api['first_consumer']['output']
 assert api['successor']['original_consumer']=='FAILED: ObserveCombatTestItems generated bridge prediction 1'
 assert api['successor']['replacement_prediction']=={'ObserveCombatTestItems':0,'RenderCombatTestItems':1,'SetCombatTestItemsBusy':1}
 assert api['successor']['models']['negative']==12 and api['successor']['SDK_rerun']is False
 raw=api['raw'];assert raw['embedded_documents']==4018 and raw['source_documents']==1538 and raw['generated_documents']==2480
 assert not any(raw[x]for x in ['loaded_memory_identity_or_hash','IL_semantics_proven','CLR_or_native_executed'])
 assert raw['assembly_identity']['mvid']=='1829f2f6-2dfd-49ea-aaf3-2453ee8bc7f9'
 assert len(raw['selected_method_bindings'])==31
 xs=[x for x in raw['selected_method_bindings']if x['repository_path']=='client/UI/GameUi.CombatTestItems.cs']
 assert {x['method']for x in xs}=={'ObserveCombatTestItems','RenderCombatTestItems','SetCombatTestItemsBusy'}
 assert all(x['source_sha256']=='155867431c291fd9c3b43733490d8c0bccad4e1012fae2a21e049b2cbdbbb699'and x['RVA']>0 and x['document_rid']>0 for x in xs)
 assert server['audit']['status']=='STATIC_SERVER_PRODUCER_BOUNDARY_ONLY'and server['audit']['runtime']is False
 assert server['maximum_only_dynamic_server_change_demonstrated']is False
def bind_repo(repo):
 s=read('source-binding.json');p=repo/s['production_path'];b=p.read_bytes()
 assert h(b)==s['candidate']['sha256']and len(b)==s['candidate']['bytes'],'candidate whole source identity'
 old=s['single_insertion'].encode();assert b.count(old)==1
 before=b.replace(old,b'',1);assert h(before)==s['before']['sha256']and len(before)==s['before']['bytes']
 for row in s['whole']:
  b=(repo/row['repository_path']).read_bytes();assert h(b)==row['sha256']and len(b)==row['bytes'],row['repository_path']
 for row in s['fragments']:
  b=(repo/row['repository_path']).read_bytes();assert h(b)==row['whole_sha256']
  assert h(b[row['start']:row['end']])==row['span_sha256']
 for variant,whole in [('before',before),('candidate',p.read_bytes())]:
  q=s['observer_spans'][variant];span=whole[q['start']:q['end']]
  assert h(span)==q['sha256']
  assert (s['observer_wrapper']['prefix'].encode()+span+s['observer_wrapper']['suffix'].encode())==(ROOT/(variant+'-Observe.cs')).read_bytes()
 parts=[(repo/x['repository_path']).read_bytes()[x['start']:x['end']] for x in s['fragments']]
 assert s['shared_prefix'].encode()+b'\n'.join(parts)==(ROOT/'SharedFragments.cs').read_bytes()
 return {'whole_source_files':7,'production_delta':1}
def selftest(args):
 c,b,a,r,api,server=args;cases=[]
 def test(label,index,fn):
  v=copy.deepcopy(args);fn(v[index])
  try:validate_objects(*v)
  except AssertionError:cases.append(label)
  else:raise AssertionError('accepted mutation '+label)
 test('result-status',2,lambda x:x.update(status='FAILED'))
 test('group-omission',2,lambda x:x['groups'].pop())
 test('assertion-count',2,lambda x:x.update(assertions=27))
 test('detail-order',2,lambda x:x['details'].reverse())
 test('before-gap-omission',1,lambda x:x.update(details=[]))
 test('stage-exit',3,lambda x:x['commands'][0].update(exit_code=1))
 test('stage-open',3,lambda x:x['commands'][1].update(process_group_closed=False))
 test('runtime-plan',3,lambda x:x.update(plan_sha256='0'*64))
 test('api-exit',4,lambda x:x['receipt']['commands'][0].update(exit_code=1))
 test('bridge-failure-erased',4,lambda x:x['first_consumer'].update(exit_code=0))
 test('bridge-wrong-one',4,lambda x:x['successor']['replacement_prediction'].update(ObserveCombatTestItems=1))
 test('api-rerun',4,lambda x:x['successor'].update(SDK_rerun=True))
 test('raw-method-omitted',4,lambda x:x['raw']['selected_method_bindings'].pop())
 test('raw-source-changed',4,lambda x:x['raw']['selected_method_bindings'][-1].update(source_sha256='0'*64))
 test('loaded-memory-overclaim',4,lambda x:x['raw'].update(loaded_memory_identity_or_hash=True))
 test('server-reachability-overclaim',5,lambda x:x.update(maximum_only_dynamic_server_change_demonstrated=True))
 return {'negative_models':len(cases),'cases':cases}
def run(repo=None,models=False):
 for row in read('evidence-manifest.json'):
  b=(ROOT/row['path']).read_bytes();assert len(b)==row['bytes']and h(b)==row['sha256'],row['path']
 c=read('contract.json');b=read('evidence/before-result.json');a=read('evidence/candidate-result.json');r=read('evidence/controlled-receipt.projection.json')['value']
 api=read('evidence/api-summary.json');server=read('evidence/server-boundary.json');args=[c,b,a,r,api,server]
 validate_objects(*args)
 for stage in r['commands']:
  for stream in ['stdout','stderr']:
   z=(ROOT/'evidence/logs'/(stage['name']+'.'+stream+'.log')).read_bytes()
   assert h(z)==stage[stream+'_sha256']and len(z)==stage[stream+'_bytes']
 for variant,result in [('before',b),('candidate',a)]:
  expected=''.join('PASS '+x['Label']+'\n'for x in result['groups'])+'RESULT '+variant+' PASSED '+str(result['group_count'])+'\n'
  assert (ROOT/'evidence/logs'/(variant+'-run.stdout.log')).read_text()==expected
  path='@FIXTURE@/window/'+variant+'-result.json'
  row=next(x for x in r['outputs']if x['path']==path)
  data=(ROOT/'evidence'/(variant+'-result.json')).read_bytes()
  assert h(data)==row['sha256']and len(data)==row['bytes']
 for x in api['compile']['logs']:
  z=(ROOT/'evidence'/x['public_file']).read_bytes();assert h(z)==x['public_sha256']and len(z)==x['public_bytes']
 out={'status':'SAVED_CAPACITY_REFRESH_EVIDENCE_ACCEPTED','controlled_before_groups':1,'controlled_candidate_groups':10,'candidate_assertions':28,'api_base':api['compile']['fixed_base'],'sdk_started':False,'native_verified':False,'server_max_only_verified':False}
 if repo:out['source_binding']=bind_repo(repo)
 if models:out['selftest']=selftest(args)
 return out
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--repo',type=Path);p.add_argument('--selftest',action='store_true');a=p.parse_args();print(json.dumps(run(a.repo,a.selftest),ensure_ascii=False,indent=2))

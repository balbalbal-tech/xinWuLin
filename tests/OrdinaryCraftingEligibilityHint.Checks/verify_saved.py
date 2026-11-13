"""Read-only inputs/results consumer. No SDK/subprocess/native/network."""
from pathlib import Path
import copy,hashlib,json,re,sys
R=Path(__file__).resolve().parent;W=R/'window'
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
def pin(x):
 p=Path(x['path']);assert p.is_file()and p.stat().st_size==x['bytes']and sha(p)==x['sha256'],x['path']
def result_check(q,c,mode):
 assert set(q)=={'schema','mode','status','checks','check_count','observations','matrix','baseline_sha256','error','native_executed','network_executed','scope'}
 assert q['schema']==1 and q['mode']==mode and q['error']is None
 assert q['status']==c['statuses'][mode]and q['checks']==c['checks'][mode]and q['check_count']==len(c['checks'][mode])
 assert q['observations']==[dict(Label=x,Assertions=n)for x,n in zip(c['checks'][mode],c['assertions'][mode])]
 assert q['native_executed']is False and q['network_executed']is False and q['scope']==c['result_scope']
 assert [x['Id']for x in q['matrix']]==c['scenario_ids'] and len(q['matrix'])==27
 for x in q['matrix']:
  assert set(x)==set(c['observation_fields'])
  assert x['EventCalls']==0 and x['StartSubscribers']==x['CancelSubscribers']==1 and x['InputEditable']is False
  assert x['CountText']==x['InputText']and x['SliderTooltip']==x['Text']and x['StartTooltip'].startswith(x['Text']+'\nNEW 数量')
  for name in ['StartDisabled','CancelDisabled','AddDisabled','SubtractDisabled']:assert type(x[name])is bool
  assert type(x['Fill'])in(int,float)and 0<=x['Fill']<=1
 if mode=='before':assert q['baseline_sha256']is None
 else:assert isinstance(q['baseline_sha256'],str)and re.fullmatch('[0-9a-f]{64}',q['baseline_sha256'])
def pair_check(before,after,c):
 result_check(before,c,'before');result_check(after,c,'candidate')
 reasons=dict(zip(c['codes'],c['reasons']))
 eligible=c['reason_by_scenario']
 for old,new in zip(before['matrix'],after['matrix']):
  prefix=(reasons[eligible[old['Id']]]+'\n')if old['Id']in eligible else ''
  assert new['Display']==prefix+old['Display']
  split=old['Text'].split('\n',2);assert len(split)==3
  expected='\n'.join(split[:2])+'\n'+prefix+split[2]
  assert new['Text']==expected and new['StartTooltip']==old['StartTooltip'].replace(old['Text'],expected)
  rest=copy.deepcopy(new)
  for key in ['Display','Text','StartTooltip','SliderTooltip']:rest[key]=old[key]
  assert rest==old
 a={x['Id']:x for x in after['matrix']};b={x['Id']:x for x in before['matrix']}
 assert b['craft_inventory_full']['Display']=='条件不足'and b['craft_inventory_full']['StartDisabled']
 assert b['craft_stamina_insufficient']['Display']=='制造完成 · 已放入行囊'and b['craft_stamina_insufficient']['StartDisabled']
 assert '行囊已满'not in b['craft_inventory_full']['Text']and '精力不足'not in b['craft_stamina_insufficient']['Text']
 expected={'busy':'等待服务器确认…','stale':'状态待确认','stale-empty':'正在同步…','pending':'制造中 · 0.0秒',
 'contradictory-canstart':'3秒制造（新增规则）','unknown':'保留通知','empty':'条件不足','absent':'条件不足','unlearned':'尚未学习',
 'queue-active':reasons['craft_inventory_full']+'\nNEW 1/3 · 当前条件不足',
 'queue-stopped':reasons['craft_inventory_full']+'\nNEW 后续停止 · 当前条件不足',
 'queue-completed':reasons['craft_stamina_insufficient']+'\nNEW 已完成3/3',
 'unsupported':reasons['craft_inventory_full']+'\nNEW队列不支持当前规则'}
 for key,value in expected.items():assert a[key]['Display']==value
 assert a['zero-maximum']['Fill']==0 and a['half-stamina']['Fill']==.5
def selftest(c):
 # Shape/gate fault models are not a positive fixture run.
 q=dict(schema=1,mode='candidate',status=c['statuses']['candidate'],checks=c['checks']['candidate'],check_count=12,
  observations=[dict(Label=x,Assertions=n)for x,n in zip(c['checks']['candidate'],c['assertions']['candidate'])],
  matrix=[],baseline_sha256='a'*64,error=None,native_executed=False,network_executed=False,scope=c['result_scope'])
 for name in c['scenario_ids']:
  x={k:''for k in c['observation_fields']};x.update(Id=name,Display='x',Text='x',StartTooltip='x\nNEW 数量1',SliderTooltip='x',
   StartDisabled=False,CancelDisabled=False,AddDisabled=False,SubtractDisabled=False,InputEditable=False,
   Fill=0,EventCalls=0,StartSubscribers=1,CancelSubscribers=1)
  q['matrix'].append(x)
 result_check(q,c,'candidate')
 mutations=[
 ('status',lambda x:x.update(status='PASSED')),('order',lambda x:x['checks'].reverse()),
 ('count',lambda x:x.update(check_count=13)),('assertion',lambda x:x['observations'][0].update(Assertions=0)),
 ('missing-case',lambda x:x['checks'].pop()),('missing-matrix',lambda x:x['matrix'].pop()),
 ('duplicate-matrix',lambda x:x['matrix'].__setitem__(1,x['matrix'][0])),
 ('event',lambda x:x['matrix'][0].update(EventCalls=1)),('subscription',lambda x:x['matrix'][0].update(StartSubscribers=2)),
 ('editable',lambda x:x['matrix'][0].update(InputEditable=True)),('tooltip',lambda x:x['matrix'][0].update(SliderTooltip='wrong')),
 ('numeric-bool',lambda x:x['matrix'][0].update(StartDisabled=0)),('fill',lambda x:x['matrix'][0].update(Fill=2)),
 ('baseline',lambda x:x.update(baseline_sha256=None)),('native',lambda x:x.update(native_executed=True)),
 ('network',lambda x:x.update(network_executed=True)),('scope',lambda x:x.update(scope='native passed')),
 ('error',lambda x:x.update(error='failed')),('unknown-field',lambda x:x.update(extra=True))]
 for name,mutate in mutations:
  bad=copy.deepcopy(q);mutate(bad)
  try:result_check(bad,c,'candidate')
  except AssertionError:pass
  else:raise AssertionError('accepted negative '+name)
 return len(mutations)

def verify(repo=None):
 c=json.loads((R/'CONTRACT.json').read_text());b=json.loads((R/'SOURCE-BINDINGS.json').read_text())
 files=json.loads((R/'FILES.json').read_text())
 for x in files:
  p=R/x['relative'];assert p.stat().st_size==x['bytes']and sha(p)==x['sha256'],x['relative']
 assert sorted(x['relative']for x in files)==sorted(p.relative_to(R).as_posix()for p in R.rglob('*')if p.is_file()and p.name!='FILES.json')
 prior=json.loads((R/'evidence/before.json').read_text());new=json.loads((R/'evidence/candidate.json').read_text())
 pair_check(prior,new,c);assert new['baseline_sha256']==sha(R/'evidence/before.json')
 for mode in ['before','candidate']:
  expected='\n'.join(['PASS '+x for x in c['checks'][mode]]+['RESULT '+c['statuses'][mode]+' '+str(len(c['checks'][mode]))])+'\n'
  assert (R/('evidence/'+mode+'-run.stdout.log')).read_text()==expected
  assert (R/('evidence/'+mode+'-csc.stdout.log')).read_bytes()==b''
  for stage in ['csc','run']:assert (R/('evidence/'+mode+'-'+stage+'.stderr.log')).read_bytes()==b''
 execution=json.loads((R/'evidence/managed.json').read_text())
 assert execution['projection_kind']=='selected_fields_and_public_tokens_not_original_bytes'
 r=execution['receipt'];assert r['status']=='PASSED'and r['protected_inputs_unchanged']is True and 0<=r['seconds']<=100
 assert len(r['commands'])==4 and execution['terminal']['exit_code']==0
 for stage,budget in zip(r['commands'],[30,10,30,15]):
  assert stage['exit_code']==0 and stage['termination_reason']is None and stage['process_group_closed']is True and 0<=stage['seconds']<=budget
  for stream in ['stdout','stderr']:
   p=R/'evidence'/Path(stage[stream]).name
   assert stage[stream+'_bytes']==p.stat().st_size and stage[stream+'_sha256']==sha(p)
 for o in r['outputs']:
  if o['path'].endswith('.json'):
   p=R/'evidence'/Path(o['path']).name;assert o['bytes']==p.stat().st_size and o['sha256']==sha(p)
 api=json.loads((R/'evidence/api80c.json').read_text());raw=api['raw'];compiled=api['compile']
 assert api['fixed_base']==c['fixed_api_base']=='80cbb1f5f4d79bb29203e0c0b8a7c24015ae287d'
 assert api['projection_kind']=='selected_fields_and_public_tokens_not_original_bytes'
 assert api['terminal']['exit_code']==0 and api['receipt']['status']=='PASSED'
 stage=api['receipt']['commands'][0];assert stage['exit_code']==0 and stage['termination_reason']is None and stage['process_group_closed']is True
 assert 0<=api['receipt']['seconds']<=90 and 0<=stage['seconds']<=60 and api['receipt']['protected_inputs_unchanged']is True
 assert compiled==c['api_compile_summary']
 assert raw['source_documents']==1537 and raw['generated_documents']==2480 and raw['embedded_documents']==4017
 assert raw['crafting_and_retained_Life_bindings']==15 and raw['newly_published_source_bindings']==8 and len(raw['selected_method_bindings'])==23
 assert raw['loaded_memory_identity_or_hash']is False and raw['IL_semantics_proven']is False and raw['CLR_or_native_executed']is False
 assert raw['assembly_identity']==c['api_disk_identity']and raw['PE_SHA256']==c['api_artifacts'][0]['sha256']and raw['PDB_SHA256']==c['api_artifacts'][1]['sha256']
 assert [{k:o[k]for k in ['bytes','sha256']}for o in api['receipt']['outputs']]==[{k:o[k]for k in ['bytes','sha256']}for o in c['api_artifacts']]
 selected={x['repository_path']:x for x in b['api_selected_sources']}
 expected_pairs=[(x['type'],x['method'],x['repository_path'])for x in c['api_method_contract']]
 assert [(x['type'],x['method'],x['repository_path'])for x in raw['selected_method_bindings']]==expected_pairs
 for m in raw['selected_method_bindings']:
  assert m['source_sha256']==selected[m['repository_path']]['sha256']and m['RVA']>0 and m['document_rid']>0 and m['method_rid']>0
 diagnostics=(R/'evidence/api-diagnostics.txt').read_text().splitlines()
 assert len(diagnostics)==12 and all(': info CS9258:'in x for x in diagnostics)
 assert api['originals']['diagnostic_stdout_sha256']==stage['stdout_sha256']
 before=(R/'before/GameUi.OrdinaryCrafting.cs').read_bytes();assert hashlib.sha256(before).hexdigest()==b['before']['sha256']
 candidate=before.decode().replace(c['insertion_anchor'],c['only_insertion']+c['insertion_anchor'])
 assert hashlib.sha256(candidate.encode()).hexdigest()==b['candidate']['sha256']
 if repo:
  repo=Path(repo).resolve()
  for x in b['managed_repository_inputs']+b['api_selected_sources']:
   p=repo/x['repository_path'];assert p.stat().st_size==x['bytes']and sha(p)==x['sha256'],x['repository_path']
  assert (repo/'client/UI/GameUi.OrdinaryCrafting.cs').read_text()==candidate
 count=selftest(c)
 # Mutate real paired observations: no rerun of the C# fixture is implied.
 for name,mutate in [
  ('reason',lambda a:a['matrix'][0].update(Display='条件不足')),
  ('button',lambda a:a['matrix'][0].update(StartDisabled=False)),
  ('notice',lambda a:a['matrix'][1].update(Text='lost completed notice')),
  ('queue',lambda a:a['matrix'][16].update(Display='queue lost')),
  ('row-order',lambda a:a['matrix'].reverse())]:
  bad=copy.deepcopy(new);mutate(bad)
  try:pair_check(prior,bad,c)
  except AssertionError:pass
  else:raise AssertionError('negative pair accepted '+name)
 return dict(status='SAVED_CRAFT_HINT_EVIDENCE_CONSISTENT',before_groups=2,candidate_groups=12,candidate_group_assertions=428,matrix_rows=27,
  api_fixed_base=api['fixed_base'],api_embedded_documents=4017,api_method_bindings=23,reader_negative_models=count+5,
  repo_sources_checked=repo is not None,new_SDK_execution=False,native_layout_verified=False)
if __name__=='__main__':
 import argparse
 p=argparse.ArgumentParser();p.add_argument('--repo');a=p.parse_args()
 print(json.dumps(verify(a.repo),indent=2))

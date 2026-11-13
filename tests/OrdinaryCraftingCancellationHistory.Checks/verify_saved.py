
"""Read-only saved-evidence consumer. No subprocess, SDK, native or network."""
from pathlib import Path
import copy,hashlib,importlib.util,json,re,traceback,sys
R=Path(__file__).resolve().parent
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
get=lambda p:json.loads(Path(p).read_text())
def check(p,x):
 assert p.is_file()and p.stat().st_size==x['bytes']and sha(p)==x['sha256'],str(p)
def module(name,p):
 s=importlib.util.spec_from_file_location(name,p);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
sys.path.insert(0,str(R))
import result_reader as original
def corrected_counts(c):
 # Two exact precomputed-count corrections, derived from frozen call structure.
 assert c['assertions']['candidate']==[3,3,3,3,3,12,1,6,8,30,351,56]
 assert sha(L/'Checks.cs')=='edb2e96caf43b898769a5aa70c1085e06b3510a41a53342ea87c5c9fd3be7d0f'
 assert sha(R/'CancellationChecks.cs')=='0aa89cfe8d5c405d4288432167d3aa8e6445e597b2ca89fbd92b746f2332a315'
 helper=(L/'Checks.cs').read_text().split('private static Observation Observe(',1)[1].split('private Observation Snapshot(',1)[0]
 assert helper.count('Check(')==1
 assert 'Check(ui.OrdinaryCraftingOpenRequested?.GetInvocationList().Length==1,"open listener");' in helper
 src=(R/'CancellationChecks.cs').read_text()
 repeated=src.split('Case("repeat_and_terminal_transitions_no_accumulation",',1)[1].split('Case("unchanged_all_controls_and_event_matrix",',1)[0]
 assert repeated.count('Observe(')==3
 assert 'foreach(var s in CancellationScenarios())'in repeated
 assert 'var expected=Observe(s,out var ui);'in repeated
 assert '_ = Observe(first,out var held);'in repeated
 assert 'new Scenario("ready",State())'in repeated and 's.Id=="pending"'in repeated and 's.Id=="completed"'in repeated
 assert 'Check(held.Snapshot(next.Id)==Observe(next,out _),'in repeated
 immutable=src.split('Case("immutable_input_and_no_refund_or_action_claim",',1)[1]
 assert immutable.count('Observe(')==1 and 'foreach(var s in CancellationScenarios())'in immutable
 assert 'string original=JsonSerializer.Serialize(s);_ = Observe(s,out _);'in immutable
 n=len(c['scenario_ids']);assert n==27 and len(set(c['scenario_ids']))==n
 adds=[n+1+3,n]
 result=copy.deepcopy(c);result['assertions']['candidate'][9]+=adds[0];result['assertions']['candidate'][11]+=adds[1]
 assert result['assertions']['candidate']==[3,3,3,3,3,12,1,6,8,61,351,83]
 check=copy.deepcopy(result);check['assertions']['candidate'][9]-=adds[0];check['assertions']['candidate'][11]-=adds[1]
 assert check==c
 return result


def check_api(a,c,b):
 assert a['projection_kind']=='selected_fields_and_public_tokens_not_original_bytes'
 assert a['fixed_base']==c['fixed_api_base']=='f28e203f0664256620ee78a577d3f13ee49a5d49'
 r=a['receipt'];assert r['status']=='PASSED'and r['protected_inputs_unchanged']is True and 0<=r['seconds']<=90
 assert len(r['commands'])==1 and a['terminal']['exit_code']==0
 stage=r['commands'][0];assert stage['exit_code']==0 and stage['termination_reason']is None and stage['process_group_closed']is True and 0<=stage['seconds']<=60
 assert a['compile']==c['api_compile_summary']
 raw=a['raw'];assert raw['source_documents']==1538 and raw['generated_documents']==2480 and raw['embedded_documents']==4018
 assert raw['crafting_and_retained_Life_bindings']==15 and raw['newly_published_source_bindings']==10 and len(raw['selected_method_bindings'])==25
 assert raw['loaded_memory_identity_or_hash']is False and raw['IL_semantics_proven']is False and raw['CLR_or_native_executed']is False
 assert raw['assembly_identity']==c['api_disk_identity']
 assert raw['assembly_identity']['mvid']=='c4821d09-f467-4d8a-92ef-2d3239465c16'
 assert raw['PE_SHA256']==c['api_artifacts'][0]['sha256']and raw['PDB_SHA256']==c['api_artifacts'][1]['sha256']
 assert [{k:o[k]for k in ['bytes','sha256']}for o in r['outputs']]==[{k:o[k]for k in ['bytes','sha256']}for o in c['api_artifacts']]
 assert raw['fixed_base']==a['fixed_base']and raw['production_candidate_files']==1
 selected={x['repository_path']:x for x in b['api_selected_sources']}
 assert [{k:m[k]for k in ['type','method','repository_path']}for m in raw['selected_method_bindings']]==c['api_method_contract']
 for m in raw['selected_method_bindings']:
  assert m['source_sha256']==selected[m['repository_path']]['sha256']and m['RVA']>0 and m['document_rid']>0 and m['method_rid']>0
 assert a['originals']['client_compile_only.stdout.log']==stage['stdout_sha256']and stage['stderr_bytes']==0

def verify(repo=None):
 global L
 repo=Path(repo).resolve()if repo else R.parents[1]
 L=repo/'tests/OrdinaryCraftingEligibilityHint.Checks'
 c=get(R/'CONTRACT.json');b=get(R/'SOURCE-BINDINGS.json')
 files=get(R/'FILES.json')
 for x in files:check(R/x['relative'],x)
 assert sorted(x['relative']for x in files)==sorted(p.relative_to(R).as_posix()for p in R.rglob('*')if p.is_file()and p.name!='FILES.json')
 for x in b['dependencies']:check(repo/x['repository_path'],x)
 old=module('old_eligibility',L/'verify_saved.py');oldb=get(L/'evidence/before.json');oracle=get(L/'evidence/candidate.json')
 old.pair_check(oldb,oracle,get(L/'CONTRACT.json'))
 for mode in ['before','candidate']:check(repo/c['oracles'][mode]['repository_path'],c['oracles'][mode])
 before=get(R/'evidence/before.json');after=get(R/'evidence/candidate.json')
 original.result_check(before,c,'before',oracle)
 try:original.result_check(after,c,'candidate',oracle)
 except AssertionError as e:assert traceback.extract_tb(e.__traceback__)[-1].name=='result_check'
 else:raise AssertionError('uncorrected original counts unexpectedly accepted')
 cc=corrected_counts(c);original.pair_check(before,after,cc,oracle)
 assert after['baseline_sha256']==sha(R/'evidence/before.json')
 correction=get(R/'evidence/reader-correction.json');comparison=get(R/'evidence/reader-comparison.json')
 assert correction['original_reader_terminal']['exit_code']==1 and correction['runtime_repeated']is False
 assert correction['original_failure']['planned_assertion_counts']==c['assertions']['candidate']
 assert correction['original_failure']['actual_assertion_counts']==cc['assertions']['candidate']
 assert correction['successor_consumer']['status']=='MANAGED_CANCELLATION_HISTORY_ACCEPTED'
 assert comparison['only_count_changes']==[
 {'group':c['checks']['candidate'][9],'before':30,'after':61},
 {'group':c['checks']['candidate'][11],'before':56,'after':83}]
 assert comparison['derivation']==dict(Observe_assertions_per_call=1,repeat_observe_calls=[27,1,3],immutable_observe_calls=27)
 assert comparison['original_reader']['file_sha256']==b['original_result_reader']['sha256']
 for mode in ['before','candidate']:
  expected='\n'.join(['PASS '+x for x in c['regression_checks']+c['checks'][mode]]+['RESULT '+c['statuses'][mode]+' '+str(len(c['checks'][mode]))])+'\n'
  assert (R/('evidence/'+mode+'-run.stdout.log')).read_text()==expected
  assert (R/('evidence/'+mode+'-csc.stdout.log')).read_bytes()==b''
  for stage in ['csc','run']:assert (R/('evidence/'+mode+'-'+stage+'.stderr.log')).read_bytes()==b''
 m=get(R/'evidence/managed.json');r=m['receipt']
 assert m['projection_kind']=='selected_fields_and_public_tokens_not_original_bytes'
 assert r['status']=='PASSED'and r['protected_inputs_unchanged']is True and 0<=r['seconds']<=100 and m['terminal']['exit_code']==0
 assert len(r['commands'])==4
 for s,name,limit in zip(r['commands'],['before-csc','before-run','candidate-csc','candidate-run'],[30,10,30,15]):
  assert s['name']==name and s['exit_code']==0 and s['termination_reason']is None and s['process_group_closed']is True and 0<=s['seconds']<=limit
  for stream in ['stdout','stderr']:
   p=R/'evidence'/Path(s[stream]).name
   assert s[stream+'_bytes']==p.stat().st_size and s[stream+'_sha256']==sha(p)
 assert len(r['outputs'])==6
 for out in r['outputs']:
  if out['path'].endswith('.json'):check(R/'evidence'/Path(out['path']).name,out)
 a=get(R/'evidence/api-f28.json');check_api(a,c,b)
 ds=(R/'evidence/api-diagnostics.txt').read_text().splitlines()
 assert len(ds)==12 and all(': info CS9258:'in x for x in ds)
 prior=(R/'before/GameUi.OrdinaryCrafting.cs').read_bytes();check(R/'before/GameUi.OrdinaryCrafting.cs',b['before'])
 candidate=prior.decode().replace(c['insertion_anchor'],c['only_insertion']+c['insertion_anchor'])
 assert hashlib.sha256(candidate.encode()).hexdigest()==b['candidate']['sha256']
 for x in b['managed_repository_inputs']+b['api_selected_sources']:check(repo/x['repository_path'],x)
 assert (repo/b['production_path']).read_text()==candidate
 s=b['versioned_span'];check(repo/s['repository_path'],s);span=(repo/s['repository_path']).read_bytes()[s['start_byte']:s['end_byte']]
 assert hashlib.sha256(span).hexdigest()==s['span_sha256']and(L/'Versioned.cs').read_bytes()==s['prefix'].encode()+span+s['suffix'].encode()
 count=original.selftest(cc,oracle)
 mutations=[
  ('old-repeat-count',lambda x:x['observations'][9].update(Assertions=30)),
  ('old-immutable-count',lambda x:x['observations'][11].update(Assertions=56)),
  ('extra-repeat-assertion',lambda x:x['observations'][9].update(Assertions=62)),
  ('extra-immutable-assertion',lambda x:x['observations'][11].update(Assertions=84)),
  ('other-group-count',lambda x:x['observations'][0].update(Assertions=4)),
  ('historical-text-removed',lambda x:x['matrix'][0].update(Display='已取消制造')),
  ('history-invented-cause',lambda x:x['matrix'][1].update(Display='已取消制造\n因移动已退款')),
  ('current-eligibility-text',lambda x:x['matrix'][17].update(Display='overwritten')),
  ('old-regression-value',lambda x:x['regression']['matrix'][0].update(Display='changed')),
  ('old-regression-count',lambda x:x['regression']['observations'][0].update(Assertions=3)),
  ('request-event',lambda x:x['matrix'][0].update(EventCalls=1)),
  ('queue-field',lambda x:x['matrix'][18].update(CancelCaption='changed')),
  ('input-oracle-hash',lambda x:x.update(oracle_candidate_sha256='0'*64)),
  ('matrix-order',lambda x:x['matrix'].reverse())]
 for name,mutate in mutations:
  bad=copy.deepcopy(after);mutate(bad)
  try:original.pair_check(before,bad,cc,oracle)
  except AssertionError:pass
  else:raise AssertionError('negative accepted '+name)
 api_mutations=[('loaded',lambda x:x['raw'].update(loaded_memory_identity_or_hash=True)),('mvid',lambda x:x['raw']['assembly_identity'].update(mvid='wrong')),
 ('method-hash',lambda x:x['raw']['selected_method_bindings'][0].update(source_sha256='0'*64)),('source-count',lambda x:x['raw'].update(embedded_documents=4017)),
 ('terminal',lambda x:x['terminal'].update(exit_code=1)),('fixed-base',lambda x:x.update(fixed_base='latest'))]
 for name,mutate in api_mutations:
  bad=copy.deepcopy(a);mutate(bad)
  try:check_api(bad,c,b)
  except AssertionError:pass
  else:raise AssertionError('API negative accepted '+name)
 return dict(status='SAVED_CANCELLATION_HISTORY_EVIDENCE_CONSISTENT',before_groups=2,candidate_groups=12,candidate_group_assertions=sum(cc['assertions']['candidate']),
 original_eligibility_groups_per_variant=12,original_eligibility_group_assertions=428,cancellation_rows=27,legacy_rows=27,
 original_reader_rejection_preserved=True,source_derived_count_corrections=2,reader_negative_models=count+len(mutations)+len(api_mutations),
 api_fixed_base=a['fixed_base'],embedded_documents=4018,method_bindings=25,new_SDK_execution=False,native_layout_verified=False)
if __name__=='__main__':
 import argparse
 p=argparse.ArgumentParser();p.add_argument('--repo');a=p.parse_args()
 print(json.dumps(verify(a.repo),indent=2))


"""Read-only saved controlled UI evidence. No subprocess, SDK, native or network."""
from pathlib import Path
import copy,hashlib,json,sys
R=Path(__file__).resolve().parent
get=lambda p:json.loads(p.read_text())
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def check(p,x):assert p.is_file()and p.stat().st_size==x['bytes']and sha(p)==x['sha256'],str(p)
def result_check(q,c):
 assert set(q)=={'schema','status','groups','details','group_count','assertions','error','native_executed','network_executed','production_changed','scope'}
 assert q['schema']==1 and q['status']=='EQUIPMENT_FEEDBACK_UI_CONTRACT_PASSED'and q['error']is None
 assert q['groups']==c['groups']and q['details']==c['assertion_details']and q['group_count']==4 and q['assertions']==19
 assert q['scope']==c['scope']and q['native_executed']is False and q['network_executed']is False and q['production_changed']is False

def selftest(c):
 q=dict(schema=1,status='EQUIPMENT_FEEDBACK_UI_CONTRACT_PASSED',groups=c['groups'],details=c['assertion_details'],group_count=4,assertions=19,error=None,
 native_executed=False,network_executed=False,production_changed=False,scope=c['scope']);result_check(q,c)
 mutations=[('status',lambda x:x.update(status='PASS')),('group-order',lambda x:x['groups'].reverse()),('group-missing',lambda x:x['groups'].pop()),
 ('assertion-count',lambda x:x['groups'][0].update(Assertions=0)),('detail-change',lambda x:x['details'].__setitem__(0,'bad')),
 ('detail-missing',lambda x:x['details'].pop()),('group-count',lambda x:x.update(group_count=3)),('total',lambda x:x.update(assertions=20)),
 ('error',lambda x:x.update(error='failed')),('native',lambda x:x.update(native_executed=True)),('network',lambda x:x.update(network_executed=True)),
 ('production',lambda x:x.update(production_changed=True)),('scope',lambda x:x.update(scope='native verified')),('extra',lambda x:x.update(extra=True))]
 for name,change in mutations:
  bad=copy.deepcopy(q);change(bad)
  try:result_check(bad,c)
  except AssertionError:pass
  else:raise AssertionError('accepted '+name)
 return len(mutations)


def verify(repo=None):
 repo=Path(repo).resolve()if repo else R.parents[1]
 c=get(R/'CONTRACT.json');b=get(R/'SOURCE-BINDINGS.json');files=get(R/'FILES.json')
 for x in files:check(R/x['relative'],x)
 assert sorted(x['relative']for x in files)==sorted(p.relative_to(R).as_posix()for p in R.rglob('*')if p.is_file()and p.name!='FILES.json')
 for x in b['whole_production']:check(repo/x['repository_path'],x)
 field=b['real_field'];check(repo/field['repository_path'],field)
 data=(repo/field['repository_path']).read_bytes()[field['start_byte']:field['end_byte']]
 assert data==b'    private bool _mobileBagInspectionEnabled;\n'and hashlib.sha256(data).hexdigest()==field['span_sha256']
 prior=(R/'before/UiBoundary.cs').read_bytes();current=(R/'UiBoundary.cs').read_bytes()
 assert current.count(data)==1 and current.replace(data,b'',1)==prior
 check(R/'before/UiBoundary.cs',b['before_double']);check(R/'UiBoundary.cs',b['after_double'])
 result=get(R/'evidence/result.json');result_check(result,c)
 actual=get(R/'evidence/managed-v2.json');r=actual['receipt']
 assert actual['projection_kind']=='selected_fields_and_public_tokens_not_original_bytes'and actual['terminal']['exit_code']==0
 assert r['status']=='PASSED'and r['protected_inputs_unchanged']is True and 0<=r['seconds']<=60 and len(r['commands'])==2
 for stage,name,budget in zip(r['commands'],['fixture-csc','fixture-run'],[30,15]):
  assert stage['name']==name and stage['exit_code']==0 and stage['termination_reason']is None and stage['process_group_closed']is True and 0<=stage['seconds']<=budget
  for stream in ['stdout','stderr']:
   p=R/'evidence'/Path(stage[stream]).name
   assert p.stat().st_size==stage[stream+'_bytes']and sha(p)==stage[stream+'_sha256']
  assert stage['stdout_bytes']+stage['stderr_bytes']<=8388608
 assert [Path(x['path']).name for x in r['outputs']]==['Fixture.dll','Fixture.pdb','result.json']
 assert [{k:x[k]for k in ['bytes','sha256']}for x in r['outputs']]==[{k:x[k]for k in ['bytes','sha256']}for x in c['actual_artifacts']]
 check(R/'evidence/result.json',r['outputs'][2])
 expected='\n'.join(['PASS '+x['Label']for x in c['groups']]+['RESULT EQUIPMENT_FEEDBACK_UI_CONTRACT_PASSED 4'])+'\n'
 assert (R/'evidence/fixture-run.stdout.log').read_text()==expected
 for name in ['fixture-csc.stdout.log','fixture-csc.stderr.log','fixture-run.stderr.log']:assert (R/'evidence'/name).read_bytes()==b''
 failure=get(R/'evidence/v1-compile-failure.json');f=failure['receipt'];s=f['commands'][0]
 assert failure['projection_kind']=='selected_fields_and_public_tokens_not_original_bytes'
 assert failure['terminal']['exit_code']==1 and f['status']=='FAILED'and len(f['commands'])==1
 assert s['name']=='fixture-csc'and s['exit_code']==1 and s['termination_reason']is None and s['process_group_closed']is True
 assert failure['verification']['actual_UI_groups']==0 and failure['verification']['managed_started']is False
 assert not any(failure['verification']['outputs'].values())and failure['originals']['receipt_sha256']==failure['verification']['receipt_sha256']
 lines=(R/'evidence/v1-csc-diagnostics.txt').read_text().splitlines()
 assert len(lines)==3 and all("error CS0103: The name '_mobileBagInspectionEnabled'"in x for x in lines)
 assert failure['diagnostics_projection_sha256']==sha(R/'evidence/v1-csc-diagnostics.txt')
 assert failure['originals']['stdout_sha256']==s['stdout_sha256']
 assert c['production_changes']==0 and c['existing_protocol_state_test_assertions']==19 and c['existing_protocol_state_test_executed_for_this_package']is False
 return dict(status='SAVED_EQUIPMENT_FEEDBACK_UI_EVIDENCE_CONSISTENT',controlled_UI_groups=4,controlled_UI_assertions=19,
 original_protocol_state_assertions_not_rerun=19,v1_compile_failure_preserved=True,only_double_field_corrected=True,
 reader_negative_models=selftest(c),production_changes=0,new_SDK_execution=False,native_or_network_verified=False)
if __name__=='__main__':
 import argparse
 p=argparse.ArgumentParser();p.add_argument('--repo');a=p.parse_args();print(json.dumps(verify(a.repo),indent=2))

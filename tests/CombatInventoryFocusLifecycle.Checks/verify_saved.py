"""Saved managed lifecycle evidence and optional exact current-source binding. No execution."""
from pathlib import Path
import argparse,copy,hashlib,json,re
R=Path(__file__).resolve().parent
h=lambda b:hashlib.sha256(b).hexdigest()
def read(name):return json.loads((R/name).read_bytes())
def check(p,x):
 b=p.read_bytes();assert len(b)==x['bytes']and h(b)==x['sha256'],str(p)
def validate(c,q,m):
 assert set(q)=={'schema','status','groups','details','group_count','assertions','error','production_changed','native_executed','request_executed','scope'}
 assert q['schema']==1 and q['status']=='PASSED'and q['error']is None
 assert q['groups']==c['groups']and q['details']==c['details']and q['group_count']==6 and q['assertions']==60
 assert q['scope']==c['scope']and q['production_changed']is False and q['native_executed']is False and q['request_executed']is False
 assert m['projection_kind']=='selected_fields_and_public_tokens_not_original_bytes'
 r=m['receipt'];assert r['status']=='PASSED'and r['protected_inputs_unchanged']is True and r['scope']==c['scope']
 assert r['plan_sha256']=='6257b3eb22fe9522add340febb893d637beb17f15bdaba48acb99a5d1b533c84'
 assert r['runner_sha256']=='25177f4a3c9f38583732d2acb28dd7eec0fb6772e6dfe6c4220624e9ce59dad8'
 assert r['seconds']==1.531 and len(r['commands'])==2
 for stage,expected in zip(r['commands'],m['plan']['commands']):
  assert stage['name']==expected['name']and stage['argv']==expected['argv']and stage['exit_code']==0
  assert stage['termination_reason']is None and stage['process_group_closed']is True and 0<=stage['seconds']<=expected['timeout_seconds']
  assert stage['stdout_bytes']+stage['stderr_bytes']<=8388608
 assert m['plan']['whole_timeout_seconds']==60 and m['plan']['inputs_count']==388 and m['plan']['gc_heap_limit_bytes']==536870912
 assert m['terminal']['exit_code']==0 and m['terminal']['summary']['sha256']==m['originals']['receipt_sha256']
 assert m['terminal']['summary']['status']=='PASSED'and m['terminal']['summary']['seconds']==r['seconds']
 assert m['launch']['state']=='running_session_returned'and m['launch']['original_request_count']==1
 assert m['consumer']['actual_groups']==6 and m['consumer']['actual_assertions']==60 and m['consumer']['reader_negative_models']==16
 assert m['consumer']['native_focus_timing_proven']is False and m['consumer']['SDK_executed_by_reader']is False
 assert m['source_ref']=='11a7272396c3af9a31af766ad5b3c8ca80c68a12'and m['current_main_combined_test']is False
 assert m['originals']['receipt_sha256']=='ee87226da4e8857cb0ad30a60660837d3d693d1a4ba2c6bba1234aef9e71c99a'
 assert m['originals']['calls_sha256']=='e6ae5ee82cb800adb3baf89c7db196d4cdb085f385f8cea20f24b5ed0bb3d576'
 assert [x['path']for x in r['outputs']]==['@FIXTURE@/window/Fixture.dll','@FIXTURE@/window/Fixture.pdb','@FIXTURE@/window/result.json']
 assert r['outputs']==c['actual_artifacts']
 assert r['commands'][1]['executed_input_sha256']==r['outputs'][0]['sha256']
def bind_repo(repo):
 b=read('source-binding.json');source={}
 for x in b['whole_sources']:
  p=repo/x['repository_path'];check(p,x['current']);data=p.read_bytes()
  assert hashlib.sha1(f'blob {len(data)}\0'.encode()+data).hexdigest()==x['current']['git_blob']
  source[x['repository_path']]=data
  if x['repository_path']=='client/UI/GameUi.CombatTestItems.cs':
   insertion=b['excluded_capacity_delta'].encode();assert data.count(insertion)==1
   original=data.replace(insertion,b'',1)
  else:original=data
  assert len(original)==x['actual']['bytes']and h(original)==x['actual']['sha256']
  for row in [z for z in b['spans']if z['repository_path']==x['repository_path']]:
   before=original[row['actual_start']:row['actual_end']]
   now=data[row['current_start']:row['current_end']]
   assert before==now and len(now)==row['bytes']and h(now)==row['sha256']
 helper=b['published_helper'];check(repo/helper['repository_path'],helper)
 for target,wrap in b['compiled_fragments'].items():
  data=wrap['prefix'].encode()+b''.join(source[x['repository_path']][x['current_start']:x['current_end']]for x in b['spans']if x['target']==target)+wrap['suffix'].encode()
  checkrow=next(x for x in b['compile_sources']if x['relative']==target)
  assert len(data)==checkrow['bytes']and h(data)==checkrow['sha256']
  if (R/target).exists():assert data==(R/target).read_bytes()
 return dict(bound_whole_sources=6,unchanged_actual_spans=12,actual_methods_or_properties=8,current_ref=b['current_ref'],current_main_execution=False)
def selftest(c,q,m):
 cases=[]
 tests=[
 ('result_status',0,lambda a:a.update(status='FAILED')),('group_order',0,lambda a:a['groups'].reverse()),
 ('missing_group',0,lambda a:a['groups'].pop()),('group_assertions',0,lambda a:a['groups'][1].update(Assertions=21)),
 ('detail_order',0,lambda a:a['details'].reverse()),('detail_change',0,lambda a:a['details'].__setitem__(0,'other')),
 ('detail_missing',0,lambda a:a['details'].pop()),('detail_extra',0,lambda a:a['details'].append('extra')),
 ('group_count',0,lambda a:a.update(group_count=5)),('total',0,lambda a:a.update(assertions=59)),
 ('error',0,lambda a:a.update(error='failure')),('production',0,lambda a:a.update(production_changed=True)),
 ('native',0,lambda a:a.update(native_executed=True)),('request',0,lambda a:a.update(request_executed=True)),
 ('scope',0,lambda a:a.update(scope='native focus proven')),('extra_field',0,lambda a:a.update(extra=True)),
 ('stage_exit',1,lambda a:a['receipt']['commands'][0].update(exit_code=1)),
 ('stage_group',1,lambda a:a['receipt']['commands'][1].update(process_group_closed=False)),
 ('terminal',1,lambda a:a['terminal'].update(exit_code=1)),
 ('native_claim',1,lambda a:a['consumer'].update(native_focus_timing_proven=True)),
 ('current_main_claim',1,lambda a:a.update(current_main_combined_test=True))]
 for name,index,fn in tests:
  values=copy.deepcopy([q,m]);fn(values[index])
  try:validate(c,*values)
  except AssertionError:cases.append(name)
  else:raise AssertionError('accepted '+name)
 return len(cases)
def run(repo=None,models=False):
 manifest=read('evidence-manifest.json')
 assert sorted(x['path']for x in manifest)==sorted(p.relative_to(R).as_posix()for p in R.rglob('*')if p.is_file()and p.name!='evidence-manifest.json')
 for x in manifest:check(R/x['path'],x)
 c=read('contract.json');q=read('evidence/result.json');m=read('evidence/managed.projection.json');b=read('source-binding.json')
 validate(c,q,m)
 assert b['actual_ref']==m['source_ref']and b['current_ref']=='27fce537914559eeaecc7a1ee4baa3e0659f0e8a'
 assert b['shared_tree_unchanged']=='235132f80807174e96585f35b2185d5d309b1e28'
 assert len(b['spans'])==12 and len(b['whole_sources'])==6 and len(b['compile_sources'])==10
 assert [x['Label']for x in c['groups']]==re.findall(r'Case\("([^"]+)"',(R/'Checks.cs').read_text())
 for x in b['compile_sources']:
  if (R/x['relative']).is_file():check(R/x['relative'],x)
 for stage in m['receipt']['commands']:
  for stream in ['stdout','stderr']:
   path=R/'evidence/logs'/(stage['name']+'.'+stream+'.log')
   assert path.stat().st_size==stage[stream+'_bytes']and h(path.read_bytes())==stage[stream+'_sha256']
 assert (R/'evidence/logs/fixture-run.stdout.log').read_text()=='\n'.join(['PASS '+x['Label']for x in c['groups']]+['RESULT PASSED 6'])+'\n'
 for name in ['fixture-csc.stdout.log','fixture-csc.stderr.log','fixture-run.stderr.log']:assert (R/'evidence/logs'/name).read_bytes()==b''
 check(R/'evidence/result.json',m['receipt']['outputs'][2])
 answer=dict(status='SAVED_CONTROLLED_FOCUS_LIFECYCLE_ACCEPTED',groups=6,assertions=60,production_changes=0,new_SDK_execution=False,native_focus_verified=False,current_main_combined_test=False)
 if repo:answer['source_binding']=bind_repo(Path(repo).resolve())
 if models:answer['negative_models']=selftest(c,q,m)
 return answer
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--repo',type=Path);p.add_argument('--selftest',action='store_true');a=p.parse_args();print(json.dumps(run(a.repo,a.selftest),indent=2))

"""Verify saved evidence and source identities; never execute C# or a subprocess."""
from pathlib import Path
import argparse,copy,hashlib,json,re
R=Path(__file__).resolve().parent
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def check(p,row):assert p.is_file() and p.stat().st_size==row['bytes'] and sha(p)==row['sha256'],str(p)
def validate(q,e,c):
 assert set(q)=={'schema','status','checks','check_count','observations','error','native_executed','network_executed','production_changed','scope'}
 assert q['schema']==1 and q['status']=='READONLY_EQUIPMENT_UI_CONTRACT_PASSED' and q['error'] is None
 assert q['check_count']==12 and q['checks']==c['checks'] and q['scope']==c['scope']
 assert q['native_executed'] is False and q['network_executed'] is False and q['production_changed'] is False
 assert q['observations']==[dict(Label=x,Assertions=n)for x,n in zip(c['checks'],c['assertion_counts'])]
 assert e['status']=='PASSED' and e['protected_inputs_unchanged'] is True and e['scope']==c['scope']
 assert e['seconds']==1.843 and e['seconds']<=60
 assert [x['name']for x in e['commands']]==['fixture-csc','fixture-run']
 for row,limit in zip(e['commands'],[30,15]):
  assert row['exit_code']==0 and row['termination_reason'] is None and row['process_group_closed'] is True
  assert 0<=row['seconds']<=limit and row['stdout_bytes']+row['stderr_bytes']<=8388608
 assert [x['path']for x in e['outputs']]==['Fixture.dll','Fixture.pdb','result.json']
 assert e['commands'][1]['executed_input_sha256']==e['outputs'][0]['sha256']
 assert e['original_receipt_sha256']=='e117fab9610badb6df43de1e87c5cb8d0709339afd79f8e3b703c53aa504711f'
def selftest(q,e,c):
 tests=[
 ('count',lambda a,b:a.update(check_count=11)),('order',lambda a,b:a['checks'].reverse()),
 ('missing_group',lambda a,b:a['checks'].pop()),('duplicate',lambda a,b:a['checks'].__setitem__(1,a['checks'][0])),
 ('observation_missing',lambda a,b:a['observations'].pop()),('assertion_count',lambda a,b:a['observations'][0].update(Assertions=0)),
 ('observation_label',lambda a,b:a['observations'][0].update(Label='wrong')),('error',lambda a,b:a.update(error='failure')),
 ('native',lambda a,b:a.update(native_executed=True)),('network',lambda a,b:a.update(network_executed=True)),
 ('production',lambda a,b:a.update(production_changed=True)),('scope',lambda a,b:a.update(scope='full native UI')),
 ('group_closed',lambda a,b:b['commands'][1].update(process_group_closed=False)),('stage_exit',lambda a,b:b['commands'][0].update(exit_code=1)),
 ('input_integrity',lambda a,b:b.update(protected_inputs_unchanged=False)),('runtime_identity',lambda a,b:b['commands'][1].update(executed_input_sha256='0'*64)),
 ('original_receipt',lambda a,b:b.update(original_receipt_sha256='0'*64)),('unknown_result_key',lambda a,b:a.update(extra=True))]
 for name,mutate in tests:
  a,b=copy.deepcopy(q),copy.deepcopy(e);mutate(a,b)
  try:validate(a,b,c)
  except AssertionError:pass
  else:raise AssertionError('negative accepted: '+name)
 return len(tests)
def verify(repo=None,models=False):
 for row in json.loads((R/'FILES.json').read_text()):check(R/row['relative'],row)
 c=json.loads((R/'CONTRACT.json').read_text());bindings=json.loads((R/'SOURCE-BINDINGS.json').read_text())
 q=json.loads((R/'evidence/result.json').read_text());e=json.loads((R/'evidence/actual.json').read_text());validate(q,e,c)
 eplan=json.loads((R/'evidence/execution-plan.json').read_text());calls=json.loads((R/'evidence/execution-record.json').read_text())
 assert eplan['original_plan_sha256']=='832b0620fcf1188cc40c34e779d88d9bae726b72fd53da8ec11363f63cd15845'
 assert eplan['inputs_count']==392 and eplan['whole_timeout_seconds']==60 and eplan['scope']==c['scope']
 assert eplan['environment']['DOTNET_GCHeapHardLimit']=='20000000'
 assert eplan['commands']==[
  dict(name='fixture-csc',argv=['$DOTNET/dotnet','$DOTNET/sdk/8.0.428/Roslyn/bincore/csc.dll','-noconfig','@$WINDOW/fixture.rsp'],timeout_seconds=30),
  dict(name='fixture-run',argv=['$DOTNET/dotnet','$WINDOW/Fixture.dll','$WINDOW/result.json'],timeout_seconds=15)]
 assert eplan['expected_outputs']==['$WINDOW/Fixture.dll','$WINDOW/Fixture.pdb','$WINDOW/result.json']
 assert calls['original_calls_sha256']=='539d1bbfa6ab3a25dbdf60dc47b5e114349714ccdfa29e173759a47a1810f936'
 assert calls['launch']['command']=='python3 -B $RUNNER $WINDOW/PLAN.json '+eplan['original_plan_sha256']
 assert calls['launch']['result_state']=='RUNNING_SESSION_RETURNED' and calls['launch']['stdout']==''
 assert calls['terminal']['exit_code']==0
 summary=calls['terminal']['summary']
 assert summary==dict(status='PASSED',receipt='$WINDOW/MANAGED-RECEIPT.json',sha256=e['original_receipt_sha256'],seconds=e['seconds'])
 assert re.findall(r'Case\("([^"]+)"',(R/'Checks.cs').read_text())==c['checks']
 for row in c['fixture_sources']:check(R/row['relative'],row)
 for row in e['commands']:
  for stream in ['stdout','stderr']:
   p=R/'evidence'/row[stream];assert p.name==row['name']+'.'+stream+'.log'
   assert p.stat().st_size==row[stream+'_bytes'] and sha(p)==row[stream+'_sha256']
   if stream=='stderr' or row['name']=='fixture-csc':assert p.stat().st_size==0
 assert (R/'evidence/fixture-run.stdout.log').read_text()=='\n'.join(['PASS '+x for x in c['checks']]+['RESULT READONLY_EQUIPMENT_UI_CONTRACT_PASSED 12'])+'\n'
 check(R/'evidence/result.json',e['outputs'][2])
 assert len(bindings['whole_sources'])==8 and len(bindings['slices'])==5
 for row in bindings['slices']:
  text=(R/row['target']).read_bytes()
  if row['mode']=='wrapped':
   start=len(row['prefix'].encode());end=len(text)-len(row['suffix'].encode()) if row['suffix'] else len(text);span=text[start:end]
  else:
   # Contained spans are also recorded verbatim to verify the public helper.
   span=row['text'].encode();assert text.count(span)==1
  assert len(span)==row['bytes'] and hashlib.sha256(span).hexdigest()==row['sha256']
 if repo:
  repo=Path(repo).resolve()
  for row in bindings['whole_sources']:check(repo/row['repository_path'],row)
  for row in bindings['slices']:
   span=(repo/row['repository_path']).read_bytes()[row['start_byte']:row['end_byte']]
   assert hashlib.sha256(span).hexdigest()==row['sha256'] and len(span)==row['bytes']
 result=dict(status='SAVED_EQUIPMENT_UI_CONTRACT_ACCEPTED',groups=12,assertions=61,production_changes=0,native_executed=False,matching_repo_sources=bool(repo),executed=False)
 if models:result['negative_models']=selftest(q,e,c)
 return result
if __name__=='__main__':
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--repo');p.add_argument('--selftest',action='store_true');a=p.parse_args()
 print(json.dumps(verify(a.repo,a.selftest),indent=2))

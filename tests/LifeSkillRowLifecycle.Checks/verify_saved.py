#!/usr/bin/env python3
"""Check saved evidence consistency only. Never rebuilds or launches fixtures."""
from pathlib import Path
import hashlib,json,re,copy,sys
H=Path(__file__).resolve().parent
def sha(b):return hashlib.sha256(b).hexdigest()
def load():
 stages=json.loads((H/'stage-bindings.json').read_text())
 data={'bindings':json.loads((H/'source-binding.json').read_text()),'stages':stages,'runs':json.loads((H/'observed-runs.json').read_text()),'api':json.loads((H/'api-result.json').read_text()),'history':json.loads((H/'history-boundaries.json').read_text()),'logs':{},'results':{}}
 for stage in stages:
  for mode in ['baseline','candidate']:data['results'][stage+':'+mode]=json.loads((H/'stages'/stage/(mode+'-result.json')).read_text())
  for name in ['baseline-csc','baseline-run','candidate-csc','candidate-run']:
   for stream in ['stdout','stderr']:
    f=H/'stages'/stage/'logs'/(name+'.'+stream+'.log');data['logs'][str(f.relative_to(H))]=f.read_text()
 for stream in ['stdout','stderr']:
  f=H/'api-logs'/('client_compile_only.'+stream+'.log');data['logs'][str(f.relative_to(H))]=f.read_text()
 return data
def verify(d):
 b=d['bindings'];repo=H.parents[1]
 for e in b['package_sources']:
  raw=(H/e['path']).read_bytes();assert len(raw)==e['bytes']and sha(raw)==e['sha256']
 for e in b['repo_sources']:
  if e['path']not in b['production_paths']:continue
  raw=(repo/e['path']).read_bytes();assert len(raw)==e['bytes']and sha(raw)==e['sha256']
 expected={'tab':16,'fence':19,'pool':29}
 for stage,n in expected.items():
  s=d['stages'][stage];run=d['runs'][stage]
  assert run['status']=='PASSED'and run['native_executed']is False and run['protected_inputs_unchanged']is True
  assert 0<=run['seconds']<=100 and len(run['commands'])==4
  assert [x['name']for x in run['commands']]==['baseline-csc','baseline-run','candidate-csc','candidate-run']
  for command in run['commands']:
   assert command['exit_code']==0 and command['termination_reason']is None and command['process_group_closed']is True
   for stream in ['stdout','stderr']:
    rel=command[stream]['path'];text=d['logs'][rel]
    assert len(text.encode())==command[stream]['bytes']and sha(text.encode())==command[stream]['sha256']
    if stream=='stderr'or command['name'].endswith('csc'):assert text==''
  for mode,count in [('baseline',1),('candidate',n)]:
   result=d['results'][stage+':'+mode];labels=s[mode+'_checks']
   assert result['mode']==mode and result['check_count']==count==len(labels)and result['checks']==labels
   assert result['status']==s[mode+'_status']and result['native_executed']is False and result['error']is None
   assert [x['label']for x in result['observations']]==labels and all(x['assertions']>0 for x in result['observations'])
   rel='stages/'+stage+'/logs/'+mode+'-run.stdout.log'
   assert d['logs'][rel]=='\n'.join(['PASS '+x for x in labels]+['RESULT '+result['status']+' '+str(count)])+'\n'
   for e in s[mode+'_sources']:
    p=(repo if e['root']=='repo'else H)/e['path']
    if e['root']=='repo'and e['path']not in b['production_paths']:continue
    assert p.stat().st_size==e['bytes']and sha(p.read_bytes())==e['sha256']
 # Full previous fixture cases remain source-bound, not rewritten to pretend
 # the historical implementations had row pools.
 fence=(H/'stages/fence/Checks.cs').read_text().split('#else\n',1)[1].split('#endif',1)[0]
 tab=(H/'stages/tab/Checks.cs').read_text().split('#else\n',1)[1].split('#endif',1)[0]
 assert fence.startswith(tab)
 for m in json.loads((H/'stages/pool/ASSERTION-MIGRATIONS.json').read_text()):
  assert fence.count(m['before'])==1;fence=fence.replace(m['before'],m['after'])
 pool=(H/'stages/pool/Checks.cs').read_text().split('#else\n',1)[1].split('#endif',1)[0];assert pool.startswith(fence)
 a=d['api'];assert a['status']=='COMPILE_AND_DISK_SOURCE_BINDING_ACCEPTED'
 assert a['fixed_base']=='db8584b2fc6b8f5dca9004b35c61d86536125c71'and a['cumulative_candidate_files']==b['production_paths']
 assert a['source_documents']==1535 and a['generated_documents']==2480 and a['embedded_documents']==4015
 assert len(a['selected_method_bindings'])==14
 sourcehash={x['path']:x['sha256']for x in b['repo_sources']}
 for m in a['selected_method_bindings']:
  rel='client/UI/GameUi.OrdinaryCrafting.cs'if m['method']=='OpenOrdinaryCrafting'else 'client/UI/GameUi.LifeSkillJournal.cs'
  assert m['source_sha256']==sourcehash[rel]
 assert a['warning_count']==a['error_count']==0 and a['info_count']==12 and a['process_group_closed']is True
 assert a['loaded_memory_identity_or_hash']is False and a['CLR_or_native_executed']is False and a['IL_semantics_proven']is False
 assert a['prior_library_window_status']=='FAILED_CLIENT_OOM_PRESERVED'
 assert re.fullmatch(r'[0-9a-f]{8}(?:-[0-9a-f]{4}){3}-[0-9a-f]{12}',a['assembly_identity']['mvid'])
 for e in a['logs']:
  text=d['logs'][e['path']];assert len(text.encode())==e['bytes']and sha(text.encode())==e['sha256']
 text=d['logs']['api-logs/client_compile_only.stdout.log']
 assert len(text.splitlines())==12 and all('info CS9258:'in line for line in text.splitlines())
 assert not d['logs']['api-logs/client_compile_only.stderr.log']
 assert d['history']['pool_v1_executed']is False and d['history']['original_constructor_GetImage_executed']is False
 return {'status':'SAVED_EVIDENCE_CONSISTENT','managed_saved_counts':{'tab':'1+16','fence':'1+19','pool':'1+29'},'api':'compile/disk metadata only','new_execution':False}
def selftest(d):
 changes=[
 lambda x:x['results']['tab:candidate'].__setitem__('check_count',17),
 lambda x:x['results']['fence:candidate']['checks'].reverse(),
 lambda x:x['results']['pool:candidate']['observations'][0].__setitem__('assertions',0),
 lambda x:x['results']['pool:baseline'].__setitem__('error','changed'),
 lambda x:x['runs']['pool']['commands'][0].__setitem__('exit_code',1),
 lambda x:x['runs']['fence']['commands'][1].__setitem__('process_group_closed',False),
 lambda x:x['runs']['tab'].__setitem__('native_executed',True),
 lambda x:x['logs'].__setitem__('stages/pool/logs/candidate-run.stdout.log',''),
 lambda x:x['api'].__setitem__('embedded_documents',4014),
 lambda x:x['api'].__setitem__('source_documents',1534),
 lambda x:x['api']['selected_method_bindings'][0].__setitem__('source_sha256','0'*64),
 lambda x:x['api'].__setitem__('loaded_memory_identity_or_hash',True),
 lambda x:x['api']['assembly_identity'].__setitem__('mvid','unknown'),
 lambda x:x['api'].__setitem__('prior_library_window_status','PASSED'),
 lambda x:x['history'].__setitem__('pool_v1_executed',True)]
 for change in changes:
  x=copy.deepcopy(d);change(x)
  try:verify(x)
  except AssertionError:pass
  else:raise AssertionError('negative accepted')
 return len(changes)
if __name__=='__main__':
 d=load();r=verify(d)
 if '--selftest'in sys.argv:r['negative_models']=selftest(d)
 print(json.dumps(r,indent=2))

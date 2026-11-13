#!/usr/bin/env python3
"""Check saved test evidence only. Does not run tests, compiler, CLR or Godot."""
from pathlib import Path
import argparse,copy,hashlib,json,re
HERE=Path(__file__).resolve().parent
CANDIDATE='462cd439ca3fc1b4b88d895994d4cd9ff21ef1d16ba23bb2f8bda564774f0e74'
BASELINE='8a92014e19a9ec0cc3bc8e723e35ab4f5d0332161bb14b129d626b9581498847'
LABELS=['first_open','repeat_swaps','learned_shrink_expand','same_count_different_ids','held_press_rebind','stale_delegates','resource_fast_path','scroll_cancel','choice_lifecycle','tooltip_retirement','generic_close','late_old_exit','hide_and_reopen','broken_pool','clone_exception','capacity_bound']
sha=lambda b:hashlib.sha256(b).hexdigest()
def validate(data,files):
 b,c,o,comp,raw,bindings=[data[n] for n in ['baseline-result','candidate-result','observed-run','compile-result','raw-source-binding','source-binding']]
 for name,r,status,labels in [('baseline',b,'BASELINE_GROWTH_OBSERVED',['baseline_growth']),('candidate',c,'CANDIDATE_LIFECYCLE_CONTRACT_PASSED',LABELS)]:
  assert r['mode']==name and r['status']==status and r['checks']==labels and r['check_count']==len(labels)
  assert r['error'] is None and r['native_executed'] is False
  assert [x['label']for x in r['observations']]==labels
  assert all(x['assertions']>0 and x['managed_boundary_events']>0 for x in r['observations'])
  assert r==json.loads(files[name+'-result.json'])
  expected='\n'.join(['PASS '+x for x in labels]+['RESULT '+status+' '+str(len(labels))])+'\n'
  assert files['logs/'+name+'-run.stdout.log'].decode()==expected
 assert o['managed']['status']=='PASSED' and o['managed']['protected_inputs_unchanged'] is True
 assert [x['name']for x in o['managed']['stages']]==['baseline-csc','baseline-run','candidate-csc','candidate-run']
 assert o['api']['status']=='PASSED' and o['api']['protected_inputs_unchanged'] is True
 assert 0<=o['managed']['seconds']<=120 and 0<=o['api']['seconds']<=90
 for s in o['managed']['stages']+[o['api']['stage']]:
  assert s['exit_code']==0 and s['termination_reason'] is None and s['process_group_closed'] is True
  for stream in ['stdout','stderr']:
   row=s['logs'][stream];blob=files[row['path']]
   assert len(blob)==row['bytes'] and sha(blob)==row['sha256']
   if stream=='stderr' or (s['name'].endswith('csc') and s['name']!='api-csc'):assert not blob
 for row in o['published_results']:
  blob=files[row['path']];assert len(blob)==row['bytes'] and sha(blob)==row['sha256']
 failed=o['v1_fixture_failure']
 assert failed['status']=='FAILED' and failed['exit_code']==1 and failed['managed_checks_executed']==0 and failed['candidate_compiled'] is False
 for row in failed['logs'].values():
  blob=files[row['path']];assert len(blob)==row['bytes'] and sha(blob)==row['sha256']
 assert re.findall(r'error (CS\d+):',files['logs/v1-baseline-csc.stdout.log'].decode())==['CS8600','CS8602','CS8600','CS8604','CS8600','CS8604']
 assert comp['fixed_base']=='f75f73c9c05a37b211e080657a943261e416431e' and comp['later_ffe_MapLoader_included'] is False
 assert comp['Client_sources']==1530 and comp['support_sources']==1 and comp['references']==167
 assert comp['warning_count']==comp['error_count']==0 and comp['info_count']==12
 assert comp['output_DLL_executed'] is False and comp['resource_complete_build'] is False
 assert len(re.findall(r'info CS9258:',files['logs/api-csc.stdout.log'].decode()))==12
 assert not re.search(r'\b(?:warning|error)\s+[A-Z]+\d+:',files['logs/api-csc.stdout.log'].decode())
 roles={'ScriptSignalsGenerator':418,'ScriptPropertiesGenerator':418,'ScriptMethodsGenerator':418,'ScriptSerializationGenerator':418,'ScriptPropertyDefValGenerator':418,'ScriptPathAttributeGenerator':389,'GodotPluginsInitializerGenerator':1}
 assert comp['generated_roles']==roles and comp['generated_count']==sum(roles.values())==2480 and comp['prepared_generator_directories']==8
 assert comp['empty_prepared_role']=='ScriptRegistrarGenerator'
 fail=comp['original_reader_failure']
 assert fail['exit_code']==1 and fail['corrected_readonly_exit_code']==0 and fail['compiler_reexecuted'] is False
 assert comp['new_K_generated_methods']==['ClearMobileCombatSkillPanelState','RetireMobileCombatSkillRows','GetMobileCombatSkillRow']
 assert comp['published_Header_Click_bridge_preserved'] is True
 assert raw['fixed_base']==comp['fixed_base'] and raw['later_ffe_MapLoader_included'] is False
 assert raw['source_documents']==1531 and raw['generated_documents']==2480 and raw['embedded_documents']==4011
 assert raw['loaded_memory_identity_or_hash'] is False and raw['IL_semantics_proven'] is False and raw['CLR_or_native_executed'] is False
 artifacts={x['filename']:x for x in comp['artifacts']}
 assert raw['PE_SHA256']==artifacts['Jianxia2.Client.dll']['sha256'] and raw['PDB_SHA256']==artifacts['Jianxia2.Client.pdb']['sha256']
 assert raw['assembly_identity']['name']=='Jianxia2.Client' and raw['assembly_identity']['mvid']=='e4ef3b61-31c5-4f56-9b26-8cc24023797b'
 doc=raw['candidate_document'];assert doc['path']=='client/UI/GameUi.MobileCombatSkills.cs' and doc['sha256']==CANDIDATE and doc['embedded'] is True
 assert len(raw['selected_method_bindings'])==10 and len({x['method'] for x in raw['selected_method_bindings']})==10
 assert [x['method']for x in raw['selected_method_bindings']]==['CloseMobileCombatSkills','ClearMobileCombatSkillPanelState','ToggleMobileCombatSkills','BindMobileCombatSkillScrollCancellation','MobileCombatSkillPanelCurrent','BindMobileCombatSkillClick','RenderMobileCombatSkillRows','RetireMobileCombatSkillRows','GetMobileCombatSkillRow','RefreshMobileCombatSkillResources']
 for x in raw['selected_method_bindings']:assert x['source_sha256']==CANDIDATE and x['document_rid']==doc['document_rid'] and x['RVA']>0
 assert bindings['candidate_sha256']==CANDIDATE and bindings['baseline_sha256']==BASELINE
 for row in bindings['package_sources']:
  blob=files[row['path']];assert len(blob)==row['bytes'] and sha(blob)==row['sha256']
 assert 'public Node GetParent()=>parent!;' in files['GodotApi.cs'].decode()
 assert 'remove<notify&&notify<disable&&disable<clear&&clear<add' in files['Checks.cs'].decode()
 assert re.findall(r'Case\("([^"]+)"',files['Checks.cs'].decode())==['baseline_growth']+LABELS
 return dict(status='SAVED_EVIDENCE_CONSISTENT',baseline=1,candidate=16,api_compiler_exit=0,raw_selected_methods=10,native_test_performed_by_reader=False)
def models(data,files):
 cases=[]
 def add(name,edit):
  d=copy.deepcopy(data);f=dict(files);edit(d,f);cases.append((name,d,f))
 add('missing_candidate_case',lambda d,f:d['candidate-result']['checks'].pop())
 add('native_overclaim',lambda d,f:d['candidate-result'].__setitem__('native_executed',True))
 add('baseline_not_fixed',lambda d,f:d['baseline-result'].__setitem__('status','CANDIDATE_LIFECYCLE_CONTRACT_PASSED'))
 add('observation_tamper',lambda d,f:d['candidate-result']['observations'][0].__setitem__('assertions',99))
 add('missing_log',lambda d,f:f.pop('logs/candidate-run.stdout.log'))
 add('log_tamper',lambda d,f:f.__setitem__('logs/candidate-run.stdout.log',b'PASS first_open\n'))
 add('open_process_group',lambda d,f:d['observed-run']['managed']['stages'][0].__setitem__('process_group_closed',False))
 add('v1_false_runtime_failure',lambda d,f:d['observed-run']['v1_fixture_failure'].__setitem__('managed_checks_executed',17))
 add('wrong_base',lambda d,f:d['compile-result'].__setitem__('later_ffe_MapLoader_included',True))
 add('full_resource_overclaim',lambda d,f:d['compile-result'].__setitem__('resource_complete_build',True))
 add('eighth_role_nonempty',lambda d,f:d['compile-result']['generated_roles'].__setitem__('ScriptRegistrarGenerator',1))
 add('wrong_PE_hash',lambda d,f:d['raw-source-binding'].__setitem__('PE_SHA256','0'*64))
 add('loaded_memory_overclaim',lambda d,f:d['raw-source-binding'].__setitem__('loaded_memory_identity_or_hash',True))
 add('method_source_tamper',lambda d,f:d['raw-source-binding']['selected_method_bindings'][0].__setitem__('source_sha256','0'*64))
 add('embedded_source_missing',lambda d,f:d['raw-source-binding']['candidate_document'].__setitem__('embedded',False))
 add('fixture_source_tamper',lambda d,f:f.__setitem__('GodotApi.cs',f['GodotApi.cs']+b'\n'))
 for name,d,f in cases:
  try:validate(d,f)
  except (AssertionError,KeyError):pass
  else:raise AssertionError('negative accepted: '+name)
 return len(cases)
def main():
 a=argparse.ArgumentParser();a.add_argument('--repo',type=Path,default=HERE.parents[1]);a.add_argument('--selftest',action='store_true');x=a.parse_args()
 names=['baseline-result','candidate-result','observed-run','compile-result','raw-source-binding','source-binding']
 data={n:json.loads((HERE/(n+'.json')).read_text())for n in names}
 files={p.relative_to(HERE).as_posix():p.read_bytes()for p in HERE.rglob('*')if p.is_file()}
 for row in data['source-binding']['repo_sources']:
  p=x.repo/row['path'];assert p.stat().st_size==row['bytes'] and sha(p.read_bytes())==row['sha256'],str(p)
 result=validate(data,files)
 if x.selftest:result['negative_saved_evidence_models']=models(data,files)
 print(json.dumps(result))
if __name__=='__main__':main()

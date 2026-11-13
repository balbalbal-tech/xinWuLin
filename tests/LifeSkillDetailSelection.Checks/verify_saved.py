#!/usr/bin/env python3
"""Read saved evidence only; never invokes a compiler, CLR or engine."""
from pathlib import Path
import argparse,copy,hashlib,json,re
HERE=Path(__file__).resolve().parent
CANDIDATE='0fc92a03f5f25cf801fe0b7bf96508718be15ca5376bd92127a288efc3425c7a'
BASELINE='2166a138584ef3487e81a3244baa25b1c86cfcf7895cd76c870c3e0d052e32a7'
BASE='e61a8e3458979a2d922eaf6ff65ab0e0230b163c'
LABELS=['repeated_selection','detail_preserved','unchanged_snapshot','family1_navigation','owner_character','owner_generation','admission_and_unavailable','changed_snapshot_stale','close_reopen_late','reset','retired_button','pager_context','residual_snapshot_rebuild']
METHODS=['ObserveLifeSkillJournal','OpenLifeSkillJournal','RenderLifeSkillJournal','LifeSkillJournalPanelCurrent','SelectLifeSkillJournalRow','PresentLifeSkillJournalDetails','SetLifeSkillDetailTitle','BindLifeSkillJournal','ResetLifeSkillJournal']
sha=lambda b:hashlib.sha256(b).hexdigest()
def validate(d,f):
 b,c,o,comp,raw,s=[d[x]for x in ['baseline-result','candidate-result','observed-run','compile-result','raw-source-binding','source-binding']]
 for name,r,status,labels in [('baseline',b,'BASELINE_SELECTION_GROWTH_OBSERVED',['baseline_selection_growth']),('candidate',c,'CANDIDATE_DETAIL_SELECTION_PASSED',LABELS)]:
  assert r==json.loads(f[name+'-result.json']) and r['mode']==name and r['status']==status and r['checks']==labels and r['check_count']==len(labels)
  assert r['error']is None and r['native_executed']is False
  assert [x['label']for x in r['observations']]==labels and all(x['assertions']>0 for x in r['observations'])
  assert f['logs/'+name+'-run.stdout.log'].decode()=='\n'.join(['PASS '+x for x in labels]+['RESULT '+status+' '+str(len(labels))])+'\n'
 assert [x['name']for x in o['managed']['stages']]==['baseline-csc','baseline-run','candidate-csc','candidate-run']
 assert 0<=o['managed']['seconds']<=100 and 0<=o['api']['seconds']<=90
 for run in [o['managed'],o['api']]:assert run['status']=='PASSED' and run['protected_inputs_unchanged']is True
 for stage in o['managed']['stages']+[o['api']['stage']]:
  assert stage['exit_code']==0 and stage['termination_reason']is None and stage['process_group_closed']is True
  for stream in ['stdout','stderr']:
   e=stage['logs'][stream];blob=f[e['path']];assert len(blob)==e['bytes']and sha(blob)==e['sha256']
   if stream=='stderr'or(stage['name'].endswith('csc')and stage['name']!='api-csc'):assert not blob
 for e in o['published_results']:assert len(f[e['path']])==e['bytes']and sha(f[e['path']])==e['sha256']
 assert comp['fixed_base']==BASE and comp['Client_sources']==1533 and comp['support_sources']==1 and comp['references']==167
 assert comp['warning_count']==comp['error_count']==0 and comp['info_count']==12
 assert comp['output_DLL_executed']is False and comp['resource_complete_build']is False
 assert comp['real_snapshot_rebuild_growth_fixed']is False and comp['repeat_tab_rebuild_fixed']is False
 logs=f['logs/api-csc.stdout.log'].decode();assert len(logs.splitlines())==len(re.findall(r'info CS9258:',logs))==12 and not re.search(r'\b(?:warning|error)\s+[A-Z]+\d+:',logs)
 roles={'ScriptSignalsGenerator':418,'ScriptPropertiesGenerator':418,'ScriptMethodsGenerator':418,'ScriptSerializationGenerator':418,'ScriptPropertyDefValGenerator':418,'ScriptPathAttributeGenerator':389,'GodotPluginsInitializerGenerator':1}
 assert comp['generated_roles']==roles and comp['generated_count']==2480 and comp['prepared_generator_directories']==8 and comp['empty_prepared_role']=='ScriptRegistrarGenerator'
 assert comp['new_Life_generated_methods']==['LifeSkillJournalPanelCurrent','SelectLifeSkillJournalRow','PresentLifeSkillJournalDetails']
 assert raw['fixed_base']==BASE and raw['published_Map24_NPC27_included']is True
 assert raw['source_documents']==1534 and raw['generated_documents']==2480 and raw['embedded_documents']==4014
 assert raw['loaded_memory_identity_or_hash']is False and raw['IL_semantics_proven']is False and raw['CLR_or_native_executed']is False
 artifacts={e['filename']:e for e in comp['artifacts']}
 assert raw['PE_SHA256']==artifacts['Jianxia2.Client.dll']['sha256']and raw['PDB_SHA256']==artifacts['Jianxia2.Client.pdb']['sha256']
 assert raw['assembly_identity']['mvid']=='41b083e1-ea75-42a5-a2ab-ae7c6d0897e6'
 doc=raw['candidate_document'];assert doc['path']=='client/UI/GameUi.LifeSkillJournal.cs'and doc['sha256']==CANDIDATE and doc['embedded']is True
 assert [e['method']for e in raw['selected_method_bindings']]==METHODS
 for e in raw['selected_method_bindings']:assert e['source_sha256']==CANDIDATE and e['document_rid']==doc['document_rid']and e['RVA']>0
 assert s['candidate_sha256']==CANDIDATE and s['baseline_sha256']==BASELINE
 for e in s['package_sources']:assert len(f[e['path']])==e['bytes']and sha(f[e['path']])==e['sha256']
 assert re.findall(r'Case\("([^"]+)"',f['Checks.cs'].decode())==['baseline_selection_growth']+LABELS
 assert 'IsAncestorOf' in f['GodotApi.cs'].decode() and 'public Node GetParent()=>parent!;' in f['GodotApi.cs'].decode()
 return dict(status='SAVED_EVIDENCE_CONSISTENT',baseline=1,candidate=13,api_compiler_exit=0,raw_selected_methods=9,native_test_performed_by_reader=False)
def models(data,files):
 cases=[]
 def add(name,edit):
  d=copy.deepcopy(data);f=dict(files);edit(d,f);cases.append((name,d,f))
 add('missing_case',lambda d,f:d['candidate-result']['checks'].pop())
 add('native_overclaim',lambda d,f:d['candidate-result'].__setitem__('native_executed',True))
 add('observation_tamper',lambda d,f:d['candidate-result']['observations'][0].__setitem__('assertions',99))
 add('missing_log',lambda d,f:f.pop('logs/candidate-run.stdout.log'))
 add('log_tamper',lambda d,f:f.__setitem__('logs/candidate-run.stdout.log',b'PASS fake\n'))
 add('open_group',lambda d,f:d['observed-run']['api']['stage'].__setitem__('process_group_closed',False))
 add('wrong_base',lambda d,f:d['compile-result'].__setitem__('fixed_base','later-main'))
 add('all_growth_fixed',lambda d,f:d['compile-result'].__setitem__('real_snapshot_rebuild_growth_fixed',True))
 add('tab_fixed',lambda d,f:d['compile-result'].__setitem__('repeat_tab_rebuild_fixed',True))
 add('unexpected_generator',lambda d,f:d['compile-result']['generated_roles'].__setitem__('ScriptRegistrarGenerator',1))
 add('wrong_PE',lambda d,f:d['raw-source-binding'].__setitem__('PE_SHA256','0'*64))
 add('loaded_memory_overclaim',lambda d,f:d['raw-source-binding'].__setitem__('loaded_memory_identity_or_hash',True))
 add('method_source_tamper',lambda d,f:d['raw-source-binding']['selected_method_bindings'][0].__setitem__('source_sha256','0'*64))
 add('source_tamper',lambda d,f:f.__setitem__('Checks.cs',f['Checks.cs']+b'\n'))
 for name,d,f in cases:
  try:validate(d,f)
  except(AssertionError,KeyError):pass
  else:raise AssertionError('accepted '+name)
 return len(cases)
def main():
 p=argparse.ArgumentParser();p.add_argument('--repo',type=Path,default=HERE.parents[1]);p.add_argument('--selftest',action='store_true');a=p.parse_args()
 names=['baseline-result','candidate-result','observed-run','compile-result','raw-source-binding','source-binding'];d={n:json.loads((HERE/(n+'.json')).read_text())for n in names};f={p.relative_to(HERE).as_posix():p.read_bytes()for p in HERE.rglob('*')if p.is_file()}
 for e in d['source-binding']['repo_sources']:
  p=a.repo/e['path'];assert p.stat().st_size==e['bytes']and sha(p.read_bytes())==e['sha256'],str(p)
 r=validate(d,f)
 if a.selftest:r['negative_saved_evidence_models']=models(d,f)
 print(json.dumps(r))
if __name__=='__main__':main()

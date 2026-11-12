"""Controlled evidence-validator negatives only; no SDK, CLR, processes or locks."""
from pathlib import Path
import argparse,copy,json,runpy
def selftest(repo,here):
 verify=runpy.run_path(str(here/'validate_evidence.py'))['verify'];positive=verify(repo,here)
 names=['actual.json','fullclient-actual.json','fullclient-metadata.json','fullclient-logs.json','publication-source.json']
 data={name:json.loads((here/'evidence'/name).read_text()) for name in names}
 cases=[]
 def reject(label,file,change):
  value=copy.deepcopy(data[file]);change(value)
  try:verify(repo,here,overrides={file:value})
  except (ValueError,KeyError,AssertionError) as error:cases.append(dict(case=label,rejected=True,reason=str(error)));return
  raise AssertionError('negative accepted: '+label)
 reject('cpu_case_count','actual.json',lambda d:d.update(checks=6))
 reject('cpu_compile_banner_size','actual.json',lambda d:d['compiler_log'].update(bytes=0))
 reject('cpu_run_line_missing','actual.json',lambda d:d['expected_lines'].pop())
 reject('cpu_mvid','actual.json',lambda d:d['raw_identity'].update(mvid='wrong'))
 reject('cpu_embedded_hash','actual.json',lambda d:d['raw_identity']['embedded_sources'][0].update(sha256='0'*64))
 reject('main_source_hash','publication-source.json',lambda d:d.update(main_sha256='0'*64))
 reject('cap_source_hash','publication-source.json',lambda d:d.update(published_cap_preserved_sha256='0'*64))
 reject('fullclient_stage_failure','fullclient-actual.json',lambda d:d.update(stage_exits=[0,1]))
 reject('client_source_count','fullclient-actual.json',lambda d:d.update(Client_compile_documents=1531))
 reject('client_mvid','fullclient-actual.json',lambda d:d['projects'][0].update(mvid='wrong'))
 reject('held_receipt_untrue_release','fullclient-actual.json',lambda d:d['held_receipt'].update(lock_released=True))
 reject('actual_terminal_not_released','fullclient-actual.json',lambda d:d['actual_terminal'].update(lock_released=False))
 reject('terminal_wrong_receipt','fullclient-actual.json',lambda d:d['actual_terminal'].update(receipt_sha256='0'*64))
 reject('late_terminal','fullclient-actual.json',lambda d:d['actual_terminal'].update(final_pre_release_seconds=301))
 reject('cleanup_not_clear','fullclient-actual.json',lambda d:d['recorded_cleanup'].update(all_original_starts_gone_including_zombies=False))
 reject('method_rid_zero','fullclient-metadata.json',lambda d:d['selected_method_bindings'][5].update(rid=0))
 reject('method_pdb_source_hash','fullclient-metadata.json',lambda d:d['selected_method_bindings'][5].update(sha256='0'*64))
 reject('missing_stop_method','fullclient-metadata.json',lambda d:d['six_Stop_methods']['methods'].pop(next(iter(d['six_Stop_methods']['methods']))))
 reject('fabricated_main_scriptpath','fullclient-metadata.json',lambda d:d['all_raw_script_paths'].update({'Jianxia2.Client.Business.NewConfiguredWorldMain':'res://Main.cs'}))
 reject('wrong_real_main_scriptpath','fullclient-metadata.json',lambda d:d['all_raw_script_paths'].update({'Jianxia2.Client.Main':'res://Wrong.cs'}))
 reject('overclaimed_rsp_capture','fullclient-metadata.json',lambda d:d['actual_task_argument_summaries'][0].update(OS_temporary_rsp_captured=True))
 reject('overclaimed_main_execution','fullclient-actual.json',lambda d:d.update(new_native_or_Main_UI_Auth_Directory_Store_Host_socket_execution=True))
 reject('missing_independent_actual_review','fullclient-actual.json',lambda d:d.update(independent_actual_review=None))
 reject('unprojected_host_path','fullclient-logs.json',lambda d:d['logs'][0].update(text=d['logs'][0]['text']+'/'+'workspace'+'/'+'private'))
 return dict(status='PUBLICATION_EVIDENCE_MODELS_ACCEPTED',positive=positive,negative_cases=cases,negative_count=len(cases),CSharp_executed=False,live_process_or_lock_operation=False)
if __name__=='__main__':
 here=Path(__file__).resolve().parent;p=argparse.ArgumentParser();p.add_argument('--repo',type=Path,default=here.parent.parent);a=p.parse_args()
 print(json.dumps(selftest(a.repo,here),indent=2))

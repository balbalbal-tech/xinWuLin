"""Controlled negative checks of the retained-summary validator, not C# tests."""
from pathlib import Path
import ast,copy,json,runpy
T=Path(__file__).resolve().parent
validate=runpy.run_path(str(T/'validate_fullclient.py'))['validate']
original=[json.loads((T/n).read_text()) for n in ['FULLCLIENT-ACTUAL.json','FULLCLIENT-METADATA.json','FULLCLIENT-LOGS.json']]
positive=validate(*original,T.parent.parent)
cases=[
 ('stage_exit',0,['stage_exits'],[0,1]),
 ('guard_exit',0,['guard_exit'],1),
 ('warning',0,['warnings'],1),
 ('input_count',0,['source_inputs'],1864),
 ('SDK_is_not_handwritten',0,['Client_additional_SDK_compile_sources'],0),
 ('generator_count',0,['Client_generated_documents'],2479),
 ('remote_claim',0,['integration_base','current_remote_equivalence_claim'],True),
 ('NPC_bytes',0,['integration_base','tested_NPC_Main_sha256'],'0'*64),
 ('unverified_publication_commit',0,['integration_base','publication_base_commit'],'not-verified'),
 ('elapsed_limit',0,['actual_final_pre_release_seconds'],301),
 ('stale_terminal_time',0,['actual_terminal','final_pre_release_seconds'],100),
 ('held_receipt_lies',0,['held_receipt','lock_released'],True),
 ('unclosed_terminal',0,['actual_terminal','lock_file_closed'],False),
 ('peak_output',0,['sampled_max_allocated_output_bytes'],536870913),
 ('missing_historical_identity',0,['recorded_cleanup','historical_identity_count'],5),
 ('uncleared_history',0,['recorded_cleanup','all_original_starts_gone_including_zombies'],False),
 ('missing_fixed_root',0,['strict_allocation','fixed_created_roots'],15),
 ('Main_not_executed',0,['runtime_boundaries','Client_Main'],True),
 ('review_not_accepted',0,['independent_actual_review','verdict'],'PENDING'),
 ('wrong_full_client_identity',1,['rebuild_component','mvid'],'old-fixture'),
 ('missing_reference_field',1,['rebuild_component','field_present'],False),
 ('wrong_method_source',1,['rebuild_component','methods',0,'source_sha256'],'0'*64),
 ('method_without_body',1,['rebuild_component','methods',0,'rva'],0),
 ('component_was_not_loaded',1,['rebuild_component','loaded'],True),
 ('wrong_inherited_method_source',1,['method_evidence','main_and_helper',0,'sha256'],'0'*64),
 ('wrong_real_Main_script',1,['method_evidence','stop_regression','script_paths','Jianxia2.Client.Main'],'res://Other.cs'),
 ('raw_metadata_hash',1,['original_metadata','sha256'],'0'*64),
 ('task_source_count',1,['task_reported_argument_summary',0,'source_count'],1531),
 ('empty_original_logs',0,['original_log_bytes'],0),
 ('edited_build_timing',2,['logs',1,'text'],'Build succeeded.\n0 Warning(s)\n0 Error(s)\nTime Elapsed 00:00:01.00'),
]
rejected=[]
for label,index,path,value in cases:
    data=copy.deepcopy(original);target=data[index]
    for key in path[:-1]:target=target[key]
    target[path[-1]]=value
    try:validate(*data,T.parent.parent)
    except AssertionError:rejected.append(label)
    else:raise AssertionError('negative accepted: '+label)
# Exercise the exact added public status consumer, including the stale a3 combination.
tree=ast.parse((T/'validate.py').read_text());fn=next(n for n in tree.body if isinstance(n,ast.FunctionDef) and n.name=='validate_matrix_status');env={}
exec(compile(ast.Module(body=[fn],type_ignores=[]),'actual-public-summary-consumer','exec'),env)
matrix=json.loads((T/'RESULT-MATRIX.json').read_text());env['validate_matrix_status'](matrix)
summary_rejected=[]
for label,path,value in [('a3_stale_top_level_with_accepted_nested',['status'],'MANAGED_RESULTS_VERIFIED_FULLCLIENT_PENDING'),('new_top_level_with_unrun_nested',['whole_client_compile','status'],'NOT_RUN'),('accepted_tests_not_publication',['publication','commit'],'unverified')]:
    changed=copy.deepcopy(matrix);target=changed
    for key in path[:-1]:target=target[key]
    target[path[-1]]=value
    try:env['validate_matrix_status'](changed)
    except AssertionError:summary_rejected.append(label)
    else:raise AssertionError('status combination accepted: '+label)
binding_fn=next(n for n in tree.body if isinstance(n,ast.FunctionDef) and n.name=='validate_publication_base')
exec(compile(ast.Module(body=[binding_fn],type_ignores=[]),'actual-fixed-base-consumer','exec'),env)
binding=json.loads((T/'PUBLICATION-BASE.json').read_text());env['validate_publication_base'](binding,original[0]);binding_rejected=[]
for label,path,value in [('wrong_base',['base_commit'],'498f'),('wrong_tree',['base_tree'],'0'*40),('missing_relation',['graph_relation','tested_graph_equals_fixed_base_plus_cache_delta'],False),('wrong_input_count',['graph_relation','inputs'],1864),('different_cache',['production_delta','after','sha256'],'0'*64),('different_NPC',['preserved_NPC','sha256'],'0'*64),('unverified_new_paths',['new_tests_and_QA_paths_absent_at_fixed_base'],False),('invented_remote_rerun',['historical_execution','fullclient_was_not_rerun_on_published_commit'],False),('premature_commit',['publication','commit'],'unverified')]:
    changed=copy.deepcopy(binding);target=changed
    for key in path[:-1]:target=target[key]
    target[path[-1]]=value
    try:env['validate_publication_base'](changed,original[0])
    except AssertionError:binding_rejected.append(label)
    else:raise AssertionError('fixed-base mutation accepted: '+label)
print(json.dumps(dict(status='RETAINED_SUMMARY_VALIDATOR_SELFTEST_ACCEPTED',positive_checks=len(positive),negative_cases=len(rejected),rejected=rejected,summary_status_positive=1,summary_status_negative_cases=summary_rejected,fixed_base_positive=1,fixed_base_negative_cases=binding_rejected,new_CSharp_execution=False,new_fullclient_compile=False,new_live_cleanup=False),indent=2))

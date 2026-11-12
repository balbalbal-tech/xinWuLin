"""Read-only publication evidence/source consistency. Does not run C# or Godot."""
from pathlib import Path
import argparse,copy,hashlib,json,runpy
MAIN='client/Business/New_ConfiguredWorldMain.cs'
MAIN_SHA='258768df79a2aee4ed5713107d0dda001cb6a07e3a5d3de2e91b4240a0dc2b71'
CAP_SHA='3cc9dbde3c11d33d4699c19ea651a621f17d7765762696087911c2e440423dc5'
MVID='d6ba4a75-c7b0-4732-8199-13282d108a5f'
NAME='Jianxia2.Client.Business.NewConfiguredWorldMain'
sha=lambda b:hashlib.sha256(b).hexdigest()
def need(test,label):
 if not test:raise ValueError(label)
def verify(repo,here,allow_pending=False,overrides=None):
 def load(name):
  if overrides and name in overrides:return copy.deepcopy(overrides[name])
  return json.loads((here/'evidence'/name).read_text())
 source=runpy.run_path(str(here/'validate_source.py'))['verify'](repo,here)
 cpu=load('actual.json');full=load('fullclient-actual.json');meta=load('fullclient-metadata.json');logs=load('fullclient-logs.json');publication=load('publication-source.json')
 need(cpu['checks']==5 and cpu['statuses']==dict(compiler_exit=0,cpu_exit=0,guard_exit=0,readonly_outer_exit=0),'five actual CPU cases')
 for key,name in [('compiler_log','compile.log'),('run_log','run.log')]:
  data=(here/'evidence'/name).read_bytes();need(cpu[key]==dict(bytes=len(data),sha256=sha(data)),key+' identity')
 need((here/'evidence/run.log').read_text().splitlines()==cpu['expected_lines'] and len(cpu['expected_lines'])==6,'exact complete CPU log')
 need(cpu['compiler_log']['bytes']==129 and cpu['run_log']['bytes']==297,'actual CPU log sizes')
 raw=cpu['raw_identity'];need(raw['mvid']=='5cbcb759-fd20-475f-abf6-365e5210c02d' and raw['loaded'] is False,'CPU raw identity scope')
 expected={'tests/NpcReadEntryExpiry/'+row['path']:row['sha256'] for row in json.loads((here/'source-contract.json').read_text())['fixture_sources']}
 need(raw['documents']==expected and {x['name']:x['sha256'] for x in raw['embedded_sources']}==expected and len(raw['embedded_sources'])==5,'exact relative five document/embedded identities')
 projection=cpu['raw_identity_path_projection'];need(projection['values_and_mvid_unchanged'] is True and len(projection['original_report_sha256'])==64 and projection['original_report_bytes']>0,'original raw projection binding')
 need(publication['official_base_commit']==full['source_production_base']=='498f811f9965a30f074a9be12f818b81c9c5051f','published K source base')
 need(publication['main_sha256']==MAIN_SHA and sha((repo/MAIN).read_bytes())==MAIN_SHA,'exact production Main')
 need(publication['published_cap_preserved_sha256']==CAP_SHA and sha((repo/'client/UI/SourceUiResourceAssets.cs').read_bytes())==CAP_SHA,'published cap preserved')
 need(full['status']=='COMPLETE_CLIENT_COMPILE_ONLY_ACCEPTED' and full['stage_exits']==[0,0] and full['guard_exit']==full['outer_exit']==full['warnings']==full['errors']==0,'actual fullClient stages')
 need(full['source_inputs']==1865 and full['changed_inputs']==1 and full['unchanged_inputs']==1864 and publication['changed_inputs']==[MAIN],'single changed input')
 need(full['Client_compile_documents']==1532 and full['Client_generated_documents']==2480 and full['all_raw_script_registrations']==388,'full Client closure')
 need(len(full['projects'])==len(meta['assemblies'])==4,'four raw PE/PDB pairs')
 for a,b in zip(full['projects'],meta['assemblies']):
  need(all(a[k]==b[k] for k in ['name','mvid','source_documents','generated_documents']),'matching raw project identity')
  need(all(len(a[k]['sha256'])==64 and a[k]['bytes']>0 for k in ['dll','pdb']),'PE/PDB identities')
 need(full['projects'][0]['mvid']==MVID and full['projects'][0]['dll']['sha256']=='3cfcdc0fd71f76e2aac58a71de5b63820f30f69cdf959b4e9e70886bda2ff658' and full['projects'][0]['pdb']['sha256']=='a3163416024472af2defd97e12de617929b97bb9c2bcad9682da58f5f4e0482e','actual Client identity')
 need(full['raw_metadata']==meta['original_metadata'],'raw metadata report binding')
 need(full['held_receipt']==dict(release_ready=True,lock_held_at_receipt=True,lock_released=False,lock_file_closed=False),'honest held receipt')
 terminal=full['actual_terminal'];need(terminal['status']=='NPC_READ_ENTRY_FULL_CLIENT_COMPILED_NOT_EXECUTED' and terminal['receipt_sha256']==full['receipt']['sha256'] and terminal['lock_released'] is True and terminal['lock_file_closed'] is True,'actual terminal release')
 need(type(terminal['final_pre_release_seconds']) in (int,float) and full['recorded_elapsed_seconds']<=terminal['final_pre_release_seconds']==full['actual_final_pre_release_seconds']<300,'final deadline gate')
 need(full['peak_owned_plus_supervisor_rss_bytes']<=int(5.5*1024**3) and full['allocated_output_at_outer']<=512*1024**2,'bounded resource observation')
 need(full['recorded_cleanup']==dict(historical_identity_count=6,all_original_starts_gone_including_zombies=True,independent_global_empty_scans=3,independent_flock_reacquired_released_closed=True),'independent full cleanup')
 bindings=meta['selected_method_bindings'];wanted={(NAME,'_Process'),(NAME,'ReadNpc'),('Jianxia2.Client.Business.NewConfiguredNpcReadExpiryNotice','TryExpire'),('Jianxia2.Client.Business.NewConfiguredNpcReadExpiryNotice','ForExpired'),('Jianxia2.Client.UI.SourceUiResourceAssets','Read'),('Jianxia2.Client.UI.SourceUiResourceAssets','ReadJson'),('Jianxia2.Client.UI.SourceUiResourceAssets','Ensure'),('Jianxia2.Client.World.AssetFile','Validate')}
 need(len(bindings)==8 and {(r['type'],r['method']) for r in bindings}==wanted,'eight real method bindings')
 selected={r['path']:r for a in meta['assemblies'] for r in a['selected_source_documents']}
 for row in bindings:
  need(type(row['rid']) is int and row['rid']>0 and not Path(row['source']).is_absolute(),'method identity and source path')
  need(sha((repo/row['source']).read_bytes())==row['sha256']==selected[row['source']]['sha256']==selected[row['source']]['recorded_checksum'],'method/PDB/current source checksum')
 need(meta['method_body_and_concrete_pdb_checked_by_bound_gate'] is True,'bound MethodDef body/PDB gate')
 scripts=meta['all_raw_script_paths'];need(len(scripts)==388 and scripts['Jianxia2.Client.Main']=='res://Main.cs' and NAME not in scripts and meta['production_type_has_scriptpath'] is False,'distinct production and registered Main')
 stop=meta['six_Stop_methods'];need(stop['mvid']==MVID and len(stop['methods'])==6 and all(r['rva']>0 for r in stop['methods'].values()),'six retained Stop method bodies')
 tasks=meta['actual_task_argument_summaries'];need(len(tasks)==4 and all(t['OS_temporary_rsp_captured'] is False for t in tasks),'task arguments not OS rsp capture')
 need(meta['native_assembly_loaded_by_reader'] is False and full['new_native_or_Main_UI_Auth_Directory_Store_Host_socket_execution'] is False and full['AcceptNpc_candidate_included'] is False and publication['acceptnpc_candidate_included'] is False,'unexpanded compile-only scope')
 need(len(logs['logs'])==2 and {'offline-restore-client-project-graph.log','real-client-build-only.log'}=={l['name'] for l in logs['logs']},'two full logs')
 build=next(l for l in logs['logs'] if l['name']=='real-client-build-only.log');need('Build succeeded.' in build['text'] and '0 Warning(s)' in build['text'] and '0 Error(s)' in build['text'],'actual clean build log')
 need(all(len(l['original']['sha256'])==64 and l['original']['bytes']>0 for l in logs['logs']),'original log identity')
 for item in [cpu,full,meta,logs,publication]:
  text=json.dumps(item);markers=['/'+name+'/' for name in ['workspace','tmp','home']]+['file'+':'+'//'];need(not any(x in text for x in markers),'no private host paths')
 if not allow_pending:
  review=full['independent_actual_review'];need(isinstance(review,dict) and len(review['sha256'])==64 and review['bytes']>0 and publication['fullclient_review_pending'] is False,'independent actual review complete')
 return dict(status='READNPC_CPU5_AND_FULLCLIENT_SOURCE_EVIDENCE_CONSISTENT',controlled_CPU_cases=5,Client_source_documents=1532,Client_generated_documents=2480,raw_script_registrations=388,independent_review_pending=full['independent_actual_review'] is None,source_contract=source,SDK_executed=False,gameplay_acceptance=False)

if __name__=='__main__':
 here=Path(__file__).resolve().parent;p=argparse.ArgumentParser();p.add_argument('--repo',type=Path,default=here.parent.parent);p.add_argument('--allow-review-pending',action='store_true');a=p.parse_args()
 print(json.dumps(verify(a.repo,here,a.allow_review_pending),indent=2))

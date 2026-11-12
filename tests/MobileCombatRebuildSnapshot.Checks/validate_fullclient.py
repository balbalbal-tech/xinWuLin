"""Read retained compile-only summaries. No build, CLR, lock, socket or writes.
This checks projection consistency; raw PE/PDB proof is separately hash-bound.
"""
from pathlib import Path
import hashlib,json
T=Path(__file__).resolve().parent
def validate(actual,metadata,logs,repo):
    checks=[]
    def need(value,label):
        assert value,label
        checks.append(label)
    a,m=actual,metadata
    need(a['status']=='COMPLETE_CLIENT_COMPILE_ONLY_ACCEPTED','accepted compile-only status')
    need(a['stage_exits']==[0,0] and a['guard_exit']==a['outer_exit']==0,'actual four exits')
    need(a['warnings']==a['errors']==0,'zero warnings errors')
    need((a['source_inputs'],a['unchanged_inputs_relative_to_verified_NPC'],a['changed_inputs_relative_to_verified_NPC'])==(1865,1864,1),'one change from verified NPC candidate')
    need((a['Client_compile_documents'],a['Client_required_sources'],a['Client_additional_SDK_compile_sources'],a['Client_generated_documents'])==(1532,1529,3,2480),'required SDK and generator counts distinct')
    b=a['integration_base']
    need(b['kind']=='VERIFIED_NPC_CANDIDATE_PLUS_REBUILD_CACHE_NOT_A_REMOTE_CLAIM' and b['current_remote_equivalence_claim'] is False,'no current remote claim')
    need(b['tested_NPC_Main_sha256']=='258768df79a2aee4ed5713107d0dda001cb6a07e3a5d3de2e91b4240a0dc2b71' and b['tested_cap_sha256']=='3cc9dbde3c11d33d4699c19ea651a621f17d7765762696087911c2e440423dc5','tested NPC and cap fixed')
    need(b['publication_base_commit'] is None and b['publication_relation_status']=='PENDING_COORDINATOR_FIXED_REMOTE_RELATION','publication dependency remains explicit')
    need(0<=a['recorded_elapsed_seconds']<=a['actual_final_pre_release_seconds']<=a['limits']['wall_seconds']==300,'actual final clock not receipt snapshot')
    need(a['actual_final_pre_release_seconds']==a['actual_terminal']['final_pre_release_seconds'],'terminal actual time')
    need(a['held_receipt']==dict(release_ready=True,lock_held_at_receipt=True,lock_released=False,lock_file_closed=False),'honest held receipt')
    need(a['actual_terminal']['lock_released'] is True and a['actual_terminal']['lock_file_closed'] is True and a['actual_terminal']['receipt_sha256']==a['receipt']['sha256'],'actual release and close')
    need(a['peak_owned_plus_supervisor_rss_bytes']<=a['limits']['max_rss_bytes'] and max(a['sampled_max_allocated_output_bytes'],a['allocated_output_at_receipt'],a['allocated_output_at_outer'])<=a['limits']['max_output_bytes'],'sampled and terminal allocations bounded separately')
    need(a['recorded_cleanup']==dict(historical_identity_count=6,all_original_starts_gone_including_zombies=True,independent_global_empty_scans=3,independent_flock_reacquired_released_closed=True),'independent whole history cleanup')
    need(a['strict_allocation']['fixed_created_roots']==16 and a['strict_allocation']['stopped_double_inventory_accepted'] is True and a['strict_allocation']['vanished_observations']==0,'strict allocation actual scope')
    need(a['runtime_boundaries']==dict(loaded=False,Client_Main=False,engine=False,network=False,Auth_Directory_Store=False,original_game_equivalence=False,controlled_26_scope_expanded=False),'compile does not prove runtime')
    review=a['independent_actual_review']
    need(review['verdict']=='ACCEPT_COMPILE_ONLY' and len(review['sha256'])==len(review['result_sha256'])==64,'actual independent review')
    projects={x['name']:x for x in a['projects']};summaries={x['name']:x for x in m['assemblies']}
    need(set(projects)==set(summaries)=={'Jianxia2.Client','Jianxia2.Shared','MobileWorldProtocol','MobileAttributeProtocol'},'four new project identities')
    need(len({x['mvid'] for x in projects.values()})==4,'four distinct MVIDs')
    for name,p in projects.items():
        s=summaries[name]
        need(all(p[k]==s[k] for k in ['name','mvid','source_documents','generated_documents']),'matching metadata '+name)
    client=projects['Jianxia2.Client'];c=m['rebuild_component'];source='client/Business/BusinessMain.MobileCombatRebuild.cs'
    digest=hashlib.sha256((repo/source).read_bytes()).hexdigest()
    need(digest==c['source_sha256']=='27ad9af7ca91e36f3720c5351dc65f4864cb14e815078dc5557469e2fc970e02','exact full candidate partial')
    need(c['type']=='Jianxia2.Client.Business.BusinessMain' and c['source']==source and c['field_present'] is True and c['field_name']=='_mobileCombatRebuildRenderedState','actual component and new field')
    need(c['mvid']==client['mvid'] and c['dll_sha256']==client['dll']['sha256'] and c['pdb_sha256']==client['pdb']['sha256'],'component is new full Client not managed fixture')
    names={'MobileCombatCorpseCurrent','CloseMobileCombatRebuild','OpenMobileCombatRebuild','ProcessMobileCombatRebuild','RenderMobileCombatRebuild','MobileCombatRebuildGeneration'}
    need(len(c['methods'])==6 and {x['name'] for x in c['methods']}==names and all(x['rva']>0 and x['document']==source and x['source_sha256']==digest for x in c['methods']),'six actual method whole-source bindings')
    need(c['loaded'] is c['method_called'] is False and c['whole_graph_gate_separately_required'] is True,'component gate is additive not execution')
    docs={x['path']:x for x in summaries['Jianxia2.Client']['selected_source_documents']}
    need(len(docs)==9 and source in docs and all(x['recorded_algorithm']=='SHA256' and x['recorded_checksum']==x['sha256'] for x in docs.values()),'nine selected whole-source documents')
    need(docs[source]['sha256']==digest and docs['client/Business/New_ConfiguredWorldMain.cs']['sha256']==b['tested_NPC_Main_sha256'] and docs['client/UI/SourceUiResourceAssets.cs']['sha256']==b['tested_cap_sha256'],'selected production source relation')
    methods=m['method_evidence'];base=methods['main_and_helper'];stop=methods['stop_regression']
    need(len(base)==8 and len({(x['type'],x['method']) for x in base})==8 and all(x['source'] in docs and x['sha256']==docs[x['source']]['sha256'] for x in base),'eight inherited bindings retained')
    need(len(stop['methods'])==6 and all(x['rva']>0 for x in stop['methods'].values()) and stop['mvid']==client['mvid'] and stop['dll_sha256']==client['dll']['sha256'],'six inherited Stop methods retained')
    need(len(stop['script_paths'])==a['all_raw_script_registrations']==388 and stop['script_paths']['Jianxia2.Client.Main']=='res://Main.cs' and 'Jianxia2.Client.Business.NewConfiguredWorldMain' not in stop['script_paths'],'real Main versus non-ScriptPath type')
    need(m['original_metadata']==a['raw_metadata'] and m['full_graph_verified_by_original_outer'] is True and m['task_arguments_not_OS_response_file_capture'] is True,'raw proof provenance and argument boundary')
    task={x['project']:x for x in m['task_reported_argument_summary']}
    need(set(task)==set(projects) and task['Jianxia2.Client']['source_count']==1532 and task['Jianxia2.Client']['analyzer_count']==9,'four actual compiler task summaries')
    text={x['name']:x for x in logs['logs']}
    need(set(text)=={'offline-restore-client-project-graph.log','real-client-build-only.log'},'both actual logs retained')
    need(sum(x['original']['bytes'] for x in text.values())==a['original_log_bytes']==1465,'nonempty actual log sizes')
    need('0 Warning(s)' in text['real-client-build-only.log']['text'] and '0 Error(s)' in text['real-client-build-only.log']['text'] and 'Time Elapsed 00:01:49.81' in text['real-client-build-only.log']['text'],'original build text and timing')
    need(('/'+'workspace/') not in json.dumps([a,m,logs]) and '/home/' not in json.dumps([a,m,logs]),'no private host paths')
    return checks
if __name__=='__main__':
    result=validate(*[json.loads((T/n).read_text()) for n in ['FULLCLIENT-ACTUAL.json','FULLCLIENT-METADATA.json','FULLCLIENT-LOGS.json']],T.parent.parent)
    print('PASS '+str(len(result))+' retained full Client projection checks; no compiler or runtime execution; NPC publication relation still pending')

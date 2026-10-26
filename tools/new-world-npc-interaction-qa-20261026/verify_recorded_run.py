#!/usr/bin/env python3
"""Read-only archived NPC QA verification. Optional --workspace replays pinned real source/native audit.
Starts no engine/listener; reads no save or capability token; installs/downloads nothing.
"""
from pathlib import Path
import argparse,gzip,hashlib,itertools,json,os,subprocess,tempfile,zlib
Q='new-world-npc-interaction-qa-20261026'
def bounded(path,limit=64*1024*1024):
 p=Path(path).absolute();assert p.is_file() and p.stat().st_size<=limit
 assert not any(q.is_symlink() for q in (p,*p.parents)),('symlink_refused',str(p))
 raw=p.read_bytes()
 if p.suffix=='.gz':
  z=zlib.decompressobj(16+zlib.MAX_WBITS);value=z.decompress(raw,limit+1)
  assert len(value)<=limit and z.eof and not z.unused_data and not z.unconsumed_tail,'gzip_budget_or_shape'
  return value
 return raw
def sha(path):return hashlib.sha256(bounded(path)).hexdigest()
def load(path):return json.loads(bounded(path))
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--workspace',type=Path);a=ap.parse_args();tool=Path(__file__).absolute().parent;docs=tool.parents[1]/'docs'/Q;run=docs/'passed-run';errors=[]
 def need(ok,name):
  if not ok:errors.append(name)
 p=load(run/'pointer-result.json.gz');plan=load(tool/'qa/plan.json');receipt=load(run/'process-result.json');audit=load(run/'runtime-audit.json');negative=load(run/'raw-tcp-negatives.json');full=bounded(run/'wire.jsonl.gz');engine=bounded(run/'wire-engine.jsonl.gz');wire=[json.loads(x) for x in full.splitlines()];ew=[json.loads(x) for x in engine.splitlines()]
 need(full.startswith(engine),'engine_prefix_exact_before_adversarial_phase')
 need(receipt['status']=='PASS_READONLY_NPC_INTERACTION_NOT_QUEST_COMPLETION' and all(receipt[k]==0 for k in ['engineExit','syntaxCheckExit','runtimeAuditExit','rawTcpNegativeExit']) and receipt['frozenInputsUnchanged'] and receipt['allOwnedProcessesStopped'],'process_receipt')
 need(receipt['beforeTaskInventoryProjection']==receipt['afterTaskInventoryProjection'] and receipt['taskInventoryProjectionUnchanged'],'readonly_save_projection')
 need(p['status']=='PASS_PENDING_OFFLINE_AUDIT_AND_RAW_TCP_NEGATIVES' and p['maps']==[25,1] and len(p['checks'])==5562 and all(c['passed'] for c in p['checks']),'actual_probe_checks')
 need(p['planSha256']==sha(tool/'qa/plan.json'),'exact_plan_binding')
 names={c['name'] for c in p['checks']}
 required={'late_npc_response_cannot_steal_map_ui','pending_escape_old_response_cannot_reopen','expired_read_rejected_panel_closed','read_expiry_same_live_transport_not_disconnect','consumed_read_old_button_cannot_restart','disconnect_retires_menu','new_connection_has_new_owner_no_old_menu','late_old_map_read_cannot_reopen_after_travel','function_only_npc_no_fabricated_quest','unrelated_source_npc_has_no_invented_choices'}
 need(required<=names,'actual_lifecycle_and_source_cases')
 need(len(p['clicks'])==101 and len(p['npcClicks'])==10 and len(p['uiMouseClicks'])==14 and p['realMouseWheelEvents']==p['realMouseWheelReleases']==14,'real_normal_mouse_counts')
 need(all(x['buttonPath']==x['hoveredPath'] for x in p['uiMouseClicks']),'real_gui_hover_target')
 pages={int(r['page']) for r in p['uiResults'] if r['choiceKey']=='quest:662:publisher'};need(pages=={0,1,2},'source_publisher_three_pages')
 need(any(r['choiceKey']=='quest:661:verifier' for r in p['uiResults']) and any(r['choiceKey']=='function:821' for r in p['uiResults']) and all(r['sourceLinesMatch'] and r['executionDisabled'] for r in p['uiResults']),'verifier_function_exact_source_readonly')
 for group in itertools.groupby(p['samples'],lambda r:(r['mapId'],r['heroInstanceId'])):
  rows=list(group[1]);need(all(b['frame']==a['frame']+1 for a,b in zip(rows,rows[1:])),'every_render_frame_observed')
 need(audit['status']=='PASS' and audit['errorCount']==0 and audit['serverCount']==635 and audit['renderCount']==4665 and audit['renderSegments']==4662 and audit['acceptedRoutes']==102,'actual_geometry_receipt')
 need(not audit['navigationRulesRelaxed'] and audit['representationalSegments']==audit['representationalBoundarySamples']==0,'strict_native_segments_no_allowance_used')
 need(negative['status']=='PASS_EXPLICIT_RAW_TCP_NEGATIVES_NOT_UI' and len(negative['checks'])==20 and all(c['passed'] for c in negative['checks']),'separate_raw_tcp_twenty_checks')
 tokens=0
 def redact(value):
  nonlocal tokens
  if isinstance(value,dict):
   for k,v in value.items():
    if k.casefold() in {'accesstoken','menutoken','interactiontoken','readtoken'}:
     tokens+=1;need(v=='[REDACTED]','no_raw_capability_token')
     if value.get(k+'Present'):need(str(value.get(k+'Alias','')).startswith('token:') and len(value[k+'Alias'])==70,'stable_irreversible_token_alias')
    else:redact(v)
  elif isinstance(value,list):
   for x in value:redact(x)
 for row in wire:redact(row['payload'])
 need(tokens>0,'token_redaction_observed')
 travels=[r['payload']['portalKey'] for r in ew if r['direction']=='c2s' and r['opcode']==63004];need(travels==['NEW-guide:25:1'],'normal_guide_25_to_1')
 results=[r for r in wire if r['direction']=='s2c' and r['opcode']==63010];aliases=[r['payload']['menuTokenAlias'] for r in results];need(len(aliases)==len(set(aliases)),'accepted_response_capabilities_rotate')
 need(all(not r['payload']['executionEnabled'] and r['payload']['executionStatus']=='unsupported-read-only' and r['payload']['sourceSha256']==plan['sourceGzipSha256'] for r in results),'all_results_exact_source_and_nonexecuting')
 warnings=[]
 for name in ['engine.log','host.log','syntax-check.log']:
  lines=bounded(run/name).decode().splitlines();need(not any(s.startswith(('ERROR:','SCRIPT ERROR:','Traceback (')) for s in lines),'no_runtime_errors:'+name);warnings += [s for s in lines if s.startswith('WARNING:')]
 need(len(warnings)==1 and warnings[0].startswith('WARNING: NEW 世界未就绪：连接已断开'),'only_expected_disconnect_warning')
 events=[json.loads(x) for x in bounded(run/'transport-events.jsonl').splitlines()];holds=[e for e in events if e['event']=='held'];need(len(holds)==4 and all(e['scope']=='one_application_frame_only_other_traffic_unblocked' for e in holds),'app_only_delay_scope')
 replay=False
 if a.workspace:
  root=a.workspace.absolute();dll=root/Q/'pure/bin/Release/net8.0/NpcRuntimeAudit.dll';need(sha(dll)=='48d7281a2eb35f1d290bccacef973a38c200971dab10f3e3d2f8f6e10a27e673','pinned_auditor_binary')
  need(sha(root/Q/'pure/bin/Release/net8.0/Jianxia2.Shared.dll')=='c5416b690fc0feeec9d3fc67deb63b377aee7a119e32944c369d5b6151583a8e','pinned_final_shared')
  assert not errors,errors
  with tempfile.TemporaryDirectory(prefix='npc-qa-readonly-replay-') as tmp:
   tp=Path(tmp);(tp/'pointer.json').write_bytes(bounded(run/'pointer-result.json.gz'));(tp/'wire.jsonl').write_bytes(engine)
   with (tp/'output.json').open('wb') as log:
    process=subprocess.run([str(root/'recovery-20261024/sdk/dotnet'),str(dll),str(root),'audit',str(tp/'pointer.json'),str(tp/'wire.jsonl')],stdout=log,stderr=subprocess.STDOUT,timeout=60,env={**os.environ,'DOTNET_ROOT':str(root/'recovery-20261024/sdk')})
   output=load(tp/'output.json');replay=process.returncode==0 and output==audit;need(replay,'independent_actual_source_geometry_replay_matches')
 result={'status':'PASS' if not errors else 'FAIL','scope':'READONLY_SOURCE_NPC_INTERACTION_NOT_QUEST_COMPLETION','actualRun':'20261026T164854Z','checks':5562,'groundClicks':101,'npcClicks':10,'uiClicks':14,'pairedWheelNotches':14,'rawTcpChecks':20,'sourceTextAndAuthorityAudit':audit,'independentGeometryReplay':replay,'replayRequested':bool(a.workspace),'allTokensIrreversiblyAliased':True,'tokenFieldsChecked':tokens,'taskTransitions':0,'rewardWrites':0,'inventoryProjectionUnchanged':True,'expectedDisconnectWarnings':warnings,'originalTaskExecutionRecovered':False,'gpuPixelsVerified':False,'physicalMouseHardwareVerified':False,'engineStartedByVerifier':False,'listenersStartedByVerifier':False,'savesOrTokensReadByVerifier':False,'errors':errors}
 print(json.dumps(result,ensure_ascii=False,indent=2));return bool(errors)
if __name__=='__main__':raise SystemExit(main())

#!/usr/bin/env python3
"""Portable semantic negatives after rehashing outer inventory; no game execution."""
import copy,gzip,hashlib,json,shutil,sys,tempfile
from pathlib import Path
from evidence_io import read_bytes, verify_item, mutate_json
from verify_recorded_run import verify,NAME
root=Path(sys.argv[1]);checks=[]
def run(name,change=None):
 with tempfile.TemporaryDirectory(prefix='combat-packet-check-') as temp:
  target=Path(temp)/'relocated';shutil.copytree(root,target)
  import evidence_io
  evidence_io.BRIDGE_SHA256=hashlib.sha256((target/evidence_io.BRIDGE).read_bytes()).hexdigest()
  if change:change(target)
  try:verify(target);passed=change is None
  except (AssertionError,KeyError,ValueError,TypeError):passed=change is not None
  checks.append({'name':name,'passed':passed})
def change_json(root,relative,mutate):
 mutate_json(root,relative,mutate,root/'docs'/NAME/'evidence-inventory.json')
pointer='docs/'+NAME+'/full-run/fresh/pointer-result.json.gz'
wire='docs/'+NAME+'/full-run/fresh/wire.jsonl.gz'
def first(rows,op,pred=lambda p:True):return next(x for x in rows if x['opcode']==op and pred(x['payload']))
run('relocated_baseline_pass')
run('plaintext_capability_rehashed_rejected',lambda r:change_json(r,wire,lambda rows:first(rows,63022)['payload'].update(token='SYNTHETIC_PRIVATE_CAPABILITY_NEVER_EXPORT')))
run('reward651_rehashed_rejected',lambda r:change_json(r,wire,lambda rows:first(rows,63023,lambda p:p.get('receipt') and p['receipt']['experienceDelta']==650)['payload']['receipt'].update(experienceDelta=651)))
run('forged_health_rehashed_rejected',lambda r:change_json(r,wire,lambda rows:first(rows,63029,lambda p:len(p['rows'])>0)['payload']['rows'][0].update(hp=99)))
run('missing_map_rehashed_rejected',lambda r:change_json(r,pointer,lambda v:v['all31MapObservations'].pop()))
run('missing_source_npc_rehashed_rejected',lambda r:change_json(r,pointer,lambda v:v['all31MapObservations'][0]['actorEntityIds'].pop()))
run('readonly_wrong_id_rehashed_rejected',lambda r:change_json(r,pointer,lambda v:v['all31MapObservations'][0]['readonlyEntityIds'].__setitem__(0,100013512.5)))
run('readonly_has_health_rehashed_rejected',lambda r:change_json(r,pointer,lambda v:v['all31MapObservations'][0]['readonlyObservations'][0].update(hasHealthNode=True)))
run('readonly_empty_reason_rehashed_rejected',lambda r:change_json(r,pointer,lambda v:v['all31MapObservations'][0]['readonlyObservations'][0].update(readonlyReason='')))
run('transition_missed_rehashed_rejected',lambda r:change_json(r,pointer,lambda v:v['all31TransitionGroundInput'][0].update(status='NOT_OBSERVED')))
run('restart_not_real_rehashed_rejected',lambda r:change_json(r,'docs/'+NAME+'/full-run/process-result.json',lambda v:v['hostRestarts'][0].update(previousProcessExitedBeforeRestart=False)))
run('actual_pose_missing_rehashed_rejected',lambda r:change_json(r,pointer,lambda v:v.update(motionPoseSamples=[])))
run('facing_metadata_only_rehashed_rejected',lambda r:change_json(r,pointer,lambda v:v['motionFacingObservations'][0].update(parentBasis=[[0,0,0],[0,0,0],[0,0,0]])))
run('true_finish_missing_rehashed_rejected',lambda r:change_json(r,pointer,lambda v:v.update(motionAnimationFinishedEvents=[])))
run('finish_hidden_at_signal_rehashed_rejected',lambda r:change_json(r,pointer,lambda v:[x.update(actorVisibleAtSignal=False) for x in v['motionAnimationFinishedEvents']] ))
run('finish_wrong_life_rehashed_rejected',lambda r:change_json(r,pointer,lambda v:[x.update(motionLife='wrong:entity:life') for x in v['motionAnimationFinishedEvents']] ))
run('cooldown_scope_error_is_not_cooldown',lambda r:change_json(r,pointer,lambda v:v['motionCooldownNegativeTiming'][0]['result'].update(code='Rejected:scope')))
run('cooldown_request_mismatch_rejected',lambda r:change_json(r,pointer,lambda v:v['motionCooldownNegativeTiming'][0]['result'].update(requestSequence=999999)))
run('cooldown_late_window_rejected',lambda r:change_json(r,pointer,lambda v:v['motionCooldownNegativeTiming'][0]['negativeRequest'].update(seconds=9999)))
run('unsettled_root_baseline_rejected',lambda r:change_json(r,pointer,lambda v:v['motionQuiescentBaselines'][0].update(renderServerError=.004)))
run('native_geometry_error_rehashed_rejected',lambda r:change_json(r,'docs/'+NAME+'/independent/new-world-all31-source-motion-independent-review-20261026/native-fresh.json',lambda v:v.update(errorCount=1)))
result={'status':'PASS' if all(x['passed'] for x in checks) else 'FAIL','checks':checks,'gameOrServerStarted':False,'syntheticSecretsPersistedInDeliverable':False};print(json.dumps(result,indent=2));sys.exit(0 if result['status']=='PASS' else 1)

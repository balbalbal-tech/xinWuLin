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
wire='docs/'+NAME+'/passed-run/fresh/wire.jsonl.gz'
def first(rows,op,pred=lambda p:True):return next(x for x in rows if x['opcode']==op and pred(x['payload']))
run('relocated_baseline_pass')
run('plaintext_capability_even_with_outer_rehash_rejected',lambda r:change_json(r,wire,lambda rows:first(rows,63022)['payload'].update(token='SYNTHETIC_PRIVATE_CAPABILITY_NEVER_EXPORT')))
run('reward651_even_with_outer_rehash_rejected',lambda r:change_json(r,wire,lambda rows:first(rows,63023,lambda p:p.get('receipt') and p['receipt']['experienceDelta']==650)['payload']['receipt'].update(experienceDelta=651)))
run('forged_health_even_with_outer_rehash_rejected',lambda r:change_json(r,wire,lambda rows:first(rows,63018)['payload']['rows'][0].update(hp=99)))
run('failed_pointer_check_even_with_outer_rehash_rejected',lambda r:change_json(r,'docs/'+NAME+'/passed-run/fresh/pointer-result.json.gz',lambda v:v['checks'][0].update(passed=False)))
run('restart_not_real_even_with_outer_rehash_rejected',lambda r:change_json(r,'docs/'+NAME+'/passed-run/process-result.json',lambda v:v['hostRestarts'][0].update(previousProcessExitedBeforeRestart=False)))
run('hidden_NEW_caption_even_with_outer_rehash_rejected',lambda r:change_json(r,'docs/'+NAME+'/passed-run/fresh/pointer-result.json.gz',lambda v:v['guideExploreCaptionObservations'][0].update(visible=False)))
run('changed_NEW_notice_even_with_outer_rehash_rejected',lambda r:change_json(r,'docs/'+NAME+'/passed-run/fresh/pointer-result.json.gz',lambda v:v['guideReplacementNoticeObservations'][0].update(text='原剧情已恢复')))
pointer='docs/'+NAME+'/passed-run/fresh/pointer-result.json.gz'
run('missing_actual_finished_events_rejected',lambda r:change_json(r,pointer,lambda v:v.update(motionAnimationFinishedEvents=[])))
run('finished_after_hidden_rejected',lambda r:change_json(r,pointer,lambda v:[e.update(actorVisibleAtSignal=False) for e in v['motionAnimationFinishedEvents'] if e.get('clip','').endswith('death')]))
run('pose_corruption_rejected',lambda r:change_json(r,pointer,lambda v:v['motionPoseSamples'].clear()))
result={'status':'PASS' if all(x['passed'] for x in checks) else 'FAIL','checks':checks,'gameOrServerStarted':False,'syntheticSecretsPersistedInDeliverable':False};print(json.dumps(result,indent=2));sys.exit(0 if result['status']=='PASS' else 1)

#!/usr/bin/env python3
"""Actual existing Host-loop regression only; never starts listener/engine, no quest seeding."""
import argparse,json,math,time,uuid
from pathlib import Path
from raw_tcp_guide1203 import GuideClient
from quest1201_tcp_primitives import Redactor
Q=Path(__file__).resolve().parent

def distance(position,target):return math.hypot(position['x']-target['x'],position['z']-target['z'])
def main():
 p=argparse.ArgumentParser();p.add_argument('--execute',action='store_true');p.add_argument('--phase',choices=['fresh','reopened'],default='fresh');p.add_argument('--expect-fresh',type=Path);p.add_argument('--port',type=int,default=19172);p.add_argument('--token-file',type=Path);p.add_argument('--out',type=Path);p.add_argument('--registry-file',type=Path,default=Q.parent/'new-world-authoritative-combat-core-20261026/config/monster1087-registry.v1.json');a=p.parse_args()
 if not a.execute:print(json.dumps({'status':'PREPARED_HOST_LOOP_MOVEMENT_READ_CANCEL_PROBE','engineStarted':False,'listenersStarted':False}));return 0
 assert a.out and a.token_file and a.port not in (9007,9008);a.out.mkdir(parents=True,exist_ok=False);checks=[];c=None
 def check(name,okay,**detail):checks.append({'name':name,'passed':bool(okay),**detail});assert okay,name
 try:
  with (a.out/'wire.jsonl').open('w') as log:
   redactor=Redactor();c=GuideClient(a,log,redactor)
   if a.phase=='reopened':
    assert a.expect_fresh;prior=json.loads(a.expect_fresh.read_text());assert prior['status']=='PASS_ACTUAL_HOST_LOOP_READ_CANCEL_DONT_STOP_MOVE'
    check('actual_restart_preserves_final_pose',distance(c.position,prior['finalPosition'])<.000001 and c.position['revision']>prior['finalPosition']['revision'] and c.join['guideConnectionGeneration']>prior['serverConnectionGeneration'])
    _,read=c.guide('Read');check('reopened_no_progress_or_receipt',read['accepted'] and read['view']['phase']=='NotAccepted' and read['view']['totalExperience']==0 and read['receipt'] is None and read['prompt'] is None)
    result={'status':'PASS_ACTUAL_HOST_RESTART_PRESERVED_MOVEMENT_POSE','checks':checks,'finalPosition':dict(c.position),'serverConnectionGeneration':c.join['guideConnectionGeneration'],'engineStarted':False,'listenersStarted':False}
   else:
    check('fresh_entry_required',distance(c.position,{'x':61.86667251586914,'z':-40.533334732055664})<.001)
    points=json.loads((Q/'qa/plan.json').read_text())['map1']['entryToPublisher'][:4]
    for operation,target in zip(('Read','Cancel','Open','Confirm'),points):
     before=dict(c.position);c.send(63002,dict(mapEpoch=before['mapEpoch'],revision=before['revision'],targetX=target['x'],targetZ=target['z']));deadline=time.monotonic()+6;middle=None
     while time.monotonic()<deadline:
      op,_=c.receive()
      if op==63003 and c.position['revision']==before['revision']+1 and distance(c.position,before)>.02 and distance(c.position,target)>.05:middle=dict(c.position);break
     check(operation+'_issued_during_real_inflight_move',middle is not None,position=middle)
     _,reply=c.guide(operation,token=str(uuid.UUID(int=1)) if operation=='Confirm' else str(uuid.UUID(int=0)))
     if operation in ('Open','Confirm'):
      check(operation+'_far_source_range_rejected_no_receipt',not reply['accepted'] and reply['code']=='source_or_range' and reply['prompt'] is None and reply['receipt'] is None)
      stopped=dict(c.position);check(operation+'_stopped_before_target_same_revision',distance(stopped,target)>.05 and stopped['revision']==before['revision']+1)
      time.sleep(.35);_,read=c.guide('Read')
      check(operation+'_explicit_interaction_stays_stopped_authoritative_scope',read['accepted'] and read['worldRevision']==stopped['revision'] and distance(c.position,stopped)<.000001 and read['view']['phase']=='NotAccepted' and read['view']['totalExperience']==0)
      continue
     check(operation+'_no_capability_no_receipt',reply['accepted'] and reply['prompt'] is None and reply['receipt'] is None and reply['view']['phase']=='NotAccepted' and reply['view']['totalExperience']==0)
     deadline=time.monotonic()+6;old=c.sock.gettimeout()
     try:
      while distance(c.position,target)>=.001 and time.monotonic()<deadline:
       c.sock.settimeout(max(.1,deadline-time.monotonic()));c.receive()
     finally:c.sock.settimeout(old)
     check(operation+'_same_move_arrives_without_second_move',distance(c.position,target)<.001 and c.position['revision']==before['revision']+1,position=dict(c.position),target={k:target[k] for k in ('x','z')})
    final_position=dict(c.position);generation=c.join['guideConnectionGeneration'];c.close();c=GuideClient(a,log,redactor)
    check('normal_reconnect_retains_final_pose',distance(c.position,final_position)<.000001 and c.position['revision']>final_position['revision'] and c.join['guideConnectionGeneration']>generation)
    _,read=c.guide('Read');check('reconnected_read_no_quest_commit',read['accepted'] and read['view']['phase']=='NotAccepted' and read['view']['totalExperience']==0 and read['receipt'] is None and read['prompt'] is None)
    result={'status':'PASS_ACTUAL_HOST_LOOP_READ_CANCEL_DONT_STOP_MOVE','checks':checks,'engineStarted':False,'listenersStarted':False,'questCommitsObserved':0,'finalPosition':dict(c.position),'serverConnectionGeneration':c.join['guideConnectionGeneration']}
 except Exception as e:result={'status':'FAIL','checks':checks,'errorType':type(e).__name__,'error':str(e) if isinstance(e,AssertionError) else 'transport_or_arrival_timeout','engineStarted':False,'listenersStarted':False}
 finally:
  if c:c.close()
 (a.out/'result.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,indent=2));return result['status']=='FAIL'
if __name__=='__main__':raise SystemExit(main())

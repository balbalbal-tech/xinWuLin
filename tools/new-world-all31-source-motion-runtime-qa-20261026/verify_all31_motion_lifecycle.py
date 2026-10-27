"""Actual same-string-life AnimationPlayer finish signal must precede natural hide."""
from source_pose_math import need
from replay_all31_motion_poses import correlate
OWNER=('session','actorInstanceId','request','motionLife','motionGeneration','motionMapId','motionRuntimeMapId','motionCombatInstanceId','motionCheckpoint','motionMapEpoch','motionConnection')
def verify(report,wire_rows):
 commits,_,complete,_=correlate(list(wire_rows));samples=report['motionPoseSamples'];events=report.get('motionAnimationFinishedEvents',[]);out=[]
 for entity in (100046423,100013349):
  rows=[s for s in samples if s['actorEntity']==entity and s['source']=='die_267' and not s['cancelled'] and s['dead']]
  shown=[s for s in rows if s['actorVisible'] and s['animation'].get('playing') and s['animation'].get('name','').split('/')[-1]=='death']
  hidden=[s for s in rows if not s['actorVisible'] and s.get('visibilityTransition')];need(len(shown)>=2 and hidden,'actual_natural_corpse_transition');first=hidden[0];a=first['animation'];need(not a.get('playing'),'hidden_while_clip_active')
  key=(first['session'],first['request']);need(key in commits,'hide_uncommitted_owner');c=commits[key];r=c['result'];req=c['request'];full=complete[(key[0],r['mapId'],r['mapEpoch'],r['combatInstanceId'],r['combatRevision'])];hp=full[1][entity]
  need(req['entityId']==entity and hp['hp']==0 and first['motionLife']==hp['lifeId'] and type(first['motionLife']) is str and first['motionGeneration']==hp['generation'],'death_zeroHP_producer_stringlife');need(first['motionMapId']==r['mapId'] and first['motionRuntimeMapId']==1000000+r['mapId'] and first['motionMapEpoch']==r['mapEpoch'] and first['motionCombatInstanceId']==r['combatInstanceId'] and first['motionCheckpoint']==r['checkpoint'],'death_exact_scope')
  matching=[e for e in events if e.get('event')=='animation_finished' and e.get('actorEntity')==entity and e.get('clip','').split('/')[-1]=='death' and all(e.get(k)==first.get(k) for k in OWNER) and e.get('playerInstanceId')==a.get('playerInstanceId') and e.get('source')=='die_267' and not e.get('cancelled') and e.get('deadAtSignal')]
  need(len(matching)==1,'unique_actual_full_owner_finish_signal');e=matching[0];need(e['actorVisibleAtSignal'] and e.get('playingAtSignal') is False,'finish_visible_and_no_new_active_clip');need(e['wireSeq']>=max(full[0],c['seq']),'finish_before_authority')
  need(e['observationOrder']<first['observationOrder'] and e['frame']<=first['frame'] and e['t']<=first['t'],'finish_must_precede_hide');need(e['runtimeTracks']==25 and abs(e['sourceClipLength']-1)<1e-5,'original_death_contract')
  owned=[s for s in shown if all(s.get(k)==first.get(k) for k in OWNER) and s['animation'].get('playerInstanceId')==a.get('playerInstanceId')];need(len(owned)>=2 and any(s['t']<e['t'] and s['observationOrder']<e['observationOrder'] for s in owned),'visible_same_owner_before_finish');need(all(abs(s['animation']['length']-e['sourceClipLength'])<1e-5 for s in owned),'clip_length_unchanged')
  if a.get('name','').split('/')[-1]=='death':need(a['position']>=e['sourceClipLength']-1e-5,'hide_before_clip_end')
  out.append({'entity':entity,'life':hp['lifeId'],'finishedEvent':e,'firstHiddenOrder':first['observationOrder'],'sameOwnerVisibleSamples':len(owned)})
 for name in ('unrelated_respawn_full_HP_snapshot_preserves_active_same_life_corpse','respawned_life_remains_visible_after_old_corpse_timer_and_owner_retire'):
  need(any(x['name']==name and x['passed'] for x in report['checks']),name)
 return {'passed':True,'naturalCorpseTransitions':out,'actualFinishedRequired':True,'emptyOrIdleWithoutFinishAccepted':False,'wallTimerNeverProvesFinish':True}

"""Natural completion must be the real observed AnimationPlayer signal, same owner/life."""
def verify(report):
 samples=report['motionPoseSamples'];events=report.get('motionAnimationFinishedEvents',[]);out=[]
 for entity in (100046423,100013349):
  rows=[s for s in samples if s['actorEntity']==entity and s['source']=='die_267' and not s['cancelled'] and s['dead']]
  shown=[s for s in rows if s['actorVisible'] and s['animation'].get('playing') and s['animation'].get('name','').split('/')[-1]=='death']
  hidden=[s for s in rows if not s['actorVisible'] and s.get('visibilityTransition')]
  assert len(shown)>=2 and hidden,'natural_corpse_transition_not_observed_'+str(entity)
  first=hidden[0];animation=first['animation'];assert not animation.get('playing'),'corpse_hidden_while_original_death_animation_still_playing'
  matching=[]
  for event in events:
   if event.get('event')!='animation_finished' or event.get('actorEntity')!=entity or event.get('clip','').split('/')[-1]!='death':continue
   if any(event.get(k)!=first.get(k) for k in ('actorInstanceId','request','motionLife','motionMapEpoch','motionConnection')):continue
   if event.get('playerInstanceId')!=animation.get('playerInstanceId'):continue
   if event.get('source')!='die_267' or event.get('cancelled') or not event.get('deadAtSignal'):continue
   matching.append(event)
  assert len(matching)==1,'exact_same_actor_life_request_finished_signal_required'
  event=matching[0];assert event['actorVisibleAtSignal'],'corpse_was_already_hidden_when_actual_animation_finished'
  assert event['observationOrder']<first['observationOrder'] and event['frame']<=first['frame'] and event['t']<=first['t'],'actual_finish_must_precede_observed_natural_hide'
  length=event['sourceClipLength'];assert 0<length<=5 and event['runtimeTracks']==25,'actual_death_clip_contract'
  assert all(abs(s['animation']['length']-length)<1e-5 for s in shown),'finish_clip_length_changed'
  assert any(s['t']<event['t'] and s['observationOrder']<event['observationOrder'] for s in shown),'finish_before_actual_visible_playback'
  if animation.get('name','').split('/')[-1]=='death':assert animation['position']>=length-1e-5,'corpse_hidden_before_source_clip_end'
  out.append({'entity':entity,'visibleSamples':len(shown),'firstHiddenTime':first['t'],'firstHiddenOrder':first['observationOrder'],'lastVisibleClipPosition':max(s['animation']['position'] for s in shown),'finishedEvent':event,'hiddenAnimation':animation,'wallDurationNotEquatedToAnimationDelta':True})
 for name in ('unrelated_respawn_full_HP_snapshot_preserves_active_same_life_corpse','respawned_life_remains_visible_after_old_corpse_timer_and_owner_retire'):
  assert any(x['name']==name and x['passed'] for x in report['checks']),name
 return {'passed':True,'naturalCorpseTransitions':out,'actualGodotFinishedSignalsRequired':True,'emptyOrIdleWithoutFinishAccepted':False,'earlyActiveClipHideAllowed':False,'realPoseAuditSeparate':True}

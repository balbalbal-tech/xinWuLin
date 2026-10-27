"""Read actual playback/visibility samples; metadata is diagnostic, not pose proof."""
def verify(report):
 samples=report['motionPoseSamples'];out=[]
 for entity in (100046423,100013349):
  rows=[s for s in samples if s['actorEntity']==entity and s['source']=='die_267' and not s['cancelled'] and s['dead']]
  shown=[s for s in rows if s['actorVisible'] and s['animation'].get('playing')]
  hidden=[s for s in rows if not s['actorVisible'] and s.get('visibilityTransition')]
  assert len(shown)>=2 and hidden,'natural_corpse_transition_not_observed_'+str(entity)
  first=hidden[0];animation=first['animation']
  assert not animation.get('playing'),'corpse_hidden_while_original_death_animation_still_playing'
  if animation.get('name','').endswith('death'):
   assert animation['position']>=animation['length']-1e-5,'corpse_hidden_before_source_clip_end'
  assert any(s['t']<first['t'] for s in shown),'natural_hide_before_visible_playback'
  out.append({'entity':entity,'visibleSamples':len(shown),'firstHiddenTime':first['t'],'lastVisibleClipPosition':max(s['animation']['position'] for s in shown),'hiddenAnimation':animation,'diagnostic':first.get('motionDiagnostic'),'wallDurationNotEquatedToAnimationDelta':True})
 assert any(x['name']=='unrelated_respawn_full_HP_snapshot_preserves_active_same_life_corpse' and x['passed'] for x in report['checks'])
 assert any(x['name']=='respawned_life_remains_visible_after_old_corpse_timer_and_owner_retire' and x['passed'] for x in report['checks'])
 return {'passed':True,'naturalCorpseTransitions':out,'earlyActiveClipHideAllowed':False,'realPoseAuditSeparate':True}

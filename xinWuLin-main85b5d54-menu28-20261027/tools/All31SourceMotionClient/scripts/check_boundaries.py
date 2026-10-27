from pathlib import Path
import json,hashlib
T=Path(__file__).resolve().parents[1];P=T/'overlay/client';checks={}
actor=(P/'World/ActorView.All31SourceMotion.cs').read_text();main=(P/'Business/New_ConfiguredWorldMain.All31.cs').read_text();view=(P/'World/All31SourceMotionPresentation.cs').read_text();old=(P/'Business/New_ConfiguredWorldMain.SourceMotion.cs').read_text()
checks['complete_admission_then_actor_HP_then_motion']=main.index('if(all31Client.AcceptHealth')<main.index('presentation.ApplyAll31CombatSnapshot')<main.index('ObserveAll31MotionHealth')
checks['intent_after_CloseNpc_before_send']=main.index('CloseNpc();pendingPortal')<main.index('ObserveAll31MotionIssued')<main.index('connection.SendAsync')
checks['accepted_result_only']=main.index('if(all31Client.AcceptResult')<main.index('ObserveAll31MotionResult')
checks['exact_source_and_import']='ExactWulai(_model)' in actor and 'NewWorldImportedMotionContract.Validate' in actor
checks['actual_signal_connect']='player.AnimationFinished+=_all31Finished' in actor
checks['deferred_natural_hide']='}).CallDeferred();' in actor and '_all31Death.AnimationFinished(owner,finished.ToString(),GetInstanceId(),player.GetInstanceId())' in actor
checks['natural_event_visible_dead_check']='||!Dead||' in actor and '||!Visible||' in actor
checks['no_walltime_death']='Elapsed' not in actor and 'delta' not in actor and 'Advance(' not in actor.replace('_anim.Advance(0)','')
checks['no_gameplay_assignments']=all(x not in actor for x in ['Dead=','Position=','GlobalPosition=','Hp=','HP='])
checks['public_facing_normal_parent_space']='hero.FacePoint(parent.ToLocal(target!.GlobalPosition))' in view
checks['input_cancel_both_profiles']='options?.SourceMotionEnabled!=true&&options?.All31MotionEnabled!=true' in old
checks['all31_cancellation_hook']='CancelAll31Motion();' in old and 'ClearAll31Motion();' in old
checks['readonly_excluded']='all31Registry.Candidates.ContainsKey(entityId)' in (P/'Business/ConfiguredWorld/NewConfiguredWorldPresentation.All31Motion.cs').read_text()
checks['no_frozen_original_motion_modified']=hashlib.sha256((T.parent/'new-world-combat-source-motion-20261026/manifest.json').read_bytes()).hexdigest()=='6257fb92f8a4b09367463cbe4c1bae0c327ff98fb0f3681916be1b9bd4a13b84'
checks['frozen_all31_client_manifest']=hashlib.sha256((T.parent/'new-world-all31-combat-client-20261026/manifest.json').read_bytes()).hexdigest()=='083c8f0b6f78b17b772bd09ccc62642f0ff9f704949eb5d87263f0025bf80d4e'
(T/'evidence/static-checks.json').write_text(json.dumps(checks,indent=2)+'\n');assert all(checks.values()),checks
print('PASS',len(checks),'static boundary checks; not runtime proof')

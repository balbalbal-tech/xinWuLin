from pathlib import Path
import hashlib,json,re
W=Path.cwd();T=W/'new-world-source-motion-host-r2-20261026';D=T/'build/client';B=W/'new-world-quest1203-host-20261026/build/client';checks={}
main=(D/'Business/New_ConfiguredWorldMain.cs').read_text();hook=(D/'Business/New_ConfiguredWorldMain.SourceMotion.cs').read_text();opt=(D/'Business/New_ConfiguredWorldLaunchOptions.cs').read_text();actor=(D/'World/ActorView.cs').read_text();adapter=(D/'World/ActorView.NewWorldSourceMotion.cs').read_text();owner=(D/'SkillVisual/ActorView.Zhanmo.cs').read_text();sample=(D/'SkillVisual/Zhanmo/ZhanmoSourceAnimation.cs').read_text()
checks['optionalFlagRequiresCombat']='if(sourceMotion&&(!combat||Required(SourceMotionOption)!=SourceMotionMode))' in opt
checks['defaultHeroCallUnchanged']='else avatar.Initialize(1,"新侠客",TrainingAssets.Model,Colors.White)' in main
checks['nativeHeroNormalApiOnly']='if(options.SourceMotionEnabled)avatar.InitializeNewWorldMotionHero' in main and 'nativePresentation:true' in adapter
checks['noNativePrivateMutation']='NativePresentation=' not in main+hook+adapter and 'NativePresentation =' not in main+hook+adapter
checks['issuedAfterGameplayAcceptance']=main.index('var request=combatClient.TryAttack')<main.index('ObserveSourceMotionIssued(request)')<main.index('SendAsync(NewConfiguredCombatProtocol.Attack,request)')
checks['resultOnlyAfterGameplayAcceptance']='if(combatClient.AcceptResult(value,context))\n        {ObserveSourceMotionResult(value)' in main
checks['healthOnlyAfterCompleteApply']=main.index('if(combatClient.AcceptHealth(value,context))')<main.index('presentation.ApplyNewCombatSnapshot(context.MapEpoch,completeRows)')<main.index('ObserveSourceMotionHealth(completeRows)')
checks['notPerSnapshotRebound']='if(sourceMotionScope!=scope)' in hook
checks['scopeIncludesConnectionEpochInstance']='new(generation,position.MapEpoch,combatClient.InstanceId)' in hook
checks['allInputsCancelBeforeDispatch']='public override void _Input' in hook and 'InputEventMouseButton{Pressed:true}' in hook and 'InputEventKey{Pressed:true,Echo:false}' in hook
checks['focusCloseCancel']='what==NotificationWMWindowFocusOut||what==NotificationWMCloseRequest' in hook
checks['clearBeforeGameplayResetAndActorRetirement']='ClearSourceMotion();CloseNpc();combatClient.Reset();' in main and 'public override void _ExitTree(){ClearSourceMotion();' in main
checks['noGameplayMutationFromHook']=not any(x in hook for x in ['SendAsync(', 'ApplyNewCombatSnapshot(', 'UpdateState(', '.Hp=', '.Dead=', '.Position=', 'QueueFree('])
checks['actorCoreUnchanged']=(D/'World/ActorView.cs').read_bytes()==(B/'World/ActorView.cs').read_bytes()
checks['combatGameplayModelUnchanged']=(D/'Business/New_ConfiguredCombatClientState.cs').read_bytes()==(B/'Business/New_ConfiguredCombatClientState.cs').read_bytes()
checks['allLegacySourcesUnchanged']=all((D/p.relative_to(B)).read_bytes()==p.read_bytes() for p in B.rglob('*.cs') if not any(x in ('.godot','obj','bin') for x in p.relative_to(B).parts) and p.relative_to(B).as_posix() not in ('Business/New_ConfiguredWorldMain.cs','Business/New_ConfiguredWorldLaunchOptions.cs'))
checks['sourceProjectionAndModelTransformPreserved']='pose.RotationDegrees=new Vector3(-60,0,0)' in actor and '_originalModelTransform=_model.Transform' in actor
checks['feetRenderRootPreserved']='SourceRenderOrder.Track(mesh, 8, 0, 3000, -GlobalPosition.Z, this)' in actor
checks['oneNameAndNoExtraHealthBar']='if(_name is not null)throw' in adapter and adapter.count('new Label3D')==1 and 'new ActorOverheadHealthBar' not in adapter
checks['actorFrameDoesNotOverwriteOwnedMotion']='if(_trainingPlayback||SourceSkillHoldsAnimation)return' in actor and 'ZhanmoHoldsAnimation' in (D/'SkillVisual/ActorView.SkillVisual.cs').read_text()
checks['existingPoseLeaseUsed']='TryReserveZhanmoAnimationOwner(out long lease)' in adapter and 'BeginZhanmoAnimation' in owner and 'ProcessPriority = 20' in sample
checks['noActorRootMotionWrites']=not any(x in adapter+sample for x in ['actor.Position =','actor.GlobalPosition =','DesiredPosition=','RootMotionTrack ='])
checks['noHurtDeathHpMutation']=not any(x in adapter for x in ['Dead=', 'Dead =', 'UpdateState(', 'SetOverheadHealth(', 'PlayTrainingClip('])
contract=(D/'Business/NewWorldImportedMotionContract.cs').read_text()
checks['sourceChannelNotRuntimeTrackGate']='animation.GetTrackCount()!=99' not in adapter and 'NewWorldImportedMotionContract.Validate(clip,length,descriptors,times)' in adapter
checks['strictImportedDescriptorsAndTime']='actual[i]!=expected[i]' in contract and 'times[i].Length!=31' in contract and 'length!=1d' in contract and 'Math.Abs(times[i][k]-k/30d)>0.000001' in contract
checks['exactConsumedSourceNotWeakened']=(D/'World/NewWorldSourceMotionAssets.cs').read_bytes()==(W/'new-world-source-motion-host-20261026/build/client/World/NewWorldSourceMotionAssets.cs').read_bytes()
assert all(checks.values()),checks
(T/'results/static-boundaries.json').write_text(json.dumps(dict(status='PASS',checks=checks,count=len(checks),runtimeSkeletonAndGpuAcceptance='NOT_RUN'),indent=2)+'\n');print('PASS',len(checks),'static integration boundaries')

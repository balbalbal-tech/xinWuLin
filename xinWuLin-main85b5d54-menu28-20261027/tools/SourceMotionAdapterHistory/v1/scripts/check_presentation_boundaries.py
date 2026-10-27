from pathlib import Path
import json,hashlib
T=Path(__file__).resolve().parents[1];R=T.parent;B=R/'new-world-quest1203-client-20261026/build/client';actor=(B/'World/ActorView.cs').read_text();new=(T/'overlay/client/World/ActorView.NewWorldSourceMotion.cs').read_text();sampler=(B/'SkillVisual/Zhanmo/ZhanmoSourceAnimation.cs').read_text();checks={}
checks['sameProjectionMinus60']='pose.RotationDegrees=new Vector3(-60,0,0)' in actor
checks['sameOriginalModelTransform']='_originalModelTransform=_model.Transform' in actor
checks['nativeBranchOnlyOmitsDemoNameAndRing']='if(!NativePresentation)\n        {\n        _name=new Label3D' in actor
checks['sameModelRegistrationBeforeBranch']='if (_model is not null) RegisterSourceModel(_model);\n        if(!NativePresentation)' in actor
checks['sameFeetRenderOrder']='SourceRenderOrder.Track(mesh, 8, 0, 3000, -GlobalPosition.Z, this)' in actor
checks['restoredExactlyOneName']='if(_name is not null)throw' in new and 'Position=new Vector3(0,.08f,-1.12f)' in new
checks['noActorPositionWrites']=not any(x in new for x in ['GlobalPosition=','DesiredPosition=','Position=point','Dead =','Dead=','UpdateState('])
checks['noGameplayMutationAPI']=not any(x in new for x in ['SendAsync(','.Hp=', '.Generation=', 'PlayTrainingClip('])
checks['samplerNoActorRootMotion']=not any(x in sampler for x in ['actor.Position =','actor.GlobalPosition =','Actor.Position =','Actor.GlobalPosition =','RootMotionTrack ='])
checks['samplerBonePoseWrites']='SetBonePosePosition' in sampler
checks['explicitCorpseDisplayNotLife']='if(death)Visible=true' in new and 'if(Dead)Visible=showCorpse' in new
assets=(T/'overlay/client/World/NewWorldSourceMotionAssets.cs').read_text()
checks['consumedSourceStrongVerifierOnly']='HasVerifiedLoadedSource' in assets and 'HasExactLoadedSource' not in assets
checks['jsonExactPinAndNoNetwork']='SHA256.HashData' in assets and 'http' not in assets
assert all(checks.values()),checks
out={'checks':checks,'scope':'Static source comparison, not rendered feet/screenshot or runtime root-motion proof','nativeDifference':'same -60 projection, model import transform, facing default scale1/heading0 and feet-root render registration; default native suppresses demo name and ring; candidate restores one prior-style authenticated name, no extra HP bar. Native enables future locomotion/equipment APIs; no equipment mutation here.','remainingActualChecks':['compare idle/native scales, heading, projected foot anchor at same server point','sample original123 bound tracks and unchanged logical GlobalPosition while stationary','verify server-dead corpse remains non-pickable, then expires; respawn cancels corpsewindow']}
(T/'evidence/presentation-boundaries.json').write_text(json.dumps(out,ensure_ascii=False,indent=2)+'\n');print('PASS',len(checks),'presentation boundary static checks')

using Godot;
using System.Reflection;
using Jianxia2.Client.World;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
static class WindupProbe
{
 static int checks;static void Check(bool ok,string text){checks++;if(!ok)throw new Exception(text);}
 internal static void Run(Node root)
 {
  var camera=new Camera3D{Position=new Vector3(0,0,5),Current=true};root.AddChild(camera);
  const uint id=100020882;var scope=new NewFieldMapScopedScope(1,9,1000009,1,new string('a',32),new string('b',64));
  var row=new NewConfiguredEntityPresentation(id,9,1185,4060,"fixture original identity","Monster",60.20000076293945,0,12.100000381469727,270,"monster_10021",true,true,20882);
  var source=new NewFieldMapScopedActor(id,1185,4060,row.X,row.Z,true,"NEW-Chase","NEW-Wulai-placeholder",new(11971,11989,"act","act_272"));
  using var loader=new SourceModelLoader(4,16*1024*1024,"/workspace/scratch/82170c2f696a/npc-skill-slot-audit-publication-20261108/client/assets/characters");var actor=new ActorView{ProcessMode=Node.ProcessModeEnum.Disabled};root.AddChild(actor);actor.Initialize(id,row.Name,NewWorldSourceMotionAssets.WulaiModel,Colors.White,true,loader);
  Check(actor.ApplyNewConfiguredCombatHealth(1,1,100,100),"real health atlas admission");var pose=new NewFieldMapScopedPose(id,1185,4060,1,1,1,row.X,row.Z,false,"NEW-Chase","NEW-Wulai-placeholder");Check(actor.ApplyNewFieldAiV4Pose(scope,source,row,pose,Vector3.Zero),"real source/pose V4 admission");
  // Presentation contract fixture uses a valid 2000ms interval to observe completed hurt then resume.
  // This is not a claim that the shipped server's 500ms windup survives the entire hurt clip.
  var cue=new NewFieldMapScopedCue(1,id,1,1,1,11971,11989,"act","NEW-Wulai-placeholder",0,2000,500);var fact=new NewFieldWindupPresentationRow(id,1,1,1,1,1,1,0,2000);
  Check(!actor.PlayNewFieldWindupStart(scope,1,cue,null,0,Vector3.One),"expired/missing fact cannot start cue");Check(actor.ApplyNewFieldAiV4Pose(scope,source,row,pose,Vector3.Zero),"next complete pose after missing-fact cancellation");Check(actor.PlayNewFieldWindupStart(scope,1,cue,fact,0,Vector3.One),"actual accepted start");
  var player=(AnimationPlayer)typeof(ActorView).GetField("_anim",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(actor)!;string attack=player.CurrentAnimation;double attackLength=player.GetAnimation(attack).Length;
  var progress=(Control)actor.GetNode("NewWindupRemaining");var bar=(ActorWindupProgressBar)progress;
  Check(bar.HasCurrentLease&&bar.RemainingFraction==1,"remaining strip begins full only for accepted lease");actor.OverheadHealth!._Process(0);bar._Process(0);
  Check(bar.Visible&&bar.MouseFilter==Control.MouseFilterEnum.Ignore&&bar.ProcessPriority==111,"actual projected strip visible, ignores input, follows HP processing");
  Check(Math.Abs(bar.ScreenBounds.Size.X-actor.OverheadHealth.ScreenBounds.Size.X)<.001&&bar.ScreenBounds.Position.Y>actor.OverheadHealth.ScreenBounds.End.Y,"actual strip width matches HP and does not overlap it");
  Check(Math.Abs(player.GetPlayingSpeed()-attackLength/2)<.0001,"new clip timing custom speed only");Check(player.SpeedScale==1,"global speed unchanged");
  Check(actor.ApplyNewConfiguredCombatHealth(1,2,75,100),"real later full HP");actor.OverheadHealth!._Process(0);bar._Process(0);Check(!bar.Visible,"health revision invalidates strip before next Main advance");actor.ReconcileNewFieldAiV4Health(scope,1,2,true);
  pose=pose with{TargetRevision=2};Check(actor.ApplyNewFieldAiV4Pose(scope,source,row,pose,Vector3.Zero),"new revision admitted before continuation");
  Check(actor.PlayAll31TargetReceipt(new(new(1,9,1000009,1,scope.InstanceId),1,2,new string('c',64),id,1,"fixture-life",75,false)),"real hurt owner starts");string hurt=player.CurrentAnimation;double hurtLength=player.GetAnimation(hurt).Length;
  actor.AcceptNewFieldWindupPresentation(scope,1,fact with{TargetRevision=2,ElapsedMilliseconds=100,RemainingMilliseconds=1900},100);
  Check(!bar.HasCurrentLease&&!bar.Visible,"hurt hides remaining strip until fresh valid continuation");Check(player.CurrentAnimation==hurt&&player.IsPlaying(),"fact never truncates active hurt");Check(Math.Abs(player.GetPlayingSpeed()-1)<.0001,"hurt original speed");player.Advance(hurtLength+.001);
  actor.AdvanceNewFieldWindupPresentation(scope,1,800);Check(player.CurrentAnimation!=attack||!player.IsPlaying(),"hurt completion alone cannot reuse old fact");
  actor.AcceptNewFieldWindupPresentation(scope,1,fact with{TargetRevision=2,ElapsedMilliseconds=900,RemainingMilliseconds=1100},900);
  Check(bar.HasCurrentLease&&Math.Abs(bar.RemainingFraction-.55)<.0001,"fresh same intent restores precise remaining fraction");Check(player.CurrentAnimation==attack&&player.IsPlaying(),"fresh same intent resumes after hurt");Check(player.CurrentAnimationPosition>=attackLength*.44,"resume phase not zero");
  actor.AcceptNewFieldWindupPresentation(scope,1,null,1000);Check(!bar.HasCurrentLease&&!bar.Visible,"complete absent intent immediately hides strip");Check(player.CurrentAnimation!=attack||!player.IsPlaying(),"successful absent intent cancels");actor.AcceptNewFieldWindupPresentation(scope,1,fact with{TargetRevision=2,ElapsedMilliseconds=1100,RemainingMilliseconds=900},1100);Check(player.CurrentAnimation!=attack||!player.IsPlaying(),"late old fact cannot resurrect retired lease");
  Check(actor.ApplyNewFieldAiV4Pose(scope,source,row,pose,Vector3.Zero),"next complete frame rebinds presentation after cancellation");cue=cue with{Sequence=2,TargetRevision=2,WindupMilliseconds=500};fact=fact with{IntentId=2,StartCueSequence=2,TargetRevision=2,ElapsedMilliseconds=0,RemainingMilliseconds=500};Check(actor.PlayNewFieldWindupStart(scope,1,cue,fact,2000,Vector3.One),"new accepted cue");actor.AdvanceNewFieldWindupPresentation(scope,1,2500);Check(player.CurrentAnimation!=attack||!player.IsPlaying(),"at deadline cancels without catchup");
  actor.AcceptNewFieldWindupPresentation(scope,1,fact,2501);Check(player.CurrentAnimation!=attack||!player.IsPlaying(),"expired fact cannot revive");
  Check(actor.ApplyNewFieldAiV4Pose(scope,source,row,pose,Vector3.Zero),"scope restored for refused start");
  Check(actor.PlayAll31TargetReceipt(new(new(1,9,1000009,1,scope.InstanceId),2,2,new string('c',64),id,1,"fixture-life",75,false)),"actual hurt before cue");
  cue=cue with{Sequence=3,WindupMilliseconds=2000};fact=fact with{IntentId=3,StartCueSequence=3,ElapsedMilliseconds=0,RemainingMilliseconds=2000};
  Check(!actor.PlayNewFieldWindupStart(scope,1,cue,fact,3000,Vector3.One),"hurt-refused cue does not create lease");player.Advance(hurtLength+.001);actor.AcceptNewFieldWindupPresentation(scope,1,fact with{ElapsedMilliseconds=800,RemainingMilliseconds=1200},3800);Check(player.CurrentAnimation!=attack||!player.IsPlaying(),"consumed refused cue cannot start from snapshot");
  Check(!actor.PlayNewFieldWindupStart(scope,1,cue,fact,3801,Vector3.One),"same consumed cue cannot replay");
  Check(actor.ApplyNewFieldAiV4Pose(scope,source,row,pose,Vector3.Zero),"current pose before new life boundary");cue=cue with{Sequence=4};fact=fact with{IntentId=4,StartCueSequence=4};Check(actor.PlayNewFieldWindupStart(scope,1,cue,fact,4000,Vector3.One),"new exact cue after refused older sequence");actor.AdvanceNewFieldWindupPresentation(scope,2,4001);Check(player.CurrentAnimation!=attack||!player.IsPlaying(),"player life change retires real playback");actor.AcceptNewFieldWindupPresentation(scope,1,fact,4002);Check(player.CurrentAnimation!=attack||!player.IsPlaying(),"late previous player life cannot restore");
  Check(actor.ApplyNewFieldAiV4Pose(scope,source,row,pose,Vector3.Zero),"current pose before malformed duration");cue=cue with{Sequence=5};fact=fact with{IntentId=5,StartCueSequence=5};Check(actor.PlayNewFieldWindupStart(scope,1,cue,fact,5000,Vector3.One),"new exact fifth cue");actor.AcceptNewFieldWindupPresentation(scope,1,fact with{RemainingMilliseconds=2100},5001);Check(player.CurrentAnimation!=attack||!player.IsPlaying(),"changed intent duration cannot extend animation");
  Check(actor.ApplyNewFieldAiV4Pose(scope,source,row,pose,Vector3.Zero),"phase correction current pose");cue=cue with{Sequence=6};fact=fact with{IntentId=6,StartCueSequence=6};Check(actor.PlayNewFieldWindupStart(scope,1,cue,fact,6000,Vector3.One),"phase correction exact start");
  player.Advance(.05);double before=player.CurrentAnimationPosition;
  actor.AcceptNewFieldWindupPresentation(scope,1,fact with{ElapsedMilliseconds=800,RemainingMilliseconds=1200},6100);
  Check(Math.Abs(bar.RemainingFraction-.6)<.0001,"tightened deadline updates remaining fraction");Check(player.CurrentAnimationPosition>=attackLength*.399&&player.CurrentAnimationPosition>before,"earlier same-intent deadline advances real clip phase");
  double corrected=player.CurrentAnimationPosition;actor.AdvanceNewFieldWindupPresentation(scope,1,6110);
  Check(player.CurrentAnimationPosition==corrected,"normal Tick does not add Seek or double advance");
  actor.AcceptNewFieldWindupPresentation(scope,1,fact with{ElapsedMilliseconds=810,RemainingMilliseconds=1190},6110);
  Check(player.CurrentAnimationPosition==corrected,"equal deadline snapshot does not repeatedly Seek");
  player.Seek(attackLength*.8,true);double ahead=player.CurrentAnimationPosition;
  actor.AcceptNewFieldWindupPresentation(scope,1,fact with{ElapsedMilliseconds=1000,RemainingMilliseconds=1000},6200);
  Check(player.CurrentAnimationPosition==ahead,"tightened deadline cannot rewind already advanced clip");
  actor.AcceptNewFieldWindupPresentation(scope,1,fact with{ElapsedMilliseconds=100,RemainingMilliseconds=1900},6210);
  Check(player.CurrentAnimationPosition==ahead,"late longer remaining cannot rewind or extend bound");
  actor.AdvanceNewFieldWindupPresentation(scope,1,7200);Check(player.CurrentAnimation!=attack||!player.IsPlaying(),"tightest deadline still retires clip");
  Check(!bar.HasCurrentLease&&!bar.Visible,"due retirement hides strip");bar._Process(0);Check(!bar.Visible,"render update cannot recreate retired strip");
  Check(actor.ApplyNewFieldAiV4Pose(scope,source,row,pose,Vector3.Zero),"current pose for independent visibility gates");cue=cue with{Sequence=7};fact=fact with{IntentId=7,StartCueSequence=7};Check(actor.PlayNewFieldWindupStart(scope,1,cue,fact,8000,Vector3.One),"seventh accepted lease");actor.OverheadHealth!._Process(0);bar._Process(0);Check(bar.Visible,"strip reappears only for distinct accepted lease");
  actor.Hide();bar._Process(0);Check(!bar.Visible,"actor hide immediately suppresses strip");actor.Show();actor.OverheadHealth._Process(0);bar._Process(0);Check(bar.Visible,"same valid lease may follow visible actor");
  camera.Position=new Vector3(100,0,5);actor.OverheadHealth._Process(0);bar._Process(0);Check(!bar.Visible,"offscreen projected owner suppresses strip");camera.Position=new Vector3(0,0,5);
  Check(actor.ApplyNewConfiguredCombatHealth(2,1,100,100),"actual monster generation replacement");actor.OverheadHealth!._Process(0);bar._Process(0);Check(!bar.Visible,"new monster generation cannot display old lease before Advance");actor.AdvanceNewFieldWindupPresentation(scope,1,8001);Check(!bar.HasCurrentLease,"generation change retires progress sample");
  camera.QueueFree();actor.QueueFree();GD.Print("PASS_WINDUP_ACTOR "+checks+" actual model/HP/pose/AnimationPlayer, DTO fixture not TCP/Main; 2000ms resume and 500ms expiry");
 }
}

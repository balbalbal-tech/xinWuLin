using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.QA;
public partial class AvatarLocomotionProbe:Node3D
{
 private int checks;
 private void Check(bool ok,string why){if(!ok)throw new Exception(why);checks++;}
 private static AnimationPlayer Anim(Node n){if(n is AnimationPlayer a)return a;foreach(Node c in n.GetChildren()){var r=Anim(c);if(r!=null)return r;}return null!;}
 public override void _Ready(){try{
  foreach(string model in new[]{"player_unity_1011","player_unity_10212"}){
   var actor=new ActorView();AddChild(actor);actor.Initialize(1,model,"res://assets/characters/"+model+".gltf",Colors.White,true);actor.SetProcess(false);actor.ConfigureSnapshotMotion(4);actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.02);
   var a=Anim(actor);Check(a.CurrentAnimation=="locomotion_idle",model+" selects verified Normal_Stand");Check(a.GetAnimation("locomotion_idle").LoopMode==Animation.LoopModeEnum.Linear,"idle loops");
   var skeleton=actor.FindChild("Skeleton3D",true,false) as Skeleton3D;GD.Print("AVATAR_ANIM "+model+" idle="+a.GetAnimation("locomotion_idle").Length+" run="+a.GetAnimation("locomotion_run").Length);
   foreach(var direction in new[]{Vector3.Right,Vector3.Left,Vector3.Forward,Vector3.Back,new Vector3(1,0,1).Normalized(),new Vector3(-1,0,1).Normalized(),new Vector3(1,0,-1).Normalized(),new Vector3(-1,0,-1).Normalized()}){
    actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.02);actor.UpdateState(direction*.8f,true,false);
    for(int i=0;i<10;i++)actor._Process(.02);
    Check(actor.CurrentClip=="run"&&a.CurrentAnimation=="locomotion_run",model+" mapped Run selected");var facing=(Node3D)actor.FindChild("Facing",true,false);var forward=-facing.Basis.Z;
    Check(forward.Dot(direction)>.99999f,model+" eight-axis forward");Check(a.GetAnimation("locomotion_run").LoopMode==Animation.LoopModeEnum.Linear,"run loops");
    actor.UpdateState(direction*.8f,false,false);for(int i=0;i<20;i++)actor._Process(.02);Check(actor.Position.DistanceTo(direction*.8f)<1e-5&&actor.CurrentClip=="idle","stop endpoint before idle");
    var rotation=facing.Rotation;for(int i=0;i<30;i++)actor._Process(.02);Check(facing.Rotation.IsEqualApprox(rotation),"stopped facing stable");
   }
   actor.UpdateState(Vector3.Zero,false,false,true);actor.UpdateState(Vector3.Zero,true,false);actor._Process(.02);Check(actor.CurrentClip=="run"&&a.CurrentAnimation=="locomotion_run","samepoint path start Run");a.Advance(.15);double phase=a.CurrentAnimationPosition;actor._Process(.1);Check(a.CurrentAnimationPosition>=phase,"empty frame must not restart Run");for(int i=0;i<30;i++){actor.UpdateState(Vector3.Zero,true,false);actor._Process(.02);}Check(actor.CurrentClip=="idle","duplicate stalled stream times out");
   actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.02);actor.UpdateState(new(.4f,0,0),true,false);actor.UpdateState(new(.4f,0,.4f),true,false);for(int i=0;i<9;i++)actor._Process(.02);Check(Math.Abs(actor.Position.Z)<1e-6,"corner follows first segment");for(int i=0;i<10;i++)actor._Process(.02);Check(actor.Position.DistanceTo(new(.4f,0,.4f))<1e-5,"corner endpoint");
   actor.UpdateState(new(20,0,20),false,false,true);actor._Process(.02);Check(actor.Position==new Vector3(20,0,20),"snap flush");
   if(model=="player_unity_1011"){
    actor.Action("hurt",.1);for(int i=0;i<20;i++)actor._Process(.02);Check(a.CurrentAnimation=="locomotion_idle","reaction returns unarmed idle");
    actor.PlayTrainingClip("attack");actor.EndTrainingPlayback();Check(a.CurrentAnimation=="locomotion_idle","training release returns unarmed idle");
    actor.UpdateState(actor.Position,false,true);actor._Process(.02);Check(actor.CurrentClip=="death","death preserved");actor.UpdateState(actor.Position,false,false,true);actor._Process(.02);Check(a.CurrentAnimation=="locomotion_idle","revive restores unarmed idle");
   }
   foreach(string clip in new[]{"idle","locomotion_idle","locomotion_run"}){
    a.Play(clip,0);a.Advance(0);a.Pause();var animation=a.GetAnimation(clip);GD.Print("AVATAR_TRACKS "+model+" "+clip+" "+animation.GetTrackCount());Check(animation.GetTrackCount()>0,"original skeletal tracks imported (Godot may remove constant channels)");
    // Sample the real imported skeleton at two non-endpoint times, not clip-name inference.
    var bones=FindSkeleton(actor);int foot=bones.FindBone("Bip001 L Foot");Check(foot>=0,"source foot exists");a.Seek(.1,true);var first=bones.GetBonePose(foot);a.Seek(.5,true);var last=bones.GetBonePose(foot);
    if(clip=="locomotion_run")Check(!first.IsEqualApprox(last),"run has real changing foot pose");
   }
   actor.Free();
  }
  var view=new Jianxia2.Client.Business.AdventureView();Check(view.ProcessPriority>0,"camera runs after actors");view.Free();
  GD.Print($"AVATAR_LOCOMOTION_GODOT PASS checks={checks} renderer=headless pixels=not_verified");GetTree().Quit();
 }catch(Exception e){GD.PushError("AVATAR_LOCOMOTION_GODOT FAIL "+e);GetTree().Quit(1);}}
 private static Skeleton3D FindSkeleton(Node n){if(n is Skeleton3D s)return s;foreach(Node c in n.GetChildren()){var s2=FindSkeleton(c);if(s2!=null)return s2;}return null!;}
}

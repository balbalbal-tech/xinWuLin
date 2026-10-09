using Godot;
using Jianxia2.Client.World;
using System.Text.Json;
namespace Jianxia2.Client.QA;
public partial class RunLoopProbe:Node3D
{
 private readonly List<ActorView> actors=[];private readonly List<AnimationPlayer> players=[];private readonly List<Skeleton3D> skeletons=[];private readonly List<object> frames=[];
 private double elapsed,next=.1;private int tick;private bool stopped;
 public override void _Ready(){ProcessPriority=200;foreach(string id in new[]{"1011","10212"}){var a=new ActorView();AddChild(a);a.Initialize((uint)actors.Count+1,id,"res://assets/characters/player_unity_"+id+".gltf",Colors.White,true);a.ConfigureSnapshotMotion(4);a.UpdateState(Vector3.Zero,false,false,true);actors.Add(a);players.Add(Find<AnimationPlayer>(a)!);skeletons.Add(Find<Skeleton3D>(a)!);}}
 public override void _Process(double delta){elapsed+=delta;
  while(elapsed>=next&&!stopped){tick++;foreach(var a in actors)a.UpdateState(new Vector3(tick*.4f,0,0),true,false);next+=.1;if(next>12)break;}
  if(elapsed>=12&&!stopped){stopped=true;foreach(var a in actors)a.UpdateState(new Vector3(tick*.4f,0,0),false,false);}
  for(int i=0;i<actors.Count;i++){var s=skeletons[i];int foot=s.FindBone("Bip001 L Foot");var t=s.GetBoneGlobalPose(foot);var q=t.Basis.GetRotationQuaternion();frames.Add(new{time=elapsed,body=i==0?1011:10212,clip=players[i].CurrentAnimation.ToString(),phase=players[i].CurrentAnimationPosition,playing=players[i].IsPlaying(),loop=players[i].GetAnimation("locomotion_run").LoopMode.ToString(),foot=new[]{t.Origin.X,t.Origin.Y,t.Origin.Z,q.X,q.Y,q.Z,q.W},position=actors[i].Position.X});}
  if(elapsed>=13){File.WriteAllText(OS.GetEnvironment("RUN_LOOP_OUTPUT"),JsonSerializer.Serialize(frames));GD.Print("RUN_LOOP_CAPTURE frames="+frames.Count);GetTree().Quit();}
 }
 private static T? Find<T>(Node n) where T:Node{if(n is T t)return t;foreach(Node c in n.GetChildren()){var r=Find<T>(c);if(r is not null)return r;}return null;}
}

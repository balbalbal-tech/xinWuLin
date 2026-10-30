using System.Reflection;
using System.Text.Json;
using Godot;
using Jianxia2.Client.World;
// Original-source Actor component measurement with fixture position samples, NOT Main/TCP.
public partial class SourceActorProbe:Node
{
 const BindingFlags B=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
 readonly List<object> rows=[];int checks;
 static object? Field(object o,string n)=>o.GetType().GetField(n,B)!.GetValue(o);
 static object? Call(object o,string n,params object[] a)=>o.GetType().GetMethod(n,B)!.Invoke(o,a);
 void Check(bool v,string label){checks++;if(!v)throw new Exception(label);}
 public override void _Ready()
 {
  try
  {
   foreach(int fps in new[]{30,60,144})
   {
    var hero=new ActorView{ProcessMode=ProcessModeEnum.Disabled};AddChild(hero);
    Call(hero,"InitializeNewWorldMotionHero",1u,"arrival observation",Colors.White);
    Call(hero,"ConfigureSnapshotMotion",6f,true);
    Check(hero.SourceMeshCount==4&&hero.ModelPath=="res://assets/characters/player_unity_1011.gltf","actual original male1011");
    hero.UpdateState(Vector3.Zero,false,false,true);hero._Process(0);
    var end=new Vector3(.4f,0,0);hero.UpdateState(end,true,false);
    double dt=1d/fps;int reached=-1,idle=-1;var samples=new List<object>();
    for(int frame=0;frame<fps;frame++)
    {
     hero._Process(dt);
     if(reached<0&&hero.Position.DistanceTo(end)<1e-6)reached=frame;
     if(reached>=0&&idle<0&&hero.CurrentClip=="idle")idle=frame;
     if(reached>=0&&frame<=reached+3)samples.Add(new{frame,position=hero.Position.ToString(),clip=hero.CurrentClip,moving=Field(hero,"_moving")});
    }
    Check(reached>=0&&idle>=reached&&idle<=reached+1,"arrival releases run by next stationary display frame");
    Check(hero.CurrentClip=="idle"&&!(bool)Field(hero,"_moving")!,"no stale network-moving run after one second");
    for(int i=0;i<10;i++){hero.UpdateState(end,true,false);hero._Process(dt);Check(hero.CurrentClip=="idle","duplicate same endpoint cannot restart run");}
    // Already-existing arrival blend policy is queried without changing its ownership or live state.
    bool owned=(bool)Call(hero,"HasConfiguredHeroArrivalBlendOwner")!;
    var selector=typeof(ActorView).GetMethod("SelectConfiguredHeroArrivalBlend",BindingFlags.Static|BindingFlags.NonPublic)!;
    double blend=(double)selector.Invoke(null,new object[]{"run","idle",true,true,false,false,false,true,owned})!;
    Check(owned&&Math.Abs(blend-.04)<1e-9,"original owned hero uses40ms arrival blend");
    rows.Add(new{fps,reachedFrame=reached,idleFrame=idle,stationaryRunFrames=idle-reached,blendSeconds=blend,samples});
    hero.QueueFree();
   }
   System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://arrival-result.json"),JsonSerializer.Serialize(new{passed=true,checks,scope="actual-original-source-Actor-fixture-snapshots-no-new-production-change-not-Main-TCP",rows},new JsonSerializerOptions{WriteIndented=true}));
   GD.Print($"PASS {checks} arrival observation checks");GetTree().Quit(0);
  }
  catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
 }
}

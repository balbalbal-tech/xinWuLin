using System.Reflection;
using System.Text.Json;
using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;

// Real fixed-ref original glTF/buffer/PNG data, actual production SourceModelLoader,
// actual native ActorView and source-role animations. Pose/health inputs remain fixture DTOs;
// this is a source-Actor integration test, not a network session or whole Main acceptance.
public partial class SourceActorProbe:Node
{
 private static readonly BindingFlags Priv=BindingFlags.Instance|BindingFlags.NonPublic;
 private int checks;private readonly List<object> evidence=[];
 private void Check(bool condition,string message){checks++;if(!condition)throw new Exception(message);}
 private static T Field<T>(ActorView a,string name)=>(T)(typeof(ActorView).GetField(name,Priv)??throw new Exception(name)).GetValue(a)!;
 private static object? Invoke(ActorView a,string name,params object[] args)=>(typeof(ActorView).GetMethod(name,Priv)??throw new Exception(name)).Invoke(a,args);
 private static object? Static(string type,string name,params object[] args)=>(typeof(ActorView).Assembly.GetType(type)??throw new Exception(type)).GetMethod(name,BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public)!.Invoke(null,args);
 private ActorView NewActor(uint id,string title,string path)
 {
  var a=new ActorView{ProcessMode=ProcessModeEnum.Disabled};AddChild(a);a.Initialize(id,title,path,Colors.White,true);
  Check(a.NativePresentation&&a.ModelPath==path&&a.SourceMeshCount>0,"real native model imported: "+path);return a;
 }
 private void Roles(ActorView a,string model)
 {
  var player=Field<AnimationPlayer>(a,"_anim");var rows=new List<object>();
  foreach(string role in new[]{"idle","run","attack","hurt","death"})
  {
   string name=player.GetAnimationList().Single(n=>n==role||n.EndsWith("/"+role,StringComparison.Ordinal));
   var animation=player.GetAnimation(name);Check(animation.GetTrackCount()>0&&animation.Length>0,"original imported role "+model+":"+role);
   rows.Add(new{role,tracks=animation.GetTrackCount(),length=animation.Length});
  }
  evidence.Add(new{model,meshes=a.SourceMeshCount,roles=rows});
 }
 public override void _Ready()
 {
  try
  {
   Check(NewConfiguredPresentationPolicy.KnownResource(1087,4000)=="monster_10001","source registry/catalog mapping exact");
   var hero=new ActorView{ProcessMode=ProcessModeEnum.Disabled};AddChild(hero);
   Invoke(hero,"InitializeNewWorldMotionHero",1u,"原资源验证",Colors.White);
   Check(hero.NativePresentation&&hero.ModelPath=="res://assets/characters/player_unity_1011.gltf"&&hero.SourceMeshCount==4,"default male four original parts");
   Check((bool)Static("Jianxia2.Client.World.NewWorldSourceMotionAssets","ExactHero",Field<Node3D>(hero,"_model"))!,"male loaded original closure");Roles(hero,"player_unity_1011");
   var row=new NewConfiguredEntityPresentation(100013186,1,1087,4000,"天阴死卫","Monster",60.6067008972168,0,-25.093700408935547,90,"monster_10001",true,true,13186,1,true);
   var target=NewActor(row.EntityId,row.Name,"res://assets/characters/monster_10001.gltf");Roles(target,"monster_10001");
   var binding=Static("Jianxia2.Client.Business.ConfiguredWorld.NewConfiguredPresentationPolicy","ConfiguredCatalogBinding",row)!;
   float scale=(float)binding.GetType().GetProperty("SourceScale")!.GetValue(binding)!;target.SetSourceScale(scale);
   var closure=Static("Jianxia2.Client.Business.MobileBootstrapAssets","VerifyConfiguredCatalogBody",ProjectSettings.GlobalizePath("res://"),row,CancellationToken.None)!;
   Invoke(target,"BindConfiguredCatalogBody",row,closure);
   Check((bool)Invoke(target,"HasConfiguredRetainedBody")!,"original target retained-body source binding");
   Check((bool)Invoke(target,"ApplyNewConfiguredCombatHealth",1L,1L,100,100)!,"actual original HP atlas admission");
   var owner=new NewOrdinaryMonsterPoseOwner(new object(),1,1,"fixture-character",1,1,1000001,1,new string('a',32));
   var client=new NewOrdinaryMonsterPoseClientState();client.Bind(owner,[row.EntityId]);
   var hp=new NewConfiguredAll31HealthRow(row.EntityId,1,$"{owner.InstanceId}:{row.EntityId}:1",1,100,100);
   string checkpoint=new string('b',64);Check(client.ObserveHealth(owner,1,1,checkpoint,[hp]),"exact health bound");
   var trace=new List<object>();long rev=0;
   NewOrdinaryMonsterPoseRow pose=new(row.EntityId,1,hp.LifeId,1,row.X,row.Y,row.Z,90,false);
   NewOrdinaryMonsterPosePage Page()=>new(1,NewConfiguredOrdinaryPoseProtocol.Mode,owner.CharacterId,1,1,1000001,1,1,owner.InstanceId,1,checkpoint,++rev,0,true,0,1,1,[pose]);
   void Apply(NewOrdinaryMonsterPoseRow p,long pr){var v=new Vector3((float)p.X,(float)p.Y,-(float)p.Z);Check((bool)Invoke(target,"ApplyOrdinaryMonsterPose",owner,pr,p,row,v)!,"native pose accepted");}
   var zero=Page();Check(client.Accept(owner,1,zero,0) is not null,"initial stationary page");Apply(pose,rev);target._Process(1d/60);
   Check(target.CurrentClip=="idle","initial idle");
   var before=target.Position;double maxJump=0;int runFrames=0,stableFrames=0;
   for(int step=1;step<=6;step++)
   {
    pose=pose with{X=row.X+step*.4,Moving=true};double now=step*50;
    Check(client.Accept(owner,1,Page(),now) is not null,"fresh movement page");Apply(pose,rev);
    maxJump=Math.Max(maxJump,target.Position.DistanceTo(before));
    for(int f=0;f<3;f++)
    {
     var at=target.Position;target._Process(1d/60);if(target.CurrentClip=="run")runFrames++;if(target.Position==at)stableFrames++;
     Check(target.Position==at,"no between-pose extrapolation or interpolation");
     trace.Add(new{step,frame=f,x=target.Position.X,z=target.Position.Z,clip=target.CurrentClip});
    }
    // Main's duplicate health -> still-fresh pose replay occurs before next Actor Process.
    Check((bool)Invoke(target,"ApplyNewConfiguredCombatHealth",1L,1L,100,100)!,"duplicate health admitted");
    Check(client.ObserveHealth(owner,1,1,checkpoint,[hp])&&client.TryPose(owner,row.EntityId,1,1,now+1,out var fresh,out var pr),"same-root health keeps fresh pose");
    client.TryPose(owner,row.EntityId,1,1,now+1,out var replay,out var replayRev);Apply(replay!,replayRev);target._Process(1d/60);
    Check(target.CurrentClip=="run","same update duplicate health plus pose has no idle flicker");before=target.Position;
   }
   Check(runFrames==18&&stableFrames==18&&maxJump>.399&&maxJump<.401,"actual snap-and-hold cadence measured");
   pose=pose with{Moving=false};Check(client.Accept(owner,1,Page(),350) is not null,"explicit stop admitted");Apply(pose,rev);target._Process(1d/60);
   Check(target.CurrentClip=="idle","explicit Moving false stops next processed frame");
   var stop=target.Position;for(int f=0;f<30;f++){target._Process(1d/60);Check(target.CurrentClip=="idle"&&target.Position==stop,"stopped pose no extra run or drift");}
   pose=pose with{Moving=true};var lastPage=Page();Check(client.Accept(owner,1,lastPage,400) is not null,"same-point active pose");Apply(pose,rev);target._Process(1d/60);Check(target.CurrentClip=="run","same-point Moving true holds run by server intent");
   Check(client.Accept(owner,1,lastPage,900) is null,"duplicate page does not renew lease");
   Check(client.TryPose(owner,row.EntityId,1,1,1399,out _,out _),"moving pose retained before 1000ms");
   Check(!client.TryPose(owner,row.EntityId,1,1,1400,out _,out _),"moving pose expires at 1000ms");
   Check((bool)Invoke(target,"PauseOrdinaryMonsterPose",owner)!,"expired owner paused");target._Process(1d/60);Check(target.CurrentClip=="idle"&&target.Position==stop,"lease expiry stops without coordinate mutation");
   target.Action("hurt",.5);var timer=Field<double>(target,"_actionTime");
   Check((bool)Invoke(target,"ApplyOrdinaryMonsterFacing",row,1L,1L,0d,1d)!,"source monster hit-facing admitted");
   target._Process(1d/60);Check(target.CurrentClip=="hurt"&&Field<double>(target,"_actionTime")<timer,"hit-facing preserves source hurt ownership");
   Check(target.Position==stop,"hit-facing does not move target");
   System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://monster-motion-result.json"),JsonSerializer.Serialize(new{passed=true,checks,classification="actual-original-monster-Actor-controlled-pose-not-network-Main",runFrames,stableFrames,maxJump,leaseMilliseconds=NewOrdinaryMonsterPoseClientState.MovingLeaseMilliseconds,evidence,trace},new JsonSerializerOptions{WriteIndented=true}));
   GD.Print($"PASS {checks} original monster pose/health/stop/hurt integration; snap cadence measured, not network Main");GetTree().Quit(0);
  }
  catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
 }
}

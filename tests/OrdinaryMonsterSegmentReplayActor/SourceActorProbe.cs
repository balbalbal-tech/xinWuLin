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
   var legacy=NewActor(row.EntityId,"same source legacy control","res://assets/characters/monster_10001.gltf");legacy.SetSourceScale(scale);Invoke(legacy,"BindConfiguredCatalogBody",row,closure);Check((bool)Invoke(legacy,"ApplyNewConfiguredCombatHealth",1L,1L,100,100)!,"legacy actual health");legacy.UpdateState(new Vector3((float)row.X,(float)row.Y,-(float)row.Z),false,false,true);var legacyPrevious=legacy.Position;double legacyMaxMove=0;
   var smooth=new NewOrdinaryMonsterSegmentReplay(owner);var pose=new NewOrdinaryMonsterPoseRow(row.EntityId,1,$"{owner.InstanceId}:{row.EntityId}:1",1,row.X,row.Y,row.Z,90,false);
   string checkpoint=new string('b',64);Check(smooth.Full(owner,1,1,checkpoint,1,[pose],0),"full source baseline");
   target.UpdateState(new Vector3((float)row.X,(float)row.Y,-(float)row.Z),false,false,true);
   var trace=new List<object>();int next=1;long revision=1;double maxMove=0;int movingFrames=0,stoppedFrames=0;var previous=target.Position;bool arrived=false;int arrivalFrame=-1,idleFrame=-1;
   for(int frame=1;frame<=150;frame++)
   {
    double now=frame*1000d/60;
    if(next<=6&&now>=next*200)
    {
     pose=pose with{X=row.X+next*.4,Moving=next<6};
     Check(smooth.Delta(owner,1,1,checkpoint,revision,revision+1,[pose],now,(a,b)=>a.Z==b.Z),"200ms native admitted segment");revision++;next++;
     Check((bool)Invoke(legacy,"ApplyOrdinaryMonsterPose",owner,revision,pose,row,new Vector3((float)pose.X,(float)pose.Y,-(float)pose.Z))!,"same 200ms legacy ordinary pose");
    }
    smooth.Advance(1d/60,now);Check(smooth.TryView(row.EntityId,out var view),"display view ready");
    // Explicit component-only display hookup: production Main is NOT wired to replay yet.
    target.UpdateState(new Vector3((float)view.Position.X,(float)view.Position.Y,-(float)view.Position.Z),view.Moving,false,true);target.SetSourceHeading((float)view.Heading);target._Process(1d/60);
    legacy._Process(1d/60);legacyMaxMove=Math.Max(legacyMaxMove,legacy.Position.DistanceTo(legacyPrevious));legacyPrevious=legacy.Position;
    double moved=target.Position.DistanceTo(previous);maxMove=Math.Max(maxMove,moved);Check(moved<=2d/60+1e-5,"source Actor display speed bound");Check(target.Position.X<=(float)pose.X+1e-6,"never beyond latest authority");
    if(moved>1e-6){movingFrames++;Check(target.CurrentClip=="run","actual source run on displacement");}
    if(target.CurrentClip=="idle")stoppedFrames++;
    if(!arrived&&next==7&&Math.Abs(target.Position.X-(float)pose.X)<1e-6){arrived=true;arrivalFrame=frame;}
    if(arrived&&idleFrame<0&&target.CurrentClip=="idle")idleFrame=frame;
    trace.Add(new{frame,now,x=target.Position.X,latestX=pose.X,moved,view.Pending,view.WaitingBaseline,clip=target.CurrentClip});previous=target.Position;
   }
   Check(legacyMaxMove>.399&&legacyMaxMove<.401,"same 200ms original legacy control jumps .4m");
   Check(arrivalFrame>0&&idleFrame==arrivalFrame+1,"final displacement run then nextframe idle");Check(maxMove<.034&&movingFrames>=72,"200ms .4m jumps replaced only by received segment replay");
   target.Action("hurt",.5);var timer=Field<double>(target,"_actionTime");smooth.Retire();target.UpdateState(target.Position,false,false,true);Check((bool)Invoke(target,"ApplyOrdinaryMonsterFacing",row,1L,1L,0d,1d)!,"hurt facing preserved");target._Process(1d/60);Check(target.CurrentClip=="hurt"&&Field<double>(target,"_actionTime")<timer,"replay retirement never overrides original hurt");
   smooth.Invalidate();Check(!smooth.TryView(row.EntityId,out _),"death retirement blocks old display");
   System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://segment-actor-result.json"),JsonSerializer.Serialize(new{passed=true,checks,classification="actual-original-monster-Actor-with-independent-display-component-not-Main",maxMove,legacyMaxMove,movingFrames,stoppedFrames,arrivalFrame,idleFrame,evidence,trace},new JsonSerializerOptions{WriteIndented=true}));
   GD.Print($"PASS {checks} real source Actor independent segmented replay checks; NOT production Main");GetTree().Quit(0);
  }
  catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
 }
}

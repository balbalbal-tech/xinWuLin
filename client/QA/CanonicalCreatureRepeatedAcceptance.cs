using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.World;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;
// Synthetic TCP only; exercises actual MobileUnhandledInput mouse/Space and existing renderer.
public partial class CanonicalCreatureRepeatedAcceptance:Node
{
 private BusinessMain? main;private readonly List<string> checks=[];
 private static object? Field(object o,string n)=>o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(o);
 private static void Set(object o,string n,object? value)=>o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(o,value);
 private void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);checks.Add(name);GD.Print("PASS REPEATED_NPC "+name);}
 private async Task Until(Func<bool> condition,string name){long end=System.Environment.TickCount64+60000;while(!condition()){if(System.Environment.TickCount64>end)throw new TimeoutException(name);main?._Process(.016);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}}
 private void Input(InputEvent e)=>typeof(BusinessMain).GetMethod("MobileUnhandledInput",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(main,[e]);
 public override async void _Ready()
 {
  string? output=null;
  try{
   var args=OS.GetCmdlineUserArgs();int at=Array.IndexOf(args,"--ordinary-repeated-output");if(at<0||at+1>=args.Length)throw new InvalidOperationException("fresh output required");string requested=args[at+1];if(!Path.IsPathRooted(requested)||Directory.Exists(requested)||File.Exists(requested))throw new InvalidOperationException("fresh output required");Directory.CreateDirectory(requested);output=requested;
   var nav=MobileOnePathState.LoadNavigation(ProjectSettings.GlobalizePath("res://assets/maps/10025_quanzhou/navigation.json.gz"));Vector3f origin=default;bool found=false;
   for(float x=72;x<77&&!found;x+=.25f)for(float z=77;z<82;z+=.25f)if(nav.ContainsSegment(new(x,0,z),new(x+2,0,z))){origin=new(x,0,z);found=true;break;}
   Check(found,"verified scene clear segment near actual NPC");OrdinaryRepeatedFixture.Position=origin;await using var f=await OrdinaryRepeatedFixture.Open();var c=f.Client;
   main=new BusinessMain{WorldProfileOverride=BusinessWorldProfile.MobileDecompressedBootstrapV1};AddChild(main);main.SetProcess(false);Set(main,"_mobile",c);Set(main,"_authenticated",true);Set(main,"_selected",77u);
   var view=(AdventureView)Field(main,"_adventure")!;await f.Authenticate();await f.Loading();await Until(()=>c.Phase==MobileBootstrapPhase.AwaitingEnter,"geometry");Check((await f.Read()).Opcode==45,"geometry original45");await f.EnterHero();await Until(()=>view.HeroReady,"actual Hero");
   var npc=ObjGuid.Create(24849,10);await f.SendWorld(MobileWorldCodec.EncodeCreateObject(new(npc,OrdinaryRepeatedFixture.Npc()),OrdinaryRepeatedFixture.HeroGuid));await Until(()=>Field(view,"ordinaryObjects") is OrdinaryObjectActorAdapter{ActorCount:1},"actual NPC before speed");
   var adapter=(OrdinaryObjectActorAdapter)Field(view,"ordinaryObjects")!;var actor=adapter.Actor(npc)!;var npcId=actor.GetInstanceId();var npcPos=actor.Position;var entry=c.OrdinaryScope!.Registry.FindController(npc)!;var hero=(ActorView)Field(view,"_player")!;
   Check(actor.SourceMeshCount>0&&!c.RepeatedPath!.CanClick,"NPC real mesh before56 independent ofHero speed");
   await f.SendWorld(MobileWorldCodec.EncodeSpeedSettings(new(17,23,4)));await Until(()=>c.RepeatedPath!.CanClick,"speed ready");Check((await f.Read()).Opcode==57,"existing57 before input");
   var camera=(Camera3D)Field(view,"_camera")!;var target=new Vector3(origin.X+2,0,-origin.Z);var screen=camera.UnprojectPosition(target);var start=hero.Position;
   Input(new InputEventMouseButton{Pressed=true,ButtonIndex=MouseButton.Left,Position=screen});var walk=await f.Read();Check(walk.Opcode==47&&c.RepeatedPath!.Motion.Moving,"actual mouse handler emits47");
   for(int i=0;i<8;i++){main._Process(.016);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
   Check(hero.Position.DistanceTo(start)>.05f&&c.RepeatedPath!.Motion.Moving,"actual Hero Actor advances under repeated render state");
   Check(actor.GetInstanceId()==npcId&&actor.Position==npcPos&&ReferenceEquals(entry,c.OrdinaryScope.Registry.FindController(npc)),"moving Hero preserves NPC Actor position and creation");
   Input(new InputEventKey{Pressed=true,Echo=false,Keycode=Key.Space});Check((await f.Read()).Opcode==49,"actual Space handler emits49");main._Process(.016);Check(!c.RepeatedPath!.Motion.Moving,"Space stops repeated prediction");
   var stopped=hero.Position;for(int i=0;i<3;i++){main._Process(.016);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}Check(hero.Position.IsEqualApprox(stopped),"stopped Hero stays fixed across frames");
   Input(new InputEventMouseButton{Pressed=true,ButtonIndex=MouseButton.Left,Position=screen});Check((await f.Read()).Opcode==47,"next actual click after stop reuses movement channel");
   var movement=c.RepeatedPath!;var scope=c.OrdinaryScope;await f.SendWorld(MobileWorldCodec.EncodeLeaveMap(new(OrdinaryRepeatedFixture.HeroGuid,OrdinaryRepeatedFixture.Instance)));await Until(()=>c.Phase==MobileBootstrapPhase.AwaitingLoad,"43");main._Process(.016);Check(movement.IsRetired&&c.TransitionMotion is {Moving:false}&&adapter.Actor(npc)?.GetInstanceId()==npcId,"43 stops actual Hero while retaining NPC");
   f.ClosePeer();await Until(()=>Field(main,"_mobile") is null,"EOF");Check(!scope!.Registry.Active&&adapter.ActorCount==0,"EOF removes retained NPCscope");
   File.WriteAllText(Path.Combine(output,"report.json"),JsonSerializer.Serialize(new{status="PASS",checks=checks.Count,passed=checks,syntheticPeer=true,actualGodot=true,actualMouseAndSpaceHandler=true,actualHost=false}));GetTree().Quit(0);
  }catch(Exception error){GD.PrintErr("REPEATED_NPC_QA_FAILED "+error);try{if(output is not null)File.WriteAllText(Path.Combine(output,"failure.json"),JsonSerializer.Serialize(new{error=error.ToString(),passed=checks}));}catch(IOException e){GD.PrintErr(e.Message);}finally{GetTree().Quit(1);}}
 }
}

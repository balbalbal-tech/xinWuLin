using System.Security.Cryptography;
using System.Text.Json;
using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.World;

internal static class Program
{
 static int checks;
 static void Check(bool yes,string label){if(!yes)throw new Exception("FAIL "+label);Console.WriteLine("PASS "+label);checks++;}
 static void Main(string[] args)
 {
  var scope=new New_OrdinaryRenderScope();var entry=new New_OrdinaryObject();scope.Entry=entry;
  var owner=new MobileBootstrapClient{RemotePlayerScope=scope};var actor=new ActorView();
  var adapter=new OrdinaryObjectActorAdapter{Scope=scope,Actor=actor};var adventure=new AdventureView(adapter);
  var ui=new TestUi();var main=new BusinessMain(owner,adventure,ui);main.Choose(entry);main.Tick();
  Check(ui.Observed==1,"actual selected-player process still updates original information UI");
  Check(ReferenceEquals(main.SelectedEntry,entry),"existing selected creation retained");
  if(args.Contains("--baseline"))
  {
   Check(adventure.Marker is null,"BASELINE REPRODUCED: valid selected remote player has no original marker");
   main.Clear();Check(main.SelectedEntry is null&&ui.Cleared==1,"baseline original explicit clear remains valid");
   Console.WriteLine($"BASELINEPASS {checks}; actual production selection methods, engine/registry doubles");return;
  }
  Check(adventure.Marker is {Target:not null} marker&&ReferenceEquals(marker.Target,actor),"actual production view binds original marker to current rendered player");
  Check(adventure.Marker!.Name=="MobileRemoteTarget_sfx_ty1003"&&adapter.Children.Count==1,"one original marker per remote view");
  var firstMarker=adventure.Marker!;var token=firstMarker.Identity;main.Tick();
  Check(ReferenceEquals(firstMarker,adventure.Marker)&&ReferenceEquals(firstMarker.Identity,token)&&adapter.Children.Count==1,"same selection reuses marker and immutable identity");
  main.Clear();Check(firstMarker.Target is null&&ui.Cleared==1&&main.SelectedEntry is null,"explicit clear retires marker and information together");
  main.Choose(entry);main.Tick();scope.Projection=new(){Dead=true};main.Tick();
  Check(firstMarker.Target is null&&main.SelectedEntry is null,"projected death retires selection without drawing corpse");
  scope.Projection=new(){Health64=0};main.Choose(entry);main.Tick();
  Check(firstMarker.Target is null&&main.SelectedEntry is null,"known zero health clears marker");
  scope.Projection=new();main.Choose(entry);main.Tick();entry.Body.Unit.IsDead=true;main.Tick();
  Check(firstMarker.Target is null&&main.SelectedEntry is null,"actual snapshot death fails existing admission gate");
  entry.Body.Unit.IsDead=false;main.Choose(entry);main.Tick();entry.DeathIdentity=new();main.Tick();
  Check(firstMarker.Target is null&&main.SelectedEntry is null,"same-Pump death/revive identity retires old selection");
  main.Choose(entry);main.Tick();entry.CreationIdentity=new();main.Tick();
  Check(firstMarker.Target is null&&main.SelectedEntry is null,"same GUID replacement cannot inherit old marker");
  main.Tick();Check(firstMarker.Target is null,"new creation is not automatically selected");
  main.Choose(entry);main.Tick();adventure.InRange=false;main.Tick();
  Check(firstMarker.Target is null&&main.SelectedEntry is null,"existing source-range exit also clears visual");adventure.InRange=true;
  main.Choose(entry);main.Tick();owner.Connection.Connected=false;main.Tick();
  Check(firstMarker.Target is null&&main.SelectedEntry is null,"disconnect closes marker through existing owner gate");owner.Connection.Connected=true;
  main.Choose(entry);main.Tick();owner.RemotePlayerScope=new();main.Tick();
  Check(firstMarker.Target is null&&main.SelectedEntry is null,"map scope replacement closes marker");owner.RemotePlayerScope=scope;
  main.Choose(entry);main.Tick();scope.Known=false;main.Tick();
  Check(firstMarker.Target is null&&main.SelectedEntry is null,"83 or registry retirement clears marker");scope.Known=true;
  main.Choose(entry);main.Tick();adapter.Actor=null;main.Tick();
  Check(firstMarker.Target is null,"missing rendered actor never leaves prior ground marker");adapter.Actor=actor;
  main.Tick();Check(ReferenceEquals(firstMarker.Target,actor),"same current selected actor can become rendered again");
  actor.Dead=true;main.Tick();Check(firstMarker.Target is null,"actor dead gate rejects marker even before UI snapshot changes");actor.Dead=false;
  var staleScope=new New_OrdinaryRenderScope{Entry=entry};adventure.SyncMobileRemotePlayerVisualSelection(staleScope,entry,new());
  Check(firstMarker.Target is null,"renderer scope mismatch rejects direct synchronization");
  entry.Guid=new(10,43);adventure.SyncMobileRemotePlayerVisualSelection(scope,entry,new());Check(firstMarker.Target is null,"ordinary NPC cannot enter remote marker domain");
  entry.Guid=scope.Hero;adventure.SyncMobileRemotePlayerVisualSelection(scope,entry,new());Check(firstMarker.Target is null,"Hero cannot enter remote marker domain");entry.Guid=new(11,43);
  main.Choose(entry);main.Tick();adventure.HeroReady=false;main.Tick();Check(firstMarker.Target is null,"unready view does not draw selection");adventure.HeroReady=true;
  main.Choose(entry);main.Tick();firstMarker.Queued=true;main.Tick();Check(!ReferenceEquals(firstMarker,adventure.Marker)&&adapter.Children.Count==2,"retired view node is recreated without reusing queued marker");
  main.Clear();Check(adventure.Marker!.Target is null,"explicit clear targets current replacement marker");
  string root=args.Single(a=>!a.StartsWith("--",StringComparison.Ordinal));
  foreach(var pair in new[]{("selection-source.json","8f718941d708478d16af937bf5d6919927f33c674b682f81766ce3199a46d790"),("white_01.png","0365e22b7f84c8c2704b0e85bf09fb8149f2a51579700dbe59fc2492188486f0"),("aureole_01.png","31b1d04266a9b52ae61d80b7dd0170b4c1501e5d71b00fcc8829d8e28327932f")})
   Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,"client/World/TargetSelection/Source",pair.Item1)))).ToLowerInvariant()==pair.Item2,"unchanged original resource "+pair.Item1);
  using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"client/World/TargetSelection/Source/selection-source.json")));
  Check(doc.RootElement.GetProperty("Vertices").GetArrayLength()==72&&doc.RootElement.GetProperty("Indices").GetArrayLength()==96&&doc.RootElement.GetProperty("Layers").GetArrayLength()==2,"original mesh and two layers retained");
  string input=File.ReadAllText(Path.Combine(root,"client/Business/BusinessMain.MobileNpcInput.cs"));
  Check(input.Contains("if (MobileRemotePlayerInput(e)) { ClearMobileCombatTarget(); return true; }")&&input.Contains("ClearMobileRemotePlayerSelection();"),"existing remote/monster/NPC selection takeover hooks remain present (source assertion)");
  Console.WriteLine($"FINALPASS {checks}; linked actual selection/view methods; engine, actor and registry doubles; no GUI");
 }
}

namespace Godot
{
 public class GodotObject { public bool Valid=true;public static bool IsInstanceValid(GodotObject? o)=>o is{Valid:true}; }
 public class Node:GodotObject { public string Name="";public bool Queued;public bool IsQueuedForDeletion()=>Queued; }
 public readonly record struct Vector2(float X,float Y);
 public class InputEvent { }
 public class InputEventKey:InputEvent { public bool Pressed;public Key Keycode; }
 public class InputEventMouseButton:InputEvent { public bool Pressed;public MouseButton ButtonIndex;public Vector2 Position; }
 public enum Key{Escape} public enum MouseButton{Left}
 public sealed class Viewport {public object GetScreenTransform()=>new();public void SetInputAsHandled(){} }
}
namespace Jianxia2.Client.World
{
 public sealed class SourceClickGesture {public void Cancel(){}public void Observe(InputEvent e,object t){}public void Begin(InputEventMouseButton e,object t){}public bool TryRelease(InputEventMouseButton e)=>true;public static bool IsPointerOverGui(Viewport v,Vector2 p)=>false;}
 public class ActorView:Node {public bool Dead;}
 public sealed class OriginalTargetSelection:Node {public ActorView? Target;public object? Identity;public void Clear(){Target=null;Identity=null;}public bool BindLocal(object id,ActorView actor){Identity=id;Target=actor;return true;}}
}
namespace Jianxia2.Client.Networking.OrdinaryObjects
{
 public readonly record struct TestGuid(int TypeId,int Uid);
 public sealed class TestUnit {public bool IsDead;}
 public sealed class TestBody {public TestUnit Unit=new();}
 public sealed record TestSnapshot(TestBody Body);
 public sealed class New_OrdinaryObject {public TestGuid Guid=new(11,43);public object CreationIdentity=new(),DeathIdentity=new();public TestBody Body=new();public TestSnapshot Snapshot()=>new(Body);}
 public sealed record TestProjection {public bool Dead{get;init;}public long Health64{get;init;}=100;}
 public sealed class TestRegistry {public bool Active=true;}
 public sealed class New_OrdinaryRenderScope {public New_OrdinaryObject? Entry;public bool Known=true;public TestGuid Hero=new(11,42);public TestRegistry Registry=new();public TestProjection Projection=new();public bool Current(New_OrdinaryObject e)=>Known&&ReferenceEquals(Entry,e);public TestProjection Project(New_OrdinaryObject e)=>Projection;}
}
namespace Jianxia2.Client.Networking.MobileBootstrap
{
 public enum MobileBootstrapPhase{InMap}
 public sealed class TestConnection {public bool Connected=true;}
 public sealed class MobileBootstrapClient {public MobileBootstrapPhase Phase=MobileBootstrapPhase.InMap;public New_OrdinaryRenderScope? RemotePlayerScope;public TestConnection Connection=new();}
}
namespace Jianxia2.Client.Business
{
 internal sealed class OrdinaryObjectActorAdapter:Node {public New_OrdinaryRenderScope Scope=new();public ActorView? Actor;public List<Node> Children=[];public ActorView? CurrentRenderedSelection(New_OrdinaryObject e)=>Scope.Current(e)?Actor:null;public void AddChild(Node n)=>Children.Add(n);}
 internal partial class AdventureView
 {
  public bool HeroReady=true,InRange=true;private OrdinaryObjectActorAdapter? remotePlayers;
  public AdventureView(OrdinaryObjectActorAdapter adapter){remotePlayers=adapter;}
  public OriginalTargetSelection? Marker=>_mobileRemotePlayerSelectionMarker;
  public New_OrdinaryObject? PickMobileRemotePlayer(Vector2 p,bool physics)=>remotePlayers?.Scope.Entry;
  public bool MobileRemotePlayerInSourceRange(New_OrdinaryRenderScope s,New_OrdinaryObject e)=>InRange;
  public void ClearMobileNpcVisualSelection(){}
 }
 internal sealed class TestUi {public bool ModalOpen=false;public string Page="adventure";public int Cleared,Observed;public void ClearMobileRemotePlayer()=>Cleared++;public void ObserveMobileRemotePlayer(TestProjection p)=>Observed++;}
 public partial class BusinessMain
 {
  private bool MobileBootstrapEnabled=true,_worldProfileRejected=false,_mobileExiting=false,_leaving=false,_logoutPending=false;
  private readonly TestUi _ui;private readonly AdventureView _adventure;private MobileBootstrapClient? _mobile;
  private object? _mobileNpcChosen=null,_mobileNpcChosenDeath=null;
  internal BusinessMain(MobileBootstrapClient owner,AdventureView view,TestUi ui){_mobile=owner;_adventure=view;_ui=ui;}
  private Viewport GetViewport()=>new();private void CancelMobileNpcInput(){}private void CancelMobileNpcApproach(){}
  internal void Choose(New_OrdinaryObject e){_mobileRemoteChosen=new(_mobile!,_mobile!.RemotePlayerScope!,e,e.CreationIdentity,e.DeathIdentity);}
  internal New_OrdinaryObject? SelectedEntry=>_mobileRemoteChosen?.Entry;
  internal void Tick()=>ProcessMobileRemotePlayerSelection();internal void Clear()=>ClearMobileRemotePlayerSelection();
  internal bool HasNpcChoice=>_mobileNpcChosen is not null||_mobileNpcChosenDeath is not null;
 }
}

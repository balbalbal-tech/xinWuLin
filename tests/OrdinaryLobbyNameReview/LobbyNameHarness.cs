using Godot;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking;
using Jianxia2.Client.UI;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
public partial class LobbyNameHarness:Node
{
 const BindingFlags Private=BindingFlags.NonPublic|BindingFlags.Instance;
 static void Set(object target,string name,object? value)=>target.GetType().GetField(name,Private)!.SetValue(target,value);
 static T Get<T>(object target,string name)=>(T)target.GetType().GetField(name,Private)!.GetValue(target)!;
 static object? Call(object target,string name,params object[] args)=>target.GetType().GetMethod(name,Private)!.Invoke(target,args);
 static string? Property(object target,string name)=>(string?)target.GetType().GetProperty(name,Private)!.GetValue(target);
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 int checks;void Check(bool ok,string text){if(!ok)throw new Exception("FAIL "+text);GD.Print($"PASS {++checks} {text}");}
 public override async void _Ready()
 {
  var main=new NewConfiguredWorldMain();var transport=Get<GameConnection>(main,"connection");var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();var accepting=listener.AcceptTcpClientAsync();ActorView? hero=null;NewConfiguredSourceHudView? hud=null;CanvasLayer? canvas=null;
  try
  {
   Check(await transport.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"real current transport lease for isolated projection fixture");using var peer=await accepting;
   var options=new NewConfiguredWorldClientOptions("/tmp/maps","/tmp/pop","",9007){OrdinaryLobbyEnabled=true,DirectoryTokenFile="/tmp/directory"};Set(main,"generation",1);Set(main,"options",options);
   object lease=new();var sent=new List<NewCharacterLobbyRequest>();var wire=new NewNamedLobbyWireClient((_,r)=>sent.Add(r));string dir=Guid.NewGuid().ToString("N"),session=Guid.NewGuid().ToString("N");var row=new NewCharacterDirectoryRow(Guid.NewGuid().ToString("N"),"exact-selected-character","𐐀青河二",2,NewNamedCharacterNamePolicy.Id);
   byte[] Reply(NewCharacterLobbyRequest r,string code,NewCharacterDirectoryListing? list=null,NewCharacterLobbySelectionResult? selection=null)=>JsonSerializer.SerializeToUtf8Bytes(new NewCharacterLobbyResult(1,NewOrdinaryCharacterLobbyProtocol.Mode,r.RequestId,r.Operation,true,code,session,list,null,selection),NewConfiguredWorldContract.Json);
   wire.Authenticate(lease,new string('a',64));wire.Admit(lease,Reply(sent.Last(),"authenticated",new(dir,1,[row])));wire.State.Selector.RequestSelect(wire.State.Selector.Current!,row.SlotId);wire.Admit(lease,Reply(sent.Last(),"selected_awaiting_gameplay_join",selection:new(Guid.NewGuid().ToString("N"),dir,1,row)));var handoff=wire.AwaitingGameplay!;
   Set(main,"lobbyWire",wire);Set(main,"lobbyLease",lease);Set(main,"lobbyTransport",transport);Set(main,"lobbyGeneration",1);Set(main,"lobbyReceiveGeneration",transport.CaptureReceiveLease().Generation);Set(main,"lobbyJoining",handoff);Set(main,"ordinaryLifeCharacter",row.CharacterId);
   canvas=new();AddChild(canvas);Call(main,"CreateLobbyViews",canvas);
   Check(Property(main,"CurrentLobbyCharacterName") is null&&Property(main,"OrdinaryHeroDisplayName")=="新侠客","prepared selection alone cannot replace fallback hero name");
   var join=wire.ConsumeGameplayJoin(lease,handoff,new(1,NewConfiguredWorldContract.Profile,"local","UNTRUSTED_ALIAS","catalog",""))!;Check(join.CharacterName=="UNTRUSTED_ALIAS"&&Property(main,"CurrentLobbyCharacterName") is null,"local Join name is not used as authoritative projection");
   var admitted=new NewConfiguredWorldJoinResult(true,"ok","catalog",new(25,1000025,1,1,0,0)){OrdinaryPlayerLifeCharacterId=row.CharacterId};Call(main,"CompleteLobbyJoin",admitted);
   Check(wire.EnteredWorld&&Property(main,"CurrentLobbyCharacterName")==row.Name&&Property(main,"OrdinaryHeroDisplayName")==row.Name,"isolated already-admitted Join hook captures exact selected row not local alias");
   hud=new();AddChild(hud);hud.Configure(()=>{},()=>{});hud.Present(true,null,null,false,false);hud.PresentConfirmedName(Property(main,"CurrentLobbyCharacterName"));var source=Nodes(hud).OfType<SourcePrefabView>().Single();var label=source.Component<Label>("$playerName")!;
   Check(label.Text==row.Name&&label.TooltipText==row.Name&&label.ClipText,"actual original playerName control preserves exact Unicode name with bounded display/full tooltip");
   hero=new();AddChild(hero);Call(hero,"InitializeNewWorldMotionHero",1u,Property(main,"OrdinaryHeroDisplayName")!,Colors.White);Check(Nodes(hero).OfType<Label3D>().Single(x=>x.Name=="NewWorldMotionHeroName").Text==row.Name,"actual original hero name Label3D uses the admitted name");
   Set(main,"ordinaryLifeCharacter","different-character");Check(Property(main,"CurrentLobbyCharacterName") is null&&Property(main,"OrdinaryHeroDisplayName")=="新侠客","different real life identity cannot borrow selected name");hud.PresentConfirmedName(Property(main,"CurrentLobbyCharacterName"));Check(label.Text=="角色 · 服务端数据","readonly HUD clears old name when identity no longer matches");
   Set(main,"ordinaryLifeCharacter",row.CharacterId);Set(main,"generation",2);Check(Property(main,"CurrentLobbyCharacterName") is null,"old connection generation cannot keep name");Set(main,"generation",1);
   Set(main,"options",options with{OrdinaryLobbyEnabled=false});Check(Property(main,"CurrentLobbyCharacterName") is null&&Property(main,"OrdinaryHeroDisplayName")=="新侠客","direct-root path retains old fallback name");Set(main,"options",options);
   bool rejected=false;try{hud.PresentConfirmedName("a\u0301");}catch(InvalidDataException){rejected=true;}Check(rejected,"HUD rejects invalid/noncanonical label input rather than silently normalizing");
   Call(main,"RetireLobby");Check(Get<NewCharacterDirectoryRow?>(main,"lobbyAdmittedCharacter") is null&&Property(main,"CurrentLobbyCharacterName") is null&&!wire.EnteredWorld,"retirement clears selected-name cache and entered state");
   GD.Print($"LOBBY_NAME {checks} PASS; original HUD/hero controls with isolated admitted-hook fixture, full Main TCP tested separately");
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);return;}
  finally
  {
   transport.Dispose();listener.Stop();hero?.QueueFree();hud?.QueueFree();canvas?.QueueFree();main.Free();for(int i=0;i<4;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();
  }
  GetTree().Quit();
 }
}

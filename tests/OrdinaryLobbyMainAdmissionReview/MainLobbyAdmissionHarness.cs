using Godot;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
public partial class MainLobbyAdmissionHarness:Node
{
 const BindingFlags Private=BindingFlags.NonPublic|BindingFlags.Instance;
 static void Set(object target,string name,object? value)=>target.GetType().GetField(name,Private)!.SetValue(target,value);
 static T Get<T>(object target,string name)=>(T)target.GetType().GetField(name,Private)!.GetValue(target)!;
 static object? Call(object target,string name,params object[] args)=>target.GetType().GetMethod(name,Private)!.Invoke(target,args);
 int checks;void Check(bool ok,string msg){if(!ok)throw new Exception("FAIL "+msg);GD.Print($"PASS {++checks} {msg}");}
 public override async void _Ready()
 {
  try
  {
   await Case(false);await Case(true);
   GD.Print($"LOBBY_MAIN_ADMISSION {checks} PASS; actual Main Receive with synthetic minimal mode/selection and real transport lease, not full normal gameplay acceptance");GetTree().Quit();
  }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
 async Task Case(bool unavailable)
 {
  var main=new NewConfiguredWorldMain();var q1=new NewConfiguredQuest1201Client();var q2=new NewConfiguredQuest1202Client();AddChild(q1);AddChild(q2);
  var transport=Get<GameConnection>(main,"connection");var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();var accepting=listener.AcceptTcpClientAsync();Check(await transport.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"actual owned transport lease established without gameplay claims");using var peer=await accepting;
  try
  {
   Set(main,"generation",1);Set(main,"options",new NewConfiguredWorldClientOptions("/tmp/catalog","/tmp/pop","",9007){OrdinaryLobbyEnabled=true,DirectoryTokenFile="/tmp/directory"});Set(main,"questClient",q1);Set(main,"quest1202",q2);Set(main,"catalogHash","catalog");
   NewConfiguredMap[] maps=unavailable?[new(25,1000025,25,"10025_quanzhou","泉州",false,"SourceReferenceConversionFailed",null,null,null,null)]:[];
   Set(main,"configuration",new NewConfiguredWorldConfiguration(1,NewConfiguredWorldContract.Profile,"source","world","identity",false,maps));Call(main,"BeginOrdinaryMotionRequest");
   object lease=new();var sent=new List<NewCharacterLobbyRequest>();var wire=new NewNamedLobbyWireClient((_,r)=>sent.Add(r));var dir=Guid.NewGuid().ToString("N");var session=Guid.NewGuid().ToString("N");var row=new NewCharacterDirectoryRow(Guid.NewGuid().ToString("N"),"selected-character","新角色",2,NewOrdinaryCharacterDirectoryContract.NamePolicyId);
   byte[] Reply(NewCharacterLobbyRequest r,string code,NewCharacterDirectoryListing? listing=null,NewCharacterLobbySelectionResult? selection=null)=>JsonSerializer.SerializeToUtf8Bytes(new NewCharacterLobbyResult(1,NewOrdinaryCharacterLobbyProtocol.Mode,r.RequestId,r.Operation,true,code,session,listing,null,selection),NewConfiguredWorldContract.Json);
   wire.Authenticate(lease,new string('a',64));wire.Admit(lease,Reply(sent.Last(),"authenticated",new(dir,1,[row])));wire.State.Selector.RequestSelect(wire.State.Selector.Current!,row.SlotId);wire.Admit(lease,Reply(sent.Last(),"selected_awaiting_gameplay_join",selection:new(Guid.NewGuid().ToString("N"),dir,1,row)));var handoff=wire.AwaitingGameplay!;wire.ConsumeGameplayJoin(lease,handoff,new(1,NewConfiguredWorldContract.Profile,"local","", "catalog",""));
   Set(main,"lobbyWire",wire);Set(main,"lobbyLease",lease);Set(main,"lobbyTransport",transport);Set(main,"lobbyGeneration",1);Set(main,"lobbyReceiveGeneration",transport.CaptureReceiveLease().Generation);Set(main,"lobbyJoining",handoff);
   var selected=wire.State.PendingMutation;var join=new NewConfiguredWorldJoinResult(true,"ok","catalog",new(25,1000025,1,1,0,0));string failure="";
   try{Call(main,"Receive",new Packet(NewConfiguredWorldContract.JoinResult,JsonSerializer.SerializeToUtf8Bytes(join,NewConfiguredWorldContract.Json)));}
   catch(TargetInvocationException e)when(e.InnerException is InvalidDataException bad){failure=bad.Message;}
   Check(failure==(unavailable?"configured_world_navigation_runtime_unavailable":"configured_world_unknown_map"),"actual Main performs full map admission before completing selection: "+failure);
   Check(!wire.EnteredWorld&&ReferenceEquals(wire.State.PendingMutation,selected),"failed map admission cannot settle or replace selected request");
   Call(main,"RetireLobby");Check(!wire.EnteredWorld&&wire.State.PendingMutation is not null,"normal lobby retirement keeps failed-entry selection unresolved");
  }
  finally{transport.Dispose();listener.Stop();main.Free();q1.QueueFree();q2.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 }
}

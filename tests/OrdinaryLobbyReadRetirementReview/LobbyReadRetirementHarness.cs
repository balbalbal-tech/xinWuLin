using Godot;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
public partial class LobbyReadRetirementHarness:Node
{
 const BindingFlags Private=BindingFlags.NonPublic|BindingFlags.Instance;
 static void Set(object target,string name,object? value)=>target.GetType().GetField(name,Private)!.SetValue(target,value);
 static T Get<T>(object target,string name)=>(T)target.GetType().GetField(name,Private)!.GetValue(target)!;
 static object? Call(object target,string name,params object[] args)=>target.GetType().GetMethod(name,Private)!.Invoke(target,args);
 int checks;void Check(bool ok,string message){if(!ok)throw new Exception("FAIL "+message);GD.Print($"PASS {++checks} {message}");}
 public override async void _Ready()
 {
  try{await Case(true);await Case(false);GD.Print($"LOBBY_MAIN_READ_RETIREMENT {checks} PASS; actual Main readonly-flight timers with synthetic shared replies/real lease, no root mutation");GetTree().Quit();}
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
 async Task Case(bool outcome)
 {
  var main=new NewConfiguredWorldMain();var transport=Get<GameConnection>(main,"connection");var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();var accepting=listener.AcceptTcpClientAsync();Check(await transport.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"real transport lease for retired readonly fixture");using var peer=await accepting;
  var canvas=new CanvasLayer();AddChild(canvas);var status=new Label();AddChild(status);
  try
  {
   Set(main,"generation",1);Set(main,"options",new NewConfiguredWorldClientOptions("/tmp/catalog","/tmp/pop","",9007){OrdinaryLobbyEnabled=true,DirectoryTokenFile="/tmp/directory"});Set(main,"status",status);Call(main,"CreateLobbyViews",canvas);
   object lease=new();Set(main,"lobbyLease",lease);Set(main,"lobbyTransport",transport);Set(main,"lobbyGeneration",1);Set(main,"lobbyReceiveGeneration",transport.CaptureReceiveLease().Generation);
   var timers=Get<Dictionary<long,long>>(main,"lobbyFlights");var clock=Get<TimeProvider>(main,"combatClock");var sent=new List<NewCharacterLobbyRequest>();var wire=new NewNamedLobbyWireClient((_,r)=>{sent.Add(r);timers.Add(r.RequestId,clock.GetTimestamp());});Set(main,"lobbyWire",wire);
   var capturedType=typeof(NewConfiguredWorldMain).Assembly.GetType("Jianxia2.Client.Business.NewKillTaskInboundLease")!;var captured=Activator.CreateInstance(capturedType,transport,1,transport.CaptureReceiveLease().Generation)!;
   string dir=Guid.NewGuid().ToString("N"),session=Guid.NewGuid().ToString("N");var old=new NewCharacterDirectoryRow(Guid.NewGuid().ToString("N"),"old-character","原角色",1,NewOrdinaryCharacterDirectoryContract.NamePolicyId);var listing=new NewCharacterDirectoryListing(dir,1,[old]);
   byte[] Reply(NewCharacterLobbyRequest r,string code,NewCharacterDirectoryListing? list=null,NewCharacterCreationOutcome? creation=null)=>JsonSerializer.SerializeToUtf8Bytes(new NewCharacterLobbyResult(1,NewOrdinaryCharacterLobbyProtocol.Mode,r.RequestId,r.Operation,true,code,session,list,creation),NewConfiguredWorldContract.Json);
   void MainReply(byte[] bytes)=>Call(main,"ReceiveLobbyOrOther",captured,new Packet(NewOrdinaryCharacterLobbyProtocol.Result,bytes));
   wire.Authenticate(lease,new string('a',64));MainReply(Reply(sent.Last(),"authenticated",listing));
   wire.State.ShowCreator();wire.State.Creator.RequestCreate(wire.State.Creator.Current!,2,"新角色");var create=sent.Last();if(outcome)wire.State.RequestOutcome();else wire.State.RequestList();var retired=sent.Last();
   var made=new NewCharacterDirectoryRow(Guid.NewGuid().ToString("N"),"new-character","新角色",2,NewOrdinaryCharacterDirectoryContract.NamePolicyId);MainReply(Reply(create,"created",creation:new("Committed",dir,2,create.OperationId!.Value,made)));
   Check(!timers.ContainsKey(retired.RequestId),"actual Main removes exactly state-retired "+(outcome?"Outcome":"List")+" timeout without waiting for any late packet");
   var latest=sent.Last();Check(latest.Operation==NewCharacterLobbyOperation.List&&latest.RequestId!=retired.RequestId&&timers.ContainsKey(latest.RequestId),"postcommit new List timeout is retained separately");
   MainReply(Reply(latest,"listed",listing with{Revision=2,Rows=[old,made]}));wire.State.ShowSelector();wire.State.Selector.RequestSelect(wire.State.Selector.Current!,made.SlotId);var select=sent.Last();var pending=wire.State.PendingMutation;var selectTime=timers[select.RequestId];
   // Simulate time well beyond the retired read deadline, but within current Select.
   long expired=clock.GetTimestamp()-(long)(31*clock.TimestampFrequency);Check(!timers.Values.Contains(expired)&&!timers.ContainsKey(retired.RequestId),"expired retired read is not a live timeout even if no reply ever arrives");
   Call(main,"RefreshLobby");Check(wire.IsAuthenticated&&ReferenceEquals(wire.State.PendingMutation,pending)&&timers[select.RequestId]==selectTime,"ordinary Main refresh does not falsely disconnect or unlock new Select");
   var late=outcome?Reply(retired,"observed",creation:new("Committed",dir,2,create.OperationId!.Value,made)):Reply(retired,"listed",listing);MainReply(late);
   Check(wire.IsAuthenticated&&ReferenceEquals(wire.State.PendingMutation,pending)&&timers.Count==1&&timers[select.RequestId]==selectTime,"fully matched late retired read cannot settle new Select or its own distinct timer");
   MainReply(late);Check(timers.Count==1&&timers[select.RequestId]==selectTime,"duplicate ignored retired packet cannot consume current Select timer");
   var forged=JsonSerializer.Deserialize<NewCharacterLobbyResult>(late,NewConfiguredWorldContract.Json)! with{RequestId=999999};MainReply(JsonSerializer.SerializeToUtf8Bytes(forged,NewConfiguredWorldContract.Json));Check(timers.Count==1&&timers[select.RequestId]==selectTime,"arbitrary ignored request id cannot clear a different pending timer");
  }
  finally{Call(main,"RetireLobby");transport.Dispose();listener.Stop();main.Free();canvas.QueueFree();status.QueueFree();for(int i=0;i<4;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 }
}

using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using static Test;
using Packet=Jianxia2.Shared.Packet;
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;

internal static class FacadeChecks
{
 internal static void Run()
 {
  using var f=new Fixture();f.Enter();var c=f.Client;var retired=c.RepeatedPath!;
  var gate=SendGate(c.Connection);gate.Wait();
  Check(c.RequestRepeatedPath(new(21,0,30)),"old map47 queued behind blocked writer");var operation=retired.ActiveOperation!;
  string leave=c.SendControl(Op.CharacterLeave,new EmptyRequest());gate.Release();
  Check(retired.IsRetired&&c.RepeatedPath is null,"leave synchronously retires predictor and queued scope");
  var packet=f.Read();Check(packet.Opcode==Op.CharacterLeave,"cancelled unsent47 cannot appear before leave");
  // Queued old-scope actor packet while Leaving is ignored, then correlated leave retires.
  f.SendWorld(MobileWorldCodec.EncodeStopNotification(new(Fixture.HeroGuid,1,Fixture.Position,new(0,0,1))));
  f.Send(Op.Result,new ActionResult{RequestId=leave,RequestOpcode=Op.CharacterLeave,Success=true});
  f.Until(()=>c.Phase==MobileBootstrapPhase.Authenticated);f.Enter(authenticate:false);
  Check(!ReferenceEquals(retired,c.RepeatedPath)&&!retired.TryComplete(operation),"reselect same hero does not revive old completion");
  Check(c.RequestRepeatedPath(new(21,0,30)),"new map movement tail not poisoned by old cancellation");
  Check(f.Read().Opcode==47,"new scope47 reaches same real TCP socket");
  var current=c.RepeatedPath!;f.CloseRemote();f.Until(()=>c.Phase==MobileBootstrapPhase.Disconnected);
  Check(current.IsRetired&&c.RepeatedPath is null&&!c.RequestRepeatedStop(),"EOF pump retires movement scope before further stop");
 }
 private sealed class Fixture:IDisposable
 {
  private readonly TcpListener listener=new(IPAddress.Loopback,0);
  private readonly TcpClient remote;
  internal readonly MobileBootstrapClient Client=new(true,()=>0,enableRepeatedPath:true);
  internal static ObjGuid HeroGuid=>ObjGuid.Create(77,11);
  internal static InstGuid Instance=>InstGuid.Create(1,25,1);
  internal static Vector3f Position=>new(20,0,30);
  internal Fixture(){listener.Start();var accepted=listener.AcceptTcpClientAsync();Check(Client.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port).GetAwaiter().GetResult(),"facade TCP connect");remote=accepted.GetAwaiter().GetResult();}
  internal Packet Read(){using var ct=new CancellationTokenSource(5000);return FrameCodec.ReadAsync(remote.GetStream(),ct.Token).GetAwaiter().GetResult()??throw new IOException("closed");}
  internal void Send<T>(ushort op,T value)=>remote.GetStream().Write(FrameCodec.EncodeJson(op,value));
  internal void SendWorld(MobilePacket p)=>remote.GetStream().Write(FrameCodec.Encode(p.Opcode,p.Payload));
  internal void Until(Func<bool> condition)=>Test.Until(()=>{Client.Pump();return condition();});
  internal void Enter(bool authenticate=true)
  {
   if(authenticate)
   {
    string id=Client.SendControl(Op.AuthRegister,new AuthRequest{Username="synthetic_peer",Password="not_an_account"});Check(Read().Opcode==Op.AuthRegister,"auth request");
    Send(Op.AuthResult,new AuthResult{RequestId=id,Success=true,Username="synthetic_peer",RuntimeMode="new-mobile-repeated-v1"});Until(()=>Client.Phase==MobileBootstrapPhase.Authenticated);
   }
   string select=Client.SendControl(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=77});Check(Read().Opcode==Op.CharacterSelect,"select request");
   Send(Op.Result,new ActionResult{RequestId=select,RequestOpcode=Op.CharacterSelect,Success=true});SendWorld(MobileWorldCodec.EncodeLoadMap(new(HeroGuid,Instance,new(20,0,30,0))));Until(()=>Client.Phase==MobileBootstrapPhase.Loading);
   Check(Client.CompleteMapLoad(Client.ScopeEpoch)&&Read().Opcode==45,"map45");
   SendWorld(MobileWorldCodec.EncodeEnterMap(new(HeroGuid,Instance,Position,new(0,0,1))));
   var hero=new HeroCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=Instance,Position=Position,Direction=new(0,0,1),ModelId=0},Unit=new(){CharPrototypeId=900},Player=new(){Name="测试",CreateConfigId=1011},Hero=new(){Inventory=new(){BagCapacity=40}}};hero.Values32[4]=1;hero.Values64[3]=hero.Values64[4]=100;
   SendWorld(MobileWorldCodec.EncodeCreateObject(new(HeroGuid,hero),HeroGuid));SendWorld(MobileWorldCodec.EncodeSpeedSettings(new(1,2,4)));
   Until(()=>Client.RepeatedPath is not null);
   using var nav=JsonDocument.Parse("""{"kind":"unity-native-navmesh-v16","vertices":[0,0,100,0,100,100,0,100],"polygons":[{"vertices":[0,1,2,3]}],"portals":[]} """);
   Client.RepeatedPath!.SetNavigation(NavigationMesh.FromJson(nav.RootElement));Until(()=>Client.RepeatedPath.CanClick);Check(Read().Opcode==57,"new scope57 before input");
   while(Client.ControlReplies.TryDequeue(out _)){}
  }
  internal void CloseRemote()=>remote.Dispose();
  public void Dispose(){Client.Dispose();remote.Dispose();listener.Stop();}
 }
}

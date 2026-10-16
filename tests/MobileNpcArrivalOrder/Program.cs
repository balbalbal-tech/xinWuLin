using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.QA;
using Jianxia2.Client.Networking;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
int checks=0;
void Check(bool ok,string message){if(!ok)throw new Exception(message);checks++;Console.WriteLine("PASS "+message);}
SemaphoreSlim Writer(MobileBootstrapClient c)=>(SemaphoreSlim)typeof(GameConnection).GetField("_sendLock",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(c.Connection)!;
// Public consumer-contract probe. BusinessMain's actual selection/death/distance
// gates are independently reviewed; this fixture does not instantiate Godot UI.
bool SendForReached(MobileBootstrapClient c,MobileRepeatedPathState path,MobilePathOperation operation)
 =>c.Connection.Connected&&ReferenceEquals(c.RepeatedPath,path)&&!path.IsRetired&&path.ActiveOperation is null&&ReferenceEquals(path.ReachedOperation,operation)&&!c.MovementWritesFailed&&c.MovementWritesCompleted&&c.TryRequestNpcMain(out _);
SingleThread.Run(async()=>{
 using var navDoc=JsonDocument.Parse("""{"kind":"unity-native-navmesh-v16","vertices":[0,0,100,0,100,100,0,100],"polygons":[{"vertices":[0,1,2,3]}],"portals":[]}""");
 var nav=NavigationMesh.FromJson(navDoc.RootElement);
 async Task<OrdinaryRepeatedFixture> Ready()
 {
  var f=await OrdinaryRepeatedFixture.Open(cross:true);await f.Authenticate();await f.Loading();Check(f.Client.CompleteMapLoad(f.Client.ScopeEpoch),"real45 admission");Check((await f.Read()).Opcode==45,"actual45 wire");await f.EnterHero();
  f.Client.RepeatedPath!.SetNavigation(nav);
  await f.SendWorld(MobileWorldCodec.EncodeSpeedSettings(new(17,23,4)));await f.WaitIncoming();f.Client.Pump();Check((await f.Read()).Opcode==57,"real56/57 initialized path");
  var npc=OrdinaryRepeatedFixture.Npc();npc.Unit.CharPrototypeId=1449;npc.Locatable.ModelId=4134;npc.Creature.SpawnId=24860;npc.Creature.NameOverride="李丰收";npc.Locatable.Position=new(125.55599975585938f,0,52.40060043334961f);npc.Values32[24]=0;
  await f.SendWorld(MobileWorldCodec.EncodeCreateObject(new(ObjGuid.Create(24860,10),npc),OrdinaryRepeatedFixture.HeroGuid));await f.WaitIncoming();f.Client.Pump();
  Check(f.Client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(24860,10)) is not null,"real82 owner available for241");return f;
 }
 async Task Marker(OrdinaryRepeatedFixture f)
 {var marker=MobileWorldCodec.EncodePing();await f.Client.Connection.SendPacketAsync(new Jianxia2.Shared.Packet(marker.Opcode,marker.Payload));Check((await f.Read()).Opcode==3,"FIFO marker proves no preceding241");}
 await using(var f=await Ready())
 {
  var c=f.Client;var path=c.RepeatedPath!;var gate=Writer(c);await gate.WaitAsync();
  try{
   Check(c.RequestRepeatedPath(new(20.25f,0,30)),"path47 queued under real writer barrier");var op=path.ActiveOperation!;
   c.AdvanceRepeated(.125);Check(ReferenceEquals(path.ReachedOperation,op)&&path.ActiveOperation is null,"real movement Advance reaches endpoint and queues49");
   Check(!c.MovementWritesCompleted&&!SendForReached(c,path,op)&&!c.NpcDialogue.Pending,"arrival gate blocks241 behind asynchronous tail");
   Check(f.Available==0,"blocked writer emitted no packet");gate.Release();
   await f.Until(()=>c.MovementWritesCompleted);Check(SendForReached(c,path,op),"completed real tail permits241");
   var order=new[]{(await f.Read()).Opcode,(await f.Read()).Opcode,(await f.Read()).Opcode};Check(order.SequenceEqual(new ushort[]{47,49,241}),"actual TCP47 then49 then241");
  }finally{if(gate.CurrentCount==0)gate.Release();}
 }
 await using(var f=await Ready())
 {
  var c=f.Client;var path=c.RepeatedPath!;var gate=Writer(c);await gate.WaitAsync();
  try{
   Check(c.RequestRepeatedPath(new(20.25f,0,30)),"old approach accepted");var old=path.ActiveOperation!;c.AdvanceRepeated(.125);
   Check(c.RequestRepeatedPath(new(21,0,30)),"new movement replaces reached token");Check(path.ReachedOperation is null&&!SendForReached(c,path,old),"old arrival cannot emit241 after new click");gate.Release();await f.Until(()=>c.MovementWritesCompleted);
   Check((await f.Read()).Opcode==47&&(await f.Read()).Opcode==49&&(await f.Read()).Opcode==47,"replacement preserves already queued old49 before new47");Check(!SendForReached(c,path,old),"tail completion does not resurrect old approach");await Marker(f);
  }finally{if(gate.CurrentCount==0)gate.Release();}
 }
 await using(var f=await Ready())
 {
  var c=f.Client;var path=c.RepeatedPath!;var gate=Writer(c);await gate.WaitAsync();
  try{
   Check(c.RequestRepeatedPath(new(20.25f,0,30)),"pending path before map retirement");var op=path.ActiveOperation!;c.AdvanceRepeated(.125);
   await f.SendWorld(MobileWorldCodec.EncodeLeaveMap(new(OrdinaryRepeatedFixture.HeroGuid,OrdinaryRepeatedFixture.Instance)));await f.Until(()=>c.Phase==MobileBootstrapPhase.AwaitingLoad);
   Check(path.IsRetired&&path.ReachedOperation is null&&!SendForReached(c,path,op),"real43 cancels old arrival and movement scope");gate.Release();await f.Until(()=>c.MovementWritesCompleted);await Marker(f);
  }finally{if(gate.CurrentCount==0)gate.Release();}
 }
 await using(var f=await Ready())
 {
  var c=f.Client;var path=c.RepeatedPath!;var gate=Writer(c);await gate.WaitAsync();
  try{
   Check(c.RequestRepeatedPath(new(20.25f,0,30)),"pending path before actual EOF");var op=path.ActiveOperation!;c.AdvanceRepeated(.125);f.ClosePeer();await f.Until(()=>c.Phase==MobileBootstrapPhase.Disconnected);
   Check(!c.Connection.Connected&&path.IsRetired&&!SendForReached(c,path,op)&&!c.TryRequestNpcMain(out _),"real transport close blocks241 despite swallowed writer cancellation");gate.Release();
   await f.Reconnect();await f.Until(()=>c.MovementWritesCompleted);
   Check(!SendForReached(c,path,op)&&!c.TryRequestNpcMain(out _),"retired arrival cannot bind new socket");await Marker(f);
  }finally{if(gate.CurrentCount==0)gate.Release();}
 }
});
Console.WriteLine($"FINALPASS {checks} real loopback writer/arrival-contract checks; synthetic peer, no Godot UI or Host handler execution");

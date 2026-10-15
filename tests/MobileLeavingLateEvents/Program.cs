using Jianxia2.Client.QA;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;
int n=0;void Check(bool ok,string why){if(!ok)throw new Exception(why);n++;Console.WriteLine("PASS "+why);}
MobilePacket Event(ushort op, bool player){var w=new PacketWriter();w.Guid(ObjGuid.Create(player?88u:24849u,player?(byte)11:(byte)10));if(op is 47 or 48)w.U32(0);w.Vec3(new(20,0,30));w.Vec3(new(1,0,0));if(op==47){w.Vec3(new(21,0,30));w.F32(0);w.U32(0);w.U32(1);w.Vec3(new(21,0,30));}if(op==48)w.U32(0);if(op==219)w.Vec3(new(0,0,1));return new(op,w.ToArray());}
async Task Setup(OrdinaryRepeatedFixture f){await f.Authenticate();await f.Loading();Check(f.Client.CompleteMapLoad(f.Client.ScopeEpoch),"45 accepted");Check((await f.Read()).Opcode==45,"45 actual wire");await f.EnterHero();}
SingleThread.Run(async()=>{
 foreach(bool two in new[]{true,false}){
  await using var f=await OrdinaryRepeatedFixture.Open(two:two,walk:!two);await Setup(f);var ordinary=f.Client.OrdinaryScope;var remote=f.Client.RemotePlayerScope;
  string leave=f.Client.SendControl(Op.CharacterLeave,new EmptyRequest());Check((await f.Read()).Opcode==Op.CharacterLeave,"actual local Leave");Check(f.Client.Phase==MobileBootstrapPhase.Leaving&&ordinary is {Registry.Active:false}&&(remote is null||!remote.Registry.Active),"local retire before reply");
  foreach(ushort op in two?new ushort[]{47,48,219,220,221}:new ushort[]{219,220,221}){int count=f.Client.ObservedOpcodes.Count;await f.SendWorld(Event(op,two));await f.Until(()=>f.Client.ObservedOpcodes.Count>count);Check(f.Client.Phase==MobileBootstrapPhase.Leaving&&f.Client.Connection.Connected,"queued admitted "+op+" harmless after retirement");}
  await f.Send(Op.Result,new ActionResult{RequestId=leave,RequestOpcode=Op.CharacterLeave,Success=true});await f.Reply();Check(f.Client.Phase==MobileBootstrapPhase.Authenticated,"Leave response survives queued events");await f.Loading();Check(f.Client.ScopeEpoch>0&&f.Client.OrdinaryScope is {Registry.Count:0}&&!ReferenceEquals(ordinary,f.Client.OrdinaryScope),"new map scope empty and independent");
 }
 foreach(ushort op in new ushort[]{47,219,999}){
  await using var f=await OrdinaryRepeatedFixture.Open();await Setup(f);f.Client.SendControl(Op.CharacterLeave,new EmptyRequest());await f.Read();await f.SendWorld(Event(op,true));await f.WaitIncoming();f.Client.Pump();Check(f.Client.Phase==MobileBootstrapPhase.Failed,"old profile or unknown remains rejected "+op);
 }
});Console.WriteLine($"PASS {n} actual loopback leaving checks");

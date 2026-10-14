using System.Buffers.Binary;
using System.Text.Json;
using Jianxia2.Client.Networking;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;
using LegacyPacket=Jianxia2.Shared.Packet;
SingleThread.Run(async()=>{
int checks=0;void Check(bool ok,string name){checks++;if(!ok)throw new Exception(name);}
void Reject(Action action,string name){bool no=false;try{action();}catch(ProtocolException){no=true;}Check(no,name);}
byte[] Oracle(Action<BinaryWriter> write){using var memory=new MemoryStream();using var writer=new BinaryWriter(memory);write(writer);return memory.ToArray();}
void Exact(MobilePacket actual,ushort opcode,byte[] bytes){Check(actual.Opcode==opcode&&actual.Payload.SequenceEqual(bytes),"independent source-order LE bytes "+opcode);}
Exact(MobileWorldCodec.EncodePing(),3,[]);MobileWorldCodec.DecodePing(new(3,[]));
foreach(long timestamp in new[]{0L,1L,-1L,1700000000123L,long.MinValue,long.MaxValue}){
 var bytes=Oracle(w=>w.Write(timestamp));Exact(MobileWorldCodec.EncodePong(new(timestamp)),4,bytes);Check(MobileWorldCodec.DecodePong(new(4,bytes)).ServerUnixMilliseconds==timestamp,"4 signed Int64 raw timestamp preserved");
}
foreach(int zone in new[]{0,-28800,19800,int.MinValue,int.MaxValue})foreach(long start in new[]{0L,-1L,1700000000L,long.MinValue,long.MaxValue}){
 var bytes=Oracle(w=>{w.Write(zone);w.Write(start);});Exact(MobileWorldCodec.EncodeSystemTime(new(zone,start)),5,bytes);Check(MobileWorldCodec.DecodeSystemTime(new(5,bytes))==new MobileSystemTime(zone,start),"5 signed timezone then signed start seconds");
}
foreach(ulong time in new[]{0UL,1UL,0xfedcba9876543210UL,ulong.MaxValue}){
 var bytes=Oracle(w=>w.Write(time));Exact(MobileWorldCodec.EncodeMovementClockAnchor(new(time)),6,bytes);Check(MobileWorldCodec.DecodeMovementClockAnchor(new(6,bytes)).ServerSystemMilliseconds==time,"6 unsigned clock anchor");
}
var sample=new MobileMovementClockSample(.125f,.03125f,0xfedcba9876543210UL);var sampleBytes=Convert.FromHexString("0000003e0000003d1032547698badcfe");Exact(MobileWorldCodec.EncodeMovementClockSample(sample),7,sampleBytes);Check(MobileWorldCodec.DecodeMovementClockSample(new(7,sampleBytes))==sample,"7 independent floats plus unsigned system time, no nonce");
// Pure layout does not silently perform sender Math.Min(.125), convert units,
// clamp source values, or claim server semantic acceptance of arbitrary floats.
var raw=new MobileMovementClockSample(.5f,-0f,1);var rawDecoded=MobileWorldCodec.DecodeMovementClockSample(MobileWorldCodec.EncodeMovementClockSample(raw));Check(rawDecoded.FrameDeltaSeconds==.5f&&BitConverter.SingleToUInt32Bits(rawDecoded.SurplusSeconds)==0x80000000u,"7 codec has no implicit scheduling/clamp policy");
foreach(float special in new[]{float.NaN,float.PositiveInfinity,float.NegativeInfinity}){var value=new MobileMovementClockSample(special,special,1);var result=MobileWorldCodec.DecodeMovementClockSample(MobileWorldCodec.EncodeMovementClockSample(value));Check(BitConverter.SingleToUInt32Bits(result.FrameDeltaSeconds)==BitConverter.SingleToUInt32Bits(special)&&BitConverter.SingleToUInt32Bits(result.SurplusSeconds)==BitConverter.SingleToUInt32Bits(special),"7 raw float layout does not invent finite admission");}
var examples=new (MobilePacket Packet,Action<MobilePacket> Read)[]{
 (MobileWorldCodec.EncodePing(),p=>MobileWorldCodec.DecodePing(p)),
 (MobileWorldCodec.EncodePong(new(1700000000123)),p=>MobileWorldCodec.DecodePong(p)),
 (MobileWorldCodec.EncodeSystemTime(new(-28800,1700000000)),p=>MobileWorldCodec.DecodeSystemTime(p)),
 (MobileWorldCodec.EncodeMovementClockAnchor(new(0xfedcba9876543210)),p=>MobileWorldCodec.DecodeMovementClockAnchor(p)),
 (MobileWorldCodec.EncodeMovementClockSample(sample),p=>MobileWorldCodec.DecodeMovementClockSample(p))};
int[] lengths=[0,8,12,8,16];for(int i=0;i<examples.Length;i++){
 var(p,read)=examples[i];Check(p.Payload.Length==lengths[i],"payload length "+p.Opcode);read(p);
 for(int n=0;n<p.Payload.Length;n++)Reject(()=>read(new(p.Opcode,p.Payload[..n])),"every truncation");
 Reject(()=>read(new(p.Opcode,[..p.Payload,0])),"trailing byte");
 foreach(ushort op in new ushort[]{3,4,5,6,7,1400,1401})if(op!=p.Opcode)Reject(()=>read(new(op,p.Payload)),"opcode isolation");
 Reject(()=>read(null!),"null packet");Reject(()=>read(new(p.Opcode,null!)),"null payload");
 byte[] frame=FrameCodec.Encode(p.Opcode,p.Payload);Check(frame.Length==p.Payload.Length+4&&BinaryPrimitives.ReadUInt16LittleEndian(frame)==frame.Length&&BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(2))==p.Opcode,"plain frame opcode/length");
}
Reject(()=>MobileWorldCodec.DecodePong(examples[1].Packet,new(MaxPayloadBytes:7)),"bounded decoder");Reject(()=>MobileWorldCodec.EncodePong(new(1),new(MaxPayloadBytes:7)),"bounded encoder");Check(MobileWorldCodec.EncodePing(new(MaxPayloadBytes:0)).Payload.Length==0,"empty ping within zero bound");
Check(Op.Ping==1400&&Op.Pong==1401,"current JSON keepalive namespace remains separate");
var keepalive=new ConnectionKeepalive();Check(keepalive.Update(0,1,1,true) is null,"initial JSON probe waits existing policy");var pending=keepalive.Update(ConnectionKeepalive.IntervalMs,1,1,true)!;Check(pending is not null,"existing JSON probe owns correlation");
foreach(var(p,_) in examples){Check(!keepalive.Handle(new LegacyPacket(p.Opcode,p.Payload),1100,1,1)&&ReferenceEquals(keepalive.Pending,pending)&&keepalive.AckCount==0,"binary clock never acknowledges JSON keepalive");}
var ack=WireJson.Encode(new ActionResult{RequestId=pending!.RequestId,RequestOpcode=Op.Ping,Success=true});Check(!keepalive.Handle(new LegacyPacket(4,ack),1100,1,1)&&keepalive.Pending is not null,"valid JSON payload on native4 cannot alias1401");Check(keepalive.Handle(new LegacyPacket(Op.Pong,ack),1100,1,1)&&keepalive.Pending is null&&keepalive.AckCount==1,"actual correlated1401 retains existing behavior");
foreach(ushort op in new ushort[]{3,4,5,6,7}){Check(!HostClockAdmission.Inbound(op)&&HostClockAdmission.Outbound(op,false)==(op==4)&&HostClockAdmission.Outbound(op,true)==(op==4),"native clocks excluded from JSON control; only4 explicitly allowed outbound "+op);}
Check(HostClockAdmission.Inbound(Op.Ping)&&HostClockAdmission.Outbound(Op.Pong,false),"actual host source retains JSON keepalive gates");
// Binary codec availability does not enable dispatch. Exercise actual client
// socket/receive/Pump, both current bounded profiles, using a synthetic peer.
foreach(int profile in new[]{0,1,2})foreach(var(p,_) in examples){
 await using var f=await Fixture.Open(profile);await f.Authenticate();bool sendRejected=false;try{f.Client.SendControl(p.Opcode,new EmptyRequest());}catch(InvalidOperationException){sendRejected=true;}Check(sendRejected,"native clock cannot use current JSON control sender");long epoch=f.Client.ScopeEpoch;await f.SendWorld(p);await f.Until(()=>f.Client.Phase==MobileBootstrapPhase.Failed);
 Check(f.Client.Failure=="mobile_profile_forbids_world_opcode"&&f.Client.ScopeEpoch>epoch&&f.Client.Objects.Count==0&&!f.Client.Connection.Connected,"native clock remains forbidden in runtime profile "+profile+" opcode "+p.Opcode);
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,scope="payload codec + independent byte oracle + production keepalive + production client TCP admission; host predicates are source-slice tests, not live host; no runtime clock/timer enabled"}));
});

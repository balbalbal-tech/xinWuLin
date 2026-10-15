using System.Buffers.Binary;
using Jianxia2.MobileWorldProtocol;
int n=0;void Check(bool value,string name){if(!value)throw new Exception(name);n++;Console.WriteLine("PASS "+name);}void Reject(Action f,string name){try{f();}catch(ProtocolException){Check(true,name);return;}throw new Exception(name);}
var guid=ObjGuid.Create(88,11);var transform=new RemoteNetworkTransform(new(1,2,3),new(4,5,6),new(7,8,9),-2,-3,int.MinValue,int.MaxValue,true,false,[new(10,11,12)]);
var sync=new RemotePredictionSync(guid,0x12345678,transform,false);var p=MobileWorldCodec.EncodeRemotePredictionSync(sync);var read=MobileWorldCodec.DecodeRemotePredictionSync(p);
Check(p.Opcode==52&&p.Payload.Length==83,"52 exact71+12N body");
Check(BinaryPrimitives.ReadUInt32LittleEndian(p.Payload.AsSpan(8))==0x12345678&&BinaryPrimitives.ReadInt32LittleEndian(p.Payload.AsSpan(66))==1,"ignoredU32 and signed count exact offsets");
Check(read.Transform.EnterState&&!read.EnterState&&!read.Transform.IsSwimming,"inner and outer flags remain distinct");
Check(read.Transform.Speed==-2&&read.Transform.SpeedY==-3&&read.Transform.State==int.MinValue&&read.Transform.SubState==int.MaxValue,"signed speeds/state retained without enum invention");
Check(read.Transform.Path.Single()==new Vector3f(10,11,12)&&read.Transform.PositionSource==new Vector3f(1,2,3),"all3D source/path fields retained");
var empty=MobileWorldCodec.EncodeRemotePredictionSync(sync with{Transform=transform with{Path=[]}});Check(empty.Payload.Length==71&&MobileWorldCodec.DecodeRemotePredictionSync(empty).Transform.Path.Count==0,"empty path original loop accepted");
var negative=(byte[])empty.Payload.Clone();BinaryPrimitives.WriteInt32LittleEndian(negative.AsSpan(66),-1);Reject(()=>MobileWorldCodec.DecodeRemotePredictionSync(new(52,negative)),"negative count NEW bounded rejection");
var large=(byte[])negative.Clone();BinaryPrimitives.WriteInt32LittleEndian(large.AsSpan(66),4097);Reject(()=>MobileWorldCodec.DecodeRemotePredictionSync(new(52,large)),"count limit before allocation");
Reject(()=>MobileWorldCodec.DecodeRemotePredictionSync(new(52,p.Payload[..^1])),"missing final bool rejected");Reject(()=>MobileWorldCodec.DecodeRemotePredictionSync(new(52,p.Payload.Concat(new byte[]{0}).ToArray())),"trailing52 rejected");
var stop=new RemotePredictionStop(guid,5,new(1,2,3),new(4,5,6),-450,true);var stopPacket=MobileWorldCodec.EncodeRemotePredictionStop(stop);Check(stopPacket.Payload.Length==41&&MobileWorldCodec.DecodeRemotePredictionStop(stopPacket)==stop,"53 exact41 preserves raw angle and source position");
Reject(()=>MobileWorldCodec.EncodeRemotePredictionSync(sync with{Transform=transform with{SpeedY=float.NaN}}),"nonfinite NEW safety domain");
Console.WriteLine($"PASS {n} remote prediction codec checks");

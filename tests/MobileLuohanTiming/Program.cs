using System.Buffers.Binary;
using Jianxia2.MobileWorldProtocol;
int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("PASS "+label);checks++;}
void Reject(Action action,string label){try{action();}catch(Exception e)when(e is ProtocolException or ArgumentOutOfRangeException or OverflowException){Check(true,label);return;}throw new Exception(label);}
var chant=MobileLuohanTiming.Stage(193,1000);var channel=MobileLuohanTiming.Stage(194,1000);var cast=MobileLuohanTiming.Stage(195,1000);
Check(chant==new MobileLuohanStageTiming(193,1000,0),"193 immediate original0 Chant");
Check(channel==new MobileLuohanStageTiming(194,1000,166),"194 immediate original166 Channel");
Check(cast==new MobileLuohanStageTiming(195,1166,300),"195 at exact166 not rounded168");
Check(!MobileFuhuTiming.ShowsCastbar(chant.AnimationTimeMs),"original zero Chant does not show castbar");
Check(cast.DueUnixMs<1400&&cast.DueUnixMs<1900,"presentation due remains before unchanged NEW400/900 damage clocks");
Check(MobileLuohanTiming.Stage(195,0).DueUnixMs==166,"zero adapter origin is valid");
Check(MobileLuohanTiming.Stage(195,long.MaxValue-166).DueUnixMs==long.MaxValue,"last representable deadline");
Reject(()=>MobileLuohanTiming.Stage(193,-1),"negative clock rejected");
Reject(()=>MobileLuohanTiming.Stage(195,long.MaxValue-165),"deadline overflow rejected");
Reject(()=>MobileLuohanTiming.Stage(196,0),"cleanup scheduler remains excluded");
Reject(()=>MobileLuohanTiming.Stage(197,0),"stop scheduler remains excluded");
var response=new MobileSpellCastResponse(7,0x1122334455667788UL,0);
Check(MobileWorldCodec.DecodeSpellCastResponse(MobileWorldCodec.EncodeSpellCastResponse(response))==response,"188 Error0 is success, not stage duration");
var stage=new MobileSpellStage(ObjGuid.Create(1,1),new(1,2,3),new(0,0,1),response.InstanceId,11069,1,ObjGuid.Create(28732,10),new(4,5,6),7,0,0,0,1);
foreach(ushort op in new ushort[]{193,194,195})
{
 var timing=MobileLuohanTiming.Stage(op,1000);var value=stage with{AnimationTime=timing.AnimationTimeMs};
 var packet=MobileWorldCodec.EncodeSpellStage(op,value);
 Check(packet.Payload.Length==88&&BinaryPrimitives.ReadUInt32LittleEndian(packet.Payload.AsSpan(76))==timing.AnimationTimeMs,"shared thirteen-field wire exact duration "+op);
 Check(MobileWorldCodec.DecodeSpellStage(packet)==value,"real production codec roundtrip "+op);
 Reject(()=>MobileWorldCodec.DecodeSpellStage(new(op,packet.Payload[..^1])),"truncated stage rejected "+op);
}
Check(MobileFuhuTiming.Stage(195,1000)==new MobileFuhuStageTiming(195,1633,433),"existing46 timing unchanged");
Console.WriteLine($"FINALPASS {checks} mobile Luohan timing source/codec checks; no Host scheduling or visual playback");

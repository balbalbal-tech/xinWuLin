using System.Buffers.Binary;
using Jianxia2.MobileWorldProtocol;
int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("PASS "+label);checks++;}
void Reject(Action action,string label){try{action();}catch(Exception e)when(e is ProtocolException or ArgumentOutOfRangeException or OverflowException){Check(true,label);return;}throw new Exception(label);}
var chant=MobileFuhuTiming.Stage(193,1000);var channel=MobileFuhuTiming.Stage(194,1000);var cast=MobileFuhuTiming.Stage(195,1000);
Check(chant==new MobileFuhuStageTiming(193,1000,633),"193 immediate original633 Chant");
Check(channel==new MobileFuhuStageTiming(194,1633,0),"194 after633 with zero Channel");
Check(cast==new MobileFuhuStageTiming(195,1633,433),"195 same due point as zero Channel");
Check(!MobileFuhuTiming.ShowsCastbar(0)&&!MobileFuhuTiming.ShowsCastbar(99)&&MobileFuhuTiming.ShowsCastbar(100)&&MobileFuhuTiming.ShowsCastbar(633),"original100ms castbar threshold");
Reject(()=>MobileFuhuTiming.Stage(193,-1),"negative adapter clock rejected");
Reject(()=>MobileFuhuTiming.Stage(195,long.MaxValue),"clock overflow rejected");
Reject(()=>MobileFuhuTiming.Stage(196,0),"unrecovered cleanup excluded");
var response=new MobileSpellCastResponse(7,0x1122334455667788UL,-123);
var responsePacket=MobileWorldCodec.EncodeSpellCastResponse(response);
Check(responsePacket.Payload.Length==16&&BinaryPrimitives.ReadInt32LittleEndian(responsePacket.Payload.AsSpan(12))==-123,"188 trailing signed int is Error, never duration");
Check(MobileWorldCodec.DecodeSpellCastResponse(responsePacket)==response,"188 signed error roundtrip");
var stage=new MobileSpellStage(ObjGuid.Create(1,1),new(1,2,3),new(0,0,1),0x1122334455667788UL,11046,1,ObjGuid.Create(28732,10),new(4,5,6),7,0,633,0,1);
// Independent little-endian golden from the pinned handler field order, not codec output.
byte[] golden=Convert.FromHexString("01000000010000000000803f000000400000404000000000000000000000803f8877665544332211262b0000010000003c7000000a000000000080400000a0400000c040070000000000000079020000000000000000803f");
byte[]? originalPayload=null;
foreach(ushort op in new ushort[]{193,194,195})
{
 var packet=MobileWorldCodec.EncodeSpellStage(op,stage);
 Check(packet.Payload.SequenceEqual(golden),"pinned13-field88-byte layout "+op);
 Check(MobileWorldCodec.DecodeSpellStage(packet)==stage,"actual production codec stage "+op);
 originalPayload??=packet.Payload;
 Check(packet.Payload.SequenceEqual(originalPayload),"193/194/195 use identical original field ordering "+op);
 Reject(()=>MobileWorldCodec.DecodeSpellStage(new(op,packet.Payload[..^1])),"truncated stage rejected "+op);
 Reject(()=>MobileWorldCodec.DecodeSpellStage(new(op,[..packet.Payload,0])),"trailing stage byte rejected "+op);
}
Reject(()=>MobileWorldCodec.EncodeSpellStage(196,stage),"codec does not silently admit cleanup");
Reject(()=>MobileWorldCodec.EncodeSpellStage(194,stage with{CastSpeed=float.NaN}),"invalid cast speed rejected");
Console.WriteLine($"FINALPASS {checks} mobile Fuhu source/byte-codec checks; no Host scheduling or visual playback");

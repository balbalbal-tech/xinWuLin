using System.Text.Json;
using Jianxia2.Server.GS.Actors;
int checks=0;
void Check(bool yes,string why) { checks++; if(!yes)throw new Exception(why); }
void Throws(Action a) { checks++; try {a();}catch(ArgumentOutOfRangeException){return;}throw new Exception("negative-offset guard"); }
using var json=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"player-child-1a0-contract.json")));
var e=json.RootElement;var s=Recovered_CMemberTongInfoConstruction.Recovered_ConstructAt828760();
Check(Recovered_CMemberTongInfoConstruction.OriginalTypeName==e.GetProperty("sourceOriginalType").GetString(),"RTTI-backed original type");
Check(s.SourceVtable.Symbol=="_ZTV15CMemberTongInfo" && s.SourceVtable.AddressPointAddend==16,"symbolic vptr");
Check(s.VectorAt78.SourceConstructorEntry==0x82eca4,"exact new vector factory");
Check(s.VectorAt78.PointerAt00 is null && s.VectorAt78.PointerAt08 is null && s.VectorAt78.PointerAt10 is null,"typed vector held state");
Check(s.DwordAtB0==0 && s.DwordAtB4==0 && s.DwordAtB8==1,"independent scalar values including nonzero one");
var native=e.GetProperty("normal").GetProperty("writes").EnumerateArray().ToArray();var writes=s.Recovered_CopySourceWrites();
Check(native.Length==10 && writes.Length==10,"ten ordered writes");
for(int i=0;i<10;i++)
{
 Check(writes[i].SourceSite==native[i].GetProperty("site").GetInt32(),"source site");
 Check(writes[i].Offset==native[i].GetProperty("offset").GetInt32(),"source offset");
 Check(writes[i].Width==native[i].GetProperty("width").GetInt32(),"source width");
 if(i==0)Check(writes[i].RawConstant is null && writes[i].Symbol=="_ZTV15CMemberTongInfo" && writes[i].SymbolAddend==16,"vtable not integer");
 else Check(writes[i].RawConstant==native[i].GetProperty("value").GetUInt64(),"raw constant");
}
for(int i=0;i<0xbc;i++)
{
 var kind=i<8?Recovered_PlayerChild1a0ByteKind.SymbolicVtable : i is >=0x71 and <0x78?Recovered_PlayerChild1a0ByteKind.Unknown : i is >=0x78 and <0x90?Recovered_PlayerChild1a0ByteKind.NullPointer : Recovered_PlayerChild1a0ByteKind.Scalar;
 var b=s.Recovered_ObserveRelativeByte(i);Check(b.Kind==kind,"independent full classification");
 byte? expected=kind is Recovered_PlayerChild1a0ByteKind.Unknown or Recovered_PlayerChild1a0ByteKind.SymbolicVtable ? null : i==0xb8?(byte?)1:(byte?)0;
 Check(b.RawSourceByte==expected,"byte value/unknown/symbol distinction");
 Check(s.Recovered_ObservePlayerRelativeByte(0x1a0+i)==b,"exact Player placement");
}
var observations=s.Recovered_CopyByteObservations();
Check(observations.Count(x=>x.Kind==Recovered_PlayerChild1a0ByteKind.Scalar)==149,"149 scalar bytes");
Check(observations.Count(x=>x.Kind==Recovered_PlayerChild1a0ByteKind.NullPointer)==24,"24 source-null-pointer bytes");
Check(observations.Count(x=>x.Kind==Recovered_PlayerChild1a0ByteKind.SymbolicVtable)==8,"8 symbolic bytes");
Check(observations.Count(x=>x.Kind==Recovered_PlayerChild1a0ByteKind.Unknown)==7,"7 unknown bytes");
foreach(int i in new[]{0xbc,0xbf,0xc0,0xc7,0xc8,int.MaxValue})Check(s.Recovered_ObserveRelativeByte(i)==default,"constructor never establishes later +c0 reset field");
foreach(int i in new[]{0,8,12,0x178,0x180,0x19f,0x25c,0x260,0x267,0x268,int.MaxValue})Check(s.Recovered_ObservePlayerRelativeByte(i)==default,"no surrounding Player state");
foreach(int i in new[]{-1,int.MinValue}){Throws(()=>s.Recovered_ObserveRelativeByte(i));Throws(()=>s.Recovered_ObservePlayerRelativeByte(i));}
var before=s.Recovered_CopyByteObservations();Array.Fill(observations,new(Recovered_PlayerChild1a0ByteKind.Scalar,0x55));writes[0]=default;
Check(s.Recovered_CopyByteObservations().SequenceEqual(before),"copy mutation isolation");
Check(s.Recovered_CopySourceWrites()[0].Symbol=="_ZTV15CMemberTongInfo","metadata mutation isolation");
var t=Recovered_CMemberTongInfoConstruction.Recovered_ConstructAt828760();
Check(!ReferenceEquals(s.VectorAt78,t.VectorAt78),"independent header identity");
Check(t.Recovered_CopyByteObservations().SequenceEqual(before),"independent actual state");
Check(e.GetProperty("normal").GetProperty("reads").GetArrayLength()==0 && e.GetProperty("normal").GetProperty("jumps").GetArrayLength()==0,"no source read/branch preconditions");
Check(e.GetProperty("normal").GetProperty("calls").GetArrayLength()==8,"full call closure");
Check(!e.GetProperty("laterResetBoundary").GetProperty("implemented").GetBoolean(),"no reset facade");
Check(!e.GetProperty("boundaries").GetProperty("playerConstructed").GetBoolean(),"no ready Player");
Console.WriteLine($"PASS: {checks} assertions; typed CMemberTongInfo constructor state, symbolic vptr, exact stores, 149 scalar/24 null-pointer/8 symbolic/7 unknown bytes, source ordering, ownership and guards");

using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
int checks=0;
void Check(bool b,string why){checks++;if(!b)throw new Exception(why);}
void Throws<T>(Action action,string why)where T:Exception{checks++;try{action();}catch(T){return;}throw new Exception("missing "+typeof(T).Name+": "+why);}
using var json=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"construction-contract.json")));var e=json.RootElement;
var s=Recovered_PlayerChild50f8.Recovered_ConstructAt4f3438();using var other=Recovered_PlayerChild50f8.Recovered_ConstructAt4f3438();
Check(e.GetProperty("entry").GetInt32()==Recovered_PlayerChild50f8.SourceEntry && e.GetProperty("playerOffset").GetInt32()==Recovered_PlayerChild50f8.SourcePlayerOffset,"source placement");
Check(e.GetProperty("representedExtent").GetInt32()==Recovered_PlayerChild50f8.RepresentedExtent && e.GetProperty("sourceSizeUnknown").GetBoolean(),"bounded extent, unknown sizeof");
Check(e.GetProperty("sourceOriginalType").ValueKind==JsonValueKind.Null,"unknown original type");
Check(e.GetProperty("reusedRepresentation").GetProperty("sourceEntry").GetInt32()==Recovered_PlayerChild50f8.SourceTreeEntry && e.GetProperty("reusedRepresentation").GetProperty("existingFactoryEntry").GetInt32()==Recovered_PlayerChild50f8.ReusedRepresentationEntry,"distinct source and representation entries");
var bytes=e.GetProperty("scalarByteFacts").EnumerateArray().ToDictionary(x=>x[0].GetInt32(),x=>x[1].GetByte());var refs=e.GetProperty("referenceByteFacts").EnumerateArray().ToDictionary(x=>x[0].GetInt32(),x=>x[1].GetInt32());int known=0,symbolic=0,unknown=0;
for(int i=0;i<0x48;i++)
{
 var o=s.ObserveRelativeByte(i);Check(o==s.ObservePlayerRelativeByte(0x50f8+i),"placed byte fact");
 if(bytes.TryGetValue(i,out byte value)){Check(o.Kind==Recovered_Player50f8ByteKind.Scalar && o.RawValue==value && o.ReferenceOffset is null,"actual scalar state");known++;}
 else if(refs.TryGetValue(i,out int target)){Check(o.Kind==Recovered_Player50f8ByteKind.SelfReference && o.RawValue is null && o.ReferenceOffset==target,"symbolic reference");symbolic++;}
 else{Check(o==default,"unknown source byte");unknown++;}
}
Check(known==20 && symbolic==16 && unknown==36,"exact knownness");
var t=s.TreeAt18;Check(t.DwordAt08==0 && t.RootAt10 is null && t.CountAt28==0,"actual fresh fields");Check(ReferenceEquals(t.LeftAt18,t.HeaderAt08) && ReferenceEquals(t.RightAt20,t.HeaderAt08),"actual owned self links");Check(!ReferenceEquals(t,other.TreeAt18) && !ReferenceEquals(t.HeaderAt08,other.TreeAt18.HeaderAt08),"independent owned state");
void Calls(Recovered_Player50f8Call[] calls,JsonElement expected){var rows=expected.EnumerateArray().ToArray();Check(calls.Length==rows.Length,"call count");for(int i=0;i<rows.Length;i++)Check(calls[i].SourceSite==rows[i].GetProperty("site").GetInt32() && calls[i].TargetEntry==rows[i].GetProperty("target").GetInt32() && calls[i].ThisOffset==rows[i].GetProperty("thisOffset").GetInt32(),"ordered source calls");}
Calls(s.CopyConstructionCalls(),e.GetProperty("construction").GetProperty("calls"));var w=s.CopyConstructionWrites();var expectedWrites=e.GetProperty("construction").GetProperty("writes").EnumerateArray().ToArray();Check(w.Length==expectedWrites.Length,"nine ordered writes");
for(int i=0;i<w.Length;i++){var r=expectedWrites[i];Check(w[i].SourceSite==r.GetProperty("site").GetInt32() && w[i].Offset==r.GetProperty("offset").GetInt32() && w[i].Width==r.GetProperty("width").GetInt32() && w[i].Value==r.GetProperty("value").GetInt64(),"write site/range/value");Check((w[i].Kind==Recovered_Player50f8ByteKind.SelfReference)==(r.GetProperty("kind").GetString()=="selfReference"),"write knownness");}
Check(s.CopyFreshCleanupCalls().Length==0,"no cleanup reported before disposal");
foreach(int i in new[]{-1,int.MinValue}){Throws<ArgumentOutOfRangeException>(()=>s.ObserveRelativeByte(i),"negative offset");Throws<ArgumentOutOfRangeException>(()=>s.ObservePlayerRelativeByte(i),"negative Player offset");}
foreach(int i in new[]{0x48,0x4f,0x50,int.MaxValue})Check(s.ObserveRelativeByte(i)==default,"owner/outside constructor extent unknown");
foreach(int i in new[]{0,0x50f7,0x5140,0x5148,int.MaxValue})Check(s.ObservePlayerRelativeByte(i)==default,"surroundings and owner not fabricated");
var copy=s.CopyByteObservations();Array.Fill(copy,new(Recovered_Player50f8ByteKind.Scalar,0xaa,null));w[0]=default;var calls=s.CopyConstructionCalls();calls[0]=default;
Check(s.ObserveRelativeByte(0)==default && s.ObserveRelativeByte(0x20).RawValue==0,"detached observations");Check(s.CopyConstructionWrites()[0].SourceSite==0x4f9c7d && s.CopyConstructionCalls()[0].SourceSite==0x4f344f,"detached source mappings");
var field=typeof(Recovered_FreshTreeHeader).GetField("<RootAt10>k__BackingField",BindingFlags.Instance|BindingFlags.NonPublic)!;field.SetValue(t,t.HeaderAt08);
Throws<InvalidOperationException>(()=>s.Dispose(),"nonfresh cleanup refused");Check(!s.IsDisposed && s.CopyFreshCleanupCalls().Length==0,"guard before cleanup/lifetime effects");field.SetValue(t,null);
s.Dispose();Check(s.IsDisposed,"fresh cleanup ends NEW lifetime");Calls(s.CopyFreshCleanupCalls(),e.GetProperty("freshCleanup").GetProperty("calls"));Check(e.GetProperty("freshCleanup").GetProperty("writes").GetArrayLength()==0 && e.GetProperty("freshCleanup").GetProperty("reads").GetArrayLength()==1,"fresh no-write cleanup with one known read");s.Dispose();Check(s.CopyFreshCleanupCalls().Length==7,"idempotent disposal");
Throws<ObjectDisposedException>(()=>s.ObserveRelativeByte(0),"observation lifetime");Throws<ObjectDisposedException>(()=>_ = s.TreeAt18,"tree acquisition lifetime");Throws<ObjectDisposedException>(()=>s.CopyByteObservations(),"snapshot lifetime");Check(!other.IsDisposed && other.TreeAt18.RootAt10 is null,"independent lifecycle");
foreach(var point in Enum.GetValues<New_Player50f8FailurePoint>())for(int i=0;i<32;i++)
{
 var faults=new New_Player50f8TestFaults{Point=point};Recovered_PlayerChild50f8? result=null;
 Throws<New_Player50f8InjectedFailureException>(()=>result=Recovered_PlayerChild50f8.New_TestConstruct(faults),"NEW failure propagates");Check(result is null,"partial object not published");Check(faults.CompletedTreeWasCleaned==(point==New_Player50f8FailurePoint.AfterTreeBeforePublication),"only completed owned tree cleaned");
}
var later=e.GetProperty("laterInitializerBoundary");Check(later.GetProperty("entry").GetInt32()==0x9c1fac && !later.GetProperty("implemented").GetBoolean(),"later owner/reset boundary remains separate");Check(!e.GetProperty("nativeEhRoutingRecovered").GetBoolean() && !e.GetProperty("nonfreshCleanupImplemented").GetBoolean(),"limits retained");
Console.WriteLine($"PASS: {checks} assertions; independently matched owned tree, exact sparse knownness, guarded fresh cleanup/lifetime, NEW failure boundaries and separate owner initializer");

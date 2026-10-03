using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
int checks=0;
void Check(bool value,string why){checks++;if(!value)throw new Exception(why);}
void Throws<T>(Action action,string why) where T:Exception {checks++;try{action();}catch(T){return;}throw new Exception("missing "+typeof(T).Name+": "+why);}
using var json=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"construction-contract.json")));
var contract=json.RootElement;var ctor=contract.GetProperty("construction");var cleanup=contract.GetProperty("freshCleanup");
var state=Recovered_PlayerChild3a8.Recovered_ConstructAt761718();using var second=Recovered_PlayerChild3a8.Recovered_ConstructAt761718();
Check(Recovered_PlayerChild3a8.SourceEntry==contract.GetProperty("entry").GetInt32(),"entry");
Check(Recovered_PlayerChild3a8.SourcePlayerOffset==contract.GetProperty("playerOffset").GetInt32(),"Player placement");
Check(Recovered_PlayerChild3a8.RepresentedExtent==contract.GetProperty("representedExtent").GetInt32(),"bounded write extent");
Check(contract.GetProperty("sourceSizeUnknown").GetBoolean() && contract.GetProperty("sourceOriginalType").ValueKind==JsonValueKind.Null,"unproved size/type not inferred");
var scalars=contract.GetProperty("scalarByteFacts").EnumerateArray().ToDictionary(r=>r[0].GetInt32(),r=>r[1].GetByte());
var references=contract.GetProperty("referenceByteFacts").EnumerateArray().ToDictionary(r=>r[0].GetInt32(),r=>r[1].GetInt32());
int scalarCount=0,refCount=0,unknownCount=0;
for(int i=0;i<Recovered_PlayerChild3a8.RepresentedExtent;i++)
{
 var b=state.ObserveRelativeByte(i);Check(b==state.ObservePlayerRelativeByte(Recovered_PlayerChild3a8.SourcePlayerOffset+i),"placed observation");
 if(scalars.TryGetValue(i,out byte value)){Check(b.Kind==Recovered_Player3a8ByteKind.Scalar && b.RawValue==value && b.ReferenceOffset is null,"actual known scalar byte");scalarCount++;}
 else if(references.TryGetValue(i,out int target)){Check(b.Kind==Recovered_Player3a8ByteKind.SelfReference && b.RawValue is null && b.ReferenceOffset==target,"symbolic self identity");refCount++;}
 else {Check(b==default,"unwritten native byte remains unknown");unknownCount++;}
}
Check(scalarCount==4456 && refCount==16 && unknownCount==15316,"complete knownness counts");
var tree=state.TreeAt18;
Check(tree.DwordAt08==0 && tree.RootAt10 is null && tree.CountAt28==0,"owned existing tree facts");
Check(ReferenceEquals(tree.LeftAt18,tree.HeaderAt08) && ReferenceEquals(tree.RightAt20,tree.HeaderAt08),"actual self sentinel identity");
Check(!ReferenceEquals(tree.HeaderAt08,second.TreeAt18.HeaderAt08),"independent owned trees");
var smallIds=new HashSet<Recovered_Player3a8SmallChild>();var recordIds=new HashSet<Recovered_Player3a8PartialRecord>();
for(int i=0;i<25;i++)
{
 var child=state.GetSmallChild(i);Check(smallIds.Add(child),"distinct small object");Check(!ReferenceEquals(child,second.GetSmallChild(i)),"instance-local small state");
 Check(child.PointerAt00 is null && child.DwordAt08==0 && child.DwordAt0c==0 && child.DwordAt10==0 && child.DwordAt14==0,"actual small field values");
}
for(int i=0;i<950;i++)
{
 var record=state.GetPartialRecord(i);Check(recordIds.Add(record),"distinct partial object");Check(!ReferenceEquals(record,second.GetPartialRecord(i)),"instance-local partial state");
 Check(record.DwordAt10==-1,"actual partial record field");
 for(int b=0;b<16;b++)Check(record.ObserveRelativeByte(b) is null,"all 16 unwritten record bytes unknown");
 for(int b=16;b<20;b++)Check(record.ObserveRelativeByte(b)==255,"all four sentinel bytes known");
 Check(record.ObserveRelativeByte(20) is null,"record outside extent unknown");
}
Check(state.TailAt4ce0.PointerAt00 is null && state.TailAt4ce0.DwordAt08==0 && state.TailAt4ce0.DwordAt0c==0,"actual tail values");
Check(state.DwordAt14==0 && state.DwordAt4c==0 && state.DwordAt4cf0==0 && state.DwordAt4d44==0 && state.DwordAt4d48==0,"five actual direct fields");
void CompareCalls(Recovered_Player3a8Call[] actual,JsonElement expected)
{
 var rows=expected.EnumerateArray().ToArray();Check(actual.Length==rows.Length,"full call count");
 for(int i=0;i<rows.Length;i++) {var r=rows[i];Check(actual[i].SourceSite==r.GetProperty("site").GetInt32() && actual[i].TargetEntry==r.GetProperty("target").GetInt32() && actual[i].ThisOffset==r.GetProperty("thisOffset").GetInt32(),"exact ordered call mapping");}
}
void CompareWrites(Recovered_Player3a8Write[] actual,JsonElement expected)
{
 var rows=expected.EnumerateArray().ToArray();Check(actual.Length==rows.Length,"full write count");
 for(int i=0;i<rows.Length;i++)
 {
  var r=rows[i];var kind=r.GetProperty("kind").GetString()=="scalar"?Recovered_Player3a8ByteKind.Scalar:Recovered_Player3a8ByteKind.SelfReference;
  Check(actual[i].SourceSite==r.GetProperty("site").GetInt32() && actual[i].Offset==r.GetProperty("offset").GetInt32() && actual[i].Width==r.GetProperty("width").GetInt32() && actual[i].Kind==kind && actual[i].Value==r.GetProperty("value").GetInt64(),"exact ordered write mapping");
 }
}
CompareCalls(state.CopyConstructionCalls(),ctor.GetProperty("calls"));CompareWrites(state.CopyConstructionWrites(),ctor.GetProperty("writes"));
Check(ctor.GetProperty("reads").GetArrayLength()==0 && contract.GetProperty("sourceNativeAllocationCountOnConstructionAndFreshCleanup").GetInt32()==0,"no native reads/allocation hidden");
var boundary=contract.GetProperty("laterInitializerBoundary");Check(boundary.GetProperty("entry").GetInt32()==0x76193c && !boundary.GetProperty("implemented").GetBoolean(),"later owner/resource initialization separate");
foreach(int i in new[]{0x4d4c,0x4d4f,0x4d50,0x5000,int.MaxValue})Check(state.ObserveRelativeByte(i)==default,"outside bounded extent unknown");
foreach(int i in new[]{0,0x350,0x3a7,0x50f8,int.MaxValue})Check(state.ObservePlayerRelativeByte(i)==default,"outside placed child unknown");
foreach(int i in new[]{-1,int.MinValue}){Throws<ArgumentOutOfRangeException>(()=>state.ObserveRelativeByte(i),"negative offset");Throws<ArgumentOutOfRangeException>(()=>state.ObservePlayerRelativeByte(i),"negative Player offset");Throws<ArgumentOutOfRangeException>(()=>state.GetPartialRecord(0).ObserveRelativeByte(i),"negative partial offset");}
foreach(int i in new[]{-1,25,int.MaxValue})Throws<ArgumentOutOfRangeException>(()=>state.GetSmallChild(i),"small bounds");
foreach(int i in new[]{-1,950,int.MaxValue})Throws<ArgumentOutOfRangeException>(()=>state.GetPartialRecord(i),"record bounds");
var byteCopy=state.CopyByteObservations();Array.Fill(byteCopy,new(Recovered_Player3a8ByteKind.Scalar,9,null));Check(state.ObserveRelativeByte(0)==default && state.ObserveRelativeByte(0x2b8).RawValue==255,"snapshot mutation isolation");
var callCopy=state.CopyConstructionCalls();callCopy[0]=default;Check(state.CopyConstructionCalls()[0].SourceSite==0x761736,"call metadata isolation");
var writeCopy=state.CopyConstructionWrites();writeCopy[0]=default;Check(state.CopyConstructionWrites()[0].SourceSite==0x4f99a3,"write metadata isolation");

// Deliberately violate private fresh invariants to test guards, then restore them.
using(var guard=Recovered_PlayerChild3a8.Recovered_ConstructAt761718())
{
 var field=typeof(Recovered_Player3a8SmallChild).GetField("pointer",BindingFlags.Instance|BindingFlags.NonPublic)!;
 field.SetValue(guard.GetSmallChild(24),new object());
 Throws<InvalidOperationException>(()=>guard.Dispose(),"nonfresh small guard");Check(!guard.IsDisposed && guard.CopyCleanupComponents().Length==0,"guard before cleanup effects");field.SetValue(guard.GetSmallChild(24),null);
 var tailField=typeof(Recovered_Player3a8TailChild).GetField("pointer",BindingFlags.Instance|BindingFlags.NonPublic)!;tailField.SetValue(guard.TailAt4ce0,new object());
 Throws<InvalidOperationException>(()=>guard.Dispose(),"nonfresh tail guard");Check(!guard.IsDisposed && guard.CopyCleanupComponents().Length==0,"tail guard before effects");tailField.SetValue(guard.TailAt4ce0,null);
 var rootField=typeof(Recovered_FreshTreeHeader).GetField("<RootAt10>k__BackingField",BindingFlags.Instance|BindingFlags.NonPublic)!;rootField.SetValue(guard.TreeAt18,guard.TreeAt18.HeaderAt08);
 Throws<InvalidOperationException>(()=>guard.Dispose(),"nonfresh tree guard");Check(!guard.IsDisposed && guard.CopyCleanupComponents().Length==0,"tree guard before effects");rootField.SetValue(guard.TreeAt18,null);
}
var heldSmall=state.GetSmallChild(0);var heldRecord=state.GetPartialRecord(949);var heldTail=state.TailAt4ce0;
state.Dispose();Check(state.IsDisposed,"managed cleanup ended lifetime");
CompareCalls(state.CopyFreshCleanupCalls(),cleanup.GetProperty("calls"));CompareWrites(state.CopyFreshCleanupWrites(),cleanup.GetProperty("writes"));
var components=state.CopyCleanupComponents();Check(components.Length==27 && components[0].Offset==0x4ce0 && components[^1].Offset==0x18,"tail/reverse small/tree order");
for(int i=0;i<25;i++)Check(components[i+1].Offset==0x50+(24-i)*24 && components[i+1].Entry==0x743c62,"reverse element cleanup");
Check(components.All(x=>!x.NewPartialFailureCleanup),"normal fresh cleanup provenance");
state.Dispose();Check(state.CopyCleanupComponents().Length==27,"idempotent NEW disposal");components[0]=default;Check(state.CopyCleanupComponents()[0].Offset==0x4ce0,"cleanup snapshot mutation isolation");
Throws<ObjectDisposedException>(()=>state.ObserveRelativeByte(0),"no live observation after disposal");Throws<ObjectDisposedException>(()=>state.GetPartialRecord(0),"no record acquisition after disposal");
Throws<ObjectDisposedException>(()=>_ = heldSmall.DwordAt08,"retained small lifetime");Throws<ObjectDisposedException>(()=>_ = heldRecord.DwordAt10,"retained record lifetime");Throws<ObjectDisposedException>(()=>_ = heldTail.PointerAt00,"retained tail lifetime");
Check(!second.IsDisposed && second.GetPartialRecord(949).DwordAt10==-1,"independent lifetime");

void CheckFailure(New_Player3a8FailureStage stage,int index,int completedSmall,bool treeDone,bool tailDone)
{
 var faults=new New_Player3a8TestFaults{Stage=stage,Index=index};Recovered_PlayerChild3a8? unpublished=null;
 Throws<New_Player3a8InjectedFailureException>(()=>unpublished=Recovered_PlayerChild3a8.New_TestConstruct(faults),"NEW allocation-stage failure");Check(unpublished is null,"partial component never published");
 var events=faults.CopyCleanup();Check(events.Length==completedSmall+(treeDone?1:0)+(tailDone?1:0),"only completed members cleaned");int cursor=0;
 if(tailDone)Check(events[cursor++].Offset==0x4ce0,"completed tail first");
 for(int i=completedSmall-1;i>=0;i--)Check(events[cursor++].Offset==0x50+24*i,"partial reverse small cleanup");
 if(treeDone)Check(events[cursor++].Offset==0x18,"tree last after partial failure");
 Check(events.All(x=>x.NewPartialFailureCleanup),"NEW failure route not falsely mapped to native EH");
 Check(events.All(x=>x.Entry is 0x4a27d8 or 0x743c62 or 0x4f33a6),"no fabricated record destructor");
}
CheckFailure(New_Player3a8FailureStage.BeforeTree,0,0,false,false);
for(int i=0;i<25;i++)CheckFailure(New_Player3a8FailureStage.BeforeSmallChild,i,i,true,false);
for(int i=0;i<950;i++)CheckFailure(New_Player3a8FailureStage.BeforePartialRecord,i,25,true,false);
CheckFailure(New_Player3a8FailureStage.BeforeTail,0,25,true,false);
CheckFailure(New_Player3a8FailureStage.BeforeRootWrites,0,25,true,true);
Console.WriteLine($"PASS: {checks} assertions; actual 25 small/950 partial objects, full knownness/source mapping, fresh cleanup, guarded lifetimes and every bounded NEW construction failure stage");

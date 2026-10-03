using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
static class Program
{
 static int n;
 static void Check(bool x,string message){n++;if(!x)throw new Exception(message);}
 static void Throws<T>(Action f)where T:Exception{try{f();throw new Exception("missing "+typeof(T).Name);}catch(T){n++;}catch(Exception e){throw new Exception("expected "+typeof(T).Name+", got "+e.GetType().Name,e);}}
 static FieldInfo Field(Type t,string name)=>t.GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)??throw new Exception(name);
 static Dictionary<int,(string Kind,long Value)> Expected(JsonElement member,int? prefix=null)
 {
  var e=new Dictionary<int,(string,long)>();var writes=member.GetProperty("construction").GetProperty("writes").EnumerateArray().ToArray();
  foreach(var w in writes.Take(prefix??writes.Length))
  {int off=w.GetProperty("offset").GetInt32(),size=w.GetProperty("width").GetInt32();long value=w.GetProperty("value").GetInt64();string kind=w.GetProperty("kind").GetString()!;for(int b=0;b<size;b++)e[off+b]=kind=="scalar"?("scalar",size>8?0:(long)((ulong)value>>(b*8))&255):(kind,value);}
  return e;
 }
 static void Facts(JsonElement member,Func<int,Recovered_Player5b20Byte> read,int? prefix=null)
 {
  var expected=Expected(member,prefix);int extent=member.GetProperty("representedExtent").GetInt32();
  for(int i=0;i<extent;i++)
  {
   var got=read(i);if(!expected.TryGetValue(i,out var value)){Check(got.Kind==Recovered_Player5b20ByteKind.Unknown&&got.RawValue is null&&got.Function is null,"unknown byte "+i.ToString("x"));continue;}
   if(value.Kind=="scalar")Check(got.Kind==Recovered_Player5b20ByteKind.Scalar&&got.RawValue==value.Value&&got.Function is null,"scalar byte");
   else Check(got.Kind==Recovered_Player5b20ByteKind.FunctionIdentity&&got.RawValue is null&&got.Function?.SourceAddress==value.Value,"symbolic function identity");
  }
 }
 static void Main()
 {
  using var document=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"construction-contract.json")));var members=document.RootElement.GetProperty("members").EnumerateArray().ToArray();
  Check(!document.RootElement.GetProperty("memset").GetProperty("nativeBodyRecovered").GetBoolean(),"explicit memset semantic adapter");
  for(int round=0;round<12;round++)
  {
   var cohort=New_OwnedPlayer5b20Cohort.New_ConstructConsecutivePrerequisites();var other=New_OwnedPlayer5b20Cohort.New_ConstructConsecutivePrerequisites();var kept=new Recovered_Player5b20Member[4];
   for(int i=0;i<4;i++)
   {
    var m=cohort.GetMember(i);kept[i]=m;var evidence=members[i];Check(m.SourceEntry==evidence.GetProperty("entry").GetInt32()&&m.SourcePlayerOffset==evidence.GetProperty("playerOffset").GetInt32(),"independent source profile");
    Check(!ReferenceEquals(m,other.GetMember(i)),"owned member identity");Facts(evidence,m.ObserveRelativeByte);Check(m.NewExecutedConstructionStoreCount==evidence.GetProperty("construction").GetProperty("writes").GetArrayLength(),"all source writes executed");
    var history=m.CopyConstructionWrites();var sourceWrites=evidence.GetProperty("construction").GetProperty("writes").EnumerateArray().ToArray();for(int k=0;k<history.Length;k++)Check(history[k].Site==sourceWrites[k].GetProperty("site").GetInt32()&&history[k].Offset==sourceWrites[k].GetProperty("offset").GetInt32()&&history[k].Width==sourceWrites[k].GetProperty("width").GetInt32()&&history[k].Value==sourceWrites[k].GetProperty("value").GetInt64(),"store source mapping");history[0]=default;Check(m.CopyConstructionWrites()[0].Site!=0,"defensive history");
    var calls=m.CopyConstructionCalls();var sourceCalls=evidence.GetProperty("construction").GetProperty("calls").EnumerateArray().ToArray();Check(calls.Length==sourceCalls.Length,"call count");for(int k=0;k<calls.Length;k++)Check(calls[k].Site==sourceCalls[k].GetProperty("site").GetInt32()&&calls[k].Target==sourceCalls[k].GetProperty("target").GetInt32(),"call mapping");
    var snapshot=m.CopyByteObservations();snapshot[0]=default;Check(m.ObserveRelativeByte(0).Kind!=Recovered_Player5b20ByteKind.Unknown,"defensive observations");for(int off=m.RepresentedExtent;off<m.RepresentedExtent+12;off++)Check(m.ObserveRelativeByte(off).Kind==Recovered_Player5b20ByteKind.Unknown,"tail unknown");Throws<ArgumentOutOfRangeException>(()=>m.ObserveRelativeByte(-1));
   }
   Throws<InvalidOperationException>(()=>cohort.GetMember(0).Dispose());Check(kept.All(x=>!x.NewIsDisposed),"borrowed member cannot invalidate owner lifetime");
   var vector=cohort.GetMember(2).VectorAt150;Check(vector.BeginAt00 is null&&vector.EndAt08 is null&&vector.CapacityAt10 is null&&vector.NewExecutedSourceStores==4,"three construction plus distinct reset vector writes");
   var ids=document.RootElement.GetProperty("functionIdentities").EnumerateArray().ToArray();for(int i=0;i<10;i++){var identity=cohort.GetMember(2).ObserveFunctionSlot(i)!;Check(identity.SourceAddress==ids[i].GetProperty("relocation").GetProperty("address").GetInt32()&&identity.SourceGot==ids[i].GetProperty("got").GetInt32()&&identity.OriginalSymbol==ids[i].GetProperty("relocation").GetProperty("symbol").GetString(),"original symbol identity");}
   Check(!typeof(Recovered_Player5b20FunctionIdentity).GetMethods().Any(x=>x.Name=="Invoke"),"identity is not executable delegate");Throws<ArgumentOutOfRangeException>(()=>cohort.GetMember(2).ObserveFunctionSlot(10));Throws<InvalidOperationException>(()=>cohort.GetMember(0).ObserveFunctionSlot(0));
   // Two identical final scalar states do not justify skipping source cleanup writes.
   foreach(int i in new[]{0,1,3})
   {var m=cohort.GetMember(i);var bytes=(byte[])Field(m.GetType(),"scalar").GetValue(m)!;foreach(var pair in Expected(members[i]))bytes[pair.Key]=0x7f;m.Recovered_FreshCleanupOnly();Facts(members[i],m.ObserveRelativeByte);Check(m.NewExecutedCleanupStoreCount==members[i].GetProperty("freshCleanup").GetProperty("writes").GetArrayLength(),"cleanup executes actual rewrites");}
   var begin=Field(vector.GetType(),"begin");begin.SetValue(vector,new object());Throws<InvalidOperationException>(cohort.Dispose);Check(kept.All(x=>!x.NewIsDisposed),"whole-cohort preflight is atomic");begin.SetValue(vector,null);
   cohort.Dispose();cohort.Dispose();Check(cohort.CopyCleanupOffsets().SequenceEqual(new[]{0x5eb0,0x5cf0,0x5cd8,0x5b20}),"reverse completed source member cleanup");Check(kept[2].NewPerformedProvedVectorCleanup,"proved vector cleanup recorded");
   for(int i=0;i<4;i++){Check(kept[i].NewIsDisposed,"disposed owned member");Throws<ObjectDisposedException>(()=>kept[i].CopyByteObservations());Check(kept[i].CopyFreshCleanupWrites().Length==members[i].GetProperty("freshCleanup").GetProperty("writes").GetArrayLength(),"cleanup history");}
   Throws<ObjectDisposedException>(()=>{_=vector.BeginAt00;});Throws<ObjectDisposedException>(()=>cohort.GetMember(0));other.Dispose();
  }
  for(int round=0;round<3;round++)for(int profile=0;profile<4;profile++)
  {
   int count=members[profile].GetProperty("construction").GetProperty("writes").GetArrayLength();
   for(int point=0;point<=count;point++)
   {
    var f=new New_Player5b20Faults{Profile=profile,AfterStores=point};New_OwnedPlayer5b20Cohort? published=null;Throws<New_Player5b20InjectedFailure>(()=>published=New_OwnedPlayer5b20Cohort.New_TestConstruct(f));Check(published is null,"failure publishes no cohort");Facts(members[profile],i=>f.FailureFacts![i],point);
    Check(f.CompletedMembersCleanup.SequenceEqual(members.Take(profile).Reverse().Select(m=>m.GetProperty("playerOffset").GetInt32())),"completed members reversed, partial not fabricated complete");Check(f.CompletedVectorCleaned==(profile==2&&point>=3),"only completed vector receives source-null cleanup");
   }
  }
  foreach(var single in new[]{Recovered_Player5b20Member.Recovered_ConstructAt5100ac(),Recovered_Player5b20Member.Recovered_ConstructAtA6396c(),Recovered_Player5b20Member.Recovered_ConstructAt52f1e4(),Recovered_Player5b20Member.Recovered_ConstructAtDb8ddc()}){single.Dispose();single.Dispose();Check(single.NewIsDisposed,"independent factory lifetime");}
  // Budget check measures a small NEW four-member cohort, never a Player pool.
  using(var warm=New_OwnedPlayer5b20Cohort.New_ConstructConsecutivePrerequisites()){}
  long before=GC.GetAllocatedBytesForCurrentThread();for(int i=0;i<32;i++){using var c=New_OwnedPlayer5b20Cohort.New_ConstructConsecutivePrerequisites();}long allocated=GC.GetAllocatedBytesForCurrentThread()-before;Check(allocated/32<16_384,"bounded compact managed cohort allocation");
  Console.WriteLine($"PASS: {n} assertions; four owned source-order members; {allocated/32} NEW allocated bytes/cohort in measured serial loop; no full Player/pool allocation");
 }
}

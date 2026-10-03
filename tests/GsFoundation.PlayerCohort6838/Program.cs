using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
static class Program
{
 static long n;
 static void Check(bool ok,string message){n++;if(!ok)throw new Exception(message);}
 static void Throws<T>(Action f)where T:Exception{try{f();throw new Exception("missing "+typeof(T).Name);}catch(T){n++;}catch(Exception e){throw new Exception("expected "+typeof(T).Name+", got "+e.GetType().Name,e);}}
 static FieldInfo Field(Type t,string name)=>t.GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)??throw new Exception(name);
 static byte[] Backing(Recovered_Player6838BytesView v)=>(byte[])Field(v.GetType(),"bytes").GetValue(v)!;
 static void Facts(JsonElement e,Recovered_Player6838Member m)
 {
  var ranges=e.GetProperty("byteRanges").EnumerateArray().Select(x=>(Off:x.GetProperty("offset").GetInt32(),Len:x.GetProperty("length").GetInt32(),Value:x.GetProperty("value").GetInt32())).ToArray();int extent=e.GetProperty("representedExtent").GetInt32(),r=0;
  for(int i=0;i<extent+32;i++)
  {while(r<ranges.Length&&i>=ranges[r].Off+ranges[r].Len)r++;byte? expected=r<ranges.Length&&i>=ranges[r].Off?(byte)ranges[r].Value:null;Check(m.ObserveRelativeByte(i)==expected,"actual scalar or source-unknown byte");}
  Check(m.CopyKnownRanges().Sum(x=>x.Length)==e.GetProperty("knownByteCount").GetInt32(),"actual knownness count");
 }
 static void Main()
 {
  using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"construction-contract.json")));var es=doc.RootElement.GetProperty("members").EnumerateArray().ToArray();
  for(int round=0;round<4;round++)
  {
   var c=New_OwnedPlayer6838Cohort.New_ConstructConsecutivePrerequisites();var other=New_OwnedPlayer6838Cohort.New_ConstructConsecutivePrerequisites();var held=Enumerable.Range(0,4).Select(c.GetMember).ToArray();
   for(int p=0;p<4;p++)
   {
    var m=held[p];Facts(es[p],m);Check(m.SourceConstructionExecuted&&m.SourceEntry==es[p].GetProperty("entry").GetInt32()&&m.SourcePlayerOffset==es[p].GetProperty("playerOffset").GetInt32(),"real source placement/operation");Check(m.NativeSize is null&&!ReferenceEquals(m,other.GetMember(p)),"independent identity, no sizeof inference");
    var writes=m.CopyConstructionWrites();var expected=es[p].GetProperty("construction").GetProperty("writes").EnumerateArray().ToArray();Check(writes.Length==expected.Length,"write count");for(int i=0;i<writes.Length;i++)Check(writes[i]==new Recovered_Player6838Write(expected[i].GetProperty("site").GetInt32(),expected[i].GetProperty("offset").GetInt32(),expected[i].GetProperty("width").GetInt32(),expected[i].GetProperty("value").GetInt64()),"write program mapping");if(writes.Length>0){writes[0]=default;Check(m.CopyConstructionWrites()[0].Site!=0,"defensive metadata");}
    var calls=m.CopyConstructionCalls();var ce=es[p].GetProperty("construction").GetProperty("calls").EnumerateArray().ToArray();Check(calls.Length==ce.Length,"call count");for(int i=0;i<calls.Length;i++)Check(calls[i].Site==ce[i].GetProperty("site").GetInt32()&&calls[i].Target==ce[i].GetProperty("target").GetInt32(),"call mapping");
    Throws<ArgumentOutOfRangeException>(()=>m.ObserveRelativeByte(-1));Throws<ArgumentOutOfRangeException>(()=>m.CopyByteObservations(0,4097));Throws<ArgumentOutOfRangeException>(()=>m.CopyByteObservations(int.MaxValue,2));var copy=m.CopyByteObservations(0,32);copy[0]=42;Check(m.ObserveRelativeByte(0)!=42,"defensive bounded observations");
    Check(m.SourceDestructorProved==(p<2),"source destruction boundary");Check((m.CopySourceCleanupWrites() is null)==(p>=2),"unproved cleanup is null, not successful empty body");
   }
   Check(held[0].RepresentedExtent==0&&held[0].ObserveRelativeByte(0x40000000)==null,"empty body implies no known object bytes");
   var vector=held[1].Vector;Check(vector.PointerAt00 is null&&vector.PointerAt08 is null&&vector.PointerAt10 is null,"actual null vector words");
   var data=held[2].DataAt00;var aux=held[2].AuxiliaryAt40000;var db=Backing(data);var ab=Backing(aux);
   Check(db.Length==262144&&ab.Length==2048&&data.NewExecutedZeroOperations==1&&aux.NewExecutedZeroOperations==1,"actual exact sized clears");Check(!ReferenceEquals(db,Backing(other.GetMember(2).DataAt00)),"actual backing ownership");
   var dc=data.CopyKnownBytes(100,64);dc[0]=33;Check(data.Observe(100)==0,"defensive raw copy");Throws<ArgumentOutOfRangeException>(()=>data.CopyKnownBytes(0,4097));Throws<ArgumentOutOfRangeException>(()=>data.Observe(262144));
   db[123]=47;ab[2047]=62;Check(held[2].ObserveRelativeByte(123)==47&&held[2].ObserveRelativeByte(0x407ff)==62,"observations read real held bytes");Check(held[2].NewExecutedFlag00Writes==2,"separate repeated byte store");
   Check(!held[3].GetType().GetFields(BindingFlags.NonPublic|BindingFlags.Instance).Where(f=>f.FieldType.IsArray).Any(f=>f.GetValue(held[3]) is Array a&&a.Length>4096),"sparse fourth member has no large array");
   Throws<InvalidOperationException>(()=>held[0].Dispose());var begin=Field(vector.GetType(),"begin");begin.SetValue(vector,new object());Throws<InvalidOperationException>(c.Dispose);Check(held.All(x=>!x.NewIsDisposed),"nonnull cleanup rejected before any release");begin.SetValue(vector,null);
   var end=Field(vector.GetType(),"end");end.SetValue(vector,new object());Throws<InvalidOperationException>(c.Dispose);end.SetValue(vector,null);
   Array.Fill(db,(byte)17);Array.Fill(ab,(byte)81);c.Dispose();c.Dispose();
   Check(c.CopyCleanupOffsets().SequenceEqual(new[]{0x47120,0x68f8,0x68c8,0x6838}),"reverse owned release order");
   Check(held[0].CopyReleaseSummary()==new New_Player6838ReleaseSummary(New_Player6838ReleaseMode.ExactEmptySourceCleanupThenNewDrop,0,0,0),"fully proven empty destructor only at aaa04e");
   Check(held[1].CopyReleaseSummary()==new New_Player6838ReleaseSummary(New_Player6838ReleaseMode.ProvedFreshNullCleanupThenNewDrop,5,0,0),"vector executes actual fresh-null reads");
   Check(held[2].CopyReleaseSummary()==new New_Player6838ReleaseSummary(New_Player6838ReleaseMode.NewDropOnlyNativeDestructorUnproved,0,0,264192),"unknown destructor separate from NEW clear/drop");Check(held[3].CopyReleaseSummary().Mode==New_Player6838ReleaseMode.NewDropOnlyNativeDestructorUnproved,"fourth destructor unproved");
   Check(db.All(x=>x==0)&&ab.All(x=>x==0),"NEW clear executes on altered backing");Check(Field(data.GetType(),"bytes").GetValue(data) is null&&Field(aux.GetType(),"bytes").GetValue(aux) is null,"retained views drop backing references");
   Throws<ObjectDisposedException>(()=>data.CopyKnownBytes(0,1));Throws<ObjectDisposedException>(()=>aux.Observe(0));Throws<ObjectDisposedException>(()=>{_=vector.PointerAt00;});foreach(var m in held)Throws<ObjectDisposedException>(()=>m.CopyKnownRanges());other.Dispose();
  }
  foreach(int p in new[]{1,2}){var m=Recovered_Player6838Member.New_TestConstruct(p,new New_Player6838Faults{PoisonBeforeDefaults=true,PoisonBeforeRepeatedFlag=true});Facts(es[p],m);m.Dispose();}
  int[] maxima=[1,4,9,2];for(int round=0;round<4;round++)for(int p=0;p<4;p++)for(int stage=0;stage<=maxima[p];stage++)
  {
   var f=new New_Player6838Faults{Profile=p,Stage=stage,PoisonBeforeDefaults=true};New_OwnedPlayer6838Cohort? published=null;Throws<New_Player6838InjectedFailure>(()=>published=New_OwnedPlayer6838Cohort.New_TestConstruct(f));Check(published is null,"failure never publishes root");
   var expected=new List<Recovered_Player6838Range>();
   if(p==1)for(int slot=0;slot<Math.Max(0,stage-1);slot++)expected.Add(new(slot*8,8));
   if(p==2){if(stage>=2)expected.Add(new(0,0x40000));if(stage>=4)expected.Add(new(0x40000,0x800));if(stage>=5)expected.Add(new(0x40800,1));if(stage>=6)expected.Add(new(0x40801,1));if(stage>=7)expected.Add(new(0x40804,4));if(stage>=8)expected.Add(new(0x40808,8));}
   if(p==3){if(stage>=1)expected.Add(new(0x40008,4));if(stage>=2)expected.Add(new(0x40010,8));}
   Check(f.KnownRanges.SequenceEqual(expected),"exact partial source knownness, independent of CLR defaults");Check(f.KnownPayloadsZero,"known payloads actually cleared before failure");
   Check(f.CompletedMembersCleanup.SequenceEqual(es.Take(p).Reverse().Select(e=>e.GetProperty("playerOffset").GetInt32())),"only completed predecessors, reverse release");
   int bytes=p==2&&stage>=3?264192:p==2&&stage>=1?262144:0;Check(f.NewClearedBytes==bytes,"actual partial allocated-byte release");
   foreach(var view in new[]{f.DataView,f.AuxiliaryView})if(view is not null){Check(Field(view.GetType(),"bytes").GetValue(view) is null,"partial retained view backing null");Throws<ObjectDisposedException>(()=>view.Observe(0));}
   foreach(var backing in new[]{f.DataBacking,f.AuxiliaryBacking})if(backing is not null)Check(backing.All(x=>x==0),"partial failure truly clears poisoned backing");
  }
  foreach(var m in new[]{Recovered_Player6838Member.Recovered_ConstructAtAaa044(),Recovered_Player6838Member.Recovered_ConstructAt4f41c0(),Recovered_Player6838Member.Recovered_ConstructAt7e6104(),Recovered_Player6838Member.Recovered_ConstructAt51eba8()}){m.Dispose();m.Dispose();Check(m.NewIsDisposed,"independent factories");}
  using(var warm=New_OwnedPlayer6838Cohort.New_ConstructConsecutivePrerequisites()){}
  long before=GC.GetAllocatedBytesForCurrentThread();for(int i=0;i<32;i++){using var c=New_OwnedPlayer6838Cohort.New_ConstructConsecutivePrerequisites();}long allocated=(GC.GetAllocatedBytesForCurrentThread()-before)/32;Check(allocated>=264192&&allocated<280000,"compact actual CLR allocation budget, no rich-byte arrays");
  Console.WriteLine($"PASS: {n} assertions; 20 failure boundaries x4; warm construction+disposal CLR allocated bytes/cohort={allocated}; not retained/peak/native sizeof");
 }
}

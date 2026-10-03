using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.IntrusiveLists;
static class Program
{
 static int n;
 static void Check(bool ok,string what){n++;if(!ok)throw new Exception(what);}
 static void Throws<T>(Action f)where T:Exception{try{f();throw new Exception("missing "+typeof(T).Name);}catch(T){n++;}}
 static FieldInfo Field(Type t,string name)=>t.GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)??throw new Exception(name);
 static void ByteFacts(JsonElement member,Func<int,Recovered_CohortByte> observe)
 {
  var expected=member.GetProperty("byteFacts").EnumerateArray().ToDictionary(x=>x[0].GetInt32(),x=>x[1].Clone());int extent=member.GetProperty("representedExtent").GetInt32();
  for(int i=0;i<extent+32;i++)
  {
   var got=observe(i);
   if(!expected.TryGetValue(i,out var e)){Check(got.Kind==Recovered_CohortByteKind.Unknown&&got.RawValue is null&&got.SymbolicValue is null,$"unknown {i:x}");continue;}
   if(e.ValueKind==JsonValueKind.Number)Check(got.Kind==Recovered_CohortByteKind.Scalar&&got.RawValue==e.GetInt32()&&got.SymbolicValue is null,$"scalar {i:x}");
   else Check(got.Kind==(e[0].GetString()=="self"?Recovered_CohortByteKind.SelfReference:Recovered_CohortByteKind.SymbolicVtable)&&got.RawValue is null&&got.SymbolicValue==e[1].GetInt32(),$"reference {i:x}");
  }
  Throws<ArgumentOutOfRangeException>(()=>observe(-1));
 }
 static void Calls(JsonElement e,Recovered_CohortCall[] got)
 {var a=e.EnumerateArray().ToArray();Check(a.Length==got.Length,"call length");for(int i=0;i<a.Length;i++)Check(got[i]==new Recovered_CohortCall(a[i].GetProperty("site").GetInt32(),a[i].GetProperty("target").GetInt32(),a[i].GetProperty("thisOffset").GetInt32()),"call order");}
 static void Writes(JsonElement e,Recovered_CohortWrite[] got)
 {var a=e.EnumerateArray().ToArray();Check(a.Length==got.Length,"write length");for(int i=0;i<a.Length;i++){var r=a[i];var k=Enum.Parse<Recovered_CohortByteKind>(r.GetProperty("kind").GetString()!,true);Check(got[i]==new Recovered_CohortWrite(r.GetProperty("site").GetInt32(),r.GetProperty("offset").GetInt32(),r.GetProperty("width").GetInt32(),k,r.GetProperty("value").GetInt64()),"write order");}}
 static void Main()
 {
  using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"construction-contract.json")));var a=doc.RootElement.GetProperty("members")[0];var b=doc.RootElement.GetProperty("members")[1];
  for(int iteration=0;iteration<16;iteration++)
  {
   var x=Recovered_PlayerChild5148.Recovered_ConstructAt54180c();var x2=Recovered_PlayerChild5148.Recovered_ConstructAt54180c();var small=x.SmallAt18;
   Check(x.NewExecutedFreshResetCount==1,"distinct executed reset");
   Field(small.GetType(),"at08").SetValue(small,17);small.ResetAt743df2();Check(small.DwordAt08==0&&x.NewExecutedFreshResetCount==2,"reset performs store, not empty success");Check(x.DwordAt08==-1&&x.DwordAt30==-1&&x.DwordAt0c==0&&x.DwordAt10==0&&x.DwordAt40==1,"five root stores");
   Check(small.PointerAt00 is null&&small.DwordAt08==0&&small.DwordAt0c==0&&small.DwordAt10==0&&small.DwordAt14==0,"actual small child");
   Check(!ReferenceEquals(x.TreeAt48.HeaderAt08,x2.TreeAt48.HeaderAt08)&&!ReferenceEquals(small,x2.SmallAt18),"owned child identities");
   ByteFacts(a,x.ObserveRelativeByte);Calls(a.GetProperty("construction").GetProperty("calls"),x.CopyConstructionCalls());Writes(a.GetProperty("construction").GetProperty("writes"),x.CopyConstructionWrites());
   var snapshot=x.CopyByteObservations();snapshot[8]=default;Check(x.ObserveRelativeByte(8).RawValue==255,"defensive byte copy");var calls=x.CopyConstructionCalls();calls[0]=default;Check(x.CopyConstructionCalls()[0].TargetEntry==0x743c20,"defensive history copy");
   Check(x.CopyFreshCleanupCalls().Length==0,"cleanup has not happened");
   // Negative cleanup must reject before mutating the tree or lifetime.
   var pointer=Field(small.GetType(),"pointer");var token=new object();pointer.SetValue(small,token);
   Throws<InvalidOperationException>(x.Dispose);Check(!x.IsDisposed&&ReferenceEquals(x.SmallAt18,small)&&x.TreeAt48 is not null,"atomic cleanup preflight");pointer.SetValue(small,null);
   x.Dispose();x.Dispose();Check(x.IsDisposed,"disposed");Calls(a.GetProperty("freshCleanup").GetProperty("calls"),x.CopyFreshCleanupCalls());Writes(a.GetProperty("freshCleanup").GetProperty("writes"),x.CopyFreshCleanupWrites());
   Throws<ObjectDisposedException>(()=>x.ObserveRelativeByte(0));Throws<ObjectDisposedException>(()=>x.CopyByteObservations());Throws<ObjectDisposedException>(()=>{_=small.PointerAt00;});Throws<ObjectDisposedException>(()=>{_=x.TreeAt48;});x2.Dispose();
   var y=Recovered_PlayerChild51c8.Recovered_ConstructAt80133c();var y2=Recovered_PlayerChild51c8.Recovered_ConstructAt80133c();Check(y.PointerAtF0 is null&&y.PointerAtF8 is null,"null identities");
   var retained=y.GetList(0);var retainedNode=retained.HeadAt00;
   for(int i=0;i<5;i++){var list=y.GetList(i);Check(ReferenceEquals(list.HeadNext,list.TailAt18)&&ReferenceEquals(list.TailPrevious,list.HeadAt00),"live sentinel identity");Check(list.HeadAt00.SourceVirtualType=="KNode"&&list.TailAt18.SymbolicVtableAddressPoint==0x1c20bd0,"symbol proof");Check(!ReferenceEquals(list.HeadAt00,y2.GetList(i).HeadAt00),"independent nodes");if(i>0)Check(!ReferenceEquals(list.HeadAt00,y.GetList(i-1).HeadAt00),"distinct per-list heads");}
   ByteFacts(b,y.ObserveRelativeByte);Calls(b.GetProperty("construction").GetProperty("calls"),y.CopyConstructionCalls());Writes(b.GetProperty("construction").GetProperty("writes"),y.CopyConstructionWrites());
   Throws<ArgumentOutOfRangeException>(()=>y.GetList(-1));Throws<ArgumentOutOfRangeException>(()=>y.GetList(5));
   var sy=y.CopyByteObservations();sy[0]=default;Check(y.ObserveRelativeByte(0).Kind==Recovered_CohortByteKind.SymbolicVtable,"defensive observations");
   var actual=(Recovered_DualSentinelList)Field(retained.GetType(),"list").GetValue(retained)!;var next=Field(typeof(Recovered_KNode),"next");next.SetValue(actual.HeadAt00,null);
   Throws<InvalidOperationException>(y.Dispose);Check(!y.IsDisposed&&y.NewExecutedDestructorVptrWrites==0,"list preflight before any dtor");next.SetValue(actual.HeadAt00,actual.TailAt18);
   Field(retainedNode.GetType(),"vtableAddressPoint").SetValue(retainedNode,0);
   y.Dispose();y.Dispose();Check((int)Field(retainedNode.GetType(),"vtableAddressPoint").GetValue(retainedNode)! ==0x1c20bd0,"destructor executes symbolic vptr store");Check(y.NewExecutedDestructorVptrWrites==10,"ten actual vptr destructor stores");Calls(b.GetProperty("freshCleanup").GetProperty("calls"),y.CopyFreshCleanupCalls());Writes(b.GetProperty("freshCleanup").GetProperty("writes"),y.CopyFreshCleanupWrites());
   Throws<ObjectDisposedException>(()=>y.GetList(0));Throws<ObjectDisposedException>(()=>{_=retained.HeadAt00;});Throws<ObjectDisposedException>(()=>{_=retainedNode.SymbolicVtableAddressPoint;});Throws<ObjectDisposedException>(()=>y.CopyByteObservations());y2.Dispose();
  }
  for(int iteration=0;iteration<16;iteration++)
  {
   for(int point=0;point<5;point++)
   {
    var f=new New_CohortFaults{Point=point};Recovered_PlayerChild5148? published=null;
    Throws<New_CohortInjectedFailure>(()=>published=Recovered_PlayerChild5148.New_TestConstruct(f));Check(published is null,"no partial 5148 publication");
    int[] expected=point==0?[]:point==1?[0x18]:[0x48,0x18];Check(f.CopyCleanup().SequenceEqual(expected),"completed members reverse cleanup");
   }
   for(int point=0;point<7;point++)
   {
    var f=new New_CohortFaults{Point=point};Recovered_PlayerChild51c8? published=null;
    Throws<New_CohortInjectedFailure>(()=>published=Recovered_PlayerChild51c8.New_TestConstruct(f));Check(published is null,"no partial 51c8 publication");
    Check(f.CopyCleanup().SequenceEqual(Enumerable.Range(0,Math.Min(point,5)).Reverse().Select(x=>x*48)),"completed list reverse cleanup");
   }
  }
  Check(doc.RootElement.GetProperty("nextAllocationBoundary").GetProperty("implemented").GetBoolean()==false,"52d8 boundary explicit");
  Console.WriteLine($"PASS: {n} assertions; two independently owned source-order prerequisites, bounded knownness, fresh cleanup and NEW atomic failure/lifetime policy");
 }
}

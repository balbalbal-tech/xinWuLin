using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.IntrusiveLists;
static class Program
{
 static int n;
 static void Check(bool ok,string what){n++;if(!ok)throw new Exception(what);}
 static void Throws<T>(Action f)where T:Exception{try{f();throw new Exception("missing "+typeof(T).Name);}catch(T){n++;}catch(Exception e){throw new Exception("expected "+typeof(T).Name+", got "+e.GetType().Name,e);}}
 static FieldInfo Field(Type t,string name)=>t.GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)??throw new Exception(name);
 static void Facts(JsonElement e,Func<int,Recovered_Player5f00Byte> read,HashSet<int>? only=null)
 {
  var expected=e.GetProperty("byteFacts").EnumerateArray().ToDictionary(x=>x[0].GetInt32(),x=>x[1].Clone());int extent=e.GetProperty("representedExtent").GetInt32();
  for(int i=0;i<extent;i++)
  {var got=read(i);if(!expected.TryGetValue(i,out var x)||(only is not null&&!only.Contains(i))){Check(got==default,"unknown byte "+i.ToString("x"));continue;}
   if(x.ValueKind==JsonValueKind.Number)Check(got.Kind==Recovered_Player5f00ByteKind.Scalar&&got.RawValue==x.GetInt32()&&got.SourceAddress is null&&got.TargetOffset is null,"actual scalar");
   else if(x[0].GetString()=="vtable")Check(got.Kind==Recovered_Player5f00ByteKind.SymbolicVtable&&got.SourceAddress==x[1].GetInt32()&&got.RawValue is null,"symbolic vptr");
   else Check(got.Kind==Recovered_Player5f00ByteKind.SelfReference&&got.TargetOffset==x[1].GetInt32()&&got.RawValue is null,"symbolic self link");
  }
 }
 static void Main()
 {
  using var d=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"construction-contract.json")));var evidence=d.RootElement.GetProperty("members").EnumerateArray().ToArray();
  Check(!evidence[1].GetProperty("sourceDestructorRecovered").GetBoolean()&&evidence[1].GetProperty("freshCleanup").ValueKind==JsonValueKind.Null,"5f28 native destructor is unproved");
  for(int round=0;round<24;round++)
  {
   var c=New_OwnedPlayer5f00Cohort.New_ConstructConsecutivePrerequisites();var other=New_OwnedPlayer5f00Cohort.New_ConstructConsecutivePrerequisites();var held=new Recovered_Player5f00Member[4];
   for(int i=0;i<4;i++)
   {
    var m=c.GetMember(i);held[i]=m;Facts(evidence[i],m.ObserveRelativeByte);Check(m.SourceEntry==evidence[i].GetProperty("entry").GetInt32()&&m.SourcePlayerOffset==evidence[i].GetProperty("playerOffset").GetInt32(),"real caller placement");Check(!ReferenceEquals(m,other.GetMember(i)),"owned member identities");
    var writes=m.CopyConstructionWrites();var rows=evidence[i].GetProperty("construction").GetProperty("writes").EnumerateArray().ToArray();Check(writes.Length==rows.Length,"source write count");for(int w=0;w<writes.Length;w++)Check(writes[w]==new Recovered_Player5f00Write(rows[w].GetProperty("site").GetInt32(),rows[w].GetProperty("offset").GetInt32(),rows[w].GetProperty("width").GetInt32(),rows[w].GetProperty("kind").GetString()!,rows[w].GetProperty("value").GetInt64()),"source write mapping");
    var calls=m.CopyConstructionCalls();var cs=evidence[i].GetProperty("construction").GetProperty("calls").EnumerateArray().ToArray();Check(calls.Length==cs.Length,"call count");for(int k=0;k<calls.Length;k++)Check(calls[k].Target==cs[k].GetProperty("target").GetInt32()&&calls[k].Site==cs[k].GetProperty("site").GetInt32(),"source calls");
    writes[0]=default;Check(m.CopyConstructionWrites()[0].Site!=0,"defensive history");var snapshot=m.CopyByteObservations();snapshot[0]=default;Check(m.ObserveRelativeByte(0)!=default,"defensive state copy");for(int off=m.RepresentedExtent;off<m.RepresentedExtent+16;off++)Check(m.ObserveRelativeByte(off)==default,"no inferred sizeof padding");Throws<ArgumentOutOfRangeException>(()=>m.ObserveRelativeByte(-1));
   }
   var vector=c.GetMember(0).VectorAt08;Check(vector.BeginAt00 is null&&vector.EndAt08 is null&&vector.CapacityAt10 is null,"owned empty vector");
   var reset=c.GetMember(1);Check(reset.NewExecutedFreshResetCount==1,"ctor executes fresh reset");Field(reset.GetType(),"at00").SetValue(reset,51);Field(reset.GetType(),"at08").SetValue(reset,(byte)17);Field(reset.GetType(),"at18").SetValue(reset,92);reset.Recovered_FreshNullResetAt53a1a0();Facts(evidence[1],reset.ObserveRelativeByte);Check(reset.NewExecutedFreshResetCount==2,"separate actual reset operation");
   var pointer=Field(reset.GetType(),"pointer");pointer.SetValue(reset,new object());Field(reset.GetType(),"at00").SetValue(reset,51);Throws<InvalidOperationException>(reset.Recovered_FreshNullResetAt53a1a0);Check(reset.NewExecutedFreshResetCount==2&&reset.ObserveRelativeByte(0).RawValue==51,"nonnull owner/global boundary rejects before writes");pointer.SetValue(reset,null);reset.Recovered_FreshNullResetAt53a1a0();int resetsBeforeDispose=reset.NewExecutedFreshResetCount;
   Check(reset.CopySourceCleanupWrites() is null,"unknown native cleanup is not empty successful cleanup");
   var h=c.GetMember(3).HeadAt00;var t=c.GetMember(3).TailAt18;Check(ReferenceEquals(c.GetMember(3).HeadNext,t)&&ReferenceEquals(c.GetMember(3).TailPrevious,h),"actual owned self links");Check(!ReferenceEquals(h,other.GetMember(3).HeadAt00)&&h.SourceVirtualType=="KNode","independent symbol-proved nodes");
   Throws<InvalidOperationException>(()=>held[0].Dispose());Check(held.All(x=>!x.NewIsDisposed),"borrowed child lifetime guard");
   var begin=Field(vector.GetType(),"begin");begin.SetValue(vector,new object());Throws<InvalidOperationException>(c.Dispose);Check(held.All(x=>!x.NewIsDisposed),"cohort vector preflight atomic");begin.SetValue(vector,null);
   var list=(Recovered_DualSentinelList)Field(held[3].GetType(),"list").GetValue(held[3])!;var next=Field(typeof(Recovered_KNode),"next");next.SetValue(list.HeadAt00,null);Throws<InvalidOperationException>(c.Dispose);Check(held.All(x=>!x.NewIsDisposed),"list preflight atomic");next.SetValue(list.HeadAt00,list.TailAt18);
   Field(held[3].GetType(),"tailVptr").SetValue(held[3],0);Field(held[2].GetType(),"currentVptr").SetValue(held[2],0);
   c.Dispose();c.Dispose();Check(c.CopyCleanupOffsets().SequenceEqual(new[]{0x5f70,0x5f48,0x5f28,0x5f00}),"NEW owned release order");
   Check(held[1].CopyReleaseSummary().Mode==New_Player5f00ReleaseMode.NewDropOnlyNativeDestructorUnproved&&held[1].CopyReleaseSummary().SourceStoreCount==0&&held[1].CopySourceCleanupWrites() is null&&held[1].NewExecutedFreshResetCount==resetsBeforeDispose,"NEW disposal does not relabel or execute reset as destructor");
   Check(held[2].CopyReleaseSummary()==new New_Player5f00ReleaseSummary(New_Player5f00ReleaseMode.ProvedFreshSourceCleanupThenNewDrop,0x1c20df0,0x1c20bd0,2),"KIndexNode derived then base vptr stores");Check((int)Field(held[2].GetType(),"currentVptr").GetValue(held[2])! ==0x1c20bd0,"actual base vptr restored");
   Check((int)Field(held[3].GetType(),"tailVptr").GetValue(held[3])! ==0x1c20bd0&&held[3].CopyReleaseSummary().SourceStoreCount==2,"actual sentinel vptr stores");
   for(int i=0;i<4;i++){Check(held[i].NewIsDisposed,"member dropped");Throws<ObjectDisposedException>(()=>held[i].CopyByteObservations());if(i!=1)Check(held[i].CopySourceCleanupWrites()!.Length==evidence[i].GetProperty("freshCleanup").GetProperty("writes").GetArrayLength(),"source cleanup writes");}
   Throws<ObjectDisposedException>(()=>{_=vector.BeginAt00;});Throws<ObjectDisposedException>(()=>{_=h.SourceVirtualType;});other.Dispose();
  }
  int[] maximum=[2,4,1,1];for(int round=0;round<16;round++)for(int profile=0;profile<4;profile++)for(int stage=0;stage<=maximum[profile];stage++)
  {
   var f=new New_Player5f00Faults{Profile=profile,Stage=stage};New_OwnedPlayer5f00Cohort? published=null;Throws<New_Player5f00InjectedFailure>(()=>published=New_OwnedPlayer5f00Cohort.New_TestConstruct(f));Check(published is null,"no partial cohort publication");HashSet<int>? known=null;
   if(stage==0)known=[];else if(profile==0&&stage==1)known=Enumerable.Range(0,8).ToHashSet();else if(profile==1){known=Enumerable.Range(16,8).ToHashSet();if(stage>=2)known.Add(8);if(stage>=3)known.UnionWith(Enumerable.Range(0,4));if(stage>=4)known.UnionWith(Enumerable.Range(24,4));}
   Facts(evidence[profile],i=>f.Facts![i],known);Check(f.CompletedMembersCleanup.SequenceEqual(evidence.Take(profile).Reverse().Select(x=>x.GetProperty("playerOffset").GetInt32())),"completed predecessors only, reverse order");Check(f.CompletedChildCleaned==((profile==0&&stage==2)||((profile==2||profile==3)&&stage==1)),"only returned owned child gets source-null cleanup");
  }
  foreach(var m in new[]{Recovered_Player5f00Member.Recovered_ConstructAt4ffd78(),Recovered_Player5f00Member.Recovered_ConstructAt4f247e(),Recovered_Player5f00Member.Recovered_ConstructAt4f24a4(),Recovered_Player5f00Member.Recovered_ConstructAt4b9cfa()}){m.Dispose();m.Dispose();Check(m.NewIsDisposed,"independent factory disposal");}
  Console.WriteLine($"PASS: {n} assertions; four held prerequisites, exact factory reuse, explicit 5f28 NEW-only disposal, source/null guards and 12 failure boundaries");
 }
}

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
 static void Facts(JsonElement e,Func<int,Recovered_Player5fa0Byte> read,HashSet<int>? only=null,int? firstVptr=null)
 {
  var expected=e.GetProperty("byteFacts").EnumerateArray().ToDictionary(x=>x[0].GetInt32(),x=>x[1].Clone());int extent=e.GetProperty("representedExtent").GetInt32();
  for(int i=0;i<extent;i++)
  {var got=read(i);if(!expected.TryGetValue(i,out var x)||(only is not null&&!only.Contains(i))){Check(got==default,"unknown byte "+i.ToString("x"));continue;}
   if(x.ValueKind==JsonValueKind.Number)Check(got.Kind==Recovered_Player5fa0ByteKind.Scalar&&got.RawValue==x.GetInt32()&&got.SourceAddress is null&&got.TargetOffset is null,"actual scalar "+i.ToString("x"));
   else if(x[0].GetString()=="vtable")Check(got.Kind==Recovered_Player5fa0ByteKind.SymbolicVtable&&got.SourceAddress==(i<8&&firstVptr is not null?firstVptr:x[1].GetInt32())&&got.RawValue is null&&got.TargetOffset is null,"symbolic vptr");
   else Check(got.Kind==Recovered_Player5fa0ByteKind.SelfReference&&got.TargetOffset==x[1].GetInt32()&&got.RawValue is null&&got.SourceAddress is null,"symbolic self link");
  }
 }
 static byte[] Buffer(Recovered_Player5fa0PayloadView v)=>(byte[])Field(v.GetType(),"bytes").GetValue(v)!;
 static void Main()
 {
  using var d=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"construction-contract.json")));var evidence=d.RootElement.GetProperty("members").EnumerateArray().ToArray();
  Check(!evidence[1].GetProperty("sourceDestructorRecovered").GetBoolean()&&evidence[1].GetProperty("freshCleanup").ValueKind==JsonValueKind.Null,"5fd0 native destructor is unproved");
  for(int round=0;round<16;round++)
  {
   var c=New_OwnedPlayer5fa0Cohort.New_ConstructConsecutivePrerequisites();var other=New_OwnedPlayer5fa0Cohort.New_ConstructConsecutivePrerequisites();var held=new Recovered_Player5fa0Member[4];
   for(int i=0;i<4;i++)
   {
    var m=c.GetMember(i);held[i]=m;Facts(evidence[i],m.ObserveRelativeByte);Check(m.SourceEntry==evidence[i].GetProperty("entry").GetInt32()&&m.SourcePlayerOffset==evidence[i].GetProperty("playerOffset").GetInt32(),"real caller placement");Check(!ReferenceEquals(m,other.GetMember(i)),"owned member identities");Check(m.NativeSize is null&&!m.NativeAllocationOrEhRecovered,"no ABI/allocation equivalence");
    var writes=m.CopyConstructionWrites();var rows=evidence[i].GetProperty("construction").GetProperty("writes").EnumerateArray().ToArray();Check(writes.Length==rows.Length,"source write count");for(int w=0;w<writes.Length;w++)Check(writes[w]==new Recovered_Player5fa0Write(rows[w].GetProperty("site").GetInt32(),rows[w].GetProperty("offset").GetInt32(),rows[w].GetProperty("width").GetInt32(),rows[w].GetProperty("kind").GetString()!,rows[w].GetProperty("value").GetInt64()),"source write mapping");
    var calls=m.CopyConstructionCalls();var cs=evidence[i].GetProperty("construction").GetProperty("calls").EnumerateArray().ToArray();Check(calls.Length==cs.Length,"call count");for(int k=0;k<calls.Length;k++)Check(calls[k].Target==cs[k].GetProperty("target").GetInt32()&&calls[k].Site==cs[k].GetProperty("site").GetInt32()&&calls[k].ThisOffset==cs[k].GetProperty("thisOffset").GetInt32(),"source calls");
    writes[0]=default;Check(m.CopyConstructionWrites()[0].Site!=0,"defensive history");calls[0]=default;Check(m.CopyConstructionCalls()[0].Site!=0,"defensive calls");var snapshot=m.CopyByteObservations();snapshot[0]=default;Check(m.ObserveRelativeByte(0)!=default,"defensive state copy");for(int off=m.RepresentedExtent;off<m.RepresentedExtent+32;off++)Check(m.ObserveRelativeByte(off)==default,"no inferred sizeof padding");Throws<ArgumentOutOfRangeException>(()=>m.ObserveRelativeByte(-1));
   }
   var life=held[3].LifeInfoAt08;var recipe=held[3].RecipeInfoAt390;var lb=Buffer(life);var rb=Buffer(recipe);
   Check(life.RepresentedPayloadBytes==896&&recipe.RepresentedPayloadBytes==1028,"exact held backing lengths");Check(life.NewExecutedZeroOperations==2&&recipe.NewExecutedZeroOperations==2,"both repeated constructor resets executed");
   Check(life.SourceVtableAddressPoint==0x1c20dd0&&recipe.SourceVtableAddressPoint==0x1c20db0,"proved child vptr identities");
   Check(!ReferenceEquals(lb,Buffer(other.GetMember(3).LifeInfoAt08))&&!ReferenceEquals(rb,Buffer(other.GetMember(3).RecipeInfoAt390)),"independent payload ownership");
   var copy=life.CopyKnownPayload();copy[0]=11;Check(life.CopyKnownPayload()[0]==0,"defensive payload copy");
   Array.Fill(lb,(byte)47);Array.Fill(rb,(byte)62);Check(held[3].ObserveRelativeByte(0x10).RawValue==47&&held[3].ObserveRelativeByte(0x79b).RawValue==62,"actual held payload observation");
   var owner=Field(held[3].GetType(),"ownerIdentity");var identity=new object();owner.SetValue(held[3],identity);held[3].Recovered_ResetPayloadsAt4f27e0();Check(ReferenceEquals(owner.GetValue(held[3]),identity),"data reset preserves owner identity");owner.SetValue(held[3],null);Facts(evidence[3],held[3].ObserveRelativeByte);Check(life.NewExecutedZeroOperations==3&&recipe.NewExecutedZeroOperations==3,"separate actual reset operation");
   for(int off=0x79c;off<0x7a0;off++)Check(held[3].ObserveRelativeByte(off)==default,"exact uninitialized hole survives reset");
   Throws<InvalidOperationException>(held[0].Recovered_ResetPayloadsAt4f27e0);Check(held[1].CopySourceCleanupWrites() is null,"unknown native cleanup not empty successful cleanup");
   var h=held[2].HeadAt00;var t=held[2].TailAt18;Check(ReferenceEquals(held[2].HeadNext,t)&&ReferenceEquals(held[2].TailPrevious,h),"actual owned self links");Check(!ReferenceEquals(h,other.GetMember(2).HeadAt00)&&h.SourceVirtualType=="KNode","independent symbol-proved nodes");
   Throws<InvalidOperationException>(()=>held[0].Dispose());Check(held.All(x=>!x.NewIsDisposed),"borrowed child lifetime guard");
   var list=(Recovered_DualSentinelList)Field(held[2].GetType(),"list").GetValue(held[2])!;var next=Field(typeof(Recovered_KNode),"next");next.SetValue(list.HeadAt00,null);Throws<InvalidOperationException>(c.Dispose);Check(held.All(x=>!x.NewIsDisposed),"list preflight atomic");next.SetValue(list.HeadAt00,list.TailAt18);
   Field(held[0].GetType(),"currentVptr").SetValue(held[0],0);Field(held[2].GetType(),"tailVptr").SetValue(held[2],0);Field(held[2].GetType(),"headVptr").SetValue(held[2],0);Field(held[3].GetType(),"currentVptr").SetValue(held[3],0);Field(life.GetType(),"currentVptr").SetValue(life,0);Field(recipe.GetType(),"currentVptr").SetValue(recipe,0);
   Array.Fill(lb,(byte)47);Array.Fill(rb,(byte)62);var scalar=(byte[])Field(held[1].GetType(),"scalar").GetValue(held[1])!;Array.Fill(scalar,(byte)8);int resets=(int)Field(life.GetType(),"zeroOperations").GetValue(life)!;
   c.Dispose();c.Dispose();Check(c.CopyCleanupOffsets().SequenceEqual(new[]{0x6058,0x6028,0x5fd0,0x5fa0}),"NEW owned release order");
   Check(held[1].CopyReleaseSummary()==new New_Player5fa0ReleaseSummary(New_Player5fa0ReleaseMode.NewDropOnlyNativeDestructorUnproved,0,76)&&held[1].CopySourceCleanupWrites() is null,"5fd0 explicit NEW-only drop");
   Check(held[0].CopyExecutedCleanupVptrs().SequenceEqual(new[]{0x1c20d30,0x1c20df0,0x1c20bd0}),"event-index-base actual vptr transitions");Check((int)Field(held[0].GetType(),"currentVptr").GetValue(held[0])! ==0x1c20bd0,"actual base vptr retained");
   Check(held[2].CopyExecutedCleanupVptrs().SequenceEqual(new[]{0x1c20bd0,0x1c20bd0})&&(int)Field(held[2].GetType(),"tailVptr").GetValue(held[2])! ==0x1c20bd0,"actual tail/head vptr stores");
   Check(held[3].CopyExecutedCleanupVptrs().SequenceEqual(new[]{0x1c20d90,0x1c20db0,0x1c20dd0})&&held[3].CopyReleaseSummary().NewBackingBytesCleared==1924,"root-recipe-life source cleanup order");
   Check((int)Field(life.GetType(),"zeroOperations").GetValue(life)! ==resets,"dispose is not reset");Check(lb.All(x=>x==0)&&rb.All(x=>x==0)&&scalar.All(x=>x==0),"NEW release physically clears retained backing");Check(Field(life.GetType(),"bytes").GetValue(life) is null&&Field(recipe.GetType(),"bytes").GetValue(recipe) is null,"retained views drop their private backing references");Check((int)Field(life.GetType(),"count").GetValue(life)! ==896&&(int)Field(recipe.GetType(),"count").GetValue(recipe)! ==1028,"independent bounded size diagnostics survive drop");
   for(int i=0;i<4;i++){Check(held[i].NewIsDisposed,"member dropped");Throws<ObjectDisposedException>(()=>held[i].CopyByteObservations());if(i!=1)Check(held[i].CopySourceCleanupWrites()!.Length==evidence[i].GetProperty("freshCleanup").GetProperty("writes").GetArrayLength(),"source cleanup writes");}
   Throws<ObjectDisposedException>(()=>life.CopyKnownPayload());Throws<ObjectDisposedException>(()=>{_=h.SourceVirtualType;});Throws<ObjectDisposedException>(held[3].Recovered_ResetPayloadsAt4f27e0);other.Dispose();
  }
  // Perturb exactly between first child defaults and the later repeated reset calls.
  var poisoned=Recovered_Player5fa0Member.New_TestConstruct(3,new New_Player5fa0Faults{PoisonBeforeRepeatedReset=true});Facts(evidence[3],poisoned.ObserveRelativeByte);poisoned.Dispose();
  int[] maximum=[2,18,1,8];for(int round=0;round<8;round++)for(int profile=0;profile<4;profile++)for(int stage=0;stage<=maximum[profile];stage++)
  {
   var f=new New_Player5fa0Faults{Profile=profile,Stage=stage};New_OwnedPlayer5fa0Cohort? published=null;Throws<New_Player5fa0InjectedFailure>(()=>published=New_OwnedPlayer5fa0Cohort.New_TestConstruct(f));Check(published is null,"no partial cohort publication");HashSet<int>? known=null;int? vptr=null;
   if(stage==0)known=[];
   else if(profile==0&&stage==1)vptr=0x1c20df0;
   else if(profile==1){known=[];foreach(var row in evidence[1].GetProperty("construction").GetProperty("writes").EnumerateArray().Take(stage))known.UnionWith(Enumerable.Range(row.GetProperty("offset").GetInt32(),row.GetProperty("width").GetInt32()));}
   else if(profile==3){known=Enumerable.Range(0,8).ToHashSet();if(stage>=2)known.UnionWith(Enumerable.Range(8,8));if(stage>=3)known.UnionWith(Enumerable.Range(16,896));if(stage>=4)known.UnionWith(Enumerable.Range(0x390,8));if(stage>=5)known.UnionWith(Enumerable.Range(0x398,1028));if(stage>=8)known.UnionWith(Enumerable.Range(0x7a0,8));}
   Facts(evidence[profile],i=>f.Facts![i],known,vptr);Check(f.CompletedMembersCleanup.SequenceEqual(evidence.Take(profile).Reverse().Select(x=>x.GetProperty("playerOffset").GetInt32())),"completed predecessors only, reverse order");
   int[] expected=profile==0&&stage>=1?[0x1c20df0,0x1c20bd0]:profile==2&&stage==1?[0x1c20bd0,0x1c20bd0]:profile==3&&stage>=5?[0x1c20db0,0x1c20dd0]:profile==3&&stage>=3?[0x1c20dd0]:[];
   Check(f.CompletedChildCleanup.SequenceEqual(expected),"only complete child constructors get cleanup, reverse order");int cleared=profile==1&&stage>=1?76:profile==3&&stage>=4?1924:profile==3&&stage>=2?896:0;Check(f.NewClearedBytes==cleared,"NEW partial backing clear sizes");foreach(var view in new[]{f.RetainedLifeView,f.RetainedRecipeView})if(view is not null){Check(Field(view.GetType(),"bytes").GetValue(view) is null,"failed construction retained view drops backing");Throws<ObjectDisposedException>(()=>view.CopyKnownPayload());}
  }
  foreach(var m in new[]{Recovered_Player5fa0Member.Recovered_ConstructAt4f3598(),Recovered_Player5fa0Member.Recovered_ConstructAt517060(),Recovered_Player5fa0Member.Recovered_ConstructAt4b9cfa(),Recovered_Player5fa0Member.Recovered_ConstructAt4f283c()}){m.Dispose();m.Dispose();Check(m.NewIsDisposed,"independent factory disposal");}
  using(var warm=New_OwnedPlayer5fa0Cohort.New_ConstructConsecutivePrerequisites()){}
  long start=GC.GetAllocatedBytesForCurrentThread();for(int i=0;i<256;i++){using var item=New_OwnedPlayer5fa0Cohort.New_ConstructConsecutivePrerequisites();}long allocation=(GC.GetAllocatedBytesForCurrentThread()-start)/256;Check(allocation<16384,"compact actual CLR allocation budget");
  Console.WriteLine($"PASS: {n} assertions; four held prerequisites; 33 failure boundaries x8; NEW allocation {allocation} bytes/cohort (warm construction+disposal, not retained/peak/native size)");
 }
}

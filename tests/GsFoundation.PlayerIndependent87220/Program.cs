using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
static class Program
{
 static int n;
 static void Check(bool ok,string what){n++;if(!ok)throw new Exception(what);}
 static void Throws<T>(Action f)where T:Exception{try{f();throw new Exception("missing "+typeof(T).Name);}catch(T){n++;}catch(Exception e){throw new Exception("expected "+typeof(T).Name+", got "+e.GetType().Name,e);}}
 static FieldInfo Field(Type t,string name)=>t.GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)??throw new Exception(name);
 static Recovered_Player87220Byte[] Oracle(JsonElement e,int writes=int.MaxValue)
 {
  var facts=new Recovered_Player87220Byte[e.GetProperty("representedExtent").GetInt32()];foreach(var w in e.GetProperty("construction").GetProperty("writes").EnumerateArray().Take(writes))
  {int off=w.GetProperty("offset").GetInt32(),width=w.GetProperty("width").GetInt32();long value=w.GetProperty("value").GetInt64();string kind=w.GetProperty("kind").GetString()!;for(int i=0;i<width;i++)facts[off+i]=kind switch{"functionIdentity"=>new(Recovered_Player87220ByteKind.SymbolicFunction,null,(int)value,null),"selfReference"=>new(Recovered_Player87220ByteKind.SelfReference,null,null,(int)value),_=>new(Recovered_Player87220ByteKind.Scalar,unchecked((byte)((ulong)value>>(8*Math.Min(i,7)))),null,null)};}
  return facts;
 }
 static void Facts(Recovered_Player87220Byte[] expected,Func<int,Recovered_Player87220Byte> observe){for(int i=0;i<expected.Length;i++)Check(observe(i)==expected[i],"actual known/scalar/symbol/self/unknown state");}
 static void Main()
 {
  using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"construction-contract.json")));var es=doc.RootElement.GetProperty("members").EnumerateArray().ToArray();Check(doc.RootElement.GetProperty("doesNotCrossPrecedingBlocker").GetBoolean(),"static source-order gap retained");
  for(int round=0;round<32;round++)
  {
   var set=New_OwnedIndependentPlayer87220Members.New_ConstructIndependentMembers();var other=New_OwnedIndependentPlayer87220Members.New_ConstructIndependentMembers();var held=Enumerable.Range(0,3).Select(set.GetMember).ToArray();Check(!set.PrecedingPlayerConfigBoundaryClosed,"no config success token");
   for(int p=0;p<3;p++)
   {
    var s=held[p];Facts(Oracle(es[p]),s.ObserveRelativeByte);Check(s.SourceEntry==es[p].GetProperty("entry").GetInt32()&&s.SourcePlayerOffset==es[p].GetProperty("playerOffset").GetInt32(),"actual source binding");Check(s.NativeSize is null&&!s.PrecedingPlayerConfigBoundaryClosed,"native size/gap unclaimed");Check(!ReferenceEquals(s,other.GetMember(p)),"actual owned identities");
    var writes=s.CopyConstructionWrites();var ws=es[p].GetProperty("construction").GetProperty("writes").EnumerateArray().ToArray();Check(writes.Length==ws.Length,"write metadata count");for(int i=0;i<ws.Length;i++)Check(writes[i]==new Recovered_Player87220Write(ws[i].GetProperty("site").GetInt32(),ws[i].GetProperty("offset").GetInt32(),ws[i].GetProperty("width").GetInt32(),ws[i].GetProperty("kind").GetString()!,ws[i].GetProperty("value").GetInt64()),"write mapping");writes[0]=default;Check(s.CopyConstructionWrites()[0].Site!=0,"defensive metadata");
    var calls=s.CopyConstructionCalls();Check(calls.Length==es[p].GetProperty("construction").GetProperty("calls").GetArrayLength(),"call mapping");calls[0]=default;Check(s.CopyConstructionCalls()[0].Site!=0,"defensive calls");
    var copy=s.CopyByteObservations();copy[8]=default;Check(s.ObserveRelativeByte(8)!=default,"defensive current state");Throws<ArgumentOutOfRangeException>(()=>s.ObserveRelativeByte(-1));for(int i=s.RepresentedExtent;i<s.RepresentedExtent+32;i++)Check(s.ObserveRelativeByte(i)==default,"no inferred padding/sizeof");
   }
   for(int i=0;i<3;i++){var id=held[0].FunctionAt(i);Check(!id.NativeCallable&&id.SourceSymbol==doc.RootElement.GetProperty("functionIdentities")[i].GetProperty("relocation").GetProperty("symbol").GetString(),"symbolic identity only");Check(held[0].ObserveRelativeByte(i*16).SourceFunctionAddress==id.SourceAddress,"actual held function identity");}
   var view=held[1].HeaderIdentity;Check(ReferenceEquals(view,held[1].LeftIdentity)&&ReferenceEquals(view,held[1].RightIdentity),"actual self sentinel links");Check(!ReferenceEquals(view,held[2].HeaderIdentity)&&!ReferenceEquals(view,other.GetMember(1).HeaderIdentity),"independent trees");
   var bytes=(byte[])Field(held[0].GetType(),"bytes").GetValue(held[0])!;var funcs=(Recovered_Player87220FunctionIdentity?[])Field(held[0].GetType(),"functions").GetValue(held[0])!;bytes[8]=51;Check(held[0].ObserveRelativeByte(8).RawValue==51,"real scalar state");
   Throws<InvalidOperationException>(held[0].Dispose);var tree=(Recovered_FreshTreeHeader)Field(held[2].GetType(),"tree").GetValue(held[2])!;var root=Field(tree.GetType(),"<RootAt10>k__BackingField");root.SetValue(tree,tree.HeaderAt08);Throws<InvalidOperationException>(set.Dispose);Check(held.All(x=>!x.NewIsDisposed),"preflight prevents partial set destruction");root.SetValue(tree,null);
   Array.Fill(bytes,(byte)89);set.Dispose();set.Dispose();Check(set.CopyCleanupOffsets().SequenceEqual(new[]{0x872b0,0x87260,0x87220}),"reverse independent-set release");
   Check(bytes.All(x=>x==0)&&funcs.All(x=>x is null),"actual scalar and symbolic-reference arrays cleared");Check(Field(held[0].GetType(),"bytes").GetValue(held[0]) is null&&Field(held[0].GetType(),"functions").GetValue(held[0]) is null,"owner drops backing references");
   for(int i=0;i<3;i++){Check(held[i].CopyReleaseSummary()==new New_Player87220ReleaseSummary(true,i==0?0:1,0,i==0?56:0),"exact fresh cleanup plus separate NEW drop");Throws<ObjectDisposedException>(()=>held[i].CopyByteObservations());Check(held[i].CopySourceCleanupWrites().Length==0,"no source cleanup stores");}
   Throws<ObjectDisposedException>(()=>{_=view.SourceOffset;});Throws<ObjectDisposedException>(()=>held[0].FunctionAt(0));other.Dispose();
  }
  var poisoned=Recovered_Player87220Member.New_TestConstruct(0,new New_Player87220Faults{PoisonDefaults=true,PoisonRepeatedZeros=true});Facts(Oracle(es[0]),poisoned.ObserveRelativeByte);poisoned.Dispose();
  int[][] stages=[new[]{0,1,2,3,4,5,6,7,8,10,11},new[]{0,1,3},new[]{0,1,2,3}];for(int round=0;round<16;round++)for(int p=0;p<3;p++)foreach(int stage in stages[p])
  {
   var f=new New_Player87220Faults{Profile=p,Stage=stage,PoisonDefaults=true,PoisonRepeatedZeros=true};New_OwnedIndependentPlayer87220Members? published=null;Throws<New_Player87220InjectedFailure>(()=>published=New_OwnedIndependentPlayer87220Members.New_TestConstruct(f));Check(published is null,"failure does not publish independent set");int count=p==0?(stage<=8?stage:0):stage==0?0:p==2&&stage==2?10:9;Facts(Oracle(es[p],count),i=>f.Facts![i]);
   Check(f.CompletedMembersCleanup.SequenceEqual(es.Take(p).Reverse().Select(x=>x.GetProperty("playerOffset").GetInt32())),"completed predecessor release only");Check(f.SourceChildReads==(p>0&&stage>0?1:0),"only returned fresh header gets cleanup");Check(f.NewClearedBytes==(p==0&&stage!=0?56:0),"partial backing clear size");Check(f.Member!.NewIsDisposed,"failed current representation dropped");
   if(f.Backing is not null)Check(f.Backing.All(x=>x==0)&&Field(f.Member.GetType(),"bytes").GetValue(f.Member) is null,"partial actual array clear/drop");if(f.FunctionReferences is not null)Check(f.FunctionReferences.All(x=>x is null)&&Field(f.Member.GetType(),"functions").GetValue(f.Member) is null,"partial function references clear/drop");if(f.Sentinel is not null)Throws<ObjectDisposedException>(()=>{_=f.Sentinel.SourceOffset;});
  }
  foreach(var s in new[]{Recovered_Player87220Member.Recovered_ConstructAt4e8970(),Recovered_Player87220Member.Recovered_ConstructAt4f4248(),Recovered_Player87220Member.Recovered_ConstructAt4f2db6()}){s.Dispose();s.Dispose();Check(s.NewIsDisposed,"standalone factories");}
  using(var warm=New_OwnedIndependentPlayer87220Members.New_ConstructIndependentMembers()){}
  long start=GC.GetAllocatedBytesForCurrentThread();for(int i=0;i<256;i++){using var x=New_OwnedIndependentPlayer87220Members.New_ConstructIndependentMembers();}long allocation=(GC.GetAllocatedBytesForCurrentThread()-start)/256;Check(allocation<4096,"compact held state budget");
  Console.WriteLine($"PASS: {n} assertions; 18 failure boundaries x16; independent later prerequisites only; warm CLR construction+disposal bytes/set={allocation}");
 }
}

using System.Text.Json;
using Jianxia2.Server.GS.LuaFreshTable;
using Jianxia2.Server.GS.LuaContextSelection;
using Jianxia2.Server.GS.LuaContextArrayOwned;
using Tags = Jianxia2.Server.GS.LuaFreshTable.Recovered_TagTableOwner;
using Owner = Jianxia2.Server.GS.LuaFreshTable.Recovered_TableOwner;
internal static class Program
{
 static int checks,scenarios;static readonly List<object> vectors=new();static readonly List<object> growVectors=new();
 static void Check(bool v,string m){checks++;if(!v)throw new Exception(m);}
 static void Throws<T>(Action a)where T:Exception{checks++;try{a();}catch(T){return;}throw new Exception("Expected "+typeof(T).Name);}
 static void Case(Action a){a();scenarios++;}
 static Tags Init(Owner o,New_TagLimits? l=null){var t=Tags.NewFromObservedNullTable(o,-1,l);Check(t.Recovered_InitializeAtF8fe40().Outcome==New_TagOutcome.NormalInitializationCompleted,"init");return t;}
 static void Row(Recovered_TagRows b,int row,byte? value){for(int i=0;i<128;i++)Check(b.ObserveByte(row,i).Value==value,"row byte evidence");}
 static int Append(Tags t){var r=t.Recovered_AppendAtF8fef3();Check(r.Outcome==New_TagOutcome.NormalAppendReturnedTag&&r.OriginalTagReturn.HasValue&&!r.NativeExecutionOccurred,"append return");return r.OriginalTagReturn!.Value;}
 static void Main(string[]args)
 {
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(240);using var t=Tags.NewFromObservedNullTable(o,-1);Check(t.LastAt90.Value==-1&&t.ObservedTableAt88==null&&o.LastSourceAccountedAtB0==240,"explicit observations only");
   var r=t.Recovered_InitializeAtF8fe40();var rows=t.ObservedTableAt88!;Check(r.Outcome==New_TagOutcome.NormalInitializationCompleted&&r.OriginalTagReturn==null&&r.NewReallocated,"finite void initializer");
   Check(rows.Capacity==8&&rows.NewOwnedBackingBytes==2048&&o.LastSourceAccountedAtB0==1008&&t.LastAt90==new New_TagIndexObservation(5,0xf8feb5),"six logical / eight allocated");
   for(int i=0;i<6;i++)Row(rows,i,0);Row(rows,6,null);Row(rows,7,null);Check(o.RootAt50==null&&o.NewHeldTables==0,"no table/VM fabricated");
   Check(t.Recovered_InitializeAtF8fe40().Outcome==New_TagOutcome.InitializationRequiresObservedNullPointer,"repeat init rejected");
  });
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(0);using var t=Init(o);var first=t.ObservedTableAt88!;
   Check(Append(t)==6&&ReferenceEquals(first,t.ObservedTableAt88),"last5 retains array");Check(Append(t)==7&&ReferenceEquals(first,t.ObservedTableAt88),"last6 retains array");Check(Append(t)==8&&!ReferenceEquals(first,t.ObservedTableAt88)&&first.NewStorageReleased,"last7 crosses strict bound");
   var second=t.ObservedTableAt88!;Check(second.Capacity==16&&o.LastSourceAccountedAtB0==1152,"tag counter is logical charge");for(int i=0;i<9;i++)Row(second,i,0);for(int i=9;i<16;i++)Row(second,i,null);Throws<ObjectDisposedException>(()=>first.ObserveByte(0,0));
  });
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(ulong.MaxValue-10);using var t=Init(o);Check(o.LastSourceAccountedAtB0==757,"init wraps uint64");Append(t);Check(o.LastSourceAccountedAtB0==885,"append wraps same word");});
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(37);byte[] bytes=Enumerable.Range(0,1024).Select(i=>unchecked((byte)(i*37+1))).ToArray();byte[] known=Enumerable.Range(0,1024).Select(i=>(byte)(i%3==0?0:1)).ToArray();
   using var t=Tags.NewFromObservedRows(o,7,bytes,known);var old=t.ObservedTableAt88!;bytes[1]=0;known[0]=1;Append(t);var grown=t.ObservedTableAt88!;
   Check(old.NewStorageReleased&&grown.Capacity==16,"real moving realloc");for(int i=0;i<1024;i++)Check(grown.ObserveByte(i/128,i%128).Value==(i%3==0?null:(byte?)unchecked((byte)(i*37+1))),"full allocation byte/evidence preservation");Row(grown,8,0);Row(grown,9,null);
  });
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(9);var raw=Enumerable.Repeat((byte)0x93,1024).ToArray();var known=Enumerable.Repeat((byte)1,1024).ToArray();using var t=Tags.NewFromObservedRows(o,5,raw,known);var rows=t.ObservedTableAt88!;Append(t);Check(ReferenceEquals(rows,t.ObservedTableAt88),"keep actual pointer");Row(rows,6,0);Row(rows,5,0x93);Row(rows,7,0x93);});
  Case(()=>{ // signed last is sign-extended to unsigned64 before source limit branch
   foreach(int last in new[]{int.MinValue,-1,0x7ffffffc,int.MaxValue}){using var o=Owner.NewFromObservedEmptyRoot(5);using var t=Tags.NewFromObservedNullTable(o,last);var r=t.Recovered_AppendAtF8fef3();Check(r.Outcome==New_TagOutcome.OriginalErrorCallUnimplemented&&r.OriginalTagReturn==null&&!r.CounterWritten&&o.LastSourceAccountedAtB0==5&&t.LastAt90.Value==last,"error boundary precedes any write");}
   using var o2=Owner.NewFromObservedEmptyRoot(7);using var t2=Tags.NewFromObservedNullTable(o2,null);Check(t2.Recovered_AppendAtF8fef3().Outcome==New_TagOutcome.UnobservedLastIndex&&t2.LastAt90.Value==null,"unknown != zero");Check(t2.Recovered_InitializeAtF8fe40().Outcome==New_TagOutcome.NormalInitializationCompleted,"initializer does not read old last");
  });
  Case(()=>{foreach(var limit in new[]{new New_TagLimits{MaximumBackingBytes=2047},new New_TagLimits{MaximumRows=8},new New_TagLimits{MaximumBackingBytes=4096,MaximumReallocationPeakBytes=4096}})
   {using var o=Owner.NewFromObservedEmptyRoot(13);using var t=Tags.NewFromObservedNullTable(o,-1,limit);var init=t.Recovered_InitializeAtF8fe40();if(limit.MaximumBackingBytes==2047){Check(init.Outcome==New_TagOutcome.BackingBudgetRejected&&o.LastSourceAccountedAtB0==13&&t.ObservedTableAt88==null,"init allocation budget before charge");continue;}
    Append(t);Append(t);var old=t.ObservedTableAt88!;ulong b=o.LastSourceAccountedAtB0;var r=t.Recovered_AppendAtF8fef3();Check(r.Outcome==(limit.MaximumRows==8?New_TagOutcome.RowBudgetRejected:New_TagOutcome.ReallocationPeakRejected),"growth bound");Check(ReferenceEquals(old,t.ObservedTableAt88)&&!old.NewStorageReleased&&t.LastAt90.Value==7&&o.LastSourceAccountedAtB0==b,"failure preserves pointer/index/counter");}
  });
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(0);using var t=Tags.NewFromObservedRows(o,5,new byte[128],new byte[128]);Check(t.Recovered_AppendAtF8fef3().Outcome==New_TagOutcome.ExistingRowsTooShort&&o.LastSourceAccountedAtB0==0,"unsafe retained array rejected");});
  Case(()=>{ // actual same context array / selection / table root / accounting composition, no KLua object claim
   using var o=Owner.NewFromObservedEmptyRoot(240);var initial=o.NewBeginFreshAtF8f6e8(16).Operation!;initial.NewAdvance(o);var first=initial.ManagedNormalReturn!;
   var w=Recovered_ContextSelectionFragment.NewFromObservedWords(1,0);var slots=Enumerable.Range(0,2).Select(i=>new New_ContextSlotObservation(new byte[16],Enumerable.Repeat((byte)1,16).ToArray(),true,i==0?first:null)).ToArray();
   using var a=Recovered_ContextArrayOwner.NewFromObservedArray(w,o,2,slots);using var t=Init(o);var old=New_ObservedContextWord.NewFromObservation(0);var newIndex=New_ObservedContextWord.NewFromObservation(0);ulong before=o.LastSourceAccountedAtB0;
   var op=a.NewBeginAtF86a67(newIndex,old).Operation!;Check(t.Recovered_AppendAtF8fef3().Outcome==New_TagOutcome.SharedOwnerUnavailable,"tag cannot charge while fresh rollback owns counter");op.NewAdvance(a);Check(ReferenceEquals(a.Tables,t.Tables)&&o.LastSourceAccountedAtB0==before+1320,"shared actual accounting");
   int tag=Append(t);Check(tag==6&&o.LastSourceAccountedAtB0==before+1448&&newIndex.Observe().Value==1,"context then tag source order");
   var restore=Recovered_ContextSelection.Recovered_SelectAtF86ce1(w,old.Observe().Value!.Value);Check(restore.OriginalReturn==0&&w.SelectionAtD8.Observe().Value==0,"same actual selection restored separately");Check(ReferenceEquals(a.ArrayAtE0.ObserveTableAt00(1).Table,o.RootAt50)&&ReferenceEquals(o.RootAt50!.NextAt18,first),"tag leaves actual table chain/array unchanged");
  });
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(0);var prior=o.NewBeginFreshAtF8f6e8(16).Operation!;prior.NewAdvance(o);var body=prior.ManagedNormalReturn!;var t=Init(o);var rows=t.ObservedTableAt88!;ulong b=o.LastSourceAccountedAtB0;
   Throws<InvalidOperationException>(()=>Tags.NewFromObservedNullTable(o,-1));t.Dispose();t.Dispose();Check(rows.NewStorageReleased&&t.NewOwnedBackingBytes==0&&!body.NewStorageReleased&&ReferenceEquals(o.RootAt50,body)&&o.LastSourceAccountedAtB0==b,"own disposal leaves borrowed chain/counter");Throws<ObjectDisposedException>(()=>t.Recovered_AppendAtF8fef3());using var again=Tags.NewFromObservedNullTable(o,-1);Check(again.LastAt90.Value==-1,"exclusive claim released only for explicit observation import");});
  Case(()=>{var o=Owner.NewFromObservedEmptyRoot(0);var t=Init(o);var rows=t.ObservedTableAt88!;o.Dispose();Check(t.Recovered_AppendAtF8fef3().Outcome==New_TagOutcome.SharedOwnerUnavailable&&!rows.NewStorageReleased,"disposed borrowed owner rejected");t.Dispose();Check(rows.NewStorageReleased&&t.NewDisposed,"no cross-owner pending resource; own cleanup succeeds");});
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(0);Throws<ArgumentException>(()=>Tags.NewFromObservedRows(o,0,new byte[127],new byte[127]));Throws<ArgumentException>(()=>Tags.NewFromObservedRows(o,0,new byte[128],Enumerable.Repeat((byte)2,128).ToArray()));
   using var t=Init(o);Throws<ArgumentOutOfRangeException>(()=>t.ObservedTableAt88!.ObserveByte(0,128));Throws<ArgumentOutOfRangeException>(()=>t.ObservedTableAt88!.ObserveByte(-1,0));
   Check(typeof(Owner).GetMethods().All(x=>!x.Name.Contains("Charge",StringComparison.Ordinal)),"no public arbitrary or finite charge setter");
  });
  Case(()=>{ // bounded helper oracle corpus including full64 arithmetic, overflow and error domains
   ulong[] n={0,1,2,3,4,5,6,7,8,15,16,31,32,0x7ffffffb,0x7ffffffc,0x7ffffffd,0x7fffffff,0x80000000,1UL<<63,ulong.MaxValue};
   foreach(ulong old in n)foreach(ulong inc in new ulong[]{0,1,2,6,ulong.MaxValue})foreach(ulong size in new ulong[]{0,1,128,ulong.MaxValue})foreach(ulong limit in new ulong[]{0,0x7ffffffd,ulong.MaxValue})
   {var r=Recovered_GrowVectorAtF8af60.Analyze(old,inc,size,limit);growVectors.Add(new{old,inc,size,limit,decision=r.Decision.ToString(),r.NewCount,r.RoundedCount,r.RequestedBytes});Check(r.NewCount==unchecked(old+inc),"full width sum");}
   for(ulong old=0;old<65536;old++){var r=Recovered_GrowVectorAtF8af60.Analyze(old,1,128,0x7ffffffd);bool grows=old==0||((old+1)>=4&&((old+1)&old)==0);Check((r.Decision==Recovered_GrowVectorDecision.AllocateRounded)==grows,"increment power-crossing independent oracle");if(grows){ulong expected=4;while(expected<=old+1)expected*=2;Check(r.RoundedCount==expected&&r.RequestedBytes==expected*128,"strict rounded allocation");}}
  });
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(99);using var t=Init(o);int reallocations=0;for(int i=6;i<520;i++){var prior=t.ObservedTableAt88!;ulong b=o.LastSourceAccountedAtB0;int tag=Append(t);var now=t.ObservedTableAt88!;Check(tag==i&&o.LastSourceAccountedAtB0==b+128,"sequential tag index/charge");Row(now,i,0);if(!ReferenceEquals(prior,now)){reallocations++;Check(prior.NewStorageReleased,"real prior release");}if(i<20||i%31==0)vectors.Add(new{oldLast=i-1,tag,capacity=now.Capacity,reallocated=!ReferenceEquals(prior,now),counterDelta=o.LastSourceAccountedAtB0-b,clearedBytes=128});}Check(reallocations==7,"only boundary allocations through512");});
  string output=args.Length==0?"runtime/gs-foundation/lua-tag-table/acceptance":args[0];Directory.CreateDirectory(output);var options=new JsonSerializerOptions{WriteIndented=true};
  File.WriteAllText(Path.Combine(output,"results.json"),JsonSerializer.Serialize(new{scenarios,checks,tagVectors=vectors.Count,growVectors=growVectors.Count,vmReady=false,nativeExecution=false},options)+"\n");
  File.WriteAllText(Path.Combine(output,"tag-vectors.json"),JsonSerializer.Serialize(vectors,options)+"\n");File.WriteAllText(Path.Combine(output,"grow-vectors.json"),JsonSerializer.Serialize(growVectors,options)+"\n");Console.WriteLine($"PASS: {scenarios} scenarios / {checks} checks");
 }
}

using System.Text.Json;
using Jianxia2.Server.GS.LuaContextArrayOwned;
using Jianxia2.Server.GS.LuaContextSelection;
using Jianxia2.Server.GS.LuaFreshTable;
using Owner = Jianxia2.Server.GS.LuaContextArrayOwned.Recovered_ContextArrayOwner;
using Words = Jianxia2.Server.GS.LuaContextSelection.Recovered_ContextSelectionFragment;
using Word = Jianxia2.Server.GS.LuaContextSelection.New_ObservedContextWord;

internal static class Program
{
 static int checks, scenarios;
 static readonly List<object> vectors = new();
 static readonly List<object> failures = new();
 static void Check(bool v, string m) { checks++; if (!v) throw new Exception(m); }
 static void Throws<T>(Action a) where T:Exception { checks++; try { a(); } catch(T) { return; } throw new Exception("Expected " + typeof(T).Name); }
 static void Case(Action a) { a(); scenarios++; }
 static New_ContextSlotObservation Slot(Recovered_TableAtF8f6e8? table=null, bool known=true, byte value=0, bool payloadKnown=true)
  => new(Enumerable.Repeat(value,16).ToArray(),Enumerable.Repeat((byte)(payloadKnown?1:0),16).ToArray(),known,table);
 static Recovered_TableAtF8f6e8 Table(Recovered_TableOwner o) { var r=o.NewBeginFreshAtF8f6e8(16); Check(r.Operation!=null,"table begin"); r.Operation!.NewAdvance(o); return r.Operation.ManagedNormalReturn!; }
 static Owner Import(Words w, Recovered_TableOwner t, int capacity, New_ContextArrayLimits? limits=null)
  => Owner.NewFromObservedArray(w,t,capacity,Enumerable.Range(0,capacity).Select(_=>Slot()).ToArray(),limits);
 static New_ContextArrayOperation Begin(Owner o,Word? n=null,Word? old=null) {var r=o.NewBeginAtF86a67(n,old);Check(r.Admission==New_ContextArrayAdmission.Started && r.Operation!=null,"started");return r.Operation!;}
 static void Complete(Owner o,New_ContextArrayOperation p) { Check(p.NewAdvance(o)==New_ContextArrayPhase.ManagedNormalCompletion,"complete");Check(p.OriginalReturn==0&&!p.NativeExecutionOccurred,"modeled zero"); }
 static void Payload(Recovered_ContextArrayBuffer a,int i,byte? expected)
 {for(int j=8;j<24;j++)Check(a.ObserveByte(i,j).Value==expected,"payload byte");}
 static void Main(string[] args)
 {
  Case(()=>{ // actual same dependencies, no-grow, complete source store order
   using var t=Recovered_TableOwner.NewFromObservedEmptyRoot(240);var first=Table(t);var w=Words.NewFromObservedWords(1,0);
   using var o=Owner.NewFromObservedArray(w,t,3,new[]{Slot(first),Slot(null,false,231,false),Slot(null,false,53,false)});
   Check(ReferenceEquals(o.Selection,w)&&ReferenceEquals(o.Tables,t),"same receiver fragments");var a=o.ArrayAtE0;ulong b=t.LastSourceAccountedAtB0;
   var n=Word.NewFromObservation(99);var old=Word.NewFromObservation(99);var p=Begin(o,n,old);
   Check(ReferenceEquals(a,o.ArrayAtE0)&&!a.NewStorageReleased,"no growth");Check(w.CountAtD4.Observe().Value==2&&w.SelectionAtD8.Observe().Value==1,"publication");
   Check(old.Observe().Value==0&&n.Observe().Value==99,"old then new");Check(t.LastSourceAccountedAtB0==b+40,"header accounting only");
   Check(!a.ObserveTableAt00(1).IsKnown,"slot not published before table return");Complete(o,p);
   Check(ReferenceEquals(a.ObserveTableAt00(1).Table,p.PublishedTable)&&ReferenceEquals(t.RootAt50,p.PublishedTable),"same table");
   Check(ReferenceEquals(p.PublishedTable!.NextAt18,first)&&t.LastSourceAccountedAtB0==b+1320,"chain/accounting");Payload(a,1,0);Payload(a,2,null);
   Check(n.Observe().Value==1,"new index");Check(p.Trace.Select(x=>x.Address).SequenceEqual(new uint[]{0xf86bb9,0xf86bc9,0xf86bd6,0xf86c11,0xf86c16,0xf86c42,0xf86c72,0xf86ca2,0xf86cbf,0xf86cc1}),"store order");
   for(int j=0;j<8;j++)Check(a.ObserveByte(1,j)==new New_ContextByteObservation(null,New_ContextByteKind.ManagedTable),"no pointer bits fabricated");
  });
  Case(()=>{ // growth copies identities and all evidence; tail has no implicit CLR knowledge
   using var t=Recovered_TableOwner.NewFromObservedEmptyRoot(ulong.MaxValue-5);var first=Table(t);var w=Words.NewFromObservedWords(2,1);
   byte[] data=Enumerable.Range(0,16).Select(i=>(byte)(i+7)).ToArray();byte[] known=Enumerable.Range(0,16).Select(i=>(byte)(i%2)).ToArray();
   using var o=Owner.NewFromObservedArray(w,t,2,new[]{Slot(first),new New_ContextSlotObservation(data,known,false,null)});data[1]=222;known[0]=1;
   var old=o.ArrayAtE0;ulong b=t.LastSourceAccountedAtB0;var p=Begin(o);var a=o.ArrayAtE0;
   Check(old.NewStorageReleased&&!ReferenceEquals(a,old)&&a.Capacity==4,"grow actual release");Throws<ObjectDisposedException>(()=>old.ObserveByte(0,0));
   Check(ReferenceEquals(a.ObserveTableAt00(0).Table,first),"copied real ref");for(int j=0;j<16;j++)Check(a.ObserveByte(1,j+8).Value==(j%2==0?null:(byte?)(j+7)),"defensive evidence copy");
   for(int i=2;i<4;i++)for(int j=0;j<24;j++)Check(a.ObserveByte(i,j).Kind==New_ContextByteKind.Unknown,"grow tail unknown");
   Check(t.LastSourceAccountedAtB0==unchecked(b+40),"array allocation no b0 charge");Complete(o,p);Payload(a,2,0);Payload(a,3,null);
   Check(p.Trace.Take(4).Select(x=>x.Address).SequenceEqual(new uint[]{0xf86b40,0xf86b83,0xf86b90,0xf86b9e}),"copy free publish");
  });
  Case(()=>{ // concrete initialization observations for all 5120 entries
   using var t=Recovered_TableOwner.NewFromObservedEmptyRoot(240);var first=Table(t);var w=Words.NewFromObservedWords(1,0);
   var slots=Enumerable.Range(0,5120).Select(i=>Slot(i==0?first:null)).ToArray();using var o=Owner.NewFromObservedArray(w,t,5120,slots);
   for(int i=0;i<5120;i++){Check(o.ArrayAtE0.ObserveTableAt00(i).IsKnown,"init ref known");Payload(o.ArrayAtE0,i,0);}
   var a=o.ArrayAtE0;Complete(o,Begin(o));Check(ReferenceEquals(a,o.ArrayAtE0),"original initial spare capacity");
  });
  Case(()=>{ // unknown current is unnecessary when old output is null
   using var t=Recovered_TableOwner.NewFromObservedEmptyRoot(0);var w=Words.NewFromObservedWords(0,null);using var o=Import(w,t,0);
   var p=Begin(o);Check(o.CapacityAtDc==1&&w.SelectionAtD8.Observe().Value==0,"zero grow and current overwrite");Complete(o,p);
  });
  Case(()=>{ // one external old/new output cell: old write history differs from final value
   using var t=Recovered_TableOwner.NewFromObservedEmptyRoot(0);var w=Words.NewFromObservedWords(0,9);using var o=Import(w,t,1);var both=Word.NewFromObservation(null);
   var p=Begin(o,both,both);Check(both.Observe().Value==9,"old output first");Complete(o,p);
   Check(p.WordPublication!.Value.OldOutputStoreValue==9&&p.FinalOutput!.Value.NewOutputStoreValue==0&&both.Observe().Value==0,"shared external output order");
  });
  Case(()=>{ // bounded preflight no writes/resources
   using var t=Recovered_TableOwner.NewFromObservedEmptyRoot(0);var w=Words.NewFromObservedWords(1,0);using var o=Import(w,t,1,new(){MaximumCapacity=1});var a=o.ArrayAtE0;
   Check(o.NewBeginAtF86a67().Admission==New_ContextArrayAdmission.CapacityBudgetRejected,"cap reject");Check(ReferenceEquals(a,o.ArrayAtE0)&&!a.NewStorageReleased&&t.NewHeldTables==0&&w.CountAtD4.Observe().Value==1,"no preflight effects");
   Check(o.NewBeginAtF86a67(w.CountAtD4).Admission==New_ContextArrayAdmission.AliasedReceiverOutput,"count output excluded");
   Check(o.NewBeginAtF86a67(null,w.SelectionAtD8).Admission==New_ContextArrayAdmission.AliasedReceiverOutput,"current output excluded");
  });
  Case(()=>{
   foreach(int? count in new int?[]{null,-1,2}){using var t=Recovered_TableOwner.NewFromObservedEmptyRoot(0);var w=Words.NewFromObservedWords(count,0);using var o=Import(w,t,1);Check(o.NewBeginAtF86a67().Admission==(count is null?New_ContextArrayAdmission.UnobservedCount:New_ContextArrayAdmission.CountOutsideManagedArray),"invalid observed count");Check(t.NewHeldTables==0,"no table on count rejection");}
   foreach(bool peak in new[]{false,true}){using var t=Recovered_TableOwner.NewFromObservedEmptyRoot(0);var w=Words.NewFromObservedWords(1,0);long unit=Recovered_ContextArrayBuffer.BackingFor(1);using var o=Import(w,t,1, new(){MaximumBackingBytes=peak?2*unit:unit,MaximumGrowthPeakBytes=peak?2*unit:4*unit});Check(o.NewBeginAtF86a67().Admission==(peak?New_ContextArrayAdmission.GrowthPeakBudgetRejected:New_ContextArrayAdmission.BackingBudgetRejected),"individual/peak budgets");}
  });
  Case(()=>{ // growth precedes unknown old current; cannot rewind source prefix
   using var t=Recovered_TableOwner.NewFromObservedEmptyRoot(0);var w=Words.NewFromObservedWords(1,null);using var o=Import(w,t,1);var old=o.ArrayAtE0;var outWord=Word.NewFromObservation(7);
   var p=Begin(o,null,outWord);Check(p.Phase==New_ContextArrayPhase.WordObservationUnavailable&&p.OriginalReturn==null,"word unavailable");Check(old.NewStorageReleased&&o.CapacityAtDc==2&&outWord.Observe().Value==7&&w.CountAtD4.Observe().Value==1,"growth prefix retained");
   failures.Add(new { boundary="old-current", count=w.CountAtD4.Observe().Value,current=w.SelectionAtD8.Observe().Value,capacity=o.CapacityAtDc,oldReleased=old.NewStorageReleased,slotKnown=o.ArrayAtE0.ObserveTableAt00(1).IsKnown,b0Delta=t.LastSourceAccountedAtB0,headerBytes=0L,originalReturn=p.OriginalReturn });
   Throws<InvalidOperationException>(()=>p.NewAdvance(o));p.NewCancel(o);Check(o.NewHasTerminalIncompletePrefix&&o.NewBeginAtF86a67().Admission==New_ContextArrayAdmission.TerminalPrefixCannotRetry,"terminal no retry");
  });
  Case(()=>{ // node budget fails AFTER growth + word stores + real header publication
   using var t=Recovered_TableOwner.NewFromObservedEmptyRoot(240,new(){MaximumOwnedBackingBytes=3000});var first=Table(t);ulong b=t.LastSourceAccountedAtB0;
   var w=Words.NewFromObservedWords(1,0);using var o=Owner.NewFromObservedArray(w,t,1,new[]{Slot(first)});var old=o.ArrayAtE0;var p=Begin(o);var header=p.PublishedTable!;
   Check(p.NewAdvance(o)==New_ContextArrayPhase.TableNodeUnavailable&&p.OriginalReturn==null,"node boundary");Check(header.NewOwnedBackingBytes==80&&t.LastSourceAccountedAtB0==b+40,"real header prefix");
   Check(old.NewStorageReleased&&w.CountAtD4.Observe().Value==2&&w.SelectionAtD8.Observe().Value==1&&!o.ArrayAtE0.ObserveTableAt00(1).IsKnown,"later field stores absent");
   failures.Add(new { boundary="nodes", count=w.CountAtD4.Observe().Value,current=w.SelectionAtD8.Observe().Value,capacity=o.CapacityAtDc,oldReleased=old.NewStorageReleased,slotKnown=o.ArrayAtE0.ObserveTableAt00(1).IsKnown,b0Delta=t.LastSourceAccountedAtB0-b,headerBytes=header.NewOwnedBackingBytes,originalReturn=p.OriginalReturn });
   Throws<InvalidOperationException>(()=>p.NewAdvance(o));p.NewCancel(o);Check(header.NewStorageReleased&&ReferenceEquals(t.RootAt50,first)&&t.LastSourceAccountedAtB0==b&&!first.NewStorageReleased,"only fresh header rollback");
   Check(w.CountAtD4.Observe().Value==2&&o.CapacityAtDc==2&&o.NewOwnedArrayBackingBytes>0,"count/array prefix remains");Throws<InvalidOperationException>(()=>p.NewCancel(o));
  });
  Case(()=>{ // table admission fail before header still preserves earlier words/array
   using var t=Recovered_TableOwner.NewFromObservedEmptyRoot(0,new(){MaximumHeldTables=1});var first=Table(t);var w=Words.NewFromObservedWords(1,0);using var o=Owner.NewFromObservedArray(w,t,1,new[]{Slot(first)});
   var p=Begin(o);Check(p.Phase==New_ContextArrayPhase.TableAdmissionUnavailable&&p.TableAdmission==New_FreshTableAdmission.HeldTableBudgetRejected,"table admission");Check(w.CountAtD4.Observe().Value==2&&ReferenceEquals(t.RootAt50,first),"prefix/old chain");p.NewCancel(o);
  });
  Case(()=>{ // ownership, stale operations, and disposal leaves borrowed completed tables alive
   using var t=Recovered_TableOwner.NewFromObservedEmptyRoot(0);var w=Words.NewFromObservedWords(0,0);var o=Import(w,t,1);var p=Begin(o);
   Check(o.NewBeginAtF86a67().Admission==New_ContextArrayAdmission.AnotherOperationPending,"pending gate");
   Throws<InvalidOperationException>(()=>Import(w,t,1));
   using var t2=Recovered_TableOwner.NewFromObservedEmptyRoot(0);using var other=Import(Words.NewFromObservedWords(0,0),t2,1);
   Throws<InvalidOperationException>(()=>p.NewCancel(other));Throws<InvalidOperationException>(()=>p.NewAdvance(other));Complete(o,p);
   var a=o.ArrayAtE0;var body=p.PublishedTable!;Throws<InvalidOperationException>(()=>p.NewAdvance(o));o.Dispose();o.Dispose();
   Check(a.NewStorageReleased&&o.NewOwnedArrayBackingBytes==0&&!body.NewStorageReleased&&ReferenceEquals(t.RootAt50,body),"borrowed tables survive own disposal");
   Throws<ObjectDisposedException>(()=>o.NewBeginAtF86a67());using var reimport=Import(w,t,2);Check(ReferenceEquals(w,reimport.Selection),"claim released for explicit new import");
  });
  Case(()=>{ // incomplete dispose actually cancels header only
   using var t=Recovered_TableOwner.NewFromObservedEmptyRoot(0);var first=Table(t);var w=Words.NewFromObservedWords(1,0);var o=Owner.NewFromObservedArray(w,t,1,new[]{Slot(first)});var p=Begin(o);var pending=p.PublishedTable!;var a=o.ArrayAtE0;
   o.Dispose();Check(p.Phase==New_ContextArrayPhase.CancelledByNewDisposal&&a.NewStorageReleased&&pending.NewStorageReleased&&!first.NewStorageReleased&&ReferenceEquals(t.RootAt50,first),"dispose actual layers");Check(w.CountAtD4.Observe().Value==2,"dispose does not rewind words");
  });
  Case(()=>{ // detectable shared-word drift stops before node allocation/slot writes
   using var t=Recovered_TableOwner.NewFromObservedEmptyRoot(0);var w=Words.NewFromObservedWords(0,0);using var o=Import(w,t,1);var p=Begin(o);
   Recovered_ContextSelection.Recovered_SelectAtF86ce1(w,0); // even same value has a different source write observation
   Check(p.NewAdvance(o)==New_ContextArrayPhase.DependencyChanged&&p.PublishedTable!.NodesAt00==null&&p.OriginalReturn==null,"drift stop");p.NewCancel(o);
  });
  Case(()=>{ // reject foreign refs, evidence malformation, duplicates, incomplete roots
   using var t=Recovered_TableOwner.NewFromObservedEmptyRoot(0);using var foreign=Recovered_TableOwner.NewFromObservedEmptyRoot(0);var ft=Table(foreign);
   Throws<ArgumentException>(()=>Owner.NewFromObservedArray(Words.NewFromObservedWords(0,0),t,1,new[]{Slot(ft)}));
   Throws<ArgumentException>(()=>Owner.NewFromObservedArray(Words.NewFromObservedWords(0,0),t,1,new[]{new New_ContextSlotObservation(new byte[15],new byte[16],false,null)}));
   Throws<ArgumentException>(()=>Owner.NewFromObservedArray(Words.NewFromObservedWords(0,0),t,1,new[]{new New_ContextSlotObservation(new byte[16],Enumerable.Repeat((byte)2,16).ToArray(),false,null)}));
   var pending=t.NewBeginFreshAtF8f6e8(16).Operation!;Throws<InvalidOperationException>(()=>Import(Words.NewFromObservedWords(0,0),t,0));pending.NewCancel(t);
  });
  Case(()=>{ // rejection and release failure when the borrowed dependency contract is violated
   var t=Recovered_TableOwner.NewFromObservedEmptyRoot(0);var w=Words.NewFromObservedWords(0,0);var o=Import(w,t,1);var p=Begin(o);var a=o.ArrayAtE0;
   t.Dispose();Check(p.NewAdvance(o)==New_ContextArrayPhase.DependencyChanged,"disposed shared dependency detected");
   Throws<ObjectDisposedException>(()=>p.NewCancel(o));Check(!a.NewStorageReleased&&o.NewOwnedArrayBackingBytes>0&&p.Phase==New_ContextArrayPhase.DependencyChanged,"failed cancellation retains array/session");
   Throws<ObjectDisposedException>(()=>o.Dispose());Check(!o.NewDisposed,"no false disposal success");
   using var t2=Recovered_TableOwner.NewFromObservedEmptyRoot(0);var w2=Words.NewFromObservedWords(0,0);using var o2=Import(w2,t2,1);
   var external=t2.NewBeginFreshAtF8f6e8(16).Operation!;Check(o2.NewBeginAtF86a67().Admission==New_ContextArrayAdmission.BorrowedTableOwnerUnavailable&&w2.CountAtD4.Observe().Value==0,"externally pending dependency rejected before writes");external.NewCancel(t2);
  });
  Case(()=>{ // cross-wrapper borrowing is exclusive, arrays enforce range and knownness
   using var t=Recovered_TableOwner.NewFromObservedEmptyRoot(0);var w=Words.NewFromObservedWords(0,0);using var o=Import(w,t,1);
   using var otherTables=Recovered_TableOwner.NewFromObservedEmptyRoot(0);
   Throws<InvalidOperationException>(()=>Import(w,otherTables,1));Throws<InvalidOperationException>(()=>Import(Words.NewFromObservedWords(0,0),t,1));
   Throws<ArgumentOutOfRangeException>(()=>o.ArrayAtE0.ObserveByte(-1,0));Throws<ArgumentOutOfRangeException>(()=>o.ArrayAtE0.ObserveByte(0,24));
   Check(o.NewOwnedArrayBackingBytes==48+IntPtr.Size,"actual arrays and reference slot budget");
   Throws<ArgumentOutOfRangeException>(()=>Recovered_ContextArrayBuffer.BackingFor(-1));
  });
  Case(()=>{ // deterministic growth corpus with complete same-owner tables and portable scalar facts
   for(int capacity=0;capacity<40;capacity++)for(int trial=0;trial<3;trial++)
   {
    int count=trial==0?capacity:trial==1?capacity/2:0;using var t=Recovered_TableOwner.NewFromObservedEmptyRoot(unchecked((ulong)(capacity*17)));
    var w=Words.NewFromObservedWords(count,trial-2);using var o=Import(w,t,capacity);var before=o.ArrayAtE0;var output=Word.NewFromObservation(-99);var old=Word.NewFromObservation(-98);ulong b=t.LastSourceAccountedAtB0;
    var p=Begin(o,output,old);int next=capacity==count?capacity+capacity/2+1:capacity;Check(o.CapacityAtDc==next,"capacity recurrence");Complete(o,p);
    Check(output.Observe().Value==count&&old.Observe().Value==trial-2&&w.CountAtD4.Observe().Value==count+1,"portable words");Check(t.LastSourceAccountedAtB0==b+1320,"portable accounting");
    Check(before.NewStorageReleased==(capacity==count),"release branch");for(int i=count+1;i<next;i++)for(int j=0;j<24;j++)Check(o.ArrayAtE0.ObserveByte(i,j).Kind==(count==capacity?New_ContextByteKind.Unknown:j<8?New_ContextByteKind.ObservedNull:New_ContextByteKind.ObservedByte),"remaining slot evidence");
    vectors.Add(new{capacity,count,oldCurrent=trial-2,newCapacity=o.CapacityAtDc,newCount=w.CountAtD4.Observe().Value,current=w.SelectionAtD8.Observe().Value,oldOutput=old.Observe().Value,newOutput=output.Observe().Value,accountedDelta=t.LastSourceAccountedAtB0-b,released=before.NewStorageReleased,originalReturn=p.OriginalReturn});
   }
  });
  Case(()=>{ // sequential growth preserves earlier table references; disposal does not delete them
   using var t=Recovered_TableOwner.NewFromObservedEmptyRoot(0,new(){MaximumHeldTables=128});var w=Words.NewFromObservedWords(0,0);var o=Import(w,t,0);var bodies=new List<Recovered_TableAtF8f6e8>();
   for(int i=0;i<100;i++){var p=Begin(o);Complete(o,p);bodies.Add(p.PublishedTable!);for(int j=0;j<=i;j++)Check(ReferenceEquals(o.ArrayAtE0.ObserveTableAt00(j).Table,bodies[j]),"old table reference preserved");}
   var final=o.ArrayAtE0;o.Dispose();Check(final.NewStorageReleased&&bodies.All(x=>!x.NewStorageReleased)&&t.NewHeldTables==100,"completion ownership");t.Dispose();Check(bodies.All(x=>x.NewStorageReleased),"table owner really releases tables");
  });
  string dir=args.Length==0?"runtime/gs-foundation/lua-context-array-owned/acceptance":args[0];Directory.CreateDirectory(dir);
  var opts=new JsonSerializerOptions{WriteIndented=true};File.WriteAllText(Path.Combine(dir,"results.json"),JsonSerializer.Serialize(new{scenarios,checks,portableVectors=vectors.Count,fullVmReady=false,nativeExecution=false},opts)+"\n");
  File.WriteAllText(Path.Combine(dir,"failure-vectors.json"),JsonSerializer.Serialize(failures,opts)+"\n");
  File.WriteAllText(Path.Combine(dir,"array-vectors.json"),JsonSerializer.Serialize(vectors,opts)+"\n");Console.WriteLine($"PASS: {scenarios} scenarios / {checks} checks; {vectors.Count} portable vectors");
 }
}

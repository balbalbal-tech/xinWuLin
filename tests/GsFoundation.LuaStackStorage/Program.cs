using System.Text.Json;
using System.Reflection;
using System.Reflection.Emit;
using Jianxia2.Server.GS.LuaFreshTable;
using Jianxia2.Server.GS.LuaContextSelection;
using Jianxia2.Server.GS.LuaContextArrayOwned;
using Stack = Jianxia2.Server.GS.LuaFreshTable.Recovered_StackStorageOwner;
using Owner = Jianxia2.Server.GS.LuaFreshTable.Recovered_TableOwner;
internal static class Program
{
 static int checks,scenarios;static readonly List<object> vectors=new(),arithmetic=new();
 static void Check(bool v,string m){checks++;if(!v)throw new Exception(m);}
 static void Throws<T>(Action a)where T:Exception{checks++;try{a();}catch(T){return;}throw new Exception("Expected "+typeof(T).Name);}
 static void Case(Action a){a();scenarios++;}
 static void Complete(Stack s,int logical){var r=s.Recovered_InitializeAtF88c20(logical);Check(r.Outcome==New_StackInitializationOutcome.NormalInitializationEffectsCompleted&&r.StoragePublished&&r.SourceCounterWritten&&r.LimitWritten&&r.SizeWritten&&r.Position00Written&&r.Position20Written,"complete stores");Check(r.OriginalPointerReturn==null&&!r.NativeExecutionOccurred,"no manufactured native address");}
 static void Main(string[]args)
 {
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(240);using var s=Stack.NewFromObservedNullStorage(o);
   Check(s.StorageAt08.IsKnown&&s.StorageAt08.Storage==null&&s.StorageAt08.SourceStoreAddress==null,"only explicit null storage observation");
   Check(!s.PositionAt00.IsKnown&&!s.LimitAt10.IsKnown&&!s.PositionAt20.IsKnown&&s.SizeAt18.Value==null,"remaining unknown fields");
   Complete(s,1024);var b=s.StorageAt08.Storage!;Check(b.Capacity==1064&&b.NewOwnedBackingBytes==17024&&o.LastSourceAccountedAtB0==16624,"logical/allocated/charge differ");
   Check(s.StorageAt08.SourceStoreAddress==0xf88c56&&s.LimitAt10.SourceStoreAddress==0xf88c9c&&s.SizeAt18.SourceStoreAddress==0xf88ca7&&s.PositionAt00.SourceStoreAddress==0xf88cb6&&s.PositionAt20.SourceStoreAddress==0xf88cc4,"exact source field stores");
   Check(s.SizeAt18.Value==1024&&s.LimitAt10.Position==new New_StackPosition(b,1023)&&s.PositionAt00.Position==new New_StackPosition(b,0)&&s.PositionAt20.Position==s.PositionAt00.Position,"actual storage position identity");
   for(int cell=0;cell<b.Capacity;cell++)for(int k=0;k<16;k++)Check(b.ObserveByte(cell,k)==null,"all cells unknown including reserve");
  });
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(0);using var s=Stack.NewFromObservedNullStorage(o,87654321);Complete(s,1);var b=s.StorageAt08.Storage!;
   Check(b.Capacity==41&&s.LimitAt10.Position==s.PositionAt00.Position&&s.PositionAt20.Position==s.PositionAt00.Position&&s.SizeAt18.Value==1,"minimum source positions all same actual location");
   Check(o.LastSourceAccountedAtB0==16&&s.NewOwnedBackingBytes==656,"reserve not charged");
  });
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(ulong.MaxValue-7);using var s=Stack.NewFromObservedNullStorage(o);Complete(s,2);Check(o.LastSourceAccountedAtB0==24,"source64 wrap");});
  Case(()=>{foreach(int size in new[]{0,-1,-40,int.MinValue,int.MaxValue,int.MaxValue-39}){using var o=Owner.NewFromObservedEmptyRoot(37);using var s=Stack.NewFromObservedNullStorage(o,765);var r=s.Recovered_InitializeAtF88c20(size);
   Check(r.Outcome==(size<=0?New_StackInitializationOutcome.NewNonpositiveLogicalSize:New_StackInitializationOutcome.NewWrappedAllocationCount),"explicit excluded source arithmetic domain");
   Check(!r.StoragePublished&&r.OriginalPointerReturn==null&&s.StorageAt08.Storage==null&&s.SizeAt18.Value==765&&!s.LimitAt10.IsKnown&&o.LastSourceAccountedAtB0==37,"rejection retains all observations");}
  });
  Case(()=>{foreach(bool cellBudget in new[]{false,true}){using var o=Owner.NewFromObservedEmptyRoot(19);using var s=Stack.NewFromObservedNullStorage(o,44,cellBudget?new(){MaximumLogicalCells=4}:new(){MaximumOwnedBackingBytes=719});var r=s.Recovered_InitializeAtF88c20(5);
   Check(r.Outcome==(cellBudget?New_StackInitializationOutcome.LogicalCellBudgetRejected:New_StackInitializationOutcome.BackingBudgetRejected),"NEW distinct budget");Check(s.StorageAt08.Storage==null&&s.NewOwnedBackingBytes==0&&s.SizeAt18.Value==44&&o.LastSourceAccountedAtB0==19,"prepublication failure");}
   using var o2=Owner.NewFromObservedEmptyRoot(0);using var s2=Stack.NewFromObservedNullStorage(o2,null,new(){MaximumOwnedBackingBytes=720});Complete(s2,5);Check(s2.NewOwnedBackingBytes==720,"exact backing boundary");
  });
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(0);using var s=Stack.NewFromObservedNullStorage(o);var pending=o.NewBeginFreshAtF8f6e8(16).Operation!;ulong b=o.LastSourceAccountedAtB0;
   Check(s.Recovered_InitializeAtF88c20(50).Outcome==New_StackInitializationOutcome.SharedOwnerUnavailable&&o.LastSourceAccountedAtB0==b&&s.StorageAt08.Storage==null,"pending fresh-table accounting ownership");pending.NewCancel(o);Complete(s,50);
  });
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(240);var table=o.NewBeginFreshAtF8f6e8(16).Operation!;table.NewAdvance(o);var body=table.ManagedNormalReturn!;
   var words=Recovered_ContextSelectionFragment.NewFromObservedWords(1,0);var slots=new[]{new New_ContextSlotObservation(new byte[16],Enumerable.Repeat((byte)1,16).ToArray(),true,body),new New_ContextSlotObservation(new byte[16],new byte[16],false,null)};
   using var array=Recovered_ContextArrayOwner.NewFromObservedArray(words,o,2,slots);using var tags=Recovered_TagTableOwner.NewFromObservedNullTable(o,-1);using var s=Stack.NewFromObservedNullStorage(o);
   int logical=Recovered_StackArithmeticAtF88c20.Recovered_CallerSizeAtF8e3ac(10000);Check(logical==10020,"proved caller adds20");ulong b=o.LastSourceAccountedAtB0;Complete(s,logical);
   Check(ReferenceEquals(s.Tables,array.Tables)&&ReferenceEquals(s.Tables,tags.Tables)&&ReferenceEquals(o.RootAt50,body)&&o.LastSourceAccountedAtB0==b+160320&&s.NewOwnedBackingBytes==160960,"one actual accounting/storage receiver fragments");
   tags.Recovered_InitializeAtF8fe40();Check(o.LastSourceAccountedAtB0==b+160320+768,"later tag charge uses same word");
   var operation=array.NewBeginAtF86a67().Operation!;operation.NewAdvance(array);Check(o.LastSourceAccountedAtB0==b+160320+768+1320&&ReferenceEquals(o.RootAt50!.NextAt18,body),"later context/table source state survives");
  });
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(0);var table=o.NewBeginFreshAtF8f6e8(16).Operation!;table.NewAdvance(o);var body=table.ManagedNormalReturn!;var s=Stack.NewFromObservedNullStorage(o);Complete(s,8);var storage=s.StorageAt08.Storage!;var position=s.LimitAt10.Position!.Value;ulong before=o.LastSourceAccountedAtB0;
   Check(s.Recovered_InitializeAtF88c20(9).Outcome==New_StackInitializationOutcome.AlreadyHasStorage&&o.LastSourceAccountedAtB0==before&&ReferenceEquals(s.StorageAt08.Storage,storage),"NEW repeat reject no native old-buffer leak");
   Throws<InvalidOperationException>(()=>Stack.NewFromObservedNullStorage(o));s.Dispose();s.Dispose();Check(storage.NewStorageReleased&&position.Storage.NewStorageReleased&&s.NewOwnedBackingBytes==0&&!body.NewStorageReleased&&o.LastSourceAccountedAtB0==before,"actual own release retains borrowed tables/counter");Throws<ObjectDisposedException>(()=>storage.ObserveByte(0,0));Throws<ObjectDisposedException>(()=>s.Recovered_InitializeAtF88c20(1));
   using var importedAgain=Stack.NewFromObservedNullStorage(o);Check(importedAgain.StorageAt08.Storage==null,"new explicit observation after claim release");
  });
  Case(()=>{var o=Owner.NewFromObservedEmptyRoot(0);var s=Stack.NewFromObservedNullStorage(o);o.Dispose();Check(s.Recovered_InitializeAtF88c20(8).Outcome==New_StackInitializationOutcome.SharedOwnerUnavailable,"disposed borrower unavailable");s.Dispose();Check(s.NewDisposed&&s.NewOwnedBackingBytes==0,"own no-resource disposal truthful");
   var o2=Owner.NewFromObservedEmptyRoot(0);var s2=Stack.NewFromObservedNullStorage(o2);Complete(s2,8);var storage=s2.StorageAt08.Storage!;o2.Dispose();s2.Dispose();Check(storage.NewStorageReleased,"own backing can release after borrower disposed");
  });
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(0);using var s=Stack.NewFromObservedNullStorage(o);Complete(s,9);var b=s.StorageAt08.Storage!;Throws<ArgumentOutOfRangeException>(()=>b.GetPosition(-1));Throws<ArgumentOutOfRangeException>(()=>b.GetPosition(b.Capacity));Throws<ArgumentOutOfRangeException>(()=>b.ObserveByte(0,16));Check(b.GetPosition(48).CellIndex==48&&b.ObserveByte(48,15)==null,"last reserve cell exists but remains unknown");
   Throws<ArgumentOutOfRangeException>(()=>Stack.NewFromObservedNullStorage(o,null,new(){MaximumLogicalCells=0}));Check(typeof(Owner).GetMethods().All(m=>!m.Name.Contains("Charge",StringComparison.Ordinal)),"no public generic counter mutation");
  });
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(0);using var s=Stack.NewFromObservedNullStorage(o,null,new(){MaximumLogicalCells=1048576,MaximumOwnedBackingBytes=64*1024*1024});Complete(s,1048576);var b=s.StorageAt08.Storage!;Check(b.Capacity==1048616&&b.NewOwnedBackingBytes==16777856&&o.LastSourceAccountedAtB0==16777216,"actual hard cell bound allocated");Check(b.ObserveByte(b.Capacity-1,15)==null,"high reserve unknown");});
  Case(()=>{ // The successful post-charge block has no boxing/reference/array allocation instruction.
   MethodInfo method=typeof(Stack).GetMethod(nameof(Stack.Recovered_InitializeAtF88c20))!;byte[] il=method.GetMethodBody()!.GetILAsByteArray()!;
   var codes=typeof(OpCodes).GetFields(BindingFlags.Public|BindingFlags.Static).Where(f=>f.FieldType==typeof(OpCode)).Select(f=>(OpCode)f.GetValue(null)!).ToDictionary(c=>unchecked((ushort)c.Value));bool chargeSeen=false;int valueConstructors=0;
   for(int at=0;at<il.Length;){ushort n=il[at++];if(n==0xfe)n=(ushort)(0xfe00|il[at++]);var code=codes[n];int size=code.OperandType switch{OperandType.InlineNone=>0,OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar=>1,OperandType.InlineVar=>2,OperandType.InlineI8 or OperandType.InlineR=>8,OperandType.InlineSwitch=>4+4*BitConverter.ToInt32(il,at),_=>4};
    if((code==OpCodes.Call||code==OpCodes.Callvirt)&&method.Module.ResolveMethod(BitConverter.ToInt32(il,at))!.Name=="Recovered_StackChargeAtF88c77")chargeSeen=true;
    else if(chargeSeen){Check(code!=OpCodes.Box&&code!=OpCodes.Newarr,"no mandatory heap window after source charge");if(code==OpCodes.Newobj){Check(method.Module.ResolveMethod(BitConverter.ToInt32(il,at))!.DeclaringType!.IsValueType,"post-charge constructors are value types");valueConstructors++;}else if(code==OpCodes.Call&&method.Module.ResolveMethod(BitConverter.ToInt32(il,at)) is ConstructorInfo ctor&&ctor.DeclaringType!.IsValueType)valueConstructors++;}
    at+=size;}
   Check(chargeSeen&&valueConstructors>0,"architecture check covers actual source-storing block");
  });
  Case(()=>{int[] cases={int.MinValue,int.MinValue+1,-41,-40,-39,-21,-20,-19,-1,0,1,2,20,40,1024,10000,10020,65536,int.MaxValue-40,int.MaxValue-39,int.MaxValue-20,int.MaxValue-19,int.MaxValue};
   foreach(int input in cases){int logical=Recovered_StackArithmeticAtF88c20.Recovered_CallerSizeAtF8e3ac(input);var a=Recovered_StackArithmeticAtF88c20.Analyze(input);arithmetic.Add(new{input,callerLogical=logical,a.AllocationCellsInt32,a.AllocationBytes64,a.ChargeBytes64,a.LimitCellIndex64});Check(a.LimitCellIndex64==(long)input-1,"64bit subtraction after sign extension");}
   uint state=0x72dd10;for(int i=0;i<2000;i++){state=unchecked(state*1664525+1013904223);int input=unchecked((int)state);var a=Recovered_StackArithmeticAtF88c20.Analyze(input);arithmetic.Add(new{input,callerLogical=Recovered_StackArithmeticAtF88c20.Recovered_CallerSizeAtF8e3ac(input),a.AllocationCellsInt32,a.AllocationBytes64,a.ChargeBytes64,a.LimitCellIndex64});}
  });
  Case(()=>{for(int size=1;size<=80;size++){using var o=Owner.NewFromObservedEmptyRoot((ulong)(size*17));using var s=Stack.NewFromObservedNullStorage(o,999);ulong before=o.LastSourceAccountedAtB0;Complete(s,size);var b=s.StorageAt08.Storage!;vectors.Add(new{size,capacity=b.Capacity,ownedBytes=b.NewOwnedBackingBytes,counterDelta=o.LastSourceAccountedAtB0-before,limit=s.LimitAt10.Position!.Value.CellIndex,p00=s.PositionAt00.Position!.Value.CellIndex,p20=s.PositionAt20.Position!.Value.CellIndex,field18=s.SizeAt18.Value,unknownFirst=b.ObserveByte(0,0)==null,unknownReserve=b.ObserveByte(size+39,15)==null});Check(ReferenceEquals(s.PositionAt00.Position.Value.Storage,s.PositionAt20.Position.Value.Storage)&&ReferenceEquals(s.LimitAt10.Position.Value.Storage,b),"every location refers to same real backing");}});
  string output=args.Length==0?"runtime/gs-foundation/lua-stack-storage/acceptance":args[0];Directory.CreateDirectory(output);var options=new JsonSerializerOptions{WriteIndented=true};
  File.WriteAllText(Path.Combine(output,"results.json"),JsonSerializer.Serialize(new{scenarios,checks,stackVectors=vectors.Count,arithmeticVectors=arithmetic.Count,vmReady=false,nativeExecution=false},options)+"\n");
  File.WriteAllText(Path.Combine(output,"stack-vectors.json"),JsonSerializer.Serialize(vectors,options)+"\n");File.WriteAllText(Path.Combine(output,"arithmetic-vectors.json"),JsonSerializer.Serialize(arithmetic,options)+"\n");Console.WriteLine($"PASS: {scenarios} scenarios / {checks} checks");
 }
}

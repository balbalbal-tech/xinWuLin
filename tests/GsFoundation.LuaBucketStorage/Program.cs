using System.Text.Json;
using System.Reflection;
using System.Reflection.Emit;
using Jianxia2.Server.GS.LuaFreshTable;
using Jianxia2.Server.GS.LuaContextSelection;
using Jianxia2.Server.GS.LuaContextArrayOwned;
using Owner = Jianxia2.Server.GS.LuaFreshTable.Recovered_TableOwner;
using Buckets = Jianxia2.Server.GS.LuaFreshTable.Recovered_BucketStorageOwner;
internal static class Program
{
 static int checks, scenarios; static readonly List<object> vectors = new();
 static void Check(bool v,string m){checks++;if(!v)throw new Exception(m);}
 static void Throws<T>(Action a)where T:Exception{checks++;try{a();}catch(T){return;}throw new Exception("Expected "+typeof(T).Name);}
 static void Case(Action a){a();scenarios++;}
 static New_BucketInitialization Complete(Buckets b)
 {var op=b.NewBeginAtF8e994();Check(op.Result.Phase==New_BucketOperationPhase.FirstBucketPublished,"first publication");Check(op.NewAdvance(b).Phase==New_BucketOperationPhase.NormalInitializationEffectsCompleted,"complete finite effects");Check(op.Result.SourceWrites==(New_BucketSourceWrites)511&&op.Result.OriginalReturn==null&&!op.Result.NativeExecutionOccurred,"actual nine writes, no native return");return op;}
 static void Main(string[]args)
 {
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(240);using var b=Buckets.NewFromObservedNullBuckets(o,new(null,null,null,null));
   Check(b.StorageAt68.IsKnown&&b.StorageAt68.Storage==null&&b.StorageAt80.IsKnown&&b.StorageAt80.Storage==null,"explicit null pointer observations");
   Check(b.SizeAt58.Value==null&&b.SizeAt70.Value==null&&b.CountAt60.Value==null&&b.CountAt78.Value==null,"unknown numeric priors");
   var op=b.NewBeginAtF8e994();var first=b.StorageAt68.Storage!;Check(op.Result.Phase==New_BucketOperationPhase.FirstBucketPublished&&op.Result.SourceWrites==New_BucketSourceWrites.Pointer68,"first source store only");
   Check(b.StorageAt68.SourceStoreAddress==0xf8e9bd&&b.StorageAt80.Storage==null&&first.ObserveWord()==null&&first.LastSourceWriteAddress==null&&b.NewOwnedBackingBytes==8&&o.LastSourceAccountedAtB0==240,"published first bucket is real and unknown");
   for(int i=0;i<8;i++)Check(first.ObserveByte(i)==null,"allocated CLR zero not source known zero");
   var result=op.NewAdvance(b);var second=b.StorageAt80.Storage!;
   Check(result.Phase==New_BucketOperationPhase.NormalInitializationEffectsCompleted&&result.SourceWrites==(New_BucketSourceWrites)511,"complete source store set");
   Check(!ReferenceEquals(first,second)&&ReferenceEquals(first,b.StorageAt68.Storage)&&b.NewOwnedBackingBytes==16&&o.LastSourceAccountedAtB0==256,"two actual allocations and one shared charge");
   Check(b.StorageAt80.SourceStoreAddress==0xf8e9de&&b.SizeAt70==new New_BucketWord32(1,0xf8ea03)&&b.SizeAt58==new New_BucketWord32(1,0xf8ea15)&&b.CountAt78==new New_BucketWord64(0,0xf8ea1c)&&b.CountAt60==new New_BucketWord64(0,0xf8ea30),"source field widths and locations");
   Check(first.LastSourceWriteAddress==0xf8ea51&&second.LastSourceWriteAddress==0xf8ea47&&first.ObserveWord()==second.ObserveWord()&&second.ObserveWord()==0,"clear second then actual value copy to first");
   for(int i=0;i<8;i++)Check(first.ObserveByte(i)==0&&second.ObserveByte(i)==0,"sixteen known source bytes");
  });
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(ulong.MaxValue-7);using var b=Buckets.NewFromObservedNullBuckets(o,new(int.MinValue,ulong.MaxValue,int.MaxValue,71));Complete(b);Check(o.LastSourceAccountedAtB0==8&&b.SizeAt58.Value==1&&b.CountAt78.Value==0,"counter modulo64, old numeric observations overwritten");});
  Case(()=>{for(int limit=0;limit<8;limit++){using var o=Owner.NewFromObservedEmptyRoot(19);using var b=Buckets.NewFromObservedNullBuckets(o,new(3,5,7,11),new(){MaximumOwnedBackingBytes=limit});var op=b.NewBeginAtF8e994();
   Check(op.Result.Phase==New_BucketOperationPhase.FirstBudgetRejected&&op.Result.SourceWrites==0&&b.NewOwnedBackingBytes==0&&b.StorageAt68.Storage==null&&b.StorageAt80.Storage==null,"first NEW budget stops before source writes");
   Check(o.LastSourceAccountedAtB0==19&&b.SizeAt58.Value==3&&b.CountAt60.Value==5&&b.SizeAt70.Value==7&&b.CountAt78.Value==11,"all prior values survive");Throws<InvalidOperationException>(()=>op.NewAdvance(b));op.NewCancel(b);Throws<InvalidOperationException>(()=>b.NewBeginAtF8e994());}});
  Case(()=>{for(int limit=8;limit<16;limit++){using var o=Owner.NewFromObservedEmptyRoot(23);using var b=Buckets.NewFromObservedNullBuckets(o,new(null,13,-4,null),new(){MaximumOwnedBackingBytes=limit});var op=b.NewBeginAtF8e994();var first=b.StorageAt68.Storage!;var result=op.NewAdvance(b);
   Check(result.Phase==New_BucketOperationPhase.SecondBudgetRejected&&result.SourceWrites==New_BucketSourceWrites.Pointer68&&b.NewOwnedBackingBytes==8&&!first.NewStorageReleased,"second rejection retains real source prefix");
   Check(first.ObserveWord()==null&&b.StorageAt80.Storage==null&&o.LastSourceAccountedAtB0==23&&b.SizeAt58.Value==null&&b.CountAt60.Value==13&&b.SizeAt70.Value==-4&&b.CountAt78.Value==null,"unwritten fields and unknownness retained");
   Throws<InvalidOperationException>(()=>op.NewAdvance(b));op.NewCancel(b);Check(first.NewStorageReleased&&b.NewOwnedBackingBytes==0&&op.Result.SourceWrites==New_BucketSourceWrites.Pointer68&&op.Result.Phase==New_BucketOperationPhase.NewCancelled,"NEW actual release keeps historical write record");Throws<InvalidOperationException>(()=>op.NewCancel(b));Throws<ObjectDisposedException>(()=>first.ObserveWord());}});
  Case(()=>{using var a=Owner.NewFromObservedEmptyRoot(0);using var c=Owner.NewFromObservedEmptyRoot(0);using var b=Buckets.NewFromObservedNullBuckets(a,new());using var d=Buckets.NewFromObservedNullBuckets(c,new());var op=b.NewBeginAtF8e994();var first=b.StorageAt68.Storage!;
   Throws<InvalidOperationException>(()=>op.NewAdvance(d));Throws<InvalidOperationException>(()=>op.NewCancel(d));Check(!first.NewStorageReleased&&b.NewOwnedBackingBytes==8&&d.NewOwnedBackingBytes==0,"foreign requests preserve identities");op.NewCancel(b);Throws<InvalidOperationException>(()=>op.NewAdvance(b));});
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(0);var b=Buckets.NewFromObservedNullBuckets(o,new());Throws<InvalidOperationException>(()=>Buckets.NewFromObservedNullBuckets(o,new()));var op=b.NewBeginAtF8e994();var first=b.StorageAt68.Storage!;b.Dispose();b.Dispose();
   Check(b.NewDisposed&&first.NewStorageReleased&&op.Result.Phase==New_BucketOperationPhase.NewCancelled&&o.LastSourceAccountedAtB0==0,"pending own disposal with truthful cancellation");Throws<ObjectDisposedException>(()=>op.NewCancel(b));using var newObservation=Buckets.NewFromObservedNullBuckets(o,new());Check(newObservation.StorageAt68.Storage==null,"released exclusive claim allows explicit new observation");});
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(0);using var b=Buckets.NewFromObservedNullBuckets(o,new());var pending=o.NewBeginFreshAtF8f6e8(16).Operation!;ulong count=o.LastSourceAccountedAtB0;
   Throws<InvalidOperationException>(()=>b.NewBeginAtF8e994());Check(o.LastSourceAccountedAtB0==count&&b.NewOwnedBackingBytes==0,"pending fresh table prohibits concurrent counter mutation");pending.NewCancel(o);Complete(b);});
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(70);using var b=Buckets.NewFromObservedNullBuckets(o,new());var op=b.NewBeginAtF8e994();var first=b.StorageAt68.Storage!;var table=o.NewBeginFreshAtF8f6e8(16).Operation!;table.NewAdvance(o);var body=table.ManagedNormalReturn!;ulong changed=o.LastSourceAccountedAtB0;
   Check(op.NewAdvance(b).Phase==New_BucketOperationPhase.SharedOwnerChanged&&b.NewOwnedBackingBytes==8,"detect externally changed table/counter before second publication");op.NewCancel(b);
   Check(first.NewStorageReleased&&ReferenceEquals(o.RootAt50,body)&&!body.NewStorageReleased&&o.LastSourceAccountedAtB0==changed,"NEW cancel never rolls back borrowed table or counter");});
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(0);using var b=Buckets.NewFromObservedNullBuckets(o,new());using var tags=Recovered_TagTableOwner.NewFromObservedNullTable(o,-1);var op=b.NewBeginAtF8e994();tags.Recovered_InitializeAtF8fe40();ulong changed=o.LastSourceAccountedAtB0;
   Check(op.NewAdvance(b).Phase==New_BucketOperationPhase.SharedOwnerChanged,"counter-only shared drift detected");op.NewCancel(b);Check(o.LastSourceAccountedAtB0==changed&&changed==768,"cancel preserves actual tag charge");});
  Case(()=>{var o=Owner.NewFromObservedEmptyRoot(17);var b=Buckets.NewFromObservedNullBuckets(o,new());var op=b.NewBeginAtF8e994();var first=b.StorageAt68.Storage!;o.Dispose();Check(op.NewAdvance(b).Phase==New_BucketOperationPhase.SharedOwnerChanged,"disposed borrowed owner is explicit violation");
   op.NewCancel(b);Check(first.NewStorageReleased&&b.NewOwnedBackingBytes==0&&o.LastSourceAccountedAtB0==17,"own cleanup still possible without borrowed state restoration");b.Dispose();
   var o2=Owner.NewFromObservedEmptyRoot(0);var b2=Buckets.NewFromObservedNullBuckets(o2,new());Complete(b2);var second=b2.StorageAt80.Storage!;o2.Dispose();b2.Dispose();Check(second.NewStorageReleased&&b2.NewOwnedBackingBytes==0,"completed own buffers released after borrower disposal");});
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(240);var top=o.NewBeginFreshAtF8f6e8(16).Operation!;top.NewAdvance(o);var table=top.ManagedNormalReturn!;var words=Recovered_ContextSelectionFragment.NewFromObservedWords(1,0);
   var slots=new[]{new New_ContextSlotObservation(new byte[16],Enumerable.Repeat((byte)1,16).ToArray(),true,table),new New_ContextSlotObservation(new byte[16],new byte[16],false,null)};
   using var contexts=Recovered_ContextArrayOwner.NewFromObservedArray(words,o,2,slots);using var stack=Recovered_StackStorageOwner.NewFromObservedNullStorage(o);using var tags=Recovered_TagTableOwner.NewFromObservedNullTable(o,-1);var b=Buckets.NewFromObservedNullBuckets(o,new(0,0,0,0));
   stack.Recovered_InitializeAtF88c20(1024);ulong before=o.LastSourceAccountedAtB0;var op=Complete(b);tags.Recovered_InitializeAtF8fe40();
   Check(ReferenceEquals(b.Tables,contexts.Tables)&&ReferenceEquals(b.Tables,stack.Tables)&&ReferenceEquals(b.Tables,tags.Tables)&&o.LastSourceAccountedAtB0==before+16+768,"four fragments share exactly one receiver counter");
   var another=contexts.NewBeginAtF86a67().Operation!;another.NewAdvance(contexts);ulong after=o.LastSourceAccountedAtB0;var first=b.StorageAt68.Storage!;var second=b.StorageAt80.Storage!;
   Throws<InvalidOperationException>(()=>op.NewCancel(b));Throws<InvalidOperationException>(()=>op.NewAdvance(b));b.Dispose();Check(first.NewStorageReleased&&second.NewStorageReleased&&!table.NewStorageReleased&&o.LastSourceAccountedAtB0==after&&!stack.StorageAt08.Storage!.NewStorageReleased,"completed owned lifetime preserves all borrowed resources and counter");});
  Case(()=>{using var o=Owner.NewFromObservedEmptyRoot(0);Throws<ArgumentOutOfRangeException>(()=>Buckets.NewFromObservedNullBuckets(o,new(),new(){MaximumOwnedBackingBytes=-1}));Throws<ArgumentOutOfRangeException>(()=>Buckets.NewFromObservedNullBuckets(o,new(),new(){MaximumOwnedBackingBytes=17}));using var b=Buckets.NewFromObservedNullBuckets(o,new());Complete(b);var first=b.StorageAt68.Storage!;Throws<ArgumentOutOfRangeException>(()=>first.ObserveByte(-1));Throws<ArgumentOutOfRangeException>(()=>first.ObserveByte(8));Check(typeof(Owner).GetMethods().All(m=>!m.Name.Contains("Charge",StringComparison.Ordinal)),"no public generic charge interface");Check(typeof(Recovered_SingleBucket).GetMethods().All(m=>!m.Name.StartsWith("Recovered_",StringComparison.Ordinal)),"source storage writes remain internal");});
  Case(()=>{ // Compiled method proof: actual second-bucket read precedes actual first-bucket copy.
   var method=typeof(Buckets).GetMethod("Advance",BindingFlags.Instance|BindingFlags.NonPublic)!;byte[] il=method.GetMethodBody()!.GetILAsByteArray()!;
   var codes=typeof(OpCodes).GetFields(BindingFlags.Public|BindingFlags.Static).Where(f=>f.FieldType==typeof(OpCode)).Select(f=>(OpCode)f.GetValue(null)!).ToDictionary(c=>unchecked((ushort)c.Value));var calls=new List<string>();var decoded=new List<(OpCode Code,int Operand,string? Method)>();bool charged=false;
   for(int at=0;at<il.Length;){ushort n=il[at++];if(n==0xfe)n=(ushort)(0xfe00|il[at++]);var code=codes[n];int size=code.OperandType switch{OperandType.InlineNone=>0,OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar=>1,OperandType.InlineVar=>2,OperandType.InlineI8 or OperandType.InlineR=>8,OperandType.InlineSwitch=>4+4*BitConverter.ToInt32(il,at),_=>4};
    int operand=size==4?BitConverter.ToInt32(il,at):size==1?il[at]:size==2?BitConverter.ToUInt16(il,at):0;string? methodName=null;
    if(code==OpCodes.Call||code==OpCodes.Callvirt){var call=method.Module.ResolveMethod(BitConverter.ToInt32(il,at))!;calls.Add(call.Name);methodName=call.Name;if(call.Name=="Recovered_BucketChargeAtF8e9f8")charged=true;}
    if(charged){Check(code!=OpCodes.Box&&code!=OpCodes.Newarr,"no obligatory post-charge backing allocation");if(code==OpCodes.Newobj)Check(method.Module.ResolveMethod(BitConverter.ToInt32(il,at))!.DeclaringType!.IsValueType,"post-charge constructors value types only");}decoded.Add((code,operand,methodName));at+=size;}
   Check(charged&&calls.IndexOf("Recovered_ClearAtF8ea47")<calls.IndexOf("Recovered_ReadAtF8ea4e")&&calls.IndexOf("Recovered_ReadAtF8ea4e")<calls.IndexOf("Recovered_CopyAtF8ea51"),"compiled actual read-copy operation order");
   int read=decoded.FindIndex(x=>x.Method=="Recovered_ReadAtF8ea4e"), copy=decoded.FindIndex(x=>x.Method=="Recovered_CopyAtF8ea51");
   static int Local((OpCode Code,int Operand,string? Method) x,bool store)
   {if(x.Code==(store?OpCodes.Stloc:OpCodes.Ldloc)||x.Code==(store?OpCodes.Stloc_S:OpCodes.Ldloc_S))return x.Operand;var codes=store?new[]{OpCodes.Stloc_0,OpCodes.Stloc_1,OpCodes.Stloc_2,OpCodes.Stloc_3}:new[]{OpCodes.Ldloc_0,OpCodes.Ldloc_1,OpCodes.Ldloc_2,OpCodes.Ldloc_3};return Array.IndexOf(codes,x.Code);}
   int actualSlot=Local(decoded[read+1],true);Check(actualSlot>=0&&Local(decoded[copy-1],false)==actualSlot,"copy argument is the actual read result local");
   for(int i=read+2;i<copy;i++)Check(Local(decoded[i],true)!=actualSlot,"read result is never replaced by constant or another local");
   Check(typeof(New_BucketOperationResult).IsValueType&&typeof(New_BucketWord32).IsValueType&&typeof(New_BucketWord64).IsValueType,"no required result/reference allocation after charge");
  });
  Case(()=>{ulong state=0x17d4ba8331;for(int i=0;i<512;i++){state=unchecked(state*6364136223846793005UL+1442695040888963407UL);using var o=Owner.NewFromObservedEmptyRoot(state);using var b=Buckets.NewFromObservedNullBuckets(o,new(null,(ulong)i,-i,null));var op=b.NewBeginAtF8e994();bool unknown=b.StorageAt68.Storage!.ObserveWord()==null;var first=b.StorageAt68.Storage;op.NewAdvance(b);
   vectors.Add(new{before=state,after=o.LastSourceAccountedAtB0,unknownFirstBeforeFinish=unknown,firstBytes=first!.NewOwnedBackingBytes,secondBytes=b.StorageAt80.Storage!.NewOwnedBackingBytes,firstWord=first.ObserveWord(),secondWord=b.StorageAt80.Storage.ObserveWord(),size58=b.SizeAt58.Value,size70=b.SizeAt70.Value,count60=b.CountAt60.Value,count78=b.CountAt78.Value,distinct=!ReferenceEquals(first,b.StorageAt80.Storage),writes=(int)op.Result.SourceWrites});
   Check(o.LastSourceAccountedAtB0==unchecked(state+16)&&ReferenceEquals(first,b.StorageAt68.Storage)&&b.NewOwnedBackingBytes==16,"owned normal vectors");}});
  string output=args.Length==0?"runtime/gs-foundation/lua-bucket-storage/acceptance":args[0];Directory.CreateDirectory(output);var options=new JsonSerializerOptions{WriteIndented=true};
  File.WriteAllText(Path.Combine(output,"results.json"),JsonSerializer.Serialize(new{scenarios,checks,bucketVectors=vectors.Count,vmReady=false,nativeExecution=false},options)+"\n");
  File.WriteAllText(Path.Combine(output,"bucket-vectors.json"),JsonSerializer.Serialize(vectors,options)+"\n");Console.WriteLine($"PASS: {scenarios} scenarios / {checks} checks");
 }
}

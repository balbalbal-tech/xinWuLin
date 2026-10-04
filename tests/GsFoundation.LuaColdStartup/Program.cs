using System.Reflection;
using System.Reflection.Emit;
using System.Text.Json;
using Jianxia2.Server.GS.LuaFreshTable;
using Jianxia2.Server.GS.LuaContextArrayOwned;
using Jianxia2.Server.GS.LuaContextSelection;
using Phase=Jianxia2.Server.GS.LuaContextArrayOwned.New_ColdStartupPhase;
internal static class Program
{
 static int checks,scenarios;static readonly List<object> vectors=new();
 static void Check(bool b,string m){checks++;if(!b)throw new Exception(m);}
 static void Case(Action a){a();scenarios++;}
 static void Throws<T>(Action a)where T:Exception{checks++;try{a();}catch(T){return;}throw new Exception("Expected "+typeof(T).Name);}
 static object? Field(object o,string n)=>o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(o);
 static void Field(object o,string n,object? v)=>o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(o,v);
 static void Property(object o,string n,object? v)=>o.GetType().GetProperty(n)!.SetValue(o,v);
 static void Vector(string label,Recovered_ColdStartup o)=>vectors.Add(new{label,phase=o.Phase.ToString(),counter=o.Storage.Tables.LastSourceAccountedAtB0,threshold=o.Storage.ThresholdAtA8.Value,
  aux=o.AuxiliaryAtE8.Value,frameActive=o.Frame.NewActive,frameStatus=o.Frame.StatusAtD0,d4=o.Selection.CountAtD4.Observe().Value,d8=o.Selection.SelectionAtD8.Observe().Value,
  context=o.InitialContext?.Phase.ToString(),contextCapacity=o.InitialContext?.CapacityAtDc.Value,stack=o.StackResult?.Outcome.ToString(),buckets=o.BucketOperation?.Result.Phase.ToString(),keywords=o.KeywordResult?.CompletedMarkerWrites,
  strings=o.Storage.Buckets.NewOwnedStrings,stringSize=o.Storage.Buckets.SizeAt58.Value,stringFailure=o.KeywordResult?.LastIntern.Outcome.ToString(),tag=o.TagResult?.Outcome.ToString(),
  refTable=o.ReferenceTableResult?.Outcome.ToString(),reference=o.ReferenceResult?.Outcome.ToString(),closure=o.ClosureResult?.Outcome.ToString(),globalIntern=o.GlobalInternResult?.Outcome.ToString(),node=o.GlobalNodeResult?.Outcome.ToString(),pop=o.GlobalPopped,
  top=o.Storage.Stack.PositionAt00.Position?.CellIndex,stop=o.UnreachedSourceAddress,cold=o.Storage.NewCopyColdTrace().Select(x=>new{x.Address,x.Offset,x.Width}).ToArray(),trace=o.NewCopyTrace().Select(x=>x.Address).ToArray()});
 static void Failed(string name,New_ColdStartupLimits l,Phase expected)
 {
  using var o=Recovered_ColdStartup.NewCreateCold(10000,l);Check(o.NewRunFixedInitializer()==expected,name+" failure phase: "+o.Phase);
  Check(o.Frame.NewActive&&ReferenceEquals(o.RecoveryAt28,o.Frame)&&o.AuxiliaryAtE8.Value==0&&o.Frame.StatusAtD0==0,name+" actual failed frame/aux and no error status manufactured");
  Check(!o.GlobalPopped&&o.Storage.ThresholdAtA8==new New_ColdScalar(0x7ffffffd,0xf8e6b7)&&o.OriginalProtectedReturn is null,name+" no successful tail");
  Check(!o.NewCopyTrace().Any(x=>x.Address is 0xf89cc4 or 0xf89cd5 or 0xf8e766),name+" tail not traced");
  ulong b=o.Storage.Tables.LastSourceAccountedAtB0;var table=o.Storage.Tables.RootAt50;var stack=o.Storage.Stack.StorageAt08.Storage;
  Vector(name,o);Throws<InvalidOperationException>(()=>o.NewRunFixedInitializer());o.Dispose();
  Check(o.NewOwnedBackingBytes==0&&o.Storage.Tables.LastSourceAccountedAtB0==b&&o.AuxiliaryAtE8.Value==0&&o.Frame.NewReleased&&!o.Frame.NewActive,name+" actual cleanup retaining historical effects");
  Check(table is null||table.NewStorageReleased,name+" actual table release");Check(stack is null||stack.NewStorageReleased,name+" actual stack release");
 }
 static void Main(string[]args)
 {
  Case(()=>{using var o=Recovered_ColdStartup.NewCreateCold();var s=o.Storage;
   Check(o.Phase==Phase.ColdStoresCompleted&&!o.FixedInitializerActuallyInvoked&&!o.NewManagedNormalControlBoundaryEntered,"cold is not callback executed");
   Check(s.Tables.LastSourceAccountedAtB0==240&&s.Tables.RootAt50 is null&&s.Tables.NewInitialTableFieldStores==new New_InitialTableFieldStores(0xf8e654,0xf8e6a8),"actual root/account producer");
   Check(s.Stack.StorageAt08.SourceStoreAddress==0xf8e5c8&&!s.Stack.PositionAt00.IsKnown&&!s.Stack.PositionAt20.IsKnown&&!s.Stack.LimitAt10.IsKnown&&s.Stack.SizeAt18.Value is null,"cold top/base/limit/size unknown");
   Check(s.Buckets.SizeAt70==new New_BucketWord32(0,0xf8e5d4)&&s.Buckets.SizeAt58==new New_BucketWord32(0,0xf8e5e6)&&s.Buckets.CountAt60==new New_BucketWord64(0,0xf8e601),"actual cold bucket copies");
   Check(s.Tags.NewColdNullTableStore==0xf8e660&&s.Tags.LastAt90.Value==-1&&s.References.CountAtA0.Value==0&&s.References.FreeHeadAtA4.Value==-1,"cold tag/ref producers");
   Check(s.Closures.RootAt48.SourceStoreAddress==0xf8e648&&o.RecoveryAt28 is null&&o.RecoveryStoreAddress==0xf8e701&&o.AllowHooksAtD0.Value==1&&o.AuxiliaryAtE8.Value==-1,"cold control/root source");
   Check(o.Selection.CountAtD4.Observe().Value is null&&o.Selection.SelectionAtD8.Observe()==new New_WordObservation(0,New_WordEvidence.SourceColdSelectionStoreAtF8e71b),"cold d8 actual, d4 unknown");
   uint[] expected={0xf8e5c8,0xf8e5d4,0xf8e5e6,0xf8e5ed,0xf8e601,0xf8e609,0xf8e615,0xf8e624,0xf8e630,0xf8e63c,0xf8e648,0xf8e654,0xf8e660,0xf8e66f,0xf8e67d,0xf8e68c,0xf8e69a,0xf8e6a8,0xf8e6b7,0xf8e6c6,0xf8e6d5,0xf8e6e4};Check(s.NewCopyColdTrace().Select(x=>x.Address).SequenceEqual(expected),"complete cold store order");
   Check(s.NewOwnedBackingBytes==0,"metadata not called native240B backing");Vector("cold",o);
  });
  foreach(int raw in new[]{0,1,10000})Case(()=>{using var o=Recovered_ColdStartup.NewCreateCold(raw);var selection=o.Selection;Check(o.NewRunFixedInitializer()==Phase.NormalStartupEffectsCompleted,"actual fixed normal startup");var s=o.Storage;var context=o.Context!;var global=o.GlobalTable!;var reference=s.References.ArrayAt98.Rows!.ObserveTable(0).Table!;var closure=s.Closures.RootAt48.Closure!;
   Check(ReferenceEquals(selection,context.Selection)&&selection.CountAtD4.Observe()==new New_WordObservation(1,New_WordEvidence.SourceInitialContextCountStoreAtF8e4f4)&&selection.SelectionAtD8.Observe().Evidence==New_WordEvidence.SourceInitialContextSelectionStoreAtF8e502,"same words actual callback tail");
   Check(context.CapacityAtDc==5120&&context.ArrayAtE0.ObserveTableAt00(0).Table==global&&global!=reference&&s.Tables.RootAt50==reference&&reference.NextAt18==global,"global slot0 versus actual reference root");
   Check(global.NodesAt00!.Count==32&&reference.NodesAt00!.Count==4&&s.References.ArrayAt98.Rows.ObserveStatusAt10(0)==-4&&s.References.CountAtA0.Value==1,"actual tables and record0");
   Check(o.GlobalKey!.HashAt00==0x05d193000f17f906&&global.NodesAt00.NewObserveStringKey(6).Reference==o.GlobalKey&&global.NodesAt00.NewObserveClosureValue(6).Reference==closure,"actual identities in slot6");
   Check(global.FirstFreeAt10.Position!.Value.Index==31&&reference.NodesAt00!.NewStringValueReferenceBackingBytes==0,"nil firstfree unchanged, ref table untouched");
   Check(s.Stack.PositionAt00.Position!.Value.CellIndex==0&&s.Stack.PositionAt00.SourceStoreAddress==0xf8626f&&s.Stack.PositionAt20.Position!.Value.CellIndex==0&&o.CapturedGlobalTop!.Value.CellIndex==1,"captured top pop, initialized Cbase retained");
   Check(s.Stack.StorageAt08.Storage!.NewObserveClosureReference(0).Closure==closure&&!s.Stack.StorageAt08.Storage.NewObserveTableReference(0).IsKnown,"popped cell retains closure after table reference replaced");
   for(int i=0;i<40;i++){var v=global.NodesAt00.ObserveByte(6,i);if(i is>=4 and<8 or>=20 and<24)Check(v.Value is null&&v.Kind==New_TableByteKind.Unknown,"padding unknown");if(i is>=8 and<16 or>=24 and<32)Check(v.Value is null&&v.Kind==New_TableByteKind.ManagedReference,"pointer bits unknown");}
   Check(!o.Frame.SavedCbase.IsKnown&&!o.Frame.SavedTop.IsKnown&&o.Frame.SavedAllowHooks==1&&o.Frame.PreviousKnown&&o.Frame.Previous is null&&o.Frame.StatusAtD0==0,"frame saves cold unknowns");
   Check(o.RecoveryAt28 is null&&o.RecoveryStoreAddress==0xf89cc4&&!o.Frame.NewActive&&o.Frame.ResetAuxOnNormalReturn&&o.AuxiliaryAtE8==new New_StartupControlWord(-1,0xf89cd5),"actual normal frame/aux restore");
   Check(s.ThresholdAtA8==new New_ColdScalar(unchecked(s.Tables.LastSourceAccountedAtB0*2),0xf8e766)&&s.Buckets.NewOwnedStrings==19&&o.KeywordResult?.CompletedMarkerWrites==18,"real counter threshold and interned strings");
   for(int row=0;row<6;row++)for(int i=0;i<128;i++)Check(s.Tags.ObservedTableAt88!.ObserveByte(row,i)==new New_TagByteObservation(0,New_TagByteKind.SourceNull),"actual tag clears");
   for(int cell=1;cell<s.Stack.StorageAt08.Storage.Capacity;cell+=113)for(int i=0;i<16;i++)Check(s.Stack.StorageAt08.Storage.ObserveByte(cell,i) is null,"untouched stack unknown");
   for(int cell=1;cell<5120;cell+=17)for(int i=0;i<24;i++)Check(context.ArrayAtE0.ObserveByte(cell,i).Value==0,"actual array source clears");
   Check(o.FixedInitializerActuallyInvoked&&o.NewManagedNormalControlBoundaryEntered&&!o.NativeExecutionOccurred&&o.OriginalProtectedReturn is null,"no native protected return");
   var trace=o.NewCopyTrace().Select(x=>x.Address).ToList();foreach(var pair in new[]{(0xf89c15U,0xf89c3eU),(0xf89c3eU,0xf89c79U),(0xf8e530U,0xf8e53cU),(0xf8e559U,0xf8e571U),(0xf86237U,0xf8624cU),(0xf92c91U,0xf92d50U),(0xf8626fU,0xf89cc4U),(0xf89cd5U,0xf8e766U)})Check(trace.IndexOf(pair.Item1)<trace.IndexOf(pair.Item2),"source temporal order");
   Vector("normal-"+raw,o);ulong charged=s.Tables.LastSourceAccountedAtB0;var nodes=global.NodesAt00;var key=o.GlobalKey;var stack=s.Stack.StorageAt08.Storage;var tags=s.Tags.ObservedTableAt88;var rows=s.References.ArrayAt98.Rows;
   Throws<InvalidOperationException>(()=>o.NewRunFixedInitializer());o.Dispose();o.Dispose();Check(o.NewOwnedBackingBytes==0&&nodes.NewStorageReleased&&key.NewStorageReleased&&closure.NewStorageReleased&&reference.NewStorageReleased&&stack.NewStorageReleased&&tags!.NewStorageReleased&&rows.NewStorageReleased&&context.NewDisposed,"all real backing released");Check(s.Tables.LastSourceAccountedAtB0==charged&&o.Frame.NewReleased,"cleanup preserves source accounting history");
  });
  var b=new New_ColdStartupLimits();
  var failures=new (string,New_ColdStartupLimits,Phase)[]{
   ("context-capacity",b with{Context=new(){MaximumCapacity=1}},Phase.InitialContextStopped),
   ("context-bytes",b with{Context=new(){MaximumBackingBytes=0}},Phase.InitialContextStopped),
   ("initial-table-nodes",b with{Storage=b.Storage with{Tables=new(){MaximumNodesPerTable=4}}},Phase.InitialContextStopped),
   ("initial-table-header-retained",b with{Storage=b.Storage with{Tables=new(){MaximumOwnedBackingBytes=80}}},Phase.InitialContextStopped),
   ("stack-capacity",b with{Storage=b.Storage with{Stack=new(){MaximumLogicalCells=100}}},Phase.StackStopped),
   ("stack-bytes",b with{Storage=b.Storage with{Stack=new(){MaximumOwnedBackingBytes=0}}},Phase.StackStopped),
   ("bucket-first",b with{Storage=b.Storage with{Buckets=new(){MaximumOwnedBackingBytes=0}}},Phase.BucketsStopped),
   ("bucket-second",b with{Storage=b.Storage with{Buckets=new(){MaximumOwnedBackingBytes=8}}},Phase.BucketsStopped),
   ("string-metadata",b with{Storage=b.Storage with{Strings=new(){MaximumOwnedBackingBytes=0}}},Phase.StringRepresentationStopped),
   ("string-node-budget",b with{Storage=b.Storage with{Strings=new(){MaximumOwnedBackingBytes=34}}},Phase.KeywordsStopped),
   ("string-resize-capacity",b with{Storage=b.Storage with{Strings=new(){MaximumBuckets=1}}},Phase.KeywordsStopped),
   ("string-resize-peak",b with{Storage=b.Storage with{Strings=new(){MaximumResizePeakBackingBytes=0}}},Phase.KeywordsStopped),
   ("tag-bytes",b with{Storage=b.Storage with{Tags=new(){MaximumBackingBytes=0}}},Phase.TagsStopped),
   ("ref-table-metadata",b with{MaximumStackTableReferenceBytes=0},Phase.ReferenceTableStopped),
   ("ref-table-count",b with{Storage=b.Storage with{Tables=new(){MaximumHeldTables=1}}},Phase.ReferenceTableStopped),
   ("ref-table-nodes-retained",b with{Storage=b.Storage with{Tables=new(){MaximumOwnedBackingBytes=2720}}},Phase.ReferenceTableStopped),
   ("ref-record-capacity",b with{Storage=b.Storage with{References=new(){MaximumRecords=1}}},Phase.ReferenceRecordStopped),
   ("ref-record-bytes",b with{Storage=b.Storage with{References=new(){MaximumOwnedBackingBytes=0}}},Phase.ReferenceRecordStopped),
   ("closure-body",b with{Storage=b.Storage with{Closures=new(){MaximumOwnedBackingBytes=0}}},Phase.ClosureStopped),
   ("closure-stack-reference",b with{Storage=b.Storage with{Closures=new(){MaximumStackReferenceBackingBytes=0}}},Phase.ClosureStopped),
   ("global-node-metadata",b with{MaximumNodeReferenceBytes=0},Phase.GlobalNodeStopped)};
  foreach(var (name,l,p) in failures)Case(()=>Failed(name,l,p));
  for(int count=0;count<=18;count++){int c=count;Case(()=>Failed("string-count-"+c,b with{Storage=b.Storage with{Strings=new(){MaximumOwnedStrings=c}}},c==18?Phase.GlobalInternStopped:Phase.KeywordsStopped));}
  Case(()=>{using var o=Recovered_ColdStartup.NewCreateCold(10000,b with{Storage=b.Storage with{Tables=new(){MaximumOwnedBackingBytes=80}}});o.NewRunFixedInitializer();Check(o.InitialContext!.ArrayAtE0.Array is not null&&o.InitialContext.ProducedTable is not null&&o.Storage.Tables.LastSourceAccountedAtB0==280,"real array/header prefix");Check(o.Selection.CountAtD4.Observe().Value is null&&o.Selection.SelectionAtD8.Observe().Evidence==New_WordEvidence.SourceColdSelectionStoreAtF8e71b,"incomplete tail count stays unknown");});
  Case(()=>{using var o=Recovered_ColdStartup.NewCreateCold(10000,b with{Storage=b.Storage with{Strings=new(){MaximumBuckets=1}}});o.NewRunFixedInitializer();Check(o.Storage.Buckets.NewOwnedStrings==2&&o.KeywordResult?.CompletedMarkerWrites==1&&o.KeywordResult?.LastIntern.ManagedNormalReturn is null,"actual second inserted string without marker after failed resize");Check(o.KeywordResult?.PendingResize?.InsertedObject.Field20==0&&!o.KeywordResult.Value.PendingResize!.InsertedObject.NewStorageReleased,"pending string stays live/unmarked");});
  foreach(string which in new[]{"table","stack","bucket","tag","reference","closure"})Case(()=>{using var o=Recovered_ColdStartup.NewCreateCold();switch(which){case "table":o.Storage.Tables.Dispose();break;case "stack":o.Storage.Stack.Dispose();break;case "bucket":o.Storage.Buckets.Dispose();break;case "tag":o.Storage.Tags.Dispose();break;case "reference":o.Storage.References.Dispose();break;default:o.Storage.Closures.Dispose();break;}Check(o.NewRunFixedInitializer()==Phase.BorrowedStateUnavailable&&!o.Frame.NewActive&&!o.FixedInitializerActuallyInvoked&&o.AuxiliaryAtE8.Value==-1,"early disposal refused before wrapper effects");o.Dispose();Check(o.NewOwnedBackingBytes==0,"remaining resources cleaned");});
  Case(()=>{foreach(int raw in new[]{-1,int.MinValue,int.MaxValue,int.MaxValue-19})Throws<ArgumentOutOfRangeException>(()=>Recovered_ColdStartup.NewCreateCold(raw));Throws<ArgumentOutOfRangeException>(()=>Recovered_ColdStartup.NewCreateCold(0,b with{MaximumNodeReferenceBytes=-1}));});
  Case(()=>{using var a=Recovered_ColdStartup.NewCreateCold();using var c=Recovered_ColdStartup.NewCreateCold();a.NewRunFixedInitializer();c.NewRunFixedInitializer();Check(a.GlobalTable!=c.GlobalTable&&a.GlobalKey!=c.GlobalKey&&a.Frame!=c.Frame&&a.Selection!=c.Selection,"independent receivers");var cb=c.Storage.Tables.LastSourceAccountedAtB0;a.Dispose();Check(!c.GlobalKey!.NewStorageReleased&&c.NewOwnedBackingBytes>0&&c.Storage.Tables.LastSourceAccountedAtB0==cb,"one lifetime cannot release another");});
  Case(()=>{using var o=Recovered_ColdStartup.NewCreateCold();var limits=(New_ColdStartupLimits)Field(o,"_limits")!;Property(limits.Context,"MaximumCapacity",0);Check(o.NewRunFixedInitializer()==Phase.ManagedExceptionStopped&&o.NewManagedExceptionType==nameof(ArgumentOutOfRangeException),"private invalid-limit fixture enters actual managed exception boundary");Check(o.Frame.NewActive&&o.AuxiliaryAtE8.Value==0&&o.Frame.StatusAtD0==0&&o.InitialContext is null&&o.OriginalProtectedReturn is null,"managed exception retains entry prefix, no source error code");o.Dispose();Check(o.NewOwnedBackingBytes==0&&o.Frame.NewReleased,"actual cleanup after managed exception");});
  Case(()=>{using var o=Recovered_ColdStartup.NewCreateCold();var limits=(New_ColdStartupLimits)Field(o,"_limits")!;Property(limits.Storage.Strings,"MaximumInputBytes",-1);Check(o.NewRunFixedInitializer()==Phase.ManagedExceptionStopped&&o.NewManagedExceptionType==nameof(ArgumentOutOfRangeException),"directed NEW exception after actual buffers published");var table=o.Storage.Tables.RootAt50!;var stack=o.Storage.Stack.StorageAt08.Storage!;var bucket=o.Storage.Buckets.StorageAt68.Storage!;var array=o.Context!.ArrayAtE0;ulong charge=o.Storage.Tables.LastSourceAccountedAtB0;Check(o.Frame.NewActive&&o.AuxiliaryAtE8.Value==0&&charge==161896&&o.TagResult is null&&!o.GlobalPopped&&o.OriginalProtectedReturn is null,"real exception prefix retained without normal tail");o.Dispose();Check(table.NewStorageReleased&&stack.NewStorageReleased&&bucket.NewStorageReleased&&array.NewStorageReleased&&o.NewOwnedBackingBytes==0&&o.Storage.Tables.LastSourceAccountedAtB0==charge,"directed exception releases real previous backing");});
  foreach(int raw in new[]{int.MaxValue-20,int.MaxValue-59,int.MaxValue-60})Case(()=>{using var o=Recovered_ColdStartup.NewCreateCold(raw);Check(o.NewRunFixedInitializer()==Phase.StackStopped&&o.InitialContext?.Phase==New_InitialContextPhase.NormalInitialContextEffectsCompleted,"later stack arithmetic admission preserves actual context");Check(o.StackResult?.Outcome==(raw==int.MaxValue-60?New_StackInitializationOutcome.LogicalCellBudgetRejected:New_StackInitializationOutcome.NewWrappedAllocationCount),"caller-size versus later size+40 wrapping boundary");Check(o.Storage.Tables.LastSourceAccountedAtB0==1560&&o.Selection.CountAtD4.Observe().Value==1&&o.Storage.Stack.StorageAt08.Storage is null&&o.Frame.NewActive&&o.AuxiliaryAtE8.Value==0,"no premature admission moved source effects");});
  foreach(bool earlyTables in new[]{false,true})Case(()=>{using var o=Recovered_ColdStartup.NewCreateCold();Check(o.NewRunFixedInitializer()==Phase.NormalStartupEffectsCompleted,"actual normal startup before reachable public pending context");var context=o.Context!;var array=context.ArrayAtE0;var begin=context.NewBeginAtF86a67();Check(begin.Operation?.Phase==New_ContextArrayPhase.TableHeaderPending,"actual subsequent context leaves pending table");var header=begin.Operation!.PublishedTable!;ulong counter=o.Storage.Tables.LastSourceAccountedAtB0;if(earlyTables){o.Storage.Tables.Dispose();Throws<ObjectDisposedException>(()=>context.Dispose());}o.Dispose();o.Dispose();Check(header.NewStorageReleased&&array.NewStorageReleased&&context.NewDisposed&&o.NewDisposed&&o.NewOwnedBackingBytes==0,"reachable pending context cleanup actually releases every owner");Check(o.Storage.Tables.LastSourceAccountedAtB0==counter&&begin.Operation.Phase==New_ContextArrayPhase.CancelledByNewDisposal,"NEW disposal terminal receipt without counter rollback or fake native cancel");});
  // Private corrupt-state fixtures test gates only, never a public producer or resumed original call.
  foreach(string corruption in new[]{"tag-unknown","tag-observed-zero","tag-nonzero","dependency","table","current","aux","frame","stack","node-last"})Case(()=>{
   using var o=Recovered_ColdStartup.NewCreateCold(10000,b with{MaximumNodeReferenceBytes=0});Check(o.NewRunFixedInitializer()==Phase.GlobalNodeStopped,"real prefix before private fixture");var rows=o.Storage.Tags.ObservedTableAt88!;int at=160;
   if(corruption.StartsWith("tag")){var kinds=(byte[])Field(rows,"_kinds")!;var bytes=(byte[])Field(rows,"_bytes")!;if(corruption=="tag-unknown")kinds[at]=0;else if(corruption=="tag-observed-zero")kinds[at]=(byte)New_TagByteKind.ExplicitObservation;else bytes[at]=1;}
   if(corruption=="dependency")((byte[])Field(o.Context!.ArrayAtE0,"_bytes")!)[8]=1;
   if(corruption=="table")((Array)Field(o.Context!.ArrayAtE0,"_tables")!).SetValue(o.Storage.Tables.RootAt50,0);
   if(corruption=="current")Field(o.Selection.SelectionAtD8,"_value",1);
   if(corruption=="aux")Property(o,"AuxiliaryAtE8",new New_StartupControlWord(1,0));
   if(corruption=="frame")Property(o.Frame,"NewActive",false);
   if(corruption=="stack")Field(o.Storage.Stack,"_position00",default(New_StackPositionObservation));
   if(corruption=="node-last"){Field(o.GlobalTable!,"_firstFree",o.GlobalTable!.NodesAt00!.GetPosition(6));Property(Field(o,"_limits")!,"MaximumNodeReferenceBytes",1024L);}
   var top=o.Storage.Stack.PositionAt00;ulong counter=o.Storage.Tables.LastSourceAccountedAtB0;
   bool result=(bool)typeof(Recovered_ColdStartup).GetMethod("FixedGlobalAtF86223",BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(o,null)!;
   Check(!result&&!o.GlobalPopped&&o.Storage.Stack.PositionAt00==top&&o.Storage.Tables.LastSourceAccountedAtB0==counter,"corrupt gate preserves top/account and refuses pop");
   if(corruption=="node-last")Check(o.GlobalNodeResult?.Outcome==New_TableNodeOutcome.FirstFreeScanUnimplementedAfterKey&&o.GlobalTable!.NodesAt00!.NewObserveStringKey(6).Reference==o.GlobalKey,"actual key prefix before unsupported scan retained");
  });
  Case(()=>{var api=typeof(Recovered_ColdStartup).GetMethods();Check(api.All(m=>m.GetParameters().All(p=>!typeof(Delegate).IsAssignableFrom(p.ParameterType))),"no arbitrary callback");Check(api.All(m=>!m.Name.Contains("Ready")&&!m.Name.Contains("Setjmp")),"no public ready or fake setjmp");var run=Decode(typeof(Recovered_ColdStartup).GetMethod("NewRunFixedInitializer")!);Check(run.Count(x=>x.Name=="FixedInitializerAtF8e38b")==1,"one fixed concrete body");var global=Decode(typeof(Recovered_ColdStartup).GetMethod("FixedGlobalAtF86223",BindingFlags.NonPublic|BindingFlags.Instance)!);Check(global.FindIndex(x=>x.Name=="get_PositionAt00")<global.FindIndex(x=>x.Name=="NewBeginStringAtF8ed61")&&global.FindIndex(x=>x.Name=="Recovered_WriteClosureAtF8f9bc")<global.FindIndex(x=>x.Name=="Recovered_GlobalPopAtF8626f"),"compiled capture/intern/write/pop order");Check(!global.Any(x=>x.Name=="get_RootAt50"),"no substituted allocation root");var pop=Decode(typeof(Recovered_StackStorageOwner).GetMethod("Recovered_GlobalPopAtF8626f")!);Check(!pop.Any(x=>x.Name is "NewRelease" or "NewReleaseStackTableReferences" or "Recovered_StoreClosureAtF92445"),"pop keeps cell/backing");});
  string output=args.Length==0?"runtime/gs-foundation/lua-cold-startup/acceptance":args[0];Directory.CreateDirectory(output);var opt=new JsonSerializerOptions{WriteIndented=true};File.WriteAllText(Path.Combine(output,"results.json"),JsonSerializer.Serialize(new{scenarios,checks,vectors=vectors.Count,actualNormalStartup=true,managedExceptionPolicy=true,originalSetjmpLongjmpOrLuaExecution=false,vmOrRegistryReady=false,privateCorruptFixtures=true},opt)+"\n");File.WriteAllText(Path.Combine(output,"startup-vectors.json"),JsonSerializer.Serialize(vectors,opt)+"\n");Console.WriteLine($"PASS: {scenarios} scenarios / {checks} checks");
 }
 static List<(OpCode Code,string? Name,Type? Type)> Decode(MethodInfo method){var result=new List<(OpCode,string?,Type?)>();byte[] il=method.GetMethodBody()!.GetILAsByteArray()!;var codes=typeof(OpCodes).GetFields(BindingFlags.Public|BindingFlags.Static).Where(f=>f.FieldType==typeof(OpCode)).Select(f=>(OpCode)f.GetValue(null)!).ToDictionary(c=>unchecked((ushort)c.Value));for(int at=0;at<il.Length;){ushort n=il[at++];if(n==0xfe)n=(ushort)(0xfe00|il[at++]);var code=codes[n];int size=code.OperandType switch{OperandType.InlineNone=>0,OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar=>1,OperandType.InlineVar=>2,OperandType.InlineI8 or OperandType.InlineR=>8,OperandType.InlineSwitch=>4+4*BitConverter.ToInt32(il,at),_=>4};MemberInfo? target=code.OperandType is OperandType.InlineMethod or OperandType.InlineField?method.Module.ResolveMember(BitConverter.ToInt32(il,at)):null;result.Add((code,target?.Name,target?.DeclaringType));at+=size;}return result;}
}

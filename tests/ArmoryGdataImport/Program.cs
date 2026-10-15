using Jianxia2.BusinessScripts;
using System.Collections;
using System.Text;
int checks=0;string resources=args[0];
void Check(bool value,string label){if(!value)throw new Exception("FAIL "+label);checks++;}
void Reject<T>(Action action,string label)where T:Exception{try{action();}catch(T){checks++;return;}throw new Exception("FAIL accepted "+label);}
if(args.Length>1&&args[1]=="--previous-native")
{
    using var previous=new ArmoryWatcherRegistrationScope(resources,()=>1234);
    Check(previous.Inspect().Count==3,"old registration API remains usable");
    Reject<InvalidOperationException>(()=>{using var invalid=new ArmoryWatcherRegistrationScope(resources,()=>1234,new(_=>{},_=>{}));},"new optional API explicitly unavailable");
    Check(previous.Inspect().Count==3,"failed optin does not damage existing owner");
    Console.WriteLine($"PASS {checks} previous native compatibility checks");return;
}
List<string> printed=[],logged=[];
using var scope=new ArmoryWatcherRegistrationScope(resources,()=>1234,new(printed.Add,logged.Add));
var snapshot=scope.InspectGdataImport();
Check(snapshot.RoutedImports==1&&snapshot.TargetFunctions==3,"one actual center route and three actual target functions");
Check(!snapshot.OptionalImportCallbackPresent&&!snapshot.ExportCompleted&&!snapshot.ModuleCompleted,"real absent callback and incomplete export/module boundary");
Check(scope.GdataState=="VerifiedSeedImported"&&!scope.WatchersLoaded&&!scope.ModuleInitializationCompleted,"stage labels");
Check(scope.Inspect().Count==3,"same target retains real three registrations");
Check(printed.Count==0&&logged.Count==0,"loading functions did not run diagnostic logging");
scope.ShowImportedDebugMessage("normal 日志");
Check(printed.SequenceEqual(new[]{"normal 日志"})&&logged.Count==0,"original show_msg calls print, debug disabled skips log");
scope.ShowImportedDebugMessage("debug",true);
Check(printed.SequenceEqual(new[]{"normal 日志","debug"})&&logged.SequenceEqual(new[]{"debug"}),"real show_debug_msg uses hide-print branch and log");
Check(scope.InspectGdataImport().RoutedImports==1,"diagnostic restores debug state, no re-import");
Reject<ArgumentOutOfRangeException>(()=>scope.ShowImportedDebugMessage("bad\0"),"NUL log rejected");
using(var oldMode=new ArmoryWatcherRegistrationScope(resources,()=>2345))
{Check(oldMode.GdataState=="ImportsNotLoaded","existing default unchanged");Reject<InvalidOperationException>(()=>oldMode.InspectGdataImport(),"no default pretend import");}
using(var failLog=new ArmoryWatcherRegistrationScope(resources,()=>3456,new(_=>throw new IOException("sink failed"),logged.Add)))
{
    Reject<InvalidOperationException>(()=>failLog.ShowImportedDebugMessage("must fail",true),"real logging failure propagates");
    Check(failLog.InspectGdataImport().TargetFunctions==3,"diagnostic failure restores mutable debug switch");
}
ArmoryWatcherRegistrationScope? reentrant=null;
using(reentrant=new ArmoryWatcherRegistrationScope(resources,()=>4567,new(_=>reentrant!.Dispose(),logged.Add)))
{
    Reject<InvalidOperationException>(()=>reentrant.ShowImportedDebugMessage("no reentrant close"),"active native call cannot close own VM");
    Check(reentrant.InspectGdataImport().RoutedImports==1,"rejected close leaves actual live VM");
}
Reject<ArgumentNullException>(()=>new ArmoryGdataImportOptions(null!,logged.Add),"mandatory sink");
// Bounded ordinary data policy actually used to encode the fixed gDebug table.
string Text(object? v)=>Encoding.ASCII.GetString(New_GdataDataTree.Serialize(v));
Check(Text("a\"\\\n")=="\"a\\034\\092\\010\"","data escaping");
Check(Text(true)=="\"true\"","original boolean string conversion");
Reject<InvalidDataException>(()=>New_GdataDataTree.Serialize("@function() end"),"arbitrary executable expression");
Reject<InvalidDataException>(()=>New_GdataDataTree.Serialize(double.NaN),"nonfinite number");
var cycle=new Hashtable();cycle["self"]=cycle;
Reject<InvalidDataException>(()=>New_GdataDataTree.Serialize(cycle),"cycle");
var child=new Hashtable{{"x",1}};var shared=new Hashtable{{"a",child},{"b",child}};
Check(Text(shared).Split("[\"x\"]=1").Length==3,"shared subtable copies by text");
Reject<InvalidDataException>(()=>New_GdataDataTree.Serialize(new Hashtable{{1,"a"},{1.0,"b"}}),"equivalent Lua keys");
Reject<InvalidDataException>(()=>New_GdataDataTree.Serialize(new string('x',65537)),"data budget");
scope.Dispose();scope.Dispose();
Reject<ObjectDisposedException>(()=>scope.InspectGdataImport(),"retired VM import receipt");
Reject<ObjectDisposedException>(()=>scope.ShowImportedDebugMessage("stale"),"retired VM invocation");
Console.WriteLine($"PASS {checks} actual dual-VM Gdata import checks; verified seed, real step2, no Fire/export completion");

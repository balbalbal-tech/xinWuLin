using Jianxia2.BusinessScripts;
int checks=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
void Reject(Action call,string name){try{call();throw new Exception(name);}catch(InvalidOperationException){checks++;}}
string dir=args[0];
if(args.Contains("--previous-native"))
{
    using var old=new IsolatePreExportScope(dir,()=>1472381896);var s=old.Inspect();
    Check(s.GDebugExportCompleted&&!s.ExportGraphCompleted,"old bounded owner");Check(s.Statistics.Total==1&&s.Watches.Count==9,"old real callbacks");
    Reject(old.ImportVerifiedGDebug,"old owner cannot upgrade/replay");Console.WriteLine($"PASS {checks} previous-native checks");return;
}
using(var bounded=new IsolatePreExportScope(dir,()=>1472381896))
{
    Check(!bounded.Inspect().ExportGraphCompleted,"bounded unchanged");Reject(bounded.ImportVerifiedGDebug,"no in-place upgrade");
    Check(bounded.Inspect().Statistics.Total==1,"rejected upgrade no Fire");
}
using var scope=IsolatePreExportScope.CreateFullExport(dir,()=>1472381896);
var a=scope.Inspect();var p=scope.InspectImports();
var stages=scope.InspectModuleStages();Check(stages.RegistrationAttempts==4&&stages.InitializationReturns==4&&!stages.OriginalAllStepsFinished,"actual attempt/normal-return counts, not full init");
var list=scope.InspectModuleList();Check(list.Count==4,"actual center four-entry list");Check(list.Select(x=>x.Priority).SequenceEqual(new[]{9999,1,1,1}),"source priority order");Check(list.Select(x=>x.Id).SequenceEqual(new[]{1,2,3,4}),"source assigned IDs");Check(list.Select(x=>x.Vm).SequenceEqual(a.Receipts.Select(x=>x.Vm)),"exact VM ownership");Check(list.Select(x=>x.Path).SequenceEqual(a.Receipts.Select(x=>x.ModulePath)),"stable source tie order");
Check(a.Receipts.Count==4&&a.Watches.Count==9,"four live VMs/actual watches");Check(a.ExportGraphCompleted&&!a.ModulesCompleted,"full three-key export only");
Check(p.Exports.Count==4&&p.Exports.Select(x=>x.Step).SequenceEqual([1,1,1,1]),"four actual step1");
Check(p.ExportedKeys.SequenceEqual(new[]{"gDebug","gInherit","gVal2String"}),"actual unordered key set");
Check(a.Statistics.Total==3&&a.Statistics.Filtered==3,"three real native filtered calls");
Check(p.FullStep1Completed&&!p.ImportsCompleted&&!p.Faulted,"step1 stage");
Check(p.Exports.Select(x=>x.Vm).SequenceEqual(a.Receipts.Select(x=>x.Vm)),"same VM generations");
Check(p.Exports.All(x=>x.Owner==a.Receipts[0].Owner),"same owner");
scope.ImportVerifiedGDebug();var b=scope.Inspect();var q=scope.InspectImports();
Check(q.Imports.Count==4&&q.ImportsCompleted&&!q.Faulted,"four actual step2");
Check(q.Imports.Select(x=>x.Vm).SequenceEqual(p.Exports.Select(x=>x.Vm)),"same VM import");
Check(q.Imports.Select(x=>x.ModulePath).SequenceEqual(p.Exports.Select(x=>x.ModulePath)),"same original paths");
Check(q.Imports.All(x=>x.Step==2&&x.ImportedKey=="gDebug"),"exact original forced key");
Check(b.GDebugExpression==a.GDebugExpression&&b.AccessCode==a.AccessCode,"same actual exported storage");
Check(b.Statistics==a.Statistics,"imports did not Fire");Check(scope.InspectModuleStages()==stages,"step2 is not initial registration completion");Check(b.Watches.Count==9&&b.Counts["event_gdata_change"]==0,"no invented watch");
Check(!q.ModulesCompleted&&!b.ModulesCompleted,"phase3 remains pending");Reject(scope.ImportVerifiedGDebug,"repeat step2 rejected");
scope.Dispose();scope.Dispose();Reject(()=>scope.InspectModuleList(),"retired list refused");Reject(()=>scope.InspectModuleStages(),"retired stage owner refused");try{scope.InspectImports();throw new Exception("stale imports accepted");}catch(ObjectDisposedException){checks++;}
Console.WriteLine($"PASS {checks} actual full-export/step2 checks");

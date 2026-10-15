using Jianxia2.BusinessScripts;
using Jianxia2.Gs.EventCenterStatistics;
int checks=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
string resources=args[0],temporary=args[1];Directory.CreateDirectory(temporary);
int reads=0;long Clock(){reads++;return DateTimeOffset.UtcNow.ToUnixTimeSeconds();}
using var scope=IsolatePreExportScope.CreateForFirstThreeModuleCompletion(resources,Clock);
var logs=new List<IsolateDiagnosticLog>();var snapshots=new List<EventCenterStatisticsSnapshot>();
long Log(IsolateDiagnosticLog row){logs.Add(row);return 1;}
try{scope.RunFiveHourDiagnostics(resources,Log,snapshots.Add);throw new Exception("phase bypass");}catch(InvalidOperationException){checks++;}
scope.ImportVerifiedGDebug();
using var host=new IsolatePhase3Host(Path.Combine(resources,"isolate_online_time.txt"),Path.Combine(temporary,Guid.NewGuid().ToString()),_=>{},(_,_,_)=>{},Clock,TimeZoneInfo.Local);
scope.CompleteFirstThreeModules(host);
var before=scope.Inspect();var list=scope.InspectModuleList();int beforeReads=reads;
var first=scope.RunFiveHourDiagnostics(resources,Log,snapshots.Add);
Check(first.DispatchAttempts==1&&first.TargetErrors==0,"real existing watcher dispatch");
Check(first.ShowEventCalls==1&&first.ShowIsolateCalls==1,"real base handler show order");
Check(reads==beforeReads+1,"one fresh GetTime in original show");
Check(logs.Count(x=>x.Kind=="gs-log")>=6&&logs.Where(x=>x.Kind=="gs-log").All(x=>x.Level==0x01000006),"original reached gs log metadata");
Check(logs.Count(x=>x.Kind=="print")==6,"four actual list rows plus original headings");
Check(snapshots.Count==1&&snapshots[0].Total==before.Statistics.Total,"native statistics logged before outer completion");
Check(first.Statistics.Total==before.Statistics.Total+1&&first.Statistics.Filtered==before.Statistics.Filtered,"native unfiltered completion");
Check(scope.Inspect().Receipts.SequenceEqual(before.Receipts),"same actual four VM identities");
Check(scope.InspectModuleList().SequenceEqual(list),"same actual ordered list");
Check(!scope.InspectCompletion().ModulesCompleted,"general initialization remains closed");
Check(scope.InspectModuleStages().OriginalAllStepsFinished==false,"original finish remains zero");
var failed=scope.RunFiveHourDiagnostics(resources,row=>row.Kind=="target-error"?1:throw new IOException("diagnostic log fixture"),snapshots.Add);
Check(failed.DispatchAttempts==1&&failed.TargetErrors==1,"target error retained after dispatch attempt");
Check(failed.ShowIsolateCalls==0,"failed first show prevents second target statement");
var restored=scope.RunFiveHourDiagnostics(resources,Log,snapshots.Add);
Check(restored.TargetErrors==0&&restored.ShowIsolateCalls==1,"active and nested stack restored after target error");
scope.Dispose();try{scope.RunFiveHourDiagnostics(resources,Log,snapshots.Add);throw new Exception("retired diagnostic");}catch(ObjectDisposedException){checks++;}
Console.WriteLine($"PASS {checks} actual same-center diagnostic checks");

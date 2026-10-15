using Jianxia2.BusinessScripts;
using Jianxia2.Gs.EventCenterStatistics;
using System.Text;
int checks=0;void Check(bool b,string name){if(!b)throw new Exception(name);checks++;}
string directory=args[0];
if(args.Contains("--previous-native"))
{
    using var definitions=new PlayerEventDefinitions(directory,()=>1472381896);Check(definitions.Inspect().Count==43,"old API");
    try{using var missing=new IsolatePreExportScope(directory,()=>1472381896);throw new Exception("new symbol should be optional");}catch(EntryPointNotFoundException){checks++;}
    Console.WriteLine($"PASS {checks} old-native compatibility checks");return;
}
using var scope=new IsolatePreExportScope(directory,()=>1472381896);var s=scope.Inspect();
Check(s.Receipts.Count==4,"four actual receipts");Check(s.Receipts.Select(x=>x.Owner).Distinct().Count()==1,"same owner");Check(s.Receipts.Select(x=>x.Vm).Distinct().Count()==4,"four persistent VMs");
Check(s.Receipts.All(x=>x.Phase=="PreStep1Registration"),"exact phase");Check(s.Watches.Count==9,"actual watch callbacks");
Check(s.Counts["event_player_login"]==4,"login four");Check(s.Counts["event_player_new_day_check"]==4,"new day four");Check(s.Counts["event_daily_clear"]==1,"daily one");Check(s.Counts["event_gdata_change"]==0,"actual zero Gdata watch");
Check(s.Watches.Single(x=>x.Event=="event_daily_clear").Parameter=="daily","actual string parameter");
Check(s.Watches.Single(x=>x.Event=="event_daily_clear").Vm==s.Receipts[3].Vm,"oldSys callback owner");
Check(s.Statistics.Total==1&&s.Statistics.Filtered==1&&s.Statistics.TotalMinusFiltered==0,"original filtered native prefix");
Check(s.AccessCode==RecoveredString2Hash.Compute(Encoding.ASCII.GetBytes("1")).ToString(System.Globalization.CultureInfo.InvariantCulture),"real module access hash");
Check(s.GDebugExpression.Contains("function")&&s.GDebugExpression.Contains("enableDebug"),"actual original exported expression");
Check(s.GDebugExportCompleted&&!s.ExportGraphCompleted&&!s.ModulesCompleted,"bounded completion");
Check(scope.Inspect().Statistics==s.Statistics,"inspection no Fire");
using(var another=new IsolatePreExportScope(directory,()=>1472381897)){var t=another.Inspect();Check(t.Receipts[0].Owner!=s.Receipts[0].Owner&&t.Receipts.All(x=>s.Receipts.All(y=>x.Vm!=y.Vm)),"separate VM generations");}
scope.Dispose();scope.Dispose();try{scope.Inspect();throw new Exception("retired owner accepted");}catch(ObjectDisposedException){checks++;}
Console.WriteLine($"PASS {checks} actual four-VM pre-export checks");

using Jianxia2.BusinessHost.ConfiguredWorld;
int checks=0;
void Check(bool value,string name){checks++;if(!value)throw new Exception(name);}
foreach(long due in new long[]{0,1,800,315_360_000_000,long.MaxValue-251})
{
 if(due>0){Check(!NewFieldWindupImpactWindow.CanImpact(due-1,due),"early poll cannot impact");Check(!NewFieldWindupImpactWindow.IsExpired(due-1,due),"early poll retains intent");}
 foreach(long lateness in new long[]{0,1,249,250,251})
 {
  bool allowed=lateness<=250;
  Check(NewFieldWindupImpactWindow.CanImpact(due+lateness,due)==allowed,"inclusive impact deadline");
  Check(NewFieldWindupImpactWindow.IsExpired(due+lateness,due)==!allowed,"expiry agrees with impact");
 }
}
Check(NewFieldWindupImpactWindow.CanImpact(long.MaxValue,long.MaxValue),"maximum equal timestamp");
Check(NewFieldWindupImpactWindow.IsExpired(long.MaxValue,0),"large positive elapsed never wraps");
Check(!NewFieldWindupImpactWindow.IsExpired(0,long.MaxValue),"far future remains early");
Check(NewFieldWindupImpactWindow.IsExpired(long.MaxValue,long.MinValue),"full signed elapsed never wraps into tolerance");
Check(NewFieldWindupImpactWindow.CanImpact(long.MinValue,long.MinValue),"minimum equal timestamp arithmetic");
string source=File.ReadAllText("server-business/Online/FieldAi/NewMapScopedFieldAiController.WindupImpact.cs");
Check(source.Contains("if(now<intent.Due)return false;"),"controller retains harmless early poll");
Check(source.Contains("if(!NewFieldWindupImpactWindow.CanImpact(now,intent.Due)||"),"impact uses production window");
Check(source.Contains("windups.Where(x=>NewFieldWindupImpactWindow.IsExpired(now,x.Value.Due))"),"tick expiry uses same window");
Check(source.IndexOf("windups.Remove(intent.Start.EntityId); // Every due attempt",StringComparison.Ordinal)<source.IndexOf("if(!NewFieldWindupImpactWindow.CanImpact",StringComparison.Ordinal),"due attempt still consumes once before eligibility");
Check(source.Contains("!ContactEligible(slot,frame,now)"),"current contact remains authoritative");
Console.WriteLine($"PASS {checks} temporal policy and static controller wiring checks");

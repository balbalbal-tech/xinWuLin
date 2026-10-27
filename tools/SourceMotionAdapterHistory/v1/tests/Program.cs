using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
int n=0;void Check(bool x,string s){if(!x)throw new Exception(s);n++;}
var scope=new NewWorldCombatMotionScope(1,1,new string('a',32));var request=new NewConfiguredCombatAttack(1,1,1,1,1,1,1);var before=new NewConfiguredCombatHealthRow(1,1,1,1,100,100);var result=new NewConfiguredCombatResult(1,1,1,1,"Committed",1,new string('b',64));
NewConfiguredCombatHealthRow[] Rows(int hp=80)=>Enumerable.Range(1,210).Select(i=>new NewConfiguredCombatHealthRow((uint)i,1,1,i==1?2:1,i==1?hp:100,100)).ToArray();
NewWorldCombatMotionState Setup(){var s=new NewWorldCombatMotionState();s.Bind(scope);Check(s.ObserveIssued(scope,request,before,0),"issued");return s;}
var p=Setup();Check(p.ObserveCompleteHealth(scope,1,Rows()) is null,"hp alone");Check(p.ObserveResult(scope,result),"result accepted");Check(p.ObserveCompleteHealth(scope,1,Rows().Take(32).ToArray()) is null,"partial");var c=p.ObserveCompleteHealth(scope,1,Rows());Check(c?.TargetMotion==NewWorldCombatTargetMotion.Hurt&&c.ServerHp==80,"hurt");Check(p.ObserveCompleteHealth(scope,1,Rows()) is null,"single cue");Check(!p.ObserveIssued(scope,request,before,0),"sequence replay");
p=Setup();p.ObserveResult(scope,result);Check(p.ObserveCompleteHealth(scope,1,Rows(0))?.TargetMotion==NewWorldCombatTargetMotion.Death,"death only hp0");
foreach(string code in new[]{"Rejected","Unknown","host_session_closed"}){p=Setup();Check(!p.ObserveResult(scope,result with{Code=code}),code);Check(p.ObserveCompleteHealth(scope,1,Rows()) is null,"reject no animation");}
foreach(var bad in new[]{result with{Version=2},result with{MapEpoch=2},result with{WorldRevision=2},result with{CombatRevision=0},result with{CombatCheckpoint=""}}){p=Setup();Check(!p.ObserveResult(scope,bad),"bad result");Check(p.ObserveCompleteHealth(scope,1,Rows()) is null,"bad no animation");}
p=Setup();Check(!p.ObserveResult(scope,result with{RequestSequence=2}),"foreign sequence");Check(p.ObserveResult(scope,result),"matching survives foreign");Check(p.ObserveCompleteHealth(scope,1,Rows()) is not null,"matching cue");
foreach(var row in new[]{before with{TargetRevision=2},before with{Hp=101,TargetRevision=2},before with{Generation=2,LifeId=2,Hp=80,TargetRevision=2},before with{LifeId=2,Hp=80,TargetRevision=2},before with{Hp=80},before with{Hp=-1,TargetRevision=2},before with{MaxHp=200,Hp=80,TargetRevision=2}}){p=Setup();p.ObserveResult(scope,result);var rs=Rows();rs[0]=row;Check(p.ObserveCompleteHealth(scope,1,rs) is null,"contradictory lifecycle");}
p=Setup();p.ObserveResult(scope,result);Check(p.ObserveCompleteHealth(scope,2,Rows()) is null,"superseded revision");
p=Setup();p.ObserveResult(scope,result);p.Cancel();Check(p.ObserveCompleteHealth(scope,1,Rows()) is null,"cancel");
p=Setup();p.ObserveResult(scope,result);Check(p.ObserveCompleteHealth(scope with{ConnectionGeneration=2},1,Rows()) is null,"old connection");
p=Setup();p.ObserveResult(scope,result);Check(!p.ObserveResult(scope,result),"duplicate retires");Check(p.ObserveCompleteHealth(scope,1,Rows()) is null,"duplicate no animation");
p=Setup();p.Clear();p.Bind(scope with{MapEpoch=2});Check(p.ObserveCompleteHealth(scope,1,Rows()) is null,"map reset");
Console.WriteLine($"PASS {n} source-motion receipt/lifecycle checks; no engine claim");

var data=Jianxia2.Client.SkillVisual.Unarmed.UnarmedSourceData.Parse(File.ReadAllBytes("new-world-combat-source-motion-20261026/overlay/client/SkillVisual/NewWorldCombat/Source/unarmed-m1.json"));
Check(data.Tracks.Count==123,"actual parser tracks");int changed=0;
foreach(var t in data.Tracks){foreach(var curve in t.Components){var samples=new[]{0d,.1,.3,.5,.8,1,1.0666667}.Select(curve.Sample).ToArray();Check(samples.All(double.IsFinite),"finite original Hermite");if(samples.Max()-samples.Min()>1e-5)changed++;}}
Check(changed>30,"actual dynamic original scalar curves");Console.WriteLine($"PASS {n} total, original sampler {changed} dynamic scalar curves; offline not engine");

foreach(var pair in new[]{(request with{EntityId=0},before with{EntityId=0}),(request with{Generation=0},before with{Generation=0,LifeId=0}),(request with{TargetRevision=0},before with{TargetRevision=0}),(request,before with{Hp=101})}){var bad=new NewWorldCombatMotionState();bad.Bind(scope);Check(!bad.ObserveIssued(scope,pair.Item1,pair.Item2,0),"malformed issued row");}
Console.WriteLine($"PASS final {n} pure assertions");

var corpse=new NewWorldCorpseWindow();corpse.Begin(1,1);Check(corpse.Advance(1,true,.2),"corpse first frame");bool baseVisible=false;var show=corpse.Advance(1,true,0);Check(!baseVisible&&show,"unrelated fullHP cannot hide same-life corpse");Check(corpse.Advance(1,true,.7),"corpse still budget");Check(!corpse.Advance(1,true,.11),"corpse expiry");corpse.Begin(1,1);Check(!corpse.Advance(2,false,.1),"respawn old window cancels");Check(!corpse.Active,"no old timer");corpse.Begin(1,1);corpse.Clear();Check(!corpse.Advance(1,true,0),"cancel corpse");foreach(double bad in new[]{-1,double.NaN,double.PositiveInfinity}){corpse.Begin(1,1);Check(!corpse.Advance(1,true,bad),"bad frame fail closed");}
Console.WriteLine($"PASS final {n} pure assertions including unrelated-fullHP corpse-window regression");

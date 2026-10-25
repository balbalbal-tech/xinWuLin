using System.Text.Json;
using Jianxia2.BusinessHost.StarterStory;
int checks=0;void Check(bool ok){checks++;if(!ok)throw new Exception("integration pure check "+checks);}
var rows=JsonSerializer.SerializeToElement(Enumerable.Range(1,3).Select(id=>new{cells=new[]{id.ToString(),"Lv",id.ToString(),"","","","","","",""}}));
StarterStoryConditionRules Compile(string accept,string finish="",bool enabled=false)=>StarterStoryConditionRules.Compile(accept,finish,rows,enabled);
bool denied=false;try{Compile("1|2");}catch(InvalidDataException e){denied=e.Message=="starter_condition_domain";}Check(denied);
var conjunction=Compile("1&2","3");var optedConjunction=Compile("1&2","3",true);
Check(conjunction.AcceptExpression is null&&conjunction.FinishExpression is null&&optedConjunction.AcceptExpression is null&&optedConjunction.FinishExpression is null);
Check(JsonSerializer.Serialize(new{conjunction.Accept,conjunction.Finish})==JsonSerializer.Serialize(new{optedConjunction.Accept,optedConjunction.Finish}));
for(int mask=0;mask<8;mask++)
{
 bool a=(mask&1)!=0,b=(mask&2)!=0,c=(mask&4)!=0;bool Truth(StarterStoryCondition x)=>x.SourceId==1?a:x.SourceId==2?b:c;
 var rule=Compile("1|2&3","1|(2&3)",true);Check(rule.Evaluate(false,Truth)==((a||b)&&c));Check(rule.Evaluate(true,Truth)==(a||(b&&c)));
 Check(conjunction.Evaluate(false,Truth)==(a&&b));Check(conjunction.Evaluate(true,Truth)==c);
}
// The actual evaluator's context path and callback/replay path must select identical branches.
var context=new StarterStoryConditionContext(2,(_,_)=>false,()=>false,()=>false,_=>false,_=>false,_=>false);
var mixed=Compile("1|2&3","",true);Check(mixed.Evaluate(false,context)==mixed.Evaluate(false,x=>context.Level>=x.Value));
// Equipment proof visitation model: unvisited OR branch never contributes a receipt.
var equipmentRows=JsonSerializer.SerializeToElement(new[]{new{cells=new[]{"1","Lv","1","","","","","","",""}},new{cells=new[]{"2","Equip","2","0","0","1","","","",""}}});
var equipment=StarterStoryConditionRules.Compile("1|2","2|1",equipmentRows,true);var proofs=new List<int>();
bool Leaf(StarterStoryCondition x){if(x.Kind==StarterStoryConditionKind.SourceEquipment){proofs.Add(x.SourceId);return true;}return true;}
Check(equipment.Evaluate(false,Leaf));Check(proofs.Count==0);Check(equipment.Evaluate(true,Leaf));Check(proofs.SequenceEqual(new[]{2}));
// Unsupported leaf on the right is not hidden by the left branch.
var badRows=JsonSerializer.SerializeToElement(new[]{new{cells=new[]{"1","Lv","1","","","","","","",""}},new{cells=new[]{"2","Killer","x","1","","","","","",""}}});
denied=false;try{StarterStoryConditionRules.Compile("1|2","",badRows,true);}catch(InvalidDataException){denied=true;}Check(denied);
foreach(var bad in new[]{"1|999","1||2","1|1","(1|2","1)"}){denied=false;try{Compile(bad,"",true);}catch(InvalidDataException){denied=true;}Check(denied);}
Check(Compile("","",true).Evaluate(false,_=>throw new Exception("empty")));
Check(new TaskRuntimeBindings().ConditionExpressionsEnabled==false);
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,scope="pure phase compiler/evaluator and synthetic proof visitation; no task or receipt execution"}));

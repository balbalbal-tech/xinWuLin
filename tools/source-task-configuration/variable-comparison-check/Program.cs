using System.Text.Json;
using Jianxia2.BusinessHost.StarterStory;
int checks=0;
void Check(bool ok){checks++;if(!ok)throw new Exception("pure predicate check "+checks);}
StarterStoryCondition Rule(string mode,string key="3378",string value="0")=>StarterStoryConditionRules.Compile("5497","",JsonSerializer.SerializeToElement(new[]{new{cells=new[]{"5497","Tv",key,value,mode,"","","","",""}}})).Accept.Single();
var gt=Rule("2");Check(gt.Kind==StarterStoryConditionKind.TaskVariableGreaterThan&&gt.Key==3378&&gt.Value==0);
Check(Rule("1").Kind==StarterStoryConditionKind.TaskVariableEquals);
StarterStoryConditionContext Context(Func<int,int,bool>? compare=null)=>new(1,(_,_)=>false,()=>false,()=>false,_=>false,_=>false,_=>false,compare);
Check(!StarterStoryConditionEvaluator.All(new[]{gt},Context()));
foreach(long current in new[]{long.MinValue,-1L,0L,1L,long.MaxValue})
 Check(StarterStoryConditionEvaluator.All(new[]{gt},Context((key,value)=>current>value))==(current>0));
Check(!StarterStoryConditionEvaluator.All(new[]{gt},Context((key,value)=>new Dictionary<int,long>().TryGetValue(key,out var actual)&&actual>value)));
Check(!StarterStoryConditionEvaluator.All(new[]{gt},Context((key,value)=>new Dictionary<int,long>().GetValueOrDefault(key)>value)));
foreach(string mode in new[]{"0","3","4","5","6","02","+2"," 2","2 "})
{bool denied=false;try{Rule(mode);}catch(InvalidDataException e){denied=e.Message=="starter_condition_domain";}Check(denied);}
foreach(string key in new[]{"3358","3379","03378","+3378"})
{bool denied=false;try{Rule("2",key);}catch(InvalidDataException e){denied=e.Message=="starter_condition_domain";}Check(denied);}
Check(Rule("2","3359").Kind==StarterStoryConditionKind.TaskVariableGreaterThan);
Check((int)StarterStoryConditionKind.PlayerSex==6);
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,scope="pure source compilation and immutable predicate dispatch only; no server, task execution, receipt replay or gameplay"}));

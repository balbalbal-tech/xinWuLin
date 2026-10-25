using System.Text.Json;
using Jianxia2.BusinessHost.StarterStory;
int checks=0;void Check(bool ok){checks++;if(!ok)throw new Exception("Tv comparator check "+checks);}
StarterStoryCondition Rule(string mode,string key="3378",string threshold="0")=>StarterStoryConditionRules.Compile("1","",JsonSerializer.SerializeToElement(new[]{new{cells=new[]{"1","Tv",key,threshold,mode,"","","","",""}}})).Accept.Single();
foreach(long actual in new[]{long.MinValue,-1L,0L,1L,int.MaxValue,long.MaxValue})
 foreach(int threshold in new[]{0,1,int.MaxValue})
 {
  bool[] expected={actual==threshold,actual>threshold,actual>=threshold,actual<threshold,actual<=threshold,actual!=threshold};
  for(int mode=1;mode<=6;mode++)Check(GsTaskVariableComparison.Matches(actual,threshold,mode)==expected[mode-1]);
 }
foreach(int mode in new[]{-1,0,7,int.MaxValue})Check(!GsTaskVariableComparison.Matches(1,0,mode));
StarterStoryConditionContext Context(Func<int,int,int,bool>? compare=null)=>new(1,(_,_)=>false,()=>false,()=>false,_=>false,_=>false,_=>false,null,compare);
for(int mode=1;mode<=6;mode++)
{
 var rule=Rule(mode.ToString());Check(GsTaskVariableComparison.Mode(rule)==mode);
 Check(mode<=2?rule.Comparison==0:rule.Kind==StarterStoryConditionKind.TaskVariableComparison&&rule.Comparison==mode);
 var missing=new Dictionary<int,long>();
 Check(!StarterStoryConditionEvaluator.One(rule,Context((key,value,op)=>missing.TryGetValue(key,out long actual)&&GsTaskVariableComparison.Matches(actual,value,op))));
 Check(StarterStoryConditionEvaluator.One(rule,Context((key,value,op)=>GsTaskVariableComparison.Matches(missing.GetValueOrDefault(key),value,op)))==GsTaskVariableComparison.Matches(0,0,mode));
 Check(StarterStoryConditionEvaluator.One(rule,Context((key,value,op)=>GsTaskVariableComparison.Matches(1,value,op)))==GsTaskVariableComparison.Matches(1,0,mode));
 if(mode>=3)Check(!StarterStoryConditionEvaluator.One(rule,Context()));
}
string old=JsonSerializer.Serialize(new[]{Rule("1"),Rule("2")});
Check(old=="[{\"SourceId\":1,\"Kind\":1,\"Key\":3378,\"Value\":0,\"Item\":null},{\"SourceId\":1,\"Kind\":7,\"Key\":3378,\"Value\":0,\"Item\":null}]");
for(int mode=3;mode<=6;mode++)Check(JsonSerializer.Serialize(Rule(mode.ToString())).Contains("\"Comparison\":"+mode));
foreach(string bad in new[]{"0","7","03","+3"," 3","3 ","-1","2147483648"}){bool denied=false;try{Rule(bad);}catch(InvalidDataException e){denied=e.Message=="starter_condition_domain";}Check(denied);}
foreach(string key in new[]{"3358","3379","03359","+3359"}){bool denied=false;try{Rule("5",key);}catch(InvalidDataException){denied=true;}Check(denied);}
// Original physical row255/source304 is3359<=20. No task or save is executed.
var source=Rule("5","3359","20");Check(GsTaskVariableComparison.Matches(20,source.Value,GsTaskVariableComparison.Mode(source)));Check(!GsTaskVariableComparison.Matches(21,source.Value,GsTaskVariableComparison.Mode(source)));
Check(GsTaskVariableComparison.Mode(new(1,StarterStoryConditionKind.TaskVariableComparison,Comparison:2))==0);
Check((int)StarterStoryConditionKind.TaskVariableGreaterThan==7);
var original304=StarterStoryConditionRules.Compile("304","",JsonSerializer.SerializeToElement(new[]{new{cells=new[]{"304","Tv","3359","20","5","","","","",""}}})).Accept.Single();
Check(original304.SourceId==304&&original304.Key==3359);Check(GsTaskVariableComparison.Mode(original304)==5);
var legacyContext=new StarterStoryConditionContext(1,(_,_)=>true,()=>false,()=>false,_=>false,_=>false,_=>false,(_,_)=>true);
Check(StarterStoryConditionEvaluator.One(Rule("1"),legacyContext));Check(StarterStoryConditionEvaluator.One(Rule("2"),legacyContext));
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,oldRules=old,scope="pure comparison/source compiler/context only; no task/replay/gameplay"}));

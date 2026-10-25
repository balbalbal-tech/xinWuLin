using System.Text.Json;
using Jianxia2.BusinessHost.StarterStory;
int checks=0;void Check(bool ok){checks++;if(!ok)throw new Exception("check "+checks);}
var definitions=Enumerable.Range(1,33).ToDictionary(id=>id,id=>StarterStoryConditionRules.Compile(id.ToString(),"",JsonSerializer.SerializeToElement(new[]{new{cells=new[]{id.ToString(),"Lv","1","","","","","","",""}}})).Accept.Single());
GsTaskBooleanExpression Compile(string? text)=>GsTaskBooleanExpression.Compile(text,definitions);
var expressions=new[]{"1|2&3","1&2|3","1|(2&3)","(1|2)&3","(1&2)|3","1&(2|3)","((1))"};
for(int mask=0;mask<8;mask++)
{
 bool a=(mask&1)!=0,b=(mask&2)!=0,c=(mask&4)!=0;
 bool[] expected={(a||b)&&c,(a&&b)||c,a||(b&&c),(a||b)&&c,(a&&b)||c,a&&(b||c),a};
 for(int i=0;i<expressions.Length;i++)Check(Compile(expressions[i]).Evaluate(x=>x.SourceId==1?a:x.SourceId==2?b:c)==expected[i]);
}
var visits=new List<int>();bool Visit(StarterStoryCondition c){visits.Add(c.SourceId);return c.SourceId==1;}
Check(!Compile("1|2&3").Evaluate(Visit));Check(visits.SequenceEqual(new[]{1,3}));visits.Clear();
Check(Compile("1|(2&3)").Evaluate(Visit));Check(visits.SequenceEqual(new[]{1}));visits.Clear();
Check(Compile("1|2").Evaluate(c=>c.SourceId==1?true:throw new Exception("unvisited")));
Check(!Compile("1&2").Evaluate(c=>c.SourceId==1?false:throw new Exception("unvisited")));
bool threw=false;try{Compile("1").Evaluate(_=>throw new InvalidOperationException("leaf failure"));}catch(InvalidOperationException){threw=true;}Check(threw);
Check(Compile("").Evaluate(_=>throw new Exception("empty visited")));
Check(Compile("1|2").ReferencedConditions.Select(x=>x.SourceId).SequenceEqual(new[]{1,2}));
void Denied(string? source){bool bad=false;try{Compile(source);}catch(InvalidDataException){bad=true;}Check(bad);}
foreach(string? source in new string?[]{null," ","1 ","+1","01","0","2147483648","-1","１","1||2","1&&2","1&","|1","()","(1","1)","1(2)","1 2","1;2","1+2","1 or 2","true","1|999","1|1",new string('1',513),new string('(',17)+"1"+new string(')',17),string.Join('&',Enumerable.Range(1,33))})Denied(source);
Check(Compile(new string('(',16)+"1"+new string(')',16)).Evaluate(_=>true));
Check(Compile(string.Join('&',Enumerable.Range(1,32))).ReferencedConditions.Count==32);
var captured=Compile("1");definitions[1]=definitions[1] with{Value=99};Check(captured.Evaluate(c=>c.Value==1));
var invalid=new Dictionary<int,StarterStoryCondition>{{1,new(1,(StarterStoryConditionKind)999)}};
bool invalidDenied=false;try{GsTaskBooleanExpression.Compile("1",invalid);}catch(InvalidDataException){invalidDenied=true;}Check(invalidDenied);
invalid[1]=new(2,StarterStoryConditionKind.MinimumLevel);invalidDenied=false;try{GsTaskBooleanExpression.Compile("1",invalid);}catch(InvalidDataException){invalidDenied=true;}Check(invalidDenied);
// Pinned source example300|301 references completed task266/267; only synthetic state supplied.
var pair=StarterStoryConditionRules.Compile("300&301","",JsonSerializer.SerializeToElement(new[]{new{cells=new[]{"300","TaskID","266","1","","","","","",""}},new{cells=new[]{"301","TaskID","267","1","","","","","",""}}}));
var sourceTree=GsTaskBooleanExpression.Compile("300|301",pair.Accept.ToDictionary(x=>x.SourceId));
Check(sourceTree.Evaluate(x=>x.Key==266));Check(sourceTree.Evaluate(x=>x.Key==267));Check(!sourceTree.Evaluate(_=>false));
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,scope="pure semantic compiler and synthetic boolean leaves; no task activation or gameplay"}));

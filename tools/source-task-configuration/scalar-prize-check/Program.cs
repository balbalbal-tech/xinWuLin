using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.StarterStory;

if(args.Length!=2)throw new ArgumentException("Expected StarterStory/Resources and output JSON paths");
string root=Path.GetFullPath(args[0]);
byte[] Read(string p)=>File.ReadAllBytes(Path.Combine(root,"original",p));
var main=Read("settings/gtask/gtask_main.txt");var prize=Read("settings/gtask/gtask_prize.txt");
var head=Read("script/task/global_task/gtask_head.lua");var global=Read("script/lib/globalfunctions.lua");
var catalog=StarterStoryCatalog.Load(root).SourceAdmission!;
var source=GsTaskScalarPrizeSourceIndex.Pinned(main,prize,head,global,catalog.Tables["prize"]);
int checks=0;void Check(bool v,string label){checks++;if(!v)throw new Exception(label);}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(InvalidDataException){rejected=true;}Check(rejected,label);}
Check(source.Declarations.Count==95 && source.Tasks.Count==1272,"complete pinned cohort");
Check(source.Declarations.Count(d=>d.ArgumentStatus==GsTaskScalarArgumentStatus.LiteralNonnegativeInt32)==94,"94 literal declarations retained");
Check(source.Declarations.Count(d=>d.ArgumentStatus==GsTaskScalarArgumentStatus.LevelExpressionUnevaluated)==1,"one unevaluated Lv expression");
Check(source.Declarations.GroupBy(d=>d.Kind).ToDictionary(g=>g.Key,g=>g.Count()).OrderBy(x=>x.Key).SequenceEqual(new Dictionary<string,int>{{"Exp",67},{"Money",20},{"Score",6},{"YinQuan",1},{"Activity",1}}.OrderBy(x=>x.Key)),"five exact kind counts");
var scalarRefs=source.Tasks.SelectMany(t=>t.Expressions.SelectMany(e=>e.References.Where(r=>r.ScalarDeclarations.Count>0).Select(r=>new {task=t.MainRow,expression=e,reference=r}))).ToArray();
Check(scalarRefs.Length==1401 && scalarRefs.All(r=>r.expression.SourceColumn==8) && scalarRefs.Select(r=>r.task.PhysicalLine).Distinct().Count()==1176,"1401 finish lexical occurrences in1176 mains");
Check(scalarRefs.Select(r=>r.reference.Identity).Distinct().Count()==1401,"occurrence identities distinct");
Check(source.FindPrize(193).Single().RawArgument=="Lv*Lv*Lv" && source.FindPrize(193).Single().LiteralAmount is null && source.FindPrize(193).Single().ConditionalCalls.Single().LiteralSatisfiesSourceGuard is null,"Lv cube not evaluated or defaulted");
Check(scalarRefs.Count(r=>r.reference.SourceReference.SourceId==193)==13,"13 unevaluated expression references");
var activity=source.FindPrize(1115).Single();
Check(activity.LiteralAmount==15 && activity.SourceBehavior==GsTaskScalarSourceBehavior.NoActiveGrantCall && activity.ConditionalCalls.Count==0,"Activity literal is not a grant request");
Check(scalarRefs.Count(r=>r.reference.SourceReference.SourceId==1115)==10,"10 no-grant references retained");
var yin=source.FindPrize(9078).Single();
Check(yin.Kind=="YinQuan" && yin.SourceHelperSelector=="YinJuan" && yin.ConditionalCalls.Single().Callee=="ModifyYinJuan" && yin.ConditionalCalls[0].TrailingLiteralArguments.SequenceEqual(new[]{1}),"exact source spelling and fixed extra argument");
foreach(var d in source.Declarations)
{
 Check(!d.RuntimeEnabled&&!d.TransactionAuthority&&!d.CurrentValuesAvailable,"declaration disabled");
 Check(d.PrizeRow.RawCells.SequenceEqual(catalog.SourceReferences.FindRows("prize",d.PrizeRow.SourceId).Single(r=>r.Line==d.PrizeRow.PhysicalLine).Cells),"exact owned prize row");
 if(d.Kind=="Score")Check(d.ConditionalCalls.Select(c=>c.Callee).SequenceEqual(new[]{"ModifyPlayerCurWeekScore","ModifyTongCurWeekScore"}),"Score two distinct ordered source calls");
 foreach(var call in d.ConditionalCalls)Check(!call.RuntimeEnabled && call.Outcome.Contains("not-awarded"),"call declaration not native outcome");
}
// Check all lexical metadata, including non-scalar prizes and syntax, against the
// existing source index. No branch is evaluated or discarded.
foreach(var task in source.Tasks)
{
 var expected=catalog.SourceReferences.Tasks.Single(t=>t.MainRow.Line==task.MainRow.PhysicalLine);
 foreach(var e in task.Expressions)
 {
  var old=expected.Expressions.Single(x=>x.SourceColumn==e.SourceColumn);
  Check(e.RawExpression==old.RawExpression && e.References.Count==old.Tokens.Count,"all lexical positions retained");
  for(int i=0;i<e.References.Count;i++)
  {
   var a=e.References[i].SourceReference;var b=old.Tokens[i];
   Check(a.RawToken==b.RawToken && a.CharacterOffset==b.CharacterOffset && a.CharacterLength==b.CharacterLength && a.Resolution==b.Resolution && a.CandidateRows.Select(r=>r.Line).SequenceEqual(b.CandidateRows.Select(r=>r.Line)),"source reference exact parity");
  }
 }
}
// Existing bounded Exp/Money action compilation used solely as literal metadata
// parity. No award, actor, level, currency, admission expansion or fabricated context.
int adapterParity=0;
foreach(var d in source.Declarations.Where(d=>(d.Kind is "Exp" or "Money") && d.LiteralAmount.HasValue))
{
 var rows=JsonSerializer.SerializeToElement(new[]{new{cells=d.PrizeRow.RawCells}});
 var action=StarterStoryActionRules.Compile("",d.PrizeRow.SourceId.ToString(CultureInfo.InvariantCulture),rows).Finish.Single();
 Check(action.Amount==d.LiteralAmount && action.Kind==(d.Kind=="Exp"?StarterStoryActionKind.Experience:StarterStoryActionKind.Cash),"existing bounded amount adapter metadata parity");adapterParity++;
}
Check(adapterParity==86,"86 existing Exp/Money literal adapters checked without awards");
Check(source.FindPrize(int.MaxValue).Count==0 && source.FindTask(int.MaxValue).Count==0,"scoped missing lookup empty");
foreach(string which in new[]{"main","prize","head","global"})
{
 var bad=(which switch{"main"=>main,"prize"=>prize,"head"=>head,_=>global}).ToArray();bad[0]^=1;
 Reject(()=>GsTaskScalarPrizeSourceIndex.Pinned(which=="main"?bad:main,which=="prize"?bad:prize,which=="head"?bad:head,which=="global"?bad:global,catalog.Tables["prize"]),"exact pin tamper "+which);
}
Reject(()=>GsTaskScalarPrizeSourceIndex.Pinned(main,prize,head,global,catalog.Tables["prize"].Take(1).ToArray()),"filtered rows cannot claim full pinned ownership");
var forged=catalog.Tables["prize"].ToArray();forged[0]=forged[0] with{Origin="NEW-reconstruction-content-not-original-GS"};
Reject(()=>GsTaskScalarPrizeSourceIndex.Pinned(main,prize,head,global,forged),"NEW rows rejected by source ownership");
var cp=CodePagesEncodingProvider.Instance.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback)!;
string Main(int id,string expression)=>string.Join('\t',new[]{"fixture",id.ToString(),"0","n","n","","","",expression,"","","-1","-1",""});
string Prize(int id,string kind,string amount)=>string.Join('\t',new[]{id.ToString(),kind,amount,"","","","","","comment",""});
GsTaskScalarPrizeSourceIndex Fixture(string[] mains,string[] prizes)
{
 var rows=prizes.Select((s,i)=>new GsTaskSourceRow("prize",i+1,int.Parse(s.Split('\t')[0],CultureInfo.InvariantCulture),Array.AsReadOnly(s.Split('\t')),"synthetic-source-fixture")).ToArray();
 return GsTaskScalarPrizeSourceIndex.Fixture(cp.GetBytes(string.Join("\r\n",mains)+"\r\n"),cp.GetBytes(string.Join("\r\n",prizes)+"\r\n"),rows);
}
var duplicate=Fixture(new[]{Main(1,"1&1|9"),Main(1,"")},new[]{Prize(1,"Exp","10"),Prize(1,"Money","20"),Prize(2,"Activity","15")});
Check(duplicate.SyntheticFixture && duplicate.HandlerDocumentSha256 is null && duplicate.HelperDocumentSha256 is null && duplicate.Declarations.All(d=>d.HandlerWindow is null && d.PrizeRow.Origin=="synthetic-source-fixture"),"fixture has no pinned-source provenance");
Check(duplicate.FindTask(1).Count==2 && duplicate.FindPrize(1).Count==2,"duplicate source rows retained without winner");
var references=duplicate.Tasks[0].Expressions[1].References;
Check(references.Count==3 && references[0].ScalarDeclarations.Count==2 && references[1].ScalarDeclarations.Count==2 && references[2].SourceReference.Resolution=="missing-source-row","duplicates and unselected OR branch preserved");
Check(references.Select(r=>r.Identity).Distinct().Count()==3,"repeated occurrences not deduplicated");
foreach(string raw in new[]{"","-1","+1","01"," 1","1.0","2147483648","Lv+1","1;Earn(1)"})
{
 var d=Fixture(new[]{Main(1,"1")},new[]{Prize(1,"Exp",raw)}).Declarations.Single();
 Check(d.ArgumentStatus==GsTaskScalarArgumentStatus.UnsupportedText && d.LiteralAmount is null && d.ConditionalCalls.Single().LiteralAmount is null,"unsupported text never evaluated "+raw);
}
var capped=Fixture(new[]{Main(1,"1")},new[]{Prize(1,"Exp","2147483647")}).Declarations.Single();
Check(capped.LiteralAmount==int.MaxValue && capped.ConditionalCalls.Single().LiteralSatisfiesSourceGuard==false,"source Exp helper guard separate from parsed declaration");
Check(Fixture(new[]{Main(1,"1")},new[]{Prize(1,"Money","0")}).Declarations.Single().LiteralAmount==0,"literal zero source subset not fabricated positive runtime admission");
var malformed=Fixture(new[]{Main(1,"1++2")},new[]{Prize(1,"Exp","10")});
Check(malformed.Tasks[0].Expressions[1].Syntax.Status=="unsupported-or-malformed-syntax-not-admission" && malformed.Tasks[0].Expressions[1].References.Count==2,"malformed expression retained not executed");
var mainCopy=main.ToArray();var prizeCopy=prize.ToArray();var stable=GsTaskScalarPrizeSourceIndex.Pinned(mainCopy,prizeCopy,head,global,catalog.Tables["prize"]);string oldHash=stable.Declarations[0].PrizeRow.RawRowSha256;mainCopy[0]^=1;prizeCopy[0]^=1;
Check(stable.Declarations[0].PrizeRow.RawRowSha256==oldHash,"caller mutation cannot rewrite constructed evidence");
var result=new {status="PASS",checks,adapterParity,source.MainDocumentSha256,source.PrizeDocumentSha256,source.HandlerDocumentSha256,source.HelperDocumentSha256,
 source.AmountDomain,source.DispatchReturnMeaning,source.SyntheticFixture,source.RuntimeEnabled,source.TransactionAuthority,
 declarations=source.Declarations,taskReferences=scalarRefs.Select(x=>new {mainId=x.task.SourceId,mainLine=x.task.PhysicalLine,mainRowSha256=x.task.RawRowSha256,x.expression.Phase,x.expression.SourceColumn,x.expression.RawExpression,syntaxStatus=x.expression.Syntax.Status,x.reference.Ordinal,x.reference.Identity,x.reference.SourceReferenceIdentity,x.reference.SourceReference.RawToken,x.reference.SourceReference.CharacterOffset,x.reference.SourceReference.CharacterLength,x.reference.SourceReference.SourceId,x.reference.SourceReference.Resolution,candidatePrizeLines=x.reference.SourceReference.CandidateRows.Select(r=>r.Line).ToArray(),scalarDeclarationLines=x.reference.ScalarDeclarations.Select(d=>d.PrizeRow.PhysicalLine).ToArray()}).ToArray(),scalarReferenceOccurrences=scalarRefs.Length,referencingMainRows=scalarRefs.Select(r=>r.task.PhysicalLine).Distinct().Count(),
 originalExecuted=false,luaExecuted=false,actorContextFabricated=false,grantsPerformed=false,admissionChanged=false};
File.WriteAllText(args[1],JsonSerializer.Serialize(result,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase,WriteIndented=true,Converters={new JsonStringEnumConverter()}}));
Console.WriteLine(JsonSerializer.Serialize(new{result.status,checks,adapterParity,declarations=95,scalarReferences=scalarRefs.Length}));

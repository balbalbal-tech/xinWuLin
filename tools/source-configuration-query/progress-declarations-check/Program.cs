using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.StarterStory;
if(args.Length!=2)throw new ArgumentException("Expected source Resources and output path");
string root=Path.GetFullPath(args[0]);var catalog=StarterStoryCatalog.Load(root).SourceAdmission!;
var kill=GsKillTriggerCatalog.LoadFile(Path.Combine(root,"source-kill-trigger.v1.json"));
var progress=new GsTaskProgressSourceIndex(catalog.Tables,kill);
int checks=0;void Check(bool v,string m){checks++;if(!v)throw new Exception(m);}
Check(progress.TriggerReferences.Count==512&&progress.KillerConditions.Count==470&&kill.Definitions.Count==800,"complete cohorts");
Check(progress.TriggerReferences.Count(t=>t.Type.Value==0)==482&&progress.TriggerReferences.Count(t=>t.Candidates.Count==1)==464&&progress.TriggerReferences.Count(t=>t.Candidates.Count==2)==18&&progress.TriggerReferences.Count(t=>t.Type.Value is null)==30,"source linkage counts");
Check(progress.TriggerReferences.All(t=>catalog.Tables["prize"].Any(r=>ReferenceEquals(r,t.PrizeRow)))&&progress.KillerConditions.All(t=>catalog.Tables["condition"].Any(r=>ReferenceEquals(r,t.ConditionRow))),"exact ORIGINAL table ownership");
Check(progress.TriggerReferences.Where(t=>t.Candidates.Count>1).All(t=>t.Resolution=="duplicate-kill-definitions-no-selected-winner"),"ambiguity no winner");
Check(progress.TriggerReferences.Where(t=>t.Type.Value is null).All(t=>t.Resolution=="unsupported-trigger-type-text"&&t.Candidates.Count==0),"unsupported names not normalized into type0");
Check(progress.KillerConditions.All(k=>k.RuntimeStatus=="unsupported-runtime-no-name-join-or-kill-receipt"),"Killer declarations not kill evidence");
var links=catalog.SourceReferences.Tasks.SelectMany(t=>t.Expressions.Where(e=>e.SourceColumn is 5 or 6 or 7 or 8).SelectMany(e=>e.Tokens.Select((token,ordinal)=>new{t.MainRow,expression=e,token,ordinal,
 triggers=e.TargetTable=="prize"?token.CandidateRows.SelectMany(row=>progress.TriggerReferences.Where(d=>ReferenceEquals(d.PrizeRow,row))).ToArray():Array.Empty<GsTaskTriggerReference>(),
 killers=e.TargetTable=="condition"?token.CandidateRows.SelectMany(row=>progress.KillerConditions.Where(d=>ReferenceEquals(d.ConditionRow,row))).ToArray():Array.Empty<GsTaskKillerSource>()}))).Where(x=>x.triggers.Length>0||x.killers.Length>0).ToArray();
Check(links.Length==806&&links.Count(x=>x.triggers.Length>0)==417&&links.Count(x=>x.killers.Length>0)==389,"all lexical linked references");
Check(links.Count(x=>x.expression.SourceColumn==7)==416&&links.Count(x=>x.expression.SourceColumn==8)==1&&links.Count(x=>x.expression.SourceColumn==6)==389,"source phases without reachability inference");
var selected=new[]{links.First(x=>x.triggers.Any(t=>t.Candidates.Count==2)).MainRow.Id,
 links.First(x=>x.triggers.Any(t=>t.Candidates.Count==1)).MainRow.Id,
 links.First(x=>x.killers.Length>0).MainRow.Id,links.Single(x=>x.expression.SourceColumn==8).MainRow.Id,
 links.GroupBy(x=>x.MainRow.Id).First(g=>g.Count()>2).Key,261}.Distinct().ToArray();
var cases=selected.Select(id=>new{id,directTasks=catalog.SourceReferences.Tasks.Where(t=>t.MainRow.Id==id).Select(t=>new{
 t.MainRow,expressions=t.Expressions.Where(e=>e.SourceColumn is 5 or 6 or 7 or 8).Select(e=>new{
 e.Phase,e.SourceColumn,e.TargetTable,e.RawExpression,syntax=e.SyntaxTree,references=e.Tokens.Select((token,ordinal)=>new{
 ordinal,sourceReference=token,triggerDeclarations=e.TargetTable=="prize"?token.CandidateRows.SelectMany(row=>progress.TriggerReferences.Where(d=>ReferenceEquals(d.PrizeRow,row))).ToArray():Array.Empty<GsTaskTriggerReference>(),
 killerDeclarations=e.TargetTable=="condition"?token.CandidateRows.SelectMany(row=>progress.KillerConditions.Where(d=>ReferenceEquals(d.ConditionRow,row))).ToArray():Array.Empty<GsTaskKillerSource>(),selectedKillDefinition=(object?)null}).ToArray()}).ToArray()}).ToArray()}).ToArray();
var chosenTrigger=links.First(x=>x.MainRow.Id==selected[0]&&x.triggers.Length>0).triggers[0].PrizeRow;
var chosenKiller=links.First(x=>selected.Contains(x.MainRow.Id)&&x.killers.Length>0).killers[0].ConditionRow;
string[] prizeOverride=chosenTrigger.Cells.ToArray();prizeOverride[2]="9";
string[] conditionOverride=chosenKiller.Cells.ToArray();conditionOverride[2]="fixture-only-no-native-join";conditionOverride[3]="98765";
var shadow=catalog.Tables.ToDictionary(t=>t.Key,t=>t.Value);
shadow["prize"]=catalog.Tables["prize"].Select(r=>ReferenceEquals(r,chosenTrigger)?r with{Cells=Array.AsReadOnly(prizeOverride),Origin="NEW-reconstruction-content-not-original-GS"}:r).ToArray();
shadow["condition"]=catalog.Tables["condition"].Select(r=>ReferenceEquals(r,chosenKiller)?r with{Cells=Array.AsReadOnly(conditionOverride),Origin="NEW-reconstruction-content-not-original-GS"}:r).ToArray();
var changed=new GsTaskProgressSourceIndex(shadow,kill);
Check(changed.TriggerReferences.Single(t=>t.PrizeRow.Id==chosenTrigger.Id).Type.Value==9&&progress.TriggerReferences.Single(t=>t.PrizeRow.Id==chosenTrigger.Id).Type.Value==0,"constructor reflects its table input; ORIGINAL source remains unchanged");
Check(changed.KillerConditions.Single(k=>k.ConditionRow.Id==chosenKiller.Id).TargetName=="fixture-only-no-native-join","metadata-only shadow changes distinguishable");
Check(kill.Find(int.MaxValue).Count==0,"missing within pinned definitions only");
var output=new{status="PASS",checks,cases,triggerDeclarations=progress.TriggerReferences,killerDeclarations=progress.KillerConditions,killDefinitions=kill.Definitions,killSourceRows=kill.SourceRows,
 lexicalLinks=links.Select(x=>new{mainId=x.MainRow.Id,mainLine=x.MainRow.Line,x.expression.Phase,x.expression.SourceColumn,x.expression.RawExpression,x.ordinal,x.token.RawToken,x.token.CharacterOffset,x.token.CharacterLength,x.token.SourceId,
 triggerPrizeLines=x.triggers.Select(t=>t.PrizeRow.Line).ToArray(),killerConditionLines=x.killers.Select(k=>k.ConditionRow.Line).ToArray()}).ToArray(),
 overrideFixture=new{schemaVersion=1,classification="NEW-reconstruction-content-not-original-GS",tables=new{prize=new[]{prizeOverride},condition=new[]{conditionOverride}}},
 runtimeEnabled=false,transactionAuthority=false,currentProgressAvailable=false,sourceExecuted=false,gameplayExecuted=false,fullHostBuilt=false};
File.WriteAllText(args[1],JsonSerializer.Serialize(output,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase,WriteIndented=true,Converters={new JsonStringEnumConverter()}}));
Console.WriteLine(JsonSerializer.Serialize(new{output.status,checks,cases=cases.Length,linkedOccurrences=links.Length}));

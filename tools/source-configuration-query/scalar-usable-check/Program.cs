using Jianxia2.BusinessHost;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.SourceEvidence;
if(args.Length!=2)throw new ArgumentException("Expected repository root and output JSON path");
string root=Path.GetFullPath(args[0]);string resources=Path.Combine(root,"server-business/Online/StarterStory/Resources");
byte[] Read(string p)=>File.ReadAllBytes(Path.Combine(resources,"original",p));
var catalog=StarterStoryCatalog.Load(resources).SourceAdmission!;
var scalar=GsTaskScalarPrizeSourceIndex.Pinned(Read("settings/gtask/gtask_main.txt"),Read("settings/gtask/gtask_prize.txt"),Read("script/task/global_task/gtask_head.lua"),Read("script/lib/globalfunctions.lua"),catalog.Tables["prize"]);
int checks=0;void Check(bool v,string label){checks++;if(!v)throw new Exception(label);}
var selectedIds=new[]{48,944,908,261}.Append(scalar.Tasks.First(t=>t.Expressions.Any(e=>e.References.Any(r=>r.ScalarDeclarations.Any(d=>d.Kind=="Score")))).MainRow.SourceId).Distinct().ToArray();
var task=selectedIds.Select(id=>new {id,direct=scalar.FindTask(id)}).ToArray();
Check(scalar.Declarations.Count==95 && scalar.Declarations.Count(d=>d.LiteralAmount.HasValue)==94,"complete scalar cohort");
Check(task.Any(t=>t.direct.Any(v=>v.Expressions.Any(e=>e.References.Any(r=>r.ScalarDeclarations.Any(d=>d.ArgumentStatus==GsTaskScalarArgumentStatus.LevelExpressionUnevaluated && d.LiteralAmount is null))))),"selected unevaluated level dependency");
Check(task.Any(t=>t.direct.Any(v=>v.Expressions.Any(e=>e.References.Any(r=>r.ScalarDeclarations.Any(d=>d.Kind=="Activity" && d.SourceBehavior==GsTaskScalarSourceBehavior.NoActiveGrantCall && d.ConditionalCalls.Count==0))))),"selected Activity no-grant");
Check(task.All(t=>t.direct.All(v=>!v.RuntimeEnabled&&!v.TransactionAuthority)),"task no runtime authority");
var evidence=SourceNativeItemUsableInitialWriteConfiguration.Current;
Check(ReferenceEquals(evidence.Declarations,SourceNativeItemTemplateKeyConfiguration.Current),"exact item native owner");
Check(evidence.Rows.Count==477 && evidence.ExcludedGenre2Declarations.Count==3,"477/3 domains distinct");
var keys=new List<SourceDropItemTuple>{new(1,0,32),new(1,0,422),new(1,0,43),new(1,0,46),new(1,0,49),new(2,0,417),new(2,0,418),new(2,0,419),new(0,0,1)};
foreach(string value in new[]{"","-1","1"})keys.Add(evidence.Rows.First(r=>r.Fields[2].RawText==value).Declaration.ParsedInt32Tuple!.Value);
var item=keys.Distinct().Select(key=>{
 SourceNativeItemStoredKey? stored=key.Genre<=255&&key.Detail<=255&&key.Particular<=65535?new((byte)key.Genre,(byte)key.Detail,(ushort)key.Particular):null;
 var parsed=evidence.Declarations.FindParsedDeclarations(key);var storedRows=stored.HasValue?evidence.Declarations.FindStoredDeclarations(stored.Value):Array.Empty<SourceNativeItemTemplateKeyRow>();
 var writes=evidence.FindParsedDeclarations(key);var storedWrites=stored.HasValue?evidence.FindStoredDeclarations(stored.Value):Array.Empty<SourceNativeItemUsableInitialWriteRow>();
 Check(writes.All(w=>ReferenceEquals(w,evidence.ForDeclaration(w.Declaration))&&w.Declaration.ParsedInt32Tuple!.Value.Genre==1),"only owned genre1 projection");
 Check(writes.All(w=>!w.RuntimeEnabled&&w.LaterFinalState==SourceNativeItemUnprovenOutcome.Unknown),"initial state not final/use effects");
 return new{key,exactParsedInitialWrites=writes,exactRepresentableStoredKey=stored,exactStoredInitialWrites=storedWrites,
   exactParsedDeclarations=parsed,exactStoredDeclarations=storedRows,
   excludedGenre2ParsedDeclarations=parsed.Where(r=>evidence.ExcludedGenre2Declarations.Any(e=>ReferenceEquals(e,r))).ToArray(),
   excludedGenre2StoredDeclarations=storedRows.Where(r=>evidence.ExcludedGenre2Declarations.Any(e=>ReferenceEquals(e,r))).ToArray(),
   canonicalCandidates=SourceItemConfiguration.Current.FindAll(new(key.Genre,key.Detail,key.Particular))};
}).ToArray();
foreach(var excluded in evidence.ExcludedGenre2Declarations)
{
 bool rejected=false;try{_=evidence.ForDeclaration(excluded);}catch(InvalidDataException){rejected=true;}Check(rejected,"excluded genre2 not projected");
 var output=item.Single(i=>i.key==excluded.ParsedInt32Tuple!.Value);Check(output.exactParsedInitialWrites.Count==0 && output.excludedGenre2ParsedDeclarations.Length==1,"excluded declaration retained not missing");
}
bool copiedRejected=false;try{_=evidence.ForDeclaration(evidence.Rows[0].Declaration with{});}catch(InvalidDataException){copiedRejected=true;}Check(copiedRejected,"copied row is not exact owner");
Check(item.SelectMany(i=>i.exactParsedInitialWrites).Any(w=>w.Fields[2].RawText=="-1"&&w.Fields[2].InitialWrites[0].StoredBits==65535&&w.ConditionalWrites[0].BranchTaken==true&&w.ConditionalWrites[1].BranchTaken==false&&w.ConditionalWrites[1].WrittenBits is null),"negative low16 not signed-positive second store");
Check(item.SelectMany(i=>i.exactParsedInitialWrites).Any(w=>w.Fields[2].RawText==""&&w.ConditionalWrites[1].PredicateReached==false&&w.ConditionalWrites.All(c=>c.WrittenBits is null)),"blank source skips predicates/stores, not zero stores");
// Only the five existing pure configuration selections: do not invoke use/effects.
var selection=ConfiguredConsumableCatalog.Registry;
var full=GsFullItemCatalog.LoadCanonical(ConfiguredCombatTestItemCatalog.Embedded("ConfiguredEquipment.SourceTables"),ConfiguredCombatTestItemCatalog.CanonicalSourceManifestSha256,SourceItemConfiguration.Current.Document,SourceItemConfiguration.TrustedRawSha256);
var actual=ConfiguredConsumableCatalog.VerifySources(selection,full);
string hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new{selection,actual})))).ToLowerInvariant();
using var baseline=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"docs/item-configuration/native-usable-initial-write/stable-output-baseline.json")));
Check(actual.Count==5&&actual.SequenceEqual(selection.Definitions),"five existing actual configuration consumer selections");
Check(selection.Identity==baseline.RootElement.GetProperty("ConsumableSelectionSha256").GetString()&&hash==baseline.RootElement.GetProperty("ConsumableOutputSha256").GetString(),"exact prior consumer configuration bytes");
Check(selection.Entries.Count(e=>e.Profile==ConfiguredConsumableCatalog.Profile)==2&&selection.Entries.Count(e=>e.Profile==ConfiguredConsumableCatalog.NoStateProfile)==3,"two static and three NEW no-state profiles unchanged");
var result=new{status="PASS",checks,task,item,consumables=new{count=actual.Count,selectionIdentity=selection.Identity,outputSha256=hash},runtimeEnabled=false,sourceExecuted=false,gameplayExecuted=false,actorContextFabricated=false,effectAdmissionChanged=false};
File.WriteAllText(args[1],JsonSerializer.Serialize(result,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase,WriteIndented=true,Converters={new JsonStringEnumConverter()}}));
Console.WriteLine(JsonSerializer.Serialize(new{result.status,checks,taskCases=task.Length,itemCases=item.Length}));

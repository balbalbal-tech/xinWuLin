using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessHost.SourceItems;

// Config-only diagnostic executable. The production compiler is reused unchanged.
// No service, player, inventory, adapter, receipt, store, Lua or original executable.
if (args.Length != 2) throw new ArgumentException("Expected StarterStory/Resources and report JSON paths");
int checks=0;
void Check(bool condition,string label) { checks++;if(!condition)throw new Exception("FAIL "+label); }
void Reject(Action action,string label) { try { action(); } catch(InvalidDataException) { checks++;return; } throw new Exception("FAIL expected rejection: "+label); }
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
var encoding=CodePagesEncodingProvider.Instance.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback)!;
byte[] mainBytes=File.ReadAllBytes(Path.Combine(args[0],"original/settings/gtask/gtask_main.txt"));
byte[] conditionBytes=File.ReadAllBytes(Path.Combine(args[0],"original/settings/gtask/gtask_condition.txt"));
byte[] headBytes=File.ReadAllBytes(Path.Combine(args[0],"original/script/task/global_task/gtask_head.lua"));
Check(Hash(mainBytes)==GsTaskFinishSourceEvidence.MainSha256,"exact main hash");
Check(Hash(conditionBytes)==GsTaskFinishSourceEvidence.ConditionSha256,"exact condition hash");
Check(Hash(headBytes)=="5a6eca0e91455ccaa047e3aea7362813789d733047ce1d39199bdb455f528026","exact Lua source hash");
GsTaskSourceRow[] Rows(string table,byte[] bytes,int key)=>encoding.GetString(bytes).Replace("\r\n","\n",StringComparison.Ordinal).Split('\n')
    .Select((s,i)=>(Cells:s.Split('\t'),Line:i+1)).Where(r=>r.Cells.Length>key&&r.Cells[key].Length>0&&r.Cells[key].All(char.IsAsciiDigit)&&int.TryParse(r.Cells[key],out _))
    .Select(r=>new GsTaskSourceRow(table,r.Line,int.Parse(r.Cells[key],CultureInfo.InvariantCulture),Array.AsReadOnly(r.Cells),"original-gs-pinned")).ToArray();
var mains=Rows("main",mainBytes,1);var conditions=Rows("condition",conditionBytes,0);
Check(mains.Length==1272&&conditions.Length==1870,"complete numeric corpus counts");
var equipRows=conditions.Where(x=>x.Cells[1]=="Equip").ToArray();
Check(equipRows.Length==1,"one Equip declaration in corpus");
var source=equipRows.Single();
Check(source.Id==7000&&source.Line==1860&&source.Cells.Skip(2).Take(4).SequenceEqual(new[]{"2","0","0","10015"})&&source.Cells.Skip(6).All(x=>x.Length==0),"exact Equip numeric subset and tail");
var usages=mains.SelectMany(m=>new[]{5,6}.SelectMany(col=>Regex.Matches(m.Cells[col],@"[0-9]+").Cast<Match>()
    .Where(match=>int.Parse(match.Value,CultureInfo.InvariantCulture)==source.Id).Select(match=>new{Task=m,Column=col+1,Offset=match.Index}))).ToArray();
Check(usages.Length==1&&usages[0].Task.Id==263&&usages[0].Task.Line==218&&usages[0].Column==7&&usages[0].Offset==0,"one finish reference, no accept reference");
var main=usages.Single().Task;
var evidence=GsTaskFinishSourceEvidence.Pinned(mainBytes,conditionBytes);
var sourceEvidence=evidence.Bind(source);var mainEvidence=evidence.Bind(main);
Check(sourceEvidence.RawRowSha256=="04deadf920feda99fd9f1f016ec137f36805b4859a3fb948f30fa6254b30baa7","exact Equip raw-row hash");
JsonElement JsonRows(IEnumerable<GsTaskSourceRow> rows)=>JsonSerializer.SerializeToElement(rows.Select(r=>new{line=r.Line,cells=r.Cells}));
var selected=conditions.Where(x=>x.Id is 1 or 7000).ToArray();
var direct=StarterStoryConditionRules.Compile(main.Cells[5],main.Cells[6],JsonRows(selected));
var leaf=direct.Finish.Single();
Check(leaf==new StarterStoryCondition(7000,StarterStoryConditionKind.SourceEquipment,2,Item:new SourceItemKey(0,0,10015)),"existing compiler exact slot and raw tuple");
// The admitted pinned catalog is configuration loading only, not task execution.
var admitted=StarterStoryCatalog.Load(args[0]).Definitions[263];
Check(admitted.Conditions is not null&&admitted.Conditions.Finish.SequenceEqual(direct.Finish)&&admitted.Conditions.Accept.SequenceEqual(direct.Accept),"admitted task263 uses the same compiled source declaration");
var reports=new List<object>();
void Observe(string name,StarterStoryCondition rule,ExplicitReturnedTriple? observation,bool? expected,bool synthetic=false)
{
    bool? actual=Compare(rule,observation);
    Check(actual==expected,name);
    int visits=0;
    if(actual is {} known)
    {
        var context=new StarterStoryConditionContext(0,(_,_)=>throw new Exception("unexpected variable"),()=>throw new Exception("unexpected route"),
            ()=>throw new Exception("unexpected previous task"),_=>throw new Exception("unexpected task"),_=>throw new Exception("unexpected sex"),
            c=>{visits++;Check(c==rule,"dispatcher preserves compiled leaf");return Compare(c,observation)!.Value;});
        Check(StarterStoryConditionEvaluator.One(rule,context)==known&&visits==1,"existing dispatcher reaches only supplied-observation comparison");
    }
    else Check(visits==0,"unknown does not enter Boolean dispatcher");
    reports.Add(new{name,syntheticFixture=synthetic,expectedSlot=rule.Key,expectedRawTuple=rule.Item,explicitObservation=observation,result=actual,
        status=actual is null?"unknown-no-matching-explicit-observation":"hypothetical-returned-triple-only",runtimeEnabled=false,transactionAuthority=false});
}
Observe("exact-returned-triple",leaf,new(2,0,0,10015),true);
Observe("genre-mismatch",leaf,new(2,1,0,10015),false);
Observe("detail-mismatch",leaf,new(2,0,1,10015),false);
Observe("particular-mismatch",leaf,new(2,0,0,10014),false);
Observe("explicit-zero-triple-cause-not-distinguished",leaf,new(2,0,0,0),false);
Observe("unavailable-is-not-zero",leaf,null,null);
Observe("other-slot-observation-is-unknown",leaf,new(3,0,0,10015),null);
Observe("maximum-native-return-fields",leaf,new(2,255,255,65535),false);
StarterStoryCondition Fixture(string slot,string genre,string detail,string particular,string tail="")
{
    string[] cells=["7000","Equip",slot,genre,detail,particular,tail,"","",""];
    var rows=JsonSerializer.SerializeToElement(new[]{new{cells}});
    return StarterStoryConditionRules.Compile("","7000",rows).Finish.Single();
}
Observe("synthetic-zero-expected-can-match-zero-fallback",Fixture("2","0","0","0"),new(2,0,0,0),true,true);
Observe("synthetic-query-genre-not-truncated",Fixture("2","256","0","10015"),new(2,0,0,10015),false,true);
Observe("synthetic-query-detail-not-truncated",Fixture("2","0","256","10015"),new(2,0,0,10015),false,true);
Observe("synthetic-query-particular-not-truncated",Fixture("2","0","0","65536"),new(2,0,0,0),false,true);
Observe("synthetic-no-DROP-particular-normalization",Fixture("2","2","1","17"),new(2,2,1,17),true,true);
foreach(string slot in new[]{"","02","2.0","2e0","-1"," 2","12","35","36"})
    Reject(()=>Fixture(slot,"0","0","10015"),"existing compiler canonical/narrow-slot boundary: "+slot);
foreach(string token in new[]{"","00","0.0","-1"," 0","1000001"})
    Reject(()=>Fixture("2",token,"0","10015"),"existing compiler raw-query boundary: "+token);
Reject(()=>Fixture("2","0","0","10015","1"),"existing nonempty-tail rejection");
Reject(()=>StarterStoryConditionRules.Compile("","7000",JsonRows(new[]{source,source})),"ambiguous duplicate source ID");
var output=new{schema="source-task-equip-contract/v1",sourceRevision=StarterStoryCatalog.SourceCommit,checks,numericMainRows=mains.Length,numericConditionRows=conditions.Length,
    equipRows=equipRows.Length,acceptReferences=0,finishReferences=usages.Length,mainRow=mainEvidence,conditionRow=sourceEvidence,compiledCondition=leaf,
    admittedTask263MappingMatches=true,observations=reports,productionChanges=false,liveBindingsChanged=false,originalExecuted=false,
    limits=new[]{"Comparison exists only inside this diagnostic executable; no new production predicate or source wrapper.",
        "Missing observations stay unknown; numeric (0,0,0) does not identify empty equipment versus invalid context or lookup failure.",
        "Compiler retains canonical integer slots0..11. Native wrapper range is0..35 AFTER Lua numeric conversion and Int32 truncation; this is not a strict native integer-input gate.",
        "Original tonumber(slot) then slot==empty-string quirk is preserved as evidence, not fixed or emulated.",
        "Ordinary and mobile live adapters retain their separate pinned-identity/catalog/history gates; this check does not execute them."}};
File.WriteAllText(args[1],JsonSerializer.Serialize(output,new JsonSerializerOptions{WriteIndented=true})+"\n");
Console.WriteLine($"PASS {checks} config-only checks; Equip7000 -> task263; exact compiled mapping; no production changes");

// Tool-local immutable observation. Caller supplies the actual returned triple;
// no acquisition callback or default/empty/failed-inventory inference exists.
static bool? Compare(StarterStoryCondition rule,ExplicitReturnedTriple? supplied) =>
    rule.Kind!=StarterStoryConditionKind.SourceEquipment||rule.Item is not {} raw||supplied is null||supplied.RequestedSlot!=rule.Key?null:
    raw.Genre==supplied.Genre&&raw.Detail==supplied.Detail&&raw.Particular==supplied.Particular;
internal sealed record ExplicitReturnedTriple(int RequestedSlot,byte Genre,byte Detail,ushort Particular);

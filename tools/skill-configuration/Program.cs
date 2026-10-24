using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Shared.SourceSkills;
if(args.Length==1&&args[0]=="--verify-embedded")
{
 var actual=SourceSkillConfiguration.Current;
 if(actual.Coverage is null||actual.Skills.Count!=2895)throw new InvalidDataException("actual_embedded_consumer_missing");
 ParameterIntegrity.Verify(actual.Coverage);
 Console.WriteLine(JsonSerializer.Serialize(new{status="ACTUAL_CATALOG_CONSUMER_SCHEMA_PASS",rows=actual.Skills.Count,coverageRows=actual.Coverage.Document.GetProperty("skills").GetArrayLength(),positiveNumericReferenceCandidates=actual.Coverage.Relations.PositiveReferenceCount,learnListDeclaredEdges=actual.Coverage.Relations.LearnListDeclaredEdgeCount,unresolvedNumericCandidates=actual.Coverage.Relations.UnresolvedNumericReferences.Count,runtimeAdmissionChanged=false}));return;
}
if(args.Length!=2)throw new ArgumentException("Usage: SkillConfiguration <repository-root> <new-output-json>");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[1]);
if(File.Exists(output))throw new IOException("output_must_be_new");
string master="server-business/Online/ActiveSkills/Resources/source-skill-catalog-v1.json",learn="server-business/Online/CombatTest/CombatTestCatalog.Generated.cs",cost="config/runtime-skill-costs.json",rawPath="config/runtime-skill-sources/native/skills.txt";
byte[] Read(string p)=>File.ReadAllBytes(Path.Combine(root,p));
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
byte[] masterBytes=Read(master),learnBytes=Read(learn),costBytes=Read(cost),raw=Read(rawPath);
if(Hash(masterBytes)!="500bf4019dc2dc8783d72b8ea2cbe0d3cf8c72684e020284eda6ebdd942353be"||Hash(learnBytes)!="a579455b88e25ad6b0dad9de6f7ec9f524d56a08027f4038a770fc5e6ac625a0")throw new InvalidDataException("pinned_configuration_input_changed_requires_review");
using var masterJson=JsonDocument.Parse(masterBytes);var source=masterJson.RootElement.GetProperty("source");if(Hash(raw)!=source.GetProperty("sha256").GetString())throw new InvalidDataException("raw_table_pin");
using var stream=new MemoryStream(masterBytes);var catalog=SourceSkillConfiguration.Load(stream);var all=catalog.Skills.OrderBy(x=>x.SourceSkillId).ToArray();var ids=all.Select(x=>x.SourceSkillId).ToHashSet();
var learnRows=CombatTestCatalog.Skills.ToDictionary(x=>x.SkillId);if(all.Length!=2895||learnRows.Count!=1245||learnRows.Keys.Any(id=>!ids.Contains(id)))throw new InvalidDataException("coverage_input_domain");
// Preserve byte-level original line provenance, no decoding/reencoding approximation.
var rawLines=new List<byte[]>();int start=0;for(int i=0;i<=raw.Length;i++)if(i==raw.Length||raw[i]==10){int length=i-start;if(length>0&&raw[i-1]==13)length--;rawLines.Add(raw.AsSpan(start,length).ToArray());start=i+1;}
foreach(var r in all)if(r.SourceLine>rawLines.Count||Hash(rawLines[r.SourceLine-1])!=r.RawRowSha256)throw new InvalidDataException("raw_source_row_mismatch");
using var costs=JsonDocument.Parse(costBytes);var costRows=costs.RootElement.GetProperty("rows").EnumerateArray().Select(x=>x.Clone()).ToArray();
foreach(var r in costRows){int id=r.GetProperty("sourceSkillId").GetInt32();var s=catalog.Require(id);if(r.GetProperty("tableLine").GetInt32()!=s.SourceLine||r.GetProperty("tableLineSha256").GetString()!=s.RawRowSha256||r.GetProperty("level").GetInt32()<1||r.GetProperty("level").GetInt32()>s.MaxLevel)throw new InvalidDataException("cost_source_identity");}
string[] relationColumns=["FormerSkillID","FollowingSkillID","NextSkillID","SubSkill1ID","SubSkill2ID"];
var relations=relationColumns.Select(name=>(name,index:Array.IndexOf(catalog.Columns.ToArray(),name))).ToArray();
var grouped=new Dictionary<string,string[]>{["identity"]=["ID","Name","MaxLevel","Faction","Route","Series","ExtraSeries"],["conditions"]=["Type","Style1","Style2","DamageType","TargetType","WeaponLimit","HorseLimit","MoveType","CastInCity","CastInLeftKey","UseAR","SpecialStateLimit"],["effects"]=["Retrusive","PoisonFlag","PoisonSeries","UseRange","EffectRadius","BurstTime","BurstSpeed","AnkyloseTime","AnkyloseSpeed","DefaultAttrib1","DefaultValue1","DefaultAttrib2","DefaultValue2","DefaultAttrib3","DefaultValue3","DefaultAttrib4","DefaultValue4","PersistTimeEnhanceCoefficient","PersistTimeUpperLimitSec"],["scripts"]=["LvlSetScript","LevelUpScript"],["relations"]=relationColumns,["relationParameters"]=["FollowingSkillBurstMode","FollowingSkillTargetType","NextSkillWaitTime"],["missilePresentation"]=["MissleID","MissleWaitTime","MisslesForm","MissleReferenceFrame","MissleGenerateOrder","MissleRelativePosType","MissleGenerateData","MissleClientOnly","MissleStopWhenMove","ValidObject","MissleNum"]};
var skills=all.Select(s=>new{
 sourceSkillId=s.SourceSkillId,s.Name,s.MaxLevel,s.SourceLine,s.RawRowSha256,
 learnListClassification=learnRows.TryGetValue(s.SourceSkillId,out var l)?l.Classification:"not-in-generated-learn-list",
 learnListDerivedSourceIds=l?.DerivedIds??[],
 fieldSemantics="raw-preserved-not-executed",
 fields=s.Cells.Select((v,i)=>new{columnIndex=i,raw=v}),
 relations=relations.Select(e=>{string value=s.Cells[e.index];int? target=int.TryParse(value,out int id)&&id>0?id:null;return new{kind=e.name,columnIndex=e.index,raw=value,targetSourceSkillId=target,resolution=target.HasValue?(ids.Contains(target.Value)?"resolved-source-row":"unresolved-source-id"):"empty-or-uninterpreted-raw",executionSemantics="unsupported-until-separately-admitted"};}),
 costs=new{status=costRows.Any(x=>x.GetProperty("sourceSkillId").GetInt32()==s.SourceSkillId)?"existing-bounded-configured-levels-only":"unsupported-no-configured-cost-record",configuredLevels=costRows.Where(x=>x.GetProperty("sourceSkillId").GetInt32()==s.SourceSkillId),missingLevels="unsupported-not-zero-not-inferred",levelScript=s.LevelScript,levelUpScript=s.LevelUpScript},
 unsupportedSemantics=new[]{"generic-level-script-evaluation","generic-target-condition-execution","generic-effect-and-state-algebra","relation-trigger-and-timing-runtime","all-level-cost-closure","full-renderer-capability"},
 runtimeAuthorization="none-granted-by-this-document"
}).ToArray();
var doc=new{schemaVersion=1,authority=SkillConfigurationCoverage.Authority,runtimeAdmissionChanged=false,source=source.Clone(),inputs=new[]{new{path=master,sha256=Hash(masterBytes)},new{path=learn,sha256=Hash(learnBytes)},new{path=cost,sha256=Hash(costBytes)},new{path=rawPath,sha256=Hash(raw)}},columns=catalog.Columns,fieldGroups=grouped.ToDictionary(x=>x.Key,x=>x.Value.Select(n=>Array.IndexOf(catalog.Columns.ToArray(),n)).ToArray()),blankColumnsPreservedByIndex=true,coverage=new{masterRows=all.Length,learnListRows=learnRows.Count,rootCandidates=learnRows.Values.Count(x=>x.Classification=="root-candidate"),derivedStages=learnRows.Values.Count(x=>x.Classification=="derived-stage"),configuredCostRecords=costRows.Length,rawSourceRowsVerified=all.Length},executionScope="existing-six-Type1-primary-L1-and-five-primary-visual-lane-unchanged-not-whole-game-total",skills};
var options=new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase};byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(doc,options);
using var checkStream=new MemoryStream(bytes);var imported=SkillConfigurationCoverage.Load(checkStream,SHA256.HashData(bytes));foreach(var s in all)if(imported.Require(s.SourceSkillId).GetProperty("rawRowSha256").GetString()!=s.RawRowSha256)throw new InvalidDataException("import_roundtrip");
Directory.CreateDirectory(Path.GetDirectoryName(output)!);
if(output.EndsWith(".gz",StringComparison.Ordinal)){using var encoded=new MemoryStream();using(var gzip=new System.IO.Compression.GZipStream(encoded,System.IO.Compression.CompressionLevel.SmallestSize,true))gzip.Write(bytes);var payload=encoded.ToArray();if(payload.Length>2*1024*1024||payload[3]!=0||payload.AsSpan(4,4).ToArray().Any(x=>x!=0))throw new InvalidDataException("gzip_budget_or_nondeterministic_header");payload[9]=255;File.WriteAllBytes(output,payload);}
else File.WriteAllBytes(output,bytes);
Console.WriteLine(JsonSerializer.Serialize(new{status="CONFIGURATION_SCHEMA_INTEGRITY_PASS_NOT_FUNCTIONAL_TEST",masterRows=all.Length,learnListRows=learnRows.Count,rootCandidates=learnRows.Values.Count(x=>x.Classification=="root-candidate"),derivedStages=learnRows.Values.Count(x=>x.Classification=="derived-stage"),configuredCostRecords=costRows.Length,sourceRowHashesVerified=all.Length,configurationImportedRows=all.Length,sha256=Hash(bytes),bytes=bytes.Length,runtimeAdmissionChanged=false,functionalRegressionExecuted=false},options));


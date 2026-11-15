using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.Shared.SourceSkills;
// Data-only import: no cast, grant, learn, execution, visual or default-mode authorization.
public sealed class SkillConfigurationCoverage
{
 public const string Authority="source-config-coverage-only-not-runtime-admission";
 public JsonElement Document {get;}
 public string DocumentSha256 {get;}
 public bool? SourceAuditMatches {get;}
 public SkillConfigurationRelations Relations {get;}
 public SkillConfigurationParameters Parameters {get;}
 private readonly IReadOnlyDictionary<int,JsonElement> rows;
 private SkillConfigurationCoverage(JsonElement document,string identity,bool? auditMatches){DocumentSha256=identity;SourceAuditMatches=auditMatches;Relations=SkillConfigurationRelations.Build(document);Parameters=SkillConfigurationParameters.Build(document);Document=document;rows=document.GetProperty("skills").EnumerateArray().ToDictionary(x=>x.GetProperty("sourceSkillId").GetInt32());}
 public JsonElement Require(int sourceSkillId)=>rows.TryGetValue(sourceSkillId,out var row)?row:throw new KeyNotFoundException("source_skill_not_configured");
 public static SkillConfigurationCoverage Load(Stream input,ReadOnlySpan<byte> trustedDocumentSha256=default)
 {
  if(!trustedDocumentSha256.IsEmpty&&trustedDocumentSha256.Length!=32)throw new InvalidDataException("skill_configuration_pin_required");
  using var memory=new MemoryStream();byte[] buffer=new byte[8192];int n;
  while((n=input.Read(buffer))>0){if(memory.Length+n>16*1024*1024)throw new InvalidDataException("skill_configuration_budget");memory.Write(buffer,0,n);}
  // Optional historical digest is a non-blocking audit comparison only.
  var bytes=memory.ToArray();var digest=SHA256.HashData(bytes);
  bool? auditMatches=trustedDocumentSha256.IsEmpty?null:CryptographicOperations.FixedTimeEquals(digest,trustedDocumentSha256);
  using var parsed=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=32,AllowTrailingCommas=false,CommentHandling=JsonCommentHandling.Disallow});var d=parsed.RootElement;
  if(d.GetProperty("schemaVersion").GetInt32()!=1||d.GetProperty("authority").GetString()!=Authority||d.GetProperty("runtimeAdmissionChanged").GetBoolean())throw new InvalidDataException("skill_configuration_authority");
  var rows=d.GetProperty("skills");var ids=new HashSet<int>();int learn=0,roots=0,derived=0;
  foreach(var r in rows.EnumerateArray())
  {
   int id=r.GetProperty("sourceSkillId").GetInt32();if(id<=0||!ids.Add(id)||r.GetProperty("sourceLine").GetInt32()<2||!Hex(r.GetProperty("rawRowSha256").GetString(),64)||r.GetProperty("runtimeAuthorization").GetString()!="none-granted-by-this-document")throw new InvalidDataException("skill_configuration_row");
   string classification=r.GetProperty("learnListClassification").GetString()??"";
   if(classification=="root-candidate"){learn++;roots++;}else if(classification=="derived-stage"){learn++;derived++;}else if(classification!="not-in-generated-learn-list")throw new InvalidDataException("skill_configuration_classification");
   if(r.GetProperty("fieldSemantics").GetString()!="raw-preserved-not-executed"||r.GetProperty("unsupportedSemantics").GetArrayLength()==0)throw new InvalidDataException("skill_configuration_unknowns_required");
   var positions=new HashSet<int>();foreach(var f in r.GetProperty("fields").EnumerateArray())if(!positions.Add(f.GetProperty("columnIndex").GetInt32())||f.GetProperty("raw").ValueKind!=JsonValueKind.String)throw new InvalidDataException("skill_configuration_fields");
   if(positions.Count!=61||positions.Min()!=0||positions.Max()!=60)throw new InvalidDataException("skill_configuration_field_coverage");
  }
  var c=d.GetProperty("coverage");if(ids.Count!=c.GetProperty("masterRows").GetInt32()||learn!=c.GetProperty("learnListRows").GetInt32()||roots!=c.GetProperty("rootCandidates").GetInt32()||derived!=c.GetProperty("derivedStages").GetInt32())throw new InvalidDataException("skill_configuration_counts");
  foreach(var r in rows.EnumerateArray())foreach(var e in r.GetProperty("relations").EnumerateArray())
  {
   var target=e.GetProperty("targetSourceSkillId");string state=e.GetProperty("resolution").GetString()??"";
   if(target.ValueKind==JsonValueKind.Number){int id=target.GetInt32();if(id<=0||state!=(ids.Contains(id)?"resolved-source-row":"unresolved-source-id"))throw new InvalidDataException("skill_configuration_relation");}
   else if(target.ValueKind!=JsonValueKind.Null||state!="empty-or-uninterpreted-raw")throw new InvalidDataException("skill_configuration_relation_raw");
  }
  return new(d.Clone(),Convert.ToHexString(digest),auditMatches);
 }
 static bool Hex(string? value,int size)=>value?.Length==size&&value.All(char.IsAsciiHexDigit);
}


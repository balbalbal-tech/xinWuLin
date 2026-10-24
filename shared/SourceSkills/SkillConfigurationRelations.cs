using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.Json;
namespace Jianxia2.Shared.SourceSkills;
// Raw, source-declared relationships. A numeric candidate is not an execution edge or a cast grant.
public sealed record SkillSourceReference(int SourceSkillId,string Field,string Raw,int? CandidateTargetSourceSkillId,bool TargetRowExists);
public sealed record SkillRelationNode(int SourceSkillId,string LearnListClassification,IReadOnlyList<int> LearnListDeclaredDerivedIds,IReadOnlyList<int> LearnListDeclaredParentIds,IReadOnlyList<SkillSourceReference> Outgoing,IReadOnlyList<SkillSourceReference> Incoming);
public sealed class SkillConfigurationRelations
{
 private readonly IReadOnlyDictionary<int,SkillRelationNode> nodes;
 public IReadOnlyCollection<SkillRelationNode> Nodes {get;}
 public IReadOnlyList<SkillSourceReference> UnresolvedNumericReferences {get;}
 public int PositiveReferenceCount {get;}
 public int LearnListDeclaredEdgeCount {get;}
 private SkillConfigurationRelations(Dictionary<int,SkillRelationNode> nodes,List<SkillSourceReference> unresolved,int references,int learnEdges)
 {this.nodes=new ReadOnlyDictionary<int,SkillRelationNode>(nodes);Nodes=Array.AsReadOnly(nodes.Values.OrderBy(x=>x.SourceSkillId).ToArray());UnresolvedNumericReferences=Array.AsReadOnly(unresolved.ToArray());PositiveReferenceCount=references;LearnListDeclaredEdgeCount=learnEdges;}
 public SkillRelationNode Require(int sourceSkillId)=>nodes.TryGetValue(sourceSkillId,out var node)?node:throw new KeyNotFoundException("skill_relation_source_unknown");
 public IReadOnlyList<int> DeclaredRootCandidatesFor(int sourceSkillId)=>Array.AsReadOnly(Require(sourceSkillId).LearnListDeclaredParentIds.Where(id=>Require(id).LearnListClassification=="root-candidate").ToArray());
 internal static SkillConfigurationRelations Build(JsonElement document)
 {
  var rows=document.GetProperty("skills").EnumerateArray().ToDictionary(r=>r.GetProperty("sourceSkillId").GetInt32());
  var columns=document.GetProperty("columns").EnumerateArray().Select(c=>c.GetString()??throw new InvalidDataException("skill_relation_columns")).ToArray();
  string[] kinds=["FormerSkillID","FollowingSkillID","NextSkillID","SubSkill1ID","SubSkill2ID"];
  var outgoing=rows.Keys.ToDictionary(id=>id,_=>new List<SkillSourceReference>());var incoming=rows.Keys.ToDictionary(id=>id,_=>new List<SkillSourceReference>());var parents=rows.Keys.ToDictionary(id=>id,_=>new HashSet<int>());var derived=rows.Keys.ToDictionary(id=>id,_=>new int[0]);var unresolved=new List<SkillSourceReference>();int edges=0,learnEdges=0;
  foreach(var (id,row) in rows)
  {
   var fields=row.GetProperty("fields").EnumerateArray().ToDictionary(f=>f.GetProperty("columnIndex").GetInt32(),f=>f.GetProperty("raw").GetString());var seen=new HashSet<string>(StringComparer.Ordinal);
   foreach(var e in row.GetProperty("relations").EnumerateArray())
   {
    string kind=e.GetProperty("kind").GetString()??"",raw=e.GetProperty("raw").GetString()??"";int index=e.GetProperty("columnIndex").GetInt32();
    if(!kinds.Contains(kind,StringComparer.Ordinal)||!seen.Add(kind)||index<0||index>=columns.Length||columns[index]!=kind||!fields.TryGetValue(index,out string? original)||raw!=original)throw new InvalidDataException("skill_relation_field_source_binding");
    int? candidate=int.TryParse(raw,NumberStyles.Integer,CultureInfo.InvariantCulture,out int parsed)&&parsed>0?parsed:null;var encoded=e.GetProperty("targetSourceSkillId");int? declared=encoded.ValueKind==JsonValueKind.Null?null:encoded.GetInt32();
    if(candidate!=declared||e.GetProperty("executionSemantics").GetString()!="unsupported-until-separately-admitted")throw new InvalidDataException("skill_relation_numeric_candidate_binding");
    var reference=new SkillSourceReference(id,kind,raw,candidate,candidate.HasValue&&rows.ContainsKey(candidate.Value));outgoing[id].Add(reference);
    if(candidate.HasValue){edges++;if(reference.TargetRowExists)incoming[candidate.Value].Add(reference);else unresolved.Add(reference);}
   }
   if(seen.Count!=kinds.Length)throw new InvalidDataException("skill_relation_kind_coverage");
   var children=row.GetProperty("learnListDerivedSourceIds").EnumerateArray().Select(x=>x.GetInt32()).ToArray();
   if(children.Distinct().Count()!=children.Length||children.Any(child=>!rows.ContainsKey(child)))throw new InvalidDataException("skill_learn_relation_integrity");
   derived[id]=children;foreach(int child in children){parents[child].Add(id);learnEdges++;}
  }
  var result=new Dictionary<int,SkillRelationNode>();foreach(var (id,row) in rows)result.Add(id,new(id,row.GetProperty("learnListClassification").GetString()!,Array.AsReadOnly(derived[id]),Array.AsReadOnly(parents[id].OrderBy(x=>x).ToArray()),Array.AsReadOnly(outgoing[id].ToArray()),Array.AsReadOnly(incoming[id].OrderBy(x=>x.SourceSkillId).ThenBy(x=>x.Field,StringComparer.Ordinal).ToArray())));
  return new(result,unresolved,edges,learnEdges);
 }
}

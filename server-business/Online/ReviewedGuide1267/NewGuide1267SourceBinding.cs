using System.Collections.Immutable;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

internal sealed record NewGuide1267Contact(G.NpcIdentity Identity,string Name,double X,double Y,double Z);
internal sealed record NewGuide1267Page(uint GroupId,uint DialogueId,string Text,string TextIdentity);
internal sealed record NewGuide1267BoundTask(G.QuestDefinition Quest,string Title,NewGuide1267Contact Publisher,NewGuide1267Contact Verifier,ImmutableArray<NewGuide1267Page> AcceptancePages);
// Host integration prerequisite only. No session, capability, save or player pose
// is created here. Source positions are NPC positions, never player authority.
internal sealed class NewGuide1267SourceBinding
{
 internal const string Profile="NEW-guide1267-source-binding-only-v1-20261108";
 internal const string NpcArtifactIdentity="320e81ce58726da1cf4b718ab3a8e5444aaa072380bfa288cc6ede4c60120b10";
 internal G.Deployment Deployment{get;}
 internal string Identity{get;}
 internal ImmutableArray<NewGuide1267BoundTask> Tasks{get;}
 private NewGuide1267SourceBinding(G.Deployment deployment,ImmutableArray<NewGuide1267BoundTask> tasks)
 {Deployment=deployment;Tasks=tasks;Identity=G.Policy.Hash(new{Profile,Deployment=deployment.Sha256,NpcArtifactIdentity,Tasks=tasks});}
 internal static NewGuide1267SourceBinding Compile(ReadOnlyMemory<byte> deployment,ReadOnlyMemory<byte> npcGzip)
 {
  if(deployment.Length is <1 or >128*1024 || npcGzip.Length is <1 or >1024*1024)throw Bad("input_budget");
  byte[] owned=deployment.ToArray(),compressed=npcGzip.ToArray();
  if(Hash(compressed)!=NpcArtifactIdentity)throw Bad("original_npc_artifact");
  var d=G.Deployment.Load(owned,G.Policy.HashText(Encoding.UTF8.GetString(owned)),G.ReviewedGuide1267Admission.RegistryIdentity);
  G.ReviewedGuide1267Admission.Require(d);
  using var input=new MemoryStream(compressed,false);using var gzip=new GZipStream(input,CompressionMode.Decompress);using var output=new MemoryStream();byte[] buffer=new byte[32768];int count;
  while((count=gzip.Read(buffer))>0){if(output.Length+count>12*1024*1024)throw Bad("decoded_budget");output.Write(buffer,0,count);}
  using var doc=JsonDocument.Parse(output.ToArray(),new JsonDocumentOptions{MaxDepth=32});
  var npcs=doc.RootElement.GetProperty("npcs").EnumerateArray().ToArray();var result=ImmutableArray.CreateBuilder<NewGuide1267BoundTask>();
  foreach(uint id in d.QuestIds)
  {
   var q=d.Get(id);var (publisher,choice)=Contact(q.Publishers.Single(),"publisher");var (verifier,_)=Contact(q.Verifiers.Single(),"verifier");
   var groups=choice.GetProperty("dialogueGroups").EnumerateArray().Where(x=>S(x,"timing")=="before"&&S(x,"phase")=="Accept"&&x.GetProperty("index").GetInt32()==0).ToArray();
   if(groups.Length!=1||S(groups[0],"status")!="PRESENT"||U(groups[0],"groupId")!=id*1000+100)throw Bad("acceptance_group");
   var pages=ImmutableArray.CreateBuilder<NewGuide1267Page>();var group=groups[0];uint groupId=U(group,"groupId");
   foreach(var line in group.GetProperty("lines").EnumerateArray())
   {
    string text=S(line,"text"),sha=S(line.GetProperty("textSource"),"sha256");uint lineId=U(line,"dialogueId");
    if(lineId!=groupId+(uint)pages.Count||text.Length==0||G.Policy.HashText(text)!=sha||S(line.GetProperty("textSource"),"status")!="PRESENT"||new[]{"type","who","keep","param"}.Any(k=>line.GetProperty(k).GetInt32()!=0))throw Bad("ordinary_source_page");
    pages.Add(new(groupId,lineId,text,sha));
   }
   if(pages.Count!=(id==1267?4:id==1268?2:1))throw Bad("exact_page_count");
   result.Add(new(q,S(choice,"label"),publisher,verifier,pages.ToImmutable()));
   (NewGuide1267Contact,JsonElement) Contact(G.NpcIdentity identity,string role)
   {
    var matches=npcs.Where(n=>n.GetProperty("entityId").GetInt64()==identity.EntityId).ToArray();if(matches.Length!=1)throw Bad("unique_npc");var n=matches[0];
    if(identity!=new G.NpcIdentity(n.GetProperty("entityId").GetInt64(),U(n,"spawnId"),U(n,"prototypeId"),U(n,"mapId"),S(n,"sourceRecordSha256")))throw Bad("npc_source_identity");
    var choices=n.GetProperty("choices").EnumerateArray().Where(c=>S(c,"kind")=="Quest"&&U(c,"sourceId")==id&&S(c,"role")==role).ToArray();
    if(choices.Length!=1||S(choices[0],"key")!=$"quest:{id}:{role}"||choices[0].GetProperty("headless").GetBoolean()||choices[0].GetProperty("eligibilityEvaluated").GetBoolean())throw Bad("npc_source_role");
    var position=n.GetProperty("sourcePosition");double x=position.GetProperty("x").GetDouble(),y=position.GetProperty("y").GetDouble(),z=position.GetProperty("z").GetDouble();
    if(!double.IsFinite(x)||!double.IsFinite(y)||!double.IsFinite(z))throw Bad("npc_finite_position");
    return(new(identity,S(n,"name"),x,y,z),choices[0]);
   }
  }
  return new(d,result.ToImmutable());
 }
 internal NewGuide1267BoundTask Require(uint id)=>Tasks.SingleOrDefault(t=>t.Quest.Id==id)??throw Bad("unbound_task");
 static string S(JsonElement e,string key)=>e.GetProperty(key).GetString()??throw Bad("string_required");
 static uint U(JsonElement e,string key)=>e.GetProperty(key).GetUInt32();
 static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
 static InvalidDataException Bad(string reason)=>new("guide1267_binding_"+reason);
}

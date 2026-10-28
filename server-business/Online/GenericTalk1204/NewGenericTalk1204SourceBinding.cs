using System.Collections.Immutable;
using System.Text;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// A bounded, owned, readonly source binding. It grants no quest capability and
// cannot open a save or claim that an actual player reached either NPC.
internal sealed record NewGenericTalk1204Npc(G.NpcIdentity Identity,string Name,double X,double Y,double Z);
internal sealed record NewGenericTalk1204Page(uint GroupId,uint DialogueId,string Text,string TextSha256);
internal sealed class NewGenericTalk1204SourceBinding
{
 internal const string Profile=NewGenericTalk1204BindingInput.Profile;
 internal G.Deployment Deployment{get;}
 internal NewConfiguredNpcSourceCatalog NpcSource{get;}
 internal NewGenericTalk1204Npc Publisher{get;}
 internal NewGenericTalk1204Npc Verifier{get;}
 internal ImmutableArray<NewGenericTalk1204Page> Pages{get;}
 internal string Identity{get;}
 private NewGenericTalk1204SourceBinding(G.Deployment deployment,NewConfiguredNpcSourceCatalog npcs,NewGenericTalk1204Npc publisher,NewGenericTalk1204Npc verifier,ImmutableArray<NewGenericTalk1204Page> pages,string identity)
 {Deployment=deployment;NpcSource=npcs;Publisher=publisher;Verifier=verifier;Pages=pages;Identity=identity;}
 internal static NewGenericTalk1204SourceBinding Compile(ReadOnlyMemory<byte> deploymentInput,ReadOnlyMemory<byte> npcGzipInput,ReadOnlyMemory<byte> dialogueInput)
 {
  // Bounds are resource safety limits, not expected raw lengths or fixed hashes.
  byte[] deploymentBytes=Owned(deploymentInput,32768),npcGzip=Owned(npcGzipInput,1024*1024),dialogueBytes=Owned(dialogueInput,32768);
  var inputs=NewGenericTalk1204BindingInput.Compile(deploymentBytes,npcGzip,dialogueBytes);
  byte[] dep=inputs.DeploymentJson.ToArray(),dialogue=inputs.DialogueJson.ToArray();
  using var dd=Object(dep,24);var d=dd.RootElement;
  if(d.GetProperty("quests").GetArrayLength()!=1)throw Bad("single1204_only");
  var item=d.GetProperty("quests")[0];string source=S(item,"sourceJson");using var qd=Object(NewConfiguredJsonInput.Snapshot(Encoding.UTF8.GetBytes(source)),24);var q=qd.RootElement;
  // The declared historical raw source digest is provenance only. The actual
  // sourceFields equality and canonical source digest below define this binding.
  if(!Hex(S(item,"sourceSha256")))throw Bad("source_provenance_shape");
  if(U(q,"questTypeID")!=1204||U(q,"questReqCareer")!=4||U(q,"questReqMinLv")!=1||U(q,"questReqMaxLv")!=0)throw Bad("fixed1204_requirements");
  var condition=q.GetProperty("questConditions");if(condition.GetArrayLength()!=1)throw Bad("single_talk_condition");var c=condition[0];var args=c.GetProperty("conditionArgs");var ids=c.GetProperty("conditionIds");
  if(U(c,"conditionType")!=1||U(c,"conditionNum")!=1||args.GetArrayLength()!=2||args[0].GetUInt32()!=4||args[1].GetUInt32()!=1204200||ids.GetArrayLength()!=1||ids[0].GetUInt32()!=1003)throw Bad("condition1204200_binding");
  string canonicalQuest=NewConfiguredJsonInput.CanonicalText(q);
  var deployment=G.Deployment.Load(dep,inputs.DeploymentIdentity,S(d,"registrySha256"));var def=deployment.Get(1204);
  if(def.Experience!=70||def.Sect!=0||def.Gender!=0||def.Camp!=0||!def.Prerequisites.IsEmpty||!def.KillTargets.IsEmpty||def.Publishers.Length!=1||def.Verifiers.Length!=1||def.TalkTargets.Length!=1||!def.TalkTargets.SequenceEqual(def.Verifiers))throw Bad("fixed1204_execution_shape");
  // Catalog and sourceFields comparison both consume this same held gzip snapshot.
  var catalog=NewConfiguredNpcSourceCatalog.Compile(npcGzip);byte[] npc=inputs.NpcJson.ToArray();using var nd=Object(npc,24);var nr=nd.RootElement;
  var publisher=BindNpc(nr,def.Publishers[0],13154,1001,"publisher",canonicalQuest);
  var verifier=BindNpc(nr,def.Verifiers[0],13421,1003,"verifier",canonicalQuest);
  using var textDoc=Object(dialogue,24);var t=textDoc.RootElement;string world=S(t,"worlddbSha256");
  if(U(t,"schemaVersion")!=1||S(t,"profile")!=Profile||U(t,"questId")!=1204||S(t,"sourceTable")!="quest_dialogue"||S(t,"stringTable")!="string_text_list"||S(t,"languageField")!="stringCN"||U(t,"conditionGroupId")!=1204200||world!=S(nr,"worlddbSha256")||!Hex(world))throw Bad("dialogue_source_scope");
  var policy=t.GetProperty("executionPolicy");if(policy.GetProperty("originalScriptExecution").GetBoolean()||policy.GetProperty("originalCareerSemanticsRecovered").GetBoolean()||!policy.GetProperty("NEWTestOnly").GetBoolean())throw Bad("new_only_policy");
  var lines=t.GetProperty("lines");if(lines.GetArrayLength()!=1||U(t,"completeGroupCount")!=1)throw Bad("complete_known1204200_group_required");
  var pages=ImmutableArray.CreateBuilder<NewGenericTalk1204Page>();
  foreach(var line in lines.EnumerateArray())
  {
   var row=line.GetProperty("dialogue");uint id=U(row,"dialogueId");
   if(id!=1204200||U(row,"groupId")!=1204200||U(row,"type")!=0||U(row,"who")!=0||U(row,"keep")!=0||U(row,"param")!=0||!line.GetProperty("sourceTitleNotUsedAsText").GetBoolean())throw Bad("unknown_dialogue_behavior_or_sequence");
   string text=S(line,"text");if(string.IsNullOrWhiteSpace(text)||text.Length>4096)throw Bad("source_text_budget");var proof=line.GetProperty("textSource");string textHash=G.Policy.HashText(text);
   if(S(proof,"table")!="string_text_list"||S(proof,"field")!="stringCN"||S(proof,"stringId")!=(((long)32<<32)+id).ToString(System.Globalization.CultureInfo.InvariantCulture)||S(proof,"textSha256")!=textHash||!Hex(S(proof,"canonicalRowSha256")))throw Bad("source_text_identity");
   pages.Add(new(1204200,id,text,textHash));
  }
  string identity=inputs.Identity;
  return new(deployment,catalog,publisher,verifier,pages.ToImmutable(),identity);
 }
 internal void RequireActualNpc(NewConfiguredEntity entity,bool publisher)
 {
  NpcSource.RequireEntity(entity);var n=publisher?Publisher:Verifier;
  if(entity.EntityId!=n.Identity.EntityId||entity.SourceId!=n.Identity.SpawnId||entity.PrototypeId!=n.Identity.PrototypeId||entity.ClientMapId!=n.Identity.MapId||entity.SourceRecordSha256!=n.Identity.SourceSha256||entity.Name!=n.Name||entity.X!=n.X||entity.Y!=n.Y||entity.Z!=n.Z)throw Bad("actual_roster_source_identity");
 }
 private static NewGenericTalk1204Npc BindNpc(JsonElement root,G.NpcIdentity identity,uint spawn,uint prototype,string role,string quest)
 {
  if(identity.EntityId!=100_000_000L+spawn||identity.SpawnId!=spawn||identity.PrototypeId!=prototype||identity.MapId!=1||!Hex(identity.SourceSha256))throw Bad("fixed_source_npc");
  var matches=root.GetProperty("npcs").EnumerateArray().Where(n=>U(n,"entityId")==identity.EntityId).ToArray();if(matches.Length!=1)throw Bad("source_npc_missing_or_duplicate");var n=matches[0];
  if(U(n,"spawnId")!=spawn||U(n,"prototypeId")!=prototype||U(n,"mapId")!=1||S(n,"sourceRecordSha256")!=identity.SourceSha256)throw Bad("npc_deployment_identity");
  var choices=n.GetProperty("choices").EnumerateArray().Where(x=>S(x,"key")=="quest:1204:"+role).ToArray();
  if(choices.Length!=1||S(choices[0],"kind")!="Quest"||S(choices[0],"role")!=role||U(choices[0],"sourceId")!=1204||choices[0].GetProperty("headless").GetBoolean()||NewConfiguredJsonInput.CanonicalText(choices[0].GetProperty("sourceFields"))!=quest)throw Bad("source_fields_not_same_quest");
  var p=n.GetProperty("sourcePosition");double x=p.GetProperty("x").GetDouble(),y=p.GetProperty("y").GetDouble(),z=p.GetProperty("z").GetDouble();if(!double.IsFinite(x)||!double.IsFinite(y)||!double.IsFinite(z))throw Bad("source_position");return new(identity,S(n,"name"),x,y,z);
 }
 private static byte[] Owned(ReadOnlyMemory<byte> input,int max){if(input.Length<1||input.Length>max)throw Bad("input_budget");return input.ToArray();}

 private static JsonDocument Object(byte[] bytes,int depth){var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=depth});try{if(doc.RootElement.ValueKind!=JsonValueKind.Object)throw Bad("object_required");NewConfiguredWorldNavigationPolicy.RejectDuplicateProperties(doc.RootElement);return doc;}catch{doc.Dispose();throw;}}
 private static bool Hex(string value)=>value.Length==64&&value.All(char.IsAsciiHexDigit);
 private static uint U(JsonElement e,string name)=>e.GetProperty(name).GetUInt32();
 private static string S(JsonElement e,string name)=>e.GetProperty(name).GetString()??throw Bad("missing_text");
 private static InvalidDataException Bad(string code)=>new("generic1204_source_"+code);
}

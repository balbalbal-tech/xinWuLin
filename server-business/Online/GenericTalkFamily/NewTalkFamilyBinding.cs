using System.Collections.Immutable;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared.ConfiguredWorld;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

internal sealed record NewTalkFamilyNpc(G.NpcIdentity Identity,string Name,double X,double Y,double Z);
internal sealed record NewTalkFamilySourcePage(uint QuestId,int ConditionIndex,uint GroupId,uint DialogueId,string Text,string TextSha256);
internal sealed record NewTalkFamilyDefinition(G.QuestDefinition Quest,NewTalkFamilyNpc Publisher,NewTalkFamilyNpc Verifier,ImmutableArray<NewTalkFamilySourcePage> Pages);

// Trusted, owned configuration inputs, NOT client-provided proof. This compiler
// binds source quest/menu records and complete extracted condition groups. Their
// provenance is retained; no old script/binary is executed and no save is opened.
internal sealed class NewTalkFamilyBinding
{
 internal const string Profile="NEW-source-talk-family-binding-v1";
 internal G.Deployment Deployment{get;}
 internal NewConfiguredNpcSourceCatalog NpcSource{get;}
 internal string Identity{get;}
 internal ImmutableArray<uint> QuestIds=>definitions.Keys.Order().ToImmutableArray();
 private readonly ImmutableDictionary<uint,NewTalkFamilyDefinition> definitions;
 private NewTalkFamilyBinding(G.Deployment d,NewConfiguredNpcSourceCatalog n,ImmutableDictionary<uint,NewTalkFamilyDefinition> entries,string identity){Deployment=d;NpcSource=n;definitions=entries;Identity=identity;}
 internal NewTalkFamilyDefinition Get(uint id)=>definitions.TryGetValue(id,out var d)?d:throw Bad("quest_not_configured");
 internal static NewTalkFamilyBinding Compile(ReadOnlyMemory<byte> deploymentInput,ReadOnlyMemory<byte> npcGzipInput,ReadOnlyMemory<byte> sourcePacketInput)
 {
  var input=NewTalkFamilyBindingInput.Compile(deploymentInput,npcGzipInput,sourcePacketInput);
  var dep=input.DeploymentJson.ToArray();var packet=input.SourcePacketJson.ToArray();
  using var dd=Object(dep);using var pd=Object(packet);var d=dd.RootElement;var p=pd.RootElement;
  // Reuse the exact owned decoded NPC snapshot, never read caller buffers again.
  var npc=input.NpcJson.ToArray();using var nd=Object(npc);var n=nd.RootElement;
  if(U(p,"schemaVersion")!=1||S(p,"sourceTable")!="quest_prototype"||S(p,"dialogueTable")!="quest_dialogue"||S(p,"language")!="stringCN"||!Hex(S(p,"worlddbSha256"))||S(p,"worlddbSha256")!=S(n,"worlddbSha256"))throw Bad("source_scope");
  var entries=d.GetProperty("quests").EnumerateArray().ToArray();var originals=p.GetProperty("entries").EnumerateArray().ToArray();
  if(entries.Length is <1 or >NewConfiguredTalkFamily.MaximumQuests||originals.Length!=entries.Length)throw Bad("quest_budget_or_closure");
  var originalsById=new Dictionary<uint,JsonElement>();foreach(var o in originals)if(!originalsById.TryAdd(U(o,"questId"),o))throw Bad("duplicate_source_quest");
  var seen=new HashSet<uint>();var canonical=JsonNode.Parse(NewConfiguredJsonInput.Snapshot(dep))!;
  foreach(var (item,index) in entries.Select((v,i)=>(v,i)))
  {
   using var qd=Object(Encoding.UTF8.GetBytes(S(item,"sourceJson")));var q=qd.RootElement;uint id=U(q,"questTypeID");
   if(!seen.Add(id)||!originalsById.TryGetValue(id,out var o)||o.GetProperty("originalGsSemanticsRecovered").GetBoolean()||!Hex(S(item,"sourceSha256"))||NewConfiguredJsonInput.CanonicalText(q)!=NewConfiguredJsonInput.CanonicalText(o.GetProperty("sourceFields")))throw Bad("source_quest");
   string source=NewConfiguredJsonInput.CanonicalText(q);canonical["quests"]![index]!["sourceJson"]=source;canonical["quests"]![index]!["sourceSha256"]=G.Policy.HashText(source);
  }
  // Entry order is not authority. Normalize before calculating the owned-snapshot
  // digest consumed by the existing Core parser (not a preset file hash gate).
  canonical["quests"]=new JsonArray(canonical["quests"]!.AsArray().OrderBy(QuestId).Select(e=>e!.DeepClone()).ToArray());
  using var normalizedDoc=Object(Encoding.UTF8.GetBytes(canonical.ToJsonString()));byte[] normalized=Encoding.UTF8.GetBytes(NewConfiguredJsonInput.CanonicalText(normalizedDoc.RootElement));
  var core=G.Deployment.Load(normalized,G.Policy.HashText(Encoding.UTF8.GetString(normalized)),S(d,"registrySha256"));G.RecoveryRules.RequireTalkDeployment(core);
  var result=ImmutableDictionary.CreateBuilder<uint,NewTalkFamilyDefinition>();
  foreach(uint id in core.QuestIds)
  {
   var q=core.Get(id);var o=originalsById[id];var source=o.GetProperty("sourceFields");string quest=NewConfiguredJsonInput.CanonicalText(source);
   if(q.Primitive!="Talk"||q.TargetCount!=1||q.Publishers.Length!=1||q.Verifiers.Length!=1||q.TalkTargets.Length!=1||!q.TalkTargets.SequenceEqual(q.Verifiers)||!q.KillTargets.IsEmpty)throw Bad("single_talk_binding_only");
   var publisher=BindNpc(n,q.Publishers[0],id,"publisher",quest);var verifier=BindNpc(n,q.Verifiers[0],id,"verifier",quest);
   if(publisher.Identity.MapId!=verifier.Identity.MapId)throw Bad("single_map_condition");
   var conditions=source.GetProperty("questConditions");if(conditions.GetArrayLength()!=1)throw Bad("single_condition");var c=conditions[0];var args=c.GetProperty("conditionArgs");uint group=args[1].GetUInt32();
   var condition=o.GetProperty("condition");var lines=condition.GetProperty("lines").EnumerateArray().ToArray();
   if(group==0||U(condition,"groupId")!=group||lines.Length is <1 or >NewConfiguredTalkFamily.MaximumPages||U(condition,"completeGroupCount")!=lines.Length)throw Bad("complete_group_required");
   var pages=ImmutableArray.CreateBuilder<NewTalkFamilySourcePage>();uint previous=0;
   foreach(var line in lines)
   {
    var row=line.GetProperty("dialogue");uint dialogue=U(row,"dialogueId");
    if(dialogue<group||dialogue<=previous||U(row,"groupId")!=group||U(row,"type")!=0||U(row,"who")!=0||U(row,"keep")!=0||U(row,"param")!=0)throw Bad("dialogue_order_or_behavior");previous=dialogue;
    string text=S(line,"text");var textSource=line.GetProperty("textSource");string digest=G.Policy.HashText(text);
    if(string.IsNullOrWhiteSpace(text)||text.Length>NewConfiguredTalkFamily.MaximumTextChars||S(textSource,"table")!="string_text_list"||S(textSource,"field")!="stringCN"||S(textSource,"stringId")!=(((long)32<<32)+dialogue).ToString(System.Globalization.CultureInfo.InvariantCulture)||S(textSource,"textSha256")!=digest||!Hex(S(textSource,"canonicalRowSha256")))throw Bad("text_binding");
    pages.Add(new(id,0,group,dialogue,text,digest));
   }
   result.Add(id,new(q,publisher,verifier,pages.ToImmutable()));
  }
  var immutable=result.ToImmutable();string identity=input.Identity;
  if(core.Sha256!=input.DeploymentIdentity)throw Bad("shared_core_owned_deployment_identity");
  return new(core,input.NpcSource,immutable,identity);
 }
 internal static NewTalkFamilyBinding CompileComposite(NewKillTaskBindingInput input,G.Deployment fullDeployment)
 {
  if(fullDeployment.Sha256!=input.DeploymentIdentity||!fullDeployment.QuestIds.SequenceEqual(new uint[]{1204,1205,1207,1208}))throw Bad("composite_full_deployment_identity");
  G.KillRootRecoveryRules.RequireDeployment(fullDeployment);
  var result=ImmutableDictionary.CreateBuilder<uint,NewTalkFamilyDefinition>();
  foreach(var d in input.TalkInput.Definitions)
  {
   var q=fullDeployment.Get(d.QuestId);if(q.Primitive!="Talk"||q.SourceSha256!=d.SourceSha256||q.TargetCount!=1||q.Experience!=d.SourceExperience||q.Publishers.Length!=1||q.Verifiers.Length!=1||!q.TalkTargets.SequenceEqual(q.Verifiers))throw Bad("composite_talk_semantics");
   NewTalkFamilyNpc Npc(NewTalkFamilyDisplayNpc n,G.NpcIdentity id){if(id!=new G.NpcIdentity(n.EntityId,n.SpawnId,n.PrototypeId,n.MapId,n.SourceSha256))throw Bad("composite_source_npc");return new(id,n.Name,n.X,n.Y,n.Z);}
   result.Add(d.QuestId,new(q,Npc(d.Publisher,q.Publishers[0]),Npc(d.Verifier,q.Verifiers[0]),d.Pages.Select(p=>new NewTalkFamilySourcePage(p.QuestId,p.ConditionIndex,p.GroupId,p.DialogueId,p.Text,p.TextSha256)).ToImmutableArray()));
  }
  if(!result.Keys.Order().SequenceEqual(new uint[]{1204,1207}))throw Bad("composite_talk_projection");
  return new(fullDeployment,input.NpcSource,result.ToImmutable(),input.TalkInput.Identity);
 }
 internal NewTalkFamilyBinding WithGuide1206(G.Deployment full)
 {NewGuide1206Binding.RequireExtension(Deployment,full);var result=new NewTalkFamilyBinding(full,NpcSource,definitions.ToImmutableDictionary(x=>x.Key,x=>x.Value with{Quest=full.Get(x.Key)}),Identity);return result;}
 internal NewTalkFamilyNpc RequireSourceNpc(uint questId,G.NpcIdentity identity)
 {var d=Get(questId);return d.Publisher.Identity==identity?d.Publisher:d.Verifier.Identity==identity?d.Verifier:throw Bad("foreign_quest_npc");}
 private static NewTalkFamilyNpc BindNpc(JsonElement root,G.NpcIdentity identity,uint id,string role,string quest)
 {
  if(identity.EntityId<=0||identity.EntityId>uint.MaxValue||identity.SpawnId==0||identity.PrototypeId==0||identity.MapId==0||!Hex(identity.SourceSha256))throw Bad("npc_shape");
  var matches=root.GetProperty("npcs").EnumerateArray().Where(x=>U(x,"entityId")==identity.EntityId).ToArray();if(matches.Length!=1)throw Bad("npc_missing_or_duplicate");var n=matches[0];
  if(U(n,"spawnId")!=identity.SpawnId||U(n,"prototypeId")!=identity.PrototypeId||U(n,"mapId")!=identity.MapId||S(n,"sourceRecordSha256")!=identity.SourceSha256)throw Bad("npc_identity");
  var choices=n.GetProperty("choices").EnumerateArray().Where(x=>S(x,"key")==$"quest:{id}:{role}").ToArray();
  if(choices.Length!=1||S(choices[0],"kind")!="Quest"||S(choices[0],"role")!=role||U(choices[0],"sourceId")!=id||choices[0].GetProperty("headless").GetBoolean()||NewConfiguredJsonInput.CanonicalText(choices[0].GetProperty("sourceFields"))!=quest)throw Bad("source_menu_binding");
  var p=n.GetProperty("sourcePosition");double x=p.GetProperty("x").GetDouble(),y=p.GetProperty("y").GetDouble(),z=p.GetProperty("z").GetDouble();if(!double.IsFinite(x)||!double.IsFinite(y)||!double.IsFinite(z))throw Bad("npc_position");return new(identity,S(n,"name"),x,y,z);
 }
 private static uint QuestId(JsonNode? entry){using var d=Object(Encoding.UTF8.GetBytes(entry!["sourceJson"]!.GetValue<string>()));return U(d.RootElement,"questTypeID");}
 private static byte[] Owned(ReadOnlyMemory<byte> b,int maximum){if(b.Length<1||b.Length>maximum)throw Bad("input_budget");return b.ToArray();}
 private static JsonDocument Object(byte[] input){byte[] owned=NewConfiguredJsonInput.Snapshot(input);NewConfiguredJsonInput.ValidateObject(owned,24);return JsonDocument.Parse(owned,new JsonDocumentOptions{MaxDepth=24});}
 private static uint U(JsonElement e,string key)=>e.GetProperty(key).GetUInt32();private static string S(JsonElement e,string key)=>e.GetProperty(key).GetString()??throw Bad("missing_string");private static bool Hex(string s)=>NewConfiguredTalkFamily.Hex(s,64);private static InvalidDataException Bad(string code)=>new("talk_family_binding_"+code);
}

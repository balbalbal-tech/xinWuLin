using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace Jianxia2.Shared.ConfiguredWorld;

public sealed record NewTalkFamilyDisplayNpc(uint EntityId,uint SpawnId,uint PrototypeId,uint MapId,string SourceSha256,string Name,double X,double Y,double Z,double Heading);
public sealed record NewTalkFamilyDisplayPage(uint QuestId,int ConditionIndex,uint GroupId,uint DialogueId,string Text,string TextSha256);
public sealed record NewTalkFamilyDisplayDefinition(uint QuestId,string Title,string SourceSha256,int CareerMask,int MinimumLevel,int MaximumLevel,long SourceExperience,NewTalkFamilyDisplayNpc Publisher,NewTalkFamilyDisplayNpc Verifier,ImmutableArray<NewTalkFamilyDisplayPage> Pages);

// Shared owned input/presentation identity, not execution or eligibility authority.
// Host still validates actual GenericCore deployment semantics before creating a save.
public sealed class NewTalkFamilyBindingInput
{
 public const string Profile="NEW-source-talk-family-owned-input-v1";
 private readonly byte[] deployment,npc,packet;
 public ReadOnlyMemory<byte> DeploymentJson=>deployment.ToArray();public ReadOnlyMemory<byte> NpcJson=>npc.ToArray();public ReadOnlyMemory<byte> SourcePacketJson=>packet.ToArray();
 public NewConfiguredNpcSourceCatalog NpcSource{get;}public string DeploymentIdentity{get;}public string Identity{get;}
 public ImmutableArray<NewTalkFamilyDisplayDefinition> Definitions{get;}
 private NewTalkFamilyBindingInput(byte[] d,byte[] n,byte[] p,NewConfiguredNpcSourceCatalog catalog,ImmutableArray<NewTalkFamilyDisplayDefinition> definitions,string worlddb)
 {deployment=d;npc=n;packet=p;NpcSource=catalog;Definitions=definitions;DeploymentIdentity=Hash(d);Identity=Hash(JsonSerializer.SerializeToUtf8Bytes(new{Version=1,Profile,DeploymentIdentity,WorlddbSha256=worlddb,Definitions=definitions}));}
 public static NewTalkFamilyBindingInput Compile(ReadOnlyMemory<byte> deploymentInput,ReadOnlyMemory<byte> npcGzipInput,ReadOnlyMemory<byte> packetInput)
 {
  byte[] dep=Snapshot(deploymentInput,256*1024),gzip=Owned(npcGzipInput,1024*1024),source=Snapshot(packetInput,512*1024),npc=NewConfiguredJsonInput.Snapshot(NewConfiguredJsonInput.DecodeGzip(gzip,12*1024*1024));
  using var dd=Object(dep);using var pd=Object(source);using var nd=Object(npc);var d=dd.RootElement;var p=pd.RootElement;var n=nd.RootElement;
  Keys(d,"policyVersion,quests,registrySha256");Keys(p,"schemaVersion,sourceTable,dialogueTable,language,worlddbSha256,tableReceipts,entries");
  if(!Hex(S(d,"registrySha256"))||U(p,"schemaVersion")!=1||S(p,"sourceTable")!="quest_prototype"||S(p,"dialogueTable")!="quest_dialogue"||S(p,"language")!="stringCN"||!Hex(S(p,"worlddbSha256"))||S(p,"worlddbSha256")!=S(n,"worlddbSha256"))throw Bad("source_scope");
  Keys(n,"schemaVersion,profile,sourceRevision,sourceContextCommit,worlddbSha256,populationDecodedSha256,acceptanceMatrixGzipSha256,language,sourceTextTypes,questWhenTypes,taskRoleJoinRules,executionPolicy,counts,npcs,globalDialogueReferenceGaps,sourceProof");
  foreach(var receipt in p.GetProperty("tableReceipts").EnumerateArray())Keys(receipt,"compression,declaredRows,decodedBytes,decodedRows,decodedSha256,duplicateKeys,offset,storedSha256,table,unreadBytes");
  var rows=d.GetProperty("quests").EnumerateArray().ToArray();var originals=p.GetProperty("entries").EnumerateArray().ToArray();if(rows.Length is <1 or >NewConfiguredTalkFamily.MaximumQuests||originals.Length!=rows.Length)throw Bad("definition_budget_or_closure");
  var originalById=new Dictionary<uint,JsonElement>();foreach(var e in originals){Keys(e,"beforeDialogueGroup,condition,originalGsSemanticsRecovered,publisher,questId,sourceFields,sourceQuestSha256,verifier");if(!originalById.TryAdd(U(e,"questId"),e)||e.GetProperty("originalGsSemanticsRecovered").GetBoolean()||!Hex(S(e,"sourceQuestSha256")))throw Bad("source_quest_duplicate_or_provenance");}
  var canonical=JsonNode.Parse(dep)!;var definitions=ImmutableArray.CreateBuilder<NewTalkFamilyDisplayDefinition>();var seen=new HashSet<uint>();
  foreach(var (row,index) in rows.Select((row,i)=>(row,i)))
  {
   Keys(row,"killTargets,publishers,reviewPolicyVersion,reviewRegistrySha256,sourceJson,sourceSha256,talkTargets,verifiers");if(!Hex(S(row,"sourceSha256"))||!Hex(S(row,"reviewRegistrySha256")))throw Bad("deployment_provenance_shape");
   using var qd=Object(Snapshot(Encoding.UTF8.GetBytes(S(row,"sourceJson")),128*1024));var q=qd.RootElement;SourceKeys(q);uint id=U(q,"questTypeID");
   if(id==0||!seen.Add(id)||!originalById.TryGetValue(id,out var original))throw Bad("definition_identity");SourceKeys(original.GetProperty("sourceFields"));
   string canonicalSource=NewConfiguredJsonInput.CanonicalText(q);if(canonicalSource!=NewConfiguredJsonInput.CanonicalText(original.GetProperty("sourceFields")))throw Bad("source_fields_mismatch");
   canonical["quests"]![index]!["sourceJson"]=canonicalSource;canonical["quests"]![index]!["sourceSha256"]=Hash(Encoding.UTF8.GetBytes(canonicalSource));
   if(row.GetProperty("publishers").GetArrayLength()!=1||row.GetProperty("verifiers").GetArrayLength()!=1||row.GetProperty("talkTargets").GetArrayLength()!=1||row.GetProperty("killTargets").GetArrayLength()!=0)throw Bad("single_talk_shape");
   var pub=BindNpc(n,row.GetProperty("publishers")[0],id,"publisher",canonicalSource,out string title);var ver=BindNpc(n,row.GetProperty("verifiers")[0],id,"verifier",canonicalSource,out _);
   if(NewConfiguredJsonInput.CanonicalText(row.GetProperty("verifiers")[0])!=NewConfiguredJsonInput.CanonicalText(row.GetProperty("talkTargets")[0])||pub.MapId!=ver.MapId)throw Bad("talk_target_or_map");
   PacketNpc(original.GetProperty("publisher"),pub,$"quest:{id}:publisher");PacketNpc(original.GetProperty("verifier"),ver,$"quest:{id}:verifier");
   var conditions=q.GetProperty("questConditions");if(conditions.GetArrayLength()!=1)throw Bad("single_condition");var c=conditions[0];if(U(c,"conditionType")!=1||U(c,"conditionNum")!=1||c.GetProperty("conditionArgs").GetArrayLength()!=2)throw Bad("source_talk_condition");uint group=c.GetProperty("conditionArgs")[1].GetUInt32();
   var condition=original.GetProperty("condition");Keys(condition,"completeGroupCount,groupId,lines");var lines=condition.GetProperty("lines").EnumerateArray().ToArray();if(group==0||U(condition,"groupId")!=group||lines.Length is <1 or >NewConfiguredTalkFamily.MaximumPages||U(condition,"completeGroupCount")!=lines.Length)throw Bad("complete_condition_group");
   var pages=ImmutableArray.CreateBuilder<NewTalkFamilyDisplayPage>();uint previous=0;
   foreach(var line in lines)
   {
    Keys(line,"dialogue,text,textSource");var dialog=line.GetProperty("dialogue");Keys(dialog,"dialogueId,groupId,keep,param,title,type,who");var textSource=line.GetProperty("textSource");Keys(textSource,"canonicalRowSha256,field,stringId,table,textSha256");uint dialogue=U(dialog,"dialogueId");string text=S(line,"text"),textHash=Hash(Encoding.UTF8.GetBytes(text));
    if(dialogue<group||dialogue<=previous||U(dialog,"groupId")!=group||U(dialog,"keep")!=0||U(dialog,"param")!=0||U(dialog,"type")!=0||U(dialog,"who")!=0||string.IsNullOrWhiteSpace(text)||text.Length>NewConfiguredTalkFamily.MaximumTextChars||S(textSource,"table")!="string_text_list"||S(textSource,"field")!="stringCN"||S(textSource,"stringId")!=(((long)32<<32)+dialogue).ToString(System.Globalization.CultureInfo.InvariantCulture)||S(textSource,"textSha256")!=textHash||!Hex(S(textSource,"canonicalRowSha256")))throw Bad("source_page_semantics");
    pages.Add(new(id,0,group,dialogue,text,textHash));previous=dialogue;
   }
   var rewards=q.GetProperty("questRewardCheques");if(rewards.ValueKind!=JsonValueKind.Array||rewards.GetArrayLength()!=1||U(rewards[0],"chequeType")!=1)throw Bad("source_reward_display_shape");long xp=rewards[0].GetProperty("chequeValue").GetInt64();if(xp<0)throw Bad("source_reward_display_range");
   definitions.Add(new(id,title,Hash(Encoding.UTF8.GetBytes(canonicalSource)),q.GetProperty("questReqCareer").GetInt32(),q.GetProperty("questReqMinLv").GetInt32(),q.GetProperty("questReqMaxLv").GetInt32(),xp,pub,ver,pages.ToImmutable()));
  }
  canonical["quests"]=new JsonArray(canonical["quests"]!.AsArray().OrderBy(QuestId).Select(x=>x!.DeepClone()).ToArray());using var normalized=Object(Encoding.UTF8.GetBytes(canonical.ToJsonString()));byte[] normalizedDep=Encoding.UTF8.GetBytes(NewConfiguredJsonInput.CanonicalText(normalized.RootElement));
  // Only runtime-semantic selected definitions, their exact NPC identities and
  // pages affect handshake identity. Extraction offsets/counts/raw file digests
  // remain provenance, never fixed file gates or authority to execute a task.
  return new(normalizedDep,npc,source,NewConfiguredNpcSourceCatalog.Compile(gzip),definitions.OrderBy(x=>x.QuestId).ToImmutableArray(),S(p,"worlddbSha256"));
 }
 private static NewTalkFamilyDisplayNpc BindNpc(JsonElement root,JsonElement identity,uint quest,string role,string source,out string title)
 {
  Keys(identity,"EntityId,MapId,PrototypeId,SourceSha256,SpawnId");uint id=U(identity,"EntityId");var rows=root.GetProperty("npcs").EnumerateArray().Where(x=>U(x,"entityId")==id).ToArray();if(rows.Length!=1)throw Bad("NPC_identity_closure");var n=rows[0];
  Keys(n,"entityId,spawnId,prototypeId,mapId,name,sourceRecordSha256,sourcePosition,choices,suppressedQuestReferences,taskExecutionEnabled,rewardExecutionEnabled,readOnlySourceInspection");var pos=n.GetProperty("sourcePosition");Keys(pos,"x,y,z,heading");double x=pos.GetProperty("x").GetDouble(),y=pos.GetProperty("y").GetDouble(),z=pos.GetProperty("z").GetDouble(),heading=pos.GetProperty("heading").GetDouble();
  if(id==0||U(n,"spawnId")!=U(identity,"SpawnId")||U(n,"prototypeId")!=U(identity,"PrototypeId")||U(n,"mapId")!=U(identity,"MapId")||!Hex(S(identity,"SourceSha256"))||S(n,"sourceRecordSha256")!=S(identity,"SourceSha256")||!double.IsFinite(x)||!double.IsFinite(y)||!double.IsFinite(z)||!double.IsFinite(heading))throw Bad("NPC_source_identity");
  var choices=n.GetProperty("choices").EnumerateArray().Where(c=>S(c,"key")==$"quest:{quest}:{role}").ToArray();if(choices.Length!=1)throw Bad("NPC_source_menu");var choice=choices[0];Keys(choice,"key,kind,sourceId,role,label,labelSource,headless,executionStatus,eligibilityEvaluated,sourceFields,dialogueGroups");
  if(S(choice,"kind")!="Quest"||U(choice,"sourceId")!=quest||S(choice,"role")!=role||choice.GetProperty("headless").GetBoolean()||choice.GetProperty("eligibilityEvaluated").GetBoolean()||NewConfiguredJsonInput.CanonicalText(choice.GetProperty("sourceFields"))!=source)throw Bad("NPC_source_menu_binding");title=S(choice,"label");if(string.IsNullOrWhiteSpace(title)||title.Length>256)throw Bad("NPC_source_title");
  return new(id,U(n,"spawnId"),U(n,"prototypeId"),U(n,"mapId"),S(n,"sourceRecordSha256"),S(n,"name"),x,y,z,heading);
 }
 private static void PacketNpc(JsonElement e,NewTalkFamilyDisplayNpc n,string key)
 {Keys(e,"EntityId,MapId,PrototypeId,SourceSha256,SpawnId,choiceKey,name,sourcePosition");Keys(e.GetProperty("sourcePosition"),"x,y,z,heading");var p=e.GetProperty("sourcePosition");if(U(e,"EntityId")!=n.EntityId||U(e,"SpawnId")!=n.SpawnId||U(e,"PrototypeId")!=n.PrototypeId||U(e,"MapId")!=n.MapId||S(e,"SourceSha256")!=n.SourceSha256||S(e,"choiceKey")!=key||S(e,"name")!=n.Name||p.GetProperty("x").GetDouble()!=n.X||p.GetProperty("y").GetDouble()!=n.Y||p.GetProperty("z").GetDouble()!=n.Z||p.GetProperty("heading").GetDouble()!=n.Heading)throw Bad("packet_NPC_identity");}
 private static void SourceKeys(JsonElement q)
 {
  Keys(q,"questAfterDialogues,questBeforeDialogues,questCancelCost,questCancelCostID,questClass,questConditions,questFlags,questGuider,questInitCheques,questInitExtra,questInitItems,questLeftId,questLimitMapID,questLimitMapType,questPublisher,questReferActvt,questRepeatMax,questRepeatType,questReqCamp,questReqCareer,questReqCheques,questReqExtra,questReqGender,questReqItems,questReqMaxLv,questReqMinLv,questReqQuestion,questReqQuests,questReqSect,questRewardCheques,questRewardExtra,questRewardItems,questSameAsID,questScripts,questShow,questSkipCost,questSkipCostID,questSortOrder,questSubClass,questSubmitRevise,questSubmitTest,questTimeMax,questTypeID,questVerifier,questWatchPlay");
  Keys(q.GetProperty("questFlags"),"isAnyCondition,isAnyReqQuest,isAutoAccept,isAutoSubmit,isCancelFailed,isCantAcceptChequeFullable,isCantAcceptFullable,isCantArchive,isCantCancel,isCantSfxHint,isCantSubmitFullable,isCheckOnlyActvtJoinable,isCycleRemove,isDescForever,isEnterSceneAeap,isHeadless,isHideTracker,isLeaveSceneAeap,isMapLimitHave,isNeedJoinGuild,isPendReqQuest,isPrivate,isReferActvtWhenSubmit,isRemoveFailed,isShowSubmit,isSkippable,isStoryMode,isWatchStatus");
  foreach(string k in new[]{"questGuider","questPublisher","questVerifier"})Keys(q.GetProperty(k),"objID,objType");Keys(q.GetProperty("questReqQuestion"),"optionId,questionId");
  foreach(string k in new[]{"questInitExtra","questReqExtra","questRewardExtra","questSubmitRevise","questSubmitTest","questWatchPlay"})Keys(q.GetProperty(k),"scriptArgs,scriptIDs");foreach(var script in q.GetProperty("questScripts").EnumerateArray())Keys(script,"scriptArgs,scriptIDs");
  foreach(var condition in q.GetProperty("questConditions").EnumerateArray()){Keys(condition,"conditionArgs,conditionFlags,conditionIds,conditionNum,conditionType,forNavInfo");Keys(condition.GetProperty("forNavInfo"),"objID,objType");}
  foreach(string k in new[]{"questInitCheques","questReqCheques","questRewardCheques"})if(q.GetProperty(k).ValueKind==JsonValueKind.Array)foreach(var r in q.GetProperty(k).EnumerateArray())Keys(r,"chance,chequeType,chequeValue,isExtra");
 }
 private static uint QuestId(JsonNode? e){using var d=Object(Encoding.UTF8.GetBytes(e!["sourceJson"]!.GetValue<string>()));return U(d.RootElement,"questTypeID");}
 private static void Keys(JsonElement e,string names){if(e.ValueKind!=JsonValueKind.Object)throw Bad("object_required");var expected=names.Split(',').ToHashSet(StringComparer.Ordinal);foreach(var p in e.EnumerateObject())if(!expected.Remove(p.Name))throw Bad("unknown_or_duplicate_field:"+p.Name);if(expected.Count!=0)throw Bad("missing_fields");}
 private static byte[] Owned(ReadOnlyMemory<byte> b,int max){if(b.Length<1||b.Length>max)throw Bad("input_budget");return b.ToArray();}
 private static byte[] Snapshot(ReadOnlyMemory<byte> b,int max)=>NewConfiguredJsonInput.Snapshot(Owned(b,max));
 private static JsonDocument Object(byte[] b){NewConfiguredJsonInput.ValidateObject(b,24);return JsonDocument.Parse(b,new JsonDocumentOptions{MaxDepth=24});}
 private static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();private static uint U(JsonElement e,string k)=>e.GetProperty(k).GetUInt32();private static string S(JsonElement e,string k)=>e.GetProperty(k).GetString()??throw Bad("string_required");private static bool Hex(string x)=>NewConfiguredTalkFamily.Hex(x,64);private static InvalidDataException Bad(string x)=>new("talk_family_input_"+x);
}

using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace Jianxia2.Shared.ConfiguredWorld;
public sealed record NewKillTaskDisplayDefinition(uint QuestId,string Title,string SourceSha256,int CareerMask,int MinimumLevel,int MaximumLevel,uint TargetPrototypeId,int RequiredCount,long SourceExperience,NewTalkFamilyDisplayNpc Publisher,NewTalkFamilyDisplayNpc Verifier,ImmutableArray<NewTalkFamilyDisplayPage> BeforePages);
// Owned presentation/source binding only. No store, death credit, or client authority.
public sealed class NewKillTaskBindingInput
{
 public const string Profile="NEW-source-talk-kill-composite-owned-input-v1";
 private readonly byte[] deployment;
 public ReadOnlyMemory<byte> DeploymentJson=>deployment.ToArray();
 public string DeploymentIdentity{get;} public string Identity{get;}
 public NewTalkFamilyBindingInput TalkInput{get;}
 public NewConfiguredNpcSourceCatalog NpcSource=>TalkInput.NpcSource;
 public ImmutableArray<NewKillTaskDisplayDefinition> KillDefinitions{get;}
 private NewKillTaskBindingInput(byte[] d,NewTalkFamilyBindingInput talk,ImmutableArray<NewKillTaskDisplayDefinition> kills)
 {deployment=d;DeploymentIdentity=Hash(d);TalkInput=talk;KillDefinitions=kills;Identity=Hash(JsonSerializer.SerializeToUtf8Bytes(new{Version=1,Profile,DeploymentIdentity,TalkIdentity=talk.Identity,KillDefinitions=kills}));}
 public static NewKillTaskBindingInput Compile(ReadOnlyMemory<byte> deploymentInput,ReadOnlyMemory<byte> npcGzipInput,ReadOnlyMemory<byte> talkPacketInput,ReadOnlyMemory<byte> killPacketInput)
 {
  NewTalkKillConditionSource.Require(talkPacketInput);
  byte[] dep=Snapshot(deploymentInput,256*1024),packet=Snapshot(killPacketInput,512*1024);using var dd=Object(dep);using var kd=Object(packet);var d=dd.RootElement;var k=kd.RootElement;
  Keys(d,"policyVersion,quests,registrySha256");Keys(k,"schemaVersion,sourceTable,dialogueTable,language,worlddbSha256,tableReceipts,entries");
  if(U(k,"schemaVersion")!=1||S(k,"sourceTable")!="quest_prototype"||S(k,"dialogueTable")!="quest_dialogue"||S(k,"language")!="stringCN"||!Hex(S(k,"worlddbSha256"))||!Hex(S(d,"registrySha256")))throw Bad("source_scope");
  foreach(var r in k.GetProperty("tableReceipts").EnumerateArray())Keys(r,"compression,declaredRows,decodedBytes,decodedRows,decodedSha256,duplicateKeys,offset,storedSha256,table,unreadBytes");
  var rows=d.GetProperty("quests").EnumerateArray().ToArray();if(rows.Length!=4)throw Bad("exact_four_chain_definitions");
  var canonical=JsonNode.Parse(dep)!;var talks=new JsonArray();var killRows=new List<JsonElement>();var ids=new HashSet<uint>();
  foreach(var (row,index) in rows.Select((v,i)=>(v,i)))
  {
   Keys(row,"killTargets,publishers,reviewPolicyVersion,reviewRegistrySha256,sourceJson,sourceSha256,talkTargets,verifiers");using var qd=Object(Snapshot(Encoding.UTF8.GetBytes(S(row,"sourceJson")),128*1024));var q=qd.RootElement;SourceKeys(q);uint id=U(q,"questTypeID");if(!ids.Add(id))throw Bad("duplicate_quest");
   string src=NewConfiguredJsonInput.CanonicalText(q);canonical["quests"]![index]!["sourceJson"]=src;canonical["quests"]![index]!["sourceSha256"]=Hash(Encoding.UTF8.GetBytes(src));
   if(id is 1204 or 1207)talks.Add(canonical["quests"]![index]!.DeepClone());else if(id is 1205 or 1208)killRows.Add(row);else throw Bad("unsupported_chain");
  }
  if(!ids.SetEquals(new uint[]{1204,1205,1207,1208}))throw Bad("chain_closure");
  var projection=canonical.DeepClone();projection["quests"]=talks;using var projected=Object(Encoding.UTF8.GetBytes(projection.ToJsonString()));
  var talk=NewTalkFamilyBindingInput.Compile(Encoding.UTF8.GetBytes(NewConfiguredJsonInput.CanonicalText(projected.RootElement)),npcGzipInput,talkPacketInput);
  using var nd=Object(talk.NpcJson.ToArray());var n=nd.RootElement;if(S(n,"worlddbSha256")!=S(k,"worlddbSha256"))throw Bad("worlddb_source_scope");
  var entries=k.GetProperty("entries").EnumerateArray().ToArray();if(entries.Length!=2)throw Bad("kill_source_closure");var originals=new Dictionary<uint,JsonElement>();
  foreach(var e in entries){Keys(e,"questId,sourceQuestSha256,sourceFields,publisher,verifier,beforeDialogueGroups,originalGsSemanticsRecovered");if(e.GetProperty("originalGsSemanticsRecovered").GetBoolean()||!Hex(S(e,"sourceQuestSha256"))||!originals.TryAdd(U(e,"questId"),e))throw Bad("source_identity");}
  var definitions=ImmutableArray.CreateBuilder<NewKillTaskDisplayDefinition>();
  foreach(var row in killRows)
  {
   using var qd=Object(Encoding.UTF8.GetBytes(S(row,"sourceJson")));var q=qd.RootElement;uint id=U(q,"questTypeID");if(!originals.TryGetValue(id,out var o))throw Bad("kill_source_missing");SourceKeys(o.GetProperty("sourceFields"));string src=NewConfiguredJsonInput.CanonicalText(q);if(S(o,"sourceQuestSha256")!=S(row,"sourceSha256")||src!=NewConfiguredJsonInput.CanonicalText(o.GetProperty("sourceFields")))throw Bad("source_fields_mismatch");
   if(row.GetProperty("publishers").GetArrayLength()!=1||row.GetProperty("verifiers").GetArrayLength()!=1||row.GetProperty("talkTargets").GetArrayLength()!=0||row.GetProperty("killTargets").GetArrayLength()<1)throw Bad("single_kill_shape");
   var pub=BindNpc(n,row.GetProperty("publishers")[0],id,"publisher",src,out var title);var ver=BindNpc(n,row.GetProperty("verifiers")[0],id,"verifier",src,out _);if(pub.MapId!=1||ver.MapId!=1)throw Bad("ordinary_map1_only");PacketNpc(o.GetProperty("publisher"),pub,$"quest:{id}:publisher");PacketNpc(o.GetProperty("verifier"),ver,$"quest:{id}:verifier");
   var conditions=q.GetProperty("questConditions");if(conditions.GetArrayLength()!=1)throw Bad("single_condition");var c=conditions[0];if(U(c,"conditionType")!=2||U(c,"conditionNum")!=3||c.GetProperty("conditionIds").GetArrayLength()!=1||c.GetProperty("conditionIds")[0].GetUInt32()!=1087||c.GetProperty("conditionArgs").GetArrayLength()!=1||c.GetProperty("conditionArgs")[0].GetUInt32()!=4||c.GetProperty("conditionFlags").GetArrayLength()!=2||c.GetProperty("conditionFlags")[0].GetBoolean()||c.GetProperty("conditionFlags")[1].GetBoolean()||U(c.GetProperty("forNavInfo"),"objID")!=0||U(c.GetProperty("forNavInfo"),"objType")!=0)throw Bad("source_kill_condition");
   if(q.GetProperty("questReqQuests").GetArrayLength()!=1||q.GetProperty("questReqQuests")[0].GetUInt32()!=id-1)throw Bad("real_talk_prerequisite");
   foreach(var target in row.GetProperty("killTargets").EnumerateArray())if(U(target,"PrototypeId")!=1087||U(target,"MapId")!=1)throw Bad("source_target_scope");
   var rewards=q.GetProperty("questRewardCheques");if(rewards.GetArrayLength()!=1||U(rewards[0],"chequeType")!=1||rewards[0].GetProperty("chequeValue").GetInt64()!=200||rewards[0].GetProperty("isExtra").GetBoolean()||rewards[0].GetProperty("chance").GetDouble()!=0)throw Bad("source_reward");
   var groups=o.GetProperty("beforeDialogueGroups");if(groups.GetArrayLength()!=1)throw Bad("before_group_closure");var g=groups[0];Keys(g,"completeGroupCount,groupId,lines");uint group=U(g,"groupId");if(group!=q.GetProperty("questBeforeDialogues")[0].GetUInt32()||U(g,"completeGroupCount")!=7||g.GetProperty("lines").GetArrayLength()!=7)throw Bad("before_seven_source_pages");
   var sourceNpc=n.GetProperty("npcs").EnumerateArray().Single(e=>U(e,"entityId")==pub.EntityId);var sourceChoice=sourceNpc.GetProperty("choices").EnumerateArray().Single(e=>S(e,"key")==$"quest:{id}:publisher");
   var sourceGroups=sourceChoice.GetProperty("dialogueGroups").EnumerateArray().Where(e=>S(e,"timing")=="before"&&S(e,"phase")=="Accept"&&U(e,"index")==0).ToArray();if(sourceGroups.Length!=1||U(sourceGroups[0],"groupId")!=group||S(sourceGroups[0],"status")!="PRESENT")throw Bad("NPC_before_group");var sourceLines=sourceGroups[0].GetProperty("lines").EnumerateArray().ToArray();if(sourceLines.Length!=7)throw Bad("NPC_before_complete");
   var pages=ImmutableArray.CreateBuilder<NewTalkFamilyDisplayPage>();uint previous=0;foreach(var line in g.GetProperty("lines").EnumerateArray()){Keys(line,"dialogue,text,textSource");var dialog=line.GetProperty("dialogue");Keys(dialog,"dialogueId,groupId,keep,param,title,type,who");var ts=line.GetProperty("textSource");Keys(ts,"canonicalRowSha256,field,stringId,table,textSha256");uint dialogue=U(dialog,"dialogueId");string text=S(line,"text"),hash=Hash(Encoding.UTF8.GetBytes(text));if(dialogue<group||dialogue<=previous||U(dialog,"groupId")!=group||U(dialog,"keep")!=0||U(dialog,"param")!=0||U(dialog,"type")!=0||U(dialog,"who")!=0||string.IsNullOrWhiteSpace(text)||text.Length>NewConfiguredTalkFamily.MaximumTextChars||S(ts,"table")!="string_text_list"||S(ts,"field")!="stringCN"||S(ts,"stringId")!=(((long)32<<32)+dialogue).ToString(System.Globalization.CultureInfo.InvariantCulture)||S(ts,"textSha256")!=hash||!Hex(S(ts,"canonicalRowSha256")))throw Bad("before_page_semantics");var sourceLine=sourceLines[pages.Count];var sourceText=sourceLine.GetProperty("textSource");if(U(sourceLine,"dialogueId")!=dialogue||S(sourceLine,"text")!=text||U(sourceLine,"type")!=U(dialog,"type")||U(sourceLine,"who")!=U(dialog,"who")||U(sourceLine,"keep")!=U(dialog,"keep")||U(sourceLine,"param")!=U(dialog,"param")||sourceLine.GetProperty("sourceTitle").GetRawText()!=dialog.GetProperty("title").GetRawText()||S(sourceText,"table")!=S(ts,"table")||S(sourceText,"stringId")!=S(ts,"stringId")||S(sourceText,"languageField")!=S(ts,"field")||S(sourceText,"sha256")!=hash||S(sourceText,"status")!="PRESENT")throw Bad("NPC_before_page_identity");pages.Add(new(id,0,group,dialogue,text,hash));previous=dialogue;}
   definitions.Add(new(id,title,Hash(Encoding.UTF8.GetBytes(src)),q.GetProperty("questReqCareer").GetInt32(),q.GetProperty("questReqMinLv").GetInt32(),q.GetProperty("questReqMaxLv").GetInt32(),1087,3,200,pub,ver,pages.ToImmutable()));
  }
  canonical["quests"]=new JsonArray(canonical["quests"]!.AsArray().OrderBy(QuestId).Select(e=>e!.DeepClone()).ToArray());using var normalized=Object(Encoding.UTF8.GetBytes(canonical.ToJsonString()));return new(Encoding.UTF8.GetBytes(NewConfiguredJsonInput.CanonicalText(normalized.RootElement)),talk,definitions.OrderBy(x=>x.QuestId).ToImmutableArray());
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
 private static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();private static uint U(JsonElement e,string k)=>e.GetProperty(k).GetUInt32();private static string S(JsonElement e,string k)=>e.GetProperty(k).GetString()??throw Bad("string_required");private static bool Hex(string x)=>NewConfiguredTalkFamily.Hex(x,64);private static InvalidDataException Bad(string x)=>new("kill_composite_input_"+x);
}

using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace Jianxia2.Shared.ConfiguredWorld;
public sealed record NewGuide1206Target(uint LandmarkId,uint MapId,uint MapType,string SourceIdentity,double X,double Y,double Z);
public sealed record NewGuide1206DisplayDefinition(uint QuestId,string Title,string SourceSha256,string SourceMenuIdentity,int CareerMask,long Experience,NewTalkFamilyDisplayNpc Publisher,NewTalkFamilyDisplayNpc Verifier,NewGuide1206Target Target,ImmutableArray<NewTalkFamilyDisplayPage> BeforePages);
// NEW policy derived from the published 1203 implementation, NOT a recovered GS producer.
public static class NewGuide1206Policy
{
 public const string Version=NewReviewedGuideTaskPolicy.Version;
 public static NewGuide1206Target Target=>new(2,1,1,"c52250e0d77e64e74697ffdba4dd3cf8b9cb7d013f15931875027d0d5c158199",-34.79999923706055,0,-10.699999809265137);
}
public sealed class NewGuide1206BindingInput
{
 public const string Profile="NEW-source-guides1206-1209-owned-input-v2-20261102";
 readonly byte[] deployment;
 public ReadOnlyMemory<byte> DeploymentJson=>deployment.ToArray();
 public string DeploymentIdentity{get;}public string Identity{get;}
 // Validation/presentation projection only. NEVER pass this four-task deployment to the six-task Store.
 public NewKillTaskBindingInput FourTaskPresentation{get;}
 public ImmutableArray<NewGuide1206DisplayDefinition> GuideDefinitions{get;}
 public NewGuide1206DisplayDefinition RequireGuide(uint questId)
 {_=NewReviewedGuideTaskPolicy.Require(questId);return GuideDefinitions.Single(x=>x.QuestId==questId);}
 NewGuide1206BindingInput(byte[] bytes,NewKillTaskBindingInput four,ImmutableArray<NewGuide1206DisplayDefinition> guides)
 {deployment=bytes;DeploymentIdentity=Hash(bytes);FourTaskPresentation=four;GuideDefinitions=guides;Identity=Hash(JsonSerializer.SerializeToUtf8Bytes(new{Version=1,Profile,DeploymentIdentity,FourIdentity=four.Identity,GuideDefinitions=guides}));}
 public static NewGuide1206BindingInput Compile(ReadOnlyMemory<byte> full,ReadOnlyMemory<byte> npcGzip,ReadOnlyMemory<byte> talkPacket,ReadOnlyMemory<byte> killPacket)
 {
  using var dd=Object(Snapshot(full,384*1024));var root=dd.RootElement;Keys(root,"policyVersion,registrySha256,quests");if(S(root,"policyVersion")!=NewGuide1206Policy.Version||!Hex(S(root,"registrySha256")))throw Bad("full_policy");
  var rows=root.GetProperty("quests").EnumerateArray().ToArray();if(rows.Length!=6)throw Bad("full_six_required");var ids=new HashSet<uint>();var fourRows=new JsonArray();var guides=new List<JsonElement>();
  foreach(var row in rows)
  {
   using var sd=Object(Snapshot(Encoding.UTF8.GetBytes(S(row,"sourceJson")),128*1024));var source=sd.RootElement;SourceKeys(source);uint id=U(source,"questTypeID");if(!ids.Add(id))throw Bad("duplicate_quest");bool guide=NewReviewedGuideTaskPolicy.IsGuide(id);
   Keys(row,"killTargets,publishers,reviewPolicyVersion,reviewRegistrySha256,sourceJson,sourceSha256,talkTargets,verifiers"+(guide?",guideTarget":""));
   if(S(row,"reviewPolicyVersion")!=NewGuide1206Policy.Version||S(row,"reviewRegistrySha256")!=S(root,"registrySha256")||!Hex(S(row,"sourceSha256")))throw Bad("row_policy");
   if(guide)guides.Add(row);else if(id is 1204 or 1205 or 1207 or 1208){var copy=JsonNode.Parse(row.GetRawText())!;copy["reviewPolicyVersion"]="NEW-generic-TalkKill-core-v1-20261026";fourRows.Add(copy);}else throw Bad("unsupported_quest");
  }
  if(!ids.SetEquals(new uint[]{1204,1205,1206,1207,1208,1209}))throw Bad("exact_chain");
  var projection=JsonNode.Parse(root.GetRawText())!;projection["quests"]=fourRows;projection["policyVersion"]="NEW-generic-TalkKill-core-v1-20261026";
  var four=NewKillTaskBindingInput.Compile(Encoding.UTF8.GetBytes(projection.ToJsonString()),npcGzip,talkPacket,killPacket);
  using var npc=Object(four.TalkInput.NpcJson.ToArray());using var fd=Object(four.DeploymentJson.ToArray());var normalized=JsonNode.Parse(root.GetRawText())!;var all=new JsonArray();
  foreach(var row in fd.RootElement.GetProperty("quests").EnumerateArray()){var copy=JsonNode.Parse(row.GetRawText())!;copy["reviewPolicyVersion"]=NewGuide1206Policy.Version;all.Add(copy);}
  var display=ImmutableArray.CreateBuilder<NewGuide1206DisplayDefinition>();
  foreach(var row in guides)
  {
   using var qd=Object(Encoding.UTF8.GetBytes(S(row,"sourceJson")));var q=qd.RootElement;uint id=U(q,"questTypeID");string source=NewConfiguredJsonInput.CanonicalText(q);var reviewed=NewReviewedGuideTaskPolicy.Require(id);
   if(Hash(Encoding.UTF8.GetBytes(source))!=reviewed.SourceSha256||S(row,"sourceSha256")!=reviewed.SourceSha256)throw Bad("reviewed_guide_source_identity");
   if(row.GetProperty("publishers").GetArrayLength()!=1||row.GetProperty("verifiers").GetArrayLength()!=1||row.GetProperty("killTargets").GetArrayLength()!=0||row.GetProperty("talkTargets").GetArrayLength()!=0)throw Bad("guide_binding_shape");
   var pub=BindNpc(npc.RootElement,row.GetProperty("publishers")[0],id,"publisher",source,out string title);var ver=BindNpc(npc.RootElement,row.GetProperty("verifiers")[0],id,"verifier",source,out _);
   if(pub.SpawnId!=reviewed.PublisherSpawnId||pub.PrototypeId!=reviewed.PublisherPrototypeId||ver.SpawnId!=13548||pub.MapId!=1||ver.MapId!=1)throw Bad("guide_exact_NPC");
   var targetJson=row.GetProperty("guideTarget");Keys(targetJson,"LandmarkId,MapId,MapType,SourceIdentity,X,Y,Z");var target=JsonSerializer.Deserialize<NewGuide1206Target>(targetJson.GetRawText());if(target!=NewGuide1206Policy.Target)throw Bad("NEW_target_policy");
   var cs=q.GetProperty("questConditions");if(cs.GetArrayLength()!=1)throw Bad("single_condition");var c=cs[0];
   if(U(c,"conditionType")!=8||U(c,"conditionNum")!=1||c.GetProperty("conditionIds").GetArrayLength()!=1||c.GetProperty("conditionIds")[0].GetUInt32()!=2||c.GetProperty("conditionArgs").GetArrayLength()!=1||c.GetProperty("conditionArgs")[0].GetUInt32()!=1||c.GetProperty("conditionFlags").GetArrayLength()!=2||!c.GetProperty("conditionFlags")[0].GetBoolean()||c.GetProperty("conditionFlags")[1].GetBoolean()||U(c.GetProperty("forNavInfo"),"objType")!=1||U(c.GetProperty("forNavInfo"),"objID")!=2)throw Bad("source_guide_condition");
   if(q.GetProperty("questReqQuests").GetArrayLength()!=1||q.GetProperty("questReqQuests")[0].GetUInt32()!=reviewed.PrerequisiteId||q.GetProperty("questReqCareer").GetInt32()!=reviewed.CareerMask)throw Bad("guide_real_prerequisite");
   var rewards=q.GetProperty("questRewardCheques");if(rewards.GetArrayLength()!=1||U(rewards[0],"chequeType")!=1||rewards[0].GetProperty("chequeValue").GetInt64()!=650||rewards[0].GetProperty("isExtra").GetBoolean()||rewards[0].GetProperty("chance").GetDouble()!=0)throw Bad("source_reward");
   var ns=npc.RootElement.GetProperty("npcs").EnumerateArray().Single(x=>U(x,"entityId")==pub.EntityId);var choice=ns.GetProperty("choices").EnumerateArray().Single(x=>S(x,"key")==$"quest:{id}:publisher");
   var groups=choice.GetProperty("dialogueGroups").EnumerateArray().Where(x=>S(x,"timing")=="before"&&S(x,"phase")=="Accept"&&U(x,"index")==0).ToArray();if(groups.Length!=1||q.GetProperty("questBeforeDialogues").GetArrayLength()!=5||q.GetProperty("questBeforeDialogues").EnumerateArray().Skip(1).Any(x=>x.GetUInt32()!=0)||U(groups[0],"groupId")!=q.GetProperty("questBeforeDialogues")[0].GetUInt32()||S(groups[0],"status")!="PRESENT")throw Bad("source_before_group");
   var pages=ImmutableArray.CreateBuilder<NewTalkFamilyDisplayPage>();uint group=U(groups[0],"groupId"),previous=0;if(group!=reviewed.BeforeGroupId)throw Bad("reviewed_before_group");foreach(var line in groups[0].GetProperty("lines").EnumerateArray())
   {uint dialogue=U(line,"dialogueId");string text=S(line,"text");var ts=line.GetProperty("textSource");if(dialogue!=group+(uint)pages.Count||dialogue<group||dialogue<=previous||text.Length<1||text.Length>NewConfiguredTalkFamily.MaximumTextChars||S(ts,"table")!="string_text_list"||S(ts,"languageField")!="stringCN"||S(ts,"status")!="PRESENT"||S(ts,"sha256")!=Hash(Encoding.UTF8.GetBytes(text))||S(ts,"sha256")!=NewReviewedGuideTaskPolicy.RequirePageTextSha256(id,pages.Count)||S(ts,"stringId")!=(((long)32<<32)+dialogue).ToString(System.Globalization.CultureInfo.InvariantCulture))throw Bad("source_before_text");pages.Add(new(id,0,group,dialogue,text,S(ts,"sha256")));previous=dialogue;}
   if(pages.Count!=7)throw Bad("source_seven_before_pages");
   var copy=JsonNode.Parse(row.GetRawText())!;copy["sourceJson"]=source;copy["sourceSha256"]=Hash(Encoding.UTF8.GetBytes(source));all.Add(copy);display.Add(new(id,title,Hash(Encoding.UTF8.GetBytes(source)),Hash(Encoding.UTF8.GetBytes(NewConfiguredJsonInput.CanonicalText(choice))),q.GetProperty("questReqCareer").GetInt32(),650,pub,ver,target!,pages.ToImmutable()));
  }
  normalized["quests"]=new JsonArray(all.OrderBy(QuestId).Select(x=>x!.DeepClone()).ToArray());using var nd=Object(Encoding.UTF8.GetBytes(normalized.ToJsonString()));return new(Encoding.UTF8.GetBytes(NewConfiguredJsonInput.CanonicalText(nd.RootElement)),four,display.OrderBy(x=>x.QuestId).ToImmutableArray());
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
 private static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();private static uint U(JsonElement e,string k)=>e.GetProperty(k).GetUInt32();private static string S(JsonElement e,string k)=>e.GetProperty(k).GetString()??throw Bad("string_required");private static bool Hex(string x)=>NewConfiguredTalkFamily.Hex(x,64);private static InvalidDataException Bad(string x)=>new("guide1206_input_"+x);
}

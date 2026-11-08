using System.Collections.Immutable;
using System.Text.Json;
namespace XinWuLin.GenericNewQuest;
public sealed record QuestDefinition(uint Id,string SourceSha256,string Primitive,int TargetCount,long Experience,int MinLevel,int MaxLevel,int CareerMask,int Sect,int Gender,int Camp,ImmutableArray<uint> Prerequisites,ImmutableArray<NpcIdentity> Publishers,ImmutableArray<NpcIdentity> Verifiers,ImmutableArray<NpcIdentity> TalkTargets,ImmutableArray<MonsterIdentity> KillTargets) { public GuideSourceTarget? Guide{get;init;} }
public sealed class Deployment {
 public string Sha256 {get;}
 public string PolicyVersion {get;}
 private readonly ImmutableDictionary<uint,QuestDefinition> definitions;
 private Deployment(string sha,ImmutableDictionary<uint,QuestDefinition> defs,string policyVersion){Sha256=sha;definitions=defs;PolicyVersion=policyVersion;}
 internal Deployment WithoutGuideValidationOnly()=>new(Sha256,definitions.Where(x=>x.Value.Primitive!="Guide").ToImmutableDictionary(),PolicyVersion);
 public QuestDefinition Get(uint id)=>definitions.TryGetValue(id,out var q)?q:throw new InvalidDataException("quest_not_reviewed");
 public ImmutableArray<uint> QuestIds=>definitions.Keys.Order().ToImmutableArray();
 public static Deployment Load(byte[] json,string expectedDeploymentSha,string expectedRegistrySha) {
  if(json.Length>16*1024*1024)throw new InvalidDataException("deployment_budget");
  if(Policy.HashText(System.Text.Encoding.UTF8.GetString(json))!=expectedDeploymentSha)throw new InvalidDataException("deployment_pin");
  using var doc=JsonDocument.Parse(json);var root=doc.RootElement;
  string policyVersion=root.GetProperty("policyVersion").GetString()!;
  bool sixGuides=policyVersion==Policy.Guides1206And1209Version;
  bool guide1206=policyVersion==Policy.Guide1206Version;
  bool guide1267=policyVersion==ReviewedGuide1267Admission.Version;
  bool guides=guide1206||sixGuides||guide1267;
  if(guide1267&&expectedRegistrySha!=ReviewedGuide1267Admission.RegistryIdentity)throw new InvalidDataException("guide1267_registry");
  if((!guides&&root.GetProperty("policyVersion").GetString()!=Policy.Version) || root.GetProperty("registrySha256").GetString()!=expectedRegistrySha)throw new InvalidDataException("policy_registry");
  if(root.GetProperty("quests").GetArrayLength()>256)throw new InvalidDataException("deployment_quest_budget");
  var result=ImmutableDictionary.CreateBuilder<uint,QuestDefinition>();
  foreach(var item in root.GetProperty("quests").EnumerateArray()) {
   var source=item.GetProperty("sourceJson").GetString()!;var sha=item.GetProperty("sourceSha256").GetString()!;
   if(Policy.HashText(source)!=sha || item.GetProperty("reviewPolicyVersion").GetString()!=policyVersion || item.GetProperty("reviewRegistrySha256").GetString()!=expectedRegistrySha)throw new InvalidDataException("review_source");
   using var sd=JsonDocument.Parse(source);var q=sd.RootElement;uint id=q.GetProperty("questTypeID").GetUInt32();
   if(q.EnumerateObject().Count()!=45 || string.Join("|",q.EnumerateObject().Select(p=>p.Name).Order(StringComparer.Ordinal))!="questAfterDialogues|questBeforeDialogues|questCancelCost|questCancelCostID|questClass|questConditions|questFlags|questGuider|questInitCheques|questInitExtra|questInitItems|questLeftId|questLimitMapID|questLimitMapType|questPublisher|questReferActvt|questRepeatMax|questRepeatType|questReqCamp|questReqCareer|questReqCheques|questReqExtra|questReqGender|questReqItems|questReqMaxLv|questReqMinLv|questReqQuestion|questReqQuests|questReqSect|questRewardCheques|questRewardExtra|questRewardItems|questSameAsID|questScripts|questShow|questSkipCost|questSkipCostID|questSortOrder|questSubClass|questSubmitRevise|questSubmitTest|questTimeMax|questTypeID|questVerifier|questWatchPlay")throw new InvalidDataException("unknown_source_field");
   if(q.GetProperty("questFlags").EnumerateObject().Count()!=28 || string.Join("|",q.GetProperty("questFlags").EnumerateObject().Select(p=>p.Name).Order(StringComparer.Ordinal))!="isAnyCondition|isAnyReqQuest|isAutoAccept|isAutoSubmit|isCancelFailed|isCantAcceptChequeFullable|isCantAcceptFullable|isCantArchive|isCantCancel|isCantSfxHint|isCantSubmitFullable|isCheckOnlyActvtJoinable|isCycleRemove|isDescForever|isEnterSceneAeap|isHeadless|isHideTracker|isLeaveSceneAeap|isMapLimitHave|isNeedJoinGuild|isPendReqQuest|isPrivate|isReferActvtWhenSubmit|isRemoveFailed|isShowSubmit|isSkippable|isStoryMode|isWatchStatus")throw new InvalidDataException("unknown_flag_schema");
   int N(string name)=>q.GetProperty(name).GetInt32();
   bool Empty(JsonElement e)=>e.ValueKind==JsonValueKind.Null || (e.ValueKind==JsonValueKind.Array && e.GetArrayLength()==0);
   foreach(var key in new[]{"questReqItems","questInitItems","questRewardItems","questReqCheques","questInitCheques"})if(!Empty(q.GetProperty(key)))throw new InvalidDataException("unsupported_inventory_cheque");
   foreach(var key in new[]{"questRepeatType","questRepeatMax","questSameAsID","questTimeMax","questLimitMapType","questLimitMapID","questReferActvt"})if(N(key)!=0)throw new InvalidDataException("unsupported_mode");
   bool Hook(JsonElement e) {
    if(e.ValueKind==JsonValueKind.Null)return false;
    // NEW fail-closed loader schema: never ignore unknown or duplicate Hook fields.
    if(e.ValueKind!=JsonValueKind.Object || e.EnumerateObject().Count()!=2 || string.Join("|",e.EnumerateObject().Select(p=>p.Name).Order(StringComparer.Ordinal))!="scriptArgs|scriptIDs")return true;
    return !Empty(e.GetProperty("scriptIDs")) || !Empty(e.GetProperty("scriptArgs"));
   }
   foreach(var key in new[]{"questReqExtra","questInitExtra","questRewardExtra","questSubmitTest","questSubmitRevise","questWatchPlay"})if(Hook(q.GetProperty(key)))throw new InvalidDataException("unknown_script");
   var scripts=q.GetProperty("questScripts");
   if(scripts.ValueKind is not (JsonValueKind.Null or JsonValueKind.Array) || scripts.ValueKind==JsonValueKind.Array && scripts.EnumerateArray().Any(Hook))throw new InvalidDataException("unknown_script");
   // NEW reviewed flags: watch/capacity display flags only, everything else false.
   foreach(var flag in q.GetProperty("questFlags").EnumerateObject())if(flag.Value.GetBoolean() && flag.Name is not ("isWatchStatus" or "isCantAcceptFullable" or "isCantSubmitFullable"))throw new InvalidDataException("unknown_flag");
   var question=q.GetProperty("questReqQuestion");if(question.GetProperty("questionId").GetUInt32()!=0 || question.GetProperty("optionId").GetUInt32()>1)throw new InvalidDataException("question_gate_unknown");
   var cs=q.GetProperty("questConditions");if(cs.ValueKind!=JsonValueKind.Array || cs.GetArrayLength()!=1)throw new InvalidDataException("unsupported_condition");var c=cs[0];if(string.Join("|",c.EnumerateObject().Select(p=>p.Name).Order(StringComparer.Ordinal))!="conditionArgs|conditionFlags|conditionIds|conditionNum|conditionType|forNavInfo")throw new InvalidDataException("unknown_condition_schema");
   var nav=c.GetProperty("forNavInfo");
   var type=c.GetProperty("conditionType").GetInt32();var args=c.GetProperty("conditionArgs");var ids=c.GetProperty("conditionIds");var count=c.GetProperty("conditionNum").GetInt32();
   if(type is not (1 or 2 or 8) || count<1 || count>4096 || ids.ValueKind!=JsonValueKind.Array || ids.GetArrayLength()==0 || args.ValueKind!=JsonValueKind.Array || args.GetArrayLength()==0)throw new InvalidDataException("unsupported_condition");
   if(type!=8&&(nav.GetProperty("objType").GetInt32()!=0||nav.GetProperty("objID").GetUInt32()!=0))throw new InvalidDataException("navigation_semantics_unknown");
   if(type==8&&(!guides||count!=1||args.GetArrayLength()!=1||args[0].GetInt32()!=1||ids.GetArrayLength()!=1||(guide1267 ? ids[0].GetUInt32() is not (6 or 7 or 8) : ids[0].GetUInt32()!=2)||nav.GetProperty("objType").GetInt32()!=1||nav.GetProperty("objID").GetUInt32()!=ids[0].GetUInt32()))throw new InvalidDataException("guide_condition_shape");
   if(type==1 && (count!=1 || args.GetArrayLength()!=2 || args[0].GetInt32() is not (2 or 4) || args[1].GetInt32()<=0))throw new InvalidDataException("talk_shape");
   if(type==2 && (args.GetArrayLength()!=1 || args[0].GetInt32()!=4))throw new InvalidDataException("kill_shape");
   var flags=c.GetProperty("conditionFlags");if(flags.ValueKind!=JsonValueKind.Array || flags.GetArrayLength()!=2 || (type==8?(!flags[0].GetBoolean()||flags[1].GetBoolean()):flags.EnumerateArray().Any(x=>x.GetBoolean())))throw new InvalidDataException("unknown_condition_flag");
   var rewards=q.GetProperty("questRewardCheques");if(rewards.GetArrayLength()!=1)throw new InvalidDataException("reward_shape");var rw=rewards[0];if(string.Join("|",rw.EnumerateObject().Select(p=>p.Name).Order(StringComparer.Ordinal))!="chance|chequeType|chequeValue|isExtra")throw new InvalidDataException("unknown_reward_schema");long xp=rw.GetProperty("chequeValue").GetInt64();if(xp<=0 || rw.GetProperty("chequeType").GetInt32()!=1 || rw.GetProperty("chance").GetDouble()!=0 || rw.GetProperty("isExtra").GetBoolean())throw new InvalidDataException("reward_shape");
   ImmutableArray<NpcIdentity> Npcs(string name)=>JsonSerializer.Deserialize<ImmutableArray<NpcIdentity>>(item.GetProperty(name).GetRawText());
   var pubs=Npcs("publishers");var vers=Npcs("verifiers");var talks=Npcs("talkTargets");var kills=JsonSerializer.Deserialize<ImmutableArray<MonsterIdentity>>(item.GetProperty("killTargets").GetRawText());
   void ValidateNpc(ImmutableArray<NpcIdentity> list,JsonElement obj) {
    if(list.IsDefaultOrEmpty || list.Distinct().Count()!=list.Length)throw new InvalidDataException("npc_bindings");
    foreach(var n in list)if(n.EntityId<=0 || n.MapId==0 || n.SourceSha256.Length!=64 || (obj.GetProperty("objType").GetInt32()==2?n.SpawnId:obj.GetProperty("objType").GetInt32()==4?n.PrototypeId:0)!=obj.GetProperty("objID").GetUInt32())throw new InvalidDataException("npc_source_join");
   }
   ValidateNpc(pubs,q.GetProperty("questPublisher"));ValidateNpc(vers,q.GetProperty("questVerifier"));
   var conditionIds=ids.EnumerateArray().Select(x=>x.GetUInt32()).ToImmutableHashSet();
   if(type==1 && (talks.IsDefaultOrEmpty || !talks.Select(x=>args[0].GetInt32()==2?x.SpawnId:x.PrototypeId).ToImmutableHashSet().SetEquals(conditionIds)))throw new InvalidDataException("talk_source_join");
   if(type==2 && (kills.IsDefaultOrEmpty || !kills.Select(x=>x.PrototypeId).ToImmutableHashSet().SetEquals(conditionIds)))throw new InvalidDataException("kill_source_join");
   var req=q.GetProperty("questReqQuests");var prereq=req.ValueKind==JsonValueKind.Null?ImmutableArray<uint>.Empty:req.EnumerateArray().Select(x=>x.GetUInt32()).ToImmutableArray();
   GuideSourceTarget? guide=null;
   if(type==8){guide=JsonSerializer.Deserialize<GuideSourceTarget>(item.GetProperty("guideTarget").GetRawText())??throw new InvalidDataException("guide_target_required");if(!guide1267&&((id!=1206&&(!sixGuides||id!=1209))||!talks.IsEmpty||!kills.IsEmpty||guide.LandmarkId!=2||guide.MapId!=1||guide.MapType!=1||guide.SourceIdentity.Length!=64||!guide.SourceIdentity.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||!double.IsFinite(guide.X)||!double.IsFinite(guide.Y)||!double.IsFinite(guide.Z)||xp!=650||pubs.Length!=1||vers.Length!=1||pubs[0].SpawnId!=(id==1206?13421u:13422u)||vers[0].SpawnId!=13548||pubs[0].MapId!=1||vers[0].MapId!=1||!prereq.SequenceEqual(new uint[]{id==1206?1205u:1208u})||N("questReqCareer")!=(id==1206?4:8)))throw new InvalidDataException("guide_reviewed_chain");}
   result.Add(id,new(id,sha,type==1?"Talk":type==2?"Kill":"Guide",count,xp,N("questReqMinLv"),N("questReqMaxLv"),N("questReqCareer"),N("questReqSect"),N("questReqGender"),N("questReqCamp"),prereq,pubs,vers,talks,kills){Guide=guide});
  }
  if(result.Count==0)throw new InvalidDataException("empty_deployment");
  if(guide1206&&(!result.Keys.Order().SequenceEqual(new uint[]{1204,1205,1206,1207,1208})||result[1204].Primitive!="Talk"||result[1207].Primitive!="Talk"||result[1205].Primitive!="Kill"||result[1208].Primitive!="Kill"||result[1206].Primitive!="Guide"))throw new InvalidDataException("explicit_guide1206_composite_only");var deployment=new Deployment(expectedDeploymentSha,result.ToImmutable(),policyVersion);if(sixGuides)ReviewedGuideDeployment.Require(deployment);if(guide1267)ReviewedGuide1267Admission.Require(deployment);return deployment;
 }
}


using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using G = XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Server-owned, ordinary-default deployment only. Pure stored-fact projection:
// no contact inspection, capability, world update, journal or reward writer.
// Trusted input is the store's fully RootRecovery/GuideVisit-history validated
// immutable current snapshot. Do not re-read visits or compare historical visit
// epoch/pose to the current session: these rows describe persisted facts only.
internal sealed class NewNpcQuest1206Observation
{
 private readonly G.Deployment deployment;
 internal NewNpcQuest1206Observation(G.Deployment verifiedOrdinaryDeployment)=>deployment=verifiedOrdinaryDeployment;
 internal NewNpcQuestStatusRow Observe(string role,CombatQuestSnapshot snapshot,NewConfiguredEntity npc)=>Observe(1206,role,snapshot,npc);
 internal NewNpcQuestStatusRow Observe(uint questId,string role,CombatQuestSnapshot snapshot,NewConfiguredEntity npc)
 {
  NewNpcQuestStatusRow Unknown()=>new(questId,role,"UnsupportedOrUnknown", $"UNKNOWN：{questId}存档、部署、源角色或奖励回执不完整/不一致；不推断可接或可操作。");
  NewNpcQuestStatusRow Row(string category,string text)=>new(questId,role,category,text+" 仅显示存档观察；动作资格/接触条件仍须原任务入口独立核验。");
  if(role is not("publisher" or "verifier")||questId is not(1206 or 1209)||!deployment.QuestIds.Contains(questId))return Unknown();
  var definition=deployment.Get(questId);
  if(definition.Primitive!="Guide"||definition.TargetCount!=1||definition.Experience!=650||definition.Guide is null)return Unknown();
  var identities=role=="publisher"?definition.Publishers:definition.Verifiers;
  var identity=new G.NpcIdentity(npc.EntityId,npc.SourceId,npc.PrototypeId,npc.ClientMapId,npc.SourceRecordSha256);
  if(identities.IsDefault||identities.Count(x=>x==identity)!=1)return Unknown();
  var state=snapshot.GenericRoot?.Transaction?.After;
  if(state is null||state.CharacterId!=snapshot.CharacterId||state.World is null||state.World.CharacterId!=snapshot.CharacterId||state.DeploymentSha256!=deployment.Sha256||state.Quests.IsDefault||state.Rewards.IsDefault||state.Quests.Length>256||state.Rewards.Length>256)return Unknown();
  var quests=state.Quests.Where(x=>x is not null&&x.QuestId==questId).ToArray();
  if(quests.Length!=1)return Unknown();var quest=quests[0];
  if(quest.SourceSha256!=definition.SourceSha256||quest.InstanceId is not{Length:32}||!quest.InstanceId.All(char.IsAsciiHexDigit)||quest.AcceptedDeathFloor<0||state.Quests.Any(x=>x is null)||state.Rewards.Any(x=>x is null)||state.Quests.Count(x=>x.InstanceId==quest.InstanceId)!=1)return Unknown();
  if(state.GuideVisits.IsDefault||state.GuideVisits.Length>deployment.QuestIds.Count(id=>id is 1206 or 1209)||state.GuideVisits.Any(v=>v is null))return Unknown();
  var visits=state.GuideVisits.Where(v=>v.QuestId==questId||v.InstanceId==quest.InstanceId).ToArray();
  if(quest.Phase==G.QuestPhase.Active){if(visits.Length!=0)return Unknown();}
  else {
   if(visits.Length!=1)return Unknown();var visit=visits[0];var at=visit.Observation;
   if(visit.QuestId!=questId||visit.InstanceId!=quest.InstanceId||visit.QuestSourceIdentity!=definition.SourceSha256||visit.Target!=definition.Guide||at is null||at.World is null||at.World.CharacterId!=state.CharacterId||at.World.MapId!=definition.Guide.MapId||at.StoreRevision<0||!NewNpcQuestStatusProtocol.Hex(at.AggregateSha256)||!double.IsFinite(at.X)||!double.IsFinite(at.Y)||!double.IsFinite(at.Z))return Unknown();
   string visitReceipt=G.Policy.Hash(new{Domain="NEW-guide-root-visit-v3-20261029",Deployment=state.DeploymentSha256,Completion=visit with{ReceiptId=""}});
   if(visit.ReceiptId!=visitReceipt)return Unknown();
  }
  // A conflicting quest/instance receipt is not completion. Unrelated earned or
  // spent experience is intentionally not consulted.
  var rewards=state.Rewards.Where(x=>x.QuestId==questId||x.InstanceId==quest.InstanceId).ToArray();
  if(quest.Phase==G.QuestPhase.Active&&quest.Progress==0&&rewards.Length==0)
   return Row("Accepted",$"已接{questId}，尚待原引路目标完成；仅存档观察，不代表当前可操作。");
  if(quest.Phase==G.QuestPhase.Ready&&quest.Progress==1&&rewards.Length==0)
   return Row("AwaitingSubmit",$"{questId}目标已确认，尚未提交领取奖励。");
  if(quest.Phase!=G.QuestPhase.Completed||quest.Progress!=1||rewards.Length!=1)return Unknown();
  var reward=rewards[0];
  string receipt=G.Policy.Hash(new{Domain="NEW-generic-quest-reward",state.CharacterId,definition.Id,quest.InstanceId,definition.SourceSha256,definition.Experience,Deployment=state.DeploymentSha256});
  if(reward.QuestId!=questId||reward.InstanceId!=quest.InstanceId||reward.SourceSha256!=definition.SourceSha256||reward.Experience!=definition.Experience||reward.ReceiptId!=receipt)return Unknown();
  return Row("Completed",$"{questId}已提交，存档含对应奖励回执；不是本次发奖。");
 }
}

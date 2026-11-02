using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.NewQuest1201;
using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

/// <summary>Authenticated schema5 owner snapshot only. No authority, capability, world or store writer.</summary>
public sealed class NewNpcQuestStatusSession
{
 private readonly object gate;private readonly ICombatQuestAggregate store;
 private readonly Func<NewConfiguredWorldPosition> position;private readonly Func<NewConfiguredPopulationSnapshot> roster;
 private readonly Func<bool> active;private readonly NewConfiguredNpcSourceCatalog source;
 private readonly NewNpcQuest1204Observation? ordinary1204;
 private readonly NewNpcQuest1207Observation? ordinary1207;
 private readonly NewNpcQuestKillObservation? ordinaryKill;
 private readonly NewNpcQuest1206Observation? ordinary1206;
 private readonly string owner;private readonly long connection;private long sequence;
 public NewNpcQuestStatusSession(object gate,ICombatQuestAggregate store,string owner,long connection,Func<NewConfiguredWorldPosition> position,Func<NewConfiguredPopulationSnapshot> roster,Func<bool> active,NewConfiguredNpcSourceCatalog source,XinWuLin.GenericNewQuest.Deployment? ordinaryDefaultDeployment=null)
 {this.gate=gate;this.store=store;this.owner=owner;this.connection=connection;this.position=position;this.roster=roster;this.active=active;this.source=source;ordinary1204=ordinaryDefaultDeployment is null?null:new(ordinaryDefaultDeployment);ordinary1207=ordinaryDefaultDeployment is null?null:new(ordinaryDefaultDeployment);ordinaryKill=ordinaryDefaultDeployment is null?null:new(ordinaryDefaultDeployment);ordinary1206=ordinaryDefaultDeployment is null?null:new(ordinaryDefaultDeployment);}
 public NewNpcQuestStatusReply Read(NewNpcQuestStatusRequest r)
 {
  lock(gate)
  {
   if(!NewNpcQuestStatusProtocol.Shape(r)||r.RequestId<=sequence)throw Bad("shape_or_replay");sequence=r.RequestId;
   if(!active()||store.IsFaulted||connection<1)throw Bad("owner_inactive");
   var p=position();var s=store.Read();var pop=roster();
   if(s.CharacterId!=owner||s.ConnectionGeneration!=connection||r.Map!=p.ClientMapId||r.Epoch!=p.MapEpoch||pop.ClientMapId!=p.ClientMapId||pop.MapEpoch!=p.MapEpoch||r.WorldRevision>p.Revision||r.StoreRevision>s.StoreRevision)throw Bad("scope");
   var actor=pop.Entities.SingleOrDefault(x=>x.Entity.EntityId==r.Entity);
   if(actor is null||!actor.Alive||actor.Generation!=r.Generation)throw Bad("actor");
   var e=actor.Entity;source.RequireEntity(e);
   if(e.ClientMapId!=r.Map||e.SourceId!=r.Spawn||e.PrototypeId!=r.Prototype)throw Bad("identity");
   // A bounded read of the already pinned v1 source catalog. Never alter source labels/lines/choices.
   // Its hidden/headless choices were suppressed by the original source policy and remain unknown here.
   var choices=new List<NewConfiguredNpcReadChoice>();var first=source.Page(e.EntityId,"",0);
   if(first.Pages<1||first.Pages>6)throw Bad("source_page_budget");
   for(int page=0;page<first.Pages;page++)choices.AddRange((page==0?first:source.Page(e.EntityId,"",page)).Choices);
   if(choices.Count>NewNpcQuestStatusProtocol.MaximumRows)throw Bad("source_row_budget");
   var rows=new List<NewNpcQuestStatusRow>();
   foreach(var c in choices)
   {
    if(c.Kind=="Function")continue;
    var key=c.Key.Split(':');
    if(c.Kind!="Quest"||key.Length!=3||key[0]!="quest"||!uint.TryParse(key[1],out var id)||key[2] is not("publisher" or "verifier"))throw Bad("source_key");
    rows.Add(id==1204&&ordinary1204 is not null?ordinary1204.Observe(key[2],s,e):id==1207&&ordinary1207 is not null?ordinary1207.Observe(key[2],s,e):(id is 1205 or 1208)&&ordinaryKill is not null?ordinaryKill.Observe(id,key[2],s,e):(id is 1206 or 1209)&&ordinary1206 is not null?ordinary1206.Observe(id,key[2],s,e):Observe(id,key[2],s));
   }
   if(choices.Any(c=>c.Kind=="Function"))rows.Add(new(0,"service","ServiceReadOnly","服务资料只读：商店、传送或脚本等功能未实现；没有产生执行权限。"));
   if(rows.Count==0)rows.Add(new(0,"none","StaticEmptyDynamicUnknown","本NPC静态源菜单为空；隐藏任务、原GS动态任务/状态仍UNKNOWN，不代表原游戏没有任务。"));
   else if(rows.All(x=>x.QuestId==0))rows.Add(new(0,"none","StaticEmptyDynamicUnknown","本NPC静态源菜单未列出任务；隐藏任务与原GS动态绑定仍UNKNOWN。"));
   if(rows.Count>NewNpcQuestStatusProtocol.MaximumRows||rows.Any(x=>!NewNpcQuestStatusProtocol.ValidRow(x)))throw Bad("output_budget");
   // Position need not have been persisted while walking: phase is an observed stored fact, NOT contact eligibility.
   // In particular this read never calls Commit/UpdateWorld to manufacture an authority fence.
   if(position()!=p||store.Read().AggregateSha256!=s.AggregateSha256||roster().Entities.SingleOrDefault(x=>x.Entity.EntityId==r.Entity)!=actor||!active())throw Bad("changed_during_read");
   return new(1,NewNpcQuestStatusProtocol.Profile,r.RequestId,r.ViewGeneration,true,"observed-stored-phase-only",connection,p.ClientMapId,p.MapEpoch,p.Revision,s.StoreRevision,s.AggregateSha256,e.EntityId,e.SourceId,e.PrototypeId,actor.Generation,source.IdentitySha256,e.SourceRecordSha256,rows.ToArray());
  }
 }
 // Real immutable schema5 state, not GenericProgress or inferred original GS semantics.
 public static NewNpcQuestStatusRow Observe(uint id,string role,CombatQuestSnapshot s)
 {
  NewNpcQuestStatusRow Row(string category,string reason)=>new(id,role,category,reason+" 仅显示存档观察；动作资格/接触条件仍须原任务入口独立核验。");
  if(role is not("publisher" or "verifier"))return new(id,role,"UnsupportedOrUnknown","UNKNOWN：不是已支持的源任务角色。");
  if(id==1201)return s.Quest.Phase switch
  {
   QuestPhase.NotAccepted=>Row("NotAccepted","未接1201；不是自动可接状态。"),
   QuestPhase.Active=>Row("Accepted","已接1201；尚待完成服务端对话确认。"),
   QuestPhase.Ready=>Row("AwaitingSubmit","1201目标已确认，待提交；尚未领取提交奖励。"),
   QuestPhase.Completed when s.Quest.Receipts.Any(x=>x.Request.Action==QuestAction.Submit)=>Row("Completed","1201已提交；真实存档有Submit回执。"),
   _=>Row("UnsupportedOrUnknown","UNKNOWN：1201阶段或完成回执不完整。")
  };
  if(id==1202)return s.KillQuest.Phase switch
  {
   KillQuestPhase.NotAccepted when s.Quest.Phase!=QuestPhase.Completed=>Row("ConditionsNotMet","未接1202；前置1201尚未提交完成。"),
   KillQuestPhase.NotAccepted=>Row("NotAccepted","未接1202；前置阶段已完成，但不等于当前可接。"),
   KillQuestPhase.Active=>Row("Accepted",$"已接1202；服务器记账击杀 {s.KillQuest.Count}/3（NEW规则）。"),
   KillQuestPhase.Ready=>Row("AwaitingSubmit","1202目标已记账，待提交；尚未领取提交奖励。"),
   KillQuestPhase.Completed when s.KillQuest.RewardReceipt is{} r&&r.SourceQuestSha256==FreshCombatQuestStore.Quest1202SourceSha256=>Row("Completed","1202已提交；真实存档有奖励回执。"),
   _=>Row("UnsupportedOrUnknown","UNKNOWN：1202阶段或完成回执不完整。")
  };
  if(id==1203)return s.GuideQuest.Phase switch
  {
   GuideQuestPhase.NotAccepted when s.KillQuest.Phase!=KillQuestPhase.Completed||s.KillQuest.RewardReceipt is null=>Row("ConditionsNotMet","未接NEW1203；缺少前置1202提交完成与奖励回执。"),
   GuideQuestPhase.NotAccepted=>Row("NotAccepted","未接NEW1203；仅Guide2地点替代，不执行原陪同/战斗剧情。"),
   GuideQuestPhase.Active=>Row("Accepted","已接NEW1203；须到Guide2地点显式确认探索，到达不自动完成。"),
   GuideQuestPhase.Ready=>Row("AwaitingSubmit","NEW1203探索已确认，待提交；不是原剧情完成。"),
   GuideQuestPhase.Completed when s.GuideQuest.RewardReceipt is{} r&&r.SourceQuestSha256==FreshCombatQuestStore.Quest1203SourceSha256=>Row("Completed","NEW1203已提交并有真实奖励回执；仅NEW地点替代完成。"),
   _=>Row("UnsupportedOrUnknown","UNKNOWN：NEW1203阶段或完成回执不完整。")
  };
  return new(id,role,"UnsupportedOrUnknown","存在此静态源任务绑定，但当前schema5未实现其接取/提交/脚本；已接/完成/源条件状态UNKNOWN，不能按等级或源角色推断可接。 ");
 }
 private static InvalidDataException Bad(string reason)=>new("npc_status_"+reason);
}

using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
namespace XinWuLin.All31ManualLevel.Persistence;
public sealed partial class FreshCombatQuestStore
{
 public const string Quest1203SourceSha256="eccd59896f8d0f3474ef558a38d2135609a0ce6507d53b1d3c0a08ee26efe5e0";
 public const string Quest1203PolicyId="NEW-quest1203-guide2-explicit-confirm-v1";
 public const int GuideCapabilityLifetimeMilliseconds=10_000;
 private Quest1203Authorization? guideAuthorization;
 public Quest1203Authorization PrepareQuest1203Action(AggregateLease owner,CombatQuestSnapshot expected,GuideAction action,GuideWorldFence world,TrustedGuideNpc? npc=null)
 {lock(gate){RequireLease(owner);guideAuthorization=null;CheckExpected(expected);CheckGuideAction(action,world,npc);return guideAuthorization=new(action,current.AggregateSha256,current.StoreRevision,world,npc,submitClock.GetTimestamp());}}
 public void CancelQuest1203(AggregateLease owner){lock(gate){RequireLease(owner);guideAuthorization=null;}}
 public CombatQuestSnapshot ConfirmQuest1203(AggregateLease owner,CombatQuestSnapshot expected,Quest1203Authorization authorization,GuideWorldFence currentWorld,TrustedGuideNpc? currentNpc=null)
 {
  lock(gate)
  {
   RequireLease(owner);var issued=guideAuthorization;guideAuthorization=null;
   if(authorization is null||!ReferenceEquals(authorization,issued))throw Conflict("quest1203_capability_retired_or_foreign");
   CheckExpected(expected);double elapsed=submitClock.GetElapsedTime(authorization.IssuedTimestamp,submitClock.GetTimestamp()).TotalMilliseconds;
   if(!double.IsFinite(elapsed)||elapsed<0||elapsed>=GuideCapabilityLifetimeMilliseconds||authorization.ExpectedAggregateSha256!=current.AggregateSha256||authorization.ExpectedStoreRevision!=current.StoreRevision||authorization.World!=currentWorld||authorization.Npc!=currentNpc)throw Conflict("quest1203_capability_expired_or_changed");
   CheckGuideAction(authorization.Action,currentWorld,currentNpc);var q=current.GuideQuest;long next=current.StoreRevision+1;
   if(authorization.Action==GuideAction.Accept)q=new(GuideQuestPhase.Active,Guid.NewGuid(),current.KillQuest.RewardReceipt!.Sha256,next,null,null,null);
   else if(authorization.Action==GuideAction.Explore)q=q with{Phase=GuideQuestPhase.Ready,ExplorationEvent=Guid.NewGuid(),ExploredAtStoreRevision=next};
   else {var r=new Quest1203RewardReceipt(Guid.NewGuid(),Quest1203SourceSha256,q.QuestInstance,q.PrerequisiteReceiptSha256!,q.ExplorationEvent!.Value,next,current.AggregateSha256,current.Position,currentNpc!,650,"");r=r with{Sha256=NewCombatPolicy.Hash(r)};q=q with{Phase=GuideQuestPhase.Completed,RewardReceipt=r};}
   return Commit(current.Position,current.Inventory,current.Quest,current.Combat,current.KillQuest,q);
  }
 }
 private static bool HasQuest1203PrerequisiteReceipts(CombatQuestSnapshot value)=>
  value.Quest.Phase==XinWuLin.NewQuest1201.QuestPhase.Completed&&value.Quest.Experience==70&&
  value.KillQuest.Phase==KillQuestPhase.Completed&&value.KillQuest.RewardReceipt is{ExperienceDelta:200} reward&&
  reward.SourceQuestSha256==Quest1202SourceSha256&&
  (value.GuideQuest.Phase==GuideQuestPhase.Completed?value.GuideQuest.RewardReceipt is{ExperienceDelta:650}:value.GuideQuest.RewardReceipt is null);
 private void CheckGuideAction(GuideAction action,GuideWorldFence world,TrustedGuideNpc? npc)
 {
  if(!Enum.IsDefined(action)||world is null||!world.Alive||world.ConnectionGeneration<1||world.ConnectionGeneration!=current.ConnectionGeneration||world.Position!=current.Position||current.Position.MapId!=1||current.Position.MapEpoch<1||current.Inventory.Count>=4096||current.KillQuest.Phase!=KillQuestPhase.Completed||current.KillQuest.RewardReceipt is null||!HasQuest1203PrerequisiteReceipts(current))throw Conflict("quest1203_world_prerequisite");
  var phase=action==GuideAction.Accept?GuideQuestPhase.NotAccepted:action==GuideAction.Explore?GuideQuestPhase.Active:GuideQuestPhase.Ready;
  if(current.GuideQuest.Phase!=phase)throw Conflict("quest1203_phase");
  double x,z;
  if(action==GuideAction.Explore){x=-34.79999923706055;z=-10.699999809265137;if(npc is not null)throw Conflict("quest1203_explore_not_npc");}
  else {
   bool accept=action==GuideAction.Accept;uint spawn=accept?13420u:13548u,proto=accept?1002u:1067u;string sha=accept?"4afaf8687a00c1e56a65e732041631b229408b7b9f2c679ef1b576b7122b2fa4":"67b43b9122fb5dc96479ac8d2cf5a0bc1ae2c7ff412d29c4f8134e122554dc94";
   if(npc is null||npc.EntityId!=100000000+spawn||npc.SpawnId!=spawn||npc.PrototypeId!=proto||npc.Role!="Npc"||npc.SourceTable!="creature_spawn"||npc.BinarySpawnRowSha256!=sha||npc.MapId!=1||npc.MapEpoch!=current.Position.MapEpoch||npc.Generation<1||!npc.Alive)throw Conflict("quest1203_source_npc");
   x=accept?-26.689899444580078:-27.14739990234375;z=accept?-26.454599380493164:0.3445959985256195;
  }
  double dx=current.Position.X-x,dz=current.Position.Z-z;if(dx*dx+current.Position.Y*current.Position.Y+dz*dz>2.25)throw Conflict("quest1203_range");
 }
 private static void ValidateGuideQuest(GuideQuestProgress q,KillQuestProgress prerequisite,long revision)
 {
  if(q is null||!Enum.IsDefined(q.Phase))throw new InvalidDataException("quest1203_shape");
  if(q.Phase==GuideQuestPhase.NotAccepted){if(q!=GuideQuestProgress.Fresh)throw new InvalidDataException("quest1203_fresh");return;}
  if(prerequisite.Phase!=KillQuestPhase.Completed||prerequisite.RewardReceipt is null||q.PrerequisiteReceiptSha256!=prerequisite.RewardReceipt.Sha256||q.QuestInstance==Guid.Empty||q.AcceptedAtStoreRevision is not long accepted||accepted<=prerequisite.RewardReceipt.CommittedAtStoreRevision||accepted>revision)throw new InvalidDataException("quest1203_real_prerequisite");
  if(q.Phase==GuideQuestPhase.Active){if(q.ExplorationEvent is not null||q.ExploredAtStoreRevision is not null||q.RewardReceipt is not null)throw new InvalidDataException("quest1203_active");return;}
  if(q.ExplorationEvent is not Guid explored||explored==Guid.Empty||q.ExploredAtStoreRevision is not long er||er<=accepted||er>revision)throw new InvalidDataException("quest1203_explore");
  if(q.Phase==GuideQuestPhase.Ready){if(q.RewardReceipt is not null)throw new InvalidDataException("quest1203_ready_reward");return;}
  var r=q.RewardReceipt;if(r is null||r.EventId==Guid.Empty||r.EventId==explored||r.SourceQuestSha256!=Quest1203SourceSha256||r.QuestInstance!=q.QuestInstance||r.PrerequisiteReceiptSha256!=q.PrerequisiteReceiptSha256||r.ExplorationEvent!=explored||r.CommittedAtStoreRevision<=er||r.CommittedAtStoreRevision>revision||!Hash(r.BeforeAggregateSha256)||r.ExperienceDelta!=650||r.Sha256!=NewCombatPolicy.Hash(r with{Sha256=""})||r.Position.MapId!=1||r.Position.MapEpoch<1||r.Position.Revision<1||!double.IsFinite(r.Position.X)||!double.IsFinite(r.Position.Y)||!double.IsFinite(r.Position.Z)||Math.Pow(r.Position.X+27.14739990234375,2)+r.Position.Y*r.Position.Y+Math.Pow(r.Position.Z-0.3445959985256195,2)>2.25||r.Verifier is null||r.Verifier.EntityId!=100013548||r.Verifier.SpawnId!=13548||r.Verifier.PrototypeId!=1067||r.Verifier.Role!="Npc"||r.Verifier.SourceTable!="creature_spawn"||r.Verifier.BinarySpawnRowSha256!="67b43b9122fb5dc96479ac8d2cf5a0bc1ae2c7ff412d29c4f8134e122554dc94"||r.Verifier.MapId!=1||r.Verifier.MapEpoch!=r.Position.MapEpoch||r.Verifier.Generation<1||!r.Verifier.Alive)throw new InvalidDataException("quest1203_reward");
 }
}

using System.Collections.Immutable;
using XinWuLin.NewQuest1201;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
namespace XinWuLin.GuideSixManualLevel.Persistence;
public sealed partial class FreshCombatQuestStore
{
 public const int SubmitCapabilityLifetimeMilliseconds=30_000;
 public Quest1202SubmitAuthorization PrepareQuest1202Submit(AggregateLease owner,CombatQuestSnapshot expected,TrustedQuest1202Activation contact)
 {
  lock(gate)
  {
   RequireLease(owner);CheckExpected(expected);CheckSubmitContact(contact);
   if(current.KillQuest.Phase!=KillQuestPhase.Ready||current.KillQuest.Count!=3||current.KillQuest.RewardReceipt is not null)throw Conflict("quest1202_submit_not_ready");
   return submitAuthorization=new(contact.OperationId,current.AggregateSha256,current.StoreRevision,contact,submitClock.GetTimestamp());
  }
 }
 public void CancelQuest1202Submit(AggregateLease owner){lock(gate){RequireLease(owner);submitAuthorization=null;}}
 public CombatQuestSnapshot SubmitQuest1202(AggregateLease owner,CombatQuestSnapshot expected,Quest1202SubmitAuthorization authorization)
 {
  lock(gate)
  {
   RequireLease(owner);var issued=submitAuthorization;submitAuthorization=null;
   if(authorization is null||!ReferenceEquals(authorization,issued))throw Conflict("quest1202_submit_capability_retired_or_foreign");
   CheckExpected(expected);
   double elapsed=submitClock.GetElapsedTime(authorization.IssuedTimestamp,submitClock.GetTimestamp()).TotalMilliseconds;
   if(!double.IsFinite(elapsed)||elapsed<0||elapsed>=SubmitCapabilityLifetimeMilliseconds||authorization.ExpectedAggregateSha256!=current.AggregateSha256||authorization.ExpectedStoreRevision!=current.StoreRevision)throw Conflict("quest1202_submit_expired_or_changed");
   CheckSubmitContact(authorization.Contact);
   if(current.KillQuest.Phase!=KillQuestPhase.Ready||current.KillQuest.Count!=3||current.KillQuest.RewardReceipt is not null||current.KillQuest.Deaths.Count(x=>x.Credited)!=3)throw Conflict("quest1202_submit_not_ready");
   // Source chequeType1=Exp200,isExtra=false,chance0 interpreted as fixed only by this explicit NEW profile.
   var receipt=new Quest1202RewardReceipt(authorization.OperationId,Quest1202SourceSha256,current.KillQuest.AcceptanceId!,current.StoreRevision+1,current.AggregateSha256,current.Quest.CheckpointSha256,NewCombatPolicy.Hash(current.KillQuest.Deaths.Where(x=>x.Credited).ToImmutableArray()),authorization.Contact.Npc,authorization.Contact.NpcGeneration,current.Position,3,200,"");
   receipt=receipt with{Sha256=NewCombatPolicy.Hash(receipt)};
   return Commit(current.Position,current.Inventory,current.Quest,current.Combat,current.KillQuest with{Phase=KillQuestPhase.Completed,RewardReceipt=receipt});
  }
 }
 private void CheckSubmitContact(TrustedQuest1202Activation contact)
 {
  if(contact is null||!Id(contact.OperationId)||contact.SourceQuestSha256!=Quest1202SourceSha256||contact.Npc!=policy.Verifier||contact.NpcGeneration<1||contact.MapEpoch!=current.Position.MapEpoch||current.Position.MapId!=1||current.Quest.Phase!=QuestPhase.Completed||current.Inventory.Count>=4096)throw Conflict("quest1202_submit_source_world_prerequisite");
  double dx=current.Position.X-contact.Npc.Position.X,dz=current.Position.Z-contact.Npc.Position.Z;if(dx*dx+dz*dz>2.25)throw Conflict("quest1202_submit_current_contact");
 }
}

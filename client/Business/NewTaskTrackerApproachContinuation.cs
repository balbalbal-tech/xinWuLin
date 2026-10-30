using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// Read-only continuation for the existing bounded NPC approach. No network or capability.
internal sealed record NewTaskTrackerApproachSelection(long IntentId,NewSourceTaskTrackerSnapshot Row,NewConfiguredEntityState Npc,bool Kill);
internal sealed class NewTaskTrackerApproachContinuation
{
 private long requestedReadRevision;
 internal NewTaskTrackerApproachSelection? Current{get;private set;}
 internal void Bind(long intent,NewSourceTaskTrackerSnapshot row,NewConfiguredEntityState npc,bool kill)
 {
  if(intent<=0||row.DisplayOwner is null||row.QuestId==0||row.Phase is not("Active" or "Ready")||!npc.Alive||!npc.Entity.IsNpc||npc.Generation<1)throw new ArgumentException("tracker_approach_identity");
  requestedReadRevision=0;Current=new(intent,row,npc,kill);
 }
 internal NewTaskTrackerApproachSelection? Cancel(){var old=Current;Current=null;return old;}
 // Schedule the existing readonly ledger refresh once per owned world revision.
 // This is not an arrival/capability grant; the native arrival and fresh ledger
 // gates still decide whether the continuation can be consumed.
 internal bool TryRequestRead(long worldRevision,bool ownerCurrent,bool moveAcknowledged,bool ledgerMissing)
 {
  if(Current is null||!ownerCurrent||!moveAcknowledged||!ledgerMissing||worldRevision<=0||worldRevision<=requestedReadRevision)return false;
  requestedReadRevision=worldRevision;return true;
 }
 internal bool Matches(NewSourceTaskTrackerSnapshot? row,NewConfiguredEntityState? npc,bool ownerCurrent,bool mutationUnknown)
 =>Current is{} c&&ownerCurrent&&!mutationUnknown&&ReferenceEquals(row,c.Row)&&npc==c.Npc;
 internal bool TryTake(long intent,NewConfiguredEntityState target,bool ownerCurrent,bool inspectReady,out NewTaskTrackerApproachSelection? selected)
 {
  selected=null;if(Current is not{} c||c.IntentId!=intent)return false;
  if(!ownerCurrent||target!=c.Npc){Cancel();return false;}
  if(!inspectReady)return false;
  Current=null;selected=c;return true;
 }
}

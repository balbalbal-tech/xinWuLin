using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 // NEW convenience route over the compiled original adjacency. Eligibility is
 // not inferred here: fresh NPC read, then fresh task Inspect, then manual Accept.
 private bool DefaultTaskContinuationCurrent(uint completed,NewConfiguredEntityState npc)
 {
  uint next=completed switch{1204=>1205,1207=>1208,_=>0};
  if(next==0||!defaultGenericNegotiated||defaultGenericBinding is null||defaultComposite is null||
   !ReferenceEquals(defaultGenericBinding,defaultComposite.Talk)||
   DefaultGenericContext is not{CanInteract:true} context||DefaultGenericMutationUnknown||
   !PlayerHealthAllowsAction||!ready||npcSource is null||travelSent||commandRevision is not null)return false;
  var previous=defaultGenericBinding.Definitions.SingleOrDefault(d=>d.QuestId==completed);
  var successor=defaultComposite.Composite.KillDefinitions.SingleOrDefault(d=>d.QuestId==next);
  if(previous is null||successor is null||previous.CareerMask!=successor.CareerMask||previous.Verifier!=successor.Publisher)return false;
  var live=roster.SingleOrDefault(x=>x.Entity.EntityId==npc.Entity.EntityId&&x.Entity.IsNpc);
  if(live is null||!live.Alive||live.Generation!=npc.Generation||live.Entity!=npc.Entity)return false;
  return NewKillTaskClientAdmission.SelectSource(defaultComposite.Kill,$"quest:{next}:publisher",live,context.Position.ClientMapId) is not null;
 }
 private void OpenDefaultTaskContinuation(uint completed,NewConfiguredEntityState npc)
 {
  if(!DefaultTaskContinuationCurrent(completed,npc))return;
  OpenNpc(npc.Entity.EntityId);
 }
}

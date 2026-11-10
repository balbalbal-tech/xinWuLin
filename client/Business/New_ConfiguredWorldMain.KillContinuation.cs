using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 // NEW explicit convenience only. Guide Inspect and Accept remain separate operations.
 private bool DefaultKillContinuationCurrent(uint completed,NewConfiguredEntityState npc)
 {
  uint next=completed switch{1205=>1206,1208=>1209,_=>0};
  if(next==0||!defaultGenericNegotiated||defaultComposite is null||defaultGuide1206Binding is not{} binding||
   !ReferenceEquals(defaultComposite.Composite,binding.FourTaskPresentation)||
   DefaultGenericContext is not{CanInteract:true} context||DefaultGenericMutationUnknown||
   !PlayerHealthAllowsAction||!ready||npcSource is null||travelSent||commandRevision is not null)return false;
  var previous=defaultComposite.Composite.KillDefinitions.SingleOrDefault(d=>d.QuestId==completed);
  var reviewed=NewReviewedGuideTaskPolicy.Require(next);
  var successor=NewReviewedGuideClientSelection.Resolve(binding,next,reviewed.SourceSha256);
  if(previous is null||successor is null||reviewed.PrerequisiteId!=completed||
   previous.CareerMask!=successor.CareerMask||successor.CareerMask!=reviewed.CareerMask||previous.Verifier!=successor.Publisher)return false;
  var live=roster.SingleOrDefault(x=>x.Entity.EntityId==npc.Entity.EntityId&&x.Entity.IsNpc);
  if(live is null||!live.Alive||live.Generation!=npc.Generation||live.Entity!=npc.Entity)return false;
  // Existing source selector also verifies name, coordinates and complete source identity.
  return NewKillTaskClientAdmission.SelectSource(defaultComposite.Kill,$"quest:{completed}:verifier",live,context.Position.ClientMapId) is not null;
 }
 private void OpenDefaultKillContinuation(uint completed,NewConfiguredEntityState npc)
 {
  if(!DefaultKillContinuationCurrent(completed,npc))return;
  OpenNpc(npc.Entity.EntityId);
 }
}

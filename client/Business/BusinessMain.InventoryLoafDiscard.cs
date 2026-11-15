using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
 private void ReadLoafFromInventory(StarterStoryInventoryContext context,StarterStoryItemState item)
 {
  // Description is only discovery. The independent Read proves current provenance/eligibility.
  if(!_ui.StarterLoafDiscardReadSourceCurrent(context,item)||!LoafReadReady||LoafForeignWrite||
   _starterStoryView!="inventory"||_pendingStarterStory is not null||!ReferenceEquals(context,_starterStoryReply?.InventoryContext)||
   _starterStoryReply is not{Accepted:true,Saved:true,State:{} state}||!state.Items.Any(x=>ReferenceEquals(x,item))||
   state.Items.Count(x=>x.InstanceId==item.InstanceId)!=1||context.CharacterId!=_selected||context.Generation!=_cachedBusinessState?.Generation||
   state.CharacterId!=context.CharacterId||state.Generation!=context.Generation||state.Revision!=context.Revision||
   context.ExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())return;
  var transport=_connection;var actor=_cachedBusinessState;var movement=_adventureMovement;
  long connection=_connectionGeneration,authentication=_authenticationGeneration,epoch=_loafEpoch,storyEpoch=_starterStoryEpoch;
  CloseStarterStory();
  if(!ReferenceEquals(transport,_connection)||connection!=_connectionGeneration||authentication!=_authenticationGeneration||
   epoch!=_loafEpoch||!ReferenceEquals(actor,_cachedBusinessState)||!ReferenceEquals(movement,_adventureMovement)||
   _starterStoryEpoch!=storyEpoch+1||_starterStoryView.Length!=0||_pendingStarterStory is not null||
   context.ExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()||!LoafReadReady||LoafForeignWrite)return;
  // Do not carry the inventory item as deletion authority or silently substitute/select a row.
  // The user explicitly selects from the independently admitted Read list, then confirms twice.
  OpenOrdinaryLoafDiscard();
 }
 private void ReadLoafPanelFromInventory(StarterStoryInventoryContext context)
 {
  if(!_ui.StarterLoafDiscardPanelSourceCurrent(context)||!LoafReadReady||_pendingStarterStory is not null||
    _starterStoryView!="inventory"||!ReferenceEquals(context,_starterStoryReply?.InventoryContext)||
    _starterStoryReply is not{Accepted:true,Saved:true,State:{} state}||state.CharacterId!=_selected||
    state.Generation!=_cachedBusinessState?.Generation||state.Revision!=context.Revision)return;
  var actor=_cachedBusinessState;var movement=_adventureMovement;var connection=_connection;
  long epoch=_loafEpoch,auth=_authenticationGeneration,conn=_connectionGeneration,story=_starterStoryEpoch;
  CloseStarterStory();
  if(epoch!=_loafEpoch||auth!=_authenticationGeneration||conn!=_connectionGeneration||!ReferenceEquals(connection,_connection)||
    !ReferenceEquals(actor,_cachedBusinessState)||!ReferenceEquals(movement,_adventureMovement)||_starterStoryEpoch!=story+1||
    _starterStoryView.Length!=0||_pendingStarterStory is not null||!LoafReadReady||
    context.ExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())return;
  OpenOrdinaryLoafDiscard(); // Unknown shows only the original Check, even when no loaf remains.
 }

}

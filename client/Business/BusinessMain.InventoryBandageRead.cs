using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
 private sealed record BandageInventorySelection(long InstanceId,int ItemGeneration,int BagCell,long StoryEpoch,
  long ExpiresUnixMs,BandagePending? Pending=null,long UiTicket=0);
 private BandageInventorySelection? _bandageInventorySelection;
 private void ReadBandageFromInventory(StarterStoryInventoryContext context,StarterStoryItemState item)
 {
  if(!_ui.StarterBandageReadSourceCurrent(context,item)||!BandageReady||_bandageUnknown is not null||
   _starterStoryView!="inventory"||_pendingStarterStory is not null||!ReferenceEquals(context,_starterStoryReply?.InventoryContext)||
   _starterStoryReply is not{Accepted:true,Saved:true,State:{} state}||!state.Items.Any(x=>ReferenceEquals(x,item))||
   state.Items.Count(x=>x.InstanceId==item.InstanceId)!=1||context.CharacterId!=_selected||context.Generation!=_cachedBusinessState?.Generation||
   state.CharacterId!=context.CharacterId||state.Generation!=context.Generation||state.Revision!=context.Revision||
   context.ExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()||item.InstanceId<=0||item.Generation!=1||
   item.Genre!=1||item.Detail!=0||item.Particular!=1||item.Quantity!=1||item.BagCell is<0 or>63||item.EquipmentSlot!=0)return;
  var transport=_connection;long connection=_connectionGeneration,authentication=_authenticationGeneration,epoch=_bandageEpoch;
  var actor=_cachedBusinessState;var movement=_adventureMovement;long storyEpoch=_starterStoryEpoch;
  var selection=new BandageInventorySelection(item.InstanceId,item.Generation,item.BagCell,storyEpoch+1,context.ExpiresUnixMs);
  CloseStarterStory();
  bool Current()=>ReferenceEquals(transport,_connection)&&connection==_connectionGeneration&&authentication==_authenticationGeneration&&
   epoch==_bandageEpoch&&ReferenceEquals(actor,_cachedBusinessState)&&ReferenceEquals(movement,_adventureMovement)&&
   _starterStoryEpoch==selection.StoryEpoch&&_starterStoryView.Length==0&&_pendingStarterStory is null&&_bandageUnknown is null&&BandageReady;
  if(!Current())return;
  _ui.BindOrdinaryBandageUseEntry(_selected,actor!.Generation,movement!.Session);
  if(!Current())return;
  SendBandageRead(selection); // Existing read only; the inventory item is not Use authority.
 }
 private bool PresentInventoryBandageSelection(BandagePending pending,OrdinaryBandageUseReply reply,OrdinaryBandageUseState state)
 {
  if(_bandageInventorySelection is not{} hint||!ReferenceEquals(hint.Pending,pending))return false;
  _bandageInventorySelection=null;
  // A closed/replaced panel or a newer story context cannot be reclaimed by this read.
  if(!CurrentBandagePending(pending)||_starterStoryEpoch!=hint.StoryEpoch||_starterStoryView.Length!=0||
   _pendingStarterStory is not null||hint.ExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()||
   !_ui.OrdinaryBandageReadSelectionCurrent(hint.UiTicket))
  {_ui.DismissOrdinaryBandageReadSelection(hint.UiTicket);return true;}
  var selected=reply.Accepted&&reply.Saved&&BandageFresh&&!BandageUnknownOwner
   ?state.Items.SingleOrDefault(x=>x.InstanceId==hint.InstanceId&&x.Generation==hint.ItemGeneration&&x.BagCell==hint.BagCell):null;
  _ui.ShowOrdinaryBandageUse(state,false,BandageFresh,BandageUnknownOwner,
   selected is null?"原物品未在当前已确认列表中匹配；未选择其他绷带，请重新选择并核对。":"已核对并选中原绷带；尚未使用，仍需两次明确确认。",selected);
  return true;
 }
}

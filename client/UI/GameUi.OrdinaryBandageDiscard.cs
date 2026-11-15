using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
 public event Action<OrdinaryStorageState,OrdinaryStorageItem>? OrdinaryBandageDiscardRequested;
 public event Action? OrdinaryBandageDiscardCheckRequested;
 private Button? _bandageDiscardButton;
 private OrdinaryStorageSelection? _bandageDiscardArmed;
 private bool _bandageDiscardUnknown,_bandageDiscardCanCheck;
 public void ShowBandageDiscardCheck(bool unknown,bool canCheck)
 {_bandageDiscardUnknown=unknown;_bandageDiscardCanCheck=canCheck;RefreshBandageDiscard();}
 private bool DiscardSelectionCurrent(OrdinaryStorageSelection? s)=>s is not null&&!_storageArrange&&
  StorageSelectionPanelCurrent(_storagePanel)&&!_storageUiBusy&&_storageUiFresh&&ReferenceEquals(s,_storageSelection)&&
  s.Deposit&&s.Matches(_storageUiState,_storageBagPage,_storageRenderEpoch)&&s.Context.BandageDiscardRevision<OrdinaryBandageDiscardRules.MaximumReceipts&&
  s.Context.BandageDiscardEligibleInstances.Contains(s.Item.InstanceId);
 private void BindBandageDiscard(SourcePrefabView panel,Control inline)
 {
  _bandageDiscardArmed=null;_bandageDiscardUnknown=false;
  var button=new Button{Name="OrdinaryBandageDiscard",Text="丢弃绷带(NEW)",Position=new(154,88),Size=new(inline.Size.X-270,58),Disabled=true,FocusMode=FocusModeEnum.All};
  long bindingEpoch=_storageRenderEpoch;
  bool BindingCurrent()=>ReferenceEquals(panel,_storagePanel)&&ReferenceEquals(panel,_sourcePanel)&&bindingEpoch==_storageRenderEpoch&&GodotObject.IsInstanceValid(panel)&&!panel.IsQueuedForDeletion()&&GodotObject.IsInstanceValid(inline)&&!inline.IsQueuedForDeletion();
  button.AddThemeFontSizeOverride("font_size",14);
  button.Pressed+=()=>
  {
   if(!StorageSelectionPanelCurrent(panel)||!ReferenceEquals(button,_bandageDiscardButton)||button.Disabled)return;
   if(_bandageDiscardUnknown)
   {if(_bandageDiscardCanCheck)OrdinaryBandageDiscardCheckRequested?.Invoke();return;}
   var selected=_storageSelection;if(!DiscardSelectionCurrent(selected))return;
   if(!ReferenceEquals(_bandageDiscardArmed,selected))
   {_bandageDiscardArmed=selected;RefreshBandageDiscard();return;}
   // Consume local confirmation before any synchronous callbacks.
   var state=selected!.Context;var item=selected.Item;long epoch=_storageRenderEpoch;
   ClearStorageSelection();
   if(StorageSelectionPanelCurrent(panel)&&ReferenceEquals(state,_storageUiState)&&epoch==_storageRenderEpoch&&!_storageUiBusy&&_storageUiFresh)
    OrdinaryBandageDiscardRequested?.Invoke(state,item);
  };
  if(!BindingCurrent()){button.QueueFree();return;}
  _bandageDiscardButton=button; // Publish before AddChild can synchronously retire/reopen.
  inline.AddChild(button);
  if(!BindingCurrent()||!ReferenceEquals(button,_bandageDiscardButton))
  {
   if(ReferenceEquals(button,_bandageDiscardButton))_bandageDiscardButton=null;
   if(GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion())button.QueueFree();
   return;
  }
 }
 private void RefreshBandageDiscard()
 {
  if(_bandageDiscardButton is not{} button||!GodotObject.IsInstanceValid(button)||button.IsQueuedForDeletion())return;
  var selected=_storageSelection;
  if(!DiscardSelectionCurrent(_bandageDiscardArmed))_bandageDiscardArmed=null;
  long epoch=_storageRenderEpoch;var panel=_storagePanel;var state=_storageUiState;
  bool Current()=>ReferenceEquals(button,_bandageDiscardButton)&&ReferenceEquals(panel,_storagePanel)&&ReferenceEquals(state,_storageUiState)&&epoch==_storageRenderEpoch&&GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion();
  button.Text=_bandageDiscardUnknown?"核实原丢弃结果":_bandageDiscardArmed is not null?"确认丢弃·零返还":"丢弃绷带(NEW)";
  if(!Current())return;
  button.TooltipText="NEW 仅丢弃当前行囊中本人有完成回执的单件绷带。再次点击确认后无法取回，零退款、零奖励；不支持窝头、任务材料、穿戴或仓库内物品。结果未知时仅手动核实原操作。";
  if(!Current())return;
  button.Disabled=!StorageSelectionPanelCurrent(panel)||(_bandageDiscardUnknown?!_bandageDiscardCanCheck:!DiscardSelectionCurrent(selected));
 }
}

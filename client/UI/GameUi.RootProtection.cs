using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
 private MobileRootProtectionPanel? _rootProtectionPanel;
 private object? _rootProtectionOwner;
 internal void ResetMobileRootProtection()
 {
  _rootProtectionOwner=null;var old=_rootProtectionPanel;_rootProtectionPanel=null;
  if(old is null||!GodotObject.IsInstanceValid(old))return;
  old.Hide();old.GetParent()?.RemoveChild(old);old.QueueFree();
 }
 internal void ObserveMobileRootProtection(object owner,MobileRootProtectionSnapshot state)
 {
  if(WantedEnvelopeProbeOnly||Page!="adventure"||!ReferenceEquals(owner,_mobileTumoOwner)||_mobileTumoView is not{RootCombat:true}||!state.Any)
  {ResetMobileRootProtection();return;}
  if(!ReferenceEquals(_rootProtectionOwner,owner)||_rootProtectionPanel is not{} held||!GodotObject.IsInstanceValid(held)||held.IsQueuedForDeletion())
  {
   ResetMobileRootProtection();long epoch=_mobileTumoEpoch;
   var panel=new MobileRootProtectionPanel();_rootProtectionPanel=panel;_rootProtectionOwner=owner;
   panel.Current=()=>ReferenceEquals(_rootProtectionPanel,panel)&&TumoOwnerCurrent(owner,epoch)&&_mobileTumoView is{RootCombat:true};
   _page.AddChild(panel);
  }
  _rootProtectionPanel!.Present(state);
 }
}

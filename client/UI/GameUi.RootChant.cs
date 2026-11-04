using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
 private SourcePrefabView? _mobileRootCastbar; private object? _mobileRootCastbarOwner;
 internal void ResetMobileRootChant()
 {
  _mobileRootCastbarOwner=null;var view=_mobileRootCastbar;_mobileRootCastbar=null;
  if(view is null||!GodotObject.IsInstanceValid(view))return;
  view.Hide();view.GetParent()?.RemoveChild(view);view.QueueFree();
 }
 internal void ObserveMobileRootChant(object owner,MobileRootChantSnapshot state)
 {
  if(WantedEnvelopeProbeOnly||Page!="adventure"||!state.Active||state.DurationMs==0||state.RemainingMs<=0||state.RemainingMs>state.DurationMs)
  {ResetMobileRootChant();return;}
  ResetMobileFuhuCastbar();
  if(!ReferenceEquals(_mobileRootCastbarOwner,owner)||_mobileRootCastbar is not{} held||!GodotObject.IsInstanceValid(held)||held.IsQueuedForDeletion())
  {
   ResetMobileRootChant();var view=SourcePrefabView.Create(_page,"LegacyCastbar",exclusiveTextureLifetime:true);
   _mobileRootCastbar=view;_mobileRootCastbarOwner=owner;
   if(view.Object("Castbar") is null||view.Object("$bottom") is null||view.Component<SourcePrefabImage>("fg") is null||view.Component<Label>("$progressText") is null)throw new InvalidDataException("root_chant_original_castbar_missing");
   view.ShowRoot();view.SetVisible("$bottom",true);
  }
  double fraction=1d-(double)state.RemainingMs/state.DurationMs;
  _mobileRootCastbar!.SetFill("fg",fraction);
  _mobileRootCastbar.SetText("$progressText",$"{MobileTumoDemoView.NameOf(state.DisplaySkillId)}({fraction:P0})");
  // Display expiry never supplies197, damage, MP, readiness or cast authority.
 }
}

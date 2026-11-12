using Godot;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private void RetirePlayerGameplayForDeath()
 {
  ClearDefault1267World();all31Client.RetireWindupFeedback();
  RetireTaskTracker();defaultGenericView?.Invalidate(false);defaultKillView?.Invalidate(false);defaultGuide1206View?.Invalidate(false);
  CancelNpcApproach();
  ClearBasicAttackSelection();
  pendingPortal=null;queuedMove=null;commandRevision=null;travelSent=false;worldMap?.Close();CloseReadOnlyNpc();
  manualLevel?.Cancel(false);guide1203?.Cancel(false);questClient?.Invalidate(false);quest1202?.Invalidate();
  ClearFieldAiMap();ClearAll31Motion(); // Retire receipt samplers before authoritative death pose.
 }
}

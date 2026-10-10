using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    internal CombatTestState? C2LiveItemsSnapshot=>_combatItemsState;
    internal bool C2LiveItemTipOpen=>_sourceItemTip is{} tip&&GodotObject.IsInstanceValid(tip)&&!tip.IsQueuedForDeletion()&&tip.IsVisibleInTree();
    // QA-only: generated suffixes reflect traversal order, not collider role.
    // Select from the current production binding list for this exact instance.
    internal Button[] C2LiveBagItemAliases(long instanceId)
    {
        if(!CombatTestItemsOpen||_combatItemsState?.Items.Any(i=>i.InstanceId==instanceId&&i.BagCell>=0)!=true)return [];
        string prefix="CombatTestBagItem_"+instanceId;
        return _combatItemsButtons.Where(b=>GodotObject.IsInstanceValid(b)&&!b.IsQueuedForDeletion()&&
            (b.Name==prefix||b.Name.ToString().StartsWith(prefix+"_Icon",StringComparison.Ordinal))).ToArray();
    }
    internal bool C2LiveIsDirectBagReceiver(Button button)=>GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion()&&
        button.GetParent() is Control slot&&slot.HasMeta("unity_name")&&slot.GetMeta("unity_name").AsString()=="item"&&
        button.Size.IsEqualApprox(new Vector2(90,90));
    internal Button[] C2LiveBagItemReceivers(long instanceId)=>C2LiveBagItemAliases(instanceId).Where(C2LiveIsDirectBagReceiver).ToArray();
    internal object C2LiveBagDiagnostics(long instanceId)=>new
    {
        open=CombatTestItemsOpen,busy=_combatItemsBusy,
        aliases=C2LiveBagItemAliases(instanceId).Take(8).Select(button=>new
        {
            name=button.Name.ToString(),visible=button.IsVisibleInTree(),disabled=button.Disabled,
            directAuthoredReceiver=C2LiveIsDirectBagReceiver(button),
            parentOriginalName=button.GetParent() is Control parent&&parent.HasMeta("unity_name")?parent.GetMeta("unity_name").AsString():"",
            width=button.Size.X,height=button.Size.Y
        }).ToArray()
    };
}

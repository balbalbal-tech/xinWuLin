using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    internal CombatTestState? SkillBatchItemsSnapshot=>_combatItemsState;
    internal bool SkillBatchItemTipOpen=>_sourceItemTip is{} tip&&GodotObject.IsInstanceValid(tip)&&!tip.IsQueuedForDeletion()&&tip.IsVisibleInTree();
    // QA-only: generated suffixes reflect traversal order, not collider role.
    // Select from the current production binding list for this exact instance.
    internal Button[] SkillBatchBagItemAliases(long instanceId)
    {
        if(!CombatTestItemsOpen||_combatItemsState?.Items.Any(i=>i.InstanceId==instanceId&&i.BagCell>=0)!=true)return [];
        string prefix="CombatTestBagItem_"+instanceId;
        return _combatItemsButtons.Where(b=>GodotObject.IsInstanceValid(b)&&!b.IsQueuedForDeletion()&&
            (b.Name==prefix||b.Name.ToString().StartsWith(prefix+"_Icon",StringComparison.Ordinal))).ToArray();
    }
    internal bool SkillBatchIsDirectBagReceiver(Button button)=>GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion()&&
        button.GetParent() is Control slot&&slot.HasMeta("unity_name")&&slot.GetMeta("unity_name").AsString()=="item"&&
        button.Size.IsEqualApprox(new Vector2(90,90));
    internal Button[] SkillBatchBagItemReceivers(long instanceId)=>SkillBatchBagItemAliases(instanceId).Where(SkillBatchIsDirectBagReceiver).ToArray();
    internal object SkillBatchBagDiagnostics(long instanceId)=>new
    {
        open=CombatTestItemsOpen,busy=_combatItemsBusy,
        aliases=SkillBatchBagItemAliases(instanceId).Take(8).Select(button=>new
        {
            name=button.Name.ToString(),visible=button.IsVisibleInTree(),disabled=button.Disabled,
            directAuthoredReceiver=SkillBatchIsDirectBagReceiver(button),
            parentOriginalName=button.GetParent() is Control parent&&parent.HasMeta("unity_name")?parent.GetMeta("unity_name").AsString():"",
            width=button.Size.X,height=button.Size.Y
        }).ToArray()
    };
    internal SourcePrefabImage? SkillBatchRowIcon(int skillId)
    {
        var row=_combatTestSkillRows.SingleOrDefault(r=>GodotObject.IsInstanceValid(r)&&!r.IsQueuedForDeletion()&&r.IsVisibleInTree()&&
            Tree(r).OfType<Button>().Any(b=>b.Name=="CombatTestLearnedSkill"+skillId));
        return row is null?null:SourcePrefabView.ChildComponent<SourcePrefabImage>(row,"$skillIcon");
    }
    internal SourcePrefabImage? SkillBatchHudIcon(int slotIndex)=>_combatTestSlots[slotIndex] is{} slot?
        SourcePrefabView.ChildComponent<SourcePrefabImage>(slot,"$Icon"):null;
}

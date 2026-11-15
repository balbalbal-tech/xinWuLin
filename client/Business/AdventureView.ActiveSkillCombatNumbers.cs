using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private NewConfiguredCombatNumbers? _activeSkillCombatNumbers;

    // Called only after the fresh ingress receipt and visual identity/event gates
    // accepted this Damage or ordinary Whole Miss. Hurt never adds a second tip.
    // Reuse the existing source-style renderer, not a fabricated mobile176 receipt.
    private void ObserveActiveSkillCombatNumber(ActiveSkillEvent e)
    {
        bool miss=_activeOrdinaryPresentation&&e.Kind=="Miss"&&ActiveSkillEnvelope.Whole(e.CompatibilityPolicy)&&
            e.Damage==0&&e.HpBefore>0&&e.HpAfter==e.HpBefore;
        if((!miss&&(e.Kind!="Damage"||e.Damage<=0||e.Damage!=e.HpBefore-e.HpAfter))||!ActiveEventMatches(e)||
            _held is not{} held||_activeSkillVisual is not{} visual||_activeSkillMonster is not{} actor)return;
        var fence=_activeSkillFence;
        var numbers=_activeSkillCombatNumbers;
        if(numbers is null||!GodotObject.IsInstanceValid(numbers)||
            numbers.IsQueuedForDeletion()||!ReferenceEquals(numbers.GetParent(),held))
        {
            ClearActiveSkillCombatNumbers();
            _activeSkillCombatNumbers=numbers=new NewConfiguredCombatNumbers();held.AddChild(numbers);
        }
        bool Current()=>
            ReferenceEquals(_held,held)&&ReferenceEquals(_activeSkillVisual,visual)&&_activeSkillFence==fence&&
            ReferenceEquals(_activeSkillMonster,actor)&&ActiveEventMatches(e);
        if(miss)numbers.ShowMiss(actor,Current);
        else numbers.Show(actor,e.Damage,false,Current);
    }

    private void ClearActiveSkillCombatNumbers()
    {
        if(_activeSkillCombatNumbers is{} numbers&&GodotObject.IsInstanceValid(numbers))
        {
            numbers.Clear();numbers.GetParent()?.RemoveChild(numbers);numbers.QueueFree();
        }
        _activeSkillCombatNumbers=null;
    }
}

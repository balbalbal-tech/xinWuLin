namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // Capture before the directory closes; never choose another target implicitly.
    private Action? PrepareCombatTestDirectoryCast(int skillId,int level)
    {
        if(!CombatTestUiAlive||!_ui.CombatTestSkillsOpen||!GetWindow().HasFocus())return null;
        var skill=FindCombatTestLearnedSkill(skillId);
        if(!CombatTestLearnedDirectory.CanCastAtCurrentTarget(skill,level))return null;
        if(!CanCastCombatTestSkill(skillId,level,out var reason))
        {_ui.SetAdventureNotice(reason,true);return null;}
        var target=_adventure.SelectedCombatTestTarget;
        if(target is null||!CombatTestTargetCurrent(target,out _))return null;
        bool used=false;
        return ()=>
        {
            if(used)return;used=true;
            if(!CombatTestSkillApproachUiCurrent||_ui.CombatTestSkillsOpen||
                _adventure.SelectedCombatTestTarget!=target||!CombatTestTargetCurrent(target,out _)||
                !ReferenceEquals(skill,FindCombatTestLearnedSkill(skillId))||
                !CombatTestLearnedDirectory.CanCastAtCurrentTarget(skill,level)||
                !CanCastCombatTestSkill(skillId,level,out _))return;
            RequestCombatTestSkillApproach(skillId,level);
        };
    }
}

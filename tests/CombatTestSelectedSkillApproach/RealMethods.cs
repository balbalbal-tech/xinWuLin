using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal sealed record CombatTestTargetRef(uint CharacterId, int CharacterGeneration, string MovementSession,
    string MapEpoch, string CombatEpoch, long EntityId, int TargetGeneration, long TargetRevision,
    long AuthenticationEpoch, long ViewEpoch);
internal sealed record CombatTestAttackChoice(int SkillId, int Level, string Name, string Basis);
public partial class BusinessMain
{
    private void CancelCombatTestClickAttack(string reason = "cancelled")
    {
        CancelCombatTestSkillApproach(reason);
        _combatTestClickAttack.Cancel(reason);
        _combatTestClickAttackChoice = null; _combatTestClickAttackLocalSequence = 0;
    }
    private bool CombatTestTargetInput(InputEvent input)
    {
        if(_combatTestWorldSync.Recovering||_combatTestWorldSync.Failed)return false;
        if(input is not InputEventMouseButton{ButtonIndex:MouseButton.Left} mouse)return false;
        if(!mouse.Pressed&&_combatTestTargetPointerOwned){CompleteCombatTestTargetPointer(mouse);return true;}
        if(!mouse.Pressed||!CombatTestOwner||_combatTestState is not{Map:105}||!AdventureGameplayReady||!CombatTestUiAlive||_ui.ModalOpen||
            SourceClickGesture.IsPointerOverGui(GetViewport(),mouse.Position))return false;
        if(!_adventure.TryHitCombatTest(mouse.Position,out var target))return false;
        // New entity-down supersedes an old approach immediately, before the
        // user releases it. Keep the prior selection for normal two-click use.
        if(_combatTestClickAttack.PendingAttack || _combatTestSkillApproachOwner is not null)
        {
            var selected=_combatTestClickAttack.Selected;CancelCombatTestClickAttack("new_target_pointer_down");
            if(selected is not null)_combatTestClickAttack.Click(selected);
        }
        _combatTestTargetPointerOwned=true;_adventureClick.Cancel();
        if(CombatTestMutationPending)
        {ClearCombatTestTargetInput();_ui.SetAdventureNotice("请等待服务器确认，再点击目标。",true);}
        else{_combatTestPressedTarget=target;_combatTestClick.Begin(mouse,GetViewport().GetScreenTransform());}
        GetViewport().SetInputAsHandled();return true;
    }
    private bool CanCastCombatTestSkill(int skillId,int level,out string reason)
    {
        if(!CombatTestSnapshotCurrent(out reason))return false;
        if(_combatTestState is not{Map:105,Combat:{}} state||!AdventureGameplayReady||
            _combatTestStateViewEpoch!=_adventure.LoadEpoch||!_adventure.CombatTestActorsReady)
        {reason="当前地图与真实怪物正在同步";return false;}
        if(_pendingCombatTest is not null||CombatTestForeignMutation||_adventureMovement is not{Saved:true,Moving:false})
        {reason="请等待位置与服务器操作确认";return false;}
        if(state.Hp<=0){reason="角色已倒下，请使用测试返城恢复";return false;}
        var skill=FindCombatTestLearnedSkill(skillId);
        if(skill is null||!skill.Supported||level<1||level>skill.Level||level>skill.MaximumExecutableLevel)
        {reason=skill?.UnavailableCode??"技能尚未完整同步或执行器未接通";return false;}
        int type=state.EquippedWeaponType,mask=skill.WeaponRequirementMask;
        if(!(mask==-1||type is >=0 and <=14&&(mask&(1<<type))!=0||type==-1&&(mask&(1<<15))!=0))
        {reason="需要"+CombatTestWeaponRequirement(mask)+"；当前"+CombatTestWeaponName(type)+"。请在背包换装相符武器。";return false;}
        if(!CombatTestSkillResourcesReady(state,out reason))return false;
        if(_adventure.SelectedCombatTestTarget is not{} target||!CombatTestTargetCurrent(target,out _))
        {reason="请重新选择一个当前存活的服务器怪物";return false;}
        // The wire does not expose per-skill reach or obstruction rules. The
        // Host retains its exact source range/nav/line test at commit time.
        reason="";return true;
    }
    private bool CombatTestTargetCurrent(CombatTestTargetRef target,out CombatTestMonsterSnapshot monster)
    {
        monster=null!;
        if(!CombatTestMapScopeCurrent||_combatTestState is not{Combat:{} combat} state||
            target.CharacterId!=state.CharacterId||target.CharacterGeneration!=state.Generation||
            target.MovementSession!=_combatTestStateSession||target.MapEpoch!=_combatTestStateMapEpoch||target.CombatEpoch!=combat.Epoch||
            target.AuthenticationEpoch!=_authenticationGeneration||target.ViewEpoch!=_adventure.LoadEpoch||target.ViewEpoch!=_combatTestStateViewEpoch)return false;
        monster=combat.Monsters.SingleOrDefault(m=>m.EntityId==target.EntityId&&m.Generation==target.TargetGeneration&&m.Revision==target.TargetRevision)!;
        return monster is{Hp:>0,Lifecycle:"alive"};
    }
    private void CastCombatTestSkill(int skillId,int level)
    {
        CancelCombatTestClickAttack("explicit_skill_dispatch");
        if(!CanCastCombatTestSkill(skillId,level,out string reason)){_ui.SetAdventureNotice(reason,true);return;}
        var target=_adventure.SelectedCombatTestTarget!;
        var intent=new CombatTestActionRequest{Action="cast-skill",SkillId=skillId,SkillLevel=level,TargetId=target.EntityId,
            TargetGeneration=target.TargetGeneration,ExpectedTargetRevision=target.TargetRevision,CombatEpoch=target.CombatEpoch};
        if(!SendCombatTestAction(intent))_ui.SetAdventureNotice("技能尚未发出，请等待服务器状态同步",true);
        else if(skillId==2439)_ui.SetAdventureNotice("NEW麒麟蛊范围测试：主目标中心、半径6地图单位、最多3个目标、一次脉冲；原范围/链未还原。",false);
    }
}

using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private readonly SourceClickGesture _combatTestClick=new();
    private CombatTestTargetRef? _combatTestPressedTarget;
    private bool _combatTestTargetPointerOwned;
    private void ClearCombatTestTargetInput(){_combatTestClick.Cancel();_combatTestPressedTarget=null;}
    private void ObserveCombatTestTargetInput(InputEvent input)
    {
        _combatTestClick.Observe(input,GetViewport().GetScreenTransform());
        if(input is InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:true})
        { _combatTestTargetPointerOwned=false;ClearCombatTestTargetInput(); }
        if(input is InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:false} release&&_combatTestTargetPointerOwned)
        {
            // A target press owns its release even if a modal, stale target or
            // server mutation intervened. It never becomes a ground click.
            CompleteCombatTestTargetPointer(release);return;
        }
        if(!CombatTestOwner||!AdventureGameplayReady||!CombatTestUiAlive||_ui.ModalOpen||CombatTestMutationPending)
            ClearCombatTestTargetInput();
        if(input is InputEventMouseButton{Pressed:true} mouse&&
            (mouse.ButtonIndex==MouseButton.Right||SourceClickGesture.IsPointerOverGui(GetViewport(),mouse.Position)))
        {
            CancelCombatTestClickAttack("explicit_other_pointer_action");
            // NEW desktop gesture for the original ResetTargetNew cancellation.
            // UI clicks (including skill HUD casts) retain the selected target.
            if(mouse.ButtonIndex==MouseButton.Right&&CombatTestOwner&&AdventureGameplayReady&&
                !SourceClickGesture.IsPointerOverGui(GetViewport(),mouse.Position))_adventure.SelectCombatTestTarget(null);
        }
    }
    private void CompleteCombatTestTargetPointer(InputEventMouseButton mouse)
    {
        var pressed=_combatTestPressedTarget;_combatTestPressedTarget=null;_combatTestTargetPointerOwned=false;
        bool click=_combatTestClick.TryRelease(mouse);
        if(!_combatTestWorldSync.Recovering&&!_combatTestWorldSync.Failed&&click&&pressed is not null&&CombatTestOwner&&AdventureGameplayReady&&CombatTestUiAlive&&!_ui.ModalOpen&&
            !CombatTestMutationPending&&!SourceClickGesture.IsPointerOverGui(GetViewport(),mouse.Position)&&
            _adventure.TryHitCombatTest(mouse.Position,out var released)&&released==pressed)
            SelectOrAttackCombatTestTarget(released);
        _combatTestClick.Cancel();_adventureClick.Cancel();GetViewport().SetInputAsHandled();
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
    private bool CombatTestSkillResourcesReady(CombatTestState state,out string reason)
    {
        if(state.Mana<state.CombatManaCost||state.Stamina<state.CombatStaminaCost)
        {reason=CombatTestCastFeedback.InsufficientResources(state.Mana,state.CombatManaCost,state.Stamina,state.CombatStaminaCost);return false;}
        long elapsed=Math.Max(0,checked((long)Time.GetTicksMsec())-_combatTestSkillClockAt);
        if(state.Combat is not{} combat||_combatTestSkillClockEpoch!=combat.Epoch)
        {reason=CombatTestCastFeedback.Cooldown(0);return false;}
        long remaining=CombatTestCastFeedback.RemainingCooldown(combat.CooldownUntilMs,combat.ServerTimeMs,elapsed);
        if(remaining>0)
        {reason=CombatTestCastFeedback.Cooldown(remaining);return false;}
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
    private void CastCombatTestSkill(int skillId,int level,long record=0)
    {
        CancelCombatTestClickAttack("explicit_skill_dispatch");
        if(!CanCastCombatTestSkill(skillId,level,out string reason)){LocalCombatTestSkillRecord(record,"not-sent",reason+"；本次施放未发出");_ui.SetAdventureNotice(reason,true);return;}
        var target=_adventure.SelectedCombatTestTarget!;
        var intent=new CombatTestActionRequest{Action="cast-skill",SkillId=skillId,SkillLevel=level,TargetId=target.EntityId,
            TargetGeneration=target.TargetGeneration,ExpectedTargetRevision=target.TargetRevision,CombatEpoch=target.CombatEpoch};
        if(!SendCombatTestAction(intent)){LocalCombatTestSkillRecord(record,"not-sent","技能尚未发出，请等待服务器状态同步");_ui.SetAdventureNotice("技能尚未发出，请等待服务器状态同步",true);}
        else { QueueCombatTestSkillRecord(record);if(skillId==2439)_ui.SetAdventureNotice("NEW麒麟蛊范围测试：主目标中心、半径6地图单位、最多3个目标、一次脉冲；原范围/链未还原。",false); }
    }
}

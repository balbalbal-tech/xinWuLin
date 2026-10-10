using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private readonly SourceClickGesture _combatTestClick=new();
    private CombatTestTargetRef? _combatTestPressedTarget;
    private void ClearCombatTestTargetInput(){_combatTestClick.Cancel();_combatTestPressedTarget=null;}
    private void ObserveCombatTestTargetInput(InputEvent input)
    {
        _combatTestClick.Observe(input,GetViewport().GetScreenTransform());
        if(!CombatTestOwner||!AdventureGameplayReady||_ui.ModalOpen||CombatTestMutationPending||
            input is InputEventMouseButton mouse&&SourceClickGesture.IsPointerOverGui(GetViewport(),mouse.Position))
            ClearCombatTestTargetInput();
    }
    private bool CombatTestTargetInput(InputEvent input)
    {
        if(input is not InputEventMouseButton{ButtonIndex:MouseButton.Left} mouse)return false;
        if(!CombatTestOwner||_combatTestState is not{Map:105}||!AdventureGameplayReady||_ui.ModalOpen||
            CombatTestMutationPending||SourceClickGesture.IsPointerOverGui(GetViewport(),mouse.Position))
        {ClearCombatTestTargetInput();return false;}
        if(mouse.Pressed)
        {
            if(!_adventure.TryHitCombatTest(mouse.Position,out var target))return false;
            _combatTestPressedTarget=target;_combatTestClick.Begin(mouse,GetViewport().GetScreenTransform());
            GetViewport().SetInputAsHandled();return true;
        }
        if(_combatTestPressedTarget is not{} pressed)return false;
        _combatTestPressedTarget=null;
        if(_combatTestClick.TryRelease(mouse)&&_adventure.TryHitCombatTest(mouse.Position,out var released)&&released==pressed)
            _adventure.SelectCombatTestTarget(released);
        GetViewport().SetInputAsHandled();return true;
    }
    private bool CanCastCombatTestSkill(int skillId,int level,out string reason)
    {
        if(!CombatTestSnapshotCurrent(out reason))return false;
        if(_combatTestState is not{Map:105,Combat:{} combat} state||!AdventureGameplayReady||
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
        {reason="当前武器不满足服务器 GS 类别要求";return false;}
        if(state.Mana<state.CombatManaCost||state.Stamina<state.CombatStaminaCost)
        {reason="当前内力或体力不足";return false;}
        long elapsed=Math.Max(0,checked((long)Time.GetTicksMsec())-_combatTestSkillClockAt);
        if(_combatTestSkillClockEpoch!=combat.Epoch||combat.CooldownUntilMs-combat.ServerTimeMs>elapsed)
        {reason="技能冷却中";return false;}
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
        if(!CanCastCombatTestSkill(skillId,level,out string reason)){_ui.SetAdventureNotice(reason,true);return;}
        var target=_adventure.SelectedCombatTestTarget!;
        var intent=new CombatTestActionRequest{Action="cast-skill",SkillId=skillId,SkillLevel=level,TargetId=target.EntityId,
            TargetGeneration=target.TargetGeneration,ExpectedTargetRevision=target.TargetRevision,CombatEpoch=target.CombatEpoch};
        if(!SendCombatTestAction(intent))_ui.SetAdventureNotice("技能尚未发出，请等待服务器状态同步",true);
    }
}

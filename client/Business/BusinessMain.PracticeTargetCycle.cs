using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    // NEW explicit selection only. No request, movement, cast or automatic next-target action.
    private bool PracticeTargetCycleInput(InputEvent input)
    {
        if(input is not InputEventKey{Pressed:true,Echo:false,Keycode:Key.Key4} key||
            key.CtrlPressed||key.AltPressed||key.MetaPressed||_combatTestMode||MobileBootstrapEnabled||
            _configuredWorldEntry||!_inAdventure||_ui.Page!="adventure"||_ui.TextFocused||_ui.ModalOpen||
            !_ordinaryActiveSkill||!HasOrdinaryCombatOwnership||_rabbitTrainingState is not{Adopted:true,Practice.Version:2} hunting)return false;
        GetViewport().SetInputAsHandled();
        if(!_authenticated||_leaving||OrdinaryCombatDeathBlocked||!QuanzhouGameplayReady||!_activeSkillOpen||!_adventure.IsReady||
            _activeSkillState is not{Enabled:true,Saved:true,Hp:>0,PendingCastId:""} active||!OrdinaryActiveSkillCurrent(active)||
            _adventureMovement is not{Moving:false,Saved:true,GsMap:100,ClientMap:10025} movement||
            _ordinaryCombatState?.Combat is{PendingCastId.Length:>0}||_pendingActiveSkill is not null||_pendingNoviceHunting is not null||_pendingOrdinaryCombat is not null||
            _pendingAdventureMovement is not null||_pendingStarterStory is not null||
            hunting.CharacterId!=_selected||hunting.CharacterGeneration!=_cachedBusinessState?.Generation||
            hunting.CharacterId!=active.CharacterId||hunting.CharacterGeneration!=active.Generation||
            hunting.MovementSession!=active.MovementSession||hunting.PositionRevision!=active.PositionRevision||
            hunting.CharacterId!=movement.CharacterId||hunting.CharacterGeneration!=movement.CharacterGeneration||
            hunting.MovementSession!=movement.Session||hunting.PositionRevision!=movement.PositionRevision||
            hunting.Session.Length!=64||hunting.SessionExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())
        {_ui.SetAdventureNotice("请先停止行走，等待操作和目标状态同步后再按4选择；不会自动攻击");return true;}
        var alive=hunting.Targets.Where(t=>t.Hp>0&&t.Generation==hunting.Practice.Generation&&t.PracticeTarget is{} reference&&
            reference.CharacterId==hunting.CharacterId&&reference.CharacterGeneration==hunting.CharacterGeneration&&reference.RoundGeneration==hunting.Practice.Generation&&
            ActiveSkillEnvelope.ValidPracticeReference(reference)&&ActiveSkillEnvelope.TargetFor(active,null,reference) is{Lifecycle:"alive"})
            .OrderBy(t=>t.TargetId).ToArray();
        if(alive.Length==0){_ui.SetAdventureNotice("当前确认的技能练功轮已没有存活目标；不会自动开始下一轮");return true;}
        int current=_ordinaryPracticeSkillSelection?.LocalId??(_practiceBasicSelection is{} basic&&basic.Round==hunting.Practice.Generation?basic.Target:0);
        // NEW Shift+4 reverses the same explicit, authenticated target list.
        var chosen=key.ShiftPressed?(alive.LastOrDefault(t=>t.TargetId<current)??alive[^1]):
            (alive.FirstOrDefault(t=>t.TargetId>current)??alive[0]);var next=chosen.PracticeTarget!;long epoch=_activeSkillEpoch;
        var expectedPractice=_ordinaryPracticeSkillSelection;var expectedRabbit=_ordinaryRabbitSelection;
        var expectedBasic=_practiceBasicSelection;bool expectedSelected=_ordinaryTargetSelected;
        bool Current()=>epoch==_activeSkillEpoch&&ReferenceEquals(active,_activeSkillState)&&ReferenceEquals(hunting,_rabbitTrainingState)&&
            ReferenceEquals(movement,_adventureMovement)&&_selected==hunting.CharacterId&&OrdinaryActiveSkillCurrent(active)&&
            _authenticated&&!_leaving&&_activeSkillOpen&&!_ui.ModalOpen&&!_ui.TextFocused&&_ui.Page=="adventure"&&
            _ordinaryPracticeSkillSelection==expectedPractice&&_ordinaryRabbitSelection==expectedRabbit&&
            ReferenceEquals(_practiceBasicSelection,expectedBasic)&&_ordinaryTargetSelected==expectedSelected&&
            _activeSkillState is{PendingCastId:""}&&_ordinaryCombatState?.Combat is not{PendingCastId.Length:>0}&&
            _pendingActiveSkill is null&&_pendingNoviceHunting is null&&_pendingAdventureMovement is null&&_pendingOrdinaryCombat is null&&_pendingStarterStory is null;
        CancelOrdinaryTargetGesture();
        if(!_adventure.PrepareActiveSkill(active,null,next)||!Current())return true;
        ClearPracticeBasicSelection();expectedBasic=null;if(!Current())return true;
        _ordinaryRabbitSelection=null;_ordinaryPracticeSkillSelection=next;_ordinaryTargetSelected=true;expectedRabbit=null;expectedPractice=next;expectedSelected=true;_activeSkillReceipts.Clear();
        _adventure.SyncActiveSkillSnapshot(active,true);if(!Current())return true;
        RefreshOrdinaryCombatCast();if(!Current())return true;
        _ui.SetAdventureNotice($"已选技能练功兔 {next.LocalId} · 1/2施放已有武功，4下一只 / Shift+4上一只；不会自动攻击或靠近；0解除目标");
        return true;
    }
}

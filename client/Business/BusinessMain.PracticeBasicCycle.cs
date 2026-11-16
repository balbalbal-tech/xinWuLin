using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // NEW Version1-only explicit selection. No request, attack, movement or next-round action.
    private bool PracticeBasicCycleInput(InputEvent input)
    {
        if(input is not InputEventKey{Pressed:true,Echo:false,Keycode:Key.Key4} key||
            key.CtrlPressed||key.AltPressed||key.MetaPressed||_combatTestMode||MobileBootstrapEnabled||
            _configuredWorldEntry||!_inAdventure||_ui.Page!="adventure"||_ui.TextFocused||_ui.ModalOpen||
            _rabbitTrainingState is not{Adopted:true,Practice.Version:1,Practice.Generation:>1} state)return false;
        GetViewport().SetInputAsHandled();
        if(!OrdinaryCombatOwner||OrdinaryCombatDeathBlocked||!CanSendNoviceHunting(NoviceHuntingOp.Attack)||
            _pendingOrdinaryCombat is not null||_ordinaryCombatState?.Combat is{PendingCastId.Length:>0}||
            _adventureMovement is not{Moving:false,Saved:true,GsMap:100,ClientMap:10025} movement||
            state.CharacterId!=_selected||state.CharacterGeneration!=_cachedBusinessState?.Generation||
            movement.CharacterId!=state.CharacterId||movement.CharacterGeneration!=state.CharacterGeneration)
        {_ui.SetAdventureNotice("请先停止行走，等待已接受操作和基础练功状态同步，再按4选择；不会自动攻击");return true;}
        var alive=state.Targets.Where(t=>t.Hp>0&&!t.LootAvailable&&t.Generation==state.Practice.Generation&&
            t.GsMap==100&&t.ClientMap==10025&&t.Position.IsFinite).OrderBy(t=>t.TargetId).ToArray();
        if(alive.Length==0){_ui.SetAdventureNotice("本次确认的基础练功轮没有存活目标；不会自动开新轮");return true;}
        int current=_practiceBasicSelection is{} basic&&basic.Character==state.CharacterId&&
            basic.CharacterGeneration==state.CharacterGeneration&&basic.MovementSession==state.MovementSession&&
            basic.Round==state.Practice.Generation?basic.Target:0;
        var target=key.ShiftPressed?(alive.LastOrDefault(t=>t.TargetId<current)??alive[^1]):
            (alive.FirstOrDefault(t=>t.TargetId>current)??alive[0]);
        long epoch=_rabbitTrainingEpoch,connection=_connectionGeneration,authentication=_authenticationGeneration;
        var expected=_practiceBasicSelection;var expectedPractice=_ordinaryPracticeSkillSelection;
        var expectedRabbit=_ordinaryRabbitSelection;bool expectedSelected=_ordinaryTargetSelected;
        bool Current()=>epoch==_rabbitTrainingEpoch&&connection==_connectionGeneration&&authentication==_authenticationGeneration&&
            ReferenceEquals(state,_rabbitTrainingState)&&ReferenceEquals(movement,_adventureMovement)&&
            ReferenceEquals(expected,_practiceBasicSelection)&&expectedPractice==_ordinaryPracticeSkillSelection&&
            expectedRabbit==_ordinaryRabbitSelection&&expectedSelected==_ordinaryTargetSelected&&
            OrdinaryCombatOwner&&!OrdinaryCombatDeathBlocked&&!_ui.TextFocused&&!_ui.ModalOpen&&
            state.CharacterId==_selected&&state.CharacterGeneration==_cachedBusinessState?.Generation&&
            CanSendNoviceHunting(NoviceHuntingOp.Attack)&&_pendingOrdinaryCombat is null&&
            _ordinaryCombatState?.Combat is not{PendingCastId.Length:>0};
        CancelOrdinaryTargetGesture();if(!Current())return true;
        var selection=new PracticeBasicSelection(state.CharacterId,state.CharacterGeneration,state.Practice.Generation,target.TargetId,state.MovementSession);
        _rabbitPressedTarget=0;_rabbitPressedIntent=null;_rabbitTrainingClick.Cancel();
        _practiceBasicSelection=selection;expected=selection;
        _ordinaryTargetSelected=false;expectedSelected=false;
        _ordinaryPracticeSkillSelection=null;expectedPractice=null;_ordinaryRabbitSelection=null;expectedRabbit=null;
        _adventure.SetOrdinaryActiveSkillSelection(false);if(!Current())return true;
        _ui.ObserveOrdinaryRabbitMinimapSelection((selection.Character,selection.CharacterGeneration,selection.Round,selection.Target,selection.MovementSession));
        if(!Current())return true;
        _ui.SetAdventureNotice($"NEW已选基础练功兔 {target.TargetId} · 4下一只 / Shift+4上一只；G单次靠近，3单次普通攻击，0解除；选择本身不攻击、不移动");
        return true;
    }
}

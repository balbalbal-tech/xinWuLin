using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    // NEW manual basic-attack shortcut; never a skill authority or automatic attack loop.
    private sealed record PracticeBasicSelection(uint Character,int CharacterGeneration,int Round,int Target,string MovementSession);
    private PracticeBasicSelection? _practiceBasicSelection;
    private void ClearPracticeBasicSelection()
    {_practiceBasicSelection=null;_ui?.ObserveOrdinaryRabbitMinimapSelection(null);}
    private void ObservePracticeBasicSelection(NoviceHuntingState state)
    {
        if(_practiceBasicSelection is not{} selected)return;
        if(state.CharacterId!=selected.Character||state.CharacterGeneration!=selected.CharacterGeneration||
            state.MovementSession!=selected.MovementSession||state.Session.Length!=64||state.Practice?.Generation!=selected.Round||!state.Targets.Any(t=>t.TargetId==selected.Target&&t.Generation==selected.Round&&t.Hp>0))
            ClearPracticeBasicSelection();
        else _ui.ObserveOrdinaryRabbitMinimapSelection((selected.Character,selected.CharacterGeneration,selected.Round,selected.Target,selected.MovementSession));
    }
    private void ObservePracticeBasicClick(int id,NoviceHuntingPending? previous)
    {
        if(previous is not null||_pendingNoviceHunting is not{Opcode:NoviceHuntingOp.Attack} pending||pending.TargetId!=id||
            _rabbitTrainingState is not{Practice.Generation:>1} state||pending.TargetGeneration!=state.Practice.Generation)return;
        // An explicit basic-practice selection must not retain a separate skill target.
        // Retire only local selection/gesture; never cancel or replay an accepted cast.
        _ordinaryTargetSelected=false;_ordinaryRabbitSelection=null;_ordinaryPracticeSkillSelection=null;CancelOrdinaryTargetGesture();
        var selection=new PracticeBasicSelection(state.CharacterId,state.CharacterGeneration,state.Practice.Generation,id,state.MovementSession);
        _practiceBasicSelection=selection;
        bool Current()=>ReferenceEquals(_practiceBasicSelection,selection)&&ReferenceEquals(_rabbitTrainingState,state)&&ReferenceEquals(_pendingNoviceHunting,pending)&&NoviceHuntingOwnerCurrent(pending);
        _adventure.SetOrdinaryActiveSkillSelection(false);
        if(!Current())return;
        _ui.ObserveOrdinaryRabbitMinimapSelection((state.CharacterId,state.CharacterGeneration,state.Practice.Generation,id,state.MovementSession));
        if(!Current())return;
        _ui.SetAdventureNotice($"已选练功兔 {id} · NEW：按数字3单次普通攻击；等待回包，不能长按连击；G向上次确认位置步行；0解除目标");
    }
    private bool PracticeBasicShortcut(InputEvent input)
    {
        if(PracticeBasicCycleInput(input))return true;
        if(PracticeApproachShortcut(input))return true;
        if(input is not InputEventKey{Pressed:true,Echo:false,Keycode:Key.Key3} key||
            key.CtrlPressed||key.AltPressed||key.ShiftPressed||key.MetaPressed||_combatTestMode||MobileBootstrapEnabled||
            _configuredWorldEntry||!_inAdventure||_ui.Page!="adventure"||_ui.TextFocused||_ui.ModalOpen||
            _practiceBasicSelection is not{} selected||_rabbitTrainingState is not{} state)return false;
        ObservePracticeBasicSelection(state);
        if(_practiceBasicSelection is null||state.CharacterId!=_selected||state.CharacterGeneration!=_cachedBusinessState?.Generation)return false;
        // Consume this explicit key once. Existing admission still owns pending, range, session and cooldown checks.
        GetViewport().SetInputAsHandled();
        AttackNoviceHuntingTarget(selected.Target);
        return true;
    }
}

using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // NEW explicit one-shot walk to an admitted snapshot position, never chase or attack.
    private bool PracticeApproachShortcut(InputEvent input)
    {
        if(input is not InputEventKey{Pressed:true,Echo:false,Keycode:Key.G} key||
            key.CtrlPressed||key.AltPressed||key.ShiftPressed||key.MetaPressed||_combatTestMode||MobileBootstrapEnabled||
            _configuredWorldEntry||!_inAdventure||_ui.Page!="adventure"||_ui.TextFocused||_ui.ModalOpen||
            _practiceBasicSelection is null&&_ordinaryPracticeSkillSelection is null)return false;
        GetViewport().SetInputAsHandled();
        var state=_rabbitTrainingState;var movement=_adventureMovement;
        if(state is not{Adopted:true,Practice.Generation:>1}||movement is not{Moving:false,Saved:true,GsMap:100,ClientMap:10025}||
            !_authenticated||_leaving||state.CharacterId!=_selected||state.CharacterGeneration!=_cachedBusinessState?.Generation||
            state.CharacterId!=movement.CharacterId||state.CharacterGeneration!=movement.CharacterGeneration||
            state.MovementSession!=movement.Session||state.PositionRevision!=movement.PositionRevision||state.Session.Length!=64||
            state.SessionExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()||
            _pendingNoviceHunting is not null||_pendingActiveSkill is not null||_pendingOrdinaryCombat is not null||
            _activeSkillState is{PendingCastId.Length:>0}||_ordinaryCombatState?.Combat is{PendingCastId.Length:>0}||
            !QuanzhouGameplayReady||!_adventure.IsReady||!CanSendAdventureMovement(AdventureMovementOp.Move))
        {_ui.SetAdventureNotice("当前不能靠近：请等待已接受操作与位置同步完成，再明确重选目标");return true;}
        NoviceHuntingTarget? target=null;
        if(_ordinaryPracticeSkillSelection is{} practice)
        {
            if(_practiceBasicSelection is null&&_ordinaryTargetSelected&&state.Practice.Version==2&&
                practice.CharacterId==state.CharacterId&&practice.CharacterGeneration==state.CharacterGeneration&&
                practice.RoundGeneration==state.Practice.Generation&&_activeSkillState is{} active&&
                OrdinaryActiveSkillCurrent(active)&&ActiveSkillEnvelope.TargetFor(active,null,practice) is{Lifecycle:"alive"})
                target=state.Targets.SingleOrDefault(t=>t.PracticeTarget==practice&&t.Generation==practice.RoundGeneration);
        }
        else if(_practiceBasicSelection is{} basic&&basic.Character==state.CharacterId&&basic.CharacterGeneration==state.CharacterGeneration&&
            basic.MovementSession==state.MovementSession&&basic.Round==state.Practice.Generation)
            target=state.Targets.SingleOrDefault(t=>t.TargetId==basic.Target&&t.Generation==basic.Round);
        if(target is not{Hp:>0,GsMap:100,ClientMap:10025}||!target.Position.IsFinite)
        {_ui.SetAdventureNotice("所选练功生命已失效，请重新选择；不会追踪新一轮目标");return true;}
        // No await, retained callback, target subscription or completion attack. Existing
        // movement dispatch retires combat selection and owns path/session/recovery checks.
        MoveAdventure(target.Position);
        return true;
    }
}

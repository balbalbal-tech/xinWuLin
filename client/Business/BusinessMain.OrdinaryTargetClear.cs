using Godot;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private long _ordinaryTargetClearRender;
    private (long Epoch,long Connection,long Authentication,uint Character)? _ordinaryClearedRelease;
    // NEW local selection cancellation only. Accepted actions and receipts remain intact.
    private bool OrdinaryTargetClearInput(InputEvent input)
    {
        if(input is InputEventMouseButton{ButtonIndex:MouseButton.Left} pointer&&_ordinaryClearedRelease is{} release)
        {
            _ordinaryClearedRelease=null;
            if(!pointer.Pressed&&release.Epoch==_activeSkillEpoch&&release.Connection==_connectionGeneration&&
                release.Authentication==_authenticationGeneration&&release.Character==_selected)
            {GetViewport().SetInputAsHandled();return true;}
        }
        if(input is not InputEventKey{Pressed:true,Echo:false,Keycode:Key.Key0} key||
            key.CtrlPressed||key.AltPressed||key.ShiftPressed||key.MetaPressed||
            _combatTestMode||MobileBootstrapEnabled||_configuredWorldEntry||!OrdinaryCombatOwner||
            _ui.TextFocused||_ui.ModalOpen||
            (!_ordinaryTargetSelected&&_ordinaryRabbitSelection is null&&_ordinaryPracticeSkillSelection is null&&
             _practiceBasicSelection is null&&!_ordinaryTargetPressed&&_rabbitPressedTarget==0))return false;
        GetViewport().SetInputAsHandled();
        long epoch=_activeSkillEpoch,connection=_connectionGeneration,authentication=_authenticationGeneration;
        uint character=_selected;int? generation=_cachedBusinessState?.Generation;
        var state=_activeSkillState;var view=_adventure;var ui=_ui;
        long render=++_ordinaryTargetClearRender;
        if(_ordinaryPointerDown)
            _ordinaryClearedRelease=(epoch,connection,authentication,character);
        _ordinaryTargetSelected=false;_ordinaryRabbitSelection=null;_ordinaryPracticeSkillSelection=null;
        _practiceBasicSelection=null;CancelOrdinaryTargetGesture();
        _rabbitPressedTarget=0;_rabbitPressedIntent=null;_rabbitTrainingClick.Cancel();
        _starterPressedNpc="";_starterNpcClick.Cancel();
        _adventureClick.Cancel();
        bool Current()=>render==_ordinaryTargetClearRender&&epoch==_activeSkillEpoch&&connection==_connectionGeneration&&
            authentication==_authenticationGeneration&&character==_selected&&generation==_cachedBusinessState?.Generation&&
            ReferenceEquals(state,_activeSkillState)&&ReferenceEquals(view,_adventure)&&ReferenceEquals(ui,_ui)&&
            OrdinaryCombatOwner&&!_ordinaryTargetSelected&&_ordinaryRabbitSelection is null&&
            _ordinaryPracticeSkillSelection is null&&_practiceBasicSelection is null&&!_ordinaryTargetPressed&&
            _rabbitPressedTarget==0&&_rabbitPressedIntent is null;
        ui.ObserveOrdinaryRabbitMinimapSelection(null);if(!Current())return true;
        view.SetOrdinaryActiveSkillSelection(false);if(!Current())return true;
        RefreshOrdinaryCombatCast();if(!Current())return true;
        ui.SetAdventureNotice("已解除本地目标选择；已提交的攻击仍由服务器处理。请重新单击目标选择");
        return true;
    }
}

using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    public event Action<OrdinaryCombatState>? OrdinaryGasRecoveryRequested;
    private Button? _ordinaryGasRecoveryButton;
    private Action? _ordinaryGasRecoveryHandler;
    private OrdinaryCombatState? _ordinaryGasRecoveryShown;
    private long _ordinaryGasRecoveryEpoch;
    private bool _ordinaryGasRecoveryBusy;
    public void SetOrdinaryGasRecoveryBusy(bool busy)
    {_ordinaryGasRecoveryBusy=busy;ObserveOrdinaryGasRecovery(_ordinaryGasRecoveryShown);}
    private void ObserveOrdinaryGasRecovery(OrdinaryCombatState? state)
    {
        long epoch=++_ordinaryGasRecoveryEpoch;
        var old=_ordinaryGasRecoveryButton;var oldHandler=_ordinaryGasRecoveryHandler;_ordinaryGasRecoveryHandler=null;
        if(old is not null&&GodotObject.IsInstanceValid(old)&&oldHandler is not null)old.Pressed-=oldHandler;
        _ordinaryGasRecoveryShown=state;
        if(Page!="adventure"||state is not{Enabled:true,Upgrade35.Completed:true,Combat.Target:not null})
        {
            _ordinaryGasRecoveryButton=null;_ordinaryGasRecoveryBusy=false;
            if(old is not null&&GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())old.QueueFree();return;
        }
        if(WantedEnvelopeProbeOnly)return;
        if(old is null||!GodotObject.IsInstanceValid(old)||old.IsQueuedForDeletion())
        {
            var regions=_adventureHud?.Object("MainWindow")?.GetNodeOrNull<Control>("AdventureHudRegions");
            if(regions is null||!GodotObject.IsInstanceValid(regions)||regions.IsQueuedForDeletion())return;
            var created=new Button{Name="OrdinaryGasRecovery",Text="NEW：恢复练习气（0 → 10）",Disabled=true};
            Ui.Anchor(created,LayoutPreset.TopLeft,new Vector2(500,466),new Vector2(310,32));
            if(epoch!=_ordinaryGasRecoveryEpoch||!ReferenceEquals(_ordinaryGasRecoveryShown,state)){created.QueueFree();return;}
            _ordinaryGasRecoveryButton=created;regions.AddChild(created);
            if(epoch!=_ordinaryGasRecoveryEpoch||!ReferenceEquals(_ordinaryGasRecoveryButton,created)||!GodotObject.IsInstanceValid(created)||created.IsQueuedForDeletion())return;
            old=created;
        }
        var button=old;
        bool Current()=>epoch==_ordinaryGasRecoveryEpoch&&ReferenceEquals(_ordinaryGasRecoveryShown,state)&&ReferenceEquals(_ordinaryGasRecoveryButton,button)&&GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion()&&Page=="adventure";
        button.TooltipText="NEW有限规则：两课、罗汉拳2级及原十兔完成后，靠近木桩，气为0且最后施放结束至少10服务器秒，手动恢复至10；最多3次。不代表持续休息，不补HP/精力、不换木桩、不增加32次总施放上限或奖励。服务器确认资格。";
        if(!Current())return;
        var combat=state.Combat!;
        button.Disabled=_ordinaryGasRecoveryBusy||!state.Saved||!combat.Saved||combat.Gas!=0||combat.MaxGas!=10||(combat.GasRecoveries?.Count??0)>=3||combat.PendingCastId.Length!=0||combat.NextCastSequence is <2 or >32;
        if(!Current())return;
        Action pressed=()=>{if(!Current()||button.Disabled)return;_ordinaryGasRecoveryBusy=true;button.Disabled=true;if(Current())OrdinaryGasRecoveryRequested?.Invoke(state);};
        _ordinaryGasRecoveryHandler=pressed;button.Pressed+=pressed;
    }
}

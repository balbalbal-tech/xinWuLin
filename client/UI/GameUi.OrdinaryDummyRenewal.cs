using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    public event Action<OrdinaryCombatState>? OrdinaryDummyRenewalRequested;
    private Button? _ordinaryDummyRenewalButton;
    private Action? _ordinaryDummyRenewalHandler;
    private OrdinaryCombatState? _ordinaryDummyRenewalShown;
    private long _ordinaryDummyRenewalEpoch;
    private bool _ordinaryDummyRenewalBusy;
    public void SetOrdinaryDummyRenewalBusy(bool busy)
    {_ordinaryDummyRenewalBusy=busy;ObserveOrdinaryDummyRenewal(_ordinaryDummyRenewalShown);}
    private void ObserveOrdinaryDummyRenewal(OrdinaryCombatState? state)
    {
        long epoch=++_ordinaryDummyRenewalEpoch;
        var old=_ordinaryDummyRenewalButton;var oldHandler=_ordinaryDummyRenewalHandler;_ordinaryDummyRenewalHandler=null;
        if(old is not null&&GodotObject.IsInstanceValid(old)&&oldHandler is not null)old.Pressed-=oldHandler;
        _ordinaryDummyRenewalShown=state;
        if(Page!="adventure"||state is not{Enabled:true,Upgrade35.Completed:true,Combat.Target:not null})
        {
            _ordinaryDummyRenewalButton=null;_ordinaryDummyRenewalBusy=false;
            if(old is not null&&GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())old.QueueFree();return;
        }
        if(WantedEnvelopeProbeOnly)return;
        if(old is null||!GodotObject.IsInstanceValid(old)||old.IsQueuedForDeletion())
        {
            var regions=_adventureHud?.Object("MainWindow")?.GetNodeOrNull<Control>("AdventureHudRegions");
            if(regions is null||!GodotObject.IsInstanceValid(regions)||regions.IsQueuedForDeletion())return;
            var created=new Button{Name="OrdinaryDummyRenewal",Text="NEW：更换已击倒木桩（不补气）",Disabled=true};
            Ui.Anchor(created,LayoutPreset.TopLeft,new Vector2(500,430),new Vector2(310,32));
            if(epoch!=_ordinaryDummyRenewalEpoch||!ReferenceEquals(_ordinaryDummyRenewalShown,state)){created.QueueFree();return;}
            _ordinaryDummyRenewalButton=created;regions.AddChild(created);
            if(epoch!=_ordinaryDummyRenewalEpoch||!ReferenceEquals(_ordinaryDummyRenewalButton,created)||!GodotObject.IsInstanceValid(created)||created.IsQueuedForDeletion())return;
            old=created;
        }
        var button=old;
        bool Current()=>epoch==_ordinaryDummyRenewalEpoch&&ReferenceEquals(_ordinaryDummyRenewalShown,state)&&ReferenceEquals(_ordinaryDummyRenewalButton,button)&&GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion()&&Page=="adventure";
        button.TooltipText="NEW有限教学：两课及罗汉拳2级后，原十兔已击倒；靠近木桩，击倒后至少等待服务器5秒。只换木桩生命，不补气、不增加32次总施放上限、不发经验或奖励。实际资格由服务器确认。";
        if(!Current())return;
        var combat=state.Combat!;
        button.Disabled=_ordinaryDummyRenewalBusy||!state.Saved||!combat.Saved||combat.Target!.Hp!=0||combat.Target.Lifecycle!="dead"||combat.PendingCastId.Length!=0||combat.NextCastSequence is <2 or >32;
        if(!Current())return;
        Action pressed=()=>{if(!Current()||button.Disabled)return;_ordinaryDummyRenewalBusy=true;button.Disabled=true;if(Current())OrdinaryDummyRenewalRequested?.Invoke(state);};
        _ordinaryDummyRenewalHandler=pressed;button.Pressed+=pressed;
    }
}

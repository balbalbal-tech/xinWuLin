using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Explicit client-only NEW display experiment. The accepted gameplay controller remains sole authority.
public partial class NewConfiguredWorldMain
{
    private NewWorldSourceMotionPresentation? sourceMotion;
    private NewWorldCombatMotionScope? sourceMotionScope;
    private NewWorldCombatMotionScope? CurrentSourceMotionScope => options?.SourceMotionEnabled==true&&
        combatJoined&&ready&&position is not null&&combatClient.Published.Count==210&&combatClient.InstanceId.Length==32
        ?new(generation,position.MapEpoch,combatClient.InstanceId):null;
    private void ObserveSourceMotionHealth(IReadOnlyCollection<NewConfiguredCombatHealthRow> admittedRows)
    {
        if(CurrentSourceMotionScope is not{} scope||hero is null||presentation is null)return;
        if(sourceMotion is null)
        {sourceMotion=new NewWorldSourceMotionPresentation{Name="NewWorldSourceMotionPresentation"};AddChild(sourceMotion);}
        if(sourceMotionScope!=scope)
        {
            sourceMotion.Clear();sourceMotionScope=scope;
            // Resolve against current presentation and epoch, never retain a retired target actor.
            sourceMotion.Bind(scope,hero,id=>presentation?.ResolveNewWorldMotionTarget(scope.MapEpoch,id));
        }
        sourceMotion.AcceptedFullHealth(scope,combatClient.PublishedRevision,admittedRows);
        SetMeta("new_world_source_motion",sourceMotion.Diagnostic);
    }
    private void ObserveSourceMotionIssued(NewConfiguredCombatAttack request)
    {
        if(CurrentSourceMotionScope is{} scope&&sourceMotionScope==scope&&sourceMotion is not null&&
            combatClient.Published.TryGetValue(request.EntityId,out var before))
            sourceMotion.Issued(scope,request,before,combatClient.PublishedRevision);
    }
    private void ObserveSourceMotionResult(NewConfiguredCombatResult result)
    {
        if(CurrentSourceMotionScope is{} scope&&sourceMotionScope==scope&&sourceMotion is not null)
            sourceMotion.AcceptedResult(scope,result);
    }
    private void CancelSourceMotion()
    {CancelAll31Motion();if(options?.SourceMotionEnabled==true)sourceMotion?.Cancel();}
    private void ClearSourceMotion()
    {ClearAll31Motion();sourceMotion?.Clear();sourceMotionScope=null;}
    // _Input precedes GUI dispatch and _UnhandledInput: click/key interruption retires the previous
    // receipt owner BEFORE replacement intents, except Escape consumed by the visible HUD menu.
    public override void _Input(InputEvent input)
    {
        if(sourceHud?.TryDismissMenu(input)==true){GetViewport().SetInputAsHandled();return;}
        ObserveClickAttackInput(input);ObserveNpcApproachInput(input);
        if(options?.SourceMotionEnabled!=true&&options?.All31MotionEnabled!=true)return;
        if(input is InputEventMouseButton{Pressed:true}||input is InputEventKey{Pressed:true,Echo:false}||
            input is InputEventScreenTouch{Pressed:true})CancelSourceMotion();
    }
    public override void _Notification(int what)
    {
        if(what==NotificationWMWindowFocusOut||what==NotificationApplicationFocusOut||what==NotificationWMCloseRequest){CancelClickAttack();CancelNpcApproach();CancelSourceMotion();}
    }
}

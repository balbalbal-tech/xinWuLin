using Godot;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
    private Button? explorerStopButton;
    private long explorerStopSequence;
    private (int Generation,long RequestId,long Epoch,long Revision)? explorerStopPending;
    private double explorerStopSeconds;
    private bool ExplorerStopProfile=>options is{} value&&!value.CombatEnabled&&!value.All31CombatEnabled&&!value.ManualLevelEnabled&&
        !value.GuideEnabled&&!value.FieldAiEnabled&&!value.PlayerHealthEnabled&&!value.GenericTalkEnabled&&!value.KillTaskEnabled&&
        !SourceTalkFamilyEnabled&&!OrdinaryPlayerLifeEnabled&&!ordinaryMotionWire.Negotiated&&
        !trainingEquipmentNegotiated&&!inventoryNegotiated&&!defaultGenericNegotiated;
    private bool ExplorerStopAllowed=>ExplorerStopProfile&&!gracefulExitStarted&&!exiting&&connection.Connected&&ready&&
        position is not null&&position.MapEpoch==mountedEpoch&&map is not null&&PlayerHealthAllowsAction&&
        !travelSent&&commandRevision is null&&queuedMove is null&&explorerStopPending is null&&
        !BasicAttackModalOpen&&npcClient.Pending is null;
    private void CreateExplorerStopButton(Control actions)
    {
        explorerStopButton=new Button{Name="ConfiguredExplorerStop",Text="停止步行",Disabled=true,
            TooltipText="NEW 只读探索世界：请求服务器在当前位置停止已发送步行，并取消后续传送/NPC意图。需要支持停止请求的新服务端；不适用于战斗或手动成长模式。"};
        actions.AddChild(explorerStopButton);explorerStopButton.Pressed+=RequestExplorerStop;
    }
    private void RefreshExplorerStop(double delta)
    {
        if(explorerStopButton is not null&&GodotObject.IsInstanceValid(explorerStopButton))
        {
            explorerStopButton.Visible=ExplorerStopProfile;
            explorerStopButton.Disabled=!ExplorerStopAllowed;
            // NEW local request feedback, not a confirmed stop or an extra action.
            explorerStopButton.Text=explorerStopPending is not null?"等待停止确认…":"停止步行";
        }
        if(explorerStopPending is not null&&(explorerStopSeconds+=delta)>10)
        {RetireExplorerStop();Fail("停止步行未获确认；请重新连接核对服务器位置，不自动重试");}
    }
    private void RequestExplorerStop()
    {
        if(!ExplorerStopAllowed||position is not{} current)return;
        if(explorerStopSequence==long.MaxValue){status.Text="停止请求序号耗尽；请退出后重新进入。";return;}
        CancelRecordedTaskNavigation();CancelNpcApproach();CancelClickAttack();CloseNpc();
        pendingPortal=null;queuedMove=null;worldMap.ClearPointWalkFeedback();
        long requestId=++explorerStopSequence;
        explorerStopPending=(generation,requestId,current.MapEpoch,current.Revision);explorerStopSeconds=0;
        commandRevision=current.Revision;commandEpoch=current.MapEpoch;
        status.Text="已请求停止步行，等待服务器确认。";
        _=connection.SendAsync(NewConfiguredWorldStopProtocol.Request,new NewConfiguredWorldStopRequest(requestId,current.MapEpoch,current.Revision));
        RefreshExplorerStop(0);
    }
    private void AcceptExplorerStop(NewConfiguredWorldStopResult result)
    {
        if(explorerStopPending is not{} pending||pending.Generation!=generation||result.RequestId!=pending.RequestId)return;
        if(result.Position is null||string.IsNullOrEmpty(result.Code)||result.Code.Length>128)throw new InvalidDataException("configured_world_stop_receipt_shape");
        NewConfiguredWorldContract.Validate(result.Position);
        if(result.Accepted&&(result.Code!="Stopped"||position is null||result.Position.ClientMapId!=position.ClientMapId||
            result.Position.MapEpoch!=pending.Epoch||result.Position.Revision!=checked(pending.Revision+1)))
            throw new InvalidDataException("configured_world_stop_receipt_scope");
        RetireExplorerStop();
        if(result.Accepted){AcceptPosition(result.Position);status.Text="服务器已确认停止步行；后续传送/NPC意图已取消。";}
        else{if(commandEpoch==pending.Epoch&&commandRevision==pending.Revision)commandRevision=null;status.Text="停止步行未完成："+result.Code;}
        RefreshExplorerStop(0);
    }
    private void RetireRejectedExplorerStop(NewConfiguredWorldRejected rejected)
    {if(explorerStopPending is{} pending&&pending.Generation==generation&&pending.Epoch==rejected.MapEpoch)RetireExplorerStop();}
    private void RetireExplorerStop()
    {
        explorerStopPending=null;explorerStopSeconds=0;
        // Retirement may precede the next refresh or follow control disposal.
        if(explorerStopButton is not null&&GodotObject.IsInstanceValid(explorerStopButton))
            explorerStopButton.Text="停止步行";
    }
}

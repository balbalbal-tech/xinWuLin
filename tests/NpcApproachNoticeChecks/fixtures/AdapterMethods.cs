// Complete exact production method slices; external fields/callees are the explicit fixture facade.
using Godot;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
private void CancelNpcApproachCore(){CancelGuideDestination();npcApproach.Cancel();npcApproachEntityId=0;CancelTaskTrackerApproach();}

private void ObserveNpcApproachInput(InputEvent input)
    {
        ObserveTaskNavigationInput(input);
        ObserveGuideDestinationInput(input);
        if(!npcApproach.HasPending)return;
        bool cancel=input is InputEventMouseButton{Pressed:true,ButtonIndex:MouseButton.Left or MouseButton.Right or MouseButton.Middle}||input is InputEventScreenTouch{Pressed:true}||
            input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape or Key.Space or Key.M or Key.Key1 or Key.Kp1};
        if(!cancel)return;
        if(npcApproachNotice is{} notice&&notice.IntentId==npcApproach.CurrentId){CancelNpcApproachForInput();return;}
        // No ordinary notice owner: preserve the prior tracker/other input behavior.
        CancelNpcApproach();
        if(input is InputEventKey{Keycode:Key.Escape or Key.Space})status.Text="已取消NPC靠近意图；已发送的步行仍由服务器处理，不会自动打开对话";
    }

private void RequestNpcInteraction(uint entityId)
    {
        CancelNpcApproach();
        if(!NpcApproachAdmitted||position is null||map is null||npcSource is null||travelSent)return;
        var target=roster.SingleOrDefault(x=>x.Entity.EntityId==entityId&&x.Entity.IsNpc&&x.Alive);if(target is null)return;
        if(commandRevision is not null||queuedMove is not null)
        {status.Text="NEW NPC：上次行走请求尚未确认；已取消旧靠近意图，请稍后重新点击";return;}
        double contactLimit=NpcInteractionContactLimit(target);
        double dx=position.X-target.Entity.X,dz=position.Z-target.Entity.Z;
        if(dx*dx+dz*dz<=contactLimit*contactLimit)
        {OpenNpc(entityId);return;}
        // Close the old UI/capabilities BEFORE Begin. Self-issued movement must not call CloseNpc again.
        CloseNpc();pendingPortal=null;
        if(!map.TryConfiguredNpcApproachWithinContact(position,target,contactLimit,out var plan)||CurrentNpcApproachOwner() is not{} owner)
        {status.Text="NEW NPC：当前原导航没有可用的有界靠近路线，请点击地面走近后重试；未移动NPC或打开任务";return;}
        var issued=npcApproach.Begin(owner,position,target,plan);if(issued is null)return;npcApproachEntityId=target.Entity.EntityId;
        // Exactly the ordinary movement queue/handler. It still owns the network request and server path.
        queuedMove=(issued.Request.TargetX,issued.Request.TargetZ);FlushMove();
        if(commandEpoch!=issued.Request.MapEpoch||commandRevision!=issued.Request.Revision||queuedMove is not null)
        {npcApproach.CancelIfCurrent(issued.IntentId,NewConfiguredNpcApproachEnd.Unavailable);return;}
        PresentNpcApproachRunning(issued.IntentId,$"NEW 正在靠近 {target.Entity.Name}；真实到达后仅打开来源菜单。Esc/空格/新点击取消，不会自动接取或提交任务");
    }

private void TickNpcApproachCore()
    {
        if(!npcApproach.HasPending){npcApproachEntityId=0;CancelTaskTrackerApproach();return;}
        bool navigating=taskNavigationApproachId!=0;
        if(navigating&&!TaskNavigationNpcCurrent()){CancelRecordedTaskNavigation();return;}
        bool tracked=trackerApproach.Current is not null;
        if(tracked&&!TaskTrackerApproachCurrent()){CancelNpcApproach();return;}
        if(position is null||CurrentNpcApproachOwner() is not{} owner){CancelNpcApproach();return;}
        if(tracked&&trackerApproach.TryRequestRead(position.Revision,TaskTrackerApproachCurrent(),
            commandRevision is null&&queuedMove is null,manualLevel.AuthenticatedCharacterId is null))manualLevel.RequestRefresh();
        var target=roster.SingleOrDefault(x=>x.Entity.EntityId==npcApproachEntityId);
        if(npcApproach.TryTakeOpen(owner,position,target,NpcApproachAdmitted,
            travelSent||pendingPortal is not null||NpcApproachModalOpen||npcClient.Pending is not null||tracked&&InventoryOpen,
            commandRevision is not null||queuedMove is not null||navigating&&!TaskTrackerApproachSettled()||tracked&&(!TaskTrackerCanInspect()||!TaskTrackerApproachSettled()),out var open)&&open is not null)
        {if(navigating){if(open.IntentId==taskNavigationApproachId&&TaskNavigationNpcCurrent())CompleteRecordedTaskNavigation();else CancelRecordedTaskNavigation();}else if(tracked)CompleteTaskTrackerApproach(open);else OpenNpc(open.Target.Entity.EntityId);} // Intent already retired; tracker may issue only readonly Inspect.
        if(!npcApproach.HasPending){npcApproachEntityId=0;CancelTaskTrackerApproach();}
    }

private void FlushMove()
    {
        if(!PlayerHealthAllowsAction||!ready||travelSent||position is null||commandRevision is not null||queuedMove is not{ } target)return;
        queuedMove=null;commandRevision=position.Revision;commandEpoch=position.MapEpoch;
        _=connection.SendAsync(NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(position.MapEpoch,position.Revision,target.X,target.Z));
    }

private void CancelGuideDestination(){guideDestination.Cancel();guideDestinationRow=null;}
}

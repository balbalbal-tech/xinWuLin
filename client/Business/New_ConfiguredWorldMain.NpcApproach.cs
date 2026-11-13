using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

public partial class NewConfiguredWorldMain
{
    private readonly NewConfiguredNpcApproachIntent npcApproach=new();private uint npcApproachEntityId;
    // Shared with future multi-map Travel: this retires automatic dialogue, not an accepted server path.
    private void CancelNpcApproachCore(){CancelGuideDestination();npcApproach.Cancel();npcApproachEntityId=0;CancelTaskTrackerApproach();}
    private bool NpcApproachModalOpen=>default1267State.IsOpen||TrainingEquipmentOpen||CharacterOpen||worldMap.IsOpen||npcView.IsOpen||questClient.IsOpen||quest1202.IsOpen||guide1203.IsOpen||manualLevel.IsOpen||GenericTalkOpen;
    private bool NpcApproachAdmitted=>!exiting&&connection.Connected&&ready&&PlayerHealthAllowsAction&&!PlayerHealthHeroDead&&
        position is not null&&world is not null&&map is not null&&mountedEpoch==position.MapEpoch&&nextPage==pages&&pages>0&&
        (options?.All31CombatEnabled!=true||all31Client.HasPublished&&all31Client.Ready)&&
        (options?.CombatEnabled!=true||combatClient.Ready);
    private NewConfiguredNpcApproachOwner? CurrentNpcApproachOwner()
    {
        if(world is null)return null;var lease=connection.CaptureReceiveLease();if(!lease.CanDrain)return null;
        return new(connection,lease.Generation,generation,options?.FieldAiEnabled==true?fieldAiServerGeneration:guideServerGeneration,world);
    }
    // Observe before GUI dispatch so an explicit UI click or rejected replacement action still cancels.
    // Never consume the event: existing controls, picks and gameplay handlers keep their normal priority.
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
    // Use the exact negotiated source NPC identities for the existing server's
    // 1.5 task contact boundary; ordinary unrelated NPCs retain their old limit.
    private double NpcInteractionContactLimit(NewConfiguredEntityState target)=>NewKillTaskClientAdmission.ContactLimit(
        defaultGenericNegotiated||options?.KillTaskEnabled==true,defaultGenericNegotiated?defaultComposite?.Kill:killTaskInput?.Kill,target,
        NewConfiguredTalkFamilyApproachContact.Limit(defaultGenericNegotiated||SourceTalkFamilyEnabled,defaultGenericNegotiated?defaultGenericBinding:talkFamilyBinding,target));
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
    private bool TaskTrackerApproachSettled()
    {
        if(position is not{} p||!npcApproach.HasExactDestination(p))return false;
        // Legacy/no-negotiation still requires the exact native destination, never a cleared ACK alone.
        if(!ordinaryMotionWire.Negotiated)return true;
        return ordinaryMotionWire.Matches(MotionReceiveLease())&&ordinaryMotionWire.Owner is{} owner&&
            ReferenceEquals(ordinaryMotionActor,hero)&&ordinaryMotionActor is not null&&
            GodotObject.IsInstanceValid(ordinaryMotionActor)&&ordinaryMotionActor.AuthoritativeMotionArrivedAt(owner,p.Revision,p.X,p.Z);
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
}

// UX endpoint selection only, not career eligibility or a server task capability.
// A source NPC can expose other choices: only explicit family mode plus this
// owned family NPC identity narrows approach; no task is accepted automatically.
internal static class NewConfiguredTalkFamilyApproachContact
{
    internal static double Limit(bool familyEnabled,NewTalkFamilyBindingInput? binding,NewConfiguredEntityState target)
    {
        if(!familyEnabled||binding is null||!target.Alive||target.Generation<=0||!target.Entity.IsNpc)return NewConfiguredNpcApproachPlan.LocalContactLimit;
        foreach(var definition in binding.Definitions)
            if(Matches(definition.Publisher,target)||Matches(definition.Verifier,target))return 1.5;
        return NewConfiguredNpcApproachPlan.LocalContactLimit;
    }
    private static bool Matches(NewTalkFamilyDisplayNpc source,NewConfiguredEntityState target)
    {
        var e=target.Entity;return e.EntityId==source.EntityId&&e.SourceId==source.SpawnId&&e.PrototypeId==source.PrototypeId&&
            e.ClientMapId==source.MapId&&e.SourceRecordSha256==source.SourceSha256&&e.Name==source.Name&&
            e.X==source.X&&e.Y==source.Y&&e.Z==source.Z&&e.Heading==source.Heading;
    }
}

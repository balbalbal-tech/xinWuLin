using Jianxia2.MobileMetric;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private sealed class RootEnemyReturnHome(MobileOrdinaryMapEntry npc,long frame,MetricPoint home)
    {
        internal readonly MobileOrdinaryMapEntry Npc=npc;
        internal readonly object Creation=npc.CreationIdentity;
        internal readonly long StartedFrame=frame;
        internal readonly MetricPoint Home=home;
        internal long NextPlanFrame=frame;
        internal int Plans;
    }
    private RootEnemyReturnHome? _mobileRootEnemyReturnHome;
    private bool RootEnemyReturnHomeCurrent(RootEnemyReturnHome held)=>
        held.Npc.MapId==8&&held.Npc.Subject.SourceNpcId==28732&&held.Npc.LoadedWorld is{IsRetired:false}&&
        held.Npc.Creature.Live&&held.Npc.Creature.RootEnemyChaseEnabled&&
        ReferenceEquals(held.Npc.CreationIdentity,held.Creation)&&
        ReferenceEquals(held.Npc.Creature.CreationIdentity,held.Creation)&&
        ReferenceEquals(_mobileOrdinaryMaps?.Find(8,28732),held.Npc)&&!held.Npc.Creature.Capture().IsDead;
    private void BeginRootEnemyReturnHome(RootEnemyEngagement retired)
    {
        // Retirement stops the old FIFO first. Never mint an engagement or replay its cause.
        if(_disposed||!retired.Peer.BladeRootEnemyChaseAccepted||_mobileCore is null||_mobileRootEnemyEngagement is not null)return;
        var creature=retired.Npc.Creature;
        if(!creature.Live||!ReferenceEquals(creature.CreationIdentity,retired.NpcCreation))return;
        var config=creature.Capture().Configuration;
        var held=new RootEnemyReturnHome(retired.Npc,_mobileCore.Frame,new(config.X,config.Z));
        if(RootEnemyReturnHomeCurrent(held))_mobileRootEnemyReturnHome=held;
    }
    private void StopRootEnemyReturnHomeMotion(RootEnemyReturnHome held)
    {
        if(!RootEnemyReturnHomeCurrent(held))return; // Death/disposal already retires the source FIFO.
        var creature=held.Npc.Creature;
        var stop=creature.StopRootEnemyChase(held.Creation,creature.Capture().Revision);
        if(stop is not null)PublishMobileRootEnemyChaseWalk(stop);
    }
    private void PauseRootEnemyReturnHome(MobileOrdinaryMapEntry npc)
    {
        if(_mobileRootEnemyReturnHome is not{} held||!ReferenceEquals(held.Npc,npc)||
            !ReferenceEquals(held.Creation,npc.CreationIdentity))return;
        try{StopRootEnemyReturnHomeMotion(held);}
        catch{EnterMobileGlobalRecovery();throw;}
    }
    private void CancelRootEnemyReturnHome(MobileOrdinaryMapEntry npc)
    {
        if(_mobileRootEnemyReturnHome is not{} held||!ReferenceEquals(held.Npc,npc))return;
        try{StopRootEnemyReturnHomeMotion(held);}
        catch{EnterMobileGlobalRecovery();throw;}
        finally{_mobileRootEnemyReturnHome=null;}
    }
    private void CompleteMobileRootEnemyReturnHome()
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("root_enemy_return_home_gate");
        if(_mobileWuchangKnockbackOwner is not null)return;
        if(_mobileRootEnemyReturnHome is not{} held)return;
        if(!RootEnemyReturnHomeCurrent(held)){_mobileRootEnemyReturnHome=null;return;}
        if(!AllBusinessSaved||_unpublishedRecoveryRequired||_mobileRootEnemyEngagement is not null)
        {CancelRootEnemyReturnHome(held.Npc);return;}
        try
        {
            long frame=_mobileCore!.Frame;
            if(!MobileBladeEnemyReturnHomeContract.MayContinue(held.StartedFrame,frame,held.Plans))
            {CancelRootEnemyReturnHome(held.Npc);return;}
            if(IsRootEnemyControlPaused(held.Npc)||IsRootEnemyFettered(held.Npc)){StopRootEnemyReturnHomeMotion(held);return;}
            var creature=held.Npc.Creature;var current=creature.Capture();var queue=creature.InspectPracticeChaseQueue();
            if(current.Move.IsMoving||queue.PendingCount!=0||queue.CurrentToken is not null||queue.RouteToken is not null)return;
            var point=creature.InspectProjectedState().SourcePoint.Metric;
            if(MetricPoint.Distance(point,held.Home)<=MobileBladeEnemyReturnHomeContract.ArrivalMetres)
            {_mobileRootEnemyReturnHome=null;return;}
            if(frame<held.NextPlanFrame)return;
            if(held.Plans>=MobileBladeEnemyReturnHomeContract.MaximumPlans||creature.InspectPracticeChasePlan(held.Home)!="ready")
            {CancelRootEnemyReturnHome(held.Npc);return;}
            if(!creature.TryQueueRootEnemyChase(held.Creation,current.Revision,held.Home))
            {CancelRootEnemyReturnHome(held.Npc);return;}
            held.Plans++;held.NextPlanFrame=checked(frame+MobileBladeEnemyReturnHomeContract.ReplanCoreFrames);
            _mobileRootEnemyChaseRequired=true; // Preserve the existing no-legacy-static-reentry barrier.
        }
        catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException)
        {
            CancelRootEnemyReturnHome(held.Npc);
            // No owner is retained for private announcements; no counter or durable receipt is created.
        }
    }
}

// Isolated scheduler harness: production return partial + explicit fake navigation/FIFO.
// This does NOT establish live source movement, TCP publication, or native return semantics.
using Jianxia2.Shared;
using Jianxia2.MobileMetric;
using Jianxia2.BusinessHost;
BusinessServer.Probe();
namespace Jianxia2.MobileMetric
{
    public readonly record struct MetricPoint(double X,double Z)
    {public static double Distance(MetricPoint a,MetricPoint b)=>Math.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Z-b.Z)*(a.Z-b.Z));}
}
namespace Jianxia2.BusinessHost
{
    internal sealed class World {public bool IsRetired;}
    internal sealed class Subject {public uint SourceNpcId=28732;}
    internal sealed class Config {public float X=10,Z=20;}
    internal sealed class Move {public bool IsMoving;}
    internal sealed class Snap {public bool IsDead;public long Revision;public readonly Config Configuration=new();public readonly Move Move=new();}
    internal sealed class Queue {public int PendingCount;public object? CurrentToken,RouteToken;}
    internal sealed class Point {public MetricPoint Metric;}
    internal sealed class Projection {public readonly Point SourcePoint=new();}
    internal sealed class Creature
    {
        public bool Live=true,RootEnemyChaseEnabled=true,QueueSucceeds=true;
        public readonly object CreationIdentity=new();public readonly Snap State=new();public readonly Queue Queue=new();public readonly Projection Projection=new();
        public string Plan="ready";public int Stops,Plans;public MetricPoint Target;
        public Snap Capture()=>State;public Queue InspectPracticeChaseQueue()=>Queue;public Projection InspectProjectedState()=>Projection;
        public string InspectPracticeChasePlan(MetricPoint home)=>Plan;
        public bool TryQueueRootEnemyChase(object creation,long revision,MetricPoint target){if(!QueueSucceeds)return false;Plans++;Target=target;Queue.PendingCount=1;State.Revision++;return true;}
        public object? StopRootEnemyChase(object creation,long revision){Stops++;State.Move.IsMoving=false;Queue.PendingCount=0;Queue.CurrentToken=null;Queue.RouteToken=null;return new();}
    }
    internal sealed class MobileOrdinaryMapEntry
    {public uint MapId=8;public readonly Subject Subject=new();public World? LoadedWorld=new();public readonly Creature Creature=new();public object CreationIdentity=>Creature.CreationIdentity;}
    internal sealed class Maps {public MobileOrdinaryMapEntry? Entry;public MobileOrdinaryMapEntry? Find(int map,int uid)=>Entry;}
    internal sealed class Core {public long Frame;}
    internal sealed class Peer {public bool BladeRootEnemyChaseAccepted=true;}
    public sealed partial class BusinessServer
    {
        private sealed class RootEnemyEngagement(MobileOrdinaryMapEntry npc){public readonly Peer Peer=new();public MobileOrdinaryMapEntry Npc=npc;public object NpcCreation=npc.CreationIdentity;}
        private readonly object _gate=new();private Maps? _mobileOrdinaryMaps=new();private Core? _mobileCore=new();private RootEnemyEngagement? _mobileRootEnemyEngagement;
        private bool AllBusinessSaved=true,_unpublishedRecoveryRequired,_mobileRootEnemyChaseRequired,Paused,Fettered,_disposed;private int Published;
        private void EnterMobileGlobalRecovery()=>_unpublishedRecoveryRequired=true;
        private void PublishMobileRootEnemyChaseWalk(object notice)=>Published++;
        private bool IsRootEnemyControlPaused(MobileOrdinaryMapEntry npc)=>Paused;
        private bool IsRootEnemyFettered(MobileOrdinaryMapEntry npc)=>Fettered;
        public static void Probe()
        {
            int checks=0;void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
            BusinessServer Fresh(){var h=new BusinessServer();var n=new MobileOrdinaryMapEntry();h._mobileOrdinaryMaps!.Entry=n;h.BeginRootEnemyReturnHome(new(n));return h;}
            void Tick(BusinessServer h){lock(h._gate)h.CompleteMobileRootEnemyReturnHome();}
            Check(MobileBladeEnemyReturnHomeContract.MayContinue(0,399,4),"last admitted frame");
            Check(!MobileBladeEnemyReturnHomeContract.MayContinue(0,400,4),"deadline exclusive");
            Check(!MobileBladeEnemyReturnHomeContract.MayContinue(1,0,0)&&!MobileBladeEnemyReturnHomeContract.MayContinue(-1,0,0),"invalid clocks fail closed");
            Check(!MobileBladeEnemyReturnHomeContract.MayContinue(0,1,5)&&!MobileBladeEnemyReturnHomeContract.MayContinue(0,1,-1),"plan bounds");
            var h=Fresh();var n=h._mobileOrdinaryMaps!.Entry!;Tick(h);
            Check(n.Creature.Plans==1&&n.Creature.Target==new MetricPoint(10,20)&&h._mobileRootEnemyChaseRequired,"exact template home and capability barrier");
            Tick(h);Check(n.Creature.Plans==1,"pending FIFO no duplicate route");
            n.Creature.Queue.PendingCount=0;n.Creature.State.Move.IsMoving=true;Tick(h);Check(n.Creature.Plans==1,"moving no duplicate route");
            h.Paused=true;Tick(h);Check(!n.Creature.State.Move.IsMoving&&n.Creature.Stops==1&&h.Published==1,"control pause stops actual adapter route");
            h.Paused=false;h._mobileCore!.Frame=5;Tick(h);Check(n.Creature.Plans==1,"replan throttle survives pause");
            h._mobileCore.Frame=6;Tick(h);Check(n.Creature.Plans==2,"resume bounded plan");
            n.Creature.Queue.PendingCount=0;n.Creature.Projection.SourcePoint.Metric=new(10,20);Tick(h);Check(h._mobileRootEnemyReturnHome is null,"idle arrival retires no snap");
            h=Fresh();n=h._mobileOrdinaryMaps!.Entry!;Tick(h);h.PauseRootEnemyReturnHome(n);Check(n.Creature.Queue.PendingCount==0&&h._mobileRootEnemyReturnHome is not null&&h._mobileRootEnemyReturnHome.StartedFrame==0,"synchronous control application stops return before next Core without deadline reset");
            h=Fresh();n=h._mobileOrdinaryMaps!.Entry!;h.Paused=true;h._mobileCore!.Frame=400;Tick(h);Check(h._mobileRootEnemyReturnHome is null&&n.Creature.Plans==0,"pause cannot extend deadline");
            h=Fresh();n=h._mobileOrdinaryMaps!.Entry!;n.Creature.State.IsDead=true;Tick(h);Check(h._mobileRootEnemyReturnHome is null&&n.Creature.Stops==0&&n.Creature.Plans==0,"death cancels without touching retired FIFO");
            h=Fresh();n=h._mobileOrdinaryMaps!.Entry!;n.LoadedWorld!.IsRetired=true;Tick(h);Check(h._mobileRootEnemyReturnHome is null&&n.Creature.Plans==0,"map destroy cancels");
            h=Fresh();n=h._mobileOrdinaryMaps!.Entry!;h._mobileOrdinaryMaps.Entry=new();Tick(h);Check(h._mobileRootEnemyReturnHome is null&&n.Creature.Plans==0,"replacement creation never inherits return");
            h=Fresh();n=h._mobileOrdinaryMaps!.Entry!;n.Creature.Plan="unreachable";Tick(h);Check(h._mobileRootEnemyReturnHome is null&&n.Creature.Plans==0,"unreachable no teleport");
            h=Fresh();n=h._mobileOrdinaryMaps!.Entry!;n.Creature.QueueSucceeds=false;Tick(h);Check(h._mobileRootEnemyReturnHome is null,"queue rejection retires");
            h=Fresh();n=h._mobileOrdinaryMaps!.Entry!;h.CancelRootEnemyReturnHome(new());Check(h._mobileRootEnemyReturnHome is not null,"foreign cancel has no effect");h.CancelRootEnemyReturnHome(n);Check(h._mobileRootEnemyReturnHome is null&&n.Creature.Stops==1,"fresh exact hit stops return");
            h=Fresh();n=h._mobileOrdinaryMaps!.Entry!;h._mobileRootEnemyEngagement=new(n);Tick(h);Check(h._mobileRootEnemyReturnHome is null&&n.Creature.Plans==0,"engagement and return mutually exclusive");
            h=Fresh();h._mobileRootEnemyReturnHome!.Plans=4;Tick(h);Check(h._mobileRootEnemyReturnHome is null,"plan budget exhausted retires");
            h=Fresh();h.AllBusinessSaved=false;Tick(h);Check(h._mobileRootEnemyReturnHome is null,"unsaved state stops return");
            h=new();n=new();h._mobileOrdinaryMaps!.Entry=n;var legacy=new RootEnemyEngagement(n);legacy.Peer.BladeRootEnemyChaseAccepted=false;h.BeginRootEnemyReturnHome(legacy);Check(h._mobileRootEnemyReturnHome is null,"legacy stationary capability unchanged");
            h=Fresh();n=h._mobileOrdinaryMaps!.Entry!;Tick(h);h.Fettered=true;Tick(h);
            Check(n.Creature.Queue.PendingCount==0&&n.Creature.Stops==1&&h._mobileRootEnemyReturnHome is not null,"fetter independently stops FIFO without losing return intent");
            h.Fettered=false;h._mobileCore!.Frame=5;Tick(h);Check(n.Creature.Plans==1,"fetter does not reset replan throttle");
            h._mobileCore.Frame=6;Tick(h);Check(n.Creature.Plans==2,"fresh frame resumes after fetter release");
            h=Fresh();h.Fettered=true;h._mobileCore!.Frame=400;Tick(h);Check(h._mobileRootEnemyReturnHome is null,"fetter cannot extend total return deadline");
            h=new();h._disposed=true;n=new();h._mobileOrdinaryMaps!.Entry=n;h.BeginRootEnemyReturnHome(new(n));
            Check(h._mobileRootEnemyReturnHome is null&&n.Creature.Plans==0,"disposed server cannot start return");
            h=Fresh();h._unpublishedRecoveryRequired=true;Tick(h);Check(h._mobileRootEnemyReturnHome is null,"unpublished recovery retires return");
            h=Fresh();n=h._mobileOrdinaryMaps!.Entry!;n.Creature.Queue.CurrentToken=new();Tick(h);Check(n.Creature.Plans==0,"current FIFO token prevents duplicate route");
            h=Fresh();n=h._mobileOrdinaryMaps!.Entry!;n.Creature.Queue.RouteToken=new();Tick(h);Check(n.Creature.Plans==0,"route FIFO token prevents duplicate route");
            Check(new BusinessServer()._mobileRootEnemyReturnHome is null,"cold construction has no route replay");
            Console.WriteLine($"PASS {checks} scheduler-adapter checks; no live navigation or TCP claim");
        }
    }
}

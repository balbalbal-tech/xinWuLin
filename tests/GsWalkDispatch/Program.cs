using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkDispatch;

// Fixed literals read independently from pinned ASM, not calculated by candidate code.
// These are synthetic known-state fixtures, never real player/map/heartbeat proof.
static class Program
{
    static int checks;
    static Known<T> K<T>(T v) => Known<T>.Of(v);
    static readonly Recovered_RawNpcCommand Old = new(2, 900, 800, 0, 70, 80);
    static readonly Recovered_RawNpcCommand Head = new(2, 107, 209, 0, -17, 2147483647);
    static readonly SourceLocation Position = new(11, 12, 3, 4, 512, 256, -7, 100, 200);
    static void Eq<T>(T expected, T actual, string message)
    { checks++; if (!EqualityComparer<T>.Default.Equals(expected,actual)) throw new Exception($"{message}: expected {expected}, got {actual}"); }
    static void True(bool value,string message) { Eq(true,value,message); }
    static WalkInitialState Initial(int action=0) => new()
    {
        SourceId=K(42u), OwnerIndex=K(3), Flags138=K(0x202), Kind15C=K(1), Action140=K(action),
        Callback148=K(action==0 ? 0x5bc85eUL : 0x5bcb1eUL), Callback150=K(0L), DispatchFlag158=K((byte)9),
        Flags1448=K(0x2000000), Field14CC=K((short)101), Counter18B0=K(13), Idle18C4=K(17), Counter18CC=K(23), FieldEFC=K(99),
        C=K(Old), D=K(new Recovered_RawNpcCommand(1,21,22,23,24,25)), S=K(new Recovered_RawNpcCommand(2,31,32,33,34,35)),
        Location=K(Position), Context=K(new MovementContext(61,62,63,64)), Player=K(new PlayerRelation(3,99,88,255)),
        Attributes=new Dictionary<int,int>{{2,1},{0x99,8},{0xa8,0},{0xc1,0},{0xc2,0},{0x177,0},{0x182,0}}
    };
    static WalkInitialState Attr(WalkInitialState s,int key,int value)
    { var d=new Dictionary<int,int>(s.Attributes);d[key]=value;return s with {Attributes=d}; }
    static WalkState State(WalkInitialState initial, params Recovered_RawNpcCommand[] commands)
    { var q=new Recovered_RawNpcCommandQueue(); foreach(var c in commands) Eq(Recovered_RawCommandStoreResult.StoredLocally,q.Recovered_StoreRaw(c),"fixture queue store");return new(q,initial); }
    static WalkVisitResult Run(WalkState s,long frame=1,long elapsed=5) => WalkDispatcher.ContinueAtCommandBoundary(
        AcceptedCoreFrame.From(new CoreBreatheResult(true,frame),elapsed),s,new(frame,42,"Synthetic test fixture asserts prior command boundary reached; no full heartbeat claim"));
    static int Stage(WalkVisitResult r,string stage) => r.Trace.ToList().FindIndex(e=>e.Stage==stage);
    static void Unmoved(WalkState s) => Eq(Position,s.Snapshot().Location.Value,"no fabricated displacement");
    static void Main()
    {
        Empty(); Backlog(); Stop(); Near(); Unsupported(); Idle(); Frames(); SpeedBoundary();
        Console.WriteLine($"PASS {checks} assertions; finite source-semantic synthetic state tests, no real walking or live GS proof");
    }
    static void Empty()
    {
        var i=Initial();var s=State(i);var r=Run(s);var p=s.Snapshot();
        Eq(DispatchStatus.NoHead,r.DispatchStatus,"empty dispatch");Eq(0,r.Consumed,"empty consumed");
        Eq(i.C,p.C,"empty C");Eq(i.D,p.D,"empty D");Eq(i.S,p.S,"empty S");Eq(i.DispatchFlag158,p.DispatchFlag158,"empty flag untouched");
        Eq(ActionStatus.IdleIncremented,r.ActionStatus,"empty selected idle");Eq(18,p.Idle18C4.Value,"empty idle once");Unmoved(s);
    }
    static void Backlog()
    {
        // 5b6420 cmp count,1 is AFTER 5af456 pop. Initial3/4/5 all discard establishment.
        foreach(int n in new[]{3,4,5}) foreach(int action in new[]{0,1})
        {
            var i=Initial(action);var commands=new[]{Head}.Concat(Enumerable.Repeat(new Recovered_RawNpcCommand(1,5,6,7,8,9),n-1)).ToArray();
            var s=State(i,commands);var r=Run(s);var p=s.Snapshot();
            Eq(DispatchStatus.ConsumedWithoutEstablish,r.DispatchStatus,$"backlog{n}/action{action}");Eq(1,r.Consumed,"one pop");Eq(n-1,s.Queue.Count,"one remaining-count update");
            Eq(Head,p.C.Value,"backlog overwrites current target");Eq(Head,p.D.Value,"backlog last-dequeued");Eq(i.S,p.S,"backlog success unchanged");Eq((byte)0,p.DispatchFlag158.Value,"dispatch flag cleared");
            Eq(action,p.Action140.Value,"old action selected");Eq(i.Counter18CC,p.Counter18CC,"filter precedes counter reset");
            True(!r.Trace.Any(e=>e.Stage.Contains("Notification")||e.Stage.Contains("Suppressed")),"discard has no notification");
            True(r.Trace.Any(e=>e.Stage=="ActionInvocation" && e.Snapshot.C.Value==Head && e.Snapshot.Action140.Value==action),"selected callback sees NEW target");
            Eq(action==0 ? ActionStatus.IdleIncremented : ActionStatus.Unsupported,r.ActionStatus,"callback once or typed actual-step boundary");Unmoved(s);
            var r2=Run(s,2);Eq(1,r2.Consumed,"next frame processes exactly one");Eq(n-2,s.Queue.Count,"next frame queue");
        }
        foreach(int n in new[]{1,2})
        { var s=State(Initial(),Enumerable.Repeat(Head,n).ToArray());var r=Run(s);Eq(DispatchStatus.EstablishedWithNotificationDisposition,r.DispatchStatus,"head2 count1/2 establish");Eq(n-1,s.Queue.Count,"count1/2 single pop"); }
    }
    static void Stop()
    {
        var stop=new Recovered_RawNpcCommand(1,-11,-12,-13,-14,-15);var s=State(Initial(1),stop,Head);var r=Run(s);var p=s.Snapshot();
        Eq(DispatchStatus.EstablishedWithNotificationDisposition,r.DispatchStatus,"stop success");Eq(ActionStatus.IdleIncremented,r.ActionStatus,"stop selects idle before callback");
        Eq(0,p.Action140.Value,"action0");Eq(0x5bc85eUL,p.Callback148.Value,"idle pair");Eq(0,p.Counter18B0.Value,"stop resets18b0");Eq(1,p.Idle18C4.Value,"command1 idle0 then1");
        Eq(stop,p.C.Value,"stop keeps all operands");Eq(stop,p.S.Value,"stop successful copy");Eq(1,s.Queue.Count,"stop does not clear pending");Unmoved(s);
        // action1 A[a8]&2 calls stop inside already-selected callback: idle must NOT run again.
        s=State(Attr(Initial(1),0xa8,2));r=Run(s);p=s.Snapshot();Eq(ActionStatus.Stopped,r.ActionStatus,"runtime stop");Eq(0,p.Idle18C4.Value,"runtime stop no recursive idle");Eq(0,p.Action140.Value,"runtime stopped action");
    }
    static void Near()
    {
        var s=State(Initial(),Head);var r=Run(s);var p=s.Snapshot();
        Eq(DispatchStatus.EstablishedWithNotificationDisposition,r.DispatchStatus,"near return0 ignored for establishment");Eq(ActionStatus.Unsupported,r.ActionStatus,"real step not fabricated");
        Eq(1,p.Action140.Value,"near action1");Eq(0x5bcb1eUL,p.Callback148.Value,"walking callback tag");Eq((byte)1,p.DispatchFlag158.Value,"near installed flag");
        Eq(Head,p.S.Value,"near last successful");Eq(new MovementContext(0,0,63,0),p.Context.Value,"near context exact writes");Eq((sbyte)-7,p.Location.Value.Direction,"near preserves signed direction");
        int ev=Stage(r,"CommandNotificationRequested"), act=Stage(r,"ActionInvocation");True(ev>=0 && act>ev,"notification before selected action");
        var saved=r.Trace[ev].Snapshot;Eq(Position,saved.Location.Value,"notification preaction position");Eq(Head,saved.C.Value,"notification immutable command");
        s.Queue.Recovered_StoreRaw(new(1,0,0,0,0,0));Run(s,2);Eq(1,saved.Action140.Value,"snapshot unaffected by later stop");Eq(Head,saved.C.Value,"snapshot command unaffected later");
        var i=Initial() with {Player=K(new PlayerRelation(3,42,88,255))};s=State(i,Head);r=Run(s);True(Stage(r,"SuppressedByPlayerControl")>=0,"control5b20 equal suppresses");Eq(-1,Stage(r,"CommandNotificationRequested"),"suppression is not delivery");
        s=State(Initial(),new Recovered_RawNpcCommand(2,116,200,0,0,0));r=Run(s);Eq(DispatchStatus.UnsupportedAfterPop,r.DispatchStatus,"distance squared256 not near");Eq(1,r.Consumed,"far refusal preserves committed pop");Unmoved(s);
        s=State(Attr(Initial(),0x99,0),Head);r=Run(s);p=s.Snapshot();Eq(DispatchStatus.ConsumedWithoutEstablish,r.DispatchStatus,"speed0 consumes without establish");Eq(0,p.Counter18CC.Value,"speed0 after counter reset");Eq(0,p.Flags1448.Value&0x2000000,"speed0 after mode clear");Eq(18,p.Idle18C4.Value,"old idle executes after failure");
    }
    static void Unsupported()
    {
        foreach(var i in new[]{Initial() with {Player=default},Initial() with {Location=default},Initial() with {Kind15C=K(7)},Initial() with {Action140=K(3)},Initial() with {Flags138=default}})
        {var s=State(i,Head);var r=Run(s);True(r.Boundary is not null,"unknown profile typed unsupported");Eq(ActionStatus.NotInvoked,r.ActionStatus,"unknown domain no action");UnmovedIfKnown(s);}
        foreach(var kv in new[]{(0x177,1),(0xc2,1),(0x182,1)})
        {var s=State(Attr(Initial(),kv.Item1,kv.Item2),Head);var r=Run(s);True(r.Boundary is not null,"unrecovered attribute branch unsupported");Unmoved(s);}
        var mounted=State(Initial() with {Flags1448=K(0x100)},Head);True(Run(mounted).Boundary is not null,"mounted unsupported");Unmoved(mounted);
        var missing=new Dictionary<int,int>(Initial().Attributes);missing.Remove(0x99);var u=State(Initial() with {Attributes=missing},Head);True(Run(u).Boundary is not null,"missing attribute not zero");
    }
    static void UnmovedIfKnown(WalkState s) {if(s.Snapshot().Location.IsKnown)Unmoved(s);}
    static void Idle()
    {var s=State(Initial() with {Idle18C4=K(180)});Eq(ActionStatus.IdleIncremented,Run(s).ActionStatus,"idle180 supported");Eq(181,s.Snapshot().Idle18C4.Value,"idle180 becomes181");var r=Run(s,2);Eq(ActionStatus.Unsupported,r.ActionStatus,"idle181 regen unsupported");Eq(181,s.Snapshot().Idle18C4.Value,"no invented idle reset");}
    static void SpeedBoundary()
    {
        // Unsigned high16 source read, not a physical movement/substep implementation.
        foreach(var item in new[]{(0,8), (0x00200000,32), (unchecked((int)0xffff0000),65535)})
        {
            var i=Initial(1) with {C=K(new Recovered_RawNpcCommand(2,123,234,item.Item1,0,0))};
            var s=State(i);var r=Run(s);Eq(ActionStatus.Unsupported,r.ActionStatus,"step remains typed unsupported");
            Eq(0x5bbd96u,r.Boundary!.PC,"step PC");True(r.Boundary.Reason.Contains($"speed {item.Item2}; target 123,234"),"native high16 speed selection");Unmoved(s);
        }
    }
    static void Frames()
    {
        bool rejected=false;try{AcceptedCoreFrame.From(new CoreBreatheResult(false,0),0);}catch(ArgumentException){rejected=true;}True(rejected,"rejected core cannot create accepted handoff");
        var s=State(Initial(),Head);var r=WalkDispatcher.ContinueAtCommandBoundary(AcceptedCoreFrame.From(new CoreBreatheResult(true,1),5000),s,new(2,42,"wrong frame"));Eq(0,r.Consumed,"mismatched boundary no pop");Eq(ActionStatus.NotInvoked,r.ActionStatus,"mismatched boundary no action");
        s=State(Initial());Run(s,1,5000);Eq(18,s.Snapshot().Idle18C4.Value,"elapsed5000 still single callback");
    }
}

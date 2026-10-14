using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkDispatch;
using Jianxia2.Server.GS.WalkStep;

// Independent executable tests: actual KCoreServerShell.Breathe -> dispatcher -> owned Apply.
// Explicit synthetic observations establish managed behavior, never actual native memory provenance.
static class Program
{
    const string FixtureSha="db4915c41790c05530ac354fc1e60a45e2d5f0df72c3ed134d0937e946705a47";
    static int checks,cases;
    static Known<T> K<T>(T x)=>Known<T>.Of(x);
    static void Eq<T>(T e,T a,string label){checks++;if(!EqualityComparer<T>.Default.Equals(e,a))throw new Exception($"{label}: expected {e}, actual {a}");}
    static void True(bool v,string label)=>Eq(true,v,label);
    static void Seq<T>(IEnumerable<T> e,IEnumerable<T> a,string label)=>True(e.SequenceEqual(a),label);
    static void Case(string name,Action f){f();cases++;Console.WriteLine("PASS "+name);}
    static void Throws(Action f,string label){bool hit=false;try{f();}catch(InvalidOperationException){hit=true;}catch(ArgumentException){hit=true;}catch(OverflowException){hit=true;}True(hit,label);}
    static readonly Recovered_RawNpcCommand Head=new(2,100,64,2<<16,-17,71);
    static readonly Recovered_RawNpcCommand Tail=new(2,150,64,2<<16,-18,72);
    static WalkInitialState Initial(int action=0,int speed=2,int x=31,int target=100)=>new()
    {
        SourceId=K(42u),OwnerIndex=K(3),Flags138=K(0x202),Kind15C=K(1),Action140=K(action),
        Callback148=K(action==0?WalkDispatcher.IdleCallback:WalkDispatcher.WalkCallback),Callback150=K(0L),DispatchFlag158=K((byte)9),
        Flags1448=K(0x2000400),Field14CC=K((short)101),Counter18B0=K(13),Idle18C4=K(17),Counter18CC=K(23),FieldEFC=K(99),
        C=K(new Recovered_RawNpcCommand(2,target,64,0,-19,73)),D=K(new Recovered_RawNpcCommand(1,21,22,23,24,25)),S=K(new Recovered_RawNpcCommand(2,31,32,33,34,35)),
        Location=K(new SourceLocation(0,0,x/32,2,(x%32)*1024,0,7,(x/32)*32,64)),Context=K(new MovementContext(11,22,33,44)),Player=K(new PlayerRelation(3,99,88,255)),
        Attributes=new Dictionary<int,int>{{2,1},{0x99,speed},{0xa8,0},{0xb9,0},{0xc1,0},{0xc2,0},{0x177,0},{0x182,0}}
    };
    static WalkInitialState Attr(WalkInitialState s,int key,int? value){var a=new Dictionary<int,int>(s.Attributes);if(value.HasValue)a[key]=value.Value;else a.Remove(key);return s with{Attributes=a};}
    sealed class Clock:IFrameClock { public long ElapsedMilliseconds{get;set;} public long WallClockSeconds=>1000; }
    sealed class Frames
    {
        readonly Clock clock=new(); readonly KCoreServerShell core;
        public Frames(){core=new(clock,new KSubWorldSet(Array.Empty<WorldLoop>()));core.Init();}
        public AcceptedCoreFrame Next(){clock.ElapsedMilliseconds+=100;var r=core.Breathe();True(r.Advanced,"Actual existing Breathe accepted");return AcceptedCoreFrame.From(r,clock.ElapsedMilliseconds);}
        public CoreBreatheResult Poll()=>core.Breathe();
    }
    static CommandBoundaryEvidence Boundary(AcceptedCoreFrame f)=>new(f.Context.Frame,42,"NEW synthetic lower-boundary attestation; preceding native heartbeat is not reconstructed");
    sealed class WorldInput
    {
        public readonly uint?[] Static=Enumerable.Repeat<uint?>(0,512).ToArray();
        public readonly int?[] Trigger=Enumerable.Repeat<int?>(0,512).ToArray();
        public readonly byte?[] P1170=Enumerable.Repeat<byte?>(0,512).ToArray(),P1370=Enumerable.Repeat<byte?>(0,512).ToArray(),P1570=Enumerable.Repeat<byte?>(0,512).ToArray();
        public WorldInput(int cellX=0){P1170[32+cellX]=1;}
        public WalkWorldSnapshot Freeze(long revision=10)=>new("fixture-world",revision,0,0,1,0,0,Static,Trigger,P1170,P1370,P1570,"NEW explicitly populated synthetic world; every supplied zero is observed fixture data");
    }
    static WalkRootSeed RootSeed(long revision=20)=>new(){Identity="fixture-root",Basis="NEW synthetic pool and context provenance attestations",Revision=revision,RootPoolIndex0C=K(5),PoolCount=K(8),PoolSlotRootIdentity=K("fixture-root"),ContextOwnerRootIdentity=K("fixture-root"),OwnsCurrentOccupancy=K(true),TriggerCache110C=K(123)};
    sealed class Fixture
    {
        public readonly Recovered_RawNpcCommandQueue Queue=new(); public readonly WalkState State;public readonly FiniteWalkAuthority Owner;public readonly Frames Frames=new(); public readonly WorldInput Input;
        public Fixture(WalkInitialState? initial=null,WorldInput? world=null,WalkRootSeed? root=null){initial??=Initial();Input=world??new(initial.Location.IsKnown?initial.Location.Value.CellX:0);State=new(Queue,initial);Owner=new(State,new WalkWorldSeed(Input.Freeze()),root??RootSeed());}
        public WalkPreparation Prepare(){var f=Frames.Next();return Owner.PrepareAtCommandBoundary(f,Boundary(f));}
        public WalkFrameResult Run(){var f=Frames.Next();return Owner.ContinueAndApplyAtCommandBoundary(f,Boundary(f));}
    }
    static int X(WalkInitialState r)=>(r.Location.Value.BaseX*1024+r.Location.Value.OffsetX)>>10;
    static byte? Count(WalkAuthoritySnapshot s,int x,int y=2)=>s.World.CopyOverlay(0x1170)[y*16+x];
    static string Fingerprint(WalkAuthoritySnapshot s)=>JsonSerializer.Serialize(new {s.Root,s.RootRevision,s.TriggerCache110C,s.QueueMutationVersion,s.QueueHeadIndex,s.PendingCommands,World=new{s.World.Identity,s.World.Revision,s.World.Map,s.World.Region,s.World.RegionCount,s.World.OriginX,s.World.OriginY,Static=s.World.CopyStaticCells(),Trigger=s.World.CopyTriggerCells(),P1170=s.World.CopyOverlay(0x1170),P1370=s.World.CopyOverlay(0x1370),P1570=s.World.CopyOverlay(0x1570)}});
    static void Unchanged(WalkAuthoritySnapshot before,FiniteWalkAuthority owner,string label)=>Eq(Fingerprint(before),Fingerprint(owner.Snapshot()),label);
    static WalkApplyTicket Ticket(WalkPreparation p){True(p.Ticket!=null,"Applicable owner-issued ticket exists");True(p.Plan!=null,"Plan retained");return p.Ticket!;}
    static WalkApplyResult Applied(Fixture f,WalkPreparation p){var r=f.Owner.Apply(Ticket(p));Eq(WalkApplyDisposition.Applied,r.Disposition,"Actual authoritative Apply");return r;}
    static void Reject(Fixture f,WalkApplyTicket? t,WalkApplyDisposition expected){var s=f.Owner.Snapshot();Eq(expected,f.Owner.Apply(t).Disposition,"NEW owner fence disposition");Unchanged(s,f.Owner,"Rejected Apply changes nothing");}
    static void Main(string[] args)
    {
        var data=File.ReadAllBytes(args.Length==0?Path.Combine(AppContext.BaseDirectory,"fixtures.json"):args[0]);Eq(FixtureSha,Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant(),"Pinned independent fixture bytes");
        using var json=JsonDocument.Parse(data);var oracle=json.RootElement;
        Case("SOURCE primary fresh idle command reaches actual owned movement",()=>Primary(oracle));
        Case("SOURCE backlog discard uses new current C",Backlog);
        Case("SOURCE continuation with no FIFO command",Continuation);
        Case("SOURCE fresh near installs, notifies, then stops without idle",Near);
        Case("SOURCE speed32 successful prefix then near return0",()=>Partial(oracle));
        Case("SOURCE speed zero and literal31 splitting",()=>Speeds(oracle));
        Case("SOURCE strict offset boundary and same-cell remove/add",BoundaryEquality);
        Case("SOURCE known occupancy skip",SkipOccupancy);
        Case("SOURCE saturation and ignored zero-remove return",Saturation);
        Case("SOURCE command1 and establishment speed failure prefixes",NonStepPrefixes);
        Case("NEW unsupported later step discards plan, keeps dispatch",UnsupportedLater);
        Case("NEW clear establishment unknown/obstacle/domain refusal",ResolverRefusals);
        Case("NEW opaque tickets replay/foreign/missing/superseded",Tickets);
        Case("NEW record-with cannot substitute plan or root",ForgedRecords);
        Case("NEW queue version ABA and aliases",QueueFences);
        Case("SOURCE raw queue words plus NEW version bookkeeping",RawQueue);
        Case("NEW defensive seed/snapshot copies and exclusive claims",CopiesAndClaims);
        Case("NEW public dispatcher cannot bypass authority",PublicBypass);
        Case("SOURCE actual rejected Breathe has no accepted event",RejectedFrame);
        Case("NEW lower boundary does not invent numeric frame dedup",SameFrameLowerBoundary);
        Case("SOURCE default null resolver remains unsupported",DefaultResolver);
        Case("SOURCE unknown profile and action pair fail closed",UnknownProfile);
        Case("NEW serialized alias mutation and snapshot reads",SerializedAliases);
        Case("NEW exact root/world/cache comparator fault injection",StaleObservations);
        Case("NEW revision overflow rejects before writes",Overflow);
        Case("NEW invalid ordered effects reject before writes",InvalidEffects);
        Case("SOURCE resolver seam ignores numeric result, validates request",ResolverContract);
        Console.WriteLine($"PASS {cases} authority cases / {checks} assertions; actual existing Breathe and same-root/same-world Apply; synthetic observations, NO original GS execution, full native heartbeat or mobile admission claim");
    }
    static void Primary(JsonElement oracle)
    {
        var literal=oracle.GetProperty("primary");var f=new Fixture();var before=f.Owner.Snapshot();Eq(31,X(f.State.Snapshot()),"Initial native x literal");Eq((byte?)1,Count(before,0),"Actual old cell starts1");Eq((byte?)0,Count(before,1),"Actual new cell starts0");
        Eq(Recovered_RawCommandStoreResult.StoredLocally,f.Owner.Enqueue(Head),"One command stored in existing FIFO");Eq(1,f.Queue.Count,"Same FIFO count");var p=f.Prepare();var dispatch=f.State.Snapshot();
        Eq(DispatchStatus.EstablishedWithNotificationDisposition,p.DispatchVisit.DispatchStatus,"Fresh command2 establishes");Eq(1,p.DispatchVisit.Consumed,"Exactly one pop");Eq(0,f.Queue.Count,"Actual FIFO empty");Eq(Head,dispatch.C.Value,"Current C");Eq(Head,dispatch.D.Value,"Dequeued D");Eq(Head,dispatch.S.Value,"Successful S");Eq(1,dispatch.Action140.Value,"Action1 installed");Eq(WalkDispatcher.WalkCallback,dispatch.Callback148.Value,"Real action1 source tag");
        Eq(31,X(dispatch),"Prepare did not mutate step position");Eq(new MovementContext(11,0,33,44),dispatch.Context.Value,"Clear context only14");Eq((sbyte)48,dispatch.Location.Value.Direction,"Literal source east direction");Eq(1,p.DispatchVisit.Trace.Count(e=>e.Stage=="ActionInvocation"),"One selected callback");
        var note=p.DispatchVisit.Trace.Single(e=>e.Stage=="CommandNotificationRequested").Snapshot;Eq(31,X(note),"Notification is pre-step");Eq((sbyte)48,note.Location.Value.Direction,"Notification established direction");Eq(Head,note.C.Value,"Notification copied command");
        True(p.Establishment is WalkEstablishmentResolution.Supported,"Owned direct-clear response retained");
        var establishment=(WalkEstablishmentResolution.Supported)p.Establishment!;
        Eq(10,establishment.Request.ProbeStep,"Source establishment constant10");Eq(10,establishment.ProbeEvidence.Step,"Actual establishment probe10");Eq(10240,establishment.ProbeEvidence.DeltaX,"Source component1024 times10");Eq(0,establishment.ProbeEvidence.DeltaY,"East zero Y");Eq(0,establishment.ProbeEvidence.QueryResult,"Actual clear terrain result");Eq(1,establishment.SourceResult,"Known clear source return1");Eq(31*1024,establishment.Request.FixedX,"Resolver exact prefix x31 fixed1024");Eq(64*1024,establishment.Request.FixedY,"Resolver exact prefix y64");Eq(2L,establishment.Request.QueueMutationVersion,"Resolver request captured AFTER store/pop");Eq(0,establishment.Request.PrefixSnapshot.Counter18CC.Value,"Resolver prefix after reset18cc");Eq(0,establishment.Request.PrefixSnapshot.FieldEFC.Value,"Resolver prefix after EFC clear");Eq(0,establishment.Request.PrefixSnapshot.Action140.Value,"Resolver prefix before action installation");
        var plan=Ticket(p).Plan;Eq(2,plan.SelectedSpeed,"Current command high16 speed");Eq(StepPlanStatus.Moved,plan.Status,"Planner supported");Eq(1,plan.SuccessfulSubsteps,"Exactly one speed2 step");
        var writes=plan.Effects.OfType<OccupancyByteEffect>().ToArray();Eq(2,writes.Length,"Exactly remove/add write effects, not read accesses");Eq(4496,writes[0].RegionByteOffset,"Literal old authoritative byte offset");Eq((byte)1,writes[0].Before,"Remove before1");Eq((byte)0,writes[0].After,"Remove after0");Eq(4497,writes[1].RegionByteOffset,"Literal new authoritative byte offset");Eq((byte)0,writes[1].Before,"Add before0");Eq((byte)1,writes[1].After,"Add after1");True(plan.Effects.OfType<LocationProjectionEffect>().Any(),"Derived base bookkeeping explicitly NEW effect");
        var after=Applied(f,p).Snapshot;Eq(literal.GetProperty("endX").GetInt32(),X(f.State.Snapshot()),"SAME WalkState authoritative x changed");Eq(1,f.State.Snapshot().Location.Value.CellX,"SAME root cell1");Eq(1024,f.State.Snapshot().Location.Value.OffsetX,"SAME root offset1024");Eq((byte?)0,Count(after,0),"SAME authority old occupancy decremented");Eq((byte?)1,Count(after,1),"SAME authority new occupancy incremented");Eq(0,after.TriggerCache110C.Value,"Owned trigger cache applied");Eq(0x1000000,after.Root.Flags1448.Value,"Source movement flags");Eq(before.RootRevision+2,after.RootRevision,"One prepare and one apply revision");Eq(before.World.Revision+1,after.World.Revision,"One world transaction");Eq(31,X(note),"Notification immutable AFTER actual Apply");Eq(17,after.Root.Idle18C4.Value,"No second idle call");Eq(Head,after.Root.C.Value,"Step preserves C");Eq(Head,after.Root.D.Value,"Step preserves D");Eq(Head,after.Root.S.Value,"Step preserves S");
        Console.WriteLine("PRIMARY_ACTUAL_APPLY "+JsonSerializer.Serialize(new {Before=new {X=X(before.Root),OldCount=Count(before,0),NewCount=Count(before,1),before.RootRevision,WorldRevision=before.World.Revision},After=new {X=X(f.State.Snapshot()),CellX=f.State.Snapshot().Location.Value.CellX,OffsetX=f.State.Snapshot().Location.Value.OffsetX,OldCount=Count(after,0),NewCount=Count(after,1),after.RootRevision,WorldRevision=after.World.Revision},NotificationPreStepX=X(note),QueueRemaining=f.Queue.Count,EstablishmentProbe=establishment.ProbeEvidence.Step,SelectedSpeed=plan.SelectedSpeed}));
        Reject(f,p.Ticket,WalkApplyDisposition.AlreadyConsumed);
    }
    static void Backlog(){var i=Initial(1);var f=new Fixture(i);foreach(var c in new[]{Head,Tail,Tail})f.Owner.Enqueue(c);var r=f.Run();Eq(DispatchStatus.ConsumedWithoutEstablish,r.Preparation.DispatchVisit.DispatchStatus,"Remaining count2 discards establishment");Eq(WalkApplyDisposition.Applied,r.ApplyResult!.Disposition,"Continuation actually applied");var s=f.Owner.Snapshot();Eq(33,X(f.State.Snapshot()),"Old action follows NEW current C");Eq(2,f.Queue.Count,"Exactly two pending");Eq(Head,s.Root.C.Value,"New C retained");Eq(Head,s.Root.D.Value,"New D retained");Eq(i.S,s.Root.S,"Old S retained");Eq(23,s.Root.Counter18CC.Value,"Filter before establishment counter reset");Eq((byte?)0,Count(s,0),"Old occupancy0");Eq((byte?)1,Count(s,1),"New occupancy1");True(!r.Preparation.DispatchVisit.Trace.Any(e=>e.Stage.Contains("Notification")),"No establishment event");}
    static void Continuation(){var f=new Fixture(Initial(1));var r=f.Run();Eq(DispatchStatus.NoHead,r.Preparation.DispatchVisit.DispatchStatus,"Empty FIFO");Eq(0,r.Preparation.DispatchVisit.Consumed,"No hidden pop");Eq(WalkApplyDisposition.Applied,r.ApplyResult!.Disposition,"Applied continuing action");Eq(33,X(f.State.Snapshot()),"Continuing actual x");Eq(0L,f.Queue.MutationVersion,"Step never changes empty FIFO");}
    static void Near(){var f=new Fixture();var c=new Recovered_RawNpcCommand(2,40,64,2<<16,0,0);f.Owner.Enqueue(c);var p=f.Prepare();var note=p.DispatchVisit.Trace.Single(e=>e.Stage=="CommandNotificationRequested").Snapshot;Eq(1,note.Action140.Value,"Near establishment succeeds before stop");Eq(StepPlanStatus.StoppedNearTarget,p.Plan!.Status,"Near source0");True(p.DispatchVisit.Trace.Any(e=>e.Stage=="EstablishmentDirectionStore"),"Owned near unconditional same-value direction store");var s=Applied(f,p).Snapshot;Eq(31,X(f.State.Snapshot()),"Near no displacement");Eq(0,s.Root.Action140.Value,"Near selects idle");Eq(0,s.Root.Idle18C4.Value,"No idle invocation after stop");Eq(new MovementContext(0,0,33,0),s.Root.Context.Value,"Near context literal");Eq((sbyte)7,s.Root.Location.Value.Direction,"Near preserved direction");Eq((byte?)1,Count(s,0),"Near occupancy unchanged");Eq(123,s.TriggerCache110C.Value,"Near no trigger query");Eq(1,note.Action140.Value,"Old notification immutable");Eq(1,p.DispatchVisit.Trace.Count(e=>e.Stage=="ActionInvocation"),"One callback");}
    static void Partial(JsonElement oracle){var f=new Fixture(Initial(1,32,64,80));var p=f.Prepare();Eq(StepPlanStatus.StoppedNearTarget,p.Plan!.Status,"Second source call near0");Eq(1,p.Plan.SuccessfulSubsteps,"First31 retained");var s=Applied(f,p).Snapshot;Eq(oracle.GetProperty("partial").GetProperty("endX").GetInt32(),X(f.State.Snapshot()),"Actual prefix ends95, no target snap");Eq(31744,s.Root.Location.Value.OffsetX,"Literal offset31*1024");Eq(0,s.Root.Action140.Value,"Stop installed");Eq(0,s.Root.Idle18C4.Value,"Stop no idle callback");Eq(0x400,s.Root.Flags1448.Value,"No final all-success flags");Eq(0,s.TriggerCache110C.Value,"First trigger cache applied");Eq((byte?)1,Count(s,2),"Same-cell decrement/add retained");Eq(new MovementContext(0,0,33,0),s.Root.Context.Value,"Near writes retained");Seq(new[]{"OccupancyRemoveOld","OccupancyAddNew","TriggerCacheWriteZero","NearContextReset","DirectionStore","StopCounters","InstallIdleActionPair"},p.Plan.Trace.Where(e=>new[]{"OccupancyRemoveOld","OccupancyAddNew","TriggerCacheWriteZero","NearContextReset","StopCounters","InstallIdleActionPair"}.Contains(e.Stage)||(e.Stage=="DirectionStore"&&e.SubstepIndex==1)).Select(e=>e.Stage),"Source partial order");}
    static void Speeds(JsonElement oracle){foreach(var c in oracle.GetProperty("speedCases").EnumerateArray()){int speed=c.GetProperty("speed").GetInt32();var f=new Fixture(Initial(1,speed,64,400));var p=f.Prepare();Eq(c.GetProperty("substeps").GetInt32(),p.Plan!.SuccessfulSubsteps,"Source31 split");var s=Applied(f,p).Snapshot;Eq(64+c.GetProperty("distance").GetInt32(),X(f.State.Snapshot()),"Actually applied source speed distance");Eq(1,s.Root.Action140.Value,"Zero or successful move stays action1");Eq(0x1000000,s.Root.Flags1448.Value,"Final flags even speed0");if(speed==0){Eq(StepPlanStatus.NoSubstepsSpeedZero,p.Plan.Status,"Zero distinct outcome");Eq(123,s.TriggerCache110C.Value,"Zero cache unchanged");Eq(10L,s.World.Revision,"No occupancy writes at speed0");}}}
    static void BoundaryEquality(){var f=new Fixture(Initial(1,31,1,100));var p=f.Prepare();var s=Applied(f,p).Snapshot;Eq(0,s.Root.Location.Value.CellX,"Commit strict > keeps cell0 at32768");Eq(32768,s.Root.Location.Value.OffsetX,"Inclusive32768");Eq((byte?)1,Count(s,0),"Same-cell remove/add count1");Eq((byte?)0,Count(s,1),"Probe cell differs, no count move");Eq(1,p.Plan!.Trace.Count(e=>e.Stage=="OccupancyRemoveOld"),"Same-cell remove not optimized away");Eq(1,p.Plan.Trace.Count(e=>e.Stage=="OccupancyAddNew"),"Same-cell add not optimized away");}
    static void SkipOccupancy(){var f=new Fixture(Initial(1) with{Flags138=K(0x602)});var p=f.Prepare();var s=Applied(f,p).Snapshot;Eq(33,X(f.State.Snapshot()),"Native skip still moves");Eq((byte?)1,Count(s,0),"Flag138&400 old count unchanged");Eq((byte?)0,Count(s,1),"Flag138&400 new count unchanged");True(!p.Plan!.Trace.Any(e=>e.Occupancy!=null),"No occupancy calls");}
    static void Saturation(){foreach(byte count in new byte[]{0,255}){var w=new WorldInput(2);w.P1170[34]=count;var f=new Fixture(Initial(1,2,64,400),w);var p=f.Prepare();Eq(StepPlanStatus.Moved,p.Plan!.Status,"Known occupancy return/saturation does not become unsupported");var s=Applied(f,p).Snapshot;Eq(66,X(f.State.Snapshot()),"Actual same-cell movement");Eq((byte?)(count==0?1:255),Count(s,2),"Native remove then add saturating semantics");Eq(count==0?1:2,p.Plan.Effects.OfType<OccupancyByteEffect>().Count(),"Only actual kernel writes become effects");}}
    static void NonStepPrefixes()
    {
        var f=new Fixture(Initial(1));var stop=new Recovered_RawNpcCommand(1,9,8,7,6,5);f.Owner.Enqueue(stop);f.Owner.Enqueue(Tail);var r=f.Run();True(r.Preparation.Ticket==null&&r.ApplyResult==null,"Command1 idle does not manufacture step ticket");Eq(1,f.State.Snapshot().Idle18C4.Value,"Command1 reset0 then actual idle1");Eq(1,f.Queue.Count,"Command1 retains tail");Eq(stop,f.State.Snapshot().S.Value,"Stop successful copy");Eq(31,X(f.State.Snapshot()),"Stop no target snap");
        var zero=new Fixture(Initial(0,0));zero.Owner.Enqueue(Head);var z=zero.Run();Eq(DispatchStatus.ConsumedWithoutEstablish,z.Preparation.DispatchVisit.DispatchStatus,"Source speed failure after pop/reset/mode");True(z.Preparation.Ticket==null,"No fake step on establishment speed failure");Eq(0,zero.State.Snapshot().Counter18CC.Value,"Speed failure reset18cc committed");Eq(0,zero.State.Snapshot().Flags1448.Value&0x2000000,"Speed failure mode clear committed");Eq(18,zero.State.Snapshot().Idle18C4.Value,"Original idle invoked once");Eq(99,zero.State.Snapshot().FieldEFC.Value,"Speed failure precedes EFC clear");
        var unknown=new Fixture(Initial() with{Kind15C=default});unknown.Owner.Enqueue(Head);var before=unknown.Owner.Snapshot();var u=unknown.Prepare();Eq(DispatchStatus.UnsupportedBeforePop,u.DispatchVisit.DispatchStatus,"Unknown readiness refuses before pop");Eq(1,unknown.Queue.Count,"Before-pop queue retained");Eq(before.Root.C,unknown.State.Snapshot().C,"Before-pop C retained");Eq(before.RootRevision+1,unknown.Owner.Snapshot().RootRevision,"Unsupported visit still advances conservative root revision");
        var later=new Fixture(Attr(Initial(),0x177,1));later.Owner.Enqueue(Head);var a=later.Prepare();Eq(DispatchStatus.UnsupportedAfterPop,a.DispatchVisit.DispatchStatus,"Unknown accumulation branch after pop");Eq(0,later.Queue.Count,"After-pop unsupported retains consumed FIFO");Eq(Head,later.State.Snapshot().C.Value,"After-pop current C retained");Eq(Head,later.State.Snapshot().D.Value,"After-pop D retained");
    }
    static void UnsupportedLater(){var world=new WorldInput(2);world.Trigger[3*32+2]=123;var f=new Fixture(Initial(1,32,65,400),world);f.Owner.Enqueue(new(2,400,64,32<<16,0,0));var p=f.Prepare();Eq(StepPlanStatus.Unsupported,p.Plan!.Status,"Later trigger script unsupported");True(p.Ticket==null,"Unsupported has no ticket");Eq(0,p.Plan.Trace.Count,"NEW entire planned step discarded");var s=f.Owner.Snapshot();Eq(65,X(f.State.Snapshot()),"No successful shadow prefix applied");Eq((byte?)1,Count(s,2),"Original occupancy retained");Eq((byte?)0,Count(s,3),"Later occupancy not applied");Eq(0,f.Queue.Count,"Dispatch pop prefix retained");Eq(1,s.Root.Action140.Value,"Established action retained");Eq(123,s.TriggerCache110C.Value,"Shadow trigger reset discarded");Reject(f,null,WalkApplyDisposition.Unsupported);}
    static void ResolverRefusals(){foreach(int mode in new[]{0,1,2}){var w=new WorldInput();if(mode==0)w.Static[1*32+2]=null;if(mode==1)w.P1170[33]=1;var init=mode==2?Initial(0,2,505,450):Initial();if(mode==2)w=new WorldInput(15);var f=new Fixture(init,w);f.Owner.Enqueue(mode==2?new(2,600,64,2<<16,0,0):Head);var p=f.Prepare();Eq(DispatchStatus.UnsupportedAfterPop,p.DispatchVisit.DispatchStatus,"Resolver refusal after committed pop");True(p.Ticket==null,"Resolver refusal no ticket");True(p.Plan==null,"Resolver refusal never steps");Eq(1,p.DispatchVisit.Consumed,"Prefix consumed exactly1");Eq(0,f.Queue.Count,"Prefix FIFO consumed");Eq(0,f.State.Snapshot().Action140.Value,"No action install");Eq(X(init),X(f.State.Snapshot()),"No movement");Eq(0,f.State.Snapshot().Counter18CC.Value,"Earlier reset18cc retained");Eq(0,f.State.Snapshot().FieldEFC.Value,"Earlier EFC clear retained");Eq(init.Context,f.State.Snapshot().Context,"Unsupported resolver no context write");}}
    static void Tickets(){var a=new Fixture(Initial(1));var b=new Fixture(Initial(1));var p=a.Prepare();Reject(b,p.Ticket,WalkApplyDisposition.ForeignTicket);Reject(a,null,WalkApplyDisposition.Unsupported);var next=a.Prepare();Reject(a,p.Ticket,WalkApplyDisposition.Superseded);Applied(a,next);Reject(a,next.Ticket,WalkApplyDisposition.AlreadyConsumed);var c=new Fixture(Initial(1));var old=c.Prepare();c.Queue.Recovered_StoreRaw(new(777,0,0,0,0,0));var unsupported=c.Prepare();True(unsupported.Ticket==null,"New unsupported visit invalidates old work");Reject(c,old.Ticket,WalkApplyDisposition.Superseded);}
    static void ForgedRecords(){var f=new Fixture(Initial(1));var p=f.Prepare();var ticket=Ticket(p);var fakeRoot=ticket.Plan.ExpectedRoot with{Location=K(ticket.Plan.ExpectedRoot.Location.Value with{OffsetX=7})};var fakeFinal=ticket.Plan.FinalRoot with{Action140=K(99)};var wrapper=p with{Plan=null};Eq(7,fakeRoot.Location.Value.OffsetX,"Public record with exists");Eq(99,fakeFinal.Action140.Value,"Caller modified only copied final record");True(wrapper.Plan==null,"Preparation record forge demonstrated");Eq(31,X(f.State.Snapshot()),"Copies did not change root");True(typeof(WalkApplyTicket).IsSealed,"Ticket sealed");Eq(0,typeof(WalkApplyTicket).GetConstructors().Length,"No public ticket constructor");True(typeof(WalkApplyTicket).GetProperties().All(p=>p.SetMethod==null||!p.SetMethod.IsPublic),"No public ticket setters");True(typeof(FiniteWalkAuthority).GetMethods().Where(m=>m.Name=="Apply").All(m=>m.GetParameters().Length==1&&m.GetParameters()[0].ParameterType==typeof(WalkApplyTicket)),"No Apply(plan/evidence/snapshot) bypass");Applied(f,p);Eq(33,X(f.State.Snapshot()),"Exact retained plan applied despite equivalent/copy forgeries");}
    static void QueueFences(){foreach(int mode in new[]{0,1,2,3}){var f=new Fixture(Initial(1));var p=f.Prepare();var cap=f.Queue.Capture();if(mode==0){f.Queue.Recovered_StoreRaw(Tail);}if(mode==1){for(int i=0;i<5;i++){f.Queue.Recovered_StoreRaw(Tail);f.Queue.Recovered_TryPopRaw(out _);}}if(mode==2){f.Queue.Recovered_ClearCursors();}if(mode==3){f.Queue.Recovered_StoreRaw(Tail);f.Queue.Recovered_ClearCursors();}if(mode!=0){Eq(cap.Count,f.Queue.Count,"ABA restored visible count");Eq(cap.RawHeadIndex,f.Queue.RawHeadIndex,"ABA restored visible head");Seq(cap.Pending,f.Queue.Recovered_CopyPendingRaw(),"ABA restored logical content");}True(f.Queue.MutationVersion>cap.MutationVersion,"Alias version advances");Reject(f,p.Ticket,WalkApplyDisposition.StaleQueue);}var replacement=new Fixture(Initial(1));foreach(var c in new[]{Head,Tail,Tail})replacement.Owner.Enqueue(c);var prepared=replacement.Prepare();int oldCount=replacement.Queue.Count;replacement.Queue.Recovered_TryPopRaw(out _);replacement.Queue.Recovered_StoreRaw(Head);Eq(oldCount,replacement.Queue.Count,"Same-count pending replacement");Reject(replacement,prepared.Ticket,WalkApplyDisposition.StaleQueue);
        var ok=new Fixture(Initial(1));var q=ok.Prepare();ok.Queue.Recovered_TryPeekRaw(out _);ok.Queue.Recovered_TryPopRaw(out _);ok.Queue.Recovered_CopyPendingRaw();ok.Queue.Recovered_CopyPhysicalSlotsForInspection();ok.Queue.Capture();Applied(ok,q);}
    static void RawQueue(){var q=new Recovered_RawNpcCommandQueue();Eq(0L,q.MutationVersion,"Initial version0");q.Recovered_ClearCursors();Eq(1L,q.MutationVersion,"Empty reset is mutation");for(int i=0;i<5;i++)Eq(Recovered_RawCommandStoreResult.StoredLocally,q.Recovered_StoreRaw(new(2,i,-i,int.MinValue,int.MaxValue,17)),"Five raw stores");Eq(6L,q.MutationVersion,"Five successful stores");Eq(Recovered_RawCommandStoreResult.Full,q.Recovered_StoreRaw(Head),"Full unchanged");Eq(6L,q.MutationVersion,"Failed full does not version");q.Recovered_TryPopRaw(out var old);Eq(7L,q.MutationVersion,"Successful pop version");var slot=q.Recovered_CopyPhysicalSlotsForInspection()[0];Eq(0,slot.KindAt0x00,"Native pop only clears kind");Eq(old with{KindAt0x00=0},slot,"All stale operands preserved");q.Recovered_ClearCursors();Eq(8L,q.MutationVersion,"Explicit reset version");Eq(slot,q.Recovered_CopyPhysicalSlotsForInspection()[0],"Reset preserves raw slots");True(!q.Recovered_TryPopRaw(out _),"Empty pop false");Eq(8L,q.MutationVersion,"Failed empty no version");}
    static void CopiesAndClaims(){var initial=Initial(1);var attrs=(Dictionary<int,int>)initial.Attributes;var w=new WorldInput();var f=new Fixture(initial,w);attrs[0x99]=777;w.P1170[32]=99;w.P1170[33]=99;w.Static[34]=15;var s=f.Owner.Snapshot();s.World.CopyOverlay(0x1170)[32]=123;Eq(2,f.State.Snapshot().Attributes[0x99],"Initial attributes copied");Eq((byte?)1,Count(f.Owner.Snapshot(),0),"World copied from seed");Eq((byte?)0,Count(f.Owner.Snapshot(),1),"Returned arrays are copies");Throws(()=>new FiniteWalkAuthority(f.State,new WalkWorldSeed(new WorldInput().Freeze()),RootSeed()),"Same root exclusive claim");var shared=new WalkWorldSeed(new WorldInput().Freeze());var one=new FiniteWalkAuthority(new(new(),Initial()),shared,RootSeed());Throws(()=>new FiniteWalkAuthority(new(new(),Initial()),shared,RootSeed()),"Same world seed exclusive claim");Applied(f,f.Prepare());Eq(33,X(f.State.Snapshot()),"Seed edits cannot alter eventual Apply");}
    static void PublicBypass(){var f=new Fixture();var frame=f.Frames.Next();var s=f.Owner.Snapshot();Throws(()=>WalkDispatcher.ContinueAtCommandBoundary(frame,f.State,Boundary(frame)),"Claimed state direct dispatcher blocked");Unchanged(s,f.Owner,"Public bypass changes nothing");}
    static void RejectedFrame(){var clock=new Clock();var core=new KCoreServerShell(clock,new KSubWorldSet(Array.Empty<WorldLoop>()));core.Init();True(core.Breathe().Advanced,"Initial actual Breathe accepts");var r=core.Breathe();True(!r.Advanced,"Immediate actual Breathe rejects");Throws(()=>AcceptedCoreFrame.From(r,0),"Cannot convert actual rejection into accepted token");}
    static void SameFrameLowerBoundary(){var f=new Fixture(Initial(1));var frame=f.Frames.Next();var p=f.Owner.PrepareAtCommandBoundary(frame,Boundary(frame));Applied(f,p);var p2=f.Owner.PrepareAtCommandBoundary(frame,Boundary(frame));Applied(f,p2);Eq(35,X(f.State.Snapshot()),"Lower boundary does not add invented frame-id dedup");Reject(f,p2.Ticket,WalkApplyDisposition.AlreadyConsumed);/* This does NOT assert same NPC native heartbeat legitimately reaches this boundary twice. */}
    static void DefaultResolver(){var q=new Recovered_RawNpcCommandQueue();q.Recovered_StoreRaw(Head);var s=new WalkState(q,Initial());var frames=new Frames();var frame=frames.Next();var p=WalkDispatcher.ContinueAtCommandBoundary(frame,s,Boundary(frame));Eq(DispatchStatus.UnsupportedAfterPop,p.DispatchStatus,"Null resolver remains finite default");Eq(UnsupportedKind.DirectionResolver,p.Boundary!.Kind,"Original far resolver boundary");Eq(31,X(s.Snapshot()),"No default movement");Eq(0,s.Snapshot().Action140.Value,"No default install");}
    static void UnknownProfile(){foreach(var i in new[]{Initial(1) with{Callback150=K(1L)},Initial(1) with{Kind15C=default},Attr(Initial(1),0xb9,null),Initial(1) with{Location=default}}){var f=new Fixture(i);var p=f.Prepare();True(p.Ticket==null,"Unknown callback/profile gives no ticket");Reject(f,null,WalkApplyDisposition.Unsupported);}var badRoot=RootSeed() with{ContextOwnerRootIdentity=K("other")};var a=new Fixture(Initial(),root:badRoot);a.Owner.Enqueue(Head);var r=a.Prepare();True(r.Ticket==null,"Mismatched root ownership never applies");Eq(31,X(a.State.Snapshot()),"Mismatched provenance unmoved");}
    // Reflection below is strictly test-only fault injection, not a hostile-in-process security claim.
    static FieldInfo Field(object value,string name)=>value.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)??throw new Exception("Missing test fault target "+name);
    static object Get(object value,string name)=>Field(value,name).GetValue(value)!;
    static void Set(object value,string name,object? replacement)=>Field(value,name).SetValue(value,replacement);
    static void SerializedAliases()
    {
        var f=new Fixture(Initial(1));var p=f.Prepare();var gate=typeof(Recovered_RawNpcCommandQueue).GetProperty("SyncRoot",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(f.Queue)!;
        using var started=new ManualResetEventSlim();Task? task=null;
        lock(gate)
        {
            task=Task.Run(()=>{started.Set();f.Queue.Recovered_StoreRaw(Tail);});True(started.Wait(2000),"Alias worker started");True(!task.Wait(40),"Alias cannot mutate while shared owner gate held");
            Applied(f,p);Eq(33,X(f.State.Snapshot()),"Apply executes under same held gate");Eq(0,f.Queue.Count,"Alias still blocked during commit");
        }
        True(task!.Wait(2000),"Alias proceeds after commit gate released");Eq(1,f.Queue.Count,"Serialized alias store visible after commit");
        using var readerStarted=new ManualResetEventSlim();Task<WalkSnapshot>? reader=null;
        lock(gate){reader=Task.Run(()=>{readerStarted.Set();return f.State.Snapshot();});True(readerStarted.Wait(2000),"Snapshot worker started");True(!reader.Wait(40),"Snapshot cannot observe partial root while gate held");}
        True(reader!.Wait(2000),"Reader resumes after gate");Eq(33,X(reader.Result),"Reader sees complete actual movement");
        Set(f.Owner,"busy",true);Throws(()=>f.Owner.Enqueue(Tail),"Explicit nonreentrant owner guard");Set(f.Owner,"busy",false);
    }
    static void StaleObservations()
    {
        foreach(int mode in Enumerable.Range(0,11))
        {
            var f=new Fixture(Initial(1));var p=f.Prepare();
            if(mode==0)Set(f.Owner,"revision",f.Owner.Snapshot().RootRevision+1);
            if(mode==1)Set(f.Owner,"triggerCache",K(321));
            if(mode==2)Set(f.State,"Data",((WalkInitialState)Get(f.State,"Data")) with{Location=K(f.State.Snapshot().Location.Value with{OffsetX=123})});
            if(mode==3)Set(f.State,"Data",Attr((WalkInitialState)Get(f.State,"Data"),0x99,9));
            if(mode==4)((byte?[][])Get(Get(f.Owner,"world"),"overlays"))[0][32]=9;
            if(mode==5)((uint?[])Get(Get(f.Owner,"world"),"staticCells"))[77]=9;
            if(mode==6)((int?[])Get(Get(f.Owner,"world"),"triggerCells"))[77]=9;
            if(mode==7)Set(Get(f.Owner,"world"),"<Revision>k__BackingField",999L);
            if(mode==8)Set(Get(Get(f.Owner,"world"),"metadata"),"<OriginX>k__BackingField",17);
            if(mode==9)Set(f.Owner,"root",((WalkRootSeed)Get(f.Owner,"root")) with{PoolSlotRootIdentity=K("other")});
            if(mode==10)Set(f.Owner,"root",((WalkRootSeed)Get(f.Owner,"root")) with{ContextOwnerRootIdentity=K("other")});
            Reject(f,p.Ticket,mode<4||mode>=9?WalkApplyDisposition.StaleRoot:WalkApplyDisposition.StaleWorld);
        }
        var same=new Fixture(Initial(1));var next=same.Prepare();var data=(WalkInitialState)Get(same.State,"Data");Set(same.State,"Data",data with{Attributes=new Dictionary<int,int>(data.Attributes)});Applied(same,next);Eq(33,X(same.State.Snapshot()),"Equivalent attributes compared by values, not record dictionary identity");
    }
    static void Overflow()
    {
        var f=new Fixture(Initial(1),root:RootSeed(long.MaxValue));var before=f.Owner.Snapshot();Throws(()=>f.Prepare(),"Root exhaustion before dispatch");Unchanged(before,f.Owner,"Root exhaustion changes no state");
        var queue=new Recovered_RawNpcCommandQueue();queue.Recovered_StoreRaw(Head);Set(queue,"_mutationVersion",long.MaxValue);var physical=queue.Recovered_CopyPhysicalSlotsForInspection();Throws(()=>queue.Recovered_TryPopRaw(out _),"Queue pop version exhaustion");Eq(1,queue.Count,"Exhausted queue count unchanged");Seq(physical,queue.Recovered_CopyPhysicalSlotsForInspection(),"Exhausted pop slot unchanged");Throws(()=>queue.Recovered_ClearCursors(),"Reset exhaustion");
        var state=new WalkState(queue,Initial());var frames=new Frames();var frame=frames.Next();var snap=state.Snapshot();Throws(()=>WalkDispatcher.ContinueAtCommandBoundary(frame,state,Boundary(frame)),"Standalone dispatch checks queue overflow before CurrentCopy");Eq(snap.C,state.Snapshot().C,"Exhausted standalone dispatch C unchanged");
        var world=new WorldInput();var ownedState=new WalkState(new(),Initial(1));var owner=new FiniteWalkAuthority(ownedState,new WalkWorldSeed(world.Freeze(long.MaxValue)),RootSeed());frame=frames.Next();var p=owner.PrepareAtCommandBoundary(frame,Boundary(frame));var captured=owner.Snapshot();Throws(()=>owner.Apply(Ticket(p)),"World exhaustion before commit");Unchanged(captured,owner,"World exhaustion no root/occupancy/cache prefix");
    }
    static void InvalidEffects()
    {
        foreach(int mode in new[]{0,1,2})
        {
            var f=new Fixture(Initial(1));var p=f.Prepare();var plan=Ticket(p).Plan;var effects=plan.Effects.ToArray();
            if(mode==0)effects=effects.Skip(1).ToArray();
            if(mode==1){int idx=Array.FindIndex(effects,e=>e is OccupancyByteEffect);var old=(OccupancyByteEffect)effects[idx];effects[idx]=(OccupancyByteEffect)Activator.CreateInstance(typeof(OccupancyByteEffect),BindingFlags.Instance|BindingFlags.NonPublic,null,new object[]{old.PC,old.RegionByteOffset+1,old.Before,old.After},null)!;}
            if(mode==2)(effects[0],effects[1])=(effects[1],effects[0]);
            Set(plan,"<Effects>k__BackingField",Array.AsReadOnly(effects));Reject(f,p.Ticket,WalkApplyDisposition.InvalidEffects);
        }
    }
    sealed class TestResolver(int numeric=1,bool wrongContext=false,bool reuse=false):IWalkEstablishmentResolver
    {
        WalkEstablishmentResolution? prior;
        public WalkEstablishmentResolution Resolve(WalkEstablishmentRequest r)
        {
            if(reuse&&prior!=null)return prior;
            var after=wrongContext?r.ContextBefore with{Word18=999}:r.ContextBefore with{Word14=0};
            prior=new WalkEstablishmentResolution.Supported(r,numeric,r.ContextBefore,after,r.PreservedDirection,48,new(10,10240,0,0,"NEW contract test resolver; not actual terrain proof"));return prior;
        }
    }
    static void ResolverContract()
    {
        var frames=new Frames();foreach(int numeric in new[]{0,-1,1}){var q=new Recovered_RawNpcCommandQueue();q.Recovered_StoreRaw(Head);var state=new WalkState(q,Initial());var frame=frames.Next();var r=WalkDispatcher.ContinueAtCommandBoundary(frame,state,Boundary(frame),new TestResolver(numeric));Eq(DispatchStatus.EstablishedWithNotificationDisposition,r.DispatchStatus,"Source establishment ignores numeric resolver return "+numeric);Eq(1,state.Snapshot().Action140.Value,"Installs despite numeric result");}
        var resolver=new TestResolver(reuse:true);foreach(int index in new[]{0,1}){var q=new Recovered_RawNpcCommandQueue();q.Recovered_StoreRaw(Head);var state=new WalkState(q,Initial());var frame=frames.Next();var r=WalkDispatcher.ContinueAtCommandBoundary(frame,state,Boundary(frame),resolver);Eq(index==0?DispatchStatus.EstablishedWithNotificationDisposition:DispatchStatus.UnsupportedAfterPop,r.DispatchStatus,"Exact request response binding");if(index==1)Eq(new MovementContext(11,22,33,44),state.Snapshot().Context.Value,"Wrong request response rejected before context writes");}
        var queue=new Recovered_RawNpcCommandQueue();queue.Recovered_StoreRaw(Head);var bad=new WalkState(queue,Initial());var f=frames.Next();var result=WalkDispatcher.ContinueAtCommandBoundary(f,bad,Boundary(f),new TestResolver(wrongContext:true));Eq(DispatchStatus.UnsupportedAfterPop,result.DispatchStatus,"Resolver cannot change Word18");Eq(0,bad.Snapshot().Action140.Value,"Invalid response no installation");
    }
}

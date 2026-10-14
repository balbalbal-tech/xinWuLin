using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.MovementProbe;
using Jianxia2.Server.GS.MovementOccupancy;
using Jianxia2.Server.GS.WalkDispatch;
using Jianxia2.Server.GS.WalkStep;

// Independent source-oracle tests. Synthetic observations do NOT prove a live map or actor.
// This tests a real dispatcher checkpoint followed by a PURE step plan, not applied movement.
static class Program
{
    const string FixtureSha="b46e68db6be2607b15144ddc0f34a48cb2e3c8743b10e722bf3347ca9697093c";
    static int checks, plans;
    static Known<T> K<T>(T x)=>Known<T>.Of(x);
    static void Eq<T>(T expected,T actual,string label)
    { checks++; if(!EqualityComparer<T>.Default.Equals(expected,actual))throw new Exception($"{label}: expected {expected}, actual {actual}"); }
    static void True(bool v,string label)=>Eq(true,v,label);
    static void Seq<T>(IEnumerable<T> expected,IEnumerable<T> actual,string label)=>True(expected.SequenceEqual(actual),label);
    static int[] Ints(JsonElement e)=>e.EnumerateArray().Select(x=>x.GetInt32()).ToArray();
    static void Keys(JsonElement e,params string[] keys)
    {var names=e.EnumerateObject().Select(p=>p.Name).ToArray();True(names.Length==keys.Length&&names.ToHashSet().SetEquals(keys),"Exact fixture fields");}
    static void Throws(Action action,string label)
    {bool hit=false;try{action();}catch(ArgumentException){hit=true;}True(hit,label);}
    static WalkInitialState Initial(int speed=31,int targetX=400,int targetY=64)=>new()
    {
        SourceId=K(42u),OwnerIndex=K(3),Flags138=K(0x202),Kind15C=K(1),Action140=K(1),
        Callback148=K(WalkDispatcher.WalkCallback),Callback150=K(0L),DispatchFlag158=K((byte)9),
        Flags1448=K(0x2000400),Field14CC=K((short)101),Counter18B0=K(13),Idle18C4=K(17),Counter18CC=K(23),FieldEFC=K(99),
        C=K(new Recovered_RawNpcCommand(2,targetX,targetY,0,-17,71)),
        D=K(new Recovered_RawNpcCommand(1,21,22,23,24,25)),S=K(new Recovered_RawNpcCommand(2,31,32,33,34,35)),
        Location=K(new SourceLocation(0,0,2,2,0,0,7,64,64)),Context=K(new MovementContext(11,22,33,44)),
        Player=K(new PlayerRelation(3,99,88,255)),
        Attributes=new Dictionary<int,int>{{2,1},{0x99,speed},{0xa8,0},{0xb9,0},{0xc1,0},{0xc2,0},{0x177,0},{0x182,0}}
    };
    static WalkInitialState Attr(WalkInitialState s,int key,int? value)
    {var a=new Dictionary<int,int>(s.Attributes);if(value.HasValue)a[key]=value.Value;else a.Remove(key);return s with{Attributes=a};}
    sealed class WorldInput
    {
        public uint?[] Static=Enumerable.Repeat<uint?>(0,512).ToArray();
        public int?[] Trigger=Enumerable.Repeat<int?>(0,512).ToArray();
        public byte?[] P1170=Enumerable.Repeat<byte?>(0,512).ToArray(),P1370=Enumerable.Repeat<byte?>(0,512).ToArray(),P1570=Enumerable.Repeat<byte?>(0,512).ToArray();
        public WorldInput(int x=2,int y=2){P1170[y*16+x]=1;}
        public WalkWorldSnapshot Freeze(int originX=0,int originY=0)=>new("synthetic-world",10,0,0,1,originX,originY,Static,Trigger,P1170,P1370,P1570,"NEW explicitly constructed trigger-free synthetic fixture, not production map evidence");
    }
    static (WalkState State,WalkSnapshot Snapshot,WalkVisitResult Visit,WalkStepEvidence Evidence) Boundary(WalkInitialState initial,params Recovered_RawNpcCommand[] commands)
    {
        var queue=new Recovered_RawNpcCommandQueue();foreach(var c in commands)queue.Recovered_StoreRaw(c);
        var state=new WalkState(queue,initial);
        var visit=WalkDispatcher.ContinueAtCommandBoundary(AcceptedCoreFrame.From(new CoreBreatheResult(true,7),1234),state,
            new(7,42,"Synthetic fixture attests prior source command boundary; not blanket heartbeat authorization"));
        var snapshot=state.Snapshot();
        var evidence=new WalkStepEvidence {DispatchVisit=visit,RootIdentity="synthetic-root",RootRevision=20,WorldIdentity="synthetic-world",WorldRevision=10,
            Basis="Synthetic fixture: matching serialized root/world and actual dispatcher checkpoint",RootPoolIndex0C=K(5),PoolCount=K(8),
            PoolSlotRootIdentity=K("synthetic-root"),ContextOwnerRootIdentity=K("synthetic-root"),OwnsCurrentOccupancy=K(true),TriggerCache110C=K(123)};
        return(state,snapshot,visit,evidence);
    }
    static StepPlan Plan(WalkInitialState initial,WalkWorldSnapshot? world=null,Func<WalkStepEvidence,WalkStepEvidence>? evidenceEdit=null)
    {
        var b=Boundary(initial);world??=new WorldInput(initial.Location.Value.CellX,initial.Location.Value.CellY).Freeze();
        var before=world.CopyOverlay(0x1170);var evidence=evidenceEdit==null?b.Evidence:evidenceEdit(b.Evidence);var plan=FiniteWalkStep.PlanAt5bbd96(b.Snapshot,world,evidence);plans++;
        Eq(b.Snapshot,b.State.Snapshot(),"Pure planner leaves actual dispatcher state unchanged");Seq(before,world.CopyOverlay(0x1170),"Pure planner leaves world unchanged");
        Eq(7L,plan.Frame,"Original frame retained");Eq(evidence.RootRevision,plan.ExpectedRootRevision,"Supplied root precondition retained even on rejection");Eq(evidence.WorldRevision,plan.ExpectedWorldRevision,"Supplied world precondition retained even on rejection");
        return plan;
    }
    static string[] Stages(StepPlan p)=>p.Trace.Select(e=>e.Stage).ToArray();
    static readonly string[] Success=["PoolLookupIdentity","DirectClearProbe","DirectionStore","OffsetXWrite","OffsetYWrite","OccupancyRemoveOld","NormalizeX","NormalizeY","OccupancyAddNew","SourceStepReturn1","TriggerQueryZero"];
    static readonly string[] Near=["PoolLookupIdentity","NearContextReset","DirectionStore","SourceStepReturn0","StopCounters","InstallIdleActionPair","IdleActionInstalled"];
    static void Position(StepPlan p,int x,int y,int fx,int fy)
    {var l=p.FinalRoot.Location.Value;Seq(new[]{x,y,fx,fy},new[]{l.CellX,l.CellY,l.OffsetX,l.OffsetY},"Final source cells/offsets");Eq(x*32,l.BaseX,"Derived baseX");Eq(y*32,l.BaseY,"Derived baseY");}
    static void Unsupported(StepPlan p,StepUnsupportedKind? kind=null)
    {Eq(StepPlanStatus.Unsupported,p.Status,"Typed unsupported");True(!p.CanApply,"Unsupported cannot apply");True(p.Unsupported!=null,"Reason required");if(kind.HasValue)Eq(kind.Value,p.Unsupported!.Kind,"Unsupported kind");Eq(0,p.Trace.Count,"NEW inert planning refusal drops proposed effects");Eq((WalkInitialState)p.ExpectedRoot,p.FinalRoot,"Unsupported preserves dispatcher prefix exactly");Eq(p.InitialTriggerCache110C,p.FinalTriggerCache110C,"Unsupported cache unchanged");Eq(0,p.SuccessfulSubsteps,"No applicable success count on unsupported");}
    static void Main(string[] args)
    {
        True(args.Length<=1,"Usage runner [fixture path]");var bytes=File.ReadAllBytes(args.Length==0?Path.Combine(AppContext.BaseDirectory,"fixtures.json"):args[0]);
        Eq(FixtureSha,Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),"Independent fixture hash");
        using var doc=JsonDocument.Parse(bytes);var f=doc.RootElement;
        Keys(f,"schema","oracle","sourceElfSha256","tables","directions","speeds","near","boundaries","context","partial");
        Eq("gs-walk-step-literal-v1",f.GetProperty("schema").GetString(),"Schema");
        Directions(f);Speeds(f);Partial(f);NearCases();BoundaryCases(f);UnknownCases();DispatcherIntegration();WholeRootPreservation();Copies();
        Console.WriteLine($"PASS {checks} checks / {plans} finite plans; independent literal/static oracle; actual dispatcher checkpoint + pure step planner; NO applied walking/live integration or original GS execution");
    }
    static void Directions(JsonElement f)
    {
        var x=Ints(f.GetProperty("tables").GetProperty("X"));var y=Ints(f.GetProperty("tables").GetProperty("Y"));Eq(64,x.Length,"64 X constants");Eq(64,y.Length,"64 Y constants");
        for(int i=0;i<64;i++){Eq(x[i],SourceDirectionMath.XComponent(i),"Literal X"+i);Eq(y[i],SourceDirectionMath.YComponent(i),"Literal Y"+i);}
        Eq(11,f.GetProperty("directions").GetArrayLength(),"Exact direction case count");
        foreach(var c in f.GetProperty("directions").EnumerateArray())
        {Keys(c,"name","delta","distance","q","direction","table");var d=Ints(c.GetProperty("delta"));Eq(c.GetProperty("direction").GetInt32(),SourceDirectionMath.Quantize(0,0,d[0],d[1]),c.GetProperty("name").GetString()!);}
        for(int q=-1024;q<=1024;q++)foreach(int dx in new[]{-1,0,1})
        {
            // Independent nearest-entry oracle, stable smallest-index tie; no candidate quantizer reuse.
            int i=Enumerable.Range(0,33).OrderBy(i=>Math.Abs(y[i]-q)).ThenBy(i=>i).First();int expected=dx>=0&&i!=0?64-i:i;
            Eq(expected,SourceDirectionMath.SelectDirectionFromQ(q,dx),$"Exhaustive q={q}, dx={dx}");
        }
        Eq(-1,SourceDirectionMath.Quantize(-7,9,-7,9),"Coincident coordinates");
        Eq(59,SourceDirectionMath.SelectDirectionFromQ(877,1),"Tie retains5 then reflects59");Eq(58,SourceDirectionMath.SelectDirectionFromQ(876,1),"Below tie selects6 then58");
        foreach(int d in new[]{-1,64,int.MinValue,int.MaxValue})Throws(()=>SourceDirectionMath.XComponent(d),"Invalid table index");
        foreach(int q in new[]{-1025,1025})Throws(()=>SourceDirectionMath.SelectDirectionFromQ(q,1),"Invalid q");
        Throws(()=>SourceDirectionMath.Quantize(0,0,4096,0),"Reject square equal2^24");Throws(()=>SourceDirectionMath.Quantize(0,0,4098,1),"Reject ambiguous binary32 domain");Throws(()=>SourceDirectionMath.Quantize(int.MinValue,0,int.MaxValue,0),"Reject signed subtraction overflow domain");
    }
    static void Speeds(JsonElement f)
    {
        Eq(7,f.GetProperty("speeds").GetArrayLength(),"Exact speed cases");
        foreach(var c in f.GetProperty("speeds").EnumerateArray())
        {
            Keys(c,"speed","substeps");int speed=c.GetProperty("speed").GetInt32();int[] steps=Ints(c.GetProperty("substeps"));var p=Plan(Initial(speed));
            Eq(speed,p.SelectedSpeed,"Selected speed");Eq(steps.Length,p.SuccessfulSubsteps,"Source31 split count");
            Eq(speed==0?StepPlanStatus.NoSubstepsSpeedZero:StepPlanStatus.Moved,p.Status,"Speed outcome");
            Position(p,2,2,steps.Sum()*1024,0);Eq(1,p.FinalRoot.Action140.Value,"Walking stays selected");Eq(0x1000000,p.FinalRoot.Flags1448.Value,"Final flags1000000 set and400 cleared");Eq(23,p.FinalRoot.Counter18CC.Value,"A177zero retains18cc");
            Eq(steps.Length,p.Trace.Count(e=>e.Stage=="SourceStepReturn1"),"Exactly one source return per substep");
            if(speed==0){Seq(new[]{"StepPlanEntry","SetMovementFlag1000000","ClearMovementFlag400"},Stages(p),"Zero speed no query/mutation/trigger/stop");Eq(123,p.FinalTriggerCache110C.Value,"Zero speed preserves cache");}
            else{Eq(0,p.FinalTriggerCache110C.Value,"Zero trigger clears cache");Eq(steps.Length,p.Trace.Count(e=>e.Stage=="TriggerQueryZero"),"Trigger after every success");Eq(1,p.Trace.Count(e=>e.Stage=="TriggerCacheWriteZero"),"Cache reset once");}
            var initial=Initial(9) with{C=K(new Recovered_RawNpcCommand(2,400,64,unchecked(speed<<16),0,0))};
            if(speed!=0)Eq(speed,Plan(initial).SelectedSpeed,"Unsigned high16 overridesA99");
        }
        Unsupported(Plan(Initial(-1)),StepUnsupportedKind.Profile);
    }
    static void Partial(JsonElement f)
    {
        var c=f.GetProperty("partial");Eq("speed32_retains31_before_near_stop",c.GetProperty("name").GetString(),"Partial fixture identity");
        var p=Plan(Initial(32,80,64));Eq(StepPlanStatus.StoppedNearTarget,p.Status,"Second substep near stops");True(p.CanApply,"Near stop is applicable source result");Position(p,2,2,31744,0);Eq(1,p.SuccessfulSubsteps,"Retains first displacement");
        Seq(new[]{"StepPlanEntry"}.Concat(Success).Concat(new[]{"TriggerCacheWriteZero"}).Concat(Near),Stages(p),"Exact literal partial source order");
        Eq((sbyte)48,p.FinalRoot.Location.Value.Direction,"Preserved east direction on second near");Eq(new MovementContext(0,0,33,0),p.FinalRoot.Context.Value,"Near context preserves word18");Eq(0,p.FinalRoot.Action140.Value,"Stop selects idle");Eq(WalkDispatcher.IdleCallback,p.FinalRoot.Callback148.Value,"Idle callback pair");Eq(0,p.FinalRoot.Idle18C4.Value,"No second idle callback this frame");Eq(0,p.FinalRoot.Counter18B0.Value,"Stop resets18b0");Eq((byte)1,p.FinalRoot.DispatchFlag158.Value,"Stop installed");Eq(0x400,p.FinalRoot.Flags1448.Value,"Skip both final movement flag writes");
        Eq(0,p.FinalTriggerCache110C.Value,"First successful trigger retained");Eq(95,(p.FinalRoot.Location.Value.BaseX*1024+p.FinalRoot.Location.Value.OffsetX)>>10,"No target snapping");
        var query=p.Trace.Single(e=>e.Stage=="DirectClearProbe");Eq(0,query.Probe!.Value.SourceCode,"Own occupied same-cell exception");Eq(0x6da471,query.Probe.Value.SourceSite,"Query happened while own cell still occupied");
        var remove=p.Trace.Single(e=>e.Stage=="OccupancyRemoveOld").Occupancy!;var add=p.Trace.Single(e=>e.Stage=="OccupancyAddNew").Occupancy!;
        OccupancyTrace(remove,0x1192,1,0);OccupancyTrace(add,0x1192,0,1);
        Eq(0x5f09aau,p.Trace.Single(e=>e.Stage=="TriggerCacheWriteZero").PC,"Actual cache store PC");
        var p31=Plan(Initial(31,80,64));Eq(StepPlanStatus.Moved,p31.Status,"31 finishes without same-frame arrival retest");Eq(1,p31.FinalRoot.Action140.Value,"31 still action1");Position(p31,2,2,31744,0);
    }
    static void OccupancyTrace(Recovered_OccupancyResult result,int offset,byte before,byte after)
    {
        Eq(Recovered_OccupancyStatus.SourceReturned,result.Status,"Existing occupancy module used");Eq(1,result.SourceReturn,"Occupancy source return");Eq(2,result.Accesses.Count,"One read then write");
        Eq(new Recovered_OccupancyAccess(Recovered_OccupancyAccessKind.Read,offset,before,before),result.Accesses[0],"Ordered occupancy read");
        Eq(new Recovered_OccupancyAccess(Recovered_OccupancyAccessKind.Write,offset,before,after),result.Accesses[1],"Ordered occupancy write");
    }
    static void NearCases()
    {
        foreach(var d in new[]{(15,0),(15,5)})
        {
            var w=new WorldInput();Array.Fill(w.Static,null);Array.Fill(w.Trigger,null);Array.Fill(w.P1170,null);Array.Fill(w.P1570,null);
            var p=Plan(Initial(31,64+d.Item1,64+d.Item2),w.Freeze());Eq(StepPlanStatus.StoppedNearTarget,p.Status,"Strict near distance<256");Seq(new[]{"StepPlanEntry"}.Concat(Near),Stages(p),"Near has no terrain or trigger reads");Position(p,2,2,0,0);Eq((sbyte)7,p.FinalRoot.Location.Value.Direction,"Near keeps direction");Eq(123,p.FinalTriggerCache110C.Value,"Near no trigger write");Eq(new MovementContext(0,0,33,0),p.FinalRoot.Context.Value,"Near exact context writes");
        }
        var threshold=Plan(Initial(1,80,64));Eq(StepPlanStatus.Moved,threshold.Status,"Distance256 is not near");Eq(new MovementContext(11,0,33,44),threshold.FinalRoot.Context.Value,"Clear only resets14");
        var fractional=Initial(1,80,64);fractional=fractional with{Location=K(fractional.Location.Value with{OffsetX=1023})};
        var pFraction=Plan(fractional);Eq(StepPlanStatus.Moved,pFraction.Status,"Fractional current truncated by>>10, not rounded");Position(pFraction,2,2,2047,0);
        var zeroCache=Plan(Initial(),evidenceEdit:e=>e with{TriggerCache110C=K(0)});True(!zeroCache.Trace.Any(e=>e.Stage=="TriggerCacheWriteZero"),"Equal zero cache no write");
        var skipped=Plan(Initial() with{Flags138=K(0x602)},evidenceEdit:e=>e with{OwnsCurrentOccupancy=default});Eq(StepPlanStatus.Moved,skipped.Status,"Known source skip-occupancy flag");True(skipped.Trace.All(e=>e.Occupancy==null),"Flags138400 skips occupancy calls, distinct from1448");Eq(0x602,skipped.FinalRoot.Flags138.Value,"Root138 flags unchanged");
        foreach(short field in new short[]{-1,100,101}){var p=Plan(Initial(0) with{Field14CC=K(field)});Eq(StepPlanStatus.NoSubstepsSpeedZero,p.Status,"Both on-foot mode branches");}
    }
    static void BoundaryCases(JsonElement f)
    {
        Eq(5,f.GetProperty("boundaries").GetArrayLength(),"Exact boundary cases");
        foreach(var c in f.GetProperty("boundaries").EnumerateArray())
        {
            Keys(c,"name","cell","offset","delta","probeCell","probeOffset","commitCell","commitOffset");
            string name=c.GetProperty("name").GetString()!;var cell=Ints(c.GetProperty("cell"));var off=Ints(c.GetProperty("offset"));
            int speed=name is "negative_x" or "next_positive_after_equality"?1:31;
            var initial=Initial(speed,name=="negative_x"?32:name=="positive_equality_y"?64:name=="diagonal_normalizes_x_then_y"?180:400,
                name=="positive_equality_y"?400:name=="diagonal_normalizes_x_then_y"?180:64);
            initial=initial with{Location=K(initial.Location.Value with{CellX=cell[0],CellY=cell[1],OffsetX=off[0],OffsetY=off[1],BaseX=cell[0]*32,BaseY=cell[1]*32})};
            var p=Plan(initial);Eq(StepPlanStatus.Moved,p.Status,"Boundary movement "+name);var dest=Ints(c.GetProperty("commitCell"));var fixedDest=Ints(c.GetProperty("commitOffset"));Position(p,dest[0],dest[1],fixedDest[0],fixedDest[1]);
            var probe=p.Trace.Single(e=>e.Stage=="DirectClearProbe").Probe!.Value.Target!.Value;var pc=Ints(c.GetProperty("probeCell"));var pf=Ints(c.GetProperty("probeOffset"));
            Eq(new ProbeTarget(0,pc[0],pc[1],pf[0],pf[1]),probe,"Actual kernel probe coordinates "+name);
            var trigger=p.Trace.Single(e=>e.Stage=="TriggerQueryZero").Root.Location.Value;Eq(dest[0],trigger.CellX,"Trigger commit x");Eq(dest[1],trigger.CellY,"Trigger commit y");
            var stages=Stages(p);True(Array.IndexOf(stages,"DirectClearProbe")<Array.IndexOf(stages,"OccupancyRemoveOld"),"Probe before removal");True(Array.IndexOf(stages,"OccupancyRemoveOld")<Array.IndexOf(stages,"NormalizeX"),"Remove before normalization");True(Array.IndexOf(stages,"NormalizeX")<Array.IndexOf(stages,"NormalizeY"),"Normalize X thenY");True(Array.IndexOf(stages,"OccupancyAddNew")<Array.IndexOf(stages,"TriggerQueryZero"),"Add before trigger");
        }
        // Equality reads next cell for probe, old cell for trigger. Unknown next-cell trigger is irrelevant.
        var eq=Initial(31);eq=eq with{Location=K(eq.Location.Value with{OffsetX=1024})};var w=new WorldInput();w.Trigger[3*32+2]=null;
        Eq(StepPlanStatus.Moved,Plan(eq,w.Freeze()).Status,"Only COMMIT trigger cell is required at equality");
        w=new WorldInput();w.Static[3*32+2]=null;Unsupported(Plan(eq,w.Freeze()),StepUnsupportedKind.MissingKnownValue);
        // All unchanged offsets must remain intact in copies; saturation uses existing module's source order.
        w=new WorldInput();w.P1170[34]=255;var saturated=Plan(Initial(),w.Freeze());
        OccupancyTrace(saturated.Trace.Single(e=>e.Stage=="OccupancyRemoveOld").Occupancy!,0x1192,255,254);
        OccupancyTrace(saturated.Trace.Single(e=>e.Stage=="OccupancyAddNew").Occupancy!,0x1192,254,255);
    }
    static void UnknownCases()
    {
        foreach(var edit in new Func<WalkStepEvidence,WalkStepEvidence>[] {
            e=>e with{RootPoolIndex0C=default},e=>e with{PoolCount=default},e=>e with{PoolSlotRootIdentity=default},
            e=>e with{ContextOwnerRootIdentity=default},e=>e with{OwnsCurrentOccupancy=default},e=>e with{TriggerCache110C=default}})
            Unsupported(Plan(Initial(),evidenceEdit:edit),StepUnsupportedKind.MissingKnownValue);
        foreach(var edit in new Func<WalkStepEvidence,WalkStepEvidence>[] {
            e=>e with{RootPoolIndex0C=K(0)},e=>e with{RootPoolIndex0C=K(8)},e=>e with{PoolSlotRootIdentity=K("other-root")},e=>e with{ContextOwnerRootIdentity=K("other-root")}})
            Unsupported(Plan(Initial(),evidenceEdit:edit),StepUnsupportedKind.Profile);
        foreach(var edit in new Func<WalkStepEvidence,WalkStepEvidence>[] {
            e=>e with{WorldRevision=11},e=>e with{WorldIdentity="other-world"},e=>e with{RootRevision=-1},e=>e with{Basis=""}})
            Unsupported(Plan(Initial(),evidenceEdit:edit),StepUnsupportedKind.Boundary);
        Unsupported(Plan(Initial(),evidenceEdit:e=>e with{OwnsCurrentOccupancy=K(false)}),StepUnsupportedKind.Occupancy);
        Unsupported(Plan(Attr(Initial(),0xb9,1)),StepUnsupportedKind.Profile);
        Unsupported(Plan(Attr(Initial(),0xb9,null)),StepUnsupportedKind.MissingKnownValue);
        Unsupported(Plan(Initial() with{Kind15C=K(4)}),StepUnsupportedKind.Profile);
        Unsupported(Plan(Initial() with{Kind15C=default}),StepUnsupportedKind.Boundary);
        Unsupported(Plan(Initial() with{Context=default}),StepUnsupportedKind.MissingKnownValue);
        var w=new WorldInput();w.Trigger[2*32+2]=null;Unsupported(Plan(Initial(),w.Freeze()),StepUnsupportedKind.MissingKnownValue);
        w=new WorldInput();w.Trigger[2*32+2]=123;Unsupported(Plan(Initial(),w.Freeze()),StepUnsupportedKind.TriggerScript);
        w=new WorldInput();w.P1170[34]=null;Unsupported(Plan(Initial(),w.Freeze()),StepUnsupportedKind.MissingKnownValue);
        w=new WorldInput();w.P1570[34]=null;Unsupported(Plan(Initial(),w.Freeze()),StepUnsupportedKind.MissingKnownValue);
        w=new WorldInput();w.P1570[34]=1;var blocked5=Plan(Initial(),w.Freeze());Unsupported(blocked5,StepUnsupportedKind.ObstacleBranch);Eq(5,blocked5.Unsupported!.SourceCode,"Known dynamic code5 is unsupported obstacle, not stop0");
        var east=Initial(31) with{Location=K(Initial().Location.Value with{OffsetX=1024})};w=new WorldInput();w.P1170[35]=1;var blocked4=Plan(east,w.Freeze());Unsupported(blocked4,StepUnsupportedKind.ObstacleBranch);Eq(4,blocked4.Unsupported!.SourceCode,"Different occupied probe cell code4 not self exemption");
        // Unknown second-substep probe invalidates the NEW shadow plan, never claims source rollback.
        w=new WorldInput();w.Static[3*32+2]=null;Unsupported(Plan(Initial(32),w.Freeze()),StepUnsupportedKind.MissingKnownValue);
        var edge=Initial(31,511,64) with{Location=K(new SourceLocation(0,0,15,2,1024,0,7,480,64))};Unsupported(Plan(edge,new WorldInput(15,2).Freeze()),StepUnsupportedKind.CrossRegion);
        edge=edge with{Location=K(edge.Location.Value with{OffsetX=15360})};Unsupported(Plan(edge,new WorldInput(15,2).Freeze()),StepUnsupportedKind.CrossRegion);
        Unsupported(Plan(Initial(31,512,64)),StepUnsupportedKind.CrossRegion);
        var wrongBase=Initial() with{Location=K(Initial().Location.Value with{BaseX=65})};Unsupported(Plan(wrongBase),StepUnsupportedKind.Profile);
        Unsupported(Plan(Initial(),new WorldInput().Freeze(1,0)),StepUnsupportedKind.Profile);
        // These fail in the actual dispatcher before ActionStep. A planner must not fabricate authorization.
        foreach(var i in new[]{Attr(Initial(),0x182,1),Attr(Initial(),0x177,1),Initial() with{Flags1448=K(0x100)},Initial() with{Callback148=K(0x123UL)}})
            Unsupported(Plan(i),StepUnsupportedKind.Boundary);
    }
    static void DispatcherIntegration()
    {
        // A discarded command2 still changes authoritative C; S must never supply movement target/speed.
        var head=new Recovered_RawNpcCommand(2,80,64,32<<16,19,20);var stop=new Recovered_RawNpcCommand(1,0,0,0,0,0);
        var b=Boundary(Initial(1),head,stop,stop);Eq(DispatchStatus.ConsumedWithoutEstablish,b.Visit.DispatchStatus,"Actual backlog filter");Eq(1,b.Visit.Consumed,"Exactly one actual pop");Eq(2,b.State.Queue.Count,"Remaining FIFO retained");Eq(head,b.Snapshot.C.Value,"Current is discarded head");Eq(Initial().S,b.Snapshot.S,"Successful cache stays old");
        var p=FiniteWalkStep.PlanAt5bbd96(b.Snapshot,new WorldInput().Freeze(),b.Evidence);plans++;
        Eq(32,p.SelectedSpeed,"Planner reads current operand3");Eq(StepPlanStatus.StoppedNearTarget,p.Status,"Actual current target80 causes second near");Position(p,2,2,31744,0);Eq(2,b.State.Queue.Count,"No planner queue replay");
        Seq(new[]{"Readiness","CurrentCopy","Pop","DequeuedCopy","DispatchEntry","RemainingCountDiscard","RestoreNewCurrent","ActionInvocation","ClearMode2000000","StepBoundary","Unsupported"},b.Visit.Trace.Select(e=>e.Stage),"Literal dispatcher source-order checkpoint");
        // Command2 near establishment records success+notification BEFORE same-frame source near stop.
        var idle=Initial() with{Action140=K(0),Callback148=K(WalkDispatcher.IdleCallback)};var nearHead=new Recovered_RawNpcCommand(2,79,64,0,0,0);
        b=Boundary(idle,nearHead);Eq(DispatchStatus.EstablishedWithNotificationDisposition,b.Visit.DispatchStatus,"Near command established");Eq(nearHead,b.Snapshot.S.Value,"Command success preserved");
        var stages=b.Visit.Trace.Select(e=>e.Stage).ToList();True(stages.IndexOf("CommandNotificationRequested")<stages.IndexOf("ActionInvocation"),"Notification before one selected callback");Eq(1,stages.Count(x=>x=="ActionInvocation"),"One actual action invocation");
        p=FiniteWalkStep.PlanAt5bbd96(b.Snapshot,new WorldInput().Freeze(),b.Evidence);plans++;Eq(StepPlanStatus.StoppedNearTarget,p.Status,"Established near stops in finite step");Eq(0,p.FinalRoot.Idle18C4.Value,"No same-frame second idle callback");Eq(nearHead,p.FinalRoot.S.Value,"Stop does not undo command success");
        Throws(()=>AcceptedCoreFrame.From(new CoreBreatheResult(false,0),0),"Rejected frame cannot create accepted boundary");
        // A visit snapshot from a different state is not an accepted checkpoint for this one.
        var other=Boundary(Initial(30));Unsupported(FiniteWalkStep.PlanAt5bbd96(b.Snapshot,new WorldInput().Freeze(),other.Evidence),StepUnsupportedKind.Boundary);
    }
    static void WholeRootPreservation()
    {
        // Record equality checks every root field, command cache, attribute dictionary, player
        // relation and derived queue snapshot, permitting only literal recovered writes.
        var zero=Plan(Initial(0));var ez=zero.ExpectedRoot with{Flags1448=K(0x1000000)};
        Eq((WalkInitialState)ez,zero.FinalRoot,"Whole root: speed0 only final flag writes after prefix");
        var move=Plan(Initial(31));var em=move.ExpectedRoot with{Flags1448=K(0x1000000),
            Context=K(new MovementContext(11,0,33,44)),Location=K(new SourceLocation(0,0,2,2,31744,0,48,64,64))};
        Eq((WalkInitialState)em,move.FinalRoot,"Whole root: clear source success preserves every other field");
        var near=Plan(Initial(31,79,64));var en=near.ExpectedRoot with{Context=K(new MovementContext(0,0,33,0)),
            Action140=K(0),Callback148=K(WalkDispatcher.IdleCallback),Callback150=K(0L),Counter18B0=K(0),Idle18C4=K(0),DispatchFlag158=K((byte)1)};
        Eq((WalkInitialState)en,near.FinalRoot,"Whole root: near exact stop/context writes");
        var partial=Plan(Initial(32,80,64));var ep=partial.ExpectedRoot with{Context=K(new MovementContext(0,0,33,0)),
            Action140=K(0),Callback148=K(WalkDispatcher.IdleCallback),Callback150=K(0L),Counter18B0=K(0),Idle18C4=K(0),DispatchFlag158=K((byte)1),
            Location=K(new SourceLocation(0,0,2,2,31744,0,48,64,64))};
        Eq((WalkInitialState)ep,partial.FinalRoot,"Whole root: partial retained displacement and source stop only");
        var input=move.ExpectedRoot;
        Eq((WalkInitialState)input,move.Trace.Single(e=>e.Stage=="StepPlanEntry").Root,"Trace entry exact input");
        var cleared=input with{Context=K(new MovementContext(11,0,33,44))};
        Eq((WalkInitialState)cleared,move.Trace.Single(e=>e.Stage=="DirectClearProbe").Root,"Probe trace root exact context-only write");
        var directed=cleared with{Location=K(new SourceLocation(0,0,2,2,0,0,48,64,64))};
        Eq((WalkInitialState)directed,move.Trace.Single(e=>e.Stage=="DirectionStore").Root,"Direction trace exact low-byte write");
        var moved=directed with{Location=K(new SourceLocation(0,0,2,2,31744,0,48,64,64))};
        foreach(string stage in new[]{"OffsetXWrite","OffsetYWrite","OccupancyRemoveOld","NormalizeX","NormalizeY","OccupancyAddNew","SourceStepReturn1","TriggerQueryZero","TriggerCacheWriteZero"})
            Eq((WalkInitialState)moved,move.Trace.Single(e=>e.Stage==stage).Root,"Exact intermediate root "+stage);
        var flag1=moved with{Flags1448=K(0x1000400)};
        Eq((WalkInitialState)flag1,move.Trace.Single(e=>e.Stage=="SetMovementFlag1000000").Root,"Flag set precedes400clear");
    }
    static void Copies()
    {
        var input=new WorldInput();var world=input.Freeze();input.P1170[34]=99;Eq((byte?)1,world.CopyOverlay(0x1170)[34],"World input defensive copy");var a=world.CopyOverlay(0x1170);a[34]=88;Eq((byte?)1,world.CopyOverlay(0x1170)[34],"World output defensive copy");
        foreach(int n in new[]{0,511,513})Throws(()=>new WalkWorldSnapshot("w",0,0,0,1,0,0,new uint?[n],new int?[512],new byte?[512],new byte?[512],new byte?[512],"synthetic"),"Wrong plane length");
    }
}

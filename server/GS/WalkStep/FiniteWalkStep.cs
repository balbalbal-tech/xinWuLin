using Jianxia2.Server.GS.WalkDispatch;
using Jianxia2.Server.GS.MovementProbe;
using Jianxia2.Server.GS.MovementOccupancy;

namespace Jianxia2.Server.GS.WalkStep;

/// <summary>Finite semantics after the dispatcher's action1 prefix, at source 5bbd96.
/// Produces an immutable proposed plan; DOES NOT apply it, dequeue, tick, or invoke callbacks.
/// NEW safety policy: Unsupported discards the entire shadow step plan, retaining the
/// already-committed dispatcher prefix. A real source return0 retains earlier substeps.</summary>
public static class FiniteWalkStep
{
    public static StepPlan PlanAt5bbd96(WalkSnapshot snapshot, WalkWorldSnapshot world, WalkStepEvidence evidence)
    {
        ArgumentNullException.ThrowIfNull(snapshot); ArgumentNullException.ThrowIfNull(world);
        ArgumentNullException.ThrowIfNull(evidence); ArgumentNullException.ThrowIfNull(evidence.DispatchVisit);
        var expectedRoot=WalkRootComparison.CopySnapshot(snapshot);
        WalkInitialState root=expectedRoot;
        var effects=new List<WalkStepEffect>();
        New_OwnedOccupancyState? occupancy=null;
        var trace=new List<StepTraceEvent>();
        Known<int> cache=evidence.TriggerCache110C;
        int successful=0, selectedSpeed=0, substep=0;
        void Mark(string stage, uint pc, int? sourceReturn=null, ProbeResult? probe=null,
            Recovered_OccupancyResult? occupancy=null, int? triggerBefore=null, int? triggerAfter=null)
            => trace.Add(new(stage,pc,root,substep,sourceReturn,probe,occupancy,triggerBefore,triggerAfter));
        void RootWrite<T>(uint pc,RootField field,T before,T after) where T:struct
            =>effects.Add(new RootFieldEffect<T>(pc,field,before,after));
        void OccupancyWrites(uint pc,Recovered_OccupancyResult result)
        {
            foreach(var access in result.Accesses)
                if(access.Kind==Recovered_OccupancyAccessKind.Write)
                    effects.Add(new OccupancyByteEffect(pc,access.RegionByteOffset,access.Before!.Value,access.After!.Value));
        }
        StepPlan Finish(StepPlanStatus status) => new(status,snapshot,evidence,selectedSpeed,successful,root,cache,null,trace,
            world,occupancy is null?world:world.WithOccupancy(occupancy.CopyPlane(0x1170),occupancy.CopyPlane(0x1370),occupancy.CopyPlane(0x1570)),effects,expectedRoot);
        try
        {
            ValidateBoundary(snapshot,world,evidence);
            ValidateProfile(root,world,evidence);
            var current=Read(root.C,0x5bcd91,"current command C");
            selectedSpeed=(int)(unchecked((uint)current.OperandAt0x0c)>>16);
            if (selectedSpeed==0) selectedSpeed=Attribute(root,0x99,0x5bcde7);
            if (selectedSpeed<0) Fail(0x5bbd96,StepUnsupportedKind.Profile,"Negative speed outside this finite on-foot profile");
            int speed=selectedSpeed>32?31:selectedSpeed;
            occupancy=world.CreateShadow();
            var terrain=new OwnedSnapshotTerrain(world,occupancy);
            Mark("StepPlanEntry",0x5bbd96);
            // At most two source substeps: 32=>31+1, >32=>31. Zero has no call.
            int count=speed/31+(speed%31==0?0:1);
            for (substep=0;substep<count;substep++)
            {
                int step=substep<speed/31?31:speed%31;
                var location=Read(root.Location,0x5ffd94,"location");
                var context=Read(root.Context,0x5e9ea4,"movement context");
                long fx=(long)location.BaseX*1024+location.OffsetX;
                long fy=(long)location.BaseY*1024+location.OffsetY;
                RequireInt32(fx,0x5ffe12); RequireInt32(fy,0x5ffe2a);
                int ix=(int)(fx>>10), iy=(int)(fy>>10);
                long dx=(long)current.OperandAt0x04-ix,dy=(long)current.OperandAt0x08-iy;
                RequireDistance(dx,dy);
                Mark("PoolLookupIdentity",0x4bb42e);
                if (dx*dx+dy*dy<256)
                {
                    var nearContext=context with { Word10=0,Word14=0,Word1C=0 };
                    root=root with { Context=Known<MovementContext>.Of(nearContext) };
                    RootWrite(0x5e9f00,RootField.Context,context,nearContext);
                    Mark("NearContextReset",0x5e9f00);
                    // 6005ae writes the preserved low direction byte even on resolver0.
                    root=root with { Location=Known<SourceLocation>.Of(location) };
                    RootWrite(0x6005ae,RootField.Direction,location.Direction,location.Direction);
                    Mark("DirectionStore",0x6005ae);
                    Mark("SourceStepReturn0",0x5fff78,0);
                    root=Stop(root,MarkStop,effects);
                    return Finish(StepPlanStatus.StoppedNearTarget);
                }
                int direction;
                try { direction=SourceDirectionMath.Quantize(ix,iy,current.OperandAt0x04,current.OperandAt0x08); }
                catch (ArgumentOutOfRangeException) { Fail(0x516d81,StepUnsupportedKind.Arithmetic,"Direction quantizer domain exceeded"); throw; }
                int deltaX=SourceDirectionMath.XComponent(direction)*step;
                int deltaY=SourceDirectionMath.YComponent(direction)*step;
                RequireLocalProbe(location,deltaX,deltaY);
                var probe=Recovered_MovementProbe.Probe(new(location.Region,location.CellX,location.CellY,
                    location.OffsetX,location.OffsetY,deltaX,deltaY),terrain);
                if (probe.Status!=ProbeStatus.SourceReturn)
                    Fail((uint)probe.SourceSite,StepUnsupportedKind.MissingKnownValue,probe.Reason);
                if (probe.SourceCode!=0)
                    Fail(0x5e9fc5,StepUnsupportedKind.ObstacleBranch,"Nonzero barrier enters unsupported obstacle search",probe.SourceCode);
                var clearContext=context with { Word14=0 };
                root=root with { Context=Known<MovementContext>.Of(clearContext) };
                RootWrite(0x5e9f98,RootField.Context,context,clearContext);
                Mark("DirectClearProbe",0x5e9fa8,1,probe);
                sbyte beforeDirection=location.Direction;
                location=location with { Direction=(sbyte)direction };
                root=root with { Location=Known<SourceLocation>.Of(location) };
                RootWrite(0x6005ae,RootField.Direction,beforeDirection,location.Direction);
                Mark("DirectionStore",0x6005ae);
                var old=location;
                location=location with { OffsetX=location.OffsetX+deltaX };
                root=root with { Location=Known<SourceLocation>.Of(location) };
                RootWrite(0x5fff3d,RootField.OffsetX,old.OffsetX,location.OffsetX);
                Mark("OffsetXWrite",0x5fff3d);
                location=location with { OffsetY=location.OffsetY+deltaY };
                root=root with { Location=Known<SourceLocation>.Of(location) };
                RootWrite(0x5fff56,RootField.OffsetY,old.OffsetY,location.OffsetY);
                Mark("OffsetYWrite",0x5fff56);
                if ((Read(root.Flags138,0x5fff72,"flags138")&0x400)==0)
                {
                    var remove=Recovered_MovementOccupancy.RemoveAt6d048c(occupancy,old.CellX,old.CellY,0);
                    RequireOccupancy(remove,0x6d048c); OccupancyWrites(0x6d048c,remove);
                    Mark("OccupancyRemoveOld",0x6d048c,occupancy:remove);
                }
                if (location.OffsetX<0 || location.OffsetX>32768)
                {
                    bool negative=location.OffsetX<0;
                    var previous=location;
                    location=location with { CellX=location.CellX+(negative?-1:1) };
                    RootWrite(negative?0x600011u:0x600055u,RootField.CellX,previous.CellX,location.CellX);
                    location=location with { OffsetX=location.OffsetX+(negative?32768:-32768) };
                    RootWrite(negative?0x60002bu:0x60006fu,RootField.OffsetX,previous.OffsetX,location.OffsetX);
                }
                int previousBaseX=location.BaseX;
                location=location with { BaseX=checked(world.OriginX+location.CellX*32) };
                effects.Add(new LocationProjectionEffect(0x5ffff2,LocationProjectionAxis.X,location.CellX,previousBaseX,location.BaseX));
                root=root with { Location=Known<SourceLocation>.Of(location) };
                Mark("NormalizeX",0x5ffff2);
                if (location.OffsetY<0 || location.OffsetY>32768)
                {
                    bool negative=location.OffsetY<0;
                    var previous=location;
                    location=location with { CellY=location.CellY+(negative?-1:1) };
                    RootWrite(negative?0x600094u:0x6000d8u,RootField.CellY,previous.CellY,location.CellY);
                    location=location with { OffsetY=location.OffsetY+(negative?32768:-32768) };
                    RootWrite(negative?0x6000aeu:0x6000f2u,RootField.OffsetY,previous.OffsetY,location.OffsetY);
                }
                int previousBaseY=location.BaseY;
                location=location with { BaseY=checked(world.OriginY+location.CellY*32) };
                effects.Add(new LocationProjectionEffect(0x600075,LocationProjectionAxis.Y,location.CellY,previousBaseY,location.BaseY));
                root=root with { Location=Known<SourceLocation>.Of(location) };
                Mark("NormalizeY",0x600075);
                if (location.CellX is <0 or >15 || location.CellY is <0 or >31)
                    Fail(0x6000f8,StepUnsupportedKind.CrossRegion,"Commit would enter unsupported region-transition tail");
                RequireInt32((long)location.BaseX*1024+location.OffsetX,0x6001cb);
                RequireInt32((long)location.BaseY*1024+location.OffsetY,0x6001cb);
                if ((Read(root.Flags138,0x6002b9,"flags138")&0x400)==0)
                {
                    var add=Recovered_MovementOccupancy.AddAt6cfab6(occupancy,location.CellX,location.CellY,0,0);
                    RequireOccupancy(add,0x6cfab6); OccupancyWrites(0x6cfab6,add);
                    Mark("OccupancyAddNew",0x6cfab6,occupancy:add);
                }
                Mark("SourceStepReturn1",0x600589,1); successful++;
                // A[b9]<=0 was required; no substitution for the unknown positive callee.
                int? trigger=world.Trigger(location.CellX,location.CellY);
                if (!trigger.HasValue) Fail(0x6cf6ca,StepUnsupportedKind.MissingKnownValue,"Commit-cell trigger DWORD is unknown");
                if (trigger.Value!=0) Fail(0x5f08da,StepUnsupportedKind.TriggerScript,"Nonzero trigger outside verified-zero finite profile",trigger.Value);
                int before=Read(cache,0x5f0998,"trigger cache110c");
                Mark("TriggerQueryZero",0x6cf6ca,triggerBefore:before,triggerAfter:0);
                if (before!=0)
                {
                    cache=Known<int>.Of(0); effects.Add(new TriggerCacheEffect(0x5f09aa,before,0));
                    Mark("TriggerCacheWriteZero",0x5f09aa,triggerBefore:before,triggerAfter:0);
                }
            }
            int flags=Read(root.Flags1448,0x5a9398,"flags1448");
            root=root with { Flags1448=Known<int>.Of(flags|0x1000000) };
            RootWrite(0x5a9398,RootField.Flags1448,flags,flags|0x1000000);
            Mark("SetMovementFlag1000000",0x5a9398);
            root=root with { Flags1448=Known<int>.Of((flags|0x1000000)&~0x400) };
            RootWrite(0x5a9398,RootField.Flags1448,flags|0x1000000,(flags|0x1000000)&~0x400);
            Mark("ClearMovementFlag400",0x5a9398);
            return Finish(speed==0?StepPlanStatus.NoSubstepsSpeedZero:StepPlanStatus.Moved);
        }
        catch (UnsupportedException error)
        {
            // Only the pre-existing dispatch prefix remains authoritative. No partial planned
            // writes are returned as applicable, even if a later substep discovered unknown data.
            return new(StepPlanStatus.Unsupported,snapshot,evidence,selectedSpeed,0,expectedRoot,
                evidence.TriggerCache110C,error.Boundary,[],world,world,[],expectedRoot);
        }
        catch (OverflowException)
        {
            return new(StepPlanStatus.Unsupported,snapshot,evidence,selectedSpeed,0,expectedRoot,
                evidence.TriggerCache110C,new(0,StepUnsupportedKind.Arithmetic,"NEW finite checked arithmetic domain exceeded"),[],world,world,[],expectedRoot);
        }
        void MarkStop(string stage, uint pc, WalkInitialState value) { root=value; Mark(stage,pc); }
    }

    private static void ValidateBoundary(WalkSnapshot snapshot,WalkWorldSnapshot world,WalkStepEvidence evidence)
    {
        var visit=evidence.DispatchVisit;
        if (string.IsNullOrWhiteSpace(evidence.RootIdentity) || string.IsNullOrWhiteSpace(evidence.Basis) ||
            evidence.RootRevision<0 || evidence.WorldRevision<0 || evidence.WorldIdentity!=world.Identity || evidence.WorldRevision!=world.Revision)
            Fail(0x5bbd96,StepUnsupportedKind.Boundary,"Missing matching identity/revision evidence");
        if (visit.ActionStatus!=ActionStatus.Unsupported || visit.Boundary is not { Kind: UnsupportedKind.ActionStep, PC: 0x5bbd96 } || visit.Trace.Count==0 || visit.Trace[^1].Snapshot!=snapshot)
            Fail(0x5bbd96,StepUnsupportedKind.Boundary,"Requires this exact snapshot at the dispatcher's ActionStep boundary");
    }
    private static void ValidateProfile(WalkInitialState root,WalkWorldSnapshot world,WalkStepEvidence evidence)
    {
        _=Read(root.SourceId,0x5aaa6a,"source id");
        if (Read(root.Action140,0x5aaa6f,"action140")!=1 || Read(root.Callback148,0x5aaa73,"callback148")!=WalkDispatcher.WalkCallback ||
            Read(root.Callback150,0x5aaaca,"callback150")!=0)
            Fail(0x5bcb1e,StepUnsupportedKind.Profile,"Requires selected source action1 callback pair");
        if ((Attribute(root,0xa8,0x5bcb3d)&2)!=0 || Attribute(root,0x177,0x5bcbbe)!=0 || Attribute(root,0x182,0x5a942a)!=0 ||
            Attribute(root,0xb9,0x5bbe8f)>0 || (Attribute(root,0xc2,0x5ab115)&1)!=0)
            Fail(0x5bcb1e,StepUnsupportedKind.Profile,"Unsupported A[a8]/A177/A182/A[b9]/A[c2] profile");
        int flags=Read(root.Flags1448,0x4d48e2,"flags1448");
        if ((flags&(0x100|0x2000000))!=0) Fail(0x5bbd96,StepUnsupportedKind.Profile,"Requires completed on-foot action prefix with cleared mode2000000");
        int rootFlags=Read(root.Flags138,0x4b9eee,"flags138");
        if ((rootFlags&0x200)==0) Fail(0x4b9eee,StepUnsupportedKind.Profile,"Trigger profile requires player-root flag200");
        int kind=Read(root.Kind15C,0x5aeba2,"kind15c");
        if (kind is 4 or 7) Fail(0x5aeba2,StepUnsupportedKind.Profile,"Kind4 occupancy/type7 readiness are outside this profile");
        if ((rootFlags&0x400)==0 && !Read(evidence.OwnsCurrentOccupancy,0x5fff72,"actual occupancy ownership"))
            Fail(0x5fff72,StepUnsupportedKind.Occupancy,"Normal movement requires actual occupancy ownership evidence");
        int owner=Read(root.OwnerIndex,0x5b62a3,"owner13c");
        var player=Read(root.Player,0x5b62a3,"player relation");
        if (owner<=0 || player.OwnerIndex!=owner || player.Companion5B2C!=0xff)
            Fail(0x5b62a3,StepUnsupportedKind.Profile,"Requires known matching no-companion player relation");
        int poolIndex=Read(evidence.RootPoolIndex0C,0x4bb42e,"root pool index0c"), poolCount=Read(evidence.PoolCount,0x4bb42e,"pool count");
        if (poolIndex<=0 || poolIndex>=poolCount || Read(evidence.PoolSlotRootIdentity,0x4bb42e,"pool slot identity")!=evidence.RootIdentity ||
            Read(evidence.ContextOwnerRootIdentity,0x5ea652,"context118 owner identity")!=evidence.RootIdentity)
            Fail(0x4bb42e,StepUnsupportedKind.Profile,"Pool/context must resolve this same positive-index root");
        _=Read(evidence.TriggerCache110C,0x5f0998,"trigger cache110c");
        var location=Read(root.Location,0x5ffd94,"location"); _=Read(root.Context,0x5e9ea4,"context");
        if (world.Map<0 || world.Region<0 || world.Region>=world.RegionCount || location.Map!=world.Map || location.Region!=world.Region ||
            location.CellX is <0 or >15 || location.CellY is <0 or >31 || location.OffsetX is <0 or >32768 || location.OffsetY is <0 or >32768)
            Fail(0x5ffd94,StepUnsupportedKind.Profile,"Known valid same-world/region/cell/offset domain required");
        if ((long)world.OriginX+location.CellX*32!=location.BaseX || (long)world.OriginY+location.CellY*32!=location.BaseY)
            Fail(0x6d99d0,StepUnsupportedKind.Profile,"Cached base coordinate does not match authoritative region origin/cell");
        // Bound the entire selected rectangle so every representable local commit is safe.
        RequireInt32((long)world.OriginX*1024,0x6d99d0); RequireInt32(((long)world.OriginX+512)*1024,0x6d99d0);
        RequireInt32((long)world.OriginY*1024,0x6d99d0); RequireInt32(((long)world.OriginY+1024)*1024,0x6d99d0);
        var c=Read(root.C,0x5bcd91,"current command");
        if (c.OperandAt0x04<world.OriginX || (long)c.OperandAt0x04>= (long)world.OriginX+512 ||
            c.OperandAt0x08<world.OriginY || (long)c.OperandAt0x08>= (long)world.OriginY+1024)
            Fail(0x5e9ea4,StepUnsupportedKind.CrossRegion,"Target must lie in the half-open native-unit same-region rectangle");
    }
    private static WalkInitialState Stop(WalkInitialState root,Action<string,uint,WalkInitialState> mark,List<WalkStepEffect> effects)
    {
        var counters=new StopCounterValues(root.Counter18B0,root.Idle18C4);
        root=root with { Counter18B0=Known<int>.Of(0),Idle18C4=Known<int>.Of(0) };
        effects.Add(new RootFieldEffect<StopCounterValues>(0x5b63aa,RootField.StopCounters,counters,new(root.Counter18B0,root.Idle18C4)));
        mark("StopCounters",0x5b63aa,root);
        var pair=new ActionPairValues(root.Action140,root.Callback148,root.Callback150);
        root=root with { Action140=Known<int>.Of(0),Callback148=Known<ulong>.Of(WalkDispatcher.IdleCallback),Callback150=Known<long>.Of(0) };
        effects.Add(new RootFieldEffect<ActionPairValues>(0x5ab0ce,RootField.ActionPair,pair,new(root.Action140,root.Callback148,root.Callback150)));
        mark("InstallIdleActionPair",0x5ab0ce,root);
        // A[c2]&1==0 and actual no-companion relation were checked before planning.
        var dispatchFlag=root.DispatchFlag158;
        root=root with { DispatchFlag158=Known<byte>.Of(1) };
        effects.Add(new RootFieldEffect<Known<byte>>(0x5ab19e,RootField.DispatchFlag158,dispatchFlag,root.DispatchFlag158));
        mark("IdleActionInstalled",0x5ab19e,root);
        return root;
    }
    private static void RequireLocalProbe(SourceLocation location,int dx,int dy)
    {
        int x=location.CellX,y=location.CellY,fx=location.OffsetX+dx,fy=location.OffsetY+dy;
        if (fx<0) --x; else if (fx>=32768) ++x;
        if (fy<0) --y; else if (fy>=32768) ++y;
        if (x is <0 or >15 || y is <0 or >31)
            Fail(0x6da294,StepUnsupportedKind.CrossRegion,"Probe would access a region-transition arm, unsupported before any applicable effects");
    }
    private static void RequireDistance(long dx,long dy)
    {
        if (dx is <=-4096 or >=4096 || dy is <=-4096 or >=4096 || dx*dx+dy*dy >= 1L<<24 || dy*1024<int.MinValue || dy*1024>int.MaxValue)
            Fail(0x506118,StepUnsupportedKind.Arithmetic,"Finite nonnegative squared-distance/binary32/int32 domain exceeded");
    }
    private static void RequireInt32(long value,uint pc)
    { if (value<int.MinValue || value>int.MaxValue) Fail(pc,StepUnsupportedKind.Arithmetic,"Fixed-point int32 domain exceeded"); }
    private static void RequireOccupancy(Recovered_OccupancyResult result,uint pc)
    { if (result.Status!=Recovered_OccupancyStatus.SourceReturned) Fail(pc,StepUnsupportedKind.Occupancy,$"Unknown/unsupported occupancy at {result.UnknownRegionByteOffset:x}"); }
    private static T Read<T>(Known<T> value,uint pc,string field)
    { if (!value.IsKnown) Fail(pc,StepUnsupportedKind.MissingKnownValue,"Unknown "+field); return value.Value; }
    private static int Attribute(WalkInitialState root,int index,uint pc)
    { if (!root.Attributes.TryGetValue(index,out int value)) Fail(pc,StepUnsupportedKind.MissingKnownValue,$"Unknown A[{index:x}]"); return value; }
    [System.Diagnostics.CodeAnalysis.DoesNotReturn]
    private static void Fail(uint pc,StepUnsupportedKind kind,string reason,int? sourceCode=null) => throw new UnsupportedException(new(pc,kind,reason,sourceCode));
    private sealed class UnsupportedException(StepUnsupported boundary):Exception(boundary.Reason)
    { public StepUnsupported Boundary { get; }=boundary; }
}

using System.Collections.ObjectModel;
using Jianxia2.Server.GS.WalkDispatch;

namespace Jianxia2.Server.GS.WalkStep;

/// <summary>Closed, immutable proposed source writes. Only this assembly constructs effects.
/// Values never contain callbacks, arbitrary root offsets, or caller-owned collections.</summary>
public abstract class WalkStepEffect
{
    private protected WalkStepEffect(uint pc) => PC=pc;
    public uint PC { get; }
}
public enum RootField { Context, Direction, OffsetX, OffsetY, CellX, CellY, StopCounters, ActionPair, DispatchFlag158, Flags1448 }
public abstract class RootFieldEffect : WalkStepEffect
{
    private protected RootFieldEffect(uint pc,RootField field):base(pc) => Field=field;
    public RootField Field { get; }
}
public sealed class RootFieldEffect<T> : RootFieldEffect where T:struct
{
    internal RootFieldEffect(uint pc,RootField field,T before,T after):base(pc,field) { Before=before; After=after; }
    public T Before { get; }
    public T After { get; }
}
public readonly record struct StopCounterValues(Known<int> Counter18B0,Known<int> Idle18C4);
public readonly record struct ActionPairValues(Known<int> Action140,Known<ulong> Callback148,Known<long> Callback150);
public sealed class OccupancyByteEffect : WalkStepEffect
{
    internal OccupancyByteEffect(uint pc,int regionByteOffset,byte before,byte after):base(pc)
    { RegionByteOffset=regionByteOffset; Before=before; After=after; }
    public int RegionByteOffset { get; }
    public byte Before { get; }
    public byte After { get; }
}
public sealed class TriggerCacheEffect : WalkStepEffect
{
    internal TriggerCacheEffect(uint pc,int before,int after):base(pc) { Before=before; After=after; }
    public int Before { get; }
    public int After { get; }
}
public enum LocationProjectionAxis { X, Y }
/// <summary>NEW derived-coordinate bookkeeping after native normalization, never a native write.</summary>
public sealed class LocationProjectionEffect : WalkStepEffect
{
    internal LocationProjectionEffect(uint pc,LocationProjectionAxis axis,int cell,int beforeBase,int afterBase):base(pc)
    { Axis=axis; Cell=cell; BeforeBase=beforeBase; AfterBase=afterBase; }
    public LocationProjectionAxis Axis { get; }
    public int Cell { get; }
    public int BeforeBase { get; }
    public int AfterBase { get; }
}

internal static class WalkRootComparison
{
    internal static bool Equal(WalkInitialState a,WalkInitialState b) =>
        a.SourceId==b.SourceId && a.OwnerIndex==b.OwnerIndex && a.Flags138==b.Flags138 && a.Kind15C==b.Kind15C &&
        a.Action140==b.Action140 && a.Callback148==b.Callback148 && a.Callback150==b.Callback150 &&
        a.DispatchFlag158==b.DispatchFlag158 && a.Flags1448==b.Flags1448 && a.Field14CC==b.Field14CC &&
        a.Counter18B0==b.Counter18B0 && a.Idle18C4==b.Idle18C4 && a.Counter18CC==b.Counter18CC &&
        a.FieldEFC==b.FieldEFC && a.C==b.C && a.D==b.D && a.S==b.S && a.Location==b.Location &&
        a.Context==b.Context && a.Player==b.Player && AttributesEqual(a.Attributes,b.Attributes);
    private static bool AttributesEqual(IReadOnlyDictionary<int,int> a,IReadOnlyDictionary<int,int> b)
    {
        if(a.Count!=b.Count) return false;
        foreach(var pair in a) if(!b.TryGetValue(pair.Key,out int value) || value!=pair.Value) return false;
        return true;
    }
    internal static IReadOnlyDictionary<int,int> CopyAttributes(IReadOnlyDictionary<int,int> attributes)
        =>new ReadOnlyDictionary<int,int>(new Dictionary<int,int>(attributes));
    internal static WalkSnapshot CopySnapshot(WalkSnapshot root)=>root with { Attributes=CopyAttributes(root.Attributes) };
    internal static WalkInitialState Copy(WalkInitialState state,IReadOnlyDictionary<int,int>? sharedImmutableAttributes=null)
        =>state with { Attributes=sharedImmutableAttributes is not null && AttributesEqual(state.Attributes,sharedImmutableAttributes)
            ?sharedImmutableAttributes:CopyAttributes(state.Attributes) };
}

/// <summary>Preallocated total commit operations; no executable callbacks or terrain readers.</summary>
internal sealed class ValidatedWalkCommit
{
    internal ValidatedWalkCommit(WalkStepEffect effect,WalkInitialState? rootAfter=null,
        OccupancyByteEffect? occupancy=null,Known<int>? triggerAfter=null)
    { Effect=effect; RootAfter=rootAfter; Occupancy=occupancy; TriggerAfter=triggerAfter; }
    internal WalkStepEffect Effect { get; }
    internal WalkInitialState? RootAfter { get; }
    internal OccupancyByteEffect? Occupancy { get; }
    internal Known<int>? TriggerAfter { get; }
}
internal sealed class ValidatedWalkEffects
{
    internal ValidatedWalkEffects(List<ValidatedWalkCommit> commits,WalkInitialState root,Known<int> cache,WalkWorldSnapshot world)
    {
        Commits=Array.AsReadOnly(commits.ToArray()); FinalRoot=root; FinalTriggerCache110C=cache; FinalWorld=world;
        HasWorldWrites=commits.Any(c=>c.Occupancy is not null);
    }
    internal IReadOnlyList<ValidatedWalkCommit> Commits { get; }
    internal WalkInitialState FinalRoot { get; }
    internal Known<int> FinalTriggerCache110C { get; }
    internal WalkWorldSnapshot FinalWorld { get; }
    internal bool HasWorldWrites { get; }
}

/// <summary>NEW dry validation of the prepared writes. Does not re-run gameplay, direction
/// selection, probes, trigger queries, dispatcher, or the occupancy kernel.</summary>
internal static class WalkEffectValidation
{
    internal static bool TryValidate(StepPlan plan,WalkInitialState current,Known<int> cache,
        WalkWorldSnapshot world,out ValidatedWalkEffects? validated,out string? reason)
    {
        validated=null; reason=null;
        try { validated=new Validator(plan,current,cache,world).Run(); return true; }
        catch(InvalidEffectsException e) { reason=e.Message; return false; }
        catch(OverflowException) { reason="Effect arithmetic exceeded the finite domain."; return false; }
    }
    private sealed class InvalidEffectsException(string message):Exception(message);
    private static void Require(bool value,string reason)
    { if(!value) throw new InvalidEffectsException(reason); }
    private sealed class Validator
    {
        private readonly StepPlan plan;
        private readonly WalkWorldSnapshot world;
        private readonly byte?[][] overlays;
        private readonly List<ValidatedWalkCommit> commits=[];
        private WalkInitialState root;
        private Known<int> cache;
        private int index;
        internal Validator(StepPlan plan,WalkInitialState current,Known<int> cache,WalkWorldSnapshot world)
        {
            this.plan=plan; this.world=world; root=current; this.cache=cache;
            overlays=[world.CopyOverlay(0x1170),world.CopyOverlay(0x1370),world.CopyOverlay(0x1570)];
        }
        internal ValidatedWalkEffects Run()
        {
            Require(plan.Status is StepPlanStatus.Moved or StepPlanStatus.StoppedNearTarget or StepPlanStatus.NoSubstepsSpeedZero,
                "Unsupported or unimplemented terminal status cannot commit.");
            Require(WalkRootComparison.Equal(root,plan.ExpectedRoot) && cache==plan.InitialTriggerCache110C,
                "Initial root or trigger cache differs from the prepared values.");
            Require(plan.ExpectedWorld.EqualAll(world),"Initial world differs from the prepared values.");
            Require(plan.SelectedSpeed>=0 && plan.SuccessfulSubsteps>=0,"Invalid speed or substep count.");
            Require(root.C.IsKnown,"Current command must be known for the prepared speed.");
            int sourceSpeed=(int)(unchecked((uint)root.C.Value.OperandAt0x0c)>>16);
            if(sourceSpeed==0)
            {
                Require(root.Attributes.TryGetValue(0x99,out sourceSpeed),"Fallback speed attribute is unknown.");
            }
            Require(plan.SelectedSpeed==sourceSpeed,"Selected speed differs from the captured command/attribute.");
            int speed=plan.SelectedSpeed>32?31:plan.SelectedSpeed;
            int count=speed/31+(speed%31==0?0:1);
            Require(plan.SuccessfulSubsteps<=count,"Successful substep count exceeds the selected finite count.");
            Require(root.Location.IsKnown && root.Context.IsKnown && root.Flags138.IsKnown && root.Flags1448.IsKnown && cache.IsKnown,
                "Applicable effects require known location/context/flags/cache.");
            for(int substep=0;substep<plan.SuccessfulSubsteps;substep++) Move(substep<speed/31?31:speed%31);
            if(plan.Status==StepPlanStatus.StoppedNearTarget)
            {
                Require(plan.SuccessfulSubsteps<count,"Near-stop must replace a remaining substep.");
                NearStop();
            }
            else
            {
                Require(plan.SuccessfulSubsteps==count && (plan.Status==StepPlanStatus.NoSubstepsSpeedZero)==(speed==0),
                    "All-success status does not match the selected count.");
                int flags=root.Flags1448.Value;
                Exact<int>(0x5a9398,RootField.Flags1448,flags,flags|0x1000000);
                Exact<int>(0x5a9398,RootField.Flags1448,flags|0x1000000,(flags|0x1000000)&~0x400);
            }
            Require(index==plan.Effects.Count,"Unexpected trailing or out-of-order effect.");
            Require(WalkRootComparison.Equal(root,plan.FinalRoot) && cache==plan.FinalTriggerCache110C,
                "Effects do not produce the complete expected final root/cache.");
            var finalWorld=world.WithOccupancy(overlays[0],overlays[1],overlays[2]);
            Require(finalWorld.EqualAll(plan.FinalWorld),"Effects do not produce the complete final occupancy/world.");
            return new(commits,root,cache,finalWorld);
        }
        private void Move(int step)
        {
            var context=root.Context.Value;
            Exact<MovementContext>(0x5e9f98,RootField.Context,context,context with { Word14=0 });
            var direction=NextRoot<sbyte>(0x6005ae,RootField.Direction);
            Require(direction.Before==root.Location.Value.Direction && direction.After is >=0 and <64,"Invalid source direction effect.");
            Apply(direction);
            var old=root.Location.Value;
            var x=NextRoot<int>(0x5fff3d,RootField.OffsetX);
            Require(x.Before==old.OffsetX && (long)x.After-x.Before==(long)SourceDirectionMath.XComponent(direction.After)*step,"Invalid X offset effect."); Apply(x);
            var y=NextRoot<int>(0x5fff56,RootField.OffsetY);
            Require(y.Before==old.OffsetY && (long)y.After-y.Before==(long)SourceDirectionMath.YComponent(direction.After)*step,"Invalid Y offset effect."); Apply(y);
            if((root.Flags138.Value&0x400)==0) Occupancy(0x6d048c,old.CellX,old.CellY,false);
            Normalize(LocationProjectionAxis.X);
            Normalize(LocationProjectionAxis.Y);
            var location=root.Location.Value;
            Require(location.CellX is >=0 and <=15 && location.CellY is >=0 and <=31,"Nonlocal final cell.");
            if((root.Flags138.Value&0x400)==0) Occupancy(0x6cfab6,location.CellX,location.CellY,true);
            // A query read has no write effect. A changed cache contributes exactly one write.
            if(cache.Value!=0)
            {
                var effect=Next<TriggerCacheEffect>();
                Require(effect.PC==0x5f09aa && effect.Before==cache.Value && effect.After==0,"Invalid trigger-cache write.");
                cache=Known<int>.Of(0); commits.Add(new(effect,triggerAfter:cache));
            }
        }
        private void NearStop()
        {
            var context=root.Context.Value;
            Exact<MovementContext>(0x5e9f00,RootField.Context,context,context with { Word10=0,Word14=0,Word1C=0 });
            sbyte direction=root.Location.Value.Direction;
            Exact<sbyte>(0x6005ae,RootField.Direction,direction,direction);
            Exact<StopCounterValues>(0x5b63aa,RootField.StopCounters,new(root.Counter18B0,root.Idle18C4),
                new(Known<int>.Of(0),Known<int>.Of(0)));
            Exact<ActionPairValues>(0x5ab0ce,RootField.ActionPair,new(root.Action140,root.Callback148,root.Callback150),
                new(Known<int>.Of(0),Known<ulong>.Of(WalkDispatcher.IdleCallback),Known<long>.Of(0)));
            Exact<Known<byte>>(0x5ab19e,RootField.DispatchFlag158,root.DispatchFlag158,Known<byte>.Of(1));
        }
        private void Normalize(LocationProjectionAxis axis)
        {
            var location=root.Location.Value;
            bool x=axis==LocationProjectionAxis.X;
            int offset=x?location.OffsetX:location.OffsetY,cell=x?location.CellX:location.CellY;
            if(offset<0 || offset>32768)
            {
                bool negative=offset<0;
                uint cellPC=x?(negative?0x600011u:0x600055u):(negative?0x600094u:0x6000d8u);
                uint offsetPC=x?(negative?0x60002bu:0x60006fu):(negative?0x6000aeu:0x6000f2u);
                Exact<int>(cellPC,x?RootField.CellX:RootField.CellY,cell,checked(cell+(negative?-1:1)));
                Exact<int>(offsetPC,x?RootField.OffsetX:RootField.OffsetY,offset,checked(offset+(negative?32768:-32768)));
            }
            location=root.Location.Value;
            var projection=Next<LocationProjectionEffect>();
            cell=x?location.CellX:location.CellY;
            int oldBase=x?location.BaseX:location.BaseY;
            int nextBase=checked((x?world.OriginX:world.OriginY)+cell*32);
            Require(projection.PC==(x?0x5ffff2u:0x600075u) && projection.Axis==axis && projection.Cell==cell &&
                projection.BeforeBase==oldBase && projection.AfterBase==nextBase,"Invalid location projection bookkeeping.");
            location=x?location with { BaseX=nextBase }:location with { BaseY=nextBase };
            root=root with { Location=Known<SourceLocation>.Of(location) }; commits.Add(new(projection,rootAfter:root));
        }
        private void Occupancy(uint pc,int cellX,int cellY,bool add)
        {
            Require(cellX is >=0 and <=15 && cellY is >=0 and <=31,"Nonlocal occupancy write.");
            int slot=cellY*16+cellX; byte? before=overlays[0][slot];
            Require(before.HasValue,"Unknown occupancy byte in supported plan.");
            if(before== (add?byte.MaxValue:byte.MinValue)) return;
            var effect=Next<OccupancyByteEffect>();
            byte prior=before ?? throw new InvalidEffectsException("Unknown occupancy byte.");
            byte after=checked((byte)(prior+(add?1:-1)));
            Require(effect.PC==pc && effect.RegionByteOffset==0x1170+slot && effect.Before==prior && effect.After==after,
                "Occupancy write address/value/order differs from the finite mode0 write.");
            overlays[0][slot]=after; commits.Add(new(effect,occupancy:effect));
        }
        private T Next<T>() where T:WalkStepEffect
        {
            Require(index<plan.Effects.Count,"Required effect is missing.");
            var effect=plan.Effects[index++];
            if(effect is not T typed) throw new InvalidEffectsException("Effect type or source order is invalid.");
            return typed;
        }
        private RootFieldEffect<T> NextRoot<T>(uint pc,RootField field) where T:struct
        {
            var effect=Next<RootFieldEffect<T>>();
            Require(effect.PC==pc && effect.Field==field,"Root field/address/source order is invalid."); return effect;
        }
        private void Exact<T>(uint pc,RootField field,T before,T after) where T:struct
        {
            var effect=NextRoot<T>(pc,field);
            Require(EqualityComparer<T>.Default.Equals(effect.Before,before) && EqualityComparer<T>.Default.Equals(effect.After,after),
                "Root write before/after differs from the expected source write."); Apply(effect);
        }
        private void Apply(RootFieldEffect effect)
        {
            // Closed field/type switch. No whole-root assignment is accepted from a plan.
            switch(effect)
            {
                case RootFieldEffect<MovementContext> e when e.Field==RootField.Context:
                    Require(root.Context==Known<MovementContext>.Of(e.Before),"Context before mismatch.");
                    root=root with { Context=Known<MovementContext>.Of(e.After) }; break;
                case RootFieldEffect<sbyte> e when e.Field==RootField.Direction:
                    Require(root.Location.Value.Direction==e.Before,"Direction before mismatch.");
                    root=root with { Location=Known<SourceLocation>.Of(root.Location.Value with { Direction=e.After }) }; break;
                case RootFieldEffect<int> e when e.Field==RootField.OffsetX:
                    Require(root.Location.Value.OffsetX==e.Before,"X offset before mismatch.");
                    root=root with { Location=Known<SourceLocation>.Of(root.Location.Value with { OffsetX=e.After }) }; break;
                case RootFieldEffect<int> e when e.Field==RootField.OffsetY:
                    Require(root.Location.Value.OffsetY==e.Before,"Y offset before mismatch.");
                    root=root with { Location=Known<SourceLocation>.Of(root.Location.Value with { OffsetY=e.After }) }; break;
                case RootFieldEffect<int> e when e.Field==RootField.CellX:
                    Require(root.Location.Value.CellX==e.Before,"X cell before mismatch.");
                    root=root with { Location=Known<SourceLocation>.Of(root.Location.Value with { CellX=e.After }) }; break;
                case RootFieldEffect<int> e when e.Field==RootField.CellY:
                    Require(root.Location.Value.CellY==e.Before,"Y cell before mismatch.");
                    root=root with { Location=Known<SourceLocation>.Of(root.Location.Value with { CellY=e.After }) }; break;
                case RootFieldEffect<StopCounterValues> e when e.Field==RootField.StopCounters:
                    Require(new StopCounterValues(root.Counter18B0,root.Idle18C4)==e.Before,"Stop counters before mismatch.");
                    root=root with { Counter18B0=e.After.Counter18B0,Idle18C4=e.After.Idle18C4 }; break;
                case RootFieldEffect<ActionPairValues> e when e.Field==RootField.ActionPair:
                    Require(new ActionPairValues(root.Action140,root.Callback148,root.Callback150)==e.Before,"Action pair before mismatch.");
                    root=root with { Action140=e.After.Action140,Callback148=e.After.Callback148,Callback150=e.After.Callback150 }; break;
                case RootFieldEffect<Known<byte>> e when e.Field==RootField.DispatchFlag158:
                    Require(root.DispatchFlag158==e.Before,"Dispatch flag before mismatch."); root=root with { DispatchFlag158=e.After }; break;
                case RootFieldEffect<int> e when e.Field==RootField.Flags1448:
                    Require(root.Flags1448==Known<int>.Of(e.Before),"Movement flags before mismatch."); root=root with { Flags1448=Known<int>.Of(e.After) }; break;
                default: throw new InvalidEffectsException("Root effect field/type is not in the closed allowlist.");
            }
            commits.Add(new(effect,rootAfter:root));
        }
    }
}

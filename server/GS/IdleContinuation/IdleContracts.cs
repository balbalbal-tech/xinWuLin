using System.Collections.ObjectModel;
using Jianxia2.Server.GS.WalkDispatch;

namespace Jianxia2.Server.GS.IdleContinuation;

public enum IdleAttributeSlot { Hp=2, Decay3=3, Decay4=4, Mp=15 }
public enum IdleWriteMode { Assign=0, SaturatingAdd=1 }
public abstract class IdleEffect
{
    private protected IdleEffect(uint pc) => PC=pc;
    public uint PC { get; }
}
public sealed class IdleAttributeWrite : IdleEffect
{
    internal IdleAttributeWrite(uint pc,IdleAttributeSlot slot,IdleWriteMode mode,int argument,int before,int after):base(pc)
    { Slot=slot; Mode=mode; Argument=argument; Before=before; After=after; }
    public IdleAttributeSlot Slot { get; }
    public IdleWriteMode Mode { get; }
    public int Argument { get; }
    public int Before { get; }
    public int After { get; }
}
public sealed class IdleCounterWrite : IdleEffect
{
    internal IdleCounterWrite(uint pc,int before,int after):base(pc) { Before=before; After=after; }
    public int Before { get; }
    public int After { get; }
}
/// <summary>NEW whole-callback preflight. Unsupported plans contain no committable effects.
/// A successful plan carries observations and proposals, never another current actor root.</summary>
public sealed class IdlePlan
{
    internal IdlePlan(WalkInitialState expected,List<IdleEffect> effects,UnsupportedBoundary? boundary,bool regenerated)
    {
        Expected=expected with { Attributes=new ReadOnlyDictionary<int,int>(new Dictionary<int,int>(expected.Attributes)) };
        Effects=Array.AsReadOnly(effects.ToArray()); Boundary=boundary; Regenerated=regenerated;
    }
    public WalkInitialState Expected { get; }
    public IReadOnlyList<IdleEffect> Effects { get; }
    public UnsupportedBoundary? Boundary { get; }
    public bool CanApply => Boundary is null;
    public bool Regenerated { get; }
}

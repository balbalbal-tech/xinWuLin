using Jianxia2.Server.GS.WalkDispatch;

namespace Jianxia2.Server.GS.IdleContinuation;

/// <summary>Recovered 5bc85e arithmetic/order under explicitly NEW finite preflight policy.
/// This is not the heartbeat 1228 consumer, an admission proof, or a frame producer.</summary>
public static class FiniteIdleContinuation
{
    public const string SourceElfSha256="ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf";
    public const ulong Callback=0x5bc85e;
    public static IdlePlan PlanAt5bc85e(WalkInitialState root)
    {
        ArgumentNullException.ThrowIfNull(root); ArgumentNullException.ThrowIfNull(root.Attributes);
        var effects=new List<IdleEffect>();
        try
        {
            if(Read(root.Action140,0x5aaa6f,"+140")!=0 || Read(root.Callback148,0x5aaa73,"+148")!=Callback ||
                Read(root.Callback150,0x5aaa7b,"+150")!=0)
                Fail(0x5aaa73,"Unresolved action0 callback invocation context");
            int counter=Read(root.Idle18C4,0x5bc86f,"+18c4");
            if(counter<=180)
            {
                effects.Add(new IdleCounterWrite(0x5bcb10,counter,counter+1));
                return new(root,effects,null,false);
            }
            int field=Read(root.Field14CC,0x5bc884,"+14cc signed16");
            int q=field>50?Math.Min(field,100):0;
            int A(int slot,uint pc)
            {
                if(!root.Attributes.TryGetValue(slot,out int value))
                    Fail(pc,$"Unknown A[{slot:x}]",UnsupportedKind.MissingKnownValue);
                return value;
            }
            void Restore(bool hp)
            {
                int gate=hp?0xc6:0xc7;
                if(A(gate,hp?0x5bc8d5u:0x5bc9d5u)!=0) return;
                int delta=RestoreDelta(A(hp?0x5e:0x5f,hp?0x5bc8f9u:0x5bc9f9u),q);
                int slot=hp?2:15, maximumSlot=hp?1:14;
                uint writePc=hp?0x5bc94fu:0x5bca4fu;
                int before=A(slot,writePc);
                int maximum=A(maximumSlot,hp?0x5bc97fu:0x5bca7fu);
                if(hp)
                {
                    if(delta<0) Fail(0x60ade5,"Negative requested HP delta requires unresolved writer side effects");
                    if(before<=0 || maximum<1) Fail(0x60ae61,"NEW positive-HP domain excludes nonpositive HP/maxHP and resurrection paths");
                    if(A(0x188,0x60ae35)!=0) Fail(0x60ae58,"A188 invokes unresolved 609b7e");
                    if(A(0x189,0x60ae4f)!=0) Fail(0x60ae58,"A189 invokes unresolved 609b7e");
                    _=A(0x117,0x60ae61); _=A(0x118,0x60aebb);
                }
                // MP writer has no special slot side effects. Preserve its full signed domain.
                var typedSlot=hp?IdleAttributeSlot.Hp:IdleAttributeSlot.Mp;
                int after=SourceSaturatingAdd(before,delta);
                effects.Add(new IdleAttributeWrite(writePc,typedSlot,IdleWriteMode.SaturatingAdd,delta,before,after));
                if(after>maximum)
                    effects.Add(new IdleAttributeWrite(hp?0x5bc9beu:0x5bcabeu,typedSlot,IdleWriteMode.Assign,maximum,after,maximum));
            }
            Restore(true); Restore(false);
            void Decay(int slot)
            {
                int before=A(slot,slot==3?0x5cddb9u:0x5cde8du);
                if(before<0 || before>=12000)
                {
                    int after=before>50?SourceSaturatingAdd(before,-50):0;
                    if(before/12000!=after/12000)
                        Fail(slot==3?0x5cde71u:0x5cdf41u,$"A[{slot:x}] quotient change requires unresolved 60731c");
                    Fail(slot==3?0x5cddb9u:0x5cde8du,$"NEW indefinitely closed A[{slot:x}] domain requires 0..11999",UnsupportedKind.ArithmeticDomain);
                }
                bool add=before>50;
                effects.Add(new IdleAttributeWrite(slot==3?(add?0x5cdde7u:0x5cde0au):(add?0x5cdebbu:0x5cdedeu),
                    (IdleAttributeSlot)slot,add?IdleWriteMode.SaturatingAdd:IdleWriteMode.Assign,add?-50:0,before,add?before-50:0));
            }
            Decay(3); Decay(4);
            effects.Add(new IdleCounterWrite(0x5bcaf3,counter,0));
            return new(root,effects,null,true);
        }
        catch(IdleBoundaryException error)
        { return new(root,new List<IdleEffect>(),new(error.PC,error.Message,error.Kind),false); }
    }
    public static int RestoreDelta(int nominal,int q)
    {
        if(q<0 || q>100) throw new ArgumentOutOfRangeException(nameof(q));
        int result=unchecked(nominal*(100-q))/100;
        return result==0?1:result;
    }
    public static int SourceSaturatingAdd(int value,int delta)
    { long sum=(long)value+delta; return sum>int.MaxValue?int.MaxValue:sum<int.MinValue?int.MinValue:(int)sum; }
    private static T Read<T>(Known<T> value,uint pc,string name)
    { if(!value.IsKnown) Fail(pc,"Unknown "+name,UnsupportedKind.MissingKnownValue); return value.Value; }
    [System.Diagnostics.CodeAnalysis.DoesNotReturn]
    private static void Fail(uint pc,string reason,UnsupportedKind kind=UnsupportedKind.IdleRegeneration)
        =>throw new IdleBoundaryException(pc,reason,kind);
    private sealed class IdleBoundaryException(uint pc,string reason,UnsupportedKind kind):Exception(reason)
    { internal uint PC { get; }=pc; internal UnsupportedKind Kind { get; }=kind; }
}

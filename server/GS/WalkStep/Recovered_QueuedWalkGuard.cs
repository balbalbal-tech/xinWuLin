namespace Jianxia2.Server.GS.WalkStep;

internal interface IExternal_QueuedWalkGuardMemory
{
    bool TryRead(int offset,int width,out ulong value);
}

// NEW evidence adapter for one audited constructor/loader domain, not a loaded
// SkillManager. No arbitrary caller-provided success bit or default skill type.
// Closed producer profile: constructor6BDF88/6BDFC9 initializes map+108;
// reload6BED31->6BE614->6BEAC3 clears it; validated loader6BF01F..034
// accepts only IDs1..65535 before6BFA16 inserts. Thus key0 is absent for
// every catalog permitted by this profile, without pretending resources loaded.
// Any future producer outside this set requires replacing this adapter. This
// is not a whole-native-program alias proof and cannot project nonzero types.
internal sealed class NewFiniteZeroSkillDomain
{
    private readonly object exactRoot;
    private readonly object exactAuthority;
    internal NewFiniteZeroSkillDomain(object root,object authority)
    {exactRoot=root;exactAuthority=authority;}
    internal bool ProvesMissingZero(object root,object authority,short currentId)
        =>ReferenceEquals(exactRoot,root)&&ReferenceEquals(exactAuthority,authority)&&currentId==0;
}

// Only the kind2 branch of5acce2. The earlier common guards run first; the
// caller's Player40000 gate runs only after this branch returned success.
internal sealed class Recovered_QueuedWalkGuard(IExternal_QueuedWalkGuardMemory memory,
    NewFiniteZeroSkillDomain? domain,object exactRoot,object exactAuthority)
{
    internal string? Run()
    {
        if(!memory.TryRead(0x15c,4,out var type))return "metric_queued_prefix_unknown_15c";
        if(type==3)return "source_5ad2da_type3_walk";
        if(!memory.TryRead(0x1388,2,out var raw))return "metric_queued_skill_unknown_1388";
        short id=unchecked((short)(ushort)raw);
        // Original lookup call position5ad2fc is retained. MissingZero represents
        // the actual map-miss result(-1); no other lookup result is synthesized.
        if(domain is null)return "metric_queued_skill_domain_unbound";
        if(!domain.ProvesMissingZero(exactRoot,exactAuthority,id))return "metric_queued_skill_outside_zero_domain";
        // type=-1 does not execute the original type14-only action reads.
        if(!memory.TryRead(0x1c0+4*0xa8,4,out raw))return "metric_queued_prefix_unknown_A8";
        if((raw&2)!=0)return "source_5ad390_A8_bit2";
        if(!memory.TryRead(0x1448,4,out raw))return "metric_queued_prefix_unknown_1448";
        if((raw&0x400000)!=0)return "source_5ad390_flag400000";
        if(!memory.TryRead(0x15c,4,out type))return "metric_queued_prefix_unknown_15c";
        if(type!=5)return null;
        if(!memory.TryRead(0x74,4,out raw))return "metric_queued_walk_unknown_subworld74";
        if(unchecked((int)(uint)raw)<0)return "source_5ad3dc_negative_subworld";
        // Existing metric FIFO carries an opaque token, not the original native
        // map argument. Neither that token nor metric map ID can replace it.
        return "metric_queued_walk_type5_native_subworld_unbound";
    }
}

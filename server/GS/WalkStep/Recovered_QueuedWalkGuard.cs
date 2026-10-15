namespace Jianxia2.Server.GS.WalkStep;

internal interface IExternal_QueuedWalkGuardMemory
{
    bool TryRead(int offset,int width,out ulong value);
}

// Only the kind2 branch of5acce2. The earlier common guards run first; the
// caller's Player40000 gate runs only after this branch returned success.
internal sealed class Recovered_QueuedWalkGuard(IExternal_QueuedWalkGuardMemory memory,
    NewFixedSkillTypeDomain? domain,object exactRoot,object exactAuthority)
{
    internal string? Run()
    {
        if(!memory.TryRead(0x15c,4,out var type))return "metric_queued_prefix_unknown_15c";
        if(type==3)return "source_5ad2da_type3_walk";
        if(!memory.TryRead(0x1388,2,out var raw))return "metric_queued_skill_unknown_1388";
        short id=unchecked((short)(ushort)raw);
        // Actual map lookup at original5AD2FC, with signed input preserved.
        if(domain is null)return "metric_queued_skill_domain_unbound";
        if(!domain.TryLookup(exactRoot,exactAuthority,id,out int skillType))return "metric_queued_skill_domain_mismatch";
        if(skillType==14)
        {
            // Source short-circuit order:15,14,16, with a fresh actual read each.
            if(!memory.TryRead(0x140,4,out var action))return "metric_queued_prefix_unknown_140";
            if(action==15)return "source_5ad343_type14_action";
            if(!memory.TryRead(0x140,4,out action))return "metric_queued_prefix_unknown_140";
            if(action==14)return "source_5ad343_type14_action";
            if(!memory.TryRead(0x140,4,out action))return "metric_queued_prefix_unknown_140";
            if(action==16)return "source_5ad343_type14_action";
        }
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

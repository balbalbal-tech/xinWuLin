namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    // Existing mobile47/49 -> source-kind2/1 NEW bridge. Null means only that
    // this bounded prefix did not reject; it is NOT a native admission receipt.
    private string? RejectMetricQueuedSourcePrefix(bool stop,Func<int,uint?>? readActualPlayerFlags)
    {
        bool Read(int offset,int width,out ulong value)=>heldRoot!.NewTryReadScalar(owner,offset,width,out value);
        string? PlayerGate(uint mask,string code)
        {
            if(!Read(0x13c,4,out var rawIndex))return "metric_queued_prefix_unknown_13c";
            int index=unchecked((int)(uint)rawIndex);
            // Native pool lookup rejects nonpositive indices. Positive indices
            // require a real exact Registry-owned pool/provider, never a zero flag.
            if(index<=0)return null;
            if(readActualPlayerFlags is null)return "metric_queued_player_provider_missing";
            uint? flags=readActualPlayerFlags(index);
            return flags.HasValue&&(flags.Value&mask)!=0?code:null;
        }
        if(!Read(0x1448,4,out var flags))return "metric_queued_prefix_unknown_1448";
        if((flags&0x100000)!=0)return "source_5aca8d_command_blocked";
        if(!Read(0x140,4,out var action))return "metric_queued_prefix_unknown_140";
        if(action is 5 or 6)return "source_5acd27_action_rejected";
        // 5acd4e ->5d0566 is a real read even though kinds1/2 do not match the
        // later0x1402c000 mask; no business notification branch is reached.
        if(!Read(0x1360,1,out _))return "metric_queued_prefix_unknown_1360";
        if(!Read(0x138,4,out var flags138))return "metric_queued_prefix_unknown_138";
        if((flags138&0x200)!=0)
        {
            //5ffb94 rechecks actual player classification before its pool lookup.
            if(!Read(0x138,4,out flags138))return "metric_queued_prefix_unknown_138";
            if((flags138&0x200)!=0)
            {var refusal=PlayerGate(0x1000,"source_5ace20_player1000");if(refusal is not null)return refusal;}
        }
        const int a8=0x1c0+4*0xa8,c1=0x1c0+4*0xc1;
        if(!Read(a8,4,out var raw))return "metric_queued_prefix_unknown_A8";
        if((unchecked((int)(uint)raw)>>6)==2)return "source_5ace66_A8_mode2";
        if(!Read(c1,4,out raw))return "metric_queued_prefix_unknown_C1";
        if((raw&8)!=0)return "source_5aceb7_C1_bit8";
        if(!Read(a8,4,out raw))return "metric_queued_prefix_unknown_A8";
        if((unchecked((int)(uint)raw)>>6)==1)return "source_5acf0f_A8_mode1or3";
        if(!Read(a8,4,out raw))return "metric_queued_prefix_unknown_A8";
        if((unchecked((int)(uint)raw)>>6)==3)return "source_5acf0f_A8_mode1or3";
        if(!Read(0x140,4,out action))return "metric_queued_prefix_unknown_140";
        if(action==0x14)return "source_5acf44_action20";
        if(!Read(0x140,4,out action))return "metric_queued_prefix_unknown_140";
        if(action==0x17)
        {
            if(stop)return "source_5acf7e_action23_stop";
            // kind2 returns1 at5acf74; then caller5acaed..5acb23 is reached.
            return PlayerGate(0x40000,"source_5acb23_player40000");
        }
        // kind1 reaches default5ad3e7 without a skill read. Only after that
        // actual validation path may the caller's Player40000 gate be evaluated.
        if(stop)return PlayerGate(0x40000,"source_5acb23_player40000");
        var walkRefusal=new Recovered_QueuedWalkGuard(new ActualQueuedWalkGuardMemory(this),
            metricQueuedSkillDomain,heldRoot!,this).Run();
        return walkRefusal??PlayerGate(0x40000,"source_5acb23_player40000");
    }
    private NewFixedSkillTypeDomain? metricQueuedSkillDomain;
    // Existing metric binding hook now binds the verified fixed type catalog.
    private void BindMetricQueuedZeroSkillDomain()
    {
        if(heldRoot is null)throw new InvalidOperationException("Actual held root required for the fixed skill-type domain.");
        metricQueuedSkillDomain=new(heldRoot,this);
    }
    private sealed class ActualQueuedWalkGuardMemory(FiniteWalkAuthority authority):IExternal_QueuedWalkGuardMemory
    {
        public bool TryRead(int offset,int width,out ulong value)
            =>authority.heldRoot!.NewTryReadScalar(authority.owner,offset,width,out value);
    }
}

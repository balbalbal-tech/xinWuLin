using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

internal sealed record StoredMobileWuchangKnockback
{
    [JsonRequired] public int Version{get;init;}
    [JsonRequired] public string PolicyId{get;init;}="";
    [JsonRequired] public string OperationId{get;init;}="";
    [JsonRequired] public string Status{get;init;}="";
    [JsonRequired] public string Reason{get;init;}="";
    [JsonRequired] public long ChangedMs{get;init;}
    [JsonRequired] public int TransitionCount{get;init;}
    [JsonRequired] public int MapId{get;init;}
    [JsonRequired] public uint TargetUid{get;init;}
    [JsonRequired] public string TargetSessionEpoch{get;init;}="";
    [JsonRequired] public long TargetCreation{get;init;}
    [JsonRequired] public long HitTargetRevision{get;init;}
    [JsonRequired] public bool TargetMovingAtHit{get;init;}
    [JsonRequired] public long QueueExpectedRevision{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? QueuedRevision{get;init;}
    [JsonRequired] public double HitTargetX{get;init;}
    [JsonRequired] public double HitTargetZ{get;init;}
    [JsonRequired] public double HitCasterX{get;init;}
    [JsonRequired] public double HitCasterZ{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public double? DestinationX{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public double? DestinationZ{get;init;}
    [JsonRequired] public long PrimaryResolvedMs{get;init;}
    [JsonRequired] public uint PrimaryFrame{get;init;}
    [JsonRequired] public long PrimaryTargetRevision{get;init;}
    [JsonRequired] public int PrimaryDamage{get;init;}
    [JsonRequired] public long PrimaryHpAfter{get;init;}
    [JsonRequired] public long ChildResolvedMs{get;init;}
    [JsonRequired] public uint ChildFrame{get;init;}
    [JsonRequired] public long ChildTargetRevision{get;init;}
    [JsonRequired] public int ChildDamage{get;init;}
    [JsonRequired] public long ChildHpAfter{get;init;}
}

internal sealed partial record StoredMobileTumoCast
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredMobileWuchangKnockback? WuchangKnockback{get;init;}
}

internal static class MobileWuchangKnockbackStorePolicy
{
    internal const string Armed="armed",Claimed="claimed",Queued="queued",Completed="completed",Rejected="rejected",Abandoned="abandoned";
    internal static readonly HashSet<string> Terminal=[Completed,Rejected,Abandoned];
    private static string OperationId(StoredMobileTumoCast cast,StoredMobileBladeRootImpact primary,StoredMobileBladeRootImpact child,long rev,MetricPoint target,MetricPoint caster,bool moving)
    {
        string text=FormattableString.Invariant($"{MobileWuchangKnockbackProfileContract.PolicyId}|{cast.Sequence}|{cast.TargetSessionEpoch}|{cast.TargetCreation}|{primary.ResolvedMs}|{primary.Frame}|{child.ResolvedMs}|{child.Frame}|{rev}|{MobileMetricStorePolicy.Bits(target.X)}|{MobileMetricStorePolicy.Bits(target.Z)}|{MobileMetricStorePolicy.Bits(caster.X)}|{MobileMetricStorePolicy.Bits(caster.Z)}|{moving}");
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }
    private static bool Finite(MetricPoint p)=>double.IsFinite(p.X)&&double.IsFinite(p.Z);
    internal static void StageFinal(OnlineState state,uint id,long sequence,MetricPoint target,MetricPoint caster,bool moving,long now,long postDamageRevision)
    {
        if(!MobileBladeRootCombatPolicy.WuchangKnockbackWorldEnabled(state))throw new InvalidOperationException("wuchang_knockback_profile_required");
        var ledger=state.MobileTumoCasts![id];int index=ledger.Casts.FindIndex(c=>c.Sequence==sequence);
        if(index<0)throw new InvalidOperationException("wuchang_knockback_cast_missing");var cast=ledger.Casts[index];
        var p=cast.RootImpact??throw new InvalidOperationException("wuchang_knockback_primary_missing");var c=cast.FollowupImpact??throw new InvalidOperationException("wuchang_knockback_child_missing");
        long expected=checked(c.TargetRevision+(c.Trace.Damage>0?1:0));if(postDamageRevision!=expected)throw new InvalidOperationException("wuchang_knockback_post_damage_revision");
        bool eligible=cast.SourceSkillId==28&&cast.TargetUid==28732&&p.TargetSessionEpoch==c.TargetSessionEpoch&&p.TargetCreation==c.TargetCreation&&p.MapId==8&&c.MapId==8&&
            p.Trace.Damage>0&&p.Trace.HpAfter>0&&c.Trace.SourceSkillId==1910&&c.Trace.Damage>0&&c.Trace.HpAfter>0&&!moving&&Finite(target)&&Finite(caster);
        var op=new StoredMobileWuchangKnockback{Version=1,PolicyId=MobileWuchangKnockbackProfileContract.PolicyId,
            OperationId=OperationId(cast,p,c,postDamageRevision,target,caster,moving),Status=eligible?Armed:Rejected,Reason=eligible?"":"final-hit-ineligible",ChangedMs=now,TransitionCount=0,
            MapId=8,TargetUid=28732,TargetSessionEpoch=c.TargetSessionEpoch,TargetCreation=c.TargetCreation,HitTargetRevision=postDamageRevision,QueueExpectedRevision=postDamageRevision,
            TargetMovingAtHit=moving,HitTargetX=target.X,HitTargetZ=target.Z,HitCasterX=caster.X,HitCasterZ=caster.Z,
            PrimaryResolvedMs=p.ResolvedMs,PrimaryFrame=p.Frame,PrimaryTargetRevision=p.TargetRevision,PrimaryDamage=p.Trace.Damage,PrimaryHpAfter=p.Trace.HpAfter,
            ChildResolvedMs=c.ResolvedMs,ChildFrame=c.Frame,ChildTargetRevision=c.TargetRevision,ChildDamage=c.Trace.Damage,ChildHpAfter=c.Trace.HpAfter};
        ValidateAgainst(cast,op);var casts=ledger.Casts.ToArray();casts[index]=cast with{WuchangKnockback=op};state.MobileTumoCasts[id]=ledger with{Casts=casts.ToList()};
    }
    internal static void StageTransition(OnlineState state,uint id,long sequence,string status,string reason,long now,MetricPoint? destination,long? queuedRevision)
    {
        if(!MobileBladeRootCombatPolicy.WuchangKnockbackWorldEnabled(state))throw new InvalidOperationException("wuchang_knockback_profile_required");
        var ledger=state.MobileTumoCasts![id];int index=ledger.Casts.FindIndex(c=>c.Sequence==sequence);if(index<0)throw new InvalidOperationException("wuchang_knockback_cast_missing");
        var cast=ledger.Casts[index];var op=cast.WuchangKnockback??throw new InvalidOperationException("wuchang_knockback_missing");
        bool legal=op.Status==Armed&&status is Claimed or Rejected or Abandoned||op.Status==Claimed&&status is Queued or Rejected or Abandoned||op.Status==Queued&&status is Completed or Rejected or Abandoned;
        if(!legal)throw new InvalidOperationException("wuchang_knockback_transition");
        op=op with{Status=status,Reason=reason,ChangedMs=Math.Max(now,op.ChangedMs),TransitionCount=checked(op.TransitionCount+1),
            DestinationX=destination?.X??op.DestinationX,DestinationZ=destination?.Z??op.DestinationZ,QueuedRevision=queuedRevision??op.QueuedRevision};
        var casts=ledger.Casts.ToArray();casts[index]=cast with{WuchangKnockback=op};state.MobileTumoCasts[id]=ledger with{Revision=checked(ledger.Revision+1),Casts=casts.ToList()};
        state.MobileMetricRecords[id]=state.MobileMetricRecords[id] with{Revision=checked(state.MobileMetricRecords[id].Revision+1)};
        state.AdventurePlayers[id].Revision=checked(state.AdventurePlayers[id].Revision+1);state.Gameplay.Actors[id].Revision=checked(state.Gameplay.Actors[id].Revision+1);
        ValidateAgainst(casts[index],op);
    }
    internal static bool ColdRecover(OnlineState state)
    {
        if(!MobileBladeRootCombatPolicy.WuchangKnockbackWorldEnabled(state))return false;bool changed=false;
        foreach(uint id in state.MobileTumoCasts!.Keys.ToArray())
        {
            var l=state.MobileTumoCasts[id];var a=l.Casts.ToArray();int n=0;
            for(int i=0;i<a.Length;i++)if(a[i].WuchangKnockback is{} op&&!Terminal.Contains(op.Status))
            {a[i]=a[i] with{WuchangKnockback=op with{Status=Abandoned,Reason="cold-recovery-no-replay",ChangedMs=Math.Max(op.ChangedMs,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()),TransitionCount=op.TransitionCount+1}};n++;changed=true;}
            if(n>0)state.MobileTumoCasts[id]=l with{Revision=checked(l.Revision+n),Casts=a.ToList()};
        }
        return changed;
    }
    internal static void ValidateWorld(OnlineState state)
    {
        bool enabled=MobileBladeRootCombatPolicy.WuchangKnockbackWorldEnabled(state);
        if(!enabled&&state.MobileTumoCasts?.Values.SelectMany(x=>x.Casts).Any(x=>x.WuchangKnockback is not null)==true)throw new InvalidDataException("wuchang_knockback_profile_required");
        if(!enabled)return;
        foreach(var ledger in state.MobileTumoCasts!.Values)foreach(var cast in ledger.Casts)
        {
            bool required=cast.SourceSkillId==28&&cast.TargetUid==28732&&cast.FollowupImpact is not null;
            if(required!=(cast.WuchangKnockback is not null))throw new InvalidDataException("wuchang_knockback_final_receipt_pair");
            if(cast.WuchangKnockback is{} op)ValidateAgainst(cast,op);
        }
    }
    private static void ValidateAgainst(StoredMobileTumoCast cast,StoredMobileWuchangKnockback op)
    {
        var p=cast.RootImpact;var c=cast.FollowupImpact;
        if(op.Version!=1||op.PolicyId!=MobileWuchangKnockbackProfileContract.PolicyId||
            op.Status is not(Armed or Claimed or Queued or Completed or Rejected or Abandoned)||cast.SourceSkillId!=28||cast.TargetUid!=28732||p is null||c is null||
            op.MapId!=8||op.TargetUid!=28732||p.MapId!=8||c.MapId!=8||p.TargetUid!=28732||c.TargetUid!=28732||
            p.TargetSessionEpoch!=op.TargetSessionEpoch||c.TargetSessionEpoch!=op.TargetSessionEpoch||p.TargetCreation!=op.TargetCreation||c.TargetCreation!=op.TargetCreation||
            op.HitTargetRevision!=checked(c.TargetRevision+(c.Trace.Damage>0?1:0))||op.QueueExpectedRevision!=op.HitTargetRevision||
            op.OperationId!=OperationId(cast,p,c,op.HitTargetRevision,new(op.HitTargetX,op.HitTargetZ),new(op.HitCasterX,op.HitCasterZ),op.TargetMovingAtHit)||
            op.TransitionCount<0||!double.IsFinite(op.HitTargetX)||!double.IsFinite(op.HitTargetZ)||!double.IsFinite(op.HitCasterX)||!double.IsFinite(op.HitCasterZ))
            throw new InvalidDataException("wuchang_knockback_receipt_identity");
        bool has=op.DestinationX is double x&&op.DestinationZ is double z&&double.IsFinite(x)&&double.IsFinite(z);
        if((op.DestinationX is null)!=(op.DestinationZ is null)||op.Status==Armed&&has||op.Status is Claimed or Queued or Completed&&!has)
            throw new InvalidDataException("wuchang_knockback_destination");
        if(op.Status is Armed or Claimed or Queued or Completed&&
            (op.TargetMovingAtHit||p.Trace.Damage<=0||p.Trace.HpAfter<=0||c.Trace.SourceSkillId!=1910||c.Trace.Damage<=0||c.Trace.HpAfter<=0))
            throw new InvalidDataException("wuchang_knockback_ineligible_receipt");
        if(op.Status is Rejected or Abandoned&&string.IsNullOrWhiteSpace(op.Reason))throw new InvalidDataException("wuchang_knockback_terminal_reason");
        if(op.Status is Queued or Completed&&op.QueuedRevision is null)throw new InvalidDataException("wuchang_knockback_queue_revision");
    }
}

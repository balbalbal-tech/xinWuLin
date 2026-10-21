using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

[Flags]
internal enum ChanyuanBusy { None=0, Cast=1, Counter=2, Medicine=4, Equipment=8, Save=16, Recovery=32 }

internal sealed record ChanyuanBinding(
    [property:JsonRequired] uint Character,
    [property:JsonRequired] int Generation,
    [property:JsonRequired] string Runtime,
    [property:JsonRequired] int Map,
    [property:JsonRequired] long Creation,
    [property:JsonRequired] long DeathEpoch,
    [property:JsonRequired] ulong WeaponGuid,
    [property:JsonRequired] uint WeaponType,
    [property:JsonRequired] long EquipmentRevision,
    [property:JsonRequired] long InterruptionEpoch,
    [property:JsonRequired] string OwnerWitnessSha256);

internal sealed record ChanyuanSample(
    [property:JsonRequired] long NowMs,
    [property:JsonRequired] long MetricRevision,
    [property:JsonRequired] long RootRevision,
    [property:JsonRequired] int Hp,
    [property:JsonRequired] int Mp,
    [property:JsonRequired] int MaxMp,
    [property:JsonRequired] double X,
    [property:JsonRequired] double Z,
    [property:JsonRequired] double FacingX,
    [property:JsonRequired] double FacingZ,
    [property:JsonRequired] bool AtRest,
    [property:JsonRequired] ChanyuanBusy Busy);

internal sealed record ChanyuanGrant(
    [property:JsonRequired] string PolicyId,
    [property:JsonRequired] int Version,
    [property:JsonRequired] string PolicySha256,
    [property:JsonRequired] string OperationId,
    [property:JsonRequired] string RequestSha256,
    [property:JsonRequired] ChanyuanBinding Binding,
    [property:JsonRequired] long AtMs,
    [property:JsonRequired] long MetricRevisionBefore,
    [property:JsonRequired] long MetricRevisionAfter,
    [property:JsonRequired] long RootRevisionBefore,
    [property:JsonRequired] long RootRevisionAfter,
    [property:JsonRequired] uint TeacherSourceUid,
    [property:JsonRequired] uint TeacherObjectType,
    [property:JsonRequired] long TeacherCreation,
    [property:JsonRequired] double PlayerX,
    [property:JsonRequired] double PlayerZ,
    [property:JsonRequired] double TeacherX,
    [property:JsonRequired] double TeacherZ);

internal sealed record ChanyuanTick(
    [property:JsonRequired] string PolicySha256,
    [property:JsonRequired] long Sequence,
    [property:JsonRequired] ChanyuanBinding Binding,
    [property:JsonRequired] IReadOnlyList<ChanyuanSample> Samples,
    [property:JsonRequired] long MetricRevisionBefore,
    [property:JsonRequired] long MetricRevisionAfter,
    [property:JsonRequired] long RootRevisionBefore,
    [property:JsonRequired] long RootRevisionAfter,
    [property:JsonRequired] int MpBefore,
    [property:JsonRequired] int MpAfter,
    [property:JsonRequired] int MaxMp);

internal sealed record ChanyuanStored(
    [property:JsonRequired] uint Character,
    [property:JsonRequired] int Generation,
    [property:JsonRequired] ChanyuanGrant Grant,
    [property:JsonRequired] IReadOnlyList<ChanyuanTick> Ticks);

// Never persisted: cold load must not resume elapsed eligibility.
internal sealed record ChanyuanWindow(ChanyuanBinding Binding,IReadOnlyList<ChanyuanSample> Samples);
internal sealed record ChanyuanDecision(string Status,ChanyuanWindow? Window,bool Due=false);

internal static class MobileChanyuanLedger
{
    private static void Require([DoesNotReturnIf(false)] bool value,string reason)
    { if(!value)throw new InvalidDataException("chanyuan_"+reason); }
    private static bool Hex(string? value,int length)=>value is not null&&value.Length==length&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static bool Finite(double value)=>double.IsFinite(value);
    private static bool Same<T>(T a,T b)=>JsonSerializer.Serialize(a)==JsonSerializer.Serialize(b);

    internal static void ValidateBinding(ChanyuanBinding b)
    {
        Require(b is not null,"binding_required");
        Require(b.Character>0&&b.Generation>0&&Hex(b.Runtime,32)&&b.Map>0&&b.Creation>0&&
            b.DeathEpoch>=0&&b.WeaponGuid>0&&b.WeaponType==MobileChanyuanContract.WeaponType&&
            b.EquipmentRevision>0&&b.InterruptionEpoch>=0&&Hex(b.OwnerWitnessSha256,64),"binding");
    }
    internal static void ValidateSample(ChanyuanSample s)
    {
        Require(s is not null,"sample_required");
        Require(s.NowMs>0&&s.MetricRevision>=0&&s.RootRevision>0&&s.Hp>=0&&s.Mp>=0&&
            s.MaxMp>0&&s.Mp<=s.MaxMp&&Finite(s.X)&&Finite(s.Z)&&Finite(s.FacingX)&&Finite(s.FacingZ)&&Math.Abs(s.FacingX*s.FacingX+s.FacingZ*s.FacingZ-1)<1e-10&&
            ((int)s.Busy&~63)==0,"sample");
    }
    internal static string Eligibility(ChanyuanSample s,bool learned)
    {
        ValidateSample(s);
        if(!learned)return "unlearned";
        if(s.Hp==0)return "dead";
        if(!s.AtRest)return "moving";
        if(s.Busy!=ChanyuanBusy.None)return "busy";
        if(s.Mp==s.MaxMp)return "full";
        return "collecting";
    }
    internal static ChanyuanDecision Observe(ChanyuanWindow? window,ChanyuanBinding binding,ChanyuanSample sample,bool learned)
    {
        ValidateBinding(binding);
        var eligibility=Eligibility(sample,learned);
        if(eligibility!="collecting")return new(eligibility,null);
        if(window is null||!Same(window.Binding,binding))return new("collecting",new(binding,new[]{sample}));
        ValidateWindow(window,false);
        var last=window.Samples[^1];
        Require(sample.NowMs>last.NowMs,"observation_order");
        Require(sample.MetricRevision>=last.MetricRevision&&sample.RootRevision>=last.RootRevision,"observation_revision");
        if(sample.NowMs-last.NowMs>MobileChanyuanContract.MaximumSampleGapMs||
            sample.X!=last.X||sample.Z!=last.Z||(sample.FacingX!=last.FacingX||sample.FacingZ!=last.FacingZ)||sample.MaxMp!=last.MaxMp)
            return new("collecting",new(binding,new[]{sample}));
        if(window.Samples.Count>=MobileChanyuanContract.MaximumSamples)return new("sample_capacity",null);
        var next=new ChanyuanWindow(binding,window.Samples.Append(sample).ToArray());
        bool due=sample.NowMs-next.Samples[0].NowMs>=MobileChanyuanContract.WindowMs;
        return new(due?"due":"collecting",next,due);
    }
    internal static void ValidateWindow(ChanyuanWindow window,bool due)
    {
        ValidateBinding(window.Binding);
        Require(window.Samples is not null&&window.Samples.Count>0&&window.Samples.Count<=MobileChanyuanContract.MaximumSamples,"samples");
        ChanyuanSample? previous=null;
        foreach(var s in window.Samples)
        {
            Require(Eligibility(s,true)=="collecting","sample_eligibility");
            if(previous is not null)
            {
                Require(s.NowMs>previous.NowMs&&s.NowMs-previous.NowMs<=MobileChanyuanContract.MaximumSampleGapMs,"sample_gap");
                Require(s.RootRevision>=previous.RootRevision&&s.MetricRevision>=previous.MetricRevision,"sample_revision");
                Require(s.X==previous.X&&s.Z==previous.Z&&s.FacingX==previous.FacingX&&s.FacingZ==previous.FacingZ&&s.MaxMp==previous.MaxMp,"sample_stationary");
            }
            previous=s;
        }
        if(due)
        {
            Require(window.Samples.Count>=2&&window.Samples[^1].NowMs-window.Samples[0].NowMs>=MobileChanyuanContract.WindowMs,"window_duration");
            Require(window.Samples[^2].NowMs-window.Samples[0].NowMs<MobileChanyuanContract.WindowMs,"first_due_only");
        }
    }
    internal static void ValidateGrant(ChanyuanGrant g)
    {
        Require(g is not null,"grant_required");
        Require(g.PolicyId==MobileChanyuanContract.PolicyId&&g.Version==MobileChanyuanContract.Version&&
            g.PolicySha256==MobileChanyuanContract.PolicySha256,"grant_policy");
        Require(Hex(g.OperationId,32)&&Hex(g.RequestSha256,64),"grant_request");
        ValidateBinding(g.Binding);
        Require(g.AtMs>0&&g.MetricRevisionBefore>=0&&g.MetricRevisionBefore<long.MaxValue&&
            g.MetricRevisionAfter==g.MetricRevisionBefore+1&&g.RootRevisionBefore>0&&g.RootRevisionBefore<long.MaxValue&&
            g.RootRevisionAfter==g.RootRevisionBefore+1,"grant_revision");
        Require(g.TeacherSourceUid==MobileChanyuanContract.TeacherSourceUid&&g.TeacherObjectType==10&&g.TeacherCreation>0&&
            Finite(g.PlayerX)&&Finite(g.PlayerZ)&&Finite(g.TeacherX)&&Finite(g.TeacherZ),"grant_contact");
        double dx=g.PlayerX-g.TeacherX,dz=g.PlayerZ-g.TeacherZ;
        Require(dx*dx+dz*dz<=4,"grant_contact_distance");
    }
    internal static ChanyuanTick CreateTick(long sequence,ChanyuanWindow window)
    {
        ValidateWindow(window,true);
        var s=window.Samples[^1];
        Require(sequence>0&&sequence<=MobileChanyuanContract.MaximumTicks,"tick_sequence");
        Require(s.MetricRevision<long.MaxValue&&s.RootRevision<long.MaxValue,"revision_overflow");
        return new(MobileChanyuanContract.PolicySha256,sequence,window.Binding,window.Samples.ToArray(),
            s.MetricRevision,s.MetricRevision+1,s.RootRevision,s.RootRevision+1,s.Mp,
            s.Mp+Math.Min(MobileChanyuanContract.ManaPerWindow,s.MaxMp-s.Mp),s.MaxMp);
    }
    internal static void ValidateTick(ChanyuanTick tick)
    {
        Require(tick is not null,"tick_required");
        var expected=CreateTick(tick.Sequence,new(tick.Binding,tick.Samples));
        Require(Same(expected,tick),"tick_derived");
    }
    internal static ChanyuanStored Learn(ChanyuanStored? existing,ChanyuanGrant grant,out bool replay)
    {
        // Already committed exact request replays before any fresh live/busy admission.
        if(existing is not null)
        {
            Validate(existing);
            Require(existing.Grant.OperationId==grant.OperationId&&existing.Grant.RequestSha256==grant.RequestSha256,"already_learned");
            replay=true;return existing;
        }
        ValidateGrant(grant);replay=false;
        return new(grant.Binding.Character,grant.Binding.Generation,grant,Array.Empty<ChanyuanTick>());
    }
    internal static ChanyuanStored Append(ChanyuanStored current,ChanyuanTick tick,out bool replay)
    {
        Validate(current);ValidateTick(tick);
        var old=current.Ticks.SingleOrDefault(x=>x.Sequence==tick.Sequence);
        if(old is not null)
        {
            Require(Same(old,tick),"tick_replay_conflict");replay=true;return current;
        }
        Require(current.Ticks.Count<MobileChanyuanContract.MaximumTicks&&tick.Sequence==current.Ticks.Count+1L,"tick_sequence");
        var next=current with{Ticks=current.Ticks.Append(tick).ToArray()};
        Validate(next);replay=false;return next;
    }
    internal static void Validate(ChanyuanStored state)
    {
        Require(state is not null,"stored_required");ValidateGrant(state.Grant);
        Require(state.Character==state.Grant.Binding.Character&&state.Generation==state.Grant.Binding.Generation,"stored_owner");
        Require(state.Ticks is not null&&state.Ticks.Count<=MobileChanyuanContract.MaximumTicks,"stored_ticks");
        long metric=state.Grant.MetricRevisionAfter,lastTime=state.Grant.AtMs;
        ChanyuanTick? previous=null;
        for(int i=0;i<state.Ticks.Count;i++)
        {
            var tick=state.Ticks[i];ValidateTick(tick);
            Require(tick.Sequence==i+1L&&tick.Binding.Character==state.Character&&tick.Binding.Generation==state.Generation,"stored_tick_owner");
            Require(tick.MetricRevisionBefore>=metric&&tick.Samples[0].NowMs>=lastTime,"stored_tick_order");
            if(previous is not null&&Same(previous.Binding,tick.Binding))
                Require(tick.Samples[0].NowMs>previous.Samples[^1].NowMs,"window_overlap");
            metric=tick.MetricRevisionAfter;lastTime=tick.Samples[^1].NowMs;previous=tick;
        }
    }
}

// This latches capacity only for the current runtime. Persisted history never contains a live window.
internal sealed class ChanyuanSession
{
    internal ChanyuanWindow? Window { get; private set; }
    internal string Status { get; private set; }="unlearned";
    internal long InterruptionEpoch { get; private set; }
    internal bool CapacityBlocked=>Status=="capacity";
    internal ChanyuanDecision Observe(ChanyuanBinding binding,ChanyuanSample sample,bool learned)
    {
        if(CapacityBlocked)return new("capacity",null);
        if(binding.InterruptionEpoch!=InterruptionEpoch)throw new InvalidDataException("chanyuan_session_epoch");
        var d=MobileChanyuanLedger.Observe(Window,binding,sample,learned);
        Window=d.Window;Status=d.Status;return d;
    }
    internal void CapacityRefused(){Window=null;Status="capacity";}
    internal void Committed(){Window=null;Status="recovered";}
    internal void Interrupt()
    {
        InterruptionEpoch=checked(InterruptionEpoch+1);Window=null;Status="interrupted";
    }
}

using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost;

internal sealed record MobilePlayerLifeSnapshot(
    [property:JsonRequired] string WorldPolicy,[property:JsonRequired] string XBits,
    [property:JsonRequired] string ZBits,[property:JsonRequired] string FacingXBits,
    [property:JsonRequired] string FacingZBits,[property:JsonRequired] StoredMobileMetricResources Resources);
internal sealed record MobilePlayerDeathReceipt(
    [property:JsonRequired] long Sequence,[property:JsonRequired] long RetaliationSequence,
    [property:JsonRequired] long CastSequence,[property:JsonRequired] long AcceptedMs,
    [property:JsonRequired] MobilePlayerLifeSnapshot Before,[property:JsonRequired] MobilePlayerLifeSnapshot After);
internal sealed record MobilePlayerReviveReceipt(
    [property:JsonRequired] long DeathSequence,[property:JsonRequired] int Method,
    [property:JsonRequired] long AcceptedMs,[property:JsonRequired] MobilePlayerLifeSnapshot Before,
    [property:JsonRequired] MobilePlayerLifeSnapshot After);
internal sealed record StoredMobilePlayerDeath(
    [property:JsonRequired] string Policy,[property:JsonRequired] uint CharacterId,
    [property:JsonRequired] int CharacterGeneration,
    [property:JsonRequired] IReadOnlyList<MobilePlayerDeathReceipt> Deaths,
    [property:JsonRequired] IReadOnlyList<MobilePlayerReviveReceipt> Revives);

internal static class MobilePlayerDeathPolicy
{
    internal const string Id="new-mobile-practice-lethal-local-default2-hp50-v1";
    internal static bool IsDead(StoredMobileMetric metric)=>metric.PlayerDeath is {} d&&IsDead(d);
    internal static bool IsDead(StoredMobilePlayerDeath d)=>d.Deaths is not null&&d.Revives is not null&&d.Deaths.Count==d.Revives.Count+1;
    // No recursion into Growth/Practice validation. Full provenance follows in Validate.
    internal static bool ValidHealth(StoredMobileMetric metric,int hp,int maxHp)=>
        metric.PlayerDeath is null?hp>0&&hp<=maxHp:
        metric.PlayerDeath.Policy==Id&&metric.PracticeSkill is not null&&maxHp==100&&
        (IsDead(metric)?hp==0:hp>0&&hp<=maxHp);
    internal static MobilePlayerLifeSnapshot Capture(StoredMobileMetric m)=>new(m.WorldPolicy,m.XBits,m.ZBits,m.FacingXBits,m.FacingZBits,m.Resources);
    private static void CheckSnapshot(MobilePlayerLifeSnapshot s)
    {
        if(s is null||s.Resources is not {} r||r.MaxHp!=100||r.Hp is <0 or >100||
            r.Mp<0||r.Mp>r.MaxMp||r.MaxMp is <1 or >1000000||r.Third<0||r.Third>r.MaxThird||r.MaxThird is <1 or >1000000||
            s.WorldPolicy is not("new-mobile-owned-navmesh10025-portal25-8-radius2-v1" or "new-mobile-owned-navmesh10008-portal25-8-radius2-v1"))
            throw new InvalidDataException("mobile_player_death_snapshot");
        _=MobileMetricStorePolicy.Number(s.XBits);_=MobileMetricStorePolicy.Number(s.ZBits);
        double x=MobileMetricStorePolicy.Number(s.FacingXBits),z=MobileMetricStorePolicy.Number(s.FacingZBits);
        if(!new Jianxia2.MobileMetric.MetricFacing(x,z).IsValid)throw new InvalidDataException("mobile_player_death_facing");
    }
    // Original runtime counters may advance while dead; they are not healing.
    // The exact before/after revive receipt still preserves their current values.
    private static bool SameDeadLocationAndVitals(MobilePlayerLifeSnapshot a,MobilePlayerLifeSnapshot b)=>
        (a with{Resources=b.Resources})==b&&a.Resources.Hp==b.Resources.Hp&&a.Resources.MaxHp==b.Resources.MaxHp&&
        a.Resources.Mp==b.Resources.Mp&&a.Resources.MaxMp==b.Resources.MaxMp&&
        a.Resources.Third==b.Resources.Third&&a.Resources.MaxThird==b.Resources.MaxThird;
    internal static void Validate(OnlineState state)
    {
        foreach(var (id,m) in state.MobileMetricRecords)
        {
            if(m?.PlayerDeath is not {} d)continue;
            if(d.Policy!=Id||d.CharacterId!=id||d.CharacterGeneration!=m.CharacterGeneration||m.GrowthPolicy!=MobileMetricGrowthPolicy.Id||
                m.PracticeSkill is not {} skill||d.Deaths is not {Count:>=1 and <=32}||d.Revives is null||
                d.Revives.Count>d.Deaths.Count||d.Deaths.Count-d.Revives.Count>1||
                !state.AdventurePlayers.TryGetValue(id,out var p)||p.CharacterGeneration!=d.CharacterGeneration||
                !ValidHealth(m,p.Hp,p.MaxHp)||m.Resources.Hp!=p.Hp||m.Resources.MaxHp!=p.MaxHp)
                throw new InvalidDataException("mobile_player_death_owner");
            long priorRetaliation=0,priorTime=0,priorCast=0;
            for(int i=0;i<d.Deaths.Count;i++)
            {
                var death=d.Deaths[i]??throw new InvalidDataException("mobile_player_death_null");
                var cause=m.Retaliations?.SingleOrDefault(r=>r.Sequence==death.RetaliationSequence);
                CheckSnapshot(death.Before);CheckSnapshot(death.After);
                if(death.Sequence!=i+1||death.RetaliationSequence<=priorRetaliation||death.CastSequence<=priorCast||
                    death.AcceptedMs<priorTime||death.AcceptedMs> DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-2000||
                    cause is null||cause.CastSequence!=death.CastSequence||cause.HpAfter!=0||cause.HpBefore<1||cause.AppliedDamage!=cause.HpBefore||
                    death.AcceptedMs!=cause.AcceptedMs||death.Before.Resources.Hp!=cause.HpBefore||
                    death.After!=(death.Before with{Resources=death.Before.Resources with{Hp=0}}))
                    throw new InvalidDataException("mobile_player_death_cause");
                priorRetaliation=death.RetaliationSequence;priorCast=death.CastSequence;priorTime=death.AcceptedMs;
                if(i<d.Revives.Count)
                {
                    var revive=d.Revives[i]??throw new InvalidDataException("mobile_player_revive_null");
                    CheckSnapshot(revive.Before);CheckSnapshot(revive.After);
                    if(revive.DeathSequence!=death.Sequence||revive.Method!=2||revive.AcceptedMs<death.AcceptedMs||
                        revive.AcceptedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-2000||!SameDeadLocationAndVitals(revive.Before,death.After)||
                        revive.After!=(revive.Before with{Resources=revive.Before.Resources with{Hp=50}}))
                        throw new InvalidDataException("mobile_player_revive_receipt");
                    priorTime=revive.AcceptedMs;
                }
            }
            if(IsDead(m)&&(!SameDeadLocationAndVitals(Capture(m),d.Deaths[^1].After)||skill.Casts.Count!=d.Deaths[^1].CastSequence||
                skill.Casts.LastOrDefault()?.Status=="pending"))
                throw new InvalidDataException("mobile_player_dead_state_changed");
        }
    }
}
internal sealed partial class BusinessStore
{
    private static void PublishPlayerLifeStage(OnlineState next,uint id,StoredMobileMetric metric,StoredMobilePlayerDeath death,
        int hp,StoredMobilePracticeSkill skill)
    {
        var p=next.AdventurePlayers[id];var a=next.Gameplay.Actors[id];
        if(p.Revision>=AdventureInitialPolicy.MaximumRevision||metric.Revision>=AdventureInitialPolicy.MaximumRevision||a.Revision==long.MaxValue)
            throw new InvalidOperationException("mobile_practice_revision_capacity");
        p.Hp=hp;p.Revision++;a.Revision++;
        next.MobileMetricRecords[id]=metric with{Revision=metric.Revision+1,Resources=metric.Resources with{Hp=hp},PlayerDeath=death,PracticeSkill=skill};
    }
    internal MobilePlayerDeathReceipt StageMobilePlayerDeath(OnlineState next,uint id,int generation,long now,long retaliationSequence)
    {
        var m=RequireMobilePracticeProposal(next,id,generation,now);
        var skill=m.PracticeSkill??throw new InvalidOperationException("mobile_practice_not_learned");
        if(MobilePlayerDeathPolicy.IsDead(m)||m.Resources.Hp is <1 or >100||m.Resources.MaxHp!=100||
            next.AdventurePlayers[id].Hp!=m.Resources.Hp)throw new InvalidOperationException("mobile_player_death_expected_alive");
        var d=m.PlayerDeath??new(MobilePlayerDeathPolicy.Id,id,generation,[],[]);
        if(d.Deaths.Count>=32||d.Deaths.Count!=d.Revives.Count)throw new InvalidOperationException("mobile_player_death_capacity");
        var cause=m.Retaliations?.LastOrDefault();
        if(cause is null||cause.Sequence!=retaliationSequence||cause.AcceptedMs!=now||cause.HpBefore!=m.Resources.Hp||cause.HpAfter!=0||
            cause.AppliedDamage!=cause.HpBefore||cause.CastSequence!=skill.Casts.Count)
            throw new InvalidOperationException("mobile_player_death_actual_retaliation_required");
        var before=MobilePlayerDeathPolicy.Capture(m);
        var receipt=new MobilePlayerDeathReceipt(d.Deaths.Count+1,retaliationSequence,cause.CastSequence,now,before,before with{Resources=before.Resources with{Hp=0}});
        if(skill.Casts.LastOrDefault() is {Status:"pending"} pending)
            skill=skill with{Casts=skill.Casts.Take(skill.Casts.Count-1).Append(MobilePracticeSkillPolicy.CancelMissileRoot(pending,now,m.Revision,"player_death")).ToArray()};
        PublishPlayerLifeStage(next,id,m,d with{Deaths=d.Deaths.Append(receipt).ToArray()},0,skill);
        return receipt;
    }
    internal MobilePlayerReviveReceipt StageMobilePlayerRevive(OnlineState next,uint id,int generation,long now,long deathSequence,int method=2)
    {
        var m=RequireMobilePracticeProposal(next,id,generation,now);
        if(!MobilePlayerDeathPolicy.IsDead(m)||m.PlayerDeath is not {} d||d.Deaths[^1].Sequence!=deathSequence||method!=2)
            throw new InvalidOperationException("mobile_player_revive_expected_death");
        MobilePlayerDeathPolicy.Validate(next);
        var before=MobilePlayerDeathPolicy.Capture(m);
        if(now<d.Deaths[^1].AcceptedMs)throw new InvalidOperationException("mobile_player_revive_clock");
        var receipt=new MobilePlayerReviveReceipt(deathSequence,method,now,before,before with{Resources=before.Resources with{Hp=50}});
        PublishPlayerLifeStage(next,id,m,d with{Revives=d.Revives.Append(receipt).ToArray()},50,m.PracticeSkill!);
        return receipt;
    }
}

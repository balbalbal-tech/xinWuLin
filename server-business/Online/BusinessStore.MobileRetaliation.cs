using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

// NEW bounded nonlethal counterattack ledger, independent of learned-skill RNG.
internal sealed record MobileRetaliationReceipt(
    [property:JsonRequired] long Sequence,
    [property:JsonRequired] long CastSequence,
    [property:JsonRequired] int ImpactIndex,
    [property:JsonRequired] long AcceptedMs,
    [property:JsonRequired] string SourceSha256,
    [property:JsonRequired] string ProfileSha256,
    [property:JsonRequired] MobilePracticeTargetStamp Attacker,
    [property:JsonRequired] int HpBefore,
    [property:JsonRequired] int HpAfter,
    [property:JsonRequired] int AppliedDamage,
    [property:JsonRequired] uint SeedBefore,
    [property:JsonRequired] MobileNpc701PracticeTrace Trace)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool LethalPractice {get;init;}
}
internal static class MobileRetaliationPolicy
{
    internal static void Validate(OnlineState state)
    {
        foreach(var (id,metric) in state.MobileMetricRecords)
        {
            if(metric?.Retaliations is not {} receipts)continue;
            if(receipts.Count is <1 or >32||metric.PracticeSkill is not {} owner)
                throw new InvalidDataException("mobile_retaliation_ledger");
            long priorCast=0,priorTime=0;uint? seed=null;
            for(int i=0;i<receipts.Count;i++)
            {
                var receipt=receipts[i]??throw new InvalidDataException("mobile_retaliation_null");
                var root=owner.Casts.SingleOrDefault(c=>c.Sequence==receipt.CastSequence);
                var impacts=root is null?Array.Empty<MobilePracticeImpactReceipt>():MobilePracticeSkillPolicy.DamageImpacts(root);
                var cause=receipt.ImpactIndex>=0&&receipt.ImpactIndex<impacts.Count?impacts[receipt.ImpactIndex].TargetBefore:null;
                if(receipt.Sequence!=i+1||receipt.CastSequence<=priorCast||receipt.AcceptedMs<priorTime||
                    root is null||cause is null||receipt.ImpactIndex<0||receipt.ImpactIndex>=impacts.Count||
                    impacts[receipt.ImpactIndex].Damage<=0||impacts.Take(receipt.ImpactIndex).Any(x=>x.Damage>0)||
                    receipt.AcceptedMs<impacts[receipt.ImpactIndex].ResolvedMs||
                    receipt.SourceSha256!=MobileNpc701PracticeSource.SourceSha256||receipt.ProfileSha256!=MobileNpc701PracticeSource.ProfileSha256||
                    receipt.Attacker is not {} attacker||attacker.SessionEpoch!=cause.SessionEpoch||
                    attacker.TargetUid!=cause.TargetUid||attacker.CreationGeneration!=cause.CreationGeneration||
                    attacker.Revision<cause.Revision||attacker.Hp is <1 or >144||attacker.MaxHp!=144||attacker.TargetLevel!=9||
                    !MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,attacker.TargetUid,true,true)||
                    receipt.HpBefore is <1 or >100||receipt.HpAfter<(receipt.LethalPractice?0:1)||receipt.HpAfter>receipt.HpBefore||
                    seed is {} expectedSeed&&receipt.SeedBefore!=expectedSeed)
                    throw new InvalidDataException("mobile_retaliation_receipt");
                var trace=MobileNpc701PracticeSource.Resolve(receipt.HpBefore,receipt.SeedBefore);
                int damage=Math.Min(trace.RawDamage,receipt.HpBefore-(receipt.LethalPractice?0:1));
                if(receipt.HpAfter==0&&(!receipt.LethalPractice||metric.PlayerDeath?.Deaths.Count(d=>d.RetaliationSequence==receipt.Sequence)!=1))
                    throw new InvalidDataException("mobile_retaliation_death_receipt_required");
                if(JsonSerializer.Serialize(trace,BusinessStore.Json)!=JsonSerializer.Serialize(receipt.Trace,BusinessStore.Json)||
                    receipt.AppliedDamage!=damage||receipt.HpAfter!=receipt.HpBefore-damage)
                    throw new InvalidDataException("mobile_retaliation_replay");
                priorCast=receipt.CastSequence;priorTime=receipt.AcceptedMs;seed=trace.NextSeed;
            }
            // Current HP may subsequently change through original idle resource
            // processing. Receipts certify each exact transition, not fake a
            // lifetime HP equation excluding that existing source producer.
        }
    }
}

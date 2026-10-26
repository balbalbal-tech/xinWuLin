using System.Text.Json.Serialization;
using GsFoundation.PlayerBaseAttributes;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed record BladeRootCombatSettlement(
    [property:JsonRequired] int PreDefense,
    [property:JsonRequired] int FixedDefenseAfterPenetration,
    [property:JsonRequired] int PercentDefenseAmount,
    [property:JsonRequired] int AppliedDefense,
    [property:JsonRequired] int AfterDefense,
    [property:JsonRequired] int SeriesPercent,
    [property:JsonRequired] int CriticalChance,
    [property:JsonRequired] ProbabilityDraw CriticalDraw,
    [property:JsonRequired] int CriticalBonus,
    [property:JsonRequired] int DestinyPerThousand,
    [property:JsonRequired] int Damage,
    [property:JsonRequired] int HpBefore,
    [property:JsonRequired] int HpAfter);

internal sealed record BladeRootCombatTrace(
    [property:JsonRequired] string Contract,
    [property:JsonRequired] int SourceSkillId,
    [property:JsonRequired] int DisplaySkillId,
    [property:JsonRequired] int SkillLevel,
    [property:JsonRequired] int ActualPlayerLevel,
    [property:JsonRequired] int ActualPlayerRoute,
    [property:JsonRequired] ProjectedFiveAttributes Attributes,
    [property:JsonRequired] int? RawFactor,
    [property:JsonRequired] int FactorProbability,
    [property:JsonRequired] int HitRate,
    [property:JsonRequired] uint SeedBefore,
    [property:JsonRequired] uint SeedAfter,
    [property:JsonRequired] int DrawCount,
    [property:JsonRequired] ProbabilityDraw HitDraw,
    [property:JsonRequired] ProbabilityDraw? FactorDraw,
    [property:JsonRequired] BladeRootCombatSettlement? Settlement,
    [property:JsonRequired] int HpBefore,
    [property:JsonRequired] int HpAfter,
    [property:JsonRequired] int Damage,
    [property:JsonRequired] string Outcome)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public BladePhysicalAttackTrace? PhysicalAttack { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public LuohanMagicAttackTrace? MagicAttack { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobileDachengPassiveGrant? DachengPassive { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public OrdinaryRootAttackTrace? OrdinaryAttack { get; init; }
}

// Explicit NEW finite test combat. This adapts the proven generic factor and
// arithmetic only; it is not original magic12/Series0 dispatch or original RNG
// ownership, even where the selected arithmetic operations are source-derived.
internal static class BladeRootCombatArithmetic
{
    internal const string Contract="NEW-blade-root-five10-Type0-neutral-Series0-v1";
    internal const string CanonicalRules="fivebase10;cap0;flat0;percent0;injury003=0;injury004=0;actuallevel1;route0;"+
        "NEW-effective-level-difference0;NEW-hit100-dodge0-hitbonus0-reduction0;source-hit10,10,5,95;"+
        "NEW-fixeddef4-percentdef3-penetration10;NEW-adjustment-identity-group0-caller0;NEW-Series0-neutral100;"+
        "NEW-critical-modifiers0-destiny-modifiers0;NEW-private-LCG-hit-factor-critical;"+
        "no-attack-sample-contribution-XFPA0;no-child-shield-reflect-protection-reward;single-known28732";
    private static readonly Lazy<OriginalFactionBounce> Table=new(()=>
    {
        using var source=typeof(BladeRootCombatArithmetic).Assembly.GetManifestResourceStream("MobileEquipmentCombat.OriginalFactionBounce")
            ??throw new InvalidDataException("blade_root_faction_source_missing");
        using var data=new MemoryStream();source.CopyTo(data);return OriginalFactionBounce.LoadPinned(data.ToArray());
    });
    private static readonly Lazy<IReadOnlyDictionary<int,BladeRootFactor>> Factors=new(()=>
    {
        string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
        byte[] functions=File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua"));
        return new Dictionary<int,BladeRootFactor>
        {
            [2359]=BladeRootFactor.Parse(TumoSourceConfig.ReadOriginalLiteral("tumo",2359,1,functions,File.ReadAllBytes(Path.Combine(root,"tumo","2359.lua")))),
            [2360]=BladeRootFactor.Parse(TumoSourceConfig.ReadOriginalLiteral("wubu",2360,1,functions,File.ReadAllBytes(Path.Combine(root,"wubu","2360.lua"))))
        };
    });

    internal static ProjectedFiveAttributes ProjectTestAttributes(int actualLevel,int actualRoute)
    {
        if(actualLevel!=1||actualRoute!=0)throw new NotSupportedException("blade_root_actual_level_route");
        // FromOriginal is the existing known scalar constructor, not provenance
        // for these values: every base/cap/modifier here is the named NEW policy.
        KnownSourceInt K(int value)=>KnownSourceInt.FromOriginal(value);
        OriginalBaseStat Stat()=>new(K(10),K(0),K(0),K(0));
        return PlayerBaseAttributePrefix.Project(new(K(5),K(actualLevel),K(actualRoute),K(0),K(0),
            Stat(),Stat(),Stat(),Stat(),Stat()),Table.Value);
    }

    internal static BladeRootCombatTrace Resolve(int sourceSkillId,int displaySkillId,int level,
        int actualPlayerLevel,int actualPlayerRoute,int currentHp,uint seed)=>
        Resolve(sourceSkillId,displaySkillId,level,actualPlayerLevel,actualPlayerRoute,currentHp,seed,
            MobileBladeRootEnduranceContract.StandardHealth);

    // Only the two named test policies are admitted. This changes the finite
    // HP domain/clamp, not raw factor, defense, RNG draws or original formulas.
    internal static BladeRootCombatTrace Resolve(int sourceSkillId,int displaySkillId,int level,
        int actualPlayerLevel,int actualPlayerRoute,int currentHp,uint seed,MobileBladeTargetHealthPolicy health,
        MobileDachengPassiveGrant? dachengPassive=null)
    {
        if(!MobileBladeRootEnduranceContract.IsKnownHealthPolicy(health)||level!=1||currentHp<1||currentHp>health.MaxHp||!Factors.Value.TryGetValue(sourceSkillId,out var factor)||factor.DisplaySkillId!=displaySkillId)
            throw new NotSupportedException("blade_root_known_finite_domain");
        var stats=ProjectTestAttributes(actualPlayerLevel,actualPlayerRoute);
        KnownBladeFactorInt K(int value)=>KnownBladeFactorInt.FromKnown(value);
        var raw=factor.Evaluate(new(K(stats.Strength18),K(stats.Vitalty21),K(stats.Dexterity19),K(stats.Energy20),K(stats.Observe22),K(0)));
        int accuracy=DachengAccuracy(dachengPassive);
        int rate=TrainingArithmetic.HitRate(new(accuracy,0,0,0,10,10,5,95));
        var hit=TrainingArithmetic.DrawProbability(seed,rate);
        if(!hit.Passed)return Trace(hit.NextSeed,1,null,null,"miss");
        var probability=TrainingArithmetic.DrawProbability(hit.NextSeed,raw.FactorProbability);
        if(!probability.Passed)return Trace(probability.NextSeed,2,probability,null,"factor_miss");
        // NEW direct use of the proven raw factor with identity adjustment. The
        // magic10/X100 resolver is deliberately not called with a fake attack.
        // Type0 defense operations mirror its already-proven bounded ordering;
        // Series0 is explicitly NEW neutral100, not the unknown original branch.
        var settled=SettleKnownRawFactor(raw.RawFactor,currentHp,probability.NextSeed);
        return Trace(settled.CriticalDraw.NextSeed,3,probability,settled,"hit");
        BladeRootCombatTrace Trace(uint after,int count,ProbabilityDraw? probability,BladeRootCombatSettlement? settled,string outcome)=>
            new(Contract,sourceSkillId,displaySkillId,level,actualPlayerLevel,actualPlayerRoute,stats,raw.RawFactor,raw.FactorProbability,
                rate,seed,after,count,hit,probability,settled,currentHp,settled?.HpAfter??currentHp,settled?.Damage??0,outcome)
            {DachengPassive=dachengPassive};
    }
    // Null is only the unchanged old explicit arithmetic API. New Root Store
    // callers require and freeze the source30 grant before reaching this method.
    internal static int DachengAccuracy(MobileDachengPassiveGrant? grant)
    {
        if(grant is null)return 100;
        if(!MobileDachengPassiveContract.IsGrantValid(grant))throw new InvalidDataException("dacheng_accepted_grant");
        return grant.Accuracy;
    }
    // Shared exact old Type0 settlement. The new source24 adapter supplies its
    // actually sampled X180 factor; old two-root formulas/draw order are intact.
    internal static BladeRootCombatSettlement SettleKnownRawFactor(int rawFactor,int currentHp,uint criticalSeed)
    {
        checked
        {
            int pre=Math.Max(rawFactor,1);
            int fixedDefense=4*(100-10)/100;
            int percentDefense=3*pre*100/10000;
            int applied=Math.Clamp(fixedDefense+percentDefense,0,pre);
            int after=pre-applied;
            const int series=100;
            long afterSeries=(long)after*series/100;
            var criticalAttributes=new CriticalAttributes(0,0,0,0,0,0);
            int chance=TrainingArithmetic.CriticalChance(criticalAttributes);
            var critical=TrainingArithmetic.DrawProbability(criticalSeed,chance);
            int bonus=critical.Passed?TrainingArithmetic.CriticalDamageBonus(criticalAttributes):0;
            long afterCritical=critical.Passed?afterSeries*(100+bonus)/100:afterSeries;
            int destiny=TrainingArithmetic.DestinyPerThousand(new(0,0));
            long final=Math.Max(afterCritical*destiny/1000,1L);
            int damage=(int)Math.Min(final,currentHp);
            return new BladeRootCombatSettlement(pre,fixedDefense,percentDefense,applied,after,series,chance,
                critical,bonus,destiny,damage,currentHp,currentHp-damage);
        }
    }

}

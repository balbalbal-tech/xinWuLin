namespace Jianxia2.Shared;

// NEW isolated root-only combat test. This is not original GS magic12 dispatch,
// child-skill execution, original global RNG ownership, or a skill-learning grant.
public static class MobileBladeRootCombatContract
{
    public const string RuntimeMode="new-mobile-blade-root-combat-25-8-v1";
    public const string PolicyId="new-blade-gs2359-2360-root-combat-v1";
    public const int ActionCatalogVersion=46;
    public const string CatalogFreshError="blade_root_catalog18_requires_new_fresh_save";
    public const string TumoDefinitionId="gs2359-mobile1038-l1-root-combat-v1";
    public const string WubuDefinitionId="gs2360-mobile11027-l1-root-combat-v1";
    public const string ZhanmoDefinitionId="gs24-mobile11036-l1-root-combat-v1";
    public const string RanmuDefinitionId="gs27-mobile11037-l1-root-combat-v1";
    public const string FengmoDefinitionId="gs25-mobile11040-l1-root-combat-v1";
    public const string WuchangDefinitionId="gs28-mobile11041-l1-root-combat-v1";
    public const string DamoDefinitionId="gs31-mobile11038-l1-root-combat-v1";
    public const string LuohanDefinitionId="gs35-mobile11069-l1-root-combat-v1";
    public const string JiayeDefinitionId="gs36-mobile11070-l1-root-combat-v1";
    public const string WeituoDefinitionId="gs38-mobile11072-l1-root-combat-v1";
    public const string WenshuDefinitionId="gs39-mobile11073-l1-root-combat-v1";
    public const string DaxumiDefinitionId="gs41-mobile11075-l1-root-combat-v1";
    public const string FuhuDefinitionId="gs46-mobile11046-l1-root-combat-v1";
    public const string FirstImpactLethalSkip="first-impact-lethal";
    public static readonly MobileBladeFollowupDefinition DamoFollowup=new(172,1,18,"NEW-damo172-after-first-impact-core18-v1");
    public static readonly MobileBladeFollowupDefinition WuchangFollowup=new(1910,1,11,"NEW-wuchang1910-after-first-impact-core11-v1");
    public static int ExpectedImpactCount(MobileBladeActionDefinition? definition)=>
        !IsDefinitionShapeValid(definition)?0:MobilePlayerRootBatch2Contract.IsWuyingThree(definition!.DefinitionId)?3:MobileAggregatedQiRecoveryContract.IsLieyangFamily(definition!.DefinitionId)?2:MobileQiongtuRootContract.IsQiongtu(definition!.DefinitionId)||definition!.Followup is not null?2:1;
    public static bool MatchesImpactOrdinal(MobileBladeActionDefinition? definition,int ordinal)=>
        ordinal>=1&&ordinal<=ExpectedImpactCount(definition);
    public static bool IsImpactPlanComplete(MobileBladeActionDefinition? definition,int consumed,bool firstImpactLethalSkip)
    {
        if(MobileQiongtuRootContract.IsQiongtu(definition?.DefinitionId))return consumed is 1 or 2;
        int count=ExpectedImpactCount(definition);
        return count>0&&(firstImpactLethalSkip?(count==2&&consumed==1||count==3&&consumed is 1 or 2):consumed==count);
    }
    internal static bool HasImpactOrdinalAndSkip(MobileBladeRootImpactWitness w)
    {
        if(MobileQiongtuRootContract.IsQiongtu(w.DefinitionId))
            return (w.Ordinal is 1 or 2)&&
                (w.Ordinal==2?w.FollowupSkipReason is null:
                    w.FollowupSkipReason is null&&w.HpAfter>0||
                    w.FollowupSkipReason==FirstImpactLethalSkip&&w.HpAfter==0||
                    w.FollowupSkipReason==MobileQiongtuSubskillContract.SkipReason&&w.HpAfter>0);
        if(MobilePlayerRootBatch2Contract.IsWuyingThree(w.DefinitionId))
            return w.Ordinal is >=1 and <=3&&
                (w.FollowupSkipReason is null||w.Ordinal<3&&w.HpAfter==0&&w.FollowupSkipReason==MobilePlayerRootBatch2Contract.LethalSkip)&&
                (w.HpAfter!=0||w.Ordinal==3||w.FollowupSkipReason==MobilePlayerRootBatch2Contract.LethalSkip);
        if(MobileAggregatedQiRecoveryContract.IsLieyangFamily(w.DefinitionId))
            return w.Ordinal is 1 or 2&&(w.FollowupSkipReason is null||w.Ordinal==1&&w.HpAfter==0&&w.FollowupSkipReason==MobileAggregatedQiRootContract.LethalSkip)&&
                (w.Ordinal!=1||w.HpAfter!=0||w.FollowupSkipReason==MobileAggregatedQiRootContract.LethalSkip);
        bool followup=MobileBladeRootAdmissionShapes.HasFollowup(w.DefinitionId);
        return (MobileBladeRootAdmissionShapes.ContainsDefinitionId(w.DefinitionId)||w.DefinitionId==MobileBladeBasicAttackContract.DefinitionId||w.DefinitionId==MobileBladeBladeBasicAttackContract.DefinitionId||w.DefinitionId==MobileBladeGloveBasicAttackContract.DefinitionId||w.DefinitionId==MobileBladeStaffBasicAttackContract.DefinitionId)&&
            (followup?w.Ordinal is 1 or 2:w.Ordinal==1)&&
            (w.FollowupSkipReason is null||followup&&w.Ordinal==1&&
                w.FollowupSkipReason==FirstImpactLethalSkip&&w.HpAfter==0)&&
            // A lethal first impact must explicitly terminate its closed plan.
            (!followup||w.Ordinal!=1||w.HpAfter!=0||w.FollowupSkipReason==FirstImpactLethalSkip);
    }
    public static bool IsLethalPlanSkip(MobileBladeRootImpactWitness witness)=>
        witness.FollowupSkipReason==FirstImpactLethalSkip||
        MobileQiongtuRootContract.IsQiongtu(witness.DefinitionId)&&witness.FollowupSkipReason==FirstImpactLethalSkip||
        MobileAggregatedQiRecoveryContract.IsLieyangFamily(witness.DefinitionId)&&witness.FollowupSkipReason==MobileAggregatedQiRootContract.LethalSkip||
        MobilePlayerRootBatch2Contract.IsWuyingThree(witness.DefinitionId)&&witness.FollowupSkipReason==MobilePlayerRootBatch2Contract.LethalSkip;
    public const string RulesId="NEW-blade-root-five10-Type0-neutral-Series0-v1";
    public const uint TargetUid=28732;
    public static bool IsDefinitionShapeValid(MobileBladeActionDefinition? d)=>MobileBladeRootAdmissionShapes.MatchesDefinition(d)||d?.AggregatedQiCost is null&&MobileBladeBasicAttackContract.IsOrdinaryDefinitionShapeValid(d);
    public static bool IsCatalogShapeValid(IReadOnlyList<MobileBladeActionDefinition>? values)=>MobileBladeRootAdmissionShapes.MatchesCatalog(values);
    public static bool IsWitnessShapeValid(MobileBladeRootImpactWitness? w)=>w is not null&&w.TargetUid==TargetUid&&HasWitnessValues(w);
    internal static bool HasWitnessValues(MobileBladeRootImpactWitness? w)=>w is not null&&
        w.CastSerial>0&&w.CastInstance>0&&HasImpactOrdinalAndSkip(w)&&
        w.TargetCreationGeneration>0&&
        w.TargetHealth is null&&w.MaximumHp==144&&w.HpBefore is >0 and <=144&&w.HpAfter>=0&&w.HpAfter<=w.HpBefore&&
        w.Damage==w.HpBefore-w.HpAfter&&w.AttackResult is 1 or 2&&
        (w.AttackResult!=1||w.Damage==0);
}

// One-shot NEW witness on the existing2961 channel for the original176, which
// carries no cast serial. The surrounding state binds current character,
// generation, movement-session/scope and monotonic StateSequence. Only the
// captured accepted root may consume it; catalog/state refresh is not authority.
public sealed record MobileBladeRootImpactWitness
{
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public RegisteredTargetRef? RegisteredTarget {get;init;}

    public uint CastSerial{get;init;}
    public ulong CastInstance{get;init;}
    public string DefinitionId{get;init;}="";
    public uint TargetUid{get;init;}
    public long TargetCreationGeneration{get;init;}
    public int Ordinal{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? FollowupSkipReason{get;init;}
    public int AttackResult{get;init;}
    public long Damage{get;init;}
    public long HpBefore{get;init;}
    public long HpAfter{get;init;}
    public long MaximumHp{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public MobileBladeTargetHealthPolicy? TargetHealth{get;init;}
}

namespace Jianxia2.Shared;

// NEW test health policy. This is neither original source1183 HP nor an extra
// damage multiplier. Old single-root and Field29 contracts retain exact144.
public sealed record MobileBladeTargetHealthPolicy(string Id,int Version,int BaseHp,int Multiplier,int MaxHp);
public static class MobileBladeRootEnduranceContract
{
    public const string RuntimeMode="new-mobile-blade-root-endurance-25-8-v1";
    public const string PolicyId="new-blade-root-endurance1440-v1";
    public const int ActionCatalogVersion=MobileBladeRootCombatContract.ActionCatalogVersion;
    public const uint TargetUid=28732;
    public static readonly MobileBladeTargetHealthPolicy StandardHealth=new("NEW-single28732-test144-v1",1,144,1,144);
    public static readonly MobileBladeTargetHealthPolicy TargetHealth=new("NEW-single28732-test144x10-v1",1,144,10,1440);
    public static bool IsTargetHealthValid(MobileBladeTargetHealthPolicy? value)=>value==TargetHealth;
    public static bool IsKnownHealthPolicy(MobileBladeTargetHealthPolicy? value)=>value==StandardHealth||value==TargetHealth;
    public static bool IsCatalogShapeValid(IReadOnlyList<MobileBladeActionDefinition>? values)=>MobileBladeRootCombatContract.IsCatalogShapeValid(values);
    public static bool IsWitnessShapeValid(MobileBladeRootImpactWitness? w)=>w is not null&&w.TargetUid==TargetUid&&
        w.CastSerial>0&&w.CastInstance>0&&w.DefinitionId is MobileBladeRootCombatContract.TumoDefinitionId or MobileBladeRootCombatContract.WubuDefinitionId or MobileBladeRootCombatContract.ZhanmoDefinitionId or MobileBladeRootCombatContract.RanmuDefinitionId&&
        w.TargetCreationGeneration>0&&w.Ordinal==1&&IsTargetHealthValid(w.TargetHealth)&&w.MaximumHp==TargetHealth.MaxHp&&
        w.HpBefore>0&&w.HpBefore<=TargetHealth.MaxHp&&w.HpAfter>=0&&w.HpAfter<=w.HpBefore&&
        w.Damage==w.HpBefore-w.HpAfter&&w.AttackResult is 1 or 2&&(w.AttackResult!=1||w.Damage==0);
}

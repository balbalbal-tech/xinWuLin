namespace Jianxia2.Shared;

// NEW menu25 convenience placement, not original spawn coordinates or AI.
// The old save marker, definition digests and exact1440 health policy are retained.
public static class MobileBladeEnduranceCampContract
{
    public const string PolicyId="NEW-menu25-near-portal-passive-camp-v1";
    public const int CampTargets=10,MaximumTargets=11;
    public static readonly IReadOnlyList<MobileOrdinaryDefinition> TargetCatalog=Array.AsReadOnly(new MobileOrdinaryDefinition[]{
        new(8,28733,1183,4058,"无赖",62f,0,7f,0,0,0),
        new(8,28734,1183,4058,"无赖",63f,0,11f,0,0,0),
        new(8,28735,1183,4058,"无赖",70f,0,12f,0,0,0),
        new(8,28736,1183,4058,"无赖",66f,0,14f,0,0,0),
        new(8,28742,1183,4058,"无赖",59f,0,11f,0,0,0),
        new(8,28743,1183,4058,"无赖",70f,0,16f,0,0,0),
        new(8,28744,1183,4058,"无赖",62f,0,15f,0,0,0),
        new(8,28745,1183,4058,"无赖",57f,0,7f,0,0,0),
        new(8,28746,1183,4058,"无赖",66f,0,18f,0,0,0),
        new(8,28747,1183,4058,"无赖",58f,0,15f,0,0,0),
    });
    public static bool IsCampTarget(uint uid)=>TargetCatalog.Any(d=>d.SpawnId==uid);
    public static bool IsTarget(uint uid)=>uid==MobileBladeRootEnduranceContract.TargetUid||IsCampTarget(uid);
    public static bool IsTargetsShapeValid(IReadOnlyList<MobileBladeRootFieldTarget>? values)=>values is not null&&values.Count<=MaximumTargets&&
        values.All(t=>t is not null&&IsTarget(t.Uid)&&t.CreationGeneration>0)&&
        values.Select(t=>t.Uid).SequenceEqual(values.Select(t=>t.Uid).Distinct().OrderBy(uid=>uid));
    public static bool IsWitnessShapeValid(MobileBladeRootImpactWitness? w)=>w is not null&&IsTarget(w.TargetUid)&&
        w.CastSerial>0&&w.CastInstance>0&&MobileBladeRootCombatContract.HasImpactOrdinalAndSkip(w)&&
        w.TargetCreationGeneration>0&&MobileBladeRootEnduranceContract.IsTargetHealthValid(w.TargetHealth)&&w.MaximumHp==1440&&
        w.HpBefore>0&&w.HpBefore<=1440&&w.HpAfter>=0&&w.HpAfter<=w.HpBefore&&
        w.Damage==w.HpBefore-w.HpAfter&&w.AttackResult is 1 or 2&&(w.AttackResult!=1||w.Damage==0);
}

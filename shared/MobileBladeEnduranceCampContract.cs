namespace Jianxia2.Shared;

// NEW menu25 convenience placement, not original spawn coordinates or AI.
// The old save marker, definition digests and exact1440 health policy are retained.
public static class MobileBladeEnduranceCampContract
{
    public const string PolicyId="NEW-menu25-near-portal-passive-camp-v2";
    public const int CatalogVersion=2;
    public const int CampTargets=28,MaximumTargets=29;
    public static readonly IReadOnlyList<MobileOrdinaryDefinition> TargetCatalog=Array.AsReadOnly(new MobileOrdinaryDefinition[]{
        new(8,28733,1183,4058,"无赖",63.5f,0,11.5f,0,0,0),
        new(8,28734,1183,4058,"无赖",59.5f,0,7.5f,0,0,0),
        new(8,28735,1183,4058,"无赖",69.0f,0,13.0f,0,0,0),
        new(8,28736,1183,4058,"无赖",65.0f,0,17.0f,0,0,0),
        new(8,28742,1183,4058,"无赖",59.5f,0,15.5f,0,0,0),
        new(8,28743,1183,4058,"无赖",70.5f,0,18.5f,0,0,0),
        new(8,28744,1183,4058,"无赖",55.5f,0,11.5f,0,0,0),
        new(8,28745,1183,4058,"无赖",54.0f,0,6.0f,0,0,0),
        new(8,28746,1183,4058,"无赖",65.5f,0,22.5f,0,0,0),
        new(8,28747,1183,4058,"无赖",60.0f,0,21.0f,0,0,0),
        new(8,28748,1183,4058,"无赖",54.0f,0,17.0f,0,0,0),
        new(8,28782,1183,4058,"无赖",71.0f,0,24.0f,0,0,0),
        new(8,28783,1183,4058,"无赖",50.0f,0,11.0f,0,0,0),
        new(8,28784,1183,4058,"无赖",48.5f,0,5.5f,0,0,0),
        new(8,28785,1183,4058,"无赖",66.0f,0,28.0f,0,0,0),
        new(8,28787,1183,4058,"无赖",55.5f,0,24.0f,0,0,0),
        new(8,28788,1183,4058,"无赖",60.5f,0,26.5f,0,0,0),
        new(8,28789,1183,4058,"无赖",49.5f,0,20.0f,0,0,0),
        new(8,28790,1183,4058,"无赖",71.5f,0,29.5f,0,0,0),
        new(8,28791,1183,4058,"无赖",46.5f,0,15.5f,0,0,0),
        new(8,28817,1183,4058,"无赖",44.0f,0,8.5f,0,0,0),
        new(8,28818,1183,4058,"无赖",50.0f,0,25.5f,0,0,0),
        new(8,28819,1183,4058,"无赖",56.0f,0,29.5f,0,0,0),
        new(8,28820,1183,4058,"无赖",66.0f,0,33.5f,0,0,0),
        new(8,28821,1183,4058,"无赖",60.5f,0,32.5f,0,0,0),
        new(8,28824,1183,4058,"无赖",44.0f,0,20.5f,0,0,0),
        new(8,28825,1183,4058,"无赖",38.5f,0,8.0f,0,0,0),
        new(8,28826,1183,4058,"无赖",41.0f,0,14.5f,0,0,0),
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

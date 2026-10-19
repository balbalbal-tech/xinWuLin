namespace Jianxia2.Shared;

// Explicit NEW server-UTC cooldowns. Original GS interval ordering informed the
// seven test tiers, but no source interval-to-time conversion is claimed.
public sealed record MobileBladeCooldownPolicy(string PolicyId,int Version,int DurationMs);
public sealed record MobileBladeCooldownState(string DefinitionId,long ReadyAtMs);

public static class MobileBladeCooldownContract
{
    public const string PolicyId="NEW-blade-seven-cooldown-utc-ms-v1";
    public const int Version=1;
    public const string CooldownError="blade_root_cooldown";
    public const string ClockRollbackError="blade_root_clock_rollback";
    public static readonly string CanonicalRules=PolicyId+"|version1|accepted-server-UTC-ms|"+
        "per-full-definition|same-operation-replay-first|failed-no-charge|cancel-retains-deadline|followup-no-reset|"+
        "cold-absolute-deadline|UTC-backward-extends|before-max-accepted-reject-new|UTC-forward-and-downtime-count|"+
        "no-persisted-monotonic-ticks|client-countdown-is-prediction-only|"+MobileBladeRootAdmissionShapes.CooldownCanonicalRows;
    public static MobileBladeCooldownPolicy? ForDefinitionId(string? id)=>id==MobileBladeStaffBasicAttackContract.DefinitionId?MobileBladeStaffBasicAttackContract.Cooldown:id==MobileBladeGloveBasicAttackContract.DefinitionId?MobileBladeGloveBasicAttackContract.Cooldown:id==MobileBladeBladeBasicAttackContract.DefinitionId?MobileBladeBladeBasicAttackContract.Cooldown:id==MobileBladeBasicAttackContract.DefinitionId?MobileBladeBasicAttackContract.Cooldown:MobileBladeRootAdmissionShapes.CooldownFor(id);
    public static bool IsPolicyValid(string? id,MobileBladeCooldownPolicy? policy)=>
        ForDefinitionId(id) is{} expected&&policy==expected;
    public static bool IsSnapshotValid(IReadOnlyList<MobileBladeActionDefinition>? definitions,
        IReadOnlyList<MobileBladeCooldownState>? values,bool? clockValid,long serverTimeMs)
    {
        if(serverTimeMs<0||clockValid is null||definitions is null||!MobileBladeRootCombatContract.IsCatalogShapeValid(definitions)||
            values is null||values.Count!=definitions.Count)return false;
        for(int i=0;i<values.Count;i++)
        {
            var row=values[i];var definition=definitions[i];
            if(row is null||row.DefinitionId!=definition.DefinitionId||row.ReadyAtMs<0||
                clockValid==true&&row.ReadyAtMs>serverTimeMs&&row.ReadyAtMs-serverTimeMs>definition.Cooldown!.DurationMs)return false;
        }
        return true;
    }
    public static long RemainingMilliseconds(MobileBladeCooldownState value,long serverTimeMs)=>
        value.ReadyAtMs>serverTimeMs?value.ReadyAtMs-serverTimeMs:0;
}

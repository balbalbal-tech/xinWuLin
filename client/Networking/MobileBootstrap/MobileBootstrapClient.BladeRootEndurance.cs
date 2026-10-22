using Jianxia2.Shared;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    // NEW isolated test health policy. The ordinary wire HP/rendering paths are
    // unchanged; only this negotiated root may consume an exact1440 witness.
    public bool EnableBladeRootEndurance { get; }
    private bool _bladeRootEnduranceAccepted, _bladeRootEnduranceCampAccepted;
    private bool BladeRootEnduranceCampAdmitted => EnableBladeRootEndurance && _bladeRootEnduranceCampAccepted;
    public bool CanUseBladeRootEnduranceCamp => BladeRootEnduranceCampAdmitted && CanUseBladeRootEndurance;
    private bool BladeRootEnduranceAdmitted => EnableBladeRootEndurance && _bladeRootEnduranceAccepted;
    public bool CanUseBladeRootEndurance => BladeRootEnduranceAdmitted && CanUseBladePresentation;
    public MobileTumoDemoState? BladeRootEnduranceState => EnableBladeRootEndurance ? _tumoState : null;
    public string BladeRootEnduranceError => EnableBladeRootEndurance ? TumoError : "";
    public bool BladeRootEndurancePending => EnableBladeRootEndurance && TumoPending;
    public IReadOnlyList<MobileTumoDemoEvent> BladeRootEnduranceEvents => EnableBladeRootEndurance ? TumoDemoEvents : Array.Empty<MobileTumoDemoEvent>();
    public bool CurrentBladeRootEnduranceEvent(MobileTumoDemoEvent receipt) => CanUseBladeRootEndurance && CurrentBladeRootCombatEvent(receipt);
    public bool RequestBladeRootEnduranceState() => CanUseBladeRootEndurance && RequestTumoState();
    public bool IsBladeRootEnduranceTarget(New_OrdinaryObject target) => CanUseBladeRootEndurance && IsTumoTarget(target);
    public bool CanCastBladeRootEndurance(New_OrdinaryObject target, int displaySkillId) => CanUseBladeRootEndurance && CanCastTumo(target, displaySkillId);
    public bool TryCastBladeRootEndurance(New_OrdinaryObject target, int displaySkillId) => CanUseBladeRootEndurance && TryCastTumo(target, displaySkillId);

    // The old modes never acquire an unannounced health policy. This same check
    // is applied to a captured retired prefix before any witness is drained.
    private static bool TumoTargetHealthShapeValid(MobileTumoDemoState state, bool endurance,bool registered=false) => registered?state.TargetHealth==RegisteredSkillTargets.Health:endurance
        ? MobileBladeRootEnduranceContract.IsTargetHealthValid(state.TargetHealth) : state.TargetHealth is null;
}

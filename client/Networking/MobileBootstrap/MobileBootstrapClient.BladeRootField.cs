using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    public bool EnableBladeRootField { get; }
    private bool _bladeRootFieldAccepted;
    private bool BladeRootFieldAdmitted => EnableBladeRootField && _bladeRootFieldAccepted;
    private bool BladeRootMode => EnableBladeRootCombat || EnableBladeRootField || EnableBladeRootEndurance;
    private bool CanUseBladeRootPresentation => BladeRootMode && CanUseBladePresentation;
    public bool CanUseBladeRootField => BladeRootFieldAdmitted && CanUseBladePresentation;
    public MobileTumoDemoState? BladeRootFieldState => EnableBladeRootField ? _tumoState : null;
    public string BladeRootFieldError => EnableBladeRootField ? TumoError : "";
    public bool BladeRootFieldPending => EnableBladeRootField && TumoPending;
    public IReadOnlyList<MobileTumoDemoEvent> BladeRootFieldEvents => EnableBladeRootField ? TumoDemoEvents : Array.Empty<MobileTumoDemoEvent>();
    public bool CurrentBladeRootFieldEvent(MobileTumoDemoEvent receipt) => CanUseBladeRootField && CurrentBladeRootCombatEvent(receipt);
    public bool RequestBladeRootFieldState() => CanUseBladeRootField && RequestTumoState();
    public bool IsBladeRootFieldTarget(New_OrdinaryObject target) => CanUseBladeRootField && IsCurrentBladeRootFieldTarget(target);
    public bool CanCastBladeRootField(New_OrdinaryObject target, int displaySkillId) => CanUseBladeRootField && CanCastTumo(target, displaySkillId);
    public bool TryCastBladeRootField(New_OrdinaryObject target, int displaySkillId) => CanUseBladeRootField && TryCastTumo(target, displaySkillId);

    private sealed record BladeFieldBinding(New_OrdinaryObject Entry, object Creation, int Refresh, long Generation);
    private Dictionary<uint, BladeFieldBinding> _bladeFieldTargets = [];
    // At most the29 configured identities. Keep this generation/creation history
    // even when a current directory row disappears, until the entire scope retires.
    private readonly Dictionary<uint, BladeFieldBinding> _bladeFieldHistory = [];
    private bool UsesBladeRootTargetDirectory => EnableRegisteredSkillTargets || EnableBladeRootField || BladeRootEnduranceCampAdmitted;
    private bool IsCurrentBladeRootFieldTarget(New_OrdinaryObject target) => (CanUseBladeRootField || CanUseBladeRootEnduranceCamp || EnableRegisteredSkillTargets&&CanUseBladeRootEndurance) &&
        EnteredMap?.InstanceGuid.MapId == 8 && OrdinaryScope is { } scope && scope.Current(target) &&
        scope.AllowsCreature(target.Guid) && target.Guid == ObjGuid.Create(target.Guid.Uid, 10) &&
        _bladeFieldTargets.TryGetValue(target.Guid.Uid, out var bound) && ReferenceEquals(bound.Entry, target) &&
        ReferenceEquals(bound.Creation, target.CreationIdentity) && bound.Refresh == target.RefreshCount &&
        !target.Snapshot().Body.Unit.IsDead && scope.Project(target).Asset == OrdinaryAssetContract.Creature1183 &&
        (!BladeRootEnduranceCampAdmitted || scope.AllowBladeEnduranceCamp && scope.Project(target).MaximumHealth64 == MobileBladeRootEnduranceContract.TargetHealth.MaxHp);
    private long TumoTargetGeneration(New_OrdinaryObject target) => UsesBladeRootTargetDirectory
        ? _bladeFieldTargets[target.Guid.Uid].Generation : _tumoState!.TargetCreationGeneration;
    private bool BladeRootWitnessShapeValid(MobileBladeRootImpactWitness witness) => EnableRegisteredSkillTargets?RegisteredSkillTargets.Witness(witness,_tumoRoot?.Definition):BladeRootEnduranceCampAdmitted
        ? MobileBladeEnduranceCampContract.IsWitnessShapeValid(witness) : EnableBladeRootEndurance
        ? MobileBladeRootEnduranceContract.IsWitnessShapeValid(witness) : EnableBladeRootField
        ? MobileBladeRootFieldContract.IsWitnessShapeValid(witness) : MobileBladeRootCombatContract.IsWitnessShapeValid(witness);
    private bool TumoTargetStateShapeValid(MobileTumoDemoState state) => (!EnableRegisteredSkillTargets||_registeredTargetHealth is not null&&state.RegisteredTargets is{} rr&&rr.All(r=>r.HealthDomainId==_registeredTargetHealth.DomainId))&&TumoTargetStateShapeValid(state, EnableBladeRootField, BladeRootEnduranceCampAdmitted,EnableRegisteredSkillTargets);
    private static bool TumoTargetStateShapeValid(MobileTumoDemoState state, bool field, bool camp = false,bool registered=false) => registered?RegisteredSkillTargets.Roster(state):state.RegisteredTargets is not null?false:camp
        ? state.TargetUid == MobileTumoDemoContract.TargetUid && (!state.TargetKnown || state.MapId == 8 && state.TargetCreationGeneration > 0) &&
            MobileBladeEnduranceCampContract.IsTargetsShapeValid(state.Targets) && (state.MapId == 8 || state.Targets!.Length == 0) &&
            (state.TargetKnown ? state.Targets!.Any(t => t.Uid == state.TargetUid && t.CreationGeneration == state.TargetCreationGeneration) : !state.Targets!.Any(t => t.Uid == state.TargetUid))
        : field
        ? state.TargetUid == 0 && !state.TargetKnown && state.TargetCreationGeneration == 0 &&
            MobileBladeRootFieldContract.IsTargetsShapeValid(state.Targets) && (state.MapId == 8 || state.Targets!.Length == 0)
        : state.Targets is null && state.TargetUid == MobileTumoDemoContract.TargetUid &&
            (!state.TargetKnown || state.MapId == 8 && state.TargetCreationGeneration > 0);

    private Dictionary<uint, BladeFieldBinding> BindBladeRootFieldTargets(MobileTumoDemoState state)
    {
        var next = new Dictionary<uint, BladeFieldBinding>();
        foreach (var row in state.Targets!)
        {
            var guid = ObjGuid.Create(row.Uid, 10);
            if(EnableRegisteredSkillTargets&&(state.RegisteredTargets?.SingleOrDefault(r=>r.Uid==row.Uid) is not{} rr||rr.WorldInstance!=EnteredMap!.InstanceGuid.Raw||rr.CreationGeneration!=row.CreationGeneration))throw new InvalidDataException("registered_target_roster_binding");
            if (OrdinaryScope is not { } scope || scope.Registry.FindController(guid) is not { } entry ||
                !scope.Current(entry) || !scope.AllowsCreature(guid) || entry.Snapshot().Body.Unit.IsDead ||
                scope.Project(entry).Asset != OrdinaryAssetContract.Creature1183 ||
                BladeRootEnduranceCampAdmitted && (!scope.AllowBladeEnduranceCamp || scope.Project(entry).MaximumHealth64 != MobileBladeRootEnduranceContract.TargetHealth.MaxHp))
                throw new InvalidDataException("mobile_blade_root_field_target_not_created");
            if (_bladeFieldHistory.TryGetValue(row.Uid, out var previous) &&
                (ReferenceEquals(previous.Entry, entry) && ReferenceEquals(previous.Creation, entry.CreationIdentity)
                    ? row.CreationGeneration != previous.Generation : row.CreationGeneration <= previous.Generation))
                throw new InvalidDataException("mobile_blade_root_field_target_generation");
            next.Add(row.Uid, new(entry, entry.CreationIdentity, entry.RefreshCount, row.CreationGeneration));
        }
        return next;
    }
    private void CommitBladeRootFieldTargets(Dictionary<uint, BladeFieldBinding> next)
    {
        foreach (var pair in next) _bladeFieldHistory[pair.Key] = pair.Value;
        _bladeFieldTargets = next;
        // No held root is changed here. An own lethal witness can accompany a
        // directory that has already removed that root's now-dead target.
    }
    private void ResetBladeRootFieldTargets() { _bladeFieldTargets.Clear(); _bladeFieldHistory.Clear(); }
}

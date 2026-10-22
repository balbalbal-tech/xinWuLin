using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    public bool EnableBladeRootCombat { get; }
    private bool _bladeRootCombatAccepted, _bladeRootImpactInvalidated, _bladeRootFirstImpactLethalSkip;
    private int _bladeRootImpactsConsumed;
    private MobileBladeRootImpactWitness? _bladeRootWitness;
    public bool CanUseBladeRootCombat => EnableBladeRootCombat && CanUseBladePresentation;
    public MobileTumoDemoState? BladeRootCombatState => EnableBladeRootCombat ? _tumoState : null;
    public string BladeRootCombatError => EnableBladeRootCombat ? TumoError : "";
    public bool BladeRootCombatPending => EnableBladeRootCombat && TumoPending;
    public IReadOnlyList<MobileTumoDemoEvent> BladeRootCombatEvents => EnableBladeRootCombat ? TumoDemoEvents : Array.Empty<MobileTumoDemoEvent>();
    public bool RequestBladeRootCombatState() => CanUseBladeRootCombat && RequestTumoState();
    public bool IsBladeRootCombatTarget(New_OrdinaryObject target) => CanUseBladeRootCombat && IsTumoTarget(target);
    public bool CanCastBladeRootCombat(New_OrdinaryObject target, int displaySkillId) => CanUseBladeRootCombat && CanCastTumo(target, displaySkillId);
    public bool TryCastBladeRootCombat(New_OrdinaryObject target, int displaySkillId) => CanUseBladeRootCombat && TryCastTumo(target, displaySkillId);

    // Original176 has no serial. Each NEW ordinal witness binds all six wire
    // fields to the already accepted188/195 root; neither HP deltas nor a timer
    // authorize an impact. The surrounding2961 is monotonic and owner-validated.
    private void ObserveBladeRootImpactState(MobileTumoDemoState state)
    {
        if (state.RootImpact is not { } witness) return;
        if (!CanUseBladeRootPresentation || !BladeRootWitnessShapeValid(witness) ||
            !TumoImpactStageValid(_tumoRoot?.Definition, _tumoStage) || _bladeRootFirstImpactLethalSkip || _bladeRootImpactInvalidated || _bladeRootWitness is not null ||
            _tumoRoot is not { Instance: > 0 } root || !state.Saved ||
            witness.Ordinal != _bladeRootImpactsConsumed + 1 || !MobileBladeRootCombatContract.MatchesImpactOrdinal(root.Definition, witness.Ordinal) ||
            state.PendingCastSerial != root.Serial || state.PendingCastInstance != root.Instance ||
            state.PendingDefinitionId != root.Definition.DefinitionId ||
            witness.CastSerial != root.Serial || witness.CastInstance != root.Instance ||
            witness.DefinitionId != root.Definition.DefinitionId || witness.TargetUid != root.Target.Guid.Uid ||
            witness.RegisteredTarget!=root.RegisteredTarget||witness.TargetCreationGeneration != root.TargetGeneration || !CurrentBladeRootTarget(root))
            throw new InvalidDataException("mobile_blade_root_impact_witness");
        _bladeRootWitness = witness;
        // TargetKnown/Available can already be false after this root's own lethal
        // settlement. The held current creation, not the input predicate, owns it.
    }

    private bool CurrentBladeRootTarget(TumoRoot root) => root.Epoch == ScopeEpoch &&
        ReferenceEquals(root.Scope, OrdinaryScope) && ReferenceEquals(root.Hero, Presentation.Hero) &&
        root.Scope.Current(root.Target) && ReferenceEquals(root.Target.CreationIdentity, root.TargetCreation) &&
        root.Target.RefreshCount == root.TargetRefresh;

    private void ReceiveBladeRootHurt(MobileUnitHurt hurt)
    {
        if (!CanUseBladeRootPresentation || !TumoImpactStageValid(_tumoRoot?.Definition, _tumoStage) || _bladeRootFirstImpactLethalSkip || _bladeRootImpactInvalidated ||
            _tumoRoot is not { Instance: > 0 } root || _bladeRootWitness is not { } witness ||
            witness.Ordinal != _bladeRootImpactsConsumed + 1 || !MobileBladeRootCombatContract.MatchesImpactOrdinal(root.Definition, witness.Ordinal) ||
            !CurrentBladeRootTarget(root) || hurt.Attacker != HeroGuid || hurt.Target != root.Target.Guid ||
            hurt.SpellId != root.Definition.DisplaySkillId || hurt.AttackResult != witness.AttackResult ||
            hurt.Damage != witness.Damage || hurt.FinalHp != witness.HpAfter)
            throw new InvalidDataException("mobile_blade_root_hurt_without_witness");
        _bladeRootWitness = null; _bladeRootImpactsConsumed = witness.Ordinal; // Zero and dodge also consume exactly once.
        _bladeRootFirstImpactLethalSkip = MobileBladeRootCombatContract.IsLethalPlanSkip(witness);
        AddTumoEvent(MobileTumoDemoEventKind.Hurt, root, default, default, 0, hurt: hurt, impactOrdinal: witness.Ordinal);
        // No HP continuity assumption: original regeneration/85 may occur between impacts.
        // No HP/death write. Original85/171 remain their independent authorities.
    }

    private void ObserveBladeRootCombatLifecycle(MobilePacket packet)
    {
        if (!CanUseBladeRootPresentation || _tumoRoot is not { } root || packet.Opcode is not (82 or 83)) return;
        var guid = new PacketReader(packet.Payload).Guid();
        if (guid != root.Target.Guid && guid != HeroGuid) return;
        _bladeRootWitness = null; _bladeRootImpactInvalidated = true;
        // Keep only the held root identity for matching197. No new entry can
        // inherit its impact. Ordinary82/83 still performs the actual lifecycle.
    }

    public bool CurrentBladeRootCombatEvent(MobileTumoDemoEvent receipt) => CanUseBladeRootPresentation &&
        receipt.RootCombat && receipt.Kind == MobileTumoDemoEventKind.Hurt && MobileBladeRootCombatContract.MatchesImpactOrdinal(receipt.Definition, receipt.ImpactOrdinal) &&
        _tumoEvents.Any(e => ReferenceEquals(e, receipt)) && receipt.ScopeEpoch == ScopeEpoch &&
        Presentation.Hero is { } hero && hero.Guid == receipt.CasterGuid && ReferenceEquals(hero, receipt.CasterCreation) &&
        OrdinaryScope is { } scope && scope.Current(receipt.Target) &&
        ReferenceEquals(receipt.Target.CreationIdentity, receipt.TargetCreation) && receipt.Target.RefreshCount == receipt.TargetRefreshCount;

    private void ResetBladeRootImpact()
    { _bladeRootWitness = null; _bladeRootImpactsConsumed = 0; _bladeRootFirstImpactLethalSkip = false; _bladeRootImpactInvalidated = false; }
}

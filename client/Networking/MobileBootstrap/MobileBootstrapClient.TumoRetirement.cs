using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    // One admitted old owner/root only. Never retain a live inventory or registry.
    private sealed record TumoRetiredPrefix(long Connection, long Epoch, ObjGuid Hero, int Map,
        string? Request, int Generation, string Session, uint Serial, ulong Instance, ObjGuid Target, MobileBladeActionDefinition? Definition)
    {
        public BladeGasSupplyPending? GasSupply { get; init; }
        public bool RegisteredTargets {get;init;}
        public RegisteredTargetRef? RegisteredTarget {get;init;}
        public bool RootCombat { get; init; }
        public int RootCatalogVersion { get; init; }
        public string? SkillCostIdentity { get; init; }
        public bool BasicAttackAccepted { get; init; }
        public bool BladeBasicAttackAccepted { get; init; }
        public bool GloveBasicAttackAccepted { get; init; }
        public bool StaffBasicAttackAccepted { get; init; }
        public bool RootField { get; init; }
        public bool RootEndurance { get; init; }
        public bool EnduranceCamp { get; init; }
        public long TargetGeneration { get; init; }
        public int Stage { get; init; }
        public int ImpactsConsumed { get; init; }
        public bool FirstImpactLethalSkip { get; init; }
        public bool ImpactInvalidated { get; init; }
        public bool Ended { get; init; }
        public MobileBladeRootImpactWitness? Witness { get; init; }
    }
    private TumoRetiredPrefix? _tumoRetiredPrefix;
    private bool TumoRetiredPrefixCurrent => _tumoRetiredPrefix is { } held && Phase == MobileBootstrapPhase.Leaving &&
        held.Connection == ConnectionGeneration && held.Epoch + 1 == ScopeEpoch && _worldOwner is null &&
        (!held.RootCombat || held.SkillCostIdentity == _acceptedSkillCostIdentity && held.SkillCostIdentity == MobileSkillCostDomains.SourceDigest);
    private TumoRetiredPrefix? CaptureTumoLeavingPrefix()
    {
        if (TumoRetiredPrefixCurrent && _tumoRetiredPrefix is { } old) return old with { Epoch = ScopeEpoch };
        if (!CanUseBladePresentation || Presentation.Hero is not { } hero) return null;
        return new(ConnectionGeneration, ScopeEpoch, hero.Guid, (int)EnteredMap!.InstanceGuid.MapId, _tumoStateRequest,
            _tumoState?.Generation ?? 0, _tumoState?.MovementSession ?? "", _tumoRoot?.Serial ?? 0,
            _tumoRoot?.Instance ?? 0, _tumoRoot?.Target.Guid ?? default, _tumoRoot?.Definition)
        { RegisteredTargets=EnableRegisteredSkillTargets,RegisteredTarget=_tumoRoot?.RegisteredTarget, StaffBasicAttackAccepted = _bladeRootStaffBasicAttackAccepted, GloveBasicAttackAccepted = _bladeRootGloveBasicAttackAccepted, BladeBasicAttackAccepted = _bladeRootBladeBasicAttackAccepted, BasicAttackAccepted = _bladeRootBasicAttackAccepted, GasSupply = _bladeGasSupply, RootCombat = BladeRootMode, RootCatalogVersion = _acceptedRootCatalogVersion, SkillCostIdentity = _acceptedSkillCostIdentity, RootField = EnableBladeRootField, RootEndurance = EnableBladeRootEndurance, EnduranceCamp = BladeRootEnduranceCampAdmitted, TargetGeneration = _tumoRoot?.TargetGeneration ?? 0, Stage = _tumoStage,
            Witness = _bladeRootWitness, ImpactsConsumed = _bladeRootImpactsConsumed, FirstImpactLethalSkip = _bladeRootFirstImpactLethalSkip, ImpactInvalidated = _bladeRootImpactInvalidated };
    }
    private bool TryDrainRetiredTumoPacket(Jianxia2.Shared.Packet packet)
    {
        if (!TumoRetiredPrefixCurrent || _tumoRetiredPrefix is not { } held) return false;
        if (packet.Opcode == MobileBladeGasSupplyContract.Reply)
            return held.RootCombat && held.GasSupply is { } supply &&
                BladeGasSupplyReplyMatches(ReadControl<MobileBladeGasSupplyReply>(packet), supply);
        if (packet.Opcode == MobileTumoDemoOp.State)
        {
            var state = ReadControl<MobileTumoDemoState>(packet);
            string retiredMode=held.RootEndurance?MobileBladeRootEnduranceContract.RuntimeMode:held.RootField?MobileBladeRootFieldContract.RuntimeMode:held.RootCombat?MobileBladeRootCombatContract.RuntimeMode:"";
            if(held.RootCombat&&!(held.RegisteredTargets?RegisteredTargetSourceStateValid(state,retiredMode):MobileAggregatedQiRecoveryWireContract.MatchesState(state,retiredMode)))return false;
            bool owner = state.CharacterId == held.Hero.Uid && state.MapId == held.Map &&
                state.PolicyId == (held.RootEndurance ? MobileBladeRootEnduranceContract.PolicyId : held.RootField ? MobileBladeRootFieldContract.PolicyId : held.RootCombat ? MobileBladeRootCombatContract.PolicyId : MobileBladeActionContract.PolicyId) &&
                (held.RootCombat ? held.RootCatalogVersion > 0 && held.RootCatalogVersion == _acceptedRootCatalogVersion && state.ActionCatalogVersion == held.RootCatalogVersion : state.ActionCatalogVersion == MobileBladeActionContract.ActionCatalogVersion) &&
                (state.RequestId.Length == 0 || state.RequestId == held.Request) &&
                (held.Generation == 0 || state.Generation == held.Generation && state.MovementSession == held.Session);
            if (!owner || !TumoTargetStateShapeValid(state, held.RootField, held.EnduranceCamp,held.RegisteredTargets) || !TumoTargetHealthShapeValid(state, held.RootEndurance,held.RegisteredTargets) ||
                !(held.RootCombat ? MobileDachengPassiveContract.IsGrantValid(state.DachengPassive) : state.DachengPassive is null) ||
                !TumoBasicStateShapeValid(state, held.BasicAttackAccepted, held.BladeBasicAttackAccepted, held.GloveBasicAttackAccepted, held.StaffBasicAttackAccepted) || !TumoCooldownStateShapeValid(state, held.RootCombat) || !TumoGasStateShapeValid(state, held.RootCombat)) return false;
            if (!held.RootCombat) return state.RootImpact is null;
            if (!MobileSkillCostDomains.MatchesCatalogVersion(state.ActionCatalogVersion,state.Definitions)) return false;
            if(state.Definitions!.Any(d=>MobileGunsaoRootContract.IsGunsao(d.DefinitionId)&&!MobileGunsaoRootContract.MatchesWorldDefinition(d,held.RootEndurance)))return false;
            if(state.Definitions!.Any(d=>MobileMingjingRootContract.IsMingjing(d.DefinitionId)&&!MobileMingjingRootContract.MatchesWorldDefinition(d,held.RootEndurance)))return false;
            if(state.Definitions!.Any(d=>MobileBawangRootContract.IsBawang(d.DefinitionId)&&!MobileBawangRootContract.MatchesWorldDefinition(d,held.RootEndurance?MobileBladeRootEnduranceContract.RuntimeMode:held.RootField?MobileBladeRootFieldContract.RuntimeMode:MobileBladeRootCombatContract.RuntimeMode)))return false;
            if(state.Definitions!.Any(d=>MobileLiuheRootContract.IsLiuhe(d.DefinitionId)&&!MobileLiuheRootContract.MatchesWorldDefinition(d,held.RootEndurance?MobileBladeRootEnduranceContract.RuntimeMode:held.RootField?MobileBladeRootFieldContract.RuntimeMode:MobileBladeRootCombatContract.RuntimeMode)))return false;
            if (state.RootImpact is not { } witness) return true;
            if (held.Ended || !TumoImpactStageValid(held.Definition, held.Stage) || held.FirstImpactLethalSkip || held.ImpactInvalidated || held.Witness is not null ||
                held.Definition is not { } stateDefinition || !state.Saved || !(state.Definitions.Any(d => Equals(d, stateDefinition)) || held.BasicAttackAccepted && state.BasicAttack?.Definition == stateDefinition || held.BladeBasicAttackAccepted && state.BladeBasicAttack?.Definition == stateDefinition || held.GloveBasicAttackAccepted && state.GloveBasicAttack?.Definition == stateDefinition || held.StaffBasicAttackAccepted && state.StaffBasicAttack?.Definition == stateDefinition) ||
                witness.Ordinal != held.ImpactsConsumed + 1 || !MobileBladeRootCombatContract.MatchesImpactOrdinal(stateDefinition, witness.Ordinal) ||
                !(held.RegisteredTargets?RegisteredSkillTargets.Witness(witness,stateDefinition)&&witness.RegisteredTarget==held.RegisteredTarget:held.EnduranceCamp ? MobileBladeEnduranceCampContract.IsWitnessShapeValid(witness) : held.RootEndurance ? MobileBladeRootEnduranceContract.IsWitnessShapeValid(witness) : held.RootField ? MobileBladeRootFieldContract.IsWitnessShapeValid(witness) : MobileBladeRootCombatContract.IsWitnessShapeValid(witness)) || witness.CastSerial != held.Serial ||
                witness.CastInstance != held.Instance || witness.DefinitionId != stateDefinition.DefinitionId ||
                witness.TargetUid != held.Target.Uid || witness.TargetCreationGeneration != held.TargetGeneration ||
                state.PendingCastSerial != held.Serial || state.PendingCastInstance != held.Instance || state.PendingDefinitionId != stateDefinition.DefinitionId)
                return false;
            _tumoRetiredPrefix = held with { Witness = witness }; return true;
        }
        if (held.Serial == 0 || held.Definition is not { } definition || held.RootCombat && held.Ended) return false;
        if (packet.Opcode == 176 && held.RootCombat)
        {
            var hurt = MobileWorldCodec.DecodeUnitHurt(new(packet.Opcode, packet.Payload));
            if (!TumoImpactStageValid(definition, held.Stage) || held.Witness is not { } witness || held.FirstImpactLethalSkip || held.ImpactInvalidated ||
                witness.Ordinal != held.ImpactsConsumed + 1 || !MobileBladeRootCombatContract.MatchesImpactOrdinal(definition, witness.Ordinal) ||
                hurt.Target != held.Target || hurt.Attacker != held.Hero || hurt.SpellId != definition.DisplaySkillId ||
                hurt.AttackResult != witness.AttackResult || hurt.Damage != witness.Damage || hurt.FinalHp != witness.HpAfter) return false;
            _tumoRetiredPrefix = held with { Witness = null, ImpactsConsumed = witness.Ordinal,
                FirstImpactLethalSkip = MobileBladeRootCombatContract.IsLethalPlanSkip(witness) }; return true;
        }
        if (packet.Opcode == 188)
        {
            var reply = MobileWorldCodec.DecodeSpellCastResponse(new(packet.Opcode, packet.Payload));
            if (reply.SpellSerial != held.Serial || held.Instance != 0) return false;
            if (reply.Error == 0 && reply.InstanceId != 0) { _tumoRetiredPrefix = held with { Instance = reply.InstanceId }; return true; }
            return reply.Error == 1 && reply.InstanceId == 0;
        }
        if (packet.Opcode is 193 or 194 or 195)
        {
            var s = MobileWorldCodec.DecodeSpellStage(new(packet.Opcode, packet.Payload));
            bool same = held.Instance != 0 && s.Caster == held.Hero && s.Target == held.Target && s.SpellSerial == held.Serial &&
                s.InstanceId == held.Instance && s.SpellId == definition.DisplaySkillId && s.Level == definition.Level && s.SubSkillId == 0 && s.CastSpeed == 1 && s.Flags == 0 &&
                s.AnimationTime == (packet.Opcode == 193 ? definition.ChantMilliseconds : packet.Opcode == 194 ? definition.ChannelMilliseconds : definition.CastMilliseconds);
            if (!same || held.RootCombat && held.Stage != packet.Opcode - 193) return false;
            if (held.RootCombat) _tumoRetiredPrefix = held with { Stage = held.Stage + 1 };
            return true;
        }
        if (packet.Opcode == 197)
        {
            var s = MobileWorldCodec.DecodeSpellStop(new(packet.Opcode, packet.Payload));
            bool same = held.Instance != 0 && s.Caster == held.Hero && s.Target == held.Target && s.SpellSerial == held.Serial &&
                s.InstanceId == held.Instance && s.SpellId == definition.DisplaySkillId && s.Level == definition.Level && s.Flags == 0;
            if (!same || held.RootCombat && (held.Witness is not null || held.Stage < 1 || !s.IsCanceled &&
                (held.Stage != 3 || !TumoImpactPlanComplete(definition, held.ImpactsConsumed, held.FirstImpactLethalSkip)))) return false;
            if (held.RootCombat) _tumoRetiredPrefix = held with { Ended = true };
            return true;
        }
        return false;
    }
}

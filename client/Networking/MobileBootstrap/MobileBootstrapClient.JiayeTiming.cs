using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    public bool EnableCombatJiayeTiming { get; }
    private bool _combatJiayeTimingAccepted;
    public bool CanUseCombatJiayeTiming => CanUseCombatSecond && EnableCombatJiayeTiming && _combatJiayeTimingAccepted;
    private int _jiayeTimingStage;
    private bool _jiayeTimingReceivedHurt;

    private void ReceiveJiayeTimingStage(MobilePacket packet)
    {
        if (!CanUseCombatJiayeTiming || _combatPendingRoot != 36 || _combatPendingDisplay != 11070 ||
            _combatPendingSerial == 0 || _combatInstance == 0 || !OwnsCombatSkill(36))
            throw new InvalidDataException("mobile_combat_jiaye_timing_owner");
        var stage = MobileWorldCodec.DecodeSpellStage(packet);
        var target = RequireCombatTarget(stage.Target);
        if (stage.Caster != HeroGuid || stage.SpellId != 11070 || stage.Level != 1 ||
            stage.SpellSerial != _combatPendingSerial || stage.InstanceId != _combatInstance ||
            stage.AnimationTime != MobileJiayeTiming.Stage(packet.Opcode, 0).AnimationTimeMs ||
            stage.SubSkillId != 0 || stage.CastSpeed != 1 || stage.Flags != 0)
            throw new InvalidDataException("mobile_combat_jiaye_timing_stage");
        int expected = packet.Opcode - 193;
        if (_jiayeTimingStage != expected) throw new InvalidDataException("mobile_combat_jiaye_timing_order");
        _jiayeTimingStage = expected + 1;
        //193 duration0 starts the original action but never creates a castbar.
        //194/195 are actual server receipts, never local timer-generated events.
        AddCombatEvent(packet.Opcode switch
        {
            193 => MobileCombatPracticeEventKind.Chant,
            194 => MobileCombatPracticeEventKind.Channel,
            _ => MobileCombatPracticeEventKind.Cast
        }, target, 0, target.Snapshot().Body.Values64[3], stage.Direction, stage.Position);
    }
    private void ObserveJiayeTimingTerminal(OrdinaryCombatState state)
    {
        // NEW cancellation adapter:195 alone does not prove a hit. Even a zero-
        // damage actual176 is a received impact and must not become cancellation.
        if (CanUseCombatJiayeStop || !CanUseCombatJiayeTiming || _combatPendingRoot != 36 || _combatPendingSerial == 0 ||
            _jiayeTimingStage == 0 || _jiayeTimingReceivedHurt ||
            state is not { Enabled: true, Saved: true, Combat: { Saved: true, PendingCastId: "" } }) return;
        if (_combatTarget is { } target && OrdinaryScope is { } scope && scope.Current(target))
            AddCombatEvent(MobileCombatPracticeEventKind.ChantCancelled, target, 0, target.Snapshot().Body.Values64[3]);
        ClearJiayeTiming();
    }
    private void ClearJiayeTiming()
    { _jiayeTimingStage = 0; _jiayeTimingReceivedHurt = false; }
}

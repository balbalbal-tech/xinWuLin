using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    public bool EnableCombatLuohanTiming { get; }
    private bool _combatLuohanTimingAccepted;
    public bool CanUseCombatLuohanTiming => CanUseCombatPractice && EnableCombatLuohanTiming && _combatLuohanTimingAccepted;
    private int _luohanTimingStage;
    private bool _luohanTimingReceivedHurt;

    private void ReceiveLuohanTimingStage(MobilePacket packet)
    {
        if (!CanUseCombatLuohanTiming || _combatPendingRoot != 35 || _combatPendingDisplay != 11069 ||
            _combatPendingSerial == 0 || _combatInstance == 0 || !OwnsCombatSkill(35))
            throw new InvalidDataException("mobile_combat_luohan_timing_owner");
        var stage = MobileWorldCodec.DecodeSpellStage(packet);
        var target = RequireCombatTarget(stage.Target);
        if (stage.Caster != HeroGuid || stage.SpellId != 11069 || stage.Level != 1 ||
            stage.SpellSerial != _combatPendingSerial || stage.InstanceId != _combatInstance ||
            stage.AnimationTime != MobileLuohanTiming.Stage(packet.Opcode, 0).AnimationTimeMs ||
            stage.SubSkillId != 0 || stage.CastSpeed != 1 || stage.Flags != 0)
            throw new InvalidDataException("mobile_combat_luohan_timing_stage");
        int expected = packet.Opcode - 193;
        if (_luohanTimingStage != expected) throw new InvalidDataException("mobile_combat_luohan_timing_order");
        _luohanTimingStage = expected + 1;
        //193 duration0 starts the original action but never creates a castbar.
        //194/195 are actual server receipts, never local timer-generated events.
        AddCombatEvent(packet.Opcode switch
        {
            193 => MobileCombatPracticeEventKind.Chant,
            194 => MobileCombatPracticeEventKind.Channel,
            _ => MobileCombatPracticeEventKind.Cast
        }, target, 0, target.Snapshot().Body.Values64[3], stage.Direction, stage.Position);
    }
    private void ObserveLuohanTimingTerminal(OrdinaryCombatState state)
    {
        // NEW cancellation adapter:195 alone does not prove a hit. Even a zero-
        // damage actual176 is a received impact and must not become cancellation.
        if (CanUseCombatLuohanStop || !CanUseCombatLuohanTiming || _combatPendingRoot != 35 || _combatPendingSerial == 0 ||
            _luohanTimingStage == 0 || _luohanTimingReceivedHurt ||
            state is not { Enabled: true, Saved: true, Combat: { Saved: true, PendingCastId: "" } }) return;
        if (_combatTarget is { } target && OrdinaryScope is { } scope && scope.Current(target))
            AddCombatEvent(MobileCombatPracticeEventKind.ChantCancelled, target, 0, target.Snapshot().Body.Values64[3]);
        ClearLuohanTiming();
    }
    private void ClearLuohanTiming()
    { _luohanTimingStage = 0; _luohanTimingReceivedHurt = false; }
}

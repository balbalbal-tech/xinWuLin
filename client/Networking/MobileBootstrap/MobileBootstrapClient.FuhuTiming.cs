using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public readonly record struct MobileCombatFuhuCastbarSnapshot(bool Active, uint CastSerial, ulong CastInstance,
    uint DurationMs, long RemainingMs)
{
    // NEW presentation state only. Local time expiry is not a server-stage acknowledgement.
    public bool AwaitingStage => !Active && CastSerial != 0 && CastInstance != 0 &&
        DurationMs > 0 && RemainingMs == 0;
}

public sealed partial class MobileBootstrapClient
{
    public bool EnableCombatFuhuTiming { get; }
    private bool _combatFuhuTimingAccepted;
    public bool CanUseCombatFuhuTiming => CanUseCombatFuhu && EnableCombatFuhuTiming && _combatFuhuTimingAccepted;
    private int _fuhuTimingStage;
    private long _fuhuChantReceivedAt;
    private uint _fuhuChantDuration;

    // Presentation only: elapsed time hides the received bar, never advances a
    // server stage, releases pending-cast authority, or produces damage.
    public MobileCombatFuhuCastbarSnapshot CombatFuhuCastbar
    {
        get
        {
            if (!CanUseCombatFuhuTiming || !CanMutateLivingHero || _fuhuTimingStage != 1 ||
                _combatPendingSerial == 0 || _combatInstance == 0 || OrdinaryScope is not { } scope ||
                _combatTarget is not { } target || !scope.Current(target)) return default;
            long remaining = Math.Max(0, _fuhuChantDuration - Math.Max(0, _milliseconds() - _fuhuChantReceivedAt));
            return new(remaining > 0, _combatPendingSerial, _combatInstance, _fuhuChantDuration, remaining);
        }
    }
    private void ReceiveFuhuTimingStage(MobilePacket packet)
    {
        if (!CanUseCombatFuhuTiming || _combatPendingRoot != 46 || _combatPendingDisplay != 11046 ||
            _combatPendingSerial == 0 || _combatInstance == 0 || !OwnsCombatSkill(46))
            throw new InvalidDataException("mobile_combat_fuhu_timing_owner");
        var stage = MobileWorldCodec.DecodeSpellStage(packet);
        var target = RequireCombatTarget(stage.Target);
        if (stage.Caster != HeroGuid || stage.SpellId != 11046 || stage.Level != 1 ||
            stage.SpellSerial != _combatPendingSerial || stage.InstanceId != _combatInstance ||
            stage.AnimationTime != MobileFuhuTiming.Stage(packet.Opcode, 0).AnimationTimeMs ||
            stage.SubSkillId != 0 || stage.CastSpeed != 1 || stage.Flags != 0)
            throw new InvalidDataException("mobile_combat_fuhu_timing_stage");
        int expected = packet.Opcode - 193;
        if (_fuhuTimingStage != expected) throw new InvalidDataException("mobile_combat_fuhu_timing_order");
        _fuhuTimingStage = expected + 1;
        if (packet.Opcode == 193)
        { _fuhuChantReceivedAt = _milliseconds(); _fuhuChantDuration = stage.AnimationTime; }
        AddCombatEvent(packet.Opcode switch
        {
            193 => MobileCombatPracticeEventKind.Chant,
            194 => MobileCombatPracticeEventKind.Channel,
            _ => MobileCombatPracticeEventKind.Cast
        }, target, 0, target.Snapshot().Body.Values64[3], stage.Direction, stage.Position);
    }
    private void ObserveFuhuTimingTerminal(OrdinaryCombatState state)
    {
        // NEW cancellation notification adapter. No synthetic197 is claimed.
        // Normal completion sends194/195/176 before this terminal state.
        if (CanUseCombatFuhuStop || !CanUseCombatFuhuTiming || _combatPendingRoot != 46 || _fuhuTimingStage is not (1 or 2) ||
            state is not { Enabled: true, Saved: true, Combat: { Saved: true, PendingCastId: "" } }) return;
        if (_combatTarget is { } target && OrdinaryScope is { } scope && scope.Current(target))
            AddCombatEvent(MobileCombatPracticeEventKind.ChantCancelled, target, 0, target.Snapshot().Body.Values64[3]);
        ClearFuhuTiming();
    }
    private void ClearFuhuTiming()
    { _fuhuTimingStage = 0; _fuhuChantReceivedAt = 0; _fuhuChantDuration = 0; }
}

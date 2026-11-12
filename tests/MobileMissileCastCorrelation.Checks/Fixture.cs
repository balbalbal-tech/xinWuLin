using System;
using System.Collections.Generic;
using System.Threading;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Packet = Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;

// Local correlation-field fixture, NOT an admitted client, authenticated peer,
// Host/Store, socket or gameplay owner. No trusted/authentication field exists.
// Actual Reply partial + Changed/188/Tick excerpts own the tested transitions.
public sealed partial class MobileBootstrapClient
{
    private int _combatPendingRoot;
    private uint _combatSerial, _combatPendingSerial;
    private ulong _combatInstance;
    private object? _combatTarget;
    private readonly Queue<int> _combatMissileImpacts = new(); // Always empty; impacts are out of scope.
    private bool _combatImpactTerminal;
    // Ancillary retirement collaborators: no gameplay/authentication authority.
    private CancellationTokenSource _combatCancellation = new();
    private readonly Dictionary<string,object> _pending = new();
    private sealed class Deadline { public void Complete(string id) { } }
    private readonly Deadline _controlDeadline = new();
    private readonly Dictionary<int,object> _combatRebuildTargets = new();
    private readonly List<int> _combatEvents = new(), _combatRetaliationEvents = new();
    private uint _combatPendingDisplay;
    private bool _combatHasSpeed, _combatWenshuCastConfirmed;
    private long _combatImpactOrdinal;
    private void ClearPracticeStopRoot() => AwaitingPracticeStop = false;
    private void DismissEquipmentInspection() { }
    private void ClearCombatPracticeCooldown() { }
    private void ClearCombatDaxumiWindow() { }
    private void RetireBasicAttack() { }
    private void RetireLethalRetaliation() { }

    private string? _combatPending = null; // No unrelated control request in these sequences.
    private MobileCombatPracticeLoadState _combatState;
    private string _combatError = "";
    private OrdinaryCombatState? _combatLesson;
    private long _combatRequestedAt;
    private Func<long> _milliseconds = () => 0;
    private bool AwaitingPracticeStop { get; set; }
    private bool CanUseCombatBasicAttack => false;
    private bool CanUseCombatFuhuTiming => false;
    private bool CanUseCombatLuohanTiming => false;
    private bool CanUseCombatJiayeTiming => false;
    private void ClearFuhuTiming() { }
    private void ClearLuohanTiming() { }
    private void ClearJiayeTiming() { }
    private void CaptureAcceptedPracticeStop()
    {
        // No stop/timing owner is synthesized. Full stop identity is unchanged
        // production source, not validated by this correlation-only fixture.
    }
    private bool ConsumeBasicAttackRejection(MobileSpellCastResponse reply)
    {
        if (_combatPendingRoot == 1) throw new NotSupportedException("basic_attack_not_in_fixture");
        return false;
    }
    public uint Issued => _combatSerial;
    public bool LocalRetired => _combatPending is null && _combatLesson is null && _combatTarget is null &&
        _combatPendingSerial == 0 && _combatInstance == 0 && _combatPendingRoot == 0 && _combatPendingDisplay == 0 &&
        !_combatHasSpeed && !_combatWenshuCastConfirmed && _combatImpactOrdinal == 0 && !_combatImpactTerminal &&
        _combatState == MobileCombatPracticeLoadState.Unknown && _combatError == "" && !AwaitingPracticeStop;
    public void RetireLocalCombat() => RetireCombatPractice();
    public uint Pending => _combatPendingSerial;
    public ulong Instance => _combatInstance;
    public object? Target => _combatTarget;
    public MobileCombatPracticeLoadState State => _combatState;
    public string Error => _combatError;
    public OrdinaryCombatState? Lesson => _combatLesson;
    public bool ImpactTerminal => _combatImpactTerminal;
    public void Begin(int root, uint issuedSerial, object target)
    {
        if (issuedSerial <= _combatSerial) throw new ArgumentException("fixture_SN_must_increase");
        _combatPendingRoot = root; _combatSerial = _combatPendingSerial = issuedSerial;
        _combatInstance = 0; _combatTarget = target; _combatState = MobileCombatPracticeLoadState.Ready;
        _combatError = ""; _combatRequestedAt = 0; _combatImpactTerminal = false;
        AwaitingPracticeStop = false; _milliseconds = () => 0;
    }
    public void Tick(long now) { _milliseconds = () => now; TickCombatPractice(); }
    public void HoldExistingStop(bool value) => AwaitingPracticeStop = value;
    public void Changed(OrdinaryCombatState changed) => ApplyChangedExcerpt(changed);
    public void World(Packet packet) => Apply188Excerpt(packet);
}

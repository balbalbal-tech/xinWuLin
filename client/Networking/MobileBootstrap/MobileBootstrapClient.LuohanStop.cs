using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    public bool EnableCombatLuohanStop { get; }
    private bool _combatLuohanStopAccepted;
    public bool CanUseCombatLuohanStop => EnableCombatLuohanStop && _combatLuohanStopAccepted && CanUseCombatLuohanTiming;
    public bool EnableCombatJiayeStop { get; }
    public bool EnableCombatFuhuStop { get; }
    private bool _combatJiayeStopAccepted, _combatFuhuStopAccepted;
    public bool CanUseCombatJiayeStop => EnableCombatJiayeStop && _combatJiayeStopAccepted && CanUseCombatJiayeTiming;
    public bool CanUseCombatFuhuStop => EnableCombatFuhuStop && _combatFuhuStopAccepted && CanUseCombatFuhuTiming;
    private bool UsesPracticeStop(int root) => root switch
    { 35 => CanUseCombatLuohanStop, 36 => CanUseCombatJiayeStop, 46 => CanUseCombatFuhuStop, _ => false };
    private int PracticeStopStage(int root) => root switch
    { 35 => _luohanTimingStage, 36 => _jiayeTimingStage, 46 => _fuhuTimingStage, _ => 0 };
    private static uint PracticeStopDisplay(int root) => root switch { 35 => 11069, 36 => 11070, 46 => 11046, _ => 0 };
    private static int PracticeStopRoot(uint display) => display switch { 11069 => 35, 11070 => 36, 11046 => 46, _ => 0 };
    private static string PracticeStopError(int root) => root switch
    { 35 => "mobile_luohan_stop", 36 => "mobile_jiaye_stop", 46 => "mobile_fuhu_stop", _ => "mobile_practice_stop" };
    // One foreground action, one held proof, shared by the three independent caps.
    // State2435 has no root SN. For this negotiated root, only actual197 ends an
    // accepted instance; the pre188 rejection remains the matching188 response.
    private bool AwaitingPracticeStop => UsesPracticeStop(_combatPendingRoot) && _combatPendingSerial != 0;
    private sealed record PracticeStopOwner(long Epoch, object Scope, object Hero, New_OrdinaryObject Target,
        object TargetCreation, int Root, uint Display, uint Serial, ulong Instance);
    private PracticeStopOwner? _practiceStopOwner;

    private Versioned PrepareCombatLuohanStopAuthentication(ushort opcode, Versioned value)
    {
        if (opcode is Op.AuthLogin or Op.AuthRegister && value is AuthRequest a)
        {
            if (a.CombatLuohanStop && !EnableCombatLuohanStop) throw new InvalidOperationException("mobile_combat_luohan_stop_not_enabled");
            if (a.CombatJiayeStop && !EnableCombatJiayeStop) throw new InvalidOperationException("mobile_combat_jiaye_stop_not_enabled");
            if (a.CombatFuhuStop && !EnableCombatFuhuStop) throw new InvalidOperationException("mobile_combat_fuhu_stop_not_enabled");
            _combatLuohanStopAccepted = _combatJiayeStopAccepted = _combatFuhuStopAccepted = false;
            return a with { CombatLuohanStop = EnableCombatLuohanStop, CombatJiayeStop = EnableCombatJiayeStop, CombatFuhuStop = EnableCombatFuhuStop };
        }
        if (opcode == Op.AuthResume && value is ResumeRequest r)
        {
            if (r.CombatLuohanStop && !EnableCombatLuohanStop) throw new InvalidOperationException("mobile_combat_luohan_stop_not_enabled");
            if (r.CombatJiayeStop && !EnableCombatJiayeStop) throw new InvalidOperationException("mobile_combat_jiaye_stop_not_enabled");
            if (r.CombatFuhuStop && !EnableCombatFuhuStop) throw new InvalidOperationException("mobile_combat_fuhu_stop_not_enabled");
            _combatLuohanStopAccepted = _combatJiayeStopAccepted = _combatFuhuStopAccepted = false;
            return r with { CombatLuohanStop = EnableCombatLuohanStop, CombatJiayeStop = EnableCombatJiayeStop, CombatFuhuStop = EnableCombatFuhuStop };
        }
        return value;
    }
    private void CaptureAcceptedPracticeStop()
    {
        if (!UsesPracticeStop(_combatPendingRoot)) return;
        if (_combatPendingSerial == 0 || _combatInstance == 0 || _combatPendingDisplay != PracticeStopDisplay(_combatPendingRoot) ||
            Presentation.Hero is not { } hero || OrdinaryScope is not { } scope ||
            _combatTarget is not { } target || !scope.Current(target))
            throw new InvalidDataException(PracticeStopError(_combatPendingRoot) + "_accept_owner");
        _practiceStopOwner = new(ScopeEpoch, scope, hero, target, target.CreationIdentity, _combatPendingRoot, _combatPendingDisplay, _combatPendingSerial, _combatInstance);
    }
    private void ReceivePracticeStop(MobileSpellStop stop)
    {
        int root = PracticeStopRoot(stop.SpellId);
        if (!UsesPracticeStop(root) || stop.Caster != HeroGuid ||
            stop.Level != 1 || stop.Flags != 0 || stop.SpellSerial == 0 || stop.InstanceId == 0)
            throw new InvalidDataException(PracticeStopError(root) + "_capability_or_shape");
        // An old issued SN cannot terminate a new foreground action, including a
        // request which is still awaiting188. Repeats of a completed197 are inert.
        if (stop.SpellSerial <= _combatSerial &&
            (_combatPendingSerial == 0 || stop.SpellSerial < _combatPendingSerial)) return;
        if (_practiceStopOwner is not { } held || PracticeStopStage(root) == 0 || _combatPendingRoot != root || held.Root != root || _combatPendingDisplay != stop.SpellId || held.Display != stop.SpellId ||
            stop.SpellSerial != _combatPendingSerial || stop.SpellSerial != held.Serial ||
            stop.InstanceId != _combatInstance || stop.InstanceId != held.Instance || stop.Target != held.Target.Guid ||
            held.Epoch != ScopeEpoch || !ReferenceEquals(OrdinaryScope, held.Scope) ||
            !ReferenceEquals(Presentation.Hero, held.Hero) || !CanMutateLivingHero ||
            !ReferenceEquals(_combatTarget, held.Target) || !ReferenceEquals(held.Target.CreationIdentity, held.TargetCreation))
            throw new InvalidDataException(PracticeStopError(root) + "_owner");
        // Held target identity may have died or left. Never resolve its GUID to a
        // replacement actor, and never apply the non-Hero position/smooth branch.
        if (_combatEvents.Count == 128) _combatEvents.RemoveAt(0);
        _combatEvents.Add(new(checked(++_combatEventSequence), MobileCombatPracticeEventKind.Stop,
            held.Epoch, HeroGuid, held.Target, held.TargetCreation, held.Display, 0,
            held.Target.Snapshot().Body.Values64[3], CastSerial: held.Serial, CastInstance: held.Instance)
            { IsCanceled = stop.IsCanceled, InterruptBy = stop.InterruptBy, CasterCreation = held.Hero });
        _combatPendingSerial = 0; ClearLuohanTiming(); ClearJiayeTiming(); ClearFuhuTiming(); ClearPracticeStopRoot();
        // A preceding stale empty2435 must not grant another cast at this point.
        // The following current state owns resource/cooldown/readiness recovery.
        _combatState = MobileCombatPracticeLoadState.Loading; _combatError = "";
    }
    private void ClearPracticeStopRoot() => _practiceStopOwner = null;
}

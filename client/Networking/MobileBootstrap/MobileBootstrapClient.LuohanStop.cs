using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    public bool EnableCombatLuohanStop { get; }
    private bool _combatLuohanStopAccepted;
    public bool CanUseCombatLuohanStop => EnableCombatLuohanStop && _combatLuohanStopAccepted && CanUseCombatLuohanTiming;
    // State2435 has no root SN. For this negotiated root, only actual197 ends an
    // accepted instance; the pre188 rejection remains the matching188 response.
    private bool AwaitingLuohanStop => CanUseCombatLuohanStop && _combatPendingRoot == 35 && _combatPendingSerial != 0;
    private sealed record LuohanStopOwner(long Epoch, object Scope, object Hero, New_OrdinaryObject Target,
        object TargetCreation, uint Serial, ulong Instance);
    private LuohanStopOwner? _luohanStopOwner;

    private Versioned PrepareCombatLuohanStopAuthentication(ushort opcode, Versioned value)
    {
        if (opcode is Op.AuthLogin or Op.AuthRegister && value is AuthRequest a)
        {
            if (a.CombatLuohanStop && !EnableCombatLuohanStop) throw new InvalidOperationException("mobile_combat_luohan_stop_not_enabled");
            _combatLuohanStopAccepted = false; return a with { CombatLuohanStop = EnableCombatLuohanStop };
        }
        if (opcode == Op.AuthResume && value is ResumeRequest r)
        {
            if (r.CombatLuohanStop && !EnableCombatLuohanStop) throw new InvalidOperationException("mobile_combat_luohan_stop_not_enabled");
            _combatLuohanStopAccepted = false; return r with { CombatLuohanStop = EnableCombatLuohanStop };
        }
        return value;
    }
    private void CaptureAcceptedLuohanStop()
    {
        if (!CanUseCombatLuohanStop || _combatPendingRoot != 35) return;
        if (_combatPendingSerial == 0 || _combatInstance == 0 || _combatPendingDisplay != 11069 ||
            Presentation.Hero is not { } hero || OrdinaryScope is not { } scope ||
            _combatTarget is not { } target || !scope.Current(target))
            throw new InvalidDataException("mobile_luohan_stop_accept_owner");
        _luohanStopOwner = new(ScopeEpoch, scope, hero, target, target.CreationIdentity, _combatPendingSerial, _combatInstance);
    }
    private void ReceiveLuohanStop(MobileSpellStop stop)
    {
        if (!CanUseCombatLuohanStop || stop.Caster != HeroGuid || stop.SpellId != 11069 ||
            stop.Level != 1 || stop.Flags != 0 || stop.SpellSerial == 0 || stop.InstanceId == 0)
            throw new InvalidDataException("mobile_luohan_stop_capability_or_shape");
        // An old issued SN cannot terminate a new foreground action, including a
        // request which is still awaiting188. Repeats of a completed197 are inert.
        if (stop.SpellSerial <= _combatSerial &&
            (_combatPendingSerial == 0 || stop.SpellSerial < _combatPendingSerial)) return;
        if (_luohanStopOwner is not { } held || _luohanTimingStage == 0 || _combatPendingRoot != 35 || _combatPendingDisplay != 11069 ||
            stop.SpellSerial != _combatPendingSerial || stop.SpellSerial != held.Serial ||
            stop.InstanceId != _combatInstance || stop.InstanceId != held.Instance || stop.Target != held.Target.Guid ||
            held.Epoch != ScopeEpoch || !ReferenceEquals(OrdinaryScope, held.Scope) ||
            !ReferenceEquals(Presentation.Hero, held.Hero) || !CanMutateLivingHero ||
            !ReferenceEquals(_combatTarget, held.Target) || !ReferenceEquals(held.Target.CreationIdentity, held.TargetCreation))
            throw new InvalidDataException("mobile_luohan_stop_owner");
        // Held target identity may have died or left. Never resolve its GUID to a
        // replacement actor, and never apply the non-Hero position/smooth branch.
        if (_combatEvents.Count == 128) _combatEvents.RemoveAt(0);
        _combatEvents.Add(new(checked(++_combatEventSequence), MobileCombatPracticeEventKind.Stop,
            held.Epoch, HeroGuid, held.Target, held.TargetCreation, 11069, 0,
            held.Target.Snapshot().Body.Values64[3], CastSerial: held.Serial, CastInstance: held.Instance)
            { IsCanceled = stop.IsCanceled, InterruptBy = stop.InterruptBy, CasterCreation = held.Hero });
        _combatPendingSerial = 0; ClearLuohanTiming(); ClearLuohanStopRoot();
        // A preceding stale empty2435 must not grant another cast at this point.
        // The following current state owns resource/cooldown/readiness recovery.
        _combatState = MobileCombatPracticeLoadState.Loading; _combatError = "";
    }
    private void ClearLuohanStopRoot() => _luohanStopOwner = null;
}

using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    // A pre188 request and an accepted instance are separate fences. An older
    // uncorrelated empty2435 cannot decide a request which has no response yet.
    private bool CanCompletePracticeCastFromState => !AwaitingPracticeStop && (_combatPendingRoot is not (35 or 36 or 38 or 39 or 41 or 46) || _combatInstance != 0);

    private bool ConsumePracticeCastReply(MobileSpellCastResponse reply)
    {
        if (_combatPendingRoot is not (35 or 36 or 38 or 39 or 41 or 46)) return false;
        if (reply.SpellSerial != _combatPendingSerial || _combatPendingSerial == 0)
        {
            // Original188 does not release a different foreground SN. Local SNs
            // never reset on map retirement, so an older issued number cannot
            // become the current request again. Future/zero SNs remain invalid.
            if (reply.SpellSerial != 0 && reply.SpellSerial <= _combatSerial &&
                (_combatPendingSerial == 0 || reply.SpellSerial < _combatPendingSerial)) return true;
            throw new InvalidDataException("mobile_combat_cast_response");
        }
        if (reply.Error == 0)
        {
            // Missile acceptance is also single-instance. An extra188 cannot
            // replace an already accepted root before its actual terminal state.
            if (_combatPendingRoot is (38 or 39 or 41) && _combatInstance != 0)
                throw new InvalidDataException("mobile_combat_cast_response");
            return false; // Existing nonzero instance/timing guards own acceptance.
        }
        // Only this live adapter's explicit precommit rejection is admitted.
        // An accepted instance cannot be cancelled by a later failure response.
        if (reply.Error != 1 || reply.InstanceId != 0 || _combatInstance != 0)
            throw new InvalidDataException("mobile_combat_cast_response");
        _combatPendingSerial = 0; _combatTarget = null;
        ClearFuhuTiming(); ClearLuohanTiming(); ClearJiayeTiming();
        _combatState = MobileCombatPracticeLoadState.Error;
        _combatError = "mobile_practice_request_rejected";
        return true; // A following current State/Changed, not this reply, restores Ready.
    }
}

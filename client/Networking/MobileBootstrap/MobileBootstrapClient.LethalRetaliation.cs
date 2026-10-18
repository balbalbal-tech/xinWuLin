namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    // A final0 actual176 is a completion receipt, never authority to mark death.
    // Hold one until actual171 supplies the current Hero death identity. This
    // also covers176/85/171 arriving in separate Pump calls.
    private MobileCombatRetaliationEvent? _pendingLethalRetaliation;
    private void RecordMobileRetaliation(MobileCombatRetaliationEvent receipt)
    {
        if (receipt.FinalHp == 0)
        {
            if (_pendingLethalRetaliation is not null)
                throw new InvalidDataException("mobile_retaliation_lethal_pending_duplicate");
            _pendingLethalRetaliation = receipt;
            return;
        }
        if (_combatRetaliationEvents.Count == 128) _combatRetaliationEvents.RemoveAt(0);
        _combatRetaliationEvents.Add(receipt);
    }
    private MobileCombatRetaliationEvent? TakeLethalRetaliation()
    {
        var receipt = _pendingLethalRetaliation; _pendingLethalRetaliation = null;
        return receipt is { FinalHp: 0, HeroDeathIdentity: null } &&
            receipt.ScopeEpoch == ScopeEpoch && receipt.HeroGuid == HeroGuid &&
            ReferenceEquals(receipt.HeroCreation, Presentation.Hero) ? receipt : null;
    }
    private void PublishLethalRetaliation(MobileCombatRetaliationEvent? receipt)
    {
        if (receipt is null || _heroLife != MobileHeroLifeState.Dead || _heroDeathIdentity is null ||
            !ReferenceEquals(_heroLifeCreation, receipt.HeroCreation) ||
            !ReferenceEquals(Presentation.Hero, receipt.HeroCreation) || receipt.ScopeEpoch != ScopeEpoch) return;
        // RetireCombatPractice already discarded all other combat state/events.
        _combatRetaliationEvents.Add(receipt with { HeroDeathIdentity = _heroDeathIdentity });
    }
    private void RetireLethalRetaliation()
    {
        _pendingLethalRetaliation = null;
        _combatRetaliationEvents.RemoveAll(receipt => receipt.HeroDeathIdentity is not null);
    }
}

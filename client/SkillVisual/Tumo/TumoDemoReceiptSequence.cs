using Jianxia2.Shared;

namespace Jianxia2.Client.SkillVisual.Tumo;

// Local proof supplied only by the admitted Networking consumer, never wire state.
public sealed record TumoDemoVisualIdentity(object Scope, object CasterCreation, object TargetCreation, uint Serial, ulong Instance, MobileBladeActionDefinition? Definition = null, bool RootCombat = false);
public enum TumoDemoVisualAction { None, Chant, ChannelSound, CastWithoutReplay, Stop }

/// <summary>Finite original1038/11027 receipts, one held definition. No clock input or damage.</summary>
public sealed class TumoDemoReceiptSequence
{
    private TumoDemoVisualIdentity? _identity;
    private long _ownerHighWater, _lastReceipt;
    private int _stage;
    public long Owner { get; private set; }
    public bool Active => _identity is not null;
    public bool BindAccepted188(long owner, TumoDemoVisualIdentity identity)
    {
        ArgumentNullException.ThrowIfNull(identity);
        if (Active || owner <= _ownerHighWater || identity.Scope is null || identity.CasterCreation is null ||
            identity.TargetCreation is null || ReferenceEquals(identity.CasterCreation, identity.TargetCreation) ||
            identity.Serial == 0 || identity.Instance == 0 || !(identity.RootCombat ? MobileBladeRootCombatContract.IsDefinitionShapeValid(identity.Definition) : MobileBladeActionContract.IsDefinitionShapeValid(identity.Definition))) return false;
        Owner = _ownerHighWater = owner; _identity = identity; _stage = 0; _lastReceipt = 0;
        return true;
    }
    public TumoDemoVisualAction Observe(long owner, TumoDemoVisualIdentity current, long receipt, ushort opcode,
        int displaySkillId, int level, int animationTime = 0, bool isCanceled = false)
    {
        if (!Active || owner != Owner || receipt <= _lastReceipt || current is null || !Same(_identity!, current) ||
            _identity!.Definition is not { } definition || displaySkillId != definition.DisplaySkillId || level != definition.Level)
            return TumoDemoVisualAction.None;
        TumoDemoVisualAction action;
        if (opcode == 193 && _stage == 0 && animationTime == definition.ChantMilliseconds && !isCanceled)
        { _stage = 1; action = TumoDemoVisualAction.Chant; }
        else if (opcode == 194 && _stage == 1 && animationTime == definition.ChannelMilliseconds && !isCanceled)
        { _stage = 2; action = TumoDemoVisualAction.ChannelSound; }
        else if (opcode == 195 && _stage == 2 && animationTime == definition.CastMilliseconds && !isCanceled)
        { _stage = 3; action = TumoDemoVisualAction.CastWithoutReplay; }
        else if (opcode == 197 && _stage >= 1 && (isCanceled || _stage == 3) && animationTime == 0)
        { action = TumoDemoVisualAction.Stop; }
        else return TumoDemoVisualAction.None;
        _lastReceipt = receipt;
        if (action == TumoDemoVisualAction.Stop) Retire(owner);
        return action;
    }
    public void Retire(long owner) { if (owner == Owner) { _identity = null; _stage = 0; _lastReceipt = 0; } }
    private static bool Same(TumoDemoVisualIdentity a, TumoDemoVisualIdentity b) =>
        ReferenceEquals(a.Scope, b.Scope) && ReferenceEquals(a.CasterCreation, b.CasterCreation) &&
        ReferenceEquals(a.TargetCreation, b.TargetCreation) && a.Serial == b.Serial && a.Instance == b.Instance && a.RootCombat == b.RootCombat && Equals(a.Definition, b.Definition);
}

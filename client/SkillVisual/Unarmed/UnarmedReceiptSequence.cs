namespace Jianxia2.Client.SkillVisual.Unarmed;

// Adapter-local ownership, never serialized. The Networking adapter must
// validate negotiation, current scope/creations and actual188 before binding it.
public sealed record UnarmedVisualIdentity(object Scope, object CasterCreation, object TargetCreation, uint Serial, ulong Instance);
public enum UnarmedVisualAction { None, Chant, ChannelSound, CastWithoutReplay, PositiveHurtSound, ZeroHurt }

/// <summary>Presentation sequencing only. Elapsed time has no input and cannot emit a stage or hurt.</summary>
public sealed class UnarmedReceiptSequence
{
    private UnarmedVisualIdentity? _identity;
    private long _ownerHighWater, _lastReceipt;
    private int _stage;
    public long Owner { get; private set; }
    public bool Active => _identity is not null;
    public bool BindAccepted188(long owner, UnarmedVisualIdentity identity)
    {
        ArgumentNullException.ThrowIfNull(identity);
        if (owner <= _ownerHighWater || identity.Scope is null || identity.CasterCreation is null ||
            identity.TargetCreation is null || ReferenceEquals(identity.CasterCreation, identity.TargetCreation) ||
            identity.Serial == 0 || identity.Instance == 0) return false;
        Owner = _ownerHighWater = owner; _identity = identity; _stage = 0; _lastReceipt = 0;
        return true;
    }
    public UnarmedVisualAction Observe(long owner, UnarmedVisualIdentity current, long receipt, ushort opcode,
        int displaySkillId, int level, int animationTime = 0, int damage = 0)
    {
        if (!Active || owner != Owner || receipt <= _lastReceipt || current is null || !Same(_identity!, current) ||
            displaySkillId != UnarmedSourceData.DisplaySkillId || level != 1 || damage < 0) return UnarmedVisualAction.None;
        UnarmedVisualAction action;
        if (opcode == 193 && _stage == 0 && animationTime == 0 && damage == 0) { _stage = 1; action = UnarmedVisualAction.Chant; }
        else if (opcode == 194 && _stage == 1 && animationTime == 667 && damage == 0) { _stage = 2; action = UnarmedVisualAction.ChannelSound; }
        else if (opcode == 195 && _stage == 2 && animationTime == 400 && damage == 0) { _stage = 3; action = UnarmedVisualAction.CastWithoutReplay; }
        // GS root1 damage can precede the mobile667ms195. Only admitted actual176
        // after188/193 authorizes hurt; presentation never delays the server result.
        else if (opcode == 176 && _stage >= 1 && animationTime == 0) action = damage > 0 ? UnarmedVisualAction.PositiveHurtSound : UnarmedVisualAction.ZeroHurt;
        else return UnarmedVisualAction.None;
        _lastReceipt = receipt; return action;
    }
    public void Retire(long owner) { if (owner == Owner) { _identity = null; _stage = 0; _lastReceipt = 0; } }
    private static bool Same(UnarmedVisualIdentity a, UnarmedVisualIdentity b) =>
        ReferenceEquals(a.Scope, b.Scope) && ReferenceEquals(a.CasterCreation, b.CasterCreation) &&
        ReferenceEquals(a.TargetCreation, b.TargetCreation) && a.Serial == b.Serial && a.Instance == b.Instance;
}

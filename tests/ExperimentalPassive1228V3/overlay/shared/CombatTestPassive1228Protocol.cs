namespace Jianxia2.Shared;

// Explicit NEW isolated v2 capability. These opcodes do not turn a v1 save into
// v2, and a regular combat command never implicitly selects this passive.
public static class CombatTestPassive1228Op
{
    public const ushort StateRequest = 2730, Select = 2731, Reply = 2732, Changed = 2733;
}
public static class CombatTestPassive1228Contract
{
    public const string WorldPolicy = "new-isolated-combat-test-passive1228-v2";
    public const string Policy = "new-gs105-selected-passive1228-lv1-v1";
    public const string MenuAction = "select-passive-1228";
    public const int SkillId = 1228, SkillLevel = 1, WeaponType = 12;
}
public sealed record CombatTestPassive1228StateRequest : Versioned
{
    public string ExpectedWorldPolicy { get; init; } = CombatTestPassive1228Contract.WorldPolicy;
}
public sealed record CombatTestPassive1228SelectRequest : Versioned
{
    public string ExpectedWorldPolicy { get; init; } = CombatTestPassive1228Contract.WorldPolicy;
    public string OperationId { get; init; } = "";
    public string NpcKey { get; init; } = CombatTestContract.NpcKey;
    public string MenuToken { get; init; } = "";
    public string MovementSession { get; init; } = "";
    public int Generation { get; init; }
    public int SkillId { get; init; } = CombatTestPassive1228Contract.SkillId;
    public int SkillLevel { get; init; } = CombatTestPassive1228Contract.SkillLevel;
    public long ExpectedPassiveSequence { get; init; }
    public long ExpectedActorRevision { get; init; }
    public long ExpectedPlayerRevision { get; init; }
    public long ExpectedCombatReceiptCount { get; init; }
}
public sealed record CombatTestPassive1228State
{
    public string WorldPolicy { get; init; } = CombatTestPassive1228Contract.WorldPolicy;
    public string PolicyId { get; init; } = CombatTestPassive1228Contract.Policy;
    public uint CharacterId { get; init; }
    public int Generation { get; init; }
    public bool Selected { get; init; }
    public bool Retired { get; init; }
    public bool Active { get; init; }
    public bool Saved { get; init; }
    public string Code { get; init; } = "";
    public long Sequence { get; init; }
    public long AcceptedFrame { get; init; }
    public long LastTickFrame { get; init; } = -1;
    public int Hp { get; init; }
    public int MaxHp { get; init; }
    public int EquippedWeaponType { get; init; } = -1;
    public long ActorRevision { get; init; }
    public long PlayerRevision { get; init; }
    public long CombatReceiptCount { get; init; }
    public long LastActualHealFrame { get; init; } = -1;
    public int LastActualHeal { get; init; }
}
public sealed record CombatTestPassive1228Reply : Versioned
{
    public ushort RequestOpcode { get; init; }
    public bool Accepted { get; init; }
    public bool Saved { get; init; }
    public bool WasReplay { get; init; }
    public string Code { get; init; } = "";
    public CombatTestPassive1228State? State { get; init; }
}

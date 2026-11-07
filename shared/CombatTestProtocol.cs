namespace Jianxia2.Shared;

// NEW isolated combat-test protocol. No field is client-granted ownership.
public static class CombatTestOp
{
    public const ushort StateRequest = 2700, Open = 2701, Command = 2702, Reply = 2703, Changed = 2704;
}
public static class CombatTestContract
{
    public const string Policy = "new-isolated-combat-test-v1";
    public const string NpcKey = "combat-test-npc";
    public const int PageSize = 48, DensePageSize = 16;
    // Historical deployments retain their page shape; the denser field reserves
    // payload space without dropping any learned skill or changing frame limits.
    public static int PageSizeFor(string? deployment) => deployment==CombatTestDeployment.HumanoidDense?DensePageSize:PageSize;
}
public sealed record CombatTestStateRequest : Versioned
{
    public int SkillPage { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public CombatTestEquipmentDirectoryRequest? EquipmentDirectory { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public CombatTestWorldSyncRequest? WorldSync { get; init; }
}
public sealed record CombatTestOpenRequest : Versioned { public string NpcKey { get; init; } = CombatTestContract.NpcKey; public string MovementSession { get; init; } = ""; }
public sealed record CombatTestActionRequest : Versioned
{
    public string OperationId { get; init; } = "";
    public string Action { get; init; } = "";
    public int Generation { get; init; }
    public long ExpectedActorRevision { get; init; }
    public long ExpectedPlayerRevision { get; init; }
    public long ExpectedTestRevision { get; init; }
    public string MenuToken { get; init; } = "";
    public string MovementSession { get; init; } = "";
    public long ItemInstanceId { get; init; }
    public int ItemGeneration { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public CombatTestBagMoveRequest? BagMove { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public CombatTestEquipmentBagDropRequest? EquipmentBagDrop { get; init; }
    public int EquipmentSlot { get; init; }
    public int TargetMap { get; init; }
    public int SkillId { get; init; }
    public long TargetId { get; init; }
    public int TargetGeneration { get; init; }
    public long ExpectedTargetRevision { get; init; }
    public int SkillLevel { get; init; }
    public string CombatEpoch { get; init; } = "";
}
public sealed record CombatTestSkillSnapshot
{
    public int SkillId { get; init; }
    public string Name { get; init; } = "";
    public int Faction { get; init; }
    public int Route { get; init; }
    public int Level { get; init; }
    public int MaxLevel { get; init; }
    public int Type { get; init; }
    public string Classification { get; init; } = "";
    public bool Executable { get; init; }
    public string ExecutionKind { get; init; } = "unsupported";
    public string VisualCoverage { get; init; } = "unbound";
    public string UnavailableCode { get; init; } = "combat_test_executor_unimplemented";
    public int? SourceClientSkillId { get; init; }
    public string? IconKey { get; init; }
    public int WeaponRequirement { get; init; }
    public int? CooldownMs { get; init; }
}
public sealed record CombatTestMenuOption(string Action, string Label, bool Enabled, string Code = "");
public sealed record CombatTestState
{
    public string PolicyId { get; init; } = CombatTestContract.Policy;
    public uint CharacterId { get; init; }
    public int Generation { get; init; }
    public long ActorRevision { get; init; }
    public long PlayerRevision { get; init; }
    public long Revision { get; init; }
    public bool Enabled { get; init; }
    public string NpcKey { get; init; } = CombatTestContract.NpcKey;
    public string MenuToken { get; init; } = "";
    public long MenuExpiresUnixMs { get; init; }
    public int Level { get; init; }
    public long Potential { get; init; }
    public long NextLevelExperience { get; init; }
    public int Hp { get; init; }
    public int MaxHp { get; init; }
    public int Mana { get; init; }
    public int MaxMana { get; init; }
    public int Stamina { get; init; }
    public int MaxStamina { get; init; }
    public int Map { get; init; }
    public int SkillPage { get; init; }
    public int SkillPageCount { get; init; }
    public int LearnedSkillCount { get; init; }
    public string SkillCatalogSha256 { get; init; } = "";
    public string LearnedSkillsSha256 { get; init; } = "";
    public IReadOnlyList<CombatTestSkillSnapshot> Skills { get; init; } = [];
    public IReadOnlyList<CombatTestMenuOption> Menu { get; init; } = [];
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public CombatTestEquipmentDirectoryPage? EquipmentDirectory { get; init; }
    public IReadOnlyList<CombatTestItemSnapshot> Items { get; init; } = [];
    public int EquippedWeaponType { get; init; } = -1;
    public int InventoryFreeCells { get; init; }
    public long InventoryWeight { get; init; }
    public int InventoryMaximumWeight { get; init; }
    public string ItemCatalogSha256 { get; init; } = "";
    public CombatTestCombatSnapshot? Combat { get; init; }
    public int CombatManaCost { get; init; }
    public int CombatStaminaCost { get; init; }
    public int CombatCooldownMs { get; init; }
    // V2 presentation/planning hint only. Null preserves legacy V1 JSON.
    // Conservative lower bound across currently learned, server-executable skills;
    // never grants a cast, bypasses navigation or supplies original attack units.
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public double? CombatApproachReach { get; init; }
}
public sealed record CombatTestReply : Versioned
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public CombatTestWorldSyncReply? WorldSync { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public bool SkillsDetached { get; init; }
    public ushort RequestOpcode { get; init; }
    public bool Accepted { get; init; }
    public bool Saved { get; init; }
    public bool WasReplay { get; init; }
    public string Code { get; init; } = "";
    public CombatTestState? State { get; init; }
}

// Explicit narrow-range reply boundary: V1/null remains byte-compatible; V2
// requires the new client. Requests/opcodes, saves and rules hashes are unchanged.
public static class CombatTestApproachReachContract
{
    public static bool Valid(double? reach) => reach is null || double.IsFinite(reach.Value) && reach.Value >= .1 && reach.Value < .5;
    public static int ReplyVersion(CombatTestState? state) => state?.CombatApproachReach is null ? 1 : 2;
    public static bool ValidReply(CombatTestReply reply) => Valid(reply.State?.CombatApproachReach) && reply.Version == ReplyVersion(reply.State);
}

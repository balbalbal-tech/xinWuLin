namespace Jianxia2.Shared;

// NEW finite reconstruction protocol, not recovered GS/Unity opcode numbers.
// Defining this contract does not register or enable the production task.
public static class Quest283Op
{
    public const ushort StateRequest = 2450, Open = 2451, Commit = 2452,
        Reply = 2453, Changed = 2454;
}

public static class Quest283Contract
{
    public const string Policy = "new-quest283-sequential-ordinary-whole-transaction-v1";
    public const string SourcePrizeSha256 = "2d0886728481f1f28d62b1bb35b8ca5f523c975e0767b7e5edfaa85fa951680f";
    public const int TaskId = 283;
    public const string TaskName = "加入门派-少林";
    public const string Yesou = "yesou", XuanCi = "xuan-ci";
    public const string Accept = "accept", Finish = "finish";
    public const int RpcTimeoutMilliseconds = 5000, MenuLifetimeMilliseconds = 30000;
}

public sealed record Quest283StateRequest : Versioned;

// The server validates current selected ownership and authority independently of
// these expectations. Neither a read nor an old menu grants permission to write.
public sealed record Quest283OpenRequest : Versioned
{
    public string NpcKey { get; init; } = "";
    public int Generation { get; init; }
    public long ExpectedActorRevision { get; init; }
    public long ExpectedPlayerRevision { get; init; }
    public long ExpectedPositionRevision { get; init; }
    public string MovementSession { get; init; } = "";
    public string MapEpoch { get; init; } = "";
}

public sealed record Quest283CommitRequest : Versioned
{
    // Durable identity for this single immutable mutation. RequestId is only the
    // transport RPC correlation; retries must retain OperationId AND its body.
    public string OperationId { get; init; } = "";
    public string Action { get; init; } = "";
    public string MenuToken { get; init; } = "";
    public int Generation { get; init; }
    public long ExpectedActorRevision { get; init; }
    public long ExpectedPlayerRevision { get; init; }
    public long ExpectedPositionRevision { get; init; }
    public string MovementSession { get; init; } = "";
    public string MapEpoch { get; init; } = "";
}

public sealed record Quest283Menu(string Token, string NpcKey, string NpcName,
    uint SourceSpawnId, uint SourceEntryId, string Action, long ActorRevision,
    long PlayerRevision, long PositionRevision, long ExpiresUnixMs);

public sealed record Quest283State
{
    public string Policy { get; init; } = Quest283Contract.Policy;
    public string SourcePrizeSha256 { get; init; } = Quest283Contract.SourcePrizeSha256;
    public int QuestId { get; init; } = Quest283Contract.TaskId;
    public bool Enabled { get; init; }
    public bool Saved { get; init; }
    public uint CharacterId { get; init; }
    public int Generation { get; init; }
    public long ActorRevision { get; init; }
    public long PlayerRevision { get; init; }
    public long PositionRevision { get; init; }
    public int GsMap { get; init; }
    public int ClientMap { get; init; }
    public string MovementSession { get; init; } = "";
    public string MapEpoch { get; init; } = "";
    // Historical state is still explicit if the operator disables new writes.
    public string Phase { get; init; } = "unaccepted";
    public string Code { get; init; } = "";
    public long Experience { get; init; }
    public int Sect { get; init; }
    // Display-only task projection. This is NOT a StarterStoryState and must
    // never pass through or weaken the original finite twenty-task envelope.
    public StarterStoryTaskState Task { get; init; } = null!;
    public string AcceptanceOperationId { get; init; } = "";
    public string AcceptanceReceiptSha256 { get; init; } = "";
    public string CompletionOperationId { get; init; } = "";
    public string CompletionReceiptSha256 { get; init; } = "";
    // Actual historical receipt delta (0..500 at the experience cap), not a
    // proposed reward, current inventory quantity, or client-side award.
    public long CompletionExperience { get; init; }
    public Quest283Menu? Menu { get; init; }
}

public sealed record Quest283Reply : Versioned
{
    public ushort RequestOpcode { get; init; }
    public bool Accepted { get; init; }
    public bool Saved { get; init; }
    public bool WasReplay { get; init; }
    public string Code { get; init; } = "";
    public string OperationId { get; init; } = "";
    public Quest283State? State { get; init; }
}

// A Changed may refresh/revoke an already-known same-owner snapshot. It must
// have empty RequestId and no Menu, never open UI or acknowledge a pending write.
public sealed record Quest283Changed : Versioned
{
    public Quest283State State { get; init; } = new();
}

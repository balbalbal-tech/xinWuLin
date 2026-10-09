namespace Jianxia2.Shared;

// NEW finite round-trip wire contract. No original GS opcode claim.
public static class FactionTravelOp
{
    public const ushort StateRequest = 2440, Open = 2441, Commit = 2442,
        Ready = 2443, Reply = 2444, Changed = 2445;
}

public static class FactionTravelContract
{
    public const string Policy = "new-faction-shaolin-roundtrip-v1";
    public const string Depart = "to-shaolin", Return = "return-departure";
    public const string Guide = "sect-guide", JingYuan = "jing-yuan", XuanCi = "xuan-ci";
    public const int TokenHexLength = 64, OperationIdLength = 32;
    // Separate semantic descriptor for the unchanged existing Quanzhou coordinate policy.
    public const string QuanzhouSemanticCanonical = "new-quanzhou-gs100-unity10025-v1|1|gs100|client10025|q16.16|anchor1607,2970=125.55599975585938,52.40060043334961|scale0.32,-0.16|native-nav-source:586871d03e094f9f70f80ab5746b73ec350618a083ce6e4f5ed1b288de35b4bb";
    public const string QuanzhouSemanticSha256 = "e02ad97954ae3c442b31247a897f5a2d3229c5223848337c894e65fd8ddff592";
    public const string ShaolinSemanticSha256 = "86ef6329196653fcd6d0c3afd48cd9f66ee40e5582564b6b59b75433f861d18a";
}

public sealed record FactionTravelStateRequest : Versioned
{
    // Empty asks current state. Nonempty queries this owner's persisted operation,
    // while the returned map always describes CURRENT authority, never an old receipt map.
    public string OperationId { get; init; } = "";
}

public sealed record FactionTravelOpenRequest : Versioned
{
    public string NpcKey { get; init; } = "";
    public int Generation { get; init; }
    public long ExpectedPlayerRevision { get; init; }
    public string MovementSession { get; init; } = "";
}

public sealed record FactionTravelCommitRequest : Versioned
{
    public string OperationId { get; init; } = "";
    public string Action { get; init; } = "";
    public int Generation { get; init; }
    public long ExpectedActorRevision { get; init; }
    public long ExpectedPlayerRevision { get; init; }
    public string MovementSession { get; init; } = "";
    // Normal menu token, OR the exact current MapLoadToken when RecoveryReturnAllowed.
    // Neither this token nor Ready grants ownership; the server rechecks the selected peer.
    public string MenuToken { get; init; } = "";
}

public sealed record FactionTravelReadyRequest : Versioned
{
    public int Generation { get; init; }
    public string MapLoadToken { get; init; } = "";
    public string MapEpoch { get; init; } = "";
    public string MovementSession { get; init; } = "";
    public int GsMap { get; init; }
    public int ClientMap { get; init; }
    public string ProfileId { get; init; } = "";
    public int ProfileRevision { get; init; }
    public string ProfileSemanticSha256 { get; init; } = "";
    public string NavigationSha256 { get; init; } = "";
}

public sealed record FactionTravelMenu(string Token, string NpcKey, string Action, long ExpiresUnixMs);

public sealed record FactionTravelState
{
    public uint CharacterId { get; init; }
    public int Generation { get; init; }
    public long PlayerRevision { get; init; }
    public long ActorRevision { get; init; }
    public bool Enabled { get; init; }
    public bool Saved { get; init; }
    public string Policy { get; init; } = FactionTravelContract.Policy;
    // "disabled", "loading", "ready", or "reconnect". Only ready permits gameplay writes.
    public string Phase { get; init; } = "disabled";
    public string Code { get; init; } = "";
    public int GsMap { get; init; }
    public int ClientMap { get; init; }
    public string ProfileId { get; init; } = "";
    public int ProfileRevision { get; init; }
    public string ProfileSemanticSha256 { get; init; } = "";
    // Existing legacy field meaning: exact binary navigation gzip hash, NOT semantic hash.
    public string NavigationSha256 { get; init; } = "";
    public string MapEpoch { get; init; } = "initial";
    public string MovementSession { get; init; } = "";
    public string MapLoadToken { get; init; } = "";
    public bool Away { get; init; }
    public bool RecoveryReturnAllowed { get; init; }
    public string JourneyId { get; init; } = "";
    public string LastOperationId { get; init; } = "";
    public string LastReceiptSha256 { get; init; } = "";
    public string QueriedOperationId { get; init; } = "";
    public bool QueriedOperationCommitted { get; init; }
    public string QueriedOperationAction { get; init; } = "";
    public string QueriedReceiptSha256 { get; init; } = "";
    public FactionTravelMenu? Menu { get; init; }
}

public sealed record FactionTravelReply : Versioned
{
    public ushort RequestOpcode { get; init; }
    public bool Accepted { get; init; }
    public bool Saved { get; init; }
    public bool WasReplay { get; init; }
    public string Code { get; init; } = "";
    public FactionTravelState? State { get; init; }
}

public sealed record FactionTravelChanged : Versioned
{
    public FactionTravelState State { get; init; } = new();
}

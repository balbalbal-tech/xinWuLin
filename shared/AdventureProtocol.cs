namespace Jianxia2.Shared;

// Explicit NEW normal-player onboarding and world contract. No original GS opcode
// or creation defaults are inferred from these records.
public static class AdventureOp
{
    public const ushort CreationCatalogRequest=2000, CreationCatalog=2001, Create=2002,
        CreateResult=2003, WorldRequest=2004, World=2005;
}
public sealed record AdventureCreationChoice(uint AppearanceId,string Gender,string Name,
    string PolicyId = "", int PolicyVersion = 0, string PolicySha256 = "");
public sealed record AdventureCreationCatalog : Versioned
{
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public OrdinaryQuest293Identity? Quest293Offer {get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public OrdinaryHeadgearFocusIdentity? HeadgearFocusOffer {get;init;}
    public bool Enabled{get;init;} public bool CanCreate{get;init;} public string Code{get;init;}="";
    public string PolicyId{get;init;}=""; public int PolicyVersion{get;init;} public string PolicySha256{get;init;}="";
    public int MaximumCharacters{get;init;} public int OwnedCharacters{get;init;}
    public IReadOnlyList<AdventureCreationChoice> Choices{get;init;}=[];
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public OrdinaryRestIdentity? RestOffer {get;init;}
}
public sealed record AdventureCreateRequest : Versioned
{
    // Stable for one creation intent, including a retry after a lost reply.
    public string CreationId{get;init;}=""; public string Name{get;init;}="";
    public uint AppearanceId{get;init;} public string Gender{get;init;}="";
    public string PolicyId{get;init;}=""; public int PolicyVersion{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public OrdinaryRestIdentity? RestIntent {get;init;}
}
public sealed record AdventureCreateResult : Versioned
{
    public ushort RequestOpcode{get;init;}=AdventureOp.Create;
    public bool Accepted{get;init;} public bool Saved{get;init;} public string Code{get;init;}="";
    public uint CharacterId{get;init;} public bool WasReplay{get;init;}
    public IReadOnlyList<CharacterSummary> Characters{get;init;}=[];
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public OrdinaryRestIdentity? CreatedRestIdentity {get;init;}
}
public sealed record AdventurePlayerSummary
{
    public uint CharacterId{get;init;} public int CharacterGeneration{get;init;} public long Revision{get;init;}
    public uint AppearanceId{get;init;} public string Gender{get;init;}=""; public int Sect{get;init;} public int Route{get;init;}
    public int Hp{get;init;} public int MaxHp{get;init;} public long Experience{get;init;}
    public string PolicyId{get;init;}=""; public int PolicyVersion{get;init;} public string PolicySha256{get;init;}="";
}
public sealed record AdventureVisiblePlayer(uint CharacterId,int CharacterGeneration,string Name,uint AppearanceId,
    string Gender,int Level,int Hp,int MaxHp,long PositionRevision,Vec3 Position,Vec3 Destination,bool Moving);
public sealed record AdventureVisibleNpc(string Key,string Name,string ModelResource,Vec3 Position,float HeadingDegrees,
    bool CanContact,bool InteractionImplemented);
public sealed record AdventureWorldState : Versioned
{
    // Explicit server-owned isolated test contract; ordinary worlds leave this empty.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? CombatTestPolicy {get;init;}
    public uint CharacterId{get;init;} public int CharacterGeneration{get;init;} public long Sequence{get;init;}
    public string PolicyId{get;init;}=""; public int PolicyVersion{get;init;} public string NavigationSha256{get;init;}="";
    public int GsMap{get;init;} public int ClientMap{get;init;} public string MapName{get;init;}="";
    public bool Saved{get;init;} public AdventurePlayerSummary Self{get;init;}=new();
    public AdventureMovementState? Movement{get;init;}
    public IReadOnlyList<AdventureVisiblePlayer> Players{get;init;}=[];
    public IReadOnlyList<AdventureVisibleNpc> Npcs{get;init;}=[];
}

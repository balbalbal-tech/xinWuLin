namespace Jianxia2.Shared;

// NEW bounded business protocol. Never source GS opcodes or a worlddb schema.
public static class BusinessOp
{
    public const ushort StateRequest=1900,State=1901,NpcOpen=1902,NpcChoose=1903,NpcClose=1904,Result=1905,EventsRequest=1906,Event=1907,EventsPage=1908;
}
public sealed record BusinessNpcIdentity(string Key,int Generation);
public sealed record BusinessOpenRequest:Versioned{public BusinessNpcIdentity? Npc{get;init;}}
public sealed record BusinessChooseRequest:Versioned{public BusinessNpcIdentity? Npc{get;init;}public string Session{get;init;}="";public int Revision{get;init;}public string Option{get;init;}="";}
public sealed record BusinessEventsRequest:Versioned{public long After{get;init;}}
public sealed record BusinessOption(string Token,string Text,bool Available,string? UnavailableReason);
public sealed record BusinessDialogue(string Session,int Revision,string Title,IReadOnlyList<BusinessOption> Options);
public sealed record BusinessSkill(int Id,int Level,int Maximum);
public sealed record BusinessPresentationStation(string Id,int Version,string ConfigurationSha256);
public static class BusinessPresentationContract
{
    public const string StationId="new-li-feng-shou-quanzhou-station-v1";
    public const int Version=1;
    public const string ConfigurationSha256="e82ed8eb53829e81cc78f55b5f8a18d8f9e4e7e8bb2f89cddc22dbb02dfdfa52";
}
public sealed record BusinessActorState:Versioned
{
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public AdventurePlayerSummary? Adventure{get;init;}
    public BusinessPresentationStation? PresentationStation{get;init;}
    public string RuntimeMode{get;init;}="gs-business-lua55-online-v1";public uint CharacterId{get;init;}public int Generation{get;init;}public string Name{get;init;}="";public string InitializationProvenance{get;init;}="";public int Level{get;init;}
    public int GsMap{get;init;}public string MapName{get;init;}="";public int X{get;init;}public int Y{get;init;}public string CoordinateSpace{get;init;}="GS script integers; no 3D projection verified";
    public long Revision{get;init;}public long? Cash{get;init;}public long? ForgetTask1941{get;init;}public IReadOnlyList<long>? Recipes{get;init;}public IReadOnlyList<BusinessSkill> Skills{get;init;}=[];
    public int? FightState{get;init;}public long? PartyId{get;init;}public bool TravelKnown{get;init;}public bool Saved{get;init;}public bool CanContactLiFengShou{get;init;}
}
public sealed record BusinessResult:Versioned
{
    public uint CharacterId{get;init;}public ushort RequestOpcode{get;init;}public bool ScriptSucceeded{get;init;}public bool Saved{get;init;}public string Code{get;init;}="";public BusinessDialogue? Dialogue{get;init;}
}
public sealed record BusinessEvent:Versioned
{
    public uint CharacterId{get;init;}public long Sequence{get;init;}public int ChoiceCount{get;init;}public string Kind{get;init;}="";public string Text{get;init;}="";public string SourceTextBase64{get;init;}="";public int SkillId{get;init;}public long Value{get;init;}public int X{get;init;}public int Y{get;init;}
}
public sealed record BusinessEventsPage:Versioned{public uint CharacterId{get;init;}public long Cursor{get;init;}public bool More{get;init;}public bool RetainedHistoryGap{get;init;}}

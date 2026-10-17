using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// NEW opt-in practice inventory. These are not original mobile opcodes.
public static class MobileMedicineOp
{
    public const ushort StateRequest=2900,Open=2901,Claim=2902,State=2903,Reply=2904;
}
public record MobileMedicineOpenRequest:Versioned
{
    [JsonRequired] public int Generation{get;init;}
    [JsonRequired] public string MovementSession{get;init;}="";
    [JsonRequired] public long PositionRevision{get;init;}
}
public sealed record MobileMedicineClaimRequest:MobileMedicineOpenRequest
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool HpMedicine{get;init;}
    [JsonRequired] public string LearningToken{get;init;}="";
    [JsonRequired] public long ExpectedActorRevision{get;init;}
    [JsonRequired] public long ExpectedPlayerRevision{get;init;}
}
public sealed record MobileMedicineInventoryItem(long SourceInstanceId,int SourceGeneration,uint WireGuid,uint SerialNumber,int Storage,uint Slot,uint Count,uint DisplayTypeId);
public sealed record MobileMedicineState:Versioned
{
    public uint CharacterId{get;init;}
    public int Generation{get;init;}
    public string MovementSession{get;init;}="";
    public long Revision{get;init;}
    public long LastUseSequence{get;init;}
    public long UseAttemptSequence{get;init;}
    public long ActorRevision{get;init;}
    public long PlayerRevision{get;init;}
    public long PositionRevision{get;init;}
    public bool Enabled{get;init;}
    public bool Saved{get;init;}
    public bool Claimed{get;init;}
    public bool CanClaim{get;init;}
    public bool CanUse{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool HpClaimed{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool CanClaimHp{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool CanUseHp{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public long HpLastUseSequence{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobileMedicineInventoryItem? HpItem{get;init;}
    public string LearningToken{get;init;}="";
    public long ContactExpiresUnixMs{get;init;}
    public string Code{get;init;}="";
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobileMedicineInventoryItem? Item{get;init;}
}
public sealed record MobileMedicineReply:Versioned
{
    public ushort RequestOpcode{get;init;}
    public long UseAttemptSequence{get;init;}
    public bool Accepted{get;init;}
    public bool Saved{get;init;}
    public bool WasReplay{get;init;}
    public string Code{get;init;}="";
    public MobileMedicineState? State{get;init;}
}

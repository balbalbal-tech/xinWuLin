using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// NEW bounded Root test supply and one-use authorization. Original88 stays unchanged.
public sealed record MobileRootMedicineItem(long SourceInstanceId,int SourceGeneration,uint WireGuid,uint SerialNumber,
    int Storage,uint Slot,uint Count,uint DisplayTypeId);
public sealed record MobileRootMedicineGrantReceipt(string PolicyId,int PolicyVersion,string OperationId,string RequestHash,
    uint CharacterId,int Generation,string MovementSession,int MapId,long AcceptedMs,long PlayerRevision,long ActorRevision,
    long MetricRevision,MobileRootMedicineItem[] Items);
public sealed record MobileRootMedicineUseReceipt(string PolicyId,int PolicyVersion,long Sequence,string OperationId,string RequestHash,
    uint CharacterId,int Generation,string MovementSession,int MapId,long AcceptedMs,long RevisionBefore,long RevisionAfter,
    MobileRootMedicineItem ItemBefore,MobileRootMedicineItem? ItemAfter,int HpBefore,int HpAfter,int MaxHp,
    int MpBefore,int MpAfter,int MaxMp,long PlayerRevision,long ActorRevision,long MetricRevision)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public MobileMedicineExecution? Execution{get;init;}
}
public sealed record MobileRootMedicineAuthorization(string OperationId,string RequestHash,long MedicineRevision,
    MobileRootMedicineItem Item,long ExpiresUnixMs)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public MobileMedicineExecution? Execution{get;init;}
}
public sealed record MobileRootMedicineRequest:Versioned
{
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public int ExecutionVersion{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public string? DefinitionSha256{get;init;}
    public string Action{get;init;}="state"; // state / supply / use
    public uint CharacterId{get;init;}
    public int Generation{get;init;}
    public string MovementSession{get;init;}="";
    public int MapId{get;init;}
    public long ExpectedMedicineRevision{get;init;}
    public long ExpectedPlayerRevision{get;init;}
    public MobileRootMedicineItem? Item{get;init;}
}
public sealed record MobileRootMedicineState:Versioned
{
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public string? ExecutionPhase{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public int ExecutionOwnerVersion{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public long ExecutionEpoch{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public MobileMedicineExecution? ConfiguredOffer{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public ConfiguredMedicineGrantV3? ConfiguredGrant{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public int ConfiguredUsed{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public bool CanSupplyConfigured{get;init;}

    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public MobileMedicineExecution[]? ExecutionDefinitions{get;init;}
    public string PolicyId{get;init;}=MobileRootMedicineContract.PolicyId;
    public int PolicyVersion{get;init;}=1;
    public uint CharacterId{get;init;}
    public int Generation{get;init;}
    public string MovementSession{get;init;}="";
    public int MapId{get;init;}
    public long StateSequence{get;init;}
    public long Revision{get;init;}
    public long PlayerRevision{get;init;}
    public long PositionRevision{get;init;}
    public bool Granted{get;init;}
    public bool Saved{get;init;}
    public bool CanSupply{get;init;}
    public bool Busy{get;init;}
    public int Hp{get;init;}
    public int MaxHp{get;init;}
    public int Mp{get;init;}
    public int MaxMp{get;init;}
    public int HpUsed{get;init;}
    public int MpUsed{get;init;}
    public string Code{get;init;}="";
    public MobileRootMedicineItem[] Items{get;init;}=[];
}
public sealed record MobileRootMedicineReply:Versioned
{
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public ConfiguredMedicineGrantV3? ConfiguredGrant{get;init;}

    public string PolicyId{get;init;}=MobileRootMedicineContract.PolicyId;
    public int PolicyVersion{get;init;}=1;
    public string Action{get;init;}="";
    public string Stage{get;init;}=""; // authorized / completed / rejected
    public uint CharacterId{get;init;}
    public int Generation{get;init;}
    public string MovementSession{get;init;}="";
    public int MapId{get;init;}
    public bool Accepted{get;init;}
    public bool Saved{get;init;}
    public bool WasReplay{get;init;}
    public string Code{get;init;}="";
    public MobileRootMedicineAuthorization? Authorization{get;init;}
    public MobileRootMedicineGrantReceipt? Grant{get;init;}
    public MobileRootMedicineUseReceipt? Use{get;init;}
    public MobileRootMedicineState? State{get;init;}
}
public static class MobileRootMedicineContract
{
    public const ushort Request=2967,State=2968,Reply=2969;
    public const string PolicyId="NEW-root-explicit-once-hpmp100-source60-four-stacks-v1";
    public const string PendingError="root_medicine_pending",DeadError="root_medicine_dead",FullError="root_medicine_full";
    public const string StaleError="root_medicine_stale",SupplyError="root_medicine_already_supplied";
    public const int QuantityPerKind=100,MaximumStack=99,MaximumUses=200,AuthorizationMilliseconds=5000;
    public const string CanonicalRules="source-GS1,0,42-xuming34501-and1,0,45-wuchang34511;source60percent-multiply-then-divide-and-clamp;"+
        "NEW-Root-exactHP105-MP110-normalPK0-override0-attr9b0;source-normal-cooldown-skipped-no-invented1080or3240-unit;"+
        "NEW-explicit-K-once-each100-four-real99plus1-stacks-instance4to7-generation1;four-actual-free-slots-or-no-write;"+
        "legacy-null-compatible-no-cold-or-reselect-refill;NEW-one-use-authorize-then-original88-exact-stack-once;"+
        "RequestId-operation-and-hash-owner-scope-revision;full-dead-pending-stale-failure-no-consumption;"+
        "same-owner-wholecommit-quantity-minus1-and-resource-recovery;other-resource-CD-Gas-RNG-monsters-unchanged;"+
        "commit-before109or103-then85-then89-then-final-receipt;scope-exit-or-death-retires-unconsumed-authorization";
    public static string OperationIdFor(MobileRootMedicineRequest r)=>Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes("root-medicine|"+r.MovementSession+"|"+r.RequestId)));
    public static string RequestHashFor(MobileRootMedicineRequest r)=>Convert.ToHexString(SHA256.HashData(WireJson.Encode(r)));
    public static bool Hash(string? s)=>s is{Length:64}&&s.All(char.IsAsciiHexDigit);
    public static bool Scope(uint character,int generation,string? session,int map)=>character is>0 and<=0x00ffffff&&generation>0&&session is{Length:32}&&session.All(char.IsAsciiHexDigit)&&map is 25 or 8;
    public static bool IsHp(long instance)=>instance is 4 or 5;
    public static uint InitialQuantity(long instance)=>instance is 4 or 6?99u:instance is 5 or 7?1u:0u;
    public static uint WireGuid(uint character,long instance)=>character is>0 and<=0x00ffffff&&instance is>=4 and<=7?checked(((uint)(0x63+instance)<<24)|character):throw new ArgumentOutOfRangeException();
    public static bool IsItemValid(MobileRootMedicineItem? i,uint character)=>i is not null&&character is>0 and<=0x00ffffff&&
        i.SourceInstanceId is>=4 and<=7&&i.SourceGeneration==1&&i.WireGuid==WireGuid(character,i.SourceInstanceId)&&i.SerialNumber==i.WireGuid&&
        i.Storage==1&&i.Slot<64&&i.Count>=1&&i.Count<=InitialQuantity(i.SourceInstanceId)&&i.DisplayTypeId==(IsHp(i.SourceInstanceId)?34501u:34511u);
    public static bool IsStateValid(MobileRootMedicineState? s)=>s is not null&&s.PolicyId==PolicyId&&s.PolicyVersion==1&&s.ExecutionDefinitions is null&&s.ConfiguredGrant is null&&s.ConfiguredUsed==0&&!s.CanSupplyConfigured&&s.ExecutionPhase is null&&s.ExecutionOwnerVersion==0&&s.ExecutionEpoch==0&&s.ConfiguredOffer is null&&Scope(s.CharacterId,s.Generation,s.MovementSession,s.MapId)&&
        s.StateSequence>0&&s.PlayerRevision>0&&s.PositionRevision>0&&s.MaxHp==105&&s.Hp is>=0 and<=105&&s.MaxMp==110&&s.Mp is>=0 and<=110&&
        s.HpUsed is>=0 and<=100&&s.MpUsed is>=0 and<=100&&s.Items is{Length:<=4}&&s.Items.All(i=>IsItemValid(i,s.CharacterId))&&
        s.Items.Select(i=>i.SourceInstanceId).Distinct().Count()==s.Items.Length&&s.Items.Select(i=>i.Slot).Distinct().Count()==s.Items.Length&&
        (s.Granted?s.Revision==1L+s.HpUsed+s.MpUsed&&s.Items.Where(i=>IsHp(i.SourceInstanceId)).Sum(i=>(long)i.Count)==100-s.HpUsed&&s.Items.Where(i=>!IsHp(i.SourceInstanceId)).Sum(i=>(long)i.Count)==100-s.MpUsed:
            s.Revision==0&&s.HpUsed==0&&s.MpUsed==0&&s.Items.Length==0)&&(!s.CanSupply||!s.Granted&&s.Saved&&!s.Busy&&s.Hp>0);
    public static bool IsGrantValid(MobileRootMedicineGrantReceipt? r)=>r is not null&&r.PolicyId==PolicyId&&r.PolicyVersion==1&&Hash(r.OperationId)&&Hash(r.RequestHash)&&
        Scope(r.CharacterId,r.Generation,r.MovementSession,r.MapId)&&r.AcceptedMs>=0&&r.PlayerRevision>1&&r.ActorRevision>1&&r.MetricRevision>1&&
        r.Items is{Length:4}&&r.Items.All(i=>IsItemValid(i,r.CharacterId)&&i.Count==InitialQuantity(i.SourceInstanceId))&&
        r.Items.Select(i=>i.SourceInstanceId).Order().SequenceEqual(new long[]{4,5,6,7})&&r.Items.Select(i=>i.Slot).Distinct().Count()==4;
    public static bool IsUseValid(MobileRootMedicineUseReceipt? r)=>r is not null&&r.PolicyId==PolicyId&&r.PolicyVersion==1&&r.Execution is null&&Hash(r.OperationId)&&Hash(r.RequestHash)&&
        Scope(r.CharacterId,r.Generation,r.MovementSession,r.MapId)&&r.Sequence is>=1 and<=MaximumUses&&r.RevisionBefore==r.Sequence&&r.RevisionAfter==r.RevisionBefore+1&&
        r.AcceptedMs>=0&&r.PlayerRevision>1&&r.ActorRevision>1&&r.MetricRevision>1&&IsItemValid(r.ItemBefore,r.CharacterId)&&
        (r.ItemBefore.Count==1?r.ItemAfter is null:r.ItemAfter==(r.ItemBefore with{Count=r.ItemBefore.Count-1}))&&
        r.MaxHp==105&&r.HpBefore is>=1 and<=105&&r.MaxMp==110&&r.MpBefore is>=0 and<=110&&
        (IsHp(r.ItemBefore.SourceInstanceId)?r.HpBefore<105&&r.HpAfter==Math.Min(105,r.HpBefore+63)&&r.MpAfter==r.MpBefore:
            r.MpBefore<110&&r.MpAfter==Math.Min(110,r.MpBefore+66)&&r.HpAfter==r.HpBefore);
}

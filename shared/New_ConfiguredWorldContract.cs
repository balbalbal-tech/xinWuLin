using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;

/// <summary>Independent NEW runtime namespace. RuntimeMapId is never an original GS ID.</summary>
public static class NewConfiguredWorldContract
{
    public const string Profile="new-configured-world-v1";
    public const int Version=1,RuntimeMapOffset=1_000_000,MaximumMaps=4096;
    public const ushort JoinRequest=63000,JoinResult=63001,MoveRequest=63002,State=63003,TravelRequest=63004,Rejected=63005,Roster=63006;
    public const double PortalContactRadius=2,MaximumPathLength=256,Speed=6;
    public const int MaximumPathPoints=256;
    public const string NavigationReady="NativeNavigationAvailable";
    public static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web)
    {UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=16};
    public static int RuntimeMapId(uint clientMapId)=>clientMapId is >0 and <=65535?checked(RuntimeMapOffset+(int)clientMapId):throw new InvalidDataException("configured_world_client_map_id");
    public static bool Finite(double value)=>double.IsFinite(value)&&Math.Abs(value)<=100000;
    public static bool ResourceNameValid(string value)=>value is{Length:>0 and <=128}&&value.Trim()==value&&value.All(c=>char.IsAsciiLetterOrDigit(c)||c is '_' or ' ');
    public static void Validate(NewConfiguredWorldPosition value)
    {
        if(value.RuntimeMapId!=RuntimeMapId(value.ClientMapId)||value.MapEpoch<1||value.Revision<1||!Finite(value.X)||!Finite(value.Z))
            throw new InvalidDataException("configured_world_position");
    }
}
public sealed record NewConfiguredMap(uint ClientMapId,int RuntimeMapId,uint SceneId,string ResourceName,string DisplayName,
    bool IsWild,string Availability,string? NavigationSha256,double? EntryX,double? EntryZ,string? EntryPolicy,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] NewConfiguredRoadCandidateSelection? ExperimentalNavigation=null)
{
    [JsonIgnore] public string SceneIdentity=>$"Assets/AssetUse/Scene/{ResourceName}.unity";
    [JsonIgnore] public string ResourceDirectory=>$"res://assets/maps/{ResourceName}";
}
public sealed record NewConfiguredWorldConfiguration(int Version,string Profile,string UnityRevision,string WorlddbSha256,
    string MapIdentityPolicy,bool OriginalGsPairingRecovered,NewConfiguredMap[] Maps);
public sealed record NewConfiguredWorldPosition(uint ClientMapId,int RuntimeMapId,long MapEpoch,long Revision,double X,double Z);
public sealed record NewConfiguredPortal(string Key,uint SourceClientMapId,uint SpawnId,uint PrototypeId,string Name,
    double X,double Z,uint TargetClientMapId,uint TeleportPointId,double TargetX,double TargetZ,string Rule,
    uint SourceMapType=1,uint TargetMapType=1);
public sealed record NewConfiguredPortalStatus(NewConfiguredPortal Portal,bool Available,string Code);
public sealed record NewConfiguredWorldJoinRequest(int Version,string Profile,string Account,string CharacterName,string CatalogSha256,string AccessToken,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? NpcSourceSha256=null,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? QuestPolicySha256=null,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? CombatMode=null,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? CombatRegistrySha256=null,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? GuideMode=null,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? GuidePolicyId=null,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? ManualLevelMode=null)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? TravelResultMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public NewDefault1267Agreement? Default1267 { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public NewKillExperienceAgreement? KillExperience { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? ObservedPreparedStrikeMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? WindupFeedbackMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? WindupPresentationMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? FieldAiMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? FieldAiPolicyIdentity { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? NpcStatusMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? PlayerHealthMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public bool? PlayerHealthTransferEnabled { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? GenericTalkMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? GenericTalkBindingIdentity { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? DefaultGenericBindingIdentity { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? OrdinaryWarningMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? OrdinaryMotionMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? InventoryReadMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? TrainingEquipmentMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? RecordedQuestLogMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? DirectorySelectionId { get; init; }
}
public sealed record NewConfiguredWorldJoinResult(bool Accepted,string Code,string CatalogSha256,NewConfiguredWorldPosition? Position,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? NpcSourceSha256=null,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? QuestPolicySha256=null,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? CombatMode=null,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? CombatRegistrySha256=null,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? GuideMode=null,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? GuidePolicyId=null,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] long? GuideConnectionGeneration=null,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? All31CombatInstanceId=null,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? All31MapSubsetSha256=null,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? ManualLevelMode=null)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public NewTravelAgreement? TravelResultAgreement { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public NewDefault1267RootScope? Default1267 { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public NewKillExperienceAgreement? KillExperience { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? ObservedPreparedStrikeMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? OrdinaryPoseMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? OrdinaryReactionMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? OrdinaryReactionCharacterId { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? OrdinaryPlayerLifeMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? OrdinaryPlayerLifeCharacterId { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? OrdinaryPlayerLifeConnectionGeneration { get; init; }

    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? WindupFeedbackMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? WindupPresentationMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? FieldAiMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? FieldAiPolicyIdentity { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? NpcStatusMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? PlayerHealthMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public bool? PlayerHealthTransferEnabled { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? GenericTalkMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? GenericTalkBindingIdentity { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? DefaultGenericBindingIdentity { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? OrdinaryWarningMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? OrdinaryMotionMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? InventoryReadMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? TrainingEquipmentMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? RecordedQuestLogMode { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? FieldAiConnectionGeneration { get; init; }
}
public sealed record NewConfiguredWorldMoveRequest(long MapEpoch,long Revision,double TargetX,double TargetZ);
public sealed record NewConfiguredWorldTravelRequest(long MapEpoch,long Revision,string PortalKey);
public sealed record NewConfiguredWorldState(NewConfiguredWorldPosition Position)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public NewDefault1267RootScope? Default1267 { get; init; }
}
public sealed record NewConfiguredWorldRejected(string Code,long MapEpoch,long Revision,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] long? NpcRequestId=null);

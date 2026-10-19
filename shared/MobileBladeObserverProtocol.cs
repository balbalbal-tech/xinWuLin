namespace Jianxia2.Shared;

// NEW same-known-instance observer bridge. Version1 is source35 only; an explicit
// GloveGroup capability admits source36/38/39 under version2. These two controls
// correlate the original193/194/195/176/197; they do not grant owner casts.
public static class MobileBladeObserverContract
{
    public const ushort Start=2964,Impact=2965;
    public const string PolicyId="NEW-root35-current-known-observer-v1";
    public const int Version=1;
    public const string GloveGroupPolicyId="NEW-root-glove-group-current-known-observer-v2";
    public const int GloveGroupVersion=2;
    public static bool IsEpoch(string? value)=>value is{Length:32}&&value.All(char.IsAsciiHexDigit);
    public static bool IsDefinitionValid(MobileBladeActionDefinition? value)=>
        value is{Level:1,ChantMilliseconds:0,ChannelMilliseconds:166,CastMilliseconds:300,NormalStopMilliseconds:1000}&&
        (value.SourceSkillId,value.DisplaySkillId) is (35,11069) or (36,11070) or (38,11072) or (39,11073)&&
        MobileBladeRootCombatContract.IsDefinitionShapeValid(value);
    public static bool RequiresGloveGroupCapability(MobileBladeActionDefinition? value)=>
        IsDefinitionValid(value)&&value!.SourceSkillId is 36 or 38 or 39;
    public static string PolicyIdFor(MobileBladeActionDefinition value)=>IsDefinitionValid(value)?
        (RequiresGloveGroupCapability(value)?GloveGroupPolicyId:PolicyId):throw new ArgumentException("blade_observer_definition");
    public static int VersionFor(MobileBladeActionDefinition value)=>IsDefinitionValid(value)?
        (RequiresGloveGroupCapability(value)?GloveGroupVersion:Version):throw new ArgumentException("blade_observer_definition");
    public static bool IsPolicyValid(string? id,int version,MobileBladeActionDefinition? value)=>
        IsDefinitionValid(value)&&id==PolicyIdFor(value!)&&version==VersionFor(value!);
    public static bool IsStartValid(MobileBladeObserverStart? value)=>value is not null&&
        IsPolicyValid(value.PolicyId,value.PolicyVersion,value.Definition)&&IsEpoch(value.PublicationId)&&
        value.ObserverCharacterId>0&&value.ObserverGeneration>0&&IsEpoch(value.ObserverMovementSession)&&value.MapId==8&&
        value.CasterUid>0&&value.CasterUid!=value.ObserverCharacterId&&value.CasterCharacterGeneration>0&&value.CasterCreationGeneration>0&&
        IsEpoch(value.TargetSessionEpoch)&&value.TargetCreationGeneration>0&&value.CastSerial>0&&
        (value.CastInstance>>32)==value.CasterUid&&(value.CastInstance&uint.MaxValue)>0&&IsDefinitionValid(value.Definition)&&
        (value.RuntimeMode switch
        {
            MobileBladeRootCombatContract.RuntimeMode=>value.TargetUid==28732&&value.TargetHealth is null&&value.MaximumHp==144,
            MobileBladeRootFieldContract.RuntimeMode=>MobileBladeRootFieldContract.IsTarget(value.TargetUid)&&value.TargetHealth is null&&value.MaximumHp==144,
            MobileBladeRootEnduranceContract.RuntimeMode=>value.TargetUid==28732&&value.TargetHealth==MobileBladeRootEnduranceContract.TargetHealth&&value.MaximumHp==1440,
            _=>false
        });
    public static bool IsImpactValid(MobileBladeObserverImpact? value,MobileBladeObserverStart? start)=>
        IsStartValid(start)&&value is not null&&value.PolicyId==start!.PolicyId&&value.PolicyVersion==start.PolicyVersion&&
        value.PublicationId==start!.PublicationId&&value.ObserverCharacterId==start.ObserverCharacterId&&
        value.ObserverGeneration==start.ObserverGeneration&&value.ObserverMovementSession==start.ObserverMovementSession&&value.MapId==start.MapId&&
        value.CasterUid==start.CasterUid&&value.CasterCreationGeneration==start.CasterCreationGeneration&&
        value.TargetSessionEpoch==start.TargetSessionEpoch&&value.Witness is{} w&&
        w.CastSerial==start.CastSerial&&w.CastInstance==start.CastInstance&&w.DefinitionId==start.Definition!.DefinitionId&&
        w.TargetUid==start.TargetUid&&w.TargetCreationGeneration==start.TargetCreationGeneration&&
        w.Ordinal==1&&w.FollowupSkipReason is null&&w.TargetHealth==start.TargetHealth&&w.MaximumHp==start.MaximumHp&&
        (start.RuntimeMode switch
        {
            MobileBladeRootCombatContract.RuntimeMode=>MobileBladeRootCombatContract.IsWitnessShapeValid(w),
            MobileBladeRootFieldContract.RuntimeMode=>MobileBladeRootFieldContract.IsWitnessShapeValid(w),
            MobileBladeRootEnduranceContract.RuntimeMode=>MobileBladeRootEnduranceContract.IsWitnessShapeValid(w),
            _=>false
        });
}
public sealed record MobileBladeObserverStart : Versioned
{
    public string PolicyId{get;init;}="";
    public int PolicyVersion{get;init;}
    public string PublicationId{get;init;}="";
    public uint ObserverCharacterId{get;init;}
    public int ObserverGeneration{get;init;}
    public string ObserverMovementSession{get;init;}="";
    public int MapId{get;init;}
    public string RuntimeMode{get;init;}="";
    public uint CasterUid{get;init;}
    public int CasterCharacterGeneration{get;init;}
    public long CasterCreationGeneration{get;init;}
    public string TargetSessionEpoch{get;init;}="";
    public uint TargetUid{get;init;}
    public long TargetCreationGeneration{get;init;}
    public uint CastSerial{get;init;}
    public ulong CastInstance{get;init;}
    public MobileBladeActionDefinition? Definition{get;init;}
    public MobileBladeTargetHealthPolicy? TargetHealth{get;init;}
    public long MaximumHp{get;init;}
}
public sealed record MobileBladeObserverImpact : Versioned
{
    public string PolicyId{get;init;}="";
    public int PolicyVersion{get;init;}
    public string PublicationId{get;init;}="";
    public uint ObserverCharacterId{get;init;}
    public int ObserverGeneration{get;init;}
    public string ObserverMovementSession{get;init;}="";
    public int MapId{get;init;}
    public uint CasterUid{get;init;}
    public long CasterCreationGeneration{get;init;}
    public string TargetSessionEpoch{get;init;}="";
    public MobileBladeRootImpactWitness? Witness{get;init;}
}

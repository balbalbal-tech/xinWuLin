namespace Jianxia2.Shared;

// NEW same-known-instance observer bridge. Version1 is source35 only; an explicit
// GloveGroup capability admits source36/38/39 under version2; Complete admits
// the remaining nine sealed definitions under version3. These two controls
// correlate the original193/194/195/176/197; they do not grant owner casts.
public static class MobileBladeObserverContract
{
    public const ushort Start=2964,Impact=2965;
    public const string PolicyId="NEW-root35-current-known-observer-v1";
    public const int Version=1;
    public const string GloveGroupPolicyId="NEW-root-glove-group-current-known-observer-v2";
    public const int GloveGroupVersion=2;
    public const string CompletePolicyId="NEW-root-complete-current-known-observer-v3";
    public const int CompleteVersion=3;
    public const string BasicAttackPolicyId="NEW-root-innate-basic-current-known-observer-v4";
    public const int BasicAttackVersion=4;
    public const string BladeBasicAttackPolicyId="NEW-root-innate-blade-basic-current-known-observer-v5";
    public const int BladeBasicAttackVersion=5;
    public static bool RequiresBladeBasicAttackCapability(MobileBladeActionDefinition? value)=>MobileBladeBladeBasicAttackContract.IsDefinitionShapeValid(value);
    public const string GloveBasicAttackPolicyId="NEW-root-innate-glove-basic-current-known-observer-v6";
    public const int GloveBasicAttackVersion=6;
    public static bool RequiresGloveBasicAttackCapability(MobileBladeActionDefinition? value)=>MobileBladeGloveBasicAttackContract.IsDefinitionShapeValid(value);
    public const string StaffBasicAttackPolicyId="NEW-root-innate-staff-basic-current-known-observer-v7";
    public const int StaffBasicAttackVersion=7;
    public static bool RequiresStaffBasicAttackCapability(MobileBladeActionDefinition? value)=>MobileBladeStaffBasicAttackContract.IsDefinitionShapeValid(value);
    public static bool IsEpoch(string? value)=>value is{Length:32}&&value.All(char.IsAsciiHexDigit);
    public static bool IsDefinitionValid(MobileBladeActionDefinition? value)=>
        MobileBladeBasicAttackContract.IsOrdinaryDefinitionShapeValid(value)||value is not null&&(value.SourceSkillId,value.DisplaySkillId) is
        (2359,1038) or (2360,11027) or (24,11036) or (27,11037) or (25,11040) or (28,11041) or (31,11038) or
        (35,11069) or (36,11070) or (38,11072) or (39,11073) or (41,11075) or (46,11046) or (42,11076) or (51,11058) or (1056,11931) or (2458,11926) or (116,11806) or (722,11026) or (2374,11063) or (2336,11802) or (2337,11803) or (2376,11065) or (107,11793) or (2367,11049) or (110,11798)&&
        MobileBladeRootCombatContract.IsDefinitionShapeValid(value);
    public static bool RequiresBasicAttackCapability(MobileBladeActionDefinition? value)=>MobileBladeBasicAttackContract.IsDefinitionShapeValid(value);
    public static bool RequiresGloveGroupCapability(MobileBladeActionDefinition? value)=>
        IsDefinitionValid(value)&&value!.SourceSkillId is 36 or 38 or 39;
    public static bool RequiresCompleteCapability(MobileBladeActionDefinition? value)=>
        IsDefinitionValid(value)&&value!.SourceSkillId is 2359 or 2360 or 24 or 27 or 25 or 28 or 31 or 41 or 46 or 42 or 51 or 1056 or 2458 or 116 or 722 or 2374 or 2336 or 2337 or 2376 or 107 or 2367 or 110;
    public static string PolicyIdFor(MobileBladeActionDefinition value)=>IsDefinitionValid(value)?
        (RequiresStaffBasicAttackCapability(value)?StaffBasicAttackPolicyId:RequiresGloveBasicAttackCapability(value)?GloveBasicAttackPolicyId:RequiresBladeBasicAttackCapability(value)?BladeBasicAttackPolicyId:RequiresBasicAttackCapability(value)?BasicAttackPolicyId:RequiresCompleteCapability(value)?CompletePolicyId:RequiresGloveGroupCapability(value)?GloveGroupPolicyId:PolicyId):throw new ArgumentException("blade_observer_definition");
    public static int VersionFor(MobileBladeActionDefinition value)=>IsDefinitionValid(value)?
        (RequiresStaffBasicAttackCapability(value)?StaffBasicAttackVersion:RequiresGloveBasicAttackCapability(value)?GloveBasicAttackVersion:RequiresBladeBasicAttackCapability(value)?BladeBasicAttackVersion:RequiresBasicAttackCapability(value)?BasicAttackVersion:RequiresCompleteCapability(value)?CompleteVersion:RequiresGloveGroupCapability(value)?GloveGroupVersion:Version):throw new ArgumentException("blade_observer_definition");
    public static bool IsPolicyValid(string? id,int version,MobileBladeActionDefinition? value)=>
        IsDefinitionValid(value)&&id==PolicyIdFor(value!)&&version==VersionFor(value!);
    public static bool IsStartValid(MobileBladeObserverStart? value)=>value is not null&&
        IsPolicyValid(value.PolicyId,value.PolicyVersion,value.Definition)&&IsEpoch(value.PublicationId)&&
        (!MobileSkillCostDomains.IsConfigured(value.Definition?.DefinitionId)||MobileSkillCostDomains.MatchesWorldDefinition(value.Definition,value.RuntimeMode))&&
        (!MobileBawangRootContract.IsBawang(value.Definition?.DefinitionId)||MobileBawangRootContract.MatchesWorldDefinition(value.Definition,value.RuntimeMode))&&
        (!MobileLiuheRootContract.IsLiuhe(value.Definition?.DefinitionId)||MobileLiuheRootContract.MatchesWorldDefinition(value.Definition,value.RuntimeMode))&&
        value.ObserverCharacterId>0&&value.ObserverGeneration>0&&IsEpoch(value.ObserverMovementSession)&&value.MapId==8&&
        value.CasterUid>0&&value.CasterUid!=value.ObserverCharacterId&&value.CasterCharacterGeneration>0&&value.CasterCreationGeneration>0&&
        IsEpoch(value.TargetSessionEpoch)&&value.TargetCreationGeneration>0&&value.CastSerial>0&&
        (value.CastInstance>>32)==value.CasterUid&&(value.CastInstance&uint.MaxValue)>0&&IsDefinitionValid(value.Definition)&&
        (!MobileGunsaoRootContract.IsGunsao(value.Definition!.DefinitionId)||
            MobileGunsaoRootContract.MatchesWorldDefinition(value.Definition,value.RuntimeMode==MobileBladeRootEnduranceContract.RuntimeMode))&&
        (!MobileMingjingRootContract.IsMingjing(value.Definition!.DefinitionId)||
            MobileMingjingRootContract.MatchesWorldDefinition(value.Definition,value.RuntimeMode==MobileBladeRootEnduranceContract.RuntimeMode))&&
        (value.RegisteredTarget is not null?value.RuntimeMode==MobileBladeRootEnduranceContract.RuntimeMode&&RegisteredSkillTargets.Valid(value.RegisteredTarget)&&RegisteredSkillTargets.Allows(value.Definition)&&value.RegisteredTarget.Uid==value.TargetUid&&value.RegisteredTarget.WorldEpoch==value.TargetSessionEpoch&&value.RegisteredTarget.CreationGeneration==value.TargetCreationGeneration&&value.TargetHealth==RegisteredSkillTargets.Health&&value.MaximumHp==144:value.RuntimeMode switch
        {
            MobileBladeRootCombatContract.RuntimeMode=>value.TargetUid==28732&&value.TargetHealth is null&&value.MaximumHp==144,
            MobileBladeRootFieldContract.RuntimeMode=>MobileBladeRootFieldContract.IsTarget(value.TargetUid)&&value.TargetHealth is null&&value.MaximumHp==144,
            MobileBladeRootEnduranceContract.RuntimeMode=>MobileBladeEnduranceCampContract.IsTarget(value.TargetUid)&&value.TargetHealth==MobileBladeRootEnduranceContract.TargetHealth&&value.MaximumHp==MobileBladeRootEnduranceContract.TargetHealth.MaxHp,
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
        MobileBladeRootCombatContract.MatchesImpactOrdinal(start.Definition,w.Ordinal)&&w.TargetHealth==start.TargetHealth&&w.MaximumHp==start.MaximumHp&&
        (start.RegisteredTarget is not null?w.RegisteredTarget==start.RegisteredTarget&&RegisteredSkillTargets.Witness(w,start.Definition):start.RuntimeMode switch
        {
            MobileBladeRootCombatContract.RuntimeMode=>MobileBladeRootCombatContract.IsWitnessShapeValid(w),
            MobileBladeRootFieldContract.RuntimeMode=>MobileBladeRootFieldContract.IsWitnessShapeValid(w),
            MobileBladeRootEnduranceContract.RuntimeMode=>MobileBladeEnduranceCampContract.IsWitnessShapeValid(w),
            _=>false
        });
}
public sealed record MobileBladeObserverStart : Versioned
{
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public RegisteredTargetRef? RegisteredTarget {get;init;}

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

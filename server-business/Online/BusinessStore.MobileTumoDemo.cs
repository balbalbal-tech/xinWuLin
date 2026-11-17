using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

internal sealed record StoredMobileTumoWorld
{
    [JsonRequired] public string Policy{get;init;}="";
    [JsonRequired] public int Version{get;init;}
    [JsonRequired] public string Sha256{get;init;}="";
}
internal sealed partial record StoredMobileTumoCast
{
    [JsonRequired] public long Sequence{get;init;}
    [JsonRequired] public string OperationId{get;init;}="";
    [JsonRequired] public string RequestHash{get;init;}="";
    [JsonRequired] public uint Serial{get;init;}
    [JsonRequired] public long AcceptedMs{get;init;}
    // NEW Root-only independent skill cooldown. Nullable lets legacy worlds
    // reach their exact fresh-save error; the old no-damage demo rejects both.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobileBladeCooldownPolicy? Cooldown{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? CooldownReadyAtMs{get;init;}
    [JsonRequired] public long EndedMs{get;init;}
    [JsonRequired] public string Status{get;init;}="";
    [JsonRequired] public string Reason{get;init;}="";
    [JsonRequired] public int MpBefore{get;init;}
    [JsonRequired] public int MpAfter{get;init;}
    [JsonRequired] public int MaxMp{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobileBladeCastRequirement? Requirement{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobileBladeGasState? GasBefore{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobileBladeGasState? GasAfter{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? GasCost{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public LuohanMagicAttackSnapshot? MagicAttack{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public OrdinaryRootAttackSnapshot? OrdinaryAttack{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredOrdinaryRootMissile? OrdinaryMissile{get;init;}
    [JsonRequired] public uint WeaponGuid{get;init;}
    [JsonRequired] public uint WeaponSerial{get;init;}
    [JsonRequired] public long TargetCreation{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public DaxumiTargetDefenseSnapshot? TargetDefense{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? TargetSessionEpoch{get;init;}
    // Field-v4 must store the actual admitted UID. Null remains the exact old
    // single-target document shape, never an implicit field target.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public uint? TargetUid{get;init;}
    // V5 freezes the complete NEW target-health policy at acceptance. Earlier
    // modes retain their exact nullable JSON shape and reject a non-null value.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobileBladeTargetHealthPolicy? TargetHealth{get;init;}
    // Present only in the isolated NEW combat world. V2 no-damage rejects it.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredMobileWuyingThreePlan? WuyingThree{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredMobileBladeRootImpact? RootImpact{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredMobileBladeRootImpact? FollowupImpact{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? FirstImpactAcceptedCoreFrame{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? FollowupDueAcceptedCoreFrame{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? FollowupSkipReason{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobileDachengPassiveGrant? DachengPassive{get;init;}
    // Catalog8 source24/25/27/28/31 freeze the real source blade and attack projection.
    // Nullable preserves exact old two-skill/demo JSON and legacy diagnostics.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public BladePhysicalAttackSnapshot? PhysicalAttack{get;init;}
    // Nullable only so a legacy v1 document can reach its explicit marker
    // diagnostic. V2 validation requires every value; null never implies Tumo.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? SourceSkillId{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? DisplaySkillId{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? SkillLevel{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? ManaCost{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? DefinitionId{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? ConfigurationDigest{get;init;}
}
internal sealed partial record StoredMobileTumoCasts
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? PlayerSkillExtensionPolicyId{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? PlayerSkillExtensionSha256{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? PlayerSkillBatch2PolicyId{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? PlayerSkillBatch2Sha256{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? PlayerSkillBatch2FirstSequence{get;init;}
    [JsonRequired] public int Version{get;init;}=2;
    [JsonRequired] public uint Character{get;init;}
    [JsonRequired] public int Generation{get;init;}
    [JsonRequired] public long Revision{get;init;}=1;
    [JsonRequired] public long NextSequence{get;init;}=1;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? Gas{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? GasRevision{get;init;}
    // Existing catalog18 saves omit both fields. Only an explicit committed
    // refill changes the owner policy; old accepted Gas snapshots stay intact.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? GasPolicyId{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<MobileBladeGasSupplyReceipt>? GasSupplies{get;init;}
    [JsonRequired] public List<StoredMobileTumoCast> Casts{get;init;}=[];
}
internal static class MobileTumoDemoPolicy
{
    internal const int Version=2,MaximumCasts=1024;
    private static readonly string LegacyHash=AdventureInitialPolicy.Digest(MobileTumoDemoContract.RuntimeMode+"|male1011-fresh-only|source2359-mobile1038-L1-MP1|real-one-blade0-3-53|portal25-8-existing|known28732|no-damage|new-stage0-666-266-stop1000");
    internal static readonly string Hash=AdventureInitialPolicy.Digest(MobileBladeActionContract.RuntimeMode+
        "|male1011-fresh-only|cast-owner-v2|real-one-blade0-3-53|portal25-8-existing|known28732|no-damage|"+
        string.Join("|",BladeActionDefinitions.All.Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    // Storage identity only. The Host must separately require the new launch
    // mode and this peer's BladeActionDemoAccepted capability.
    internal static bool DemoWorldEnabled(OnlineState state)=>state.MobileTumoWorld is{Version:Version,Policy:MobileBladeActionContract.RuntimeMode} marker&&marker.Sha256==Hash;
    internal static bool WorldEnabled(OnlineState state)=>DemoWorldEnabled(state)||MobileBladeRootCombatPolicy.WorldEnabled(state);
    internal static int CastVersion(OnlineState state)=>MobileBladeRootCombatPolicy.WorldEnabled(state)?MobileBladeRootCombatPolicy.LedgerVersion(state):Version;
    internal static bool IsLegacyWorld(OnlineState state)=>state.MobileTumoWorld is{Version:1,Policy:MobileTumoDemoContract.RuntimeMode} marker&&marker.Sha256==LegacyHash;
    internal static void Open(OnlineState state,bool enabled,bool fileExisted,bool rootCombat=false,bool rootField=false,bool rootEndurance=false,bool qiongtuSurvival=false,bool wuchangKnockback=false)
    {
        if(rootField&&rootEndurance||qiongtuSurvival&&(!rootEndurance||rootField)||wuchangKnockback&&(!rootEndurance||rootField||qiongtuSurvival))throw new InvalidDataException("blade_root_target_modes_exclusive");
        if(rootField&&!rootCombat)throw new InvalidDataException("blade_root_field_executor_required");
        if(rootEndurance&&!rootCombat)throw new InvalidDataException("blade_root_endurance_executor_required");
        if(rootCombat)
        {
            if(!enabled)throw new InvalidDataException("blade_root_executor_required");
            MobileBladeRootCombatPolicy.Open(state,fileExisted,rootField,rootEndurance,qiongtuSurvival,wuchangKnockback);return;
        }
        if(state.MobileBladeRootCombats is not null||state.MobileDachengPassives is not null)throw new InvalidDataException("blade_root_fresh_separate_world_required");
        // Before v2 field validation, report the recognized old document without
        // rewriting its owner, grant, accounts, inventory or receipts.
        if(IsLegacyWorld(state))throw new InvalidDataException(MobileBladeActionContract.LegacySaveError);
        if(!enabled)
        {if(state.MobileTumoWorld is not null||state.MobileTumoWeapons is not null||state.MobileTumoCasts is not null)throw new InvalidDataException("blade_action_capability_required_for_save");return;}
        if(fileExisted)
        {if(!DemoWorldEnabled(state))throw new InvalidDataException("blade_action_fresh_world_required");return;}
        if(state.Accounts.Count!=0||state.Characters.Count!=0||state.AdventurePlayers.Count!=0||state.Gameplay.Actors.Count!=0||
           state.MobileFemaleProfile is not null||state.MobileTumoWorld is not null||state.MobileTumoWeapons is not null||state.MobileTumoCasts is not null)
            throw new InvalidDataException("blade_action_fresh_world_required");
        state.MobileTumoWorld=new(){Version=Version,Policy=MobileBladeActionContract.RuntimeMode,Sha256=Hash};
        state.MobileTumoWeapons=[];state.MobileTumoCasts=[];
    }
    internal static bool Eligible(OnlineState s,uint id)
    {
        if(!WorldEnabled(s)||!s.AdventurePlayers.TryGetValue(id,out var p)||!s.Gameplay.Actors.TryGetValue(id,out var a)||
           !s.Characters.TryGetValue(id,out var c)||c.ProvenanceKind!=AdventureInitialPolicy.ProvenanceKind)return false;
        return AdventureInitialPolicy.ProfileValid(p)&&p.AppearanceId==1011&&p.Gender=="male"&&p.Experience==0&&p.Sect==0&&p.Route==0&&
            MobileDachengPassivePolicy.PlayerEligible(s,id)&&a.Level==1&&a.Potential==0&&a.Skills.Count==0&&a.Economy?.Cash==0&&
            a.Economy.Skill3Recipes is{Count:0}&&a.Travel?.FightState==0&&a.Travel.PartyId is null&&
            s.MobileTumoWeapons?.ContainsKey(id)==true&&s.MobileTumoCasts?.ContainsKey(id)==true&&
            (!MobileBladeRootCombatPolicy.WorldEnabled(s)||s.MobileBladeRootCombats?.ContainsKey(id)==true)&&
            p.CombatResources is null&&p.OrdinaryGrowth is null&&p.NoviceHunting is null&&p.OrdinaryCrafting is null&&
            p.OrdinaryProgression is null&&p.OrdinaryStorage is null&&p.HeadgearUse is null&&p.Quest283 is null&&
            p.FactionTravel is null&&p.CityTour is null&&p.StarterTraining is null&&p.StarterTown is null&&
            !s.ActiveSkills.ContainsKey(id)&&!s.CombatSkills.ContainsKey(id);
    }
    private static bool HashText(string? s)=>s is{Length:64}&&s.All(char.IsAsciiHexDigit);
    // Catalog46 starts a distinct world. Historical lookups cannot import an old
    // cost identity for a source present in this world's explicit current catalog.
    private static bool MatchesCurrentCostCatalog(OnlineState state,MobileBladeActionDefinition definition)
    {
        if(MobileBladeRootCombatPolicy.CatalogVersion(state)!=46)return true;
        var catalog=MobileBladeRootCombatPolicy.EnduranceWorldEnabled(state)?BladeRootEnduranceDefinitions.For(46):BladeRootCombatDefinitions.For(46);
        var current=catalog.Where(d=>d.SourceSkillId==definition.SourceSkillId).ToArray();
        // A deployed source cannot import an undeployed level or former identity.
        return current.Length==0||current.Any(d=>d.Level==definition.Level&&d==definition);
    }
    private static MobileBladeActionDefinition RequireDefinition(OnlineState state,MobileBladeActionDefinition? definition,bool historical=false)
    {
        var exact=definition is null?null:MobileAggregatedQiRecoveryDefinitions.Find(state,definition.DefinitionId) is{} recoveryDefinition?recoveryDefinition:MobileAggregatedQiExtensionDefinitions.Find(state,definition.DefinitionId) is{} extensionDefinition?extensionDefinition:MobileAggregatedQiDefinitions.Find(state,definition.DefinitionId) is{} qiDefinition?qiDefinition:MobileBladeRootCombatPolicy.WorldEnabled(state)&&definition.DefinitionId==MobileBladeBasicAttackContract.DefinitionId?
            OrdinaryRootDefinitions.For(state):MobileBladeRootCombatPolicy.WorldEnabled(state)&&definition.DefinitionId==MobileBladeBladeBasicAttackContract.DefinitionId?
            OrdinaryRootDefinitions.ForBlade(state):MobileBladeRootCombatPolicy.WorldEnabled(state)&&definition.DefinitionId==MobileBladeGloveBasicAttackContract.DefinitionId?
            OrdinaryRootDefinitions.ForGlove(state):MobileBladeRootCombatPolicy.WorldEnabled(state)&&definition.DefinitionId==MobileBladeStaffBasicAttackContract.DefinitionId?
            OrdinaryRootDefinitions.ForStaff(state):MobileBladeRootCombatPolicy.EnduranceWorldEnabled(state)?
            (historical?BladeRootEnduranceDefinitions.Find(definition.DefinitionId):BladeRootEnduranceDefinitions.Find(definition.DisplaySkillId,MobileBladeRootCombatPolicy.CatalogVersion(state))):MobileBladeRootCombatPolicy.WorldEnabled(state)?
            (historical?BladeRootCombatDefinitions.Find(definition.DefinitionId):BladeRootCombatDefinitions.Find(definition.DisplaySkillId,MobileBladeRootCombatPolicy.CatalogVersion(state))):BladeActionDefinitions.Find(definition.DisplaySkillId);
        if(definition is null||exact is null||definition!=exact||!MatchesCurrentCostCatalog(state,definition)||MobileSkillCostDomains.IsConfigured(definition.DefinitionId)&&MobileBladeRootCombatPolicy.CatalogVersion(state)!=46||MobileBladeManaV2Contract.IsV2(definition.DefinitionId)&&MobileBladeRootCombatPolicy.CatalogVersion(state)<45||!historical&&MobileAggregatedQiRecoveryDefinitions.Family(definition.DefinitionId)>0&&!MobileAggregatedQiExtensionContract.IsResourceDefinition(definition.DefinitionId)&&!MobileAggregatedQiRecoveryContract.IsResourceDefinition(definition.DefinitionId))
            throw new InvalidDataException("blade_action_cast_definition");
        return exact;
    }
    internal static MobileBladeActionDefinition DefinitionFor(StoredMobileTumoCast receipt)
    {
        if(receipt is null||receipt.DefinitionId is null)
            throw new InvalidDataException("blade_action_cast_definition");
        // Root and endurance deliberately share source/display IDs, but not the
        // complete configuration digest. Do not take the first ID-only match.
        var matches=new[]{MobileAggregatedQiRecoveryDefinitions.Find(false,receipt.DefinitionId),MobileAggregatedQiRecoveryDefinitions.Find(true,receipt.DefinitionId),MobileAggregatedQiExtensionDefinitions.Find(false,receipt.DefinitionId),MobileAggregatedQiExtensionDefinitions.Find(true,receipt.DefinitionId),MobileAggregatedQiDefinitions.Find(false,receipt.DefinitionId),MobileAggregatedQiDefinitions.Find(true,receipt.DefinitionId),BladeActionDefinitions.Find(receipt.DefinitionId),BladeRootCombatDefinitions.Find(receipt.DefinitionId),
            BladeRootEnduranceDefinitions.Find(receipt.DefinitionId),OrdinaryRootDefinitions.Find(receipt.DefinitionId,receipt.ConfigurationDigest??"")}.OfType<MobileBladeActionDefinition>().Distinct().Where(definition=>
            receipt.SourceSkillId==definition.SourceSkillId&&receipt.DisplaySkillId==definition.DisplaySkillId&&
            receipt.SkillLevel==definition.Level&&receipt.ManaCost==definition.ManaCost&&
            receipt.ConfigurationDigest==definition.ConfigurationDigest).ToArray();
        if(matches.Length!=1)throw new InvalidDataException("blade_action_cast_definition");
        return matches[0];
    }
    internal static MobileBladeActionDefinition DefinitionFor(OnlineState state,StoredMobileTumoCast receipt)=>RequireDefinition(state,DefinitionFor(receipt),historical:true);
    // Absolute UTC deadline from the accepted ledger, never from login time,
    // EndedMs, a client countdown or process-local monotonic ticks.
    internal static long ReadyAt(OnlineState state,uint id,MobileBladeActionDefinition definition)
    {
        definition=RequireDefinition(state,definition,historical:true);
        if(!MobileBladeRootCombatPolicy.WorldEnabled(state))return 0;
        var ledger=state.MobileTumoCasts?.GetValueOrDefault(id)??throw new InvalidOperationException("blade_root_cooldown_owner");
        long maximum=0;
        foreach(var prior in ledger.Casts.Where(c=>CooldownRelated(c.DefinitionId,definition.DefinitionId)))
        {
            if(!CooldownRelated(DefinitionFor(state,prior).DefinitionId,definition.DefinitionId)||prior.CooldownReadyAtMs is not long ready)
                throw new InvalidDataException("blade_root_cooldown_receipt");
            maximum=Math.Max(maximum,ready);
        }
        return maximum;
    }
    private static bool CooldownRelated(string? left,string? right)=>left==right||MobileAggregatedQiRecoveryDefinitions.Related(left,right)||
        MobilePlayerRootBatch2Contract.IsWuyingFamily(left)&&MobilePlayerRootBatch2Contract.IsWuyingFamily(right)||
        MobileAggregatedQiDefinitions.IsYangyanFamily(left)&&MobileAggregatedQiDefinitions.IsYangyanFamily(right);
    internal static long MaximumAcceptedMs(OnlineState state,uint id)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(state))return 0;
        var ledger=state.MobileTumoCasts?.GetValueOrDefault(id)??throw new InvalidOperationException("blade_root_cooldown_owner");
        return Math.Max(ledger.Casts.Select(c=>c.AcceptedMs).DefaultIfEmpty(0).Max(),
            ledger.GasSupplies?.Select(r=>r.AcceptedMs).DefaultIfEmpty(0).Max()??0);
    }
    internal static MobileBladeGasState? Gas(OnlineState state,uint id)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(state))return null;
        var owner=state.MobileTumoCasts?.GetValueOrDefault(id)??throw new InvalidDataException("luohan_gas_owner");
        if(owner.Gas is not int value||owner.GasRevision is not long revision)
            throw new InvalidDataException("luohan_gas_owner");
        var gas=new MobileBladeGasState(owner.GasPolicyId??MobileLuohanRootContract.GasPolicyId,1,value,10,revision);
        if(!MobileLuohanRootContract.IsGasStateValid(gas))throw new InvalidDataException("luohan_gas_state");
        return gas;
    }
    internal static void Validate(OnlineState s)
    {
        if(IsLegacyWorld(s))throw new InvalidDataException(MobileBladeActionContract.LegacySaveError);
        if(s.MobileTumoWorld is null)
        {if(s.MobileTumoWeapons is not null||s.MobileTumoCasts is not null||s.MobileBladeRootCombats is not null||s.MobileDachengPassives is not null)throw new InvalidDataException("mobile_tumo_marker_required");return;}
        if(!WorldEnabled(s)||s.MobileTumoWeapons is null||s.MobileTumoCasts is null||s.MobileTumoWeapons.Count!=s.Characters.Count||
           s.MobileTumoCasts.Count!=s.Characters.Count||s.MobileMetricRecords.Count!=s.Characters.Count||s.MobileEquipmentPreviews.Count!=0||
           s.MobileFemaleProfile is not null||s.MobileFemaleEquipments is not null||s.MobileWeaponInstances is not null||s.MobileWeaponSupplies is not null||
           s.MobileIronSpears is not null||s.MobileEquipmentCombatWorld is not null||s.CombatTestWorld is not null||s.MobileRuntimeRecords.Count!=0)
            throw new InvalidDataException("mobile_tumo_profile_incompatible");
        MobileDachengPassivePolicy.Validate(s);
        MobileTumoEquipmentPolicy.Validate(s);
        foreach(var id in s.Characters.Keys)
        {
            if(!Eligible(s,id)||!MobileMetricStorePolicy.PortalBinding(s,id)||!s.MobileMetricRecords.TryGetValue(id,out var m)||
               m.PracticeSkill is not null||m.BasicAttack is not null||m.GrowthPolicy is not null||m.PlayerDeath is not null||m.Retaliations is not null||
               m.Medicine is not null||m.HpMedicine is not null||m.MedicineShortcut is not null||m.HpMedicineShortcut is not null)
                throw new InvalidDataException("mobile_tumo_role_domain");
            var c=s.MobileTumoCasts[id];var p=s.AdventurePlayers[id];
            if(c is null||c.Version!=CastVersion(s)||c.Character!=id||c.Generation!=p.CharacterGeneration||c.Revision<1||c.Casts is null||
               c.Casts.Count>MaximumCasts||c.NextSequence!=c.Casts.Count+1||c.Casts.Any(x=>x is null)||c.Casts.Select(x=>x.OperationId).Distinct().Count()!=c.Casts.Count)
                throw new InvalidDataException("mobile_tumo_cast_ledger");
            bool rootWorld=MobileBladeRootCombatPolicy.WorldEnabled(s);int gasValue=10;long gasRevision=1;
            string gasPolicy=MobileLuohanRootContract.GasPolicyId;int supplyIndex=0;
            if(rootWorld){_=Gas(s,id);MobileBladeGasSupplyStorePolicy.ValidateShape(c,id,p.CharacterGeneration);}
            else if(c.Gas is not null||c.GasRevision is not null||c.GasPolicyId is not null||c.GasSupplies is not null)throw new InvalidDataException("blade_demo_forbids_gas");
            MobilePlayerRootExtensionPolicy.Validate(c);
            MobilePlayerRootBatch2Policy.Validate(c);
            MobilePlayerRootWeaponPolicy.Validate(c);
            MobileMeihuaRootPolicy.ValidateMarker(c);MobileJingangRootPolicy.ValidateMarker(c);
            MobileQiongtuRootPolicy.ValidateMarker(c);
            MobileGunsaoRootPolicy.ValidateMarker(c);
            MobileBawangRootPolicy.ValidateMarker(c);
            MobileMingjingRootPolicy.ValidateMarker(c);
            MobileLiuheRootPolicy.ValidateMarker(c);
            for(int i=0;i<c.Casts.Count;i++)
            {
                var v=c.Casts[i];var definition=DefinitionFor(s,v);
                uint expectedWeapon=MobileTumoWeaponCatalog.WireGuid(id);
                if(rootWorld)
                {
                    MobileBladeGasSupplyStorePolicy.ConsumeAfter(c,id,p.CharacterGeneration,i,ref supplyIndex,ref gasValue,ref gasRevision,ref gasPolicy);
                    if(!(MobileBladeBasicAttackContract.IsOrdinaryDefinitionShapeValid(definition)||MobileLuohanRootContract.IsRequirementValid(definition)||MobileAggregatedQiDefinitions.IsExactShape(definition))||v.Requirement!=definition.Requirement)
                        throw new InvalidDataException("luohan_cast_requirement");
                    var resourceCost=MobileBladeBasicAttackContract.IsOrdinaryDefinitionShapeValid(definition)?null:ConfiguredSkillResourceCost.Require(definition);
                    int cost=resourceCost is{Kind:"gas"}?resourceCost.Amount:0;
                    var before=new MobileBladeGasState(gasPolicy,1,gasValue,10,gasRevision);
                    if(cost>gasValue)throw new InvalidDataException("luohan_gas_history_underflow");
                    if(cost!=0){gasValue-=cost;gasRevision=checked(gasRevision+1);}
                    var after=before with{Current=gasValue,Revision=gasRevision};
                    if(v.GasCost!=cost||v.GasBefore!=before||v.GasAfter!=after)
                        throw new InvalidDataException("luohan_gas_receipt");
                    expectedWeapon=MobileBladeBasicAttackContract.IsDefinitionShapeValid(definition)?0:definition.SourceSkillId==2367?MobileMingjingRootPolicy.WireGuid(id):definition.SourceSkillId==2337?MobileGunsaoRootPolicy.WireGuid(id):definition.SourceSkillId==2336?MobileQiongtuRootPolicy.WireGuid(id):definition.SourceSkillId is 116 or 722?RootWeaponLiveCombatAdapter.WireGuid(definition.SourceSkillId,id):definition.Requirement!.WeaponType==MobileFuhuWeaponCatalog.Type?MobileFuhuWeaponCatalog.WireGuid(id):
                        definition.Requirement.WeaponType==MobileLuohanWeaponCatalog.Type?
                        MobileLuohanWeaponCatalog.WireGuid(id):MobileTumoWeaponCatalog.WireGuid(id);
                }
                else if(v.Requirement is not null||v.GasBefore is not null||v.GasAfter is not null||v.GasCost is not null||v.MagicAttack is not null||v.OrdinaryAttack is not null||v.OrdinaryMissile is not null)
                    throw new InvalidDataException("blade_demo_forbids_luohan_fields");
                if(definition.SourceSkillId is 35 or 36 or 38 or 39 or 41 or 42 or 46 or 51)
                {
                    if(definition.SourceSkillId is 46 or 51)LuohanRootCombatArithmetic.ValidateFuhuSnapshot(s,id,v.MagicAttack);
                    else LuohanRootCombatArithmetic.ValidateSnapshot(s,id,v.MagicAttack);
                    if(v.PhysicalAttack is not null||v.MagicAttack!.WeaponGuid!=v.WeaponGuid||v.MagicAttack.WeaponSerial!=v.WeaponSerial)
                        throw new InvalidDataException("luohan_accepted_weapon_mismatch");
                }
                else if(v.MagicAttack is not null)throw new InvalidDataException("luohan_magic_snapshot_source");
                if(MobileBladeRootCombatPolicy.WorldEnabled(s))
                {
                    var policy=definition.Cooldown;
                    if(policy is null||policy.DurationMs<=0||v.Cooldown!=policy||v.CooldownReadyAtMs is not long ready||
                       v.AcceptedMs<0||v.AcceptedMs>long.MaxValue-policy.DurationMs||ready!=v.AcceptedMs+policy.DurationMs||
                       i>0&&v.AcceptedMs<c.Casts[i-1].AcceptedMs)
                        throw new InvalidDataException("blade_root_cooldown_receipt");
                    var previous=c.Casts.Take(i).Where(p=>CooldownRelated(p.DefinitionId,definition.DefinitionId)).ToArray();
                    if(previous.Any(p=>p.CooldownReadyAtMs is not long previousReady||v.AcceptedMs<previousReady))
                        throw new InvalidDataException("blade_root_cooldown_history");
                }
                else if(v.Cooldown is not null||v.CooldownReadyAtMs is not null)
                    throw new InvalidDataException("blade_demo_forbids_cooldown");
                if(v.ConfiguredAttack is not null)
                {ConfiguredWeaponCombatPolicy.ValidateAccepted(s,id,v);expectedWeapon=v.ConfiguredAttack.Source.WeaponGuid;}
                else if(definition.SourceSkillId is 2 or 3 or 6 or 24 or 27 or 25 or 28 or 31 or 2458 or 1056 or 116 or 722)
                {
                    if(!MobileBladeRootCombatPolicy.WorldEnabled(s))throw new InvalidDataException("zhanmo_requires_combat_world");
                    if(definition.SourceSkillId is 116 or 722)RootWeaponLiveCombatAdapter.ValidateSnapshot(definition.SourceSkillId,s,id,v.PhysicalAttack);
                    else if(definition.SourceSkillId==6)OrdinaryStaffRootCombatArithmetic.ValidateSnapshot(s,id,v.PhysicalAttack);
                    else if(definition.SourceSkillId==2)OrdinaryGloveRootCombatArithmetic.ValidateSnapshot(s,id,v.PhysicalAttack);
                    else ZhanmoRootCombatArithmetic.ValidateSnapshot(s,id,v.PhysicalAttack);
                    if(v.PhysicalAttack!.WeaponGuid!=v.WeaponGuid||v.PhysicalAttack.WeaponSerial!=v.WeaponSerial)
                        throw new InvalidDataException("zhanmo_accepted_weapon_mismatch");
                }
                else if(v.PhysicalAttack is not null)throw new InvalidDataException("blade_monster_factor_forbids_attack_snapshot");
                MobileMeihuaRootPolicy.ValidateAccepted(s,id,v);MobileJingangRootPolicy.ValidateAccepted(s,id,v);
                MobileQiongtuRootPolicy.ValidateAccepted(s,id,v);
                MobileGunsaoRootPolicy.ValidateAccepted(s,id,v);
                MobileBawangRootPolicy.ValidateAccepted(s,id,v);
                MobileMingjingRootPolicy.ValidateAccepted(s,id,v);
                MobileLiuheRootPolicy.ValidateAccepted(s,id,v);
                MobileOrdinaryRootCastPolicy.Validate(s,id,v);
                DaxumiRootCombatArithmetic.ValidateAccepted(s,v);
                MobileDachengPassivePolicy.ValidateAccepted(s,id,v.DachengPassive);
                _=MobileBladeRootCombatPolicy.TargetUidFor(s,v);
                _=MobileBladeRootCombatPolicy.TargetHealthFor(s,v);
                if(v.Sequence!=i+1||!HashText(v.OperationId)||!HashText(v.RequestHash)||v.Serial==0||v.AcceptedMs<0||
                   v.MaxMp!=MobileDachengPassivePolicy.MaximumMana(s,id)||v.MpBefore<definition.ManaCost||v.MpBefore>v.MaxMp||v.MpAfter!=v.MpBefore-definition.ManaCost||
                   v.WeaponGuid!=expectedWeapon||v.WeaponSerial!=v.WeaponGuid||v.TargetCreation<1||
                   v.Status is not("pending" or "resolved" or "cancelled")||
                   (v.Status=="pending"?(i!=c.Casts.Count-1||v.EndedMs!=0||v.Reason.Length!=0):v.EndedMs<v.AcceptedMs||v.Reason.Length is <1 or >128))
                    throw new InvalidDataException("mobile_tumo_cast_receipt");
                if(!MobileBladeRootCombatPolicy.WorldEnabled(s)&&(v.WuyingThree is not null||v.RootImpact is not null||v.FollowupImpact is not null||v.FirstImpactAcceptedCoreFrame is not null||v.FollowupDueAcceptedCoreFrame is not null||v.FollowupSkipReason is not null||v.TargetSessionEpoch is not null))
                    throw new InvalidDataException("blade_demo_forbids_root_impact");
            }
            if(rootWorld)
            {
                MobileBladeGasSupplyStorePolicy.ConsumeAfter(c,id,p.CharacterGeneration,c.Casts.Count,ref supplyIndex,ref gasValue,ref gasRevision,ref gasPolicy);
                if(supplyIndex!=(c.GasSupplies?.Count??0)||c.Gas!=gasValue||c.GasRevision!=gasRevision||
                   (c.GasPolicyId??MobileLuohanRootContract.GasPolicyId)!=gasPolicy||
                   (supplyIndex==0?c.GasPolicyId is not null:c.GasPolicyId!=MobileBladeGasSupplyContract.GasPolicyId))
                    throw new InvalidDataException("luohan_gas_owner_chain");
            }
        }
        MobileLuohanFetterStorePolicy.Validate(s);
        MobileBladeRootCombatPolicy.Validate(s);
    }
    internal static StoredMobileTumoCast StageAccept(OnlineState next,uint id,int generation,string operation,string requestHash,uint serial,long now,
        int expectedMp,int expectedMaxMp,long targetCreation,MobileBladeActionDefinition definition,string? targetSessionEpoch=null,uint? targetUid=null,DaxumiTargetDefenseSnapshot? targetDefense=null,
        long? ordinaryDispatchFrame=null,MobileWenshuOrigin? ordinaryOrigin=null,string? aggregatedQiMovementSession=null,bool aggregatedQiPublicationComplete=false,ConfiguredWeaponCombatApproval? configuredApproval=null,RegisteredTargetRef? registeredTarget=null)
    {
        MobileSubSkillProfile.Validate(next);
        definition=RequireDefinition(next,definition,historical:next.MobileTumoCasts?.GetValueOrDefault(id)?.Casts.Any(c=>c.OperationId==operation)==true);
        MobileAggregatedQiStorePolicy.Validate(next);MobileAggregatedQiExtensionStorePolicy.Validate(next);MobileAggregatedQiRecoveryStorePolicy.Validate(next);
        MobileBladeRootCombatPolicy.RequireAcceptedTargetUid(next,targetUid);
        RegisteredSkillTargetStore.Require(next,registeredTarget,targetUid,targetSessionEpoch,targetCreation,definition);
        var targetHealth=RegisteredSkillTargetStore.Enabled(next)?RegisteredSkillTargets.Health:MobileBladeRootCombatPolicy.EnduranceWorldEnabled(next)?MobileBladeRootEnduranceContract.TargetHealth:null;
        var dachengPassive=MobileDachengPassivePolicy.Snapshot(next,id);
        if(MobileBladeRootCombatPolicy.WorldEnabled(next)?!MobileBladeRootCombatPolicy.IsEpoch(targetSessionEpoch):targetSessionEpoch is not null)
            throw new InvalidOperationException("blade_root_cast_epoch_domain");
        if(!WorldEnabled(next)||!Eligible(next,id)||next.AdventurePlayers[id].CharacterGeneration!=generation||!HashText(operation)||!HashText(requestHash)||serial==0||now<0||targetCreation<1)
            throw new InvalidOperationException("mobile_tumo_cast_owner");
        var casts=next.MobileTumoCasts![id];
        if(casts.Version!=CastVersion(next))throw new InvalidOperationException("mobile_tumo_cast_ledger");
        SourceTargetDefensePolicy.RequireForSource(definition.SourceSkillId,targetDefense,
            targetUid??MobileBladeRootCombatContract.TargetUid,targetSessionEpoch,targetCreation);
        if(casts.Casts.FirstOrDefault(c=>c.OperationId==operation) is{} prior)
        {if(prior.RequestHash!=requestHash||DefinitionFor(next,prior)!=definition||prior.TargetSessionEpoch!=targetSessionEpoch||prior.TargetUid!=targetUid||prior.TargetHealth!=targetHealth||prior.RegisteredTarget!=registeredTarget||prior.DachengPassive!=dachengPassive||
            ((MobileBladeRootCombatPolicy.FieldWorldEnabled(next)||MobileBladeRootCombatPolicy.EnduranceWorldEnabled(next))&&prior.TargetCreation!=targetCreation))throw new InvalidOperationException("mobile_tumo_cast_replay_conflict");SourceTargetDefensePolicy.ValidateReplay(prior.TargetDefense,targetDefense);return prior;}
        var configured=ConfiguredWeaponCombatPolicy.Prepare(next,id,definition,configuredApproval);
        if(configured is null)ConfiguredWeaponPolicy.RequireLegacyCombat(next,id);
        if(next.MobileMetricRecords[id].Resources.Hp<=0||MobileRootEnemyCombatPolicy.IsDead(next.MobileMetricRecords[id]))
            throw new InvalidOperationException("root_enemy_player_dead");
        if(casts.GasSupplies?.Any(r=>r.OperationId==operation)==true)
            throw new InvalidOperationException("blade_gas_supply_operation_conflict");
        if(next.MobileAggregatedQiRecovery?.ContainsKey(id)==true&&MobileAggregatedQiRecoveryDefinitions.Family(definition.DefinitionId)>0&&!MobileAggregatedQiRecoveryContract.IsResourceDefinition(definition.DefinitionId))
            throw new InvalidOperationException("aggregated_qi_recovery_highest_epoch_required");
        if(casts.Casts.Count>=MaximumCasts||casts.Casts.LastOrDefault() is{Status:"pending"})throw new InvalidOperationException("mobile_tumo_cast_busy_or_capacity");
        MobileBladeCooldownPolicy? cooldown=null;long? cooldownReadyAt=null;
        if(MobileBladeRootCombatPolicy.WorldEnabled(next))
        {
            // Same-operation replay above is deliberately before time gates.
            // Rollback delays new acceptance; forward UTC jumps/offline time
            // count toward expiry under this explicitly NEW test policy.
            if(now<MaximumAcceptedMs(next,id))throw new InvalidOperationException("blade_root_clock_rollback");
            if(now<ReadyAt(next,id,definition))throw new InvalidOperationException("blade_root_cooldown");
            cooldown=definition.Cooldown??throw new InvalidDataException("blade_root_cooldown_definition");
            cooldownReadyAt=checked(now+cooldown.DurationMs);
        }
        bool ordinary=MobileBladeBasicAttackContract.IsOrdinaryDefinitionShapeValid(definition);
        bool emptyOrdinary=MobileBladeBasicAttackContract.IsDefinitionShapeValid(definition);
        StoredOrdinaryRootMissile? ordinaryMissile=null;OrdinaryRootAttackSnapshot? ordinaryAttack=null;
        if(ordinary)
        {
            if(ordinaryDispatchFrame is not long dispatch||dispatch<0)throw new InvalidOperationException("ordinary_root_dispatch_frame");
            MobileOrdinaryRootCastPolicy.RequireOrigin(ordinaryOrigin);
            if(emptyOrdinary)ordinaryAttack=OrdinaryRootCombatArithmetic.Capture(next,id);
            else if(definition.SourceSkillId==6)
            {
                if(!OrdinaryStaffRootCombatArithmetic.IsEquipped(next,id))
                    throw new InvalidOperationException(MobileBladeStaffBasicAttackContract.WeaponRequiredError);
            }
            else if(definition.SourceSkillId==2)
            {
                if(!OrdinaryGloveRootCombatArithmetic.IsEquipped(next,id))
                    throw new InvalidOperationException(MobileBladeGloveBasicAttackContract.WeaponRequiredError);
            }
            else if(configured is null&&!OrdinaryBladeRootCombatArithmetic.IsEquipped(next,id))
                throw new InvalidOperationException(MobileBladeBladeBasicAttackContract.WeaponRequiredError);
            ordinaryMissile=new(dispatch,ordinaryOrigin!);
        }
        else if(ordinaryDispatchFrame is not null||ordinaryOrigin is not null)throw new InvalidOperationException("ordinary_root_dispatch_forbidden");
        var weapon=MobileTumoEquipmentPolicy.View(next,id);var metric=next.MobileMetricRecords[id];
        bool rootWorld=MobileBladeRootCombatPolicy.WorldEnabled(next);
        var gasBefore=Gas(next,id);MobileBladeGasState? gasAfter=gasBefore;int? gasCost=null;
        if(rootWorld)
        {
            if(!ordinary&&!(MobileLuohanRootContract.MatchesEquipment(definition,weapon)||MobileAggregatedQiDefinitions.IsExactShape(definition)&&weapon is{Known:true,Approved:true,Type:1001}))
                throw new InvalidOperationException(MobileLuohanRootContract.WeaponRequiredError);
            var resourceCost=ordinary?null:ConfiguredSkillResourceCost.Require(definition);
            gasCost=resourceCost is{Kind:"gas"}?resourceCost.Amount:0;
            if(gasBefore is null||gasBefore.Current<gasCost.Value)throw new InvalidOperationException(MobileLuohanRootContract.GasInsufficientError);
            if(gasCost.Value!=0)gasAfter=gasBefore with{Current=gasBefore.Current-gasCost.Value,Revision=checked(gasBefore.Revision+1)};
        }
        if(!ordinary&&(!weapon.Known||!weapon.Approved)||expectedMaxMp!=MobileDachengPassivePolicy.MaximumMana(next,id)||expectedMp<definition.ManaCost||expectedMp>expectedMaxMp||metric.Resources.Mp!=expectedMp||metric.Resources.MaxMp!=expectedMaxMp)
            throw new InvalidOperationException("mobile_tumo_mana_or_weapon");
        var physical=configured is not null?null:definition.SourceSkillId is 116 or 722?RootWeaponLiveCombatAdapter.Capture(definition.SourceSkillId,next,id):definition.SourceSkillId==6?OrdinaryStaffRootCombatArithmetic.Capture(next,id):
            definition.SourceSkillId==2?OrdinaryGloveRootCombatArithmetic.Capture(next,id):
            definition.SourceSkillId==3?OrdinaryBladeRootCombatArithmetic.Capture(next,id):
            definition.SourceSkillId==2458?YangyanRootCombatArithmetic.Capture(next,id):
            definition.SourceSkillId==1056?LieyangRootCombatArithmetic.Capture(next,id):
            definition.SourceSkillId is 24 or 27 or 25 or 28 or 31?ZhanmoRootCombatArithmetic.Capture(next,id):null;
        var magic=Type1PrimaryExecutionPlan.Find(definition.SourceSkillId) is {} primary
            ?primary.Capture(next,id)
            :definition.SourceSkillId==51?LuohanRootCombatArithmetic.CaptureFuhu(next,id)
            :definition.SourceSkillId==42?LuohanRootCombatArithmetic.Capture(next,id):null;
        var meihua=MobileAggregatedQiRecoveryContract.IsMeihuaFamily(definition.DefinitionId)?MobileMeihuaRootPolicy.Capture(next,id):null;
        var jingang=MobileAggregatedQiRecoveryContract.IsJingang(definition.DefinitionId)?MobileJingangRootPolicy.Capture(next,id):null;
        var bawang=MobileBawangRootContract.IsBawang(definition.DefinitionId)?MobileBawangRootPolicy.Capture(next,id):null;
        var liuhe=MobileLiuheRootContract.IsLiuhe(definition.DefinitionId)?MobileLiuheRootPolicy.Capture(next,id):null;
        var qiongtu=MobileQiongtuRootContract.IsQiongtu(definition.DefinitionId)?MobileQiongtuRootPolicy.Capture(next,id):null;
        var gunsao=MobileGunsaoRootContract.IsGunsao(definition.DefinitionId)?MobileGunsaoRootPolicy.Capture(next,id):null;
        var mingjing=MobileMingjingRootContract.IsMingjing(definition.DefinitionId)?MobileMingjingRootPolicy.Capture(next,id):null;
        var value=new StoredMobileTumoCast{ConfiguredAttack=configured,LiuheSnapshot=liuhe,MingjingSnapshot=mingjing,GunsaoSnapshot=gunsao,BawangSnapshot=bawang,QiongtuSnapshot=qiongtu,JingangSnapshot=jingang,LieyangTwo=MobileAggregatedQiRecoveryContract.IsLieyangFamily(definition.DefinitionId)?MobileLieyangTwoPolicy.Create():null,MeihuaSnapshot=meihua,WuyingThree=MobilePlayerRootBatch2Contract.IsWuyingThree(definition.DefinitionId)?MobileWuyingThreePolicy.Create():null,OrdinaryAttack=ordinaryAttack,OrdinaryMissile=ordinaryMissile,Requirement=rootWorld?definition.Requirement:null,GasBefore=gasBefore,GasAfter=gasAfter,GasCost=gasCost,MagicAttack=magic,DachengPassive=dachengPassive,PhysicalAttack=physical,Sequence=casts.NextSequence,OperationId=operation,RequestHash=requestHash,Serial=serial,AcceptedMs=now,Cooldown=cooldown,CooldownReadyAtMs=cooldownReadyAt,Status="pending",
            MpBefore=expectedMp,MpAfter=expectedMp-definition.ManaCost,MaxMp=expectedMaxMp,WeaponGuid=configured?.Source.WeaponGuid??(emptyOrdinary?0:weapon.WireGuid),WeaponSerial=configured?.Source.WeaponSerial??(emptyOrdinary?0:weapon.Serial),TargetCreation=targetCreation,TargetSessionEpoch=targetSessionEpoch,TargetUid=targetUid,TargetHealth=targetHealth,RegisteredTarget=registeredTarget,TargetDefense=targetDefense,
            SourceSkillId=definition.SourceSkillId,DisplaySkillId=definition.DisplaySkillId,SkillLevel=definition.Level,ManaCost=definition.ManaCost,
            DefinitionId=definition.DefinitionId,ConfigurationDigest=definition.ConfigurationDigest};
        value=MobileAggregatedQiRecoveryContract.IsResourceDefinition(value.DefinitionId)?MobileAggregatedQiRecoveryStorePolicy.StageAccepted(next,id,value,aggregatedQiMovementSession,aggregatedQiPublicationComplete):MobileAggregatedQiExtensionContract.IsResourceDefinition(value.DefinitionId)?MobileAggregatedQiExtensionStorePolicy.StageAccepted(next,id,value,aggregatedQiMovementSession,aggregatedQiPublicationComplete):MobileAggregatedQiStorePolicy.StageAccepted(next,id,value,aggregatedQiMovementSession);
        value=MobileSubSkillProfile.Accept(next,id,value);
        next.MobileTumoCasts[id]=MobileMingjingRootPolicy.Activated(MobileBawangRootPolicy.Activated(MobileGunsaoRootPolicy.Activated(MobileQiongtuRootPolicy.Activated(MobileJingangRootPolicy.Activated(MobileMeihuaRootPolicy.Activated(MobilePlayerRootWeaponPolicy.Activated(MobilePlayerRootBatch2Policy.Activated(MobilePlayerRootExtensionPolicy.Activated(casts with{Revision=checked(casts.Revision+1),NextSequence=checked(casts.NextSequence+1),Gas=gasAfter?.Current,GasRevision=gasAfter?.Revision,Casts=[..casts.Casts,value]},definition),definition),definition),definition),definition),definition),definition),definition),definition);
        next.MobileTumoCasts[id]=MobileLiuheRootPolicy.Activated(next.MobileTumoCasts[id],definition);
        next.MobileMetricRecords[id]=metric with{Revision=checked(metric.Revision+1),Resources=metric.Resources with{Mp=expectedMp-definition.ManaCost}};
        next.AdventurePlayers[id].Revision=checked(next.AdventurePlayers[id].Revision+1);next.Gameplay.Actors[id].Revision=checked(next.Gameplay.Actors[id].Revision+1);
        ConfiguredWeaponCombatPolicy.Activate(next,id,configured);
        return value;
    }
    internal static StoredMobileTumoCast StageOrdinaryActivate(OnlineState next,uint id,long sequence,long now,long frame)=>
        MobileOrdinaryRootCastPolicy.Stage(next,id,sequence,now,frame,false);
    internal static StoredMobileTumoCast StageOrdinaryRetire(OnlineState next,uint id,long sequence,long now,long frame)=>
        MobileOrdinaryRootCastPolicy.Stage(next,id,sequence,now,frame,true);
    internal static StoredMobileTumoCast StageEnd(OnlineState next,uint id,long sequence,long now,bool cancelled,string reason)
    {
        var ledger=next.MobileTumoCasts?.GetValueOrDefault(id)??throw new InvalidOperationException("mobile_tumo_end_owner");
        if(!WorldEnabled(next)||ledger.Version!=CastVersion(next))throw new InvalidOperationException("mobile_tumo_end_owner");
        var root=ledger.Casts.LastOrDefault()??throw new InvalidOperationException("mobile_tumo_end_root");
        _=DefinitionFor(next,root); // End/cancel cannot erase or reinterpret the accepted skill.
        if(root.Sequence!=sequence||now<root.AcceptedMs||reason.Length is <1 or >128)throw new InvalidOperationException("mobile_tumo_end_identity");
        if(root.Status!="pending")return root;
        MobileOrdinaryRootCastPolicy.Validate(next,id,root);
        if(MobileBladeRootCombatPolicy.WorldEnabled(next)&&!cancelled&&!MobileBladeRootCombatPolicy.ImpactPlanComplete(next,root))
            throw new InvalidOperationException("blade_root_completion_requires_impact_plan");
        if(!cancelled&&MobileOrdinaryRootCastPolicy.IsOrdinary(root)&&now-root.AcceptedMs<DefinitionFor(next,root).NormalStopMilliseconds)
            throw new InvalidOperationException("ordinary_root_normal_stop_too_early");
        if(MobileOrdinaryRootCastPolicy.IsOrdinary(root)&&now<(root.OrdinaryMissile?.RetiredMs??root.RootImpact?.ResolvedMs??root.OrdinaryMissile?.ActivatedMs??root.AcceptedMs))
            throw new InvalidOperationException("ordinary_root_end_before_lifecycle");
        var qiongtuChild=MobileQiongtuRootPolicy.EndPendingOnCancel(root.QiongtuSubskill,cancelled);
        var ended=root with{Status=cancelled?"cancelled":"resolved",EndedMs=now,Reason=reason,QiongtuSubskill=qiongtuChild};
        next.MobileTumoCasts![id]=ledger with{Revision=checked(ledger.Revision+1),Casts=[..ledger.Casts.Take(ledger.Casts.Count-1),ended]};
        var metric=next.MobileMetricRecords[id];next.MobileMetricRecords[id]=metric with{Revision=checked(metric.Revision+1)};
        next.AdventurePlayers[id].Revision=checked(next.AdventurePlayers[id].Revision+1);
        return ended;
    }
}
internal sealed partial class BusinessStore
{
    internal bool MobileTumoDemoEnabled{get;}
    // Dedicated fresh-domain transaction. Reuse the existing whole-save and
    // captured owner publication protocol without enabling ManualGrowth or
    // marking the role as a member of the old learning/growth ledger.
    internal void CommitMobileTumoCastProposal(OnlineState proposal,Action publish,Action validateOwner)
    {
        ArgumentNullException.ThrowIfNull(proposal);ArgumentNullException.ThrowIfNull(publish);ArgumentNullException.ThrowIfNull(validateOwner);
        if(!MobileTumoDemoEnabled||!MobileTumoDemoPolicy.WorldEnabled(State)||!MobileTumoDemoPolicy.WorldEnabled(proposal)||State.MobileTumoWorld!=proposal.MobileTumoWorld)
            throw new InvalidOperationException("mobile_tumo_cast_transaction_disabled");
        if(HasPreparedWholeHold||WholeTransitionUnpublished||WholeTransitionReplacementAttempted)
            throw new InvalidOperationException("mobile_tumo_cast_transition_pending");
        string before=ActiveSkills.PreparedWholeTransition.Fingerprint(State);
        try
        {
            WritePreparedWholeTransition(proposal,before,validateOwner);
            publish();CompletePreparedWholePublication();
        }
        catch(Exception error)
        {
            if(WholeTransitionReplacementAttempted||WholeTransitionUnpublished)
            {
                LatchWholeTransitionRecoveryRequired();
                throw new InvalidOperationException("mobile_tumo_cast_cold_reload_required",error);
            }
            CompletePreparedWholePublication();throw;
        }
    }
}

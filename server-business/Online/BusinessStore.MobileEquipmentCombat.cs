using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using GsFoundation.PlayerBaseAttributes;
using GsFoundation.PlayerBaseRecordSource;
using GsFoundation.EquipmentAttackSource;
using GsFoundation.PlayerZeroAttackSource;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using SourceAttack=GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;

namespace Jianxia2.BusinessHost;

// Every scalar below is a NEW explicit test input, never an original birth default.
internal sealed record StoredMobileEquipmentCombatWorld(
    [property:JsonRequired] string Policy,[property:JsonRequired] int Version,
    [property:JsonRequired] string Provenance,[property:JsonRequired] int Strength,
    [property:JsonRequired] int Dexterity,[property:JsonRequired] int Energy,
    [property:JsonRequired] int Vitalty,[property:JsonRequired] int Observe,
    [property:JsonRequired] int CapExtension,[property:JsonRequired] int Flat,[property:JsonRequired] int Percent,
    [property:JsonRequired] int Attribute003,[property:JsonRequired] int Attribute004,
    [property:JsonRequired] string PackedFiveHex,[property:JsonRequired] bool Slot12KnownEmpty,
    [property:JsonRequired] Dictionary<int,int> OwnerZeroByteOffsets);
internal sealed record StoredMobileEquipmentCombatRng(
    [property:JsonRequired] uint InitialExternalSeed,[property:JsonRequired] uint ExternalSeed,
    [property:JsonRequired] uint InitialProbabilitySeed,[property:JsonRequired] uint ProbabilitySeed,
    [property:JsonRequired] long ExternalDraws,[property:JsonRequired] long ProbabilityDraws);
internal sealed record MobileEquipmentCombatWeapon(
    [property:JsonRequired] long PreviewRevision,[property:JsonRequired] uint Guid,
    [property:JsonRequired] uint Serial,[property:JsonRequired] uint Type,
    [property:JsonRequired] int Detail,[property:JsonRequired] ushort Durability,
    [property:JsonRequired] int PhysicalPacked,[property:JsonRequired] int MagicPacked,
    [property:JsonRequired] int Series);
internal sealed record MobileEquipmentCombatImpact(
    [property:JsonRequired] int Version,[property:JsonRequired] int ActualLevel,
    [property:JsonRequired] int ActualRoute,[property:JsonRequired] MobileEquipmentCombatWeapon Weapon,
    [property:JsonRequired] ProjectedFiveAttributes Attributes,
    [property:JsonRequired] AttackPair Physical,[property:JsonRequired] AttackPair Magic,
    [property:JsonRequired] StoredMobileEquipmentCombatRng Before,
    [property:JsonRequired] StoredMobileEquipmentCombatRng After,
    [property:JsonRequired] int? SampledAttack,[property:JsonRequired] int? SampledWeapon,
    [property:JsonRequired] int ExternalDraws,[property:JsonRequired] int ProbabilityDraws);
internal static class MobileEquipmentCombatPolicy
{
    internal const string Id="new-mobile-equipment-combat-five10-gs35-v1";
    internal const string Provenance="NEW fresh-only test: five bases10, cap extensions0, flat/percent/injury corrections0, no pet. Original birth defaults unknown. Original projected Attack and independent raw Weapon samples; no fixed100 fallback.";
    private static readonly Lazy<OriginalFactionBounce> Table=new(()=>
    {
        using var stream=typeof(MobileEquipmentCombatPolicy).Assembly.GetManifestResourceStream("MobileEquipmentCombat.OriginalFactionBounce")
            ??throw new InvalidDataException("mobile_equipment_combat_source_table_missing");
        using var buffer=new MemoryStream();stream.CopyTo(buffer);return OriginalFactionBounce.LoadPinned(buffer.ToArray());
    });
    internal static LuohanQaProfile Profile=>MobilePracticeSkillPolicy.Profile with{Policy=Id,Attack=0};
    internal static string ProfileHash=>AdventureInitialPolicy.Digest(JsonSerializer.Serialize(Profile,BusinessStore.Json));
    internal static StoredMobileEquipmentCombatWorld CreateWorld()
    {
        var ten=new LoadedBaseStat(10,0);
        return new(Id,1,Provenance,10,10,10,10,10,0,0,0,0,0,
            Convert.ToHexString(PlayerPackedFiveCodec.EncodeNative(new(ten,ten,ten,ten,ten))).ToLowerInvariant(),true,
            ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x=>x,_=>0));
    }
    internal static void RequireCapability(OnlineState state,bool enabled)
    {
        if(!enabled)
        {
            if(state.MobileEquipmentCombatWorld is not null)throw new InvalidDataException("mobile_equipment_combat_capability_required_for_save");
            return;
        }
        if(state.MobileEquipmentCombatWorld is null)
        {
            if(state.Accounts is not {Count:0}||state.Characters is not {Count:0}||state.AdventurePlayers is not {Count:0}||state.Gameplay?.Actors is not {Count:0}||state.MobileMetricRecords is not {Count:0})
                throw new InvalidDataException("mobile_equipment_combat_fresh_save_required");
            state.MobileEquipmentCombatWorld=CreateWorld();
        }
        ValidateWorld(state);
    }
    internal static void ValidateWorld(OnlineState state)
    {
        if(state.MobileMetricRecords is null)throw new InvalidDataException("mobile_equipment_combat_metric_records_missing");
        if(state.MobileEquipmentCombatWorld is not {} w)
        {
            if(state.MobileMetricRecords.Values.Any(m=>m?.PracticeSkill?.EquipmentCombatRng is not null||
                m?.PracticeSkill?.Casts?.Any(c=>c.Impacts.Any(i=>i.EquipmentCombat is not null))==true))
                throw new InvalidDataException("mobile_equipment_combat_world_missing");
            return;
        }
        if(state.MobileMetricRecords.Values.Any(m=>m?.BasicAttack is not null))throw new InvalidDataException("mobile_equipment_combat_basic_ledger_incompatible");
        var expected=CreateWorld();
        if(w.Policy!=Id||w.Version!=1||w.Provenance!=Provenance||w.Strength!=10||w.Dexterity!=10||w.Energy!=10||w.Vitalty!=10||w.Observe!=10||
            w.CapExtension!=0||w.Flat!=0||w.Percent!=0||w.Attribute003!=0||w.Attribute004!=0||w.PackedFiveHex!=expected.PackedFiveHex||
            w.OwnerZeroByteOffsets is null||w.OwnerZeroByteOffsets.Count!=expected.OwnerZeroByteOffsets.Count)
            throw new InvalidDataException("mobile_equipment_combat_explicit_profile");
        _=ExplicitZeroAttackDomain.Require(w.OwnerZeroByteOffsets,w.Slot12KnownEmpty);
    }
    internal static StoredMobileEquipmentCombatRng NewRng()
    {
        byte[] bytes=RandomNumberGenerator.GetBytes(8);uint a=BinaryPrimitives.ReadUInt32LittleEndian(bytes),b=BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(4));
        return new(a,a,b,b,0,0);
    }
    internal static StoredMobileEquipmentCombatRng Initial(StoredMobileEquipmentCombatRng rng)=>
        new(rng.InitialExternalSeed,rng.InitialExternalSeed,rng.InitialProbabilitySeed,rng.InitialProbabilitySeed,0,0);
    internal static void RequireSkillDomain(OnlineState state,StoredMobilePracticeSkill skill)
    {
        bool enabled=state.MobileEquipmentCombatWorld is not null;
        if(!enabled)
        {
            if(skill.EquipmentCombatRng is not null||skill.Casts.Any(c=>c.EquipmentCombatWeapon is not null||c.Impacts.Any(i=>i.EquipmentCombat is not null)))
                throw new InvalidDataException("mobile_equipment_combat_unexpected_receipt");
            return;
        }
        ValidateWorld(state);
        if(skill.EquipmentCombatRng is null||skill.SecondLearning is not null||skill.FuhuLearning is not null||
            skill.WenshuLearning is not null||skill.WeituoLearning is not null||skill.DaxumiLearning is not null||
            skill.Casts.Any(c=>MobilePracticeSkillPolicy.RootSkill(c)!=35||c.EquipmentCombatWeapon is null))
            throw new InvalidDataException("mobile_equipment_combat_only_gs35");
    }
    internal static MobileEquipmentCombatWeapon CaptureWeapon(OnlineState state,uint id)
    {
        var preview=state.MobileEquipmentPreviews[id];
        var actual=MobileEquipmentExchangePolicy.CurrentWeapon(state,id);
        if(actual is null)return new(preview.Revision,0,0,0,0,0,0,0,0);
        if(state.MobileWeaponInstances is not {} instances||!instances.TryGetValue(actual.Guid,out var item)||
            item.Character!=id||item.Generation!=preview.Generation||item.Guid!=actual.Guid||item.Serial!=actual.SerialNumber||item.Type!=actual.TypeId)
            throw new InvalidOperationException("mobile_equipment_combat_weapon_instance_required");
        return new(preview.Revision,item.Guid,item.Serial,item.Type,item.Detail,item.CurrentDurability,item.PhysicalPacked,item.MagicPacked,item.Series);
    }
    internal static void RequireWeapon(OnlineState state,uint id,MobileEquipmentCombatWeapon stamp,long resolvedMs)
    {
        if(stamp is null||!state.MobileEquipmentPreviews.TryGetValue(id,out var preview)||stamp.PreviewRevision<1||stamp.PreviewRevision>preview.Revision)
            throw new InvalidDataException("mobile_equipment_combat_weapon_revision");
        if(stamp.Guid==0)
        {
            if(stamp.Serial!=0||stamp.Type!=0||stamp.Detail!=0||stamp.Durability!=0||stamp.PhysicalPacked!=0||stamp.MagicPacked!=0||stamp.Series!=0)
                throw new InvalidDataException("mobile_equipment_combat_naked_stamp");
            return;
        }
        if(state.MobileWeaponInstances is not {} records||!records.TryGetValue(stamp.Guid,out var item)||item.Character!=id||item.Generation!=preview.Generation||
            item.Serial!=stamp.Serial||item.Type!=stamp.Type||item.Detail!=stamp.Detail||item.CurrentDurability!=stamp.Durability||
            item.PhysicalPacked!=stamp.PhysicalPacked||item.MagicPacked!=stamp.MagicPacked||item.Series!=stamp.Series||item.Grant.AcceptedMs>resolvedMs)
            throw new InvalidDataException("mobile_equipment_combat_source_instance_stamp");
    }
    // Pure and shared: no RNG initialization, sampling, receipt or persistence.
    internal static (ProjectedFiveAttributes Attributes,ExplicitZeroAttackDomain Domain,ProjectedPlayerAttack Attack)
        ProjectKnown(OnlineState state,uint id,MobileEquipmentCombatWeapon weapon,int actualLevel,int actualRoute,long resolvedMs)
    {
        ValidateWorld(state);var world=state.MobileEquipmentCombatWorld??throw new InvalidDataException("mobile_equipment_combat_world_required");
        if(actualLevel!=state.Gameplay.Actors[id].Level||actualLevel!=2||actualRoute!=state.AdventurePlayers[id].Route||actualRoute!=0)
            throw new InvalidDataException("mobile_equipment_combat_actual_level_route");
        RequireWeapon(state,id,weapon,resolvedMs);
        var values=PlayerPackedFiveCodec.Decode(Convert.FromHexString(world.PackedFiveHex));
        KnownSourceInt K(int v)=>KnownSourceInt.FromOriginal(v);
        OriginalBaseStat Stat(LoadedBaseStat v)=>new(K(v.NpcBase),K(v.NpcCapExtension),K(world.Flat),K(world.Percent));
        // Original field layout/operators applied to explicitly NEW producer inputs.
        var attributes=PlayerBaseAttributePrefix.Project(new(K(5),K(actualLevel),K(actualRoute),K(world.Attribute003),K(world.Attribute004),
            Stat(values.Strength),Stat(values.Dexterity),Stat(values.Energy),Stat(values.Vitalty),Stat(values.Observe)),Table.Value);
        var domain=ExplicitZeroAttackDomain.Require(world.OwnerZeroByteOffsets,world.Slot12KnownEmpty);
        // Actual wire10 was resolved above. Native slot2 uses only its resolved-positive
        // existence here;1 is a local source-interface token, never a wire slot or Guid.
        var item=weapon.Guid==0?new EquippedWeapon(true,0,false,0,0,0,0,0):
            new EquippedWeapon(true,1,true,weapon.Detail,weapon.Durability,1,weapon.PhysicalPacked,weapon.MagicPacked);
        var projected=SourceAttack.Project(new(5,actualRoute,attributes,item,weapon.Series),domain);
        return(attributes,domain,projected);
    }
    internal static Jianxia2.Shared.MobileEquipmentInspection? InspectKnown(OnlineState state,uint id,long now)
    {
        if(state.MobileEquipmentCombatWorld is null||!state.Gameplay.Actors.TryGetValue(id,out var actor)||actor.Level!=2||
            !state.AdventurePlayers.TryGetValue(id,out var player)||player.Route!=0||!state.MobileEquipmentPreviews.ContainsKey(id))return null;
        MobileEquipmentCombatWeapon weapon;
        try{weapon=CaptureWeapon(state,id);}
        catch(InvalidOperationException e)when(e.Message=="mobile_equipment_combat_weapon_instance_required"){return null;}
        var known=ProjectKnown(state,id,weapon,actor.Level,player.Route,now);
        Jianxia2.Shared.MobileEquipmentAttackRange Range(AttackPair p)=>new(p.Minimum,p.Maximum);
        Jianxia2.Shared.MobileEquipmentWeaponInspection? item=weapon.Guid==0?null:new(weapon.Guid,weapon.Serial,weapon.Type,weapon.Durability,
            Range(GsFoundation.EquipmentAttackSource.EquipmentAttackSource.DecodePair(weapon.PhysicalPacked)),
            Range(GsFoundation.EquipmentAttackSource.EquipmentAttackSource.DecodePair(weapon.MagicPacked)));
        return new(id,player.CharacterGeneration,actor.Revision,weapon.PreviewRevision,Range(known.Attack.Physical),Range(known.Attack.Magic),item);
    }
    internal static (LuohanImpactTrace Trace,MobileEquipmentCombatImpact Receipt) Resolve(OnlineState state,uint id,int skill,
        int hp,uint skillProbabilitySeed,long resolvedMs,StoredMobileEquipmentCombatRng before,
        MobileEquipmentCombatWeapon weapon,int actualLevel,int actualRoute)
    {
        if(skill is not(35 or 177 or 178))throw new InvalidDataException("mobile_equipment_combat_actual_level_route");
        var (attributes,domain,projected)=ProjectKnown(state,id,weapon,actualLevel,actualRoute,resolvedMs);
        uint external=before.ExternalSeed,probability=before.ProbabilitySeed;int externalDraws=0,probabilityDraws=0;
        int Rand(){external=unchecked(external*1664525u+1013904223u);externalDraws++;return (int)(external>>1);}
        uint Lcg(uint limit){if(limit==0)return 0;probability=unchecked(probability*3877u+29573u);probabilityDraws++;return probability%limit;}
        DualAttackSample? sample=null;
        DualAttackSample Sample(){var result=SourceAttack.Sample(projected,domain,1,0,Rand,Lcg);sample=result.Values;return result.Values;}
        var trace=LuohanSource.ResolveEquipment(LuohanSource.Row(skill,1),Profile,hp,skillProbabilitySeed,Sample);
        var after=before with{ExternalSeed=external,ProbabilitySeed=probability,
            ExternalDraws=checked(before.ExternalDraws+externalDraws),ProbabilityDraws=checked(before.ProbabilityDraws+probabilityDraws)};
        return(trace,new(1,actualLevel,actualRoute,weapon,attributes,projected.Physical,projected.Magic,before,after,
            sample?.Attack,sample?.Weapon,externalDraws,probabilityDraws));
    }
    internal static (LuohanImpactTrace Trace,StoredMobileEquipmentCombatRng Next) Replay(OnlineState state,uint id,int skill,int hp,uint skillProbabilitySeed,
        MobilePracticeImpactReceipt impact,StoredMobileEquipmentCombatRng rng)
    {
        var receipt=impact.EquipmentCombat??throw new InvalidDataException("mobile_equipment_combat_impact_receipt_missing");
        if(receipt.Before!=rng)throw new InvalidDataException("mobile_equipment_combat_rng_continuity");
        var replay=Resolve(state,id,skill,hp,skillProbabilitySeed,impact.ResolvedMs,rng,receipt.Weapon,receipt.ActualLevel,receipt.ActualRoute);
        if(replay.Receipt!=receipt)throw new InvalidDataException("mobile_equipment_combat_impact_replay");
        return(replay.Trace,replay.Receipt.After);
    }
}
internal sealed partial class BusinessStore
{
    internal bool MobileEquipmentCombatEnabled{get;private set;}
}

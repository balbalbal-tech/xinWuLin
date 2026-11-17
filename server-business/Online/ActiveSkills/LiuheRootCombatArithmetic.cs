using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using GsFoundation.PlayerBaseAttributes;
using GsFoundation.PlayerZeroAttackSource;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
using SourceAttack=GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;

namespace Jianxia2.BusinessHost.ActiveSkills;

// A caller supplies five known values and their owner witness. No constructor,
// Capture or replay here manufactures five10 or accepts an omitted attribute.
internal sealed record LiuheAttributeWitness(
    [property:JsonRequired] int Version,[property:JsonRequired] string ProducerId,
    [property:JsonRequired] string ProducerHash,[property:JsonRequired] int WorldVersion,
    [property:JsonRequired] string WorldPolicy,[property:JsonRequired] string WorldHash,
    [property:JsonRequired] uint Character,[property:JsonRequired] int Generation,
    [property:JsonRequired] int PlayerLevel,[property:JsonRequired] int PlayerRoute,
    [property:JsonRequired] long ActorRevision,[property:JsonRequired] long PlayerRevision,
    [property:JsonRequired] long WeaponOwnerRevision,[property:JsonRequired] int? Strength,
    [property:JsonRequired] int? RootBone,[property:JsonRequired] int? Dexterity,
    [property:JsonRequired] int? Energy,[property:JsonRequired] int? Observe);
internal sealed record LiuheRootSnapshot(
    [property:JsonRequired] int Version,[property:JsonRequired] string ArithmeticHash,
    [property:JsonRequired] LiuheAttributeWitness Attributes,[property:JsonRequired] BladePhysicalAttackSnapshot Glove);
internal sealed record LiuheRootResolution(
    [property:JsonRequired] LiuheRootSnapshot Snapshot,
    [property:JsonRequired] int GsType,[property:JsonRequired] int GsDamageType,[property:JsonRequired] int GsSeries,
    [property:JsonRequired] BladeRootCombatTrace Combat,
    [property:JsonRequired] uint ExternalSeedBefore,[property:JsonRequired] uint ExternalSeedAfter,
    [property:JsonRequired] int ExternalDrawCount);

internal static class LiuheRootCombatArithmetic
{
    internal const string Contract="NEW-liuhe110-L1-real1005-explicit-five-primary-source-only-v1";
    internal const string ProducerId="NEW-liuhe110-L1-route0-explicit-finite-attributes-v1";
    internal const string ProducerRules="NEW-explicit-known-five-values-not-original-birth;no-five10-default;"+
        "mandatory-nullable0..10050;L1-route0;world48/49/50-exact-policy-hash-version;"+
        "character-generation-actor-player-weapon-owner-revisions-distinct;"+
        "capture-revisions-equal;historical-revisions-nondecreasing;reproduced-witness-exact-equality";
    internal const string ArithmeticRules="source110-mobile11798-L1;GS-Type1-DamageType0-Series7-distinct-not-NEW-settlement-alias;"+
        "source-root-sha="+LiuheSourceConfig.SourceHash+";source-functions-sha="+LiuheSourceConfig.FunctionsHash+
        ";source-skills-sha="+LiuheSource.SkillsHash+";GS-MP5-AtoEFMYZ0-X200-PA0-PB20-PC0-PD100-PX100;"+
        "Unity-export-E100-and-childX250-not-imported;actual1005-instance2-generation1-durability70-original-weapon-rebuild;"+
        "mandatory-explicit-five-producer-no-fallback;source-kind5-physical-mode0-actor-sample-two-P0-overrides-rawWeapon;"+
        "NEW-external1664525+1013904223-independent-from-probability3877+29573-not-original-global-RNG;"+
        "NEW-NPC-only-L1-route0-effective-leveldiff0-Dacheng-accuracy-dodge0-hitcap95;"+
        "NEW-Type0-settlement-fixeddef4-percent3-penetration10-neutral-indices0,0-critical0-destiny0;"+
        "miss-retains-source-proof-no-external-or-factor-or-critical-draw;"+
        "child239-L1-prob0-factor0-no-dispatch-no-proc-draw;vertigo15-persist1-unexecuted;"+
        "no-Go-sector-missile67-PVP;source-interval36-not-ms;no-ordinary-registration-timing-or-authority";
    internal static readonly string ProducerHash=Hash(ProducerRules);
    internal static readonly string ArithmeticHash=Hash(ArithmeticRules);
    private static string Hash(string text)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();
    internal static void ValidateSource()=>LiuheSource.ValidateSource();
    private static ExplicitZeroAttackDomain ZeroDomain()=>ExplicitZeroAttackDomain.Require(
        ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x=>x,_=>0),true);
    internal static ProjectedFiveAttributes RequireAttributes(LiuheAttributeWitness? a)
    {
        if(a is null)throw new InvalidDataException("liuhe_attribute_witness_required");
        if(a.Version!=1||a.ProducerId!=ProducerId||a.ProducerHash!=ProducerHash)
            throw new InvalidDataException("liuhe_attribute_producer_identity");
        if(!KnownWorld(a)||a.Character==0||a.Generation<1||a.PlayerLevel!=1||a.PlayerRoute!=0||
            a.ActorRevision<1||a.PlayerRevision<1||a.WeaponOwnerRevision<1)
            throw new InvalidDataException("liuhe_attribute_owner_fence");
        int Value(int? n,string name)
        {
            if(n is null)throw new NotSupportedException("liuhe_attribute_unknown_"+name);
            if(n is <0 or >10050)throw new NotSupportedException("liuhe_attribute_out_of_domain_"+name);
            return n.Value;
        }
        return new(Value(a.Strength,"strength"),Value(a.Dexterity,"dexterity"),Value(a.Energy,"energy"),
            Value(a.RootBone,"root_bone"),Value(a.Observe,"observe"));
    }
    private static bool KnownWorld(LiuheAttributeWitness a)=>a.WorldVersion switch
    {
        48=>a.WorldPolicy==MobileBladeRootCombatContract.RuntimeMode&&a.WorldHash==MobileBladeRootCombatPolicy.Hash,
        49=>a.WorldPolicy==MobileBladeRootFieldContract.RuntimeMode&&a.WorldHash==MobileBladeRootCombatPolicy.FieldHash,
        50=>a.WorldPolicy==MobileBladeRootEnduranceContract.RuntimeMode&&a.WorldHash==MobileBladeRootCombatPolicy.EnduranceHash,
        51=>a.WorldPolicy==MobileBladeRootCombatContract.RuntimeMode&&a.WorldHash==MobileBladeRootCombatPolicy.V2Hash,
        52=>a.WorldPolicy==MobileBladeRootFieldContract.RuntimeMode&&a.WorldHash==MobileBladeRootCombatPolicy.V2FieldHash,
        53=>a.WorldPolicy==MobileBladeRootEnduranceContract.RuntimeMode&&a.WorldHash==MobileBladeRootCombatPolicy.V2EnduranceHash,
        MobileBladeRootCombatPolicy.RegisteredCostVersion=>a.WorldPolicy==MobileBladeRootCombatContract.RuntimeMode&&a.WorldHash==MobileBladeRootCombatPolicy.RegisteredCostHash,
        MobileBladeRootCombatPolicy.RegisteredCostFieldVersion=>a.WorldPolicy==MobileBladeRootFieldContract.RuntimeMode&&a.WorldHash==MobileBladeRootCombatPolicy.RegisteredCostFieldHash,
        MobileBladeRootCombatPolicy.RegisteredCostEnduranceVersion=>a.WorldPolicy==MobileBladeRootEnduranceContract.RuntimeMode&&a.WorldHash==MobileBladeRootCombatPolicy.RegisteredCostEnduranceHash,
        MobileQiongtuSurvivalProfileContract.WorldVersion=>a.WorldPolicy==MobileBladeRootEnduranceContract.RuntimeMode&&a.WorldHash==MobileBladeRootCombatPolicy.QiongtuSurvivalEnduranceHash,
        MobileWuchangKnockbackProfileContract.WorldVersion=>a.WorldPolicy==MobileBladeRootEnduranceContract.RuntimeMode&&a.WorldHash==MobileBladeRootCombatPolicy.WuchangKnockbackEnduranceHash,
        _=>false
    };
    private static bool KnownEnduranceWorld(LiuheAttributeWitness a)=>a.WorldPolicy==MobileBladeRootEnduranceContract.RuntimeMode&&(a.WorldVersion switch
    {
        50=>a.WorldHash==MobileBladeRootCombatPolicy.EnduranceHash,
        53=>a.WorldHash==MobileBladeRootCombatPolicy.V2EnduranceHash,
        MobileBladeRootCombatPolicy.RegisteredCostEnduranceVersion=>a.WorldHash==MobileBladeRootCombatPolicy.RegisteredCostEnduranceHash,
        MobileQiongtuSurvivalProfileContract.WorldVersion=>a.WorldHash==MobileBladeRootCombatPolicy.QiongtuSurvivalEnduranceHash,
        MobileWuchangKnockbackProfileContract.WorldVersion=>a.WorldHash==MobileBladeRootCombatPolicy.WuchangKnockbackEnduranceHash,
        _=>false
    });
    private static ProjectedPlayerAttack Project(BladePhysicalAttackSnapshot g)=>SourceAttack.Project(
        new(5,g.PlayerRoute,g.Attributes,new(true,1,true,g.Detail,g.Durability,1,g.PhysicalPacked,g.MagicPacked),g.WeaponSeries),ZeroDomain());

    internal static LiuheRootSnapshot Capture(OnlineState state,uint id,LiuheAttributeWitness? witness)
    {
        var values=RequireAttributes(witness);var a=witness!;ValidateOwner(state,id,a,false);
        if(MobileTumoEquipmentPolicy.View(state,id) is not {Approved:true,Type:MobileLuohanWeaponCatalog.Type})
            throw new InvalidOperationException("liuhe_actual1005_equipped_required");
        var item=MobileTumoEquipmentPolicy.Instance(state,id,MobileLuohanWeaponCatalog.Type);
        var g=new BladePhysicalAttackSnapshot(1,a.WeaponOwnerRevision,item.Guid,item.Serial,item.SourceInstanceId,
            item.SourceGeneration,item.ItemSeed,item.CreationTime,0,item.CurrentDurability,item.PhysicalPacked,item.MagicPacked,
            item.Series,a.PlayerLevel,a.PlayerRoute,values,default,default);
        var p=Project(g);var result=new LiuheRootSnapshot(1,ArithmeticHash,a,g with{Physical=p.Physical,Magic=p.Magic});
        ValidateSnapshotShape(result);return result;
    }
    private static void ValidateOwner(OnlineState state,uint id,LiuheAttributeWitness a,bool historical)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(state)||state.MobileTumoWorld is not {} world||
            !state.AdventurePlayers.TryGetValue(id,out var player)||!state.Gameplay.Actors.TryGetValue(id,out var actor)||
            MobileTumoEquipmentPolicy.Find(state,id) is not {} owner||a.Character!=id||a.Generation!=player.CharacterGeneration||
            a.WorldVersion!=world.Version||a.WorldPolicy!=world.Policy||a.WorldHash!=world.Sha256||
            a.PlayerLevel!=actor.Level||a.PlayerRoute!=player.Route||
            (historical?a.ActorRevision>actor.Revision||a.PlayerRevision>player.Revision||a.WeaponOwnerRevision>owner.Revision:
                a.ActorRevision!=actor.Revision||a.PlayerRevision!=player.Revision||a.WeaponOwnerRevision!=owner.Revision))
            throw new InvalidDataException("liuhe_live_owner_mismatch");
        MobileTumoEquipmentPolicy.ValidatePlayer(state,id);
    }
    internal static void ValidateSnapshotShape(LiuheRootSnapshot? snapshot)
    {
        if(snapshot is null||snapshot.Version!=1||snapshot.ArithmeticHash!=ArithmeticHash||snapshot.Glove is null)
            throw new InvalidDataException("liuhe_snapshot_identity");
        var values=RequireAttributes(snapshot.Attributes);var a=snapshot.Attributes;var g=snapshot.Glove;
        if(g.Version!=1||g.InventoryRevision!=a.WeaponOwnerRevision||g.PlayerLevel!=a.PlayerLevel||g.PlayerRoute!=a.PlayerRoute||
            g.Detail!=0||g.Durability!=70||g.WeaponGuid!=MobileLuohanWeaponCatalog.WireGuid(a.Character)||g.WeaponSerial!=g.WeaponGuid||
            g.SourceInstanceId!=2||g.SourceGeneration!=1||g.Attributes!=values)
            throw new InvalidDataException("liuhe_glove_snapshot_identity");
        var original=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(
            MobileTumoEquipmentPolicy.GloveTemplate,g.ItemSeed,g.CreationTime);
        if(g.PhysicalPacked!=original.PhysicalPacked||g.MagicPacked!=original.MagicPacked||g.WeaponSeries!=original.Series)
            throw new InvalidDataException("liuhe_glove_source_rebuild");
        var projected=Project(g);
        if(g.Physical!=projected.Physical||g.Magic!=projected.Magic)
            throw new InvalidDataException("liuhe_attribute_attack_projection");
    }
    internal static void ValidateSnapshot(OnlineState state,uint id,LiuheRootSnapshot? snapshot)
    {
        ValidateSnapshotShape(snapshot);var s=snapshot!;ValidateOwner(state,id,s.Attributes,true);
        var item=MobileTumoEquipmentPolicy.Instance(state,id,MobileLuohanWeaponCatalog.Type);var g=s.Glove;
        // Historical captures use the persistent actual source instance. A later
        // legal equipment change need not leave the glove currently equipped.
        if(g.WeaponGuid!=item.Guid||g.WeaponSerial!=item.Serial||g.SourceInstanceId!=item.SourceInstanceId||
            g.SourceGeneration!=item.SourceGeneration||g.ItemSeed!=item.ItemSeed||g.CreationTime!=item.CreationTime||
            g.Durability!=item.CurrentDurability||g.PhysicalPacked!=item.PhysicalPacked||g.MagicPacked!=item.MagicPacked||g.WeaponSeries!=item.Series)
            throw new InvalidDataException("liuhe_historical_source_instance");
    }
    internal static void ValidateProducerReplay(LiuheRootSnapshot? snapshot,LiuheAttributeWitness? reproduced)
    {
        ValidateSnapshotShape(snapshot);_=RequireAttributes(reproduced);
        if(snapshot!.Attributes!=reproduced)throw new InvalidDataException("liuhe_producer_replay");
    }

    // Pure primary proposal. Transactional target creation/epoch, timing, MP,
    // receipt publication and saved stream cursors are deliberately NOT owned here.
    internal static LiuheRootResolution Resolve(LiuheRootSnapshot snapshot,bool targetIsNpc,int hp,
        uint probabilitySeed,uint externalSeed,MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant)
    {
        ValidateSource();ValidateSnapshotShape(snapshot);var config=LiuheSource.Parameters;
        if(!targetIsNpc)throw new NotSupportedException("liuhe_NEW_primary_npc_only");
        var expectedHealth=KnownEnduranceWorld(snapshot.Attributes)?MobileBladeRootEnduranceContract.TargetHealth:MobileBladeRootEnduranceContract.StandardHealth;
        if((health!=expectedHealth&&health!=RegisteredSkillTargets.Health)||hp<1||hp>health.MaxHp)throw new NotSupportedException("liuhe_target_health_domain");
        var g=snapshot.Glove;var projected=Project(g);
        int rate=TrainingArithmetic.HitRate(new(BladeRootCombatArithmetic.DachengAccuracy(grant),0,0,0,10,10,5,95));
        var hit=TrainingArithmetic.DrawProbability(probabilitySeed,rate);
        uint probability=hit.NextSeed,external=externalSeed;int draws=1,externalDraws=0;
        int? actorDraw=null,weaponDraw=null,attack=null,weapon=null,raw=null;
        ProbabilityDraw? maximum=null,midpoint=null,factor=null;BladeRootCombatSettlement? settled=null;
        if(!hit.Passed)return Finish("miss");
        int DrawExternal()
        {
            external=unchecked(external*1664525u+1013904223u);int value=(int)(external>>1);externalDraws++;
            if(externalDraws==1&&g.Physical.Minimum!=g.Physical.Maximum)actorDraw=value;else weaponDraw=value;
            return value;
        }
        uint DrawOverride(uint limit)
        {
            if(limit!=100)throw new InvalidDataException("liuhe_sample_probability_limit");
            var v=TrainingArithmetic.DrawProbability(probability,0);probability=v.NextSeed;draws++;
            if(maximum is null)maximum=v;else if(midpoint is null)midpoint=v;else throw new InvalidDataException("liuhe_sample_override_count");
            return (uint)v.Draw;
        }
        var sample=SourceAttack.Sample(projected,ZeroDomain(),0,0,DrawExternal,DrawOverride);
        if(sample.ProbabilityLcgDraws!=2||sample.Values.ExternalRandDraws!=externalDraws)
            throw new InvalidDataException("liuhe_sample_draw_count");
        attack=sample.Values.Attack;weapon=sample.Values.Weapon;var a=g.Attributes;
        int value=TrainingArithmetic.Factor(new(new(a.Strength18,a.Vitalty21,a.Dexterity19,a.Energy20,a.Observe22),
            config.Damage,attack.Value,weapon.Value,1));
        raw=TrainingArithmetic.ApplyIdentityCap(value,config.CapM);
        int chance=TrainingArithmetic.Probability(new(config.PA,config.PB,config.PC,config.PD,config.PX,attack.Value,0,1));
        if(chance!=100)throw new InvalidDataException("liuhe_source_probability");
        factor=TrainingArithmetic.DrawProbability(probability,chance);probability=factor.Value.NextSeed;draws++;
        if(!factor.Value.Passed)return Finish("factor_miss");
        // A selected NEW bounded generic settlement, not a claim that GS Type1
        // or Series7 dispatches this way. No other root's Resolve is invoked.
        settled=BladeRootCombatArithmetic.SettleKnownRawFactor(raw.Value,hp,probability);
        probability=settled.CriticalDraw.NextSeed;draws++;return Finish("hit");
        LiuheRootResolution Finish(string outcome)=>new(snapshot,LiuheSource.GsType,LiuheSource.GsDamageType,LiuheSource.GsSeries,
            new(Contract,110,11798,1,g.PlayerLevel,g.PlayerRoute,g.Attributes,raw,100,rate,probabilitySeed,probability,draws,
                hit,factor,settled,hp,settled?.HpAfter??hp,settled?.Damage??0,outcome)
            {DachengPassive=grant,PhysicalAttack=new(g,externalSeed,external,externalDraws,actorDraw,weaponDraw,maximum,midpoint,attack,weapon,raw)},
            externalSeed,external,externalDraws);
    }
}

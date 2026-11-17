using System.Text.Json.Serialization;
using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

internal sealed record StoredQiongtuSubskillReceipt
{
    [JsonRequired] public int Version{get;init;}
    [JsonRequired] public string PolicyId{get;init;}="";
    [JsonRequired] public string PolicySha256{get;init;}="";
    [JsonRequired] public long CastSequence{get;init;}
    [JsonRequired] public int ParentSkillId{get;init;}
    [JsonRequired] public int ChildSkillId{get;init;}
    [JsonRequired] public int Probability{get;init;}
    [JsonRequired] public uint SelectionSeedBefore{get;init;}
    [JsonRequired] public uint SelectionSeedAfter{get;init;}
    [JsonRequired] public int Ordinal{get;init;}
    [JsonRequired] public uint TargetUid{get;init;}
    [JsonRequired] public long TargetCreation{get;init;}
    [JsonRequired] public string TargetSessionEpoch{get;init;}="";
    [JsonRequired] public string Status{get;init;}="";
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? DueAcceptedCoreFrame{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ProbabilityDraw? SelectionDraw{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredMobileBladeRootImpact? Impact{get;init;}
}

internal sealed record QiongtuAttributeWitness(
    [property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,
    [property:JsonRequired] string PolicyHash,[property:JsonRequired] string WorldPolicy,
    [property:JsonRequired] string WorldHash,[property:JsonRequired] uint Character,
    [property:JsonRequired] int Generation,[property:JsonRequired] int Level,
    [property:JsonRequired] int Route,[property:JsonRequired] long ActorRevision,
    [property:JsonRequired] long PlayerRevision,[property:JsonRequired] long WeaponOwnerRevision,
    [property:JsonRequired] int? Strength,[property:JsonRequired] int? RootBone,
    [property:JsonRequired] int? Dexterity,[property:JsonRequired] int? Energy,
    [property:JsonRequired] int? Observe);
internal sealed record QiongtuRootSnapshot(
    [property:JsonRequired] int Version,[property:JsonRequired] QiongtuAttributeWitness Attributes,
    [property:JsonRequired] BladePhysicalAttackSnapshot Stick);
internal sealed partial record StoredMobileTumoCast
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public QiongtuRootSnapshot? QiongtuSnapshot{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredQiongtuSubskillReceipt? QiongtuSubskill{get;init;}
}
internal sealed partial record StoredMobileTumoCasts
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? QiongtuPolicyId{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? QiongtuPolicySha256{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? QiongtuPolicyFirstSequence{get;init;}
}
internal static class MobileQiongtuRootPolicy
{
    internal static StoredQiongtuSubskillReceipt? EndPendingOnCancel(StoredQiongtuSubskillReceipt? child,bool cancelled)=>
        cancelled&&child is{Status:"pending"} pending?pending with{Status="terminated"}:child;

    private static bool Matches(StoredMobileTumoCast c)=>MobileQiongtuRootContract.IsQiongtu(c.DefinitionId);
    internal static uint WireGuid(uint id)=>RootWeaponLiveCombatAdapter.WireGuid(116,id);
    internal static void ValidateMarker(StoredMobileTumoCasts owner)
    {
        var first=owner.Casts.FirstOrDefault(Matches);
        if(first is null)
        {
            if(owner.QiongtuPolicyId is not null||owner.QiongtuPolicySha256 is not null||owner.QiongtuPolicyFirstSequence is not null)
                throw new InvalidDataException("qiongtu_marker_without_receipt");
            return;
        }
        if(owner.QiongtuPolicyId!=MobileQiongtuRootContract.PolicyId||owner.QiongtuPolicySha256!=MobileQiongtuRootContract.Sha256||owner.QiongtuPolicyFirstSequence!=first.Sequence)
            throw new InvalidDataException("qiongtu_first_receipt_policy");
        foreach(var c in owner.Casts.Where(Matches))
            if(c.SourceSkillId!=2336||c.DisplaySkillId!=11802)throw new InvalidDataException("qiongtu_receipt_identity");
    }
    internal static StoredMobileTumoCasts Activated(StoredMobileTumoCasts owner,MobileBladeActionDefinition d)
    {
        if(!MobileQiongtuRootContract.MatchesDefinition(d))return owner;
        var first=owner.Casts.FirstOrDefault(Matches)??throw new InvalidOperationException("qiongtu_accept_receipt_required");
        if(owner.QiongtuPolicyId is not null){ValidateMarker(owner);return owner;}
        if(owner.QiongtuPolicySha256 is not null||owner.QiongtuPolicyFirstSequence is not null)
            throw new InvalidOperationException("qiongtu_partial_marker");
        return owner with{QiongtuPolicyId=MobileQiongtuRootContract.PolicyId,QiongtuPolicySha256=MobileQiongtuRootContract.Sha256,QiongtuPolicyFirstSequence=first.Sequence};
    }
    // Explicit NEW finite producer. No scalar default inside the arithmetic;
    // no claim that ten is recovered original birth/current native attributes.
    private static QiongtuAttributeWitness Produce(OnlineState s,uint id)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(s)||s.MobileTumoWorld is not{} world||
            !s.AdventurePlayers.TryGetValue(id,out var p)||!s.Gameplay.Actors.TryGetValue(id,out var a)||
            a.Level!=1||p.Route!=0||MobileTumoEquipmentPolicy.Find(s,id) is not{} owner)
            throw new InvalidDataException("qiongtu_finite_world_producer_domain");
        MobileTumoEquipmentPolicy.ValidatePlayer(s,id);
        return new(1,MobileQiongtuRootContract.ValuePolicyId,MobileQiongtuRootContract.ValueSha256,
            world.Policy,world.Sha256,id,p.CharacterGeneration,a.Level,p.Route,a.Revision,p.Revision,owner.Revision,
            10,10,10,10,10);
    }
    internal static void ValidateShape(QiongtuRootSnapshot? snapshot)
    {
        if(snapshot is not{Version:1,Attributes:{} a,Stick:{} stick}||
            a.Version!=1||a.PolicyId!=MobileQiongtuRootContract.ValuePolicyId||a.PolicyHash!=MobileQiongtuRootContract.ValueSha256||
            string.IsNullOrEmpty(a.WorldPolicy)||a.WorldPolicy.Length>256||a.WorldHash is not{Length:64}||!a.WorldHash.All(char.IsAsciiHexDigit)||
            a.Character is 0 or >0xFFFFFF||a.Generation<1||a.Level!=1||a.Route!=0||
            a.ActorRevision<1||a.PlayerRevision<1||a.WeaponOwnerRevision<1||
            a.Strength!=10||a.RootBone!=10||a.Dexterity!=10||a.Energy!=10||a.Observe!=10||
            stick.InventoryRevision!=a.WeaponOwnerRevision||stick.WeaponGuid!=WireGuid(a.Character)||
            stick.PlayerLevel!=a.Level||stick.PlayerRoute!=a.Route)
            throw new InvalidDataException("qiongtu_explicit_attribute_snapshot_required");
        RootWeaponCombatArithmetic.ValidateHistoricalSnapshot(116,stick,stick);
        if(stick.Attributes.Strength18!=a.Strength||stick.Attributes.Vitalty21!=a.RootBone||
            stick.Attributes.Dexterity19!=a.Dexterity||stick.Attributes.Energy20!=a.Energy||stick.Attributes.Observe22!=a.Observe)
            throw new InvalidDataException("qiongtu_attribute_stick_snapshot_mismatch");
    }
    internal static QiongtuRootSnapshot Capture(OnlineState s,uint id)
    {
        var witness=Produce(s,id);
        var snapshot=new QiongtuRootSnapshot(1,witness,QiongtuRootCombatArithmetic.Capture(s,id));
        ValidateShape(snapshot);return snapshot;
    }
    internal static void ValidateAccepted(OnlineState s,uint id,StoredMobileTumoCast c)
    {
        if(!Matches(c))
        {
            if(c.QiongtuSnapshot is not null)throw new InvalidDataException("qiongtu_snapshot_for_other_root");
            return;
        }
        if(c.SourceSkillId!=2336||c.DisplaySkillId!=11802||c.SkillLevel!=1||c.ManaCost!=MobileTumoDemoPolicy.DefinitionFor(s,c).ManaCost||
            c.MagicAttack is not null||c.PhysicalAttack is not null||c.OrdinaryAttack is not null||
            c.WuyingThree is not null||c.MeihuaSnapshot is not null||c.LieyangTwo is not null)
            throw new InvalidDataException("qiongtu_snapshot_source_exclusivity");
        ValidateShape(c.QiongtuSnapshot);var snap=c.QiongtuSnapshot!;
        QiongtuRootCombatArithmetic.ValidateSnapshot(s,id,snap.Stick);
        if(snap.Stick.WeaponGuid!=c.WeaponGuid||snap.Stick.WeaponSerial!=c.WeaponSerial)
            throw new InvalidDataException("qiongtu_accepted_weapon_mismatch");
        var now=Produce(s,id);var accepted=snap.Attributes;
        if(accepted.ActorRevision>now.ActorRevision||accepted.PlayerRevision>now.PlayerRevision||accepted.WeaponOwnerRevision>now.WeaponOwnerRevision||
            accepted!=now with{ActorRevision=accepted.ActorRevision,PlayerRevision=accepted.PlayerRevision,WeaponOwnerRevision=accepted.WeaponOwnerRevision})
            throw new InvalidDataException("qiongtu_historical_attribute_producer_changed");
    }

    internal static StoredQiongtuSubskillReceipt CreateChildReceipt(StoredMobileTumoCast cast,
        BladeRootCombatTrace trace,long dueCoreFrame,bool survivalProfile=false)
    {
        if(!Matches(cast))throw new InvalidOperationException("qiongtu_child_parent_required");
        if(trace.SourceSkillId!=2336)throw new InvalidDataException("qiongtu_child_selection_trace");
        if(trace.Damage<1||trace.HpAfter==0)
            return new(){Version=1,PolicyId=MobileQiongtuSubskillContract.PolicyId,PolicySha256=MobileQiongtuSubskillContract.Sha256,CastSequence=cast.Sequence,
                ParentSkillId=2336,ChildSkillId=MobileQiongtuSubskillContract.ChildSkillId,Probability=MobileQiongtuSubskillContract.Probability,
                SelectionSeedBefore=0,SelectionSeedAfter=0,Ordinal=MobileQiongtuSubskillContract.Ordinal,
                TargetUid=cast.TargetUid??MobileBladeRootEnduranceContract.TargetUid,TargetCreation=cast.TargetCreation,
                TargetSessionEpoch=cast.TargetSessionEpoch??"",Status="not-eligible"};
        if(dueCoreFrame<1||cast.TargetSessionEpoch is null)throw new InvalidDataException("qiongtu_child_due_frame");
        uint seed=ChildSeed(cast,trace,survivalProfile);var draw=TrainingArithmetic.DrawProbability(seed,MobileQiongtuSubskillContract.Probability);
        return new(){Version=1,PolicyId=MobileQiongtuSubskillContract.PolicyId,PolicySha256=MobileQiongtuSubskillContract.Sha256,CastSequence=cast.Sequence,
            ParentSkillId=2336,ChildSkillId=MobileQiongtuSubskillContract.ChildSkillId,Probability=MobileQiongtuSubskillContract.Probability,
            SelectionSeedBefore=seed,SelectionSeedAfter=draw.NextSeed,Ordinal=MobileQiongtuSubskillContract.Ordinal,
            TargetUid=cast.TargetUid??MobileBladeRootEnduranceContract.TargetUid,TargetCreation=cast.TargetCreation,
            TargetSessionEpoch=cast.TargetSessionEpoch,Status=draw.Passed?"pending":"not-selected",
            DueAcceptedCoreFrame=draw.Passed?dueCoreFrame:null,SelectionDraw=draw};
    }
    private static uint ChildSeed(StoredMobileTumoCast cast,BladeRootCombatTrace trace,bool survivalProfile=false)
    {
        string canonical=survivalProfile?
            FormattableString.Invariant($"{MobileQiongtuSurvivalProfileContract.PolicyId}|{cast.Sequence}|{cast.TargetUid??MobileBladeRootEnduranceContract.TargetUid}"):
            FormattableString.Invariant($"{MobileQiongtuSubskillContract.PolicyId}|{cast.Sequence}|{cast.TargetUid??MobileBladeRootEnduranceContract.TargetUid}|{cast.TargetCreation}|{cast.TargetSessionEpoch}|{trace.SeedBefore}|{trace.SeedAfter}");
        return BinaryPrimitives.ReadUInt32LittleEndian(SHA256.HashData(Encoding.UTF8.GetBytes(canonical)));
    }
    internal static void ValidateChild(StoredMobileTumoCast cast,bool survivalProfile=false)
    {
        var child=cast.QiongtuSubskill;
        if(!Matches(cast)){if(child is not null)throw new InvalidDataException("qiongtu_child_for_other_skill");return;}
        if(child is not{Version:1}||child.PolicyId!=MobileQiongtuSubskillContract.PolicyId||child.PolicySha256!=MobileQiongtuSubskillContract.Sha256||child.CastSequence!=cast.Sequence||
            child.ParentSkillId!=2336||child.ChildSkillId!=MobileQiongtuSubskillContract.ChildSkillId||child.Probability!=MobileQiongtuSubskillContract.Probability||child.Ordinal!=MobileQiongtuSubskillContract.Ordinal||
            child.TargetUid!=(cast.TargetUid??MobileBladeRootEnduranceContract.TargetUid)||child.TargetCreation!=cast.TargetCreation||
            child.TargetSessionEpoch!=cast.TargetSessionEpoch)throw new InvalidDataException("qiongtu_child_receipt_identity");
        if(cast.RootImpact is not{} root)throw new InvalidDataException("qiongtu_child_primary_missing");
        bool eligible=root.Trace.Damage>0&&root.Trace.HpAfter>0;
        if(eligible)
        {
            uint seed=ChildSeed(cast,root.Trace,survivalProfile);var expected=TrainingArithmetic.DrawProbability(seed,MobileQiongtuSubskillContract.Probability);
            if(child.SelectionSeedBefore!=seed||child.SelectionSeedAfter!=expected.NextSeed||child.SelectionDraw!=expected)
                throw new InvalidDataException("qiongtu_child_selection_replay");
        }
        else if(child.SelectionSeedBefore!=0||child.SelectionSeedAfter!=0||child.SelectionDraw is not null)
            throw new InvalidDataException("qiongtu_child_ineligible_selection");
        switch(child.Status)
        {
            case "not-eligible":
                if(eligible||child.DueAcceptedCoreFrame is not null||child.Impact is not null)throw new InvalidDataException("qiongtu_child_ineligible_shape");
                break;
            case "not-selected":
                if(!eligible||child.SelectionDraw is not{Passed:false}||child.DueAcceptedCoreFrame is not null||child.Impact is not null)
                    throw new InvalidDataException("qiongtu_child_not_selected_shape");
                break;
            case "pending":
                if(!eligible||child.SelectionDraw is not{Passed:true}||child.DueAcceptedCoreFrame!=cast.FollowupDueAcceptedCoreFrame||child.Impact is not null)
                    throw new InvalidDataException("qiongtu_child_pending_shape");
                break;
            case "resolved":
                if(child.SelectionDraw is not{Passed:true}||child.Impact is null||child.Impact!=cast.FollowupImpact||
                    child.DueAcceptedCoreFrame!=cast.FollowupDueAcceptedCoreFrame)throw new InvalidDataException("qiongtu_child_resolved_shape");
                break;
            case "terminated":
                if(child.SelectionDraw is not{Passed:true}||child.Impact is not null||cast.Status!="cancelled")
                    throw new InvalidDataException("qiongtu_child_terminated_shape");
                break;
            default:throw new InvalidDataException("qiongtu_child_status");
        }
    }
}

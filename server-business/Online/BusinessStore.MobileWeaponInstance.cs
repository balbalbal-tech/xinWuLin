using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json.Serialization;
using GsFoundation.EquipmentAttackSource;
using SourceAttack=GsFoundation.EquipmentAttackSource.EquipmentAttackSource;

namespace Jianxia2.BusinessHost;

// NEW opt-in authoritative instance producer. The original arithmetic consumes
// these explicit persisted inputs; it does not choose the host seed or time.
internal sealed record MobileWeaponInstanceInputs(uint Seed,uint CreationTime);
internal sealed record StoredMobileWeaponInstance
{
    [JsonRequired] public int Version{get;init;}
    [JsonRequired] public string Policy{get;init;}="";
    [JsonRequired] public string TemplateSha256{get;init;}="";
    [JsonRequired] public string RebuildSha256{get;init;}="";
    [JsonRequired] public uint Character{get;init;}
    [JsonRequired] public int Generation{get;init;}
    [JsonRequired] public uint Guid{get;init;}
    [JsonRequired] public uint Serial{get;init;}
    [JsonRequired] public uint Type{get;init;}
    [JsonRequired] public int Ordinal{get;init;}
    [JsonRequired] public int Genre{get;init;}
    [JsonRequired] public int Detail{get;init;}
    [JsonRequired] public int Particular{get;init;}
    [JsonRequired] public uint ItemSeed{get;init;}
    [JsonRequired] public uint CreationTime{get;init;}
    [JsonRequired] public ushort MaximumDurability{get;init;}
    [JsonRequired] public ushort CurrentDurability{get;init;}
    [JsonRequired] public int PhysicalPacked{get;init;}
    [JsonRequired] public int MagicPacked{get;init;}
    [JsonRequired] public int Series{get;init;}
    [JsonRequired] public MobileIronSpearGrant Grant{get;init;}=null!;
}
internal static class MobileWeaponInstancePolicy
{
    internal const int Version=1;
    internal const string Id="new-mobile-weapon-instance-source-v1";
    internal const string RebuildSha256="ed7382e75f534e6b3c151bcd73a2ea5ac3caf709416da646b757fcc95dfc9869";
    private sealed record Identity(uint Character,int Generation,uint Guid,uint Serial,uint Type,int Ordinal,MobileIronSpearGrant Grant);
    internal readonly record struct Template(int Ordinal,int Genre,int Detail,int Particular,WeaponTemplate Fields);
    internal static Template Resolve(uint type)=>type switch
    {
        1006=>new(0,0,6,97,new(0,6,0,70,SourceAttack.PackPair(new(10,30)),0)),
        1008=>new(1,0,4,108,new(0,4,0,50,SourceAttack.PackPair(new(10,24)),0)),
        1009=>new(2,0,5,29,new(0,5,0,70,SourceAttack.PackPair(new(18,36)),0)),
        1011=>new(3,0,9,75,new(0,9,0,70,SourceAttack.PackPair(new(14,28)),0)),
        1002=>new(4,0,7,1,new(0,7,0,70,SourceAttack.PackPair(new(13,27)),SourceAttack.PackPair(new(22,44)))),
        1005=>new(5,0,0,3,new(0,0,0,70,SourceAttack.PackPair(new(20,40)),SourceAttack.PackPair(new(17,33)))),
        1007=>new(6,0,1,42,new(0,1,0,70,SourceAttack.PackPair(new(16,32)),0)),
        1013=>new(7,0,11,1,new(0,11,0,70,SourceAttack.PackPair(new(13,27)),SourceAttack.PackPair(new(17,33)))),
        // Exact GS(0,14,10016) durability50; mobile prototype durable70 is separate presentation metadata.
        1015=>new(8,0,14,10016,new(0,14,0,50,SourceAttack.PackPair(new(60,120)),0)),
        _=>throw new InvalidDataException("mobile_weapon_instance_unproven_type")
    };
    internal static uint TimeSeconds(long unixMilliseconds)
    {
        if(unixMilliseconds<0||unixMilliseconds/1000>uint.MaxValue)throw new InvalidDataException("mobile_weapon_instance_time_domain");
        return checked((uint)(unixMilliseconds/1000));
    }
    internal static MobileWeaponInstanceInputs NewInputs(long acceptedMs)=>new(
        BinaryPrimitives.ReadUInt32LittleEndian(RandomNumberGenerator.GetBytes(4)),TimeSeconds(acceptedMs));
    private static IEnumerable<Identity> Identities(OnlineState state)
    {
        if(state.MobileIronSpears is {} spears)foreach(var s in spears.Values)
        {
            if(s is null)throw new InvalidDataException("mobile_weapon_instance_owner");
            yield return new(s.Character,s.Generation,s.Guid,s.Serial,1006,0,s.Grant);
        }
        if(state.MobileWeaponSupplies is {} supplies)foreach(var owner in supplies.Values)
        {
            if(owner?.Items is null)throw new InvalidDataException("mobile_weapon_instance_owner");
            foreach(var i in owner.Items)
            {
                if(i is null)throw new InvalidDataException("mobile_weapon_instance_owner");
                yield return new(owner.Character,owner.Generation,i.Guid,i.Serial,i.Type,i.Ordinal,i.Grant);
            }
        }
    }
    internal static void RequireCapability(OnlineState state,bool enabled)
    {
        if(!enabled)
        {
            if(state.MobileWeaponInstances is not null)throw new InvalidDataException("mobile_weapon_instance_capability_required_for_save");
            return;
        }
        if(state.MobileWeaponInstances is null&&Identities(state).Any())
            throw new InvalidDataException("mobile_weapon_instance_fresh_supply_save_required");
        Validate(state);
    }
    internal static void Validate(OnlineState state)
    {
        if(state.MobileWeaponInstances is not {} records)return;
        var identities=Identities(state).ToArray();
        if(records.Count<1||records.Count>2000||records.Count!=identities.Length||identities.Select(i=>i.Guid).Distinct().Count()!=identities.Length)
            throw new InvalidDataException("mobile_weapon_instance_membership");
        // Existing inventory owners remain authoritative for every actual Guid
        // and Serial, including old six-item instances and both medicine grants.
        MobileWeaponSupplyPolicy.ValidateWireIdentifiers(state);
        foreach(var item in identities)
        {
            var template=Resolve(item.Type);
            if(!records.TryGetValue(item.Guid,out var r)||r is null||r.Guid!=item.Guid||r.Serial!=item.Serial||
                r.Character!=item.Character||r.Generation!=item.Generation||r.Type!=item.Type||r.Ordinal!=item.Ordinal||r.Ordinal!=template.Ordinal||
                r.Version!=Version||r.Policy!=Id||r.TemplateSha256!=MobileIronSpearPolicy.SourceSha256||r.RebuildSha256!=RebuildSha256||
                r.Genre!=template.Genre||r.Detail!=template.Detail||r.Particular!=template.Particular||r.Grant is null||r.Grant!=item.Grant||
                r.CreationTime!=TimeSeconds(item.Grant.AcceptedMs)||r.MaximumDurability!=template.Fields.MaximumDurability||r.CurrentDurability!=r.MaximumDurability)
                throw new InvalidDataException("mobile_weapon_instance_identity_or_source");
            var generated=SourceAttack.RebuildOrdinaryWeapon(template.Fields,r.ItemSeed,r.CreationTime);
            if(r.PhysicalPacked!=generated.PhysicalPacked||r.MagicPacked!=generated.MagicPacked||r.Series!=generated.Series)
                throw new InvalidDataException("mobile_weapon_instance_rebuild_mismatch");
        }
    }
    internal static void StageClaim(OnlineState next,uint character,uint type,MobileIronSpearGrant grant,MobileWeaponInstanceInputs inputs)
    {
        var item=Identities(next).SingleOrDefault(i=>i.Character==character&&i.Type==type)
            ??throw new InvalidOperationException("mobile_weapon_instance_item_missing");
        if(item.Grant!=grant||inputs.CreationTime!=TimeSeconds(grant.AcceptedMs))throw new InvalidDataException("mobile_weapon_instance_grant_mismatch");
        var t=Resolve(type);var generated=SourceAttack.RebuildOrdinaryWeapon(t.Fields,inputs.Seed,inputs.CreationTime);
        next.MobileWeaponInstances??=[];
        if(!next.MobileWeaponInstances.TryAdd(item.Guid,new()
        {
            Version=Version,Policy=Id,TemplateSha256=MobileIronSpearPolicy.SourceSha256,RebuildSha256=RebuildSha256,
            Character=character,Generation=item.Generation,Guid=item.Guid,Serial=item.Serial,Type=type,Ordinal=t.Ordinal,
            Genre=t.Genre,Detail=t.Detail,Particular=t.Particular,ItemSeed=inputs.Seed,CreationTime=inputs.CreationTime,
            MaximumDurability=generated.MaximumDurability,CurrentDurability=generated.MaximumDurability,
            PhysicalPacked=generated.PhysicalPacked,MagicPacked=generated.MagicPacked,Series=generated.Series,Grant=grant
        }))throw new InvalidOperationException("mobile_weapon_instance_already_owned");
        Validate(next);
    }
}
internal sealed partial class BusinessStore
{
    internal bool MobileWeaponInstanceEnabled{get;private set;}
}

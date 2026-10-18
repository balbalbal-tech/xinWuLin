using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.MobileWorldProtocol;

namespace Jianxia2.BusinessHost;

// NEW one-item appearance supply, independently owned from the frozen six and medicines.
internal sealed record MobileIronSpearGrant(
    [property:JsonRequired] string OperationId,[property:JsonRequired] long AcceptedMs,
    [property:JsonRequired] string MovementSession,[property:JsonRequired] uint SourceNpc,
    [property:JsonRequired] long SourceCreation,[property:JsonRequired] long ActorRevision,
    [property:JsonRequired] long PlayerRevision,[property:JsonRequired] long PreviewRevision);
internal sealed record StoredMobileIronSpear
{
    [JsonRequired] public string Policy {get;init;}="";
    [JsonRequired] public string SourceSha256 {get;init;}="";
    [JsonRequired] public uint Character {get;init;}
    [JsonRequired] public int Generation {get;init;}
    [JsonRequired] public uint Guid {get;init;}
    [JsonRequired] public uint Serial {get;init;}
    [JsonRequired] public long Revision {get;init;}
    // -1 means equipment slot10. Otherwise an actual combined bag cell, never6/7.
    [JsonRequired] public int BagSlot {get;init;}
    [JsonRequired] public MobileIronSpearGrant Grant {get;init;}=null!;
}
internal static class MobileIronSpearPolicy
{
    internal const string Id="new-mobile-single-iron-spear-appearance-v1";
    internal const string SourceSha256="6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e";
    internal const uint Type=1006,EquipmentSlot=10;
    internal static uint WireGuid(uint character)
    {if(character is 0 or >=0x40000000u)throw new InvalidDataException("mobile_iron_spear_identity_domain");return 0x40000000u|character;}
    internal static StoredMobileIronSpear? Find(OnlineState state,uint character)=>state.MobileIronSpears?.GetValueOrDefault(character);
    internal static bool SpearGuidAvailable(OnlineState state,uint value)=>state.MobileIronSpears?.Values.All(x=>x.Guid!=value&&x.Serial!=value)!=false;
    internal static bool GuidAvailable(OnlineState state,uint value)=>value!=0&&MobileFemaleEquipmentPolicy.GuidAvailable(state,value)&&SpearGuidAvailable(state,value)&&
        state.MobileEquipmentPreviews.Values.All(p=>p.Items.All(i=>i.Guid!=value&&i.SerialNumber!=value))&&
        state.MobileMetricRecords.Values.All(m=>m.Medicine?.Grant.WireGuid!=value&&m.HpMedicine?.Grant.WireGuid!=value)&&MobileWeaponSupplyPolicy.GuidAvailable(state,value);
    internal static void ValidateWireIdentifiers(OnlineState state)
    {
        if(state.MobileWeaponSupplies is not null){MobileWeaponSupplyPolicy.ValidateWireIdentifiers(state);return;}
        if(state.MobileIronSpears is null)return;
        var ids=new HashSet<uint>();
        void Add(uint guid,uint serial)
        {if(guid==0||serial==0||!ids.Add(guid)||serial!=guid&&!ids.Add(serial))throw new InvalidDataException("mobile_iron_spear_wire_collision");}
        foreach(var preview in state.MobileEquipmentPreviews.Values)foreach(var i in preview.Items)Add(i.Guid,i.SerialNumber);
        foreach(var metric in state.MobileMetricRecords.Values)
        {
            if(metric.Medicine is {} mp)Add(mp.Grant.WireGuid,mp.Grant.WireGuid);
            if(metric.HpMedicine is {} hp)Add(hp.Grant.WireGuid,hp.Grant.WireGuid);
        }
        foreach(var spear in state.MobileIronSpears.Values)
        {if(spear is null)throw new InvalidDataException("mobile_iron_spear_record");Add(spear.Guid,spear.Serial);}
    }
    internal static void Validate(OnlineState state)
    {
        if(state.MobileIronSpears is null)return;
        if(state.MobileIronSpears.Count>1000)throw new InvalidDataException("mobile_iron_spear_capacity");
        ValidateWireIdentifiers(state);
        foreach(var (id,s) in state.MobileIronSpears)
        {
            if(s is null||!state.AdventurePlayers.TryGetValue(id,out var player)||!state.Gameplay.Actors.TryGetValue(id,out var actor)||
                !state.MobileEquipmentPreviews.TryGetValue(id,out var preview)||!state.MobileMetricRecords.ContainsKey(id)||
                s.Character!=id||s.Generation!=player.CharacterGeneration||s.Generation!=preview.Generation||s.Policy!=Id||s.SourceSha256!=SourceSha256||
                s.Guid!=WireGuid(id)||s.Serial!=s.Guid||s.Revision is <1 or >1_000_000_000||s.BagSlot is <-1 or >=64 or 6 or 7||
                s.Grant is not {} g||!MobilePracticeSkillPolicy.ValidOperation(g.OperationId)||g.SourceNpc!=24849||
                g.SourceCreation<=0||string.IsNullOrEmpty(g.MovementSession)||g.MovementSession.Length>128||
                g.AcceptedMs<player.CreatedUtc.ToUnixTimeMilliseconds()||g.AcceptedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()||
                g.ActorRevision<1||g.ActorRevision>actor.Revision||g.PlayerRevision<1||g.PlayerRevision>player.Revision||g.PreviewRevision<1||g.PreviewRevision>preview.Revision)
                throw new InvalidDataException("mobile_iron_spear_owner_or_receipt");
            if(s.BagSlot==-1?preview.Equipment.ContainsKey(EquipmentSlot):preview.Bag[s.BagSlot]!=0)
                throw new InvalidDataException("mobile_iron_spear_location_conflict");
        }
    }
    internal static ItemProp Prop(StoredMobileIronSpear spear)=>new(){Guid=spear.Guid,SerialNumber=spear.Serial,TypeId=Type,
        Count=1,Owner=spear.Character,Creator=spear.Character,Status=0};
    internal static List<ItemInSlot> Bag(OnlineState state,uint character)=>MobileEquipmentExchangePolicy.Bag(state,character);
    internal static List<ItemInSlot> Equipped(OnlineState state,uint character)=>MobileEquipmentExchangePolicy.Equipped(state,character);
    internal static int FreeBagCell(OnlineState state,uint character,uint requested=uint.MaxValue,bool preferEight=false)=>MobileEquipmentExchangePolicy.FreeBagCell(state,character,requested,preferEight);
    internal static void StageClaim(OnlineState next,uint id,int generation,MobileIronSpearGrant grant)
    {
        if(Find(next,id) is not null)throw new InvalidOperationException("mobile_iron_spear_already_owned");
        if(!next.AdventurePlayers.TryGetValue(id,out var player)||player.CharacterGeneration!=generation||
            !next.MobileEquipmentPreviews.TryGetValue(id,out var preview)||preview.Generation!=generation)
            throw new InvalidOperationException("mobile_iron_spear_owner");
        if(preview.Bag[6]!=0||preview.Bag[7]!=0)throw new InvalidOperationException("mobile_iron_spear_reserved_slots_occupied");
        uint wire=WireGuid(id);
        if(!GuidAvailable(next,wire))throw new InvalidOperationException("mobile_iron_spear_wire_collision");
        int cell=FreeBagCell(next,id,preferEight:true);if(cell<0)throw new InvalidOperationException("mobile_iron_spear_bag_full");
        next.MobileIronSpears??=[];
        next.MobileIronSpears.Add(id,new(){Character=id,Generation=generation,Policy=Id,SourceSha256=SourceSha256,Guid=wire,Serial=wire,Revision=1,BagSlot=cell,Grant=grant});
        Validate(next);
    }
    internal static (uint Equipment,uint Bag) StageSwap(OnlineState next,uint id,uint sourceSlot,uint targetSlot,bool equip)=>
        MobileEquipmentExchangePolicy.StageSwap(next,id,sourceSlot,targetSlot,equip);

}
internal sealed partial class BusinessStore
{
    internal bool MobileIronSpearEnabled {get;private set;}
    internal void ConfigureMobileIronSpear(bool enabled)
    {
        if(!enabled&&State.MobileIronSpears is {Count:>0})throw new InvalidDataException("mobile_iron_spear_capability_required_for_save");
        MobileIronSpearPolicy.Validate(State);MobileIronSpearEnabled=enabled;
    }
    internal T CommitMobileIronSpear<T>(uint character,int generation,Func<OnlineState,T> stage,Action validateOwner)=>
        CommitMobileEquipmentExchange(character,generation,stage,validateOwner);
}

using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost;

// Once-only NEW grant in the private fresh-character transaction. The pure
// contribution owner is retained, not recreated or incrementally applied on load.
internal sealed record StoredMobileDachengPassiveOwner
{
    [JsonRequired] public uint Character{get;init;}
    [JsonRequired] public int Generation{get;init;}
    [JsonRequired] public string SourceSha256{get;init;}="";
    [JsonRequired] public DachengPassiveState State{get;init;}=null!;
    [JsonRequired] public MobileDachengPassiveGrant Grant{get;init;}=null!;
}
internal static class MobileDachengPassivePolicy
{
    private static readonly Lazy<DachengPassiveSource> Source=new(()=>
    {
        string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
        return DachengPassiveSource.Parse(TumoSourceConfig.ReadDacheng(30,1,
            File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(root,"dacheng","30.lua"))));
    });
    private static DachengKnownInt K(int n)=>DachengKnownInt.FromKnown(n);
    internal static void InitializeFresh(OnlineState next,uint id)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(next)||next.MobileDachengPassives is null||
           next.MobileDachengPassives.ContainsKey(id)||next.MobileMetricRecords.ContainsKey(id)||
           !next.AdventurePlayers.TryGetValue(id,out var player)||player.CharacterGeneration<1||
           player.Hp!=100||player.MaxHp!=100||!next.Gameplay.Actors.TryGetValue(id,out var actor)||actor.Level!=1||player.Route!=0)
            throw new InvalidOperationException("dacheng_fresh_known_baseline_required");
        var identity=new DachengOwner(id,player.CharacterGeneration);
        var before=NewDachengPassiveContributions.Create(identity,Source.Value,new(K(100),K(100),K(100)));
        var enabled=NewDachengPassiveContributions.Select(before,identity,1,true,new(K(100),K(100)));
        var p=enabled.Projection;var grant=MobileDachengPassiveContract.Grant;
        if(!enabled.Changed||enabled.State.Revision!=2||p is not{Hp:100,MaxHp:105,Mp:100,MaxMp:110,Accuracy:120}||
           p.Contribution!=new DachengPassiveValues(5,10,20)||DachengPassiveSource.ScriptSha256!=MobileDachengPassiveContract.SourceSha256)
            throw new InvalidDataException("dacheng_fresh_projection");
        var owner=new StoredMobileDachengPassiveOwner{Character=id,Generation=player.CharacterGeneration,
            SourceSha256=DachengPassiveSource.ScriptSha256,State=enabled.State,Grant=grant};
        // Both assignments are still inside the uncommitted creation proposal.
        // The caller creates the matching metric record, validates and writes once.
        next.MobileDachengPassives.Add(id,owner);player.Hp=p.Hp;player.MaxHp=p.MaxHp;
    }
    private static StoredMobileDachengPassiveOwner RequireOwner(OnlineState state,uint id)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(state)||!state.AdventurePlayers.TryGetValue(id,out var player)||
           state.MobileDachengPassives?.GetValueOrDefault(id) is not{} owner||owner.Character!=id||owner.Generation!=player.CharacterGeneration||
           owner.SourceSha256!=DachengPassiveSource.ScriptSha256||!MobileDachengPassiveContract.IsGrantValid(owner.Grant)||
           owner.State is null)
            throw new InvalidDataException("dacheng_grant_owner_identity");
        NewDachengPassiveContributions.Validate(owner.State);
        var expected=new DachengPassiveState(NewDachengPassiveContributions.Policy,1,new(id,player.CharacterGeneration),2,true,false,new(100,100,100));
        if(owner.State!=expected)throw new InvalidDataException("dacheng_grant_selected_baseline");
        var projected=NewDachengPassiveContributions.Project(owner.State,new(K(100),K(100)));
        if(projected is not{Hp:100,MaxHp:105,Mp:100,MaxMp:110,Accuracy:120}||projected.Contribution!=Source.Value.Values)
            throw new InvalidDataException("dacheng_grant_source_projection");
        return owner;
    }
    internal static MobileDachengPassiveGrant? Snapshot(OnlineState state,uint id)
    {
        if(MobileBladeRootCombatPolicy.WorldEnabled(state))return RequireOwner(state,id).Grant;
        if(state.MobileDachengPassives is not null)throw new InvalidDataException("dacheng_grant_requires_root_world");
        return null;
    }
    internal static int MaximumMana(OnlineState state,uint id)=>Snapshot(state,id)?.MaxMp??100;
    internal static bool PlayerEligible(OnlineState state,uint id)
    {
        if(!state.AdventurePlayers.TryGetValue(id,out var p))return false;
        if(!MobileBladeRootCombatPolicy.WorldEnabled(state))return state.MobileDachengPassives is null&&p.Hp==100&&p.MaxHp==100;
        try{return Snapshot(state,id) is{} grant&&p.MaxHp==grant.MaxHp&&(state.MobileMetricRecords.TryGetValue(id,out var metric)&&metric.RootEnemyCombat is not null?
            MobileRootEnemyCombatPolicy.ValidHealth(metric,p.Hp,p.MaxHp):p.Hp>=1&&p.Hp<=grant.MaxHp);}
        catch(InvalidDataException){return false;}
    }
    internal static void ValidateAccepted(OnlineState state,uint id,MobileDachengPassiveGrant? accepted)
    {
        if(accepted!=Snapshot(state,id))throw new InvalidDataException("dacheng_accepted_grant_identity");
    }
    internal static void Validate(OnlineState state)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(state))
        {if(state.MobileDachengPassives is not null)throw new InvalidDataException("dacheng_grant_requires_root_world");return;}
        if(state.MobileDachengPassives is null||state.MobileDachengPassives.Count!=state.Characters.Count)
            throw new InvalidDataException("dacheng_grant_membership");
        foreach(uint id in state.Characters.Keys)
        {
            var grant=RequireOwner(state,id).Grant;var p=state.AdventurePlayers[id];
            if(p.MaxHp!=grant.MaxHp||p.Hp<0||p.Hp>grant.MaxHp||!state.MobileMetricRecords.TryGetValue(id,out var record)||
               record.Resources.Hp!=p.Hp||record.Resources.MaxHp!=grant.MaxHp||record.Resources.MaxMp!=grant.MaxMp||
               record.Resources.Mp<0||record.Resources.Mp>grant.MaxMp)
                throw new InvalidDataException("dacheng_grant_current_resources");
        }
    }
}

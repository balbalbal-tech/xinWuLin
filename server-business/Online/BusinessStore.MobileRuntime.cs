using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Server.GS.WalkStep;

namespace Jianxia2.BusinessHost;

// NEW durable admission provenance. No native address, transient FIFO, or
// selection token is persisted. Idle-only: movement has no exposed producer.
internal sealed record StoredMobileRuntime
{
    [JsonRequired] public required uint CharacterId { get; init; }
    [JsonRequired] public required long CharacterGeneration { get; init; }
    [JsonRequired] public required string ProfileId { get; init; }
    [JsonRequired] public required int ProfileVersion { get; init; }
    [JsonRequired] public required string ProfileSha256 { get; init; }
    [JsonRequired] public required string HostPolicySha256 { get; init; }
    [JsonRequired] public required long Revision { get; init; }
    [JsonRequired] public required long MetricXMillionths { get; init; }
    [JsonRequired] public required long MetricZMillionths { get; init; }
    [JsonRequired] public required int Direction64 { get; init; }
    [JsonRequired] public required int Hp { get; init; }
    [JsonRequired] public required int MaxHp { get; init; }
    [JsonRequired] public required int Mp { get; init; }
    [JsonRequired] public required int MaxMp { get; init; }
    [JsonRequired] public required int ThirdResource { get; init; }
    [JsonRequired] public required int MaxThirdResource { get; init; }
    [JsonRequired] public required int GlobalR { get; init; }
    [JsonRequired] public required string WorldPolicy { get; init; }
}
internal static class MobileRuntimePolicy
{
    internal const string WorldPolicy = "new-owned-idle-single-region-map100-no-triggers-v1";
    internal static readonly string Hash = AdventureInitialPolicy.Digest("new-mobile-host-idle-admission-v1|metric-fixed1e6-ToEven|q16-projection-mirror|direction0|hp-preserved100/100|mp100/100|third100/100|R18|source-speed1|future-metric-speed4-disabled|"+WorldPolicy);
    internal static (long X,long Z) Metric(AdventurePosition p) =>
        (checked((long)Math.Round((AdventureNavigation.AnchorX + AdventureNavigation.ScaleX * ((double)p.XQ16 / AdventurePosition.Scale - 1607))*1_000_000,MidpointRounding.ToEven)),
         checked((long)Math.Round((AdventureNavigation.AnchorZ + AdventureNavigation.ScaleY * ((double)p.YQ16 / AdventurePosition.Scale - 2970))*1_000_000,MidpointRounding.ToEven)));
    // After enrollment the metric pair is the sole durable position authority;
    // the existing business position is a checked output mirror. Idle-only input
    // has exact native-div64 coordinates, avoiding a second writable position.
    internal static AdventurePosition Mirror(StoredMobileRuntime r) => new(100,
        checked((long)Math.Round(((r.MetricXMillionths/1_000_000d-AdventureNavigation.AnchorX)/AdventureNavigation.ScaleX+1607)*AdventurePosition.Scale,MidpointRounding.ToEven)),
        checked((long)Math.Round(((r.MetricZMillionths/1_000_000d-AdventureNavigation.AnchorZ)/AdventureNavigation.ScaleY+2970)*AdventurePosition.Scale,MidpointRounding.ToEven)));
    internal static bool BaseEligible(OnlineState s,uint id,bool preserveActualHp=false)
    {
        if(!s.AdventurePlayers.TryGetValue(id,out var p)||!s.Gameplay.Actors.TryGetValue(id,out var a)||
           !s.Characters.TryGetValue(id,out var c)||c.ProvenanceKind!=AdventureInitialPolicy.ProvenanceKind)return false;
        return AdventureInitialPolicy.ProfileValid(p)&&p.AppearanceId==1011&&p.Gender=="male"&&p.Experience==0&&p.Sect==0&&p.Route==0&&
            (preserveActualHp?p.Hp>0&&p.Hp<=p.MaxHp&&p.MaxHp<=int.MaxValue:p.Hp==100&&p.MaxHp==100)&&a.Level==1&&a.Potential==0&&a.Skills.Count==0&&a.Economy?.Cash==0&&
            a.Economy.Skill3Recipes is{Count:0}&&a.Travel?.FightState==0&&a.Travel.PartyId is null&&
            p.Inventory.Items.Count==0&&p.Inventory.Equipment.Count==0&&p.Inventory.BagSlots.All(v=>v==0)&&
            p.CombatResources is null&&p.OrdinaryGrowth is null&&p.NoviceHunting is null&&p.OrdinaryCrafting is null&&
            p.OrdinaryProgression is null&&p.OrdinaryStorage is null&&p.HeadgearUse is null&&p.Quest283 is null&&
            p.FactionTravel is null&&p.CityTour is null&&p.StarterTraining is null&&p.StarterTown is null&&
            !s.ActiveSkills.ContainsKey(id)&&!s.CombatSkills.ContainsKey(id);
    }
    internal static StoredMobileRuntime New(OnlineState s,uint id)
    {
        if(!BaseEligible(s,id)||s.AdventurePlayers[id].Position!=AdventureInitialPolicy.Spawn)
            throw new InvalidDataException("mobile_runtime_fresh_enrollment_required");
        var p=s.AdventurePlayers[id];var metric=Metric(p.Position);
        return new(){CharacterId=id,CharacterGeneration=p.CharacterGeneration,ProfileId=NewMobileRuntimeProfile.Id,
            ProfileVersion=NewMobileRuntimeProfile.Version,ProfileSha256=NewMobileRuntimeProfile.Hash,HostPolicySha256=Hash,
            Revision=1,MetricXMillionths=metric.X,MetricZMillionths=metric.Z,Direction64=0,Hp=checked((int)p.Hp),MaxHp=checked((int)p.MaxHp),
            Mp=100,MaxMp=100,ThirdResource=100,MaxThirdResource=100,GlobalR=18,WorldPolicy=WorldPolicy};
    }
    internal static void Validate(OnlineState s)
    {
        if(s.MobileRuntimeRecords is null)throw new InvalidDataException("mobile_runtime_records_missing");
        foreach(var (id,r) in s.MobileRuntimeRecords)
        {
            if(r is null||!BaseEligible(s,id))throw new InvalidDataException("mobile_runtime_profile_incompatible");
            var p=s.AdventurePlayers[id];var metric=Metric(p.Position);
            if(r.CharacterId!=id||r.CharacterGeneration!=p.CharacterGeneration||r.ProfileId!=NewMobileRuntimeProfile.Id||
                r.ProfileVersion!=NewMobileRuntimeProfile.Version||r.ProfileSha256!=NewMobileRuntimeProfile.Hash||r.HostPolicySha256!=Hash||
                r.Revision is <1 or >AdventureInitialPolicy.MaximumRevision||!AdventureInitialPolicy.PositionDomain(p.Position)||
                r.MetricXMillionths!=metric.X||r.MetricZMillionths!=metric.Z||Mirror(r)!=p.Position||p.Position.XQ16%64!=0||p.Position.YQ16%64!=0||r.Direction64!=0||r.Hp!=p.Hp||r.MaxHp!=p.MaxHp||
                r.Mp!=100||r.MaxMp!=100||r.ThirdResource!=100||r.MaxThirdResource!=100||r.GlobalR!=18||r.WorldPolicy!=WorldPolicy)
                throw new InvalidDataException("mobile_runtime_record_incompatible");
        }
    }
}
internal sealed partial class BusinessStore
{
    internal StoredMobileRuntime EnrollMobileRuntime(uint id)
    {
        Validate(State);
        var record=State.MobileRuntimeRecords.TryGetValue(id,out var existing)
            ? existing with { Revision=checked(existing.Revision+1) }
            : MobileRuntimePolicy.New(State,id);
        var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(State,Json),Json)!;
        next.MobileRuntimeRecords[id]=record;
        var resolved=WantedMapEntryPersistence.RemoveResolved(next);
        State.MobileRuntimeRecords.EnsureCapacity(State.MobileRuntimeRecords.Count+1);
        Write(next); // Combined durable boundary BEFORE any registry publication.
        State.MobileRuntimeRecords[id]=record;
        foreach(var movement in resolved)State.WantedMapEntries.Remove(movement.CharacterId);
        return record;
    }
}

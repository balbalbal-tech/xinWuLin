using System.Globalization;
using Jianxia2.Shared;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;

namespace Jianxia2.BusinessHost;

internal sealed record StoredMobileMetricResources
{
    [JsonRequired] public required int Hp {get;init;}
    [JsonRequired] public required int MaxHp {get;init;}
    [JsonRequired] public required int Mp {get;init;}
    [JsonRequired] public required int MaxMp {get;init;}
    [JsonRequired] public required int Third {get;init;}
    [JsonRequired] public required int MaxThird {get;init;}
    [JsonRequired] public required int Counter18D4 {get;init;}
    [JsonRequired] public required ushort Word18B4 {get;init;}
    [JsonRequired] public required int Idle18C4 {get;init;}
    [JsonRequired] public required int Counter18B0 {get;init;}
    [JsonRequired] public required int Counter18CC {get;init;}
    internal NewMobileResourceState ToRuntime()=>new(Hp,MaxHp,Mp,MaxMp,Third,MaxThird,Counter18D4,Word18B4,Idle18C4,Counter18B0,Counter18CC);
    internal static StoredMobileMetricResources From(NewMobileResourceState r)=>new(){Hp=r.Hp,MaxHp=r.MaxHp,Mp=r.Mp,MaxMp=r.MaxMp,Third=r.Third,MaxThird=r.MaxThird,
        Counter18D4=r.Counter18D4,Word18B4=r.Word18B4,Idle18C4=r.Idle18C4,Counter18B0=r.Counter18B0,Counter18CC=r.Counter18CC};
}
// NEW lossless canonical record; route/FIFO/frame/lifetime are deliberately session-local.
internal sealed record StoredMobileMetric
{
    [JsonIgnore]internal MobileMapDefinition? PreparedSingleMap {get;set;}
    [JsonRequired] public required uint CharacterId { get; init; }
    [JsonRequired] public required long CharacterGeneration { get; init; }
    [JsonRequired] public required int Version { get; init; }
    [JsonRequired] public required string Policy { get; init; }
    [JsonRequired] public required string PolicySha256 { get; init; }
    // Explicit NEW fresh-only progression capability; old records omit it.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GrowthPolicy { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public StoredMobilePracticeSkill? PracticeSkill { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public StoredMobileBasicAttack? BasicAttack { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<MobileRetaliationReceipt>? Retaliations { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public StoredMobilePlayerDeath? PlayerDeath { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public StoredMobileRootEnemyCombat? RootEnemyCombat { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public StoredMobileRootMedicine? RootMedicine { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public StoredMobileSelfSupport? SelfSupport { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public StoredMobileWuxiang? Wuxiang { get; init; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public ChanyuanStored? Chanyuan { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public StoredMobileMedicine? Medicine { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public StoredMobileHpMedicine? HpMedicine { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public StoredMobileMedicineShortcut? MedicineShortcut { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public StoredMobileMedicineShortcut? HpMedicineShortcut { get; init; }
    [JsonRequired] public required int GlobalR { get; init; }
    [JsonRequired] public required string WorldPolicy { get; init; }
    [JsonRequired] public required string Scene { get; init; }
    [JsonRequired] public required string NavigationSchema { get; init; }
    [JsonRequired] public required string ResumePolicy { get; init; }
    [JsonRequired] public required string Migration { get; init; }
    [JsonRequired] public required long Revision { get; init; }
    [JsonRequired] public required string XBits { get; init; }
    [JsonRequired] public required string ZBits { get; init; }
    [JsonRequired] public required string FacingXBits { get; init; }
    [JsonRequired] public required string FacingZBits { get; init; }
    [JsonRequired] public required StoredMobileMetricResources Resources { get; init; }
}
internal static class MobileMetricStorePolicy
{
    internal const string Resume="new-interrupted-route-resume-idle-v1";
    internal const string NavSchema="unity-native-navmesh-v16/schema1";
    internal static string Bits(double value)=>BitConverter.DoubleToUInt64Bits(value).ToString("x16",CultureInfo.InvariantCulture);
    internal static double Number(string value)
    {
        if(value is not {Length:16}||!value.All(c=>char.IsAsciiHexDigit(c))||value!=value.ToLowerInvariant())throw new InvalidDataException("metric_bits_encoding");
        double result=BitConverter.UInt64BitsToDouble(ulong.Parse(value,NumberStyles.HexNumber,CultureInfo.InvariantCulture));
        if(!double.IsFinite(result))throw new InvalidDataException("metric_bits_nonfinite");return result;
    }
    internal static MetricPoint Point(StoredMobileMetric r)=>new(Number(r.XBits),Number(r.ZBits));
    internal static MetricFacing Facing(StoredMobileMetric r)=>new(Number(r.FacingXBits),Number(r.FacingZBits));
    internal static MobileMapDefinition MapOf(StoredMobileMetric r) => r.PreparedSingleMap is{} prepared&&r.WorldPolicy==prepared.WorldPolicy?prepared:new[]{MobileMapDefinition.Default,MobileMapDefinition.Resolve(8),MobileMapDefinition.Resolve(25,true),MobileMapDefinition.Resolve(8,true)}.FirstOrDefault(m=>m.WorldPolicy==r.WorldPolicy)??throw new InvalidDataException("metric_world_policy");
    internal static bool PortalBinding(OnlineState s,uint id) => s.MobileMetricRecords is not null && s.MobileMetricRecords.TryGetValue(id,out var r) && r is not null &&
        r.WorldPolicy is "new-mobile-owned-navmesh10025-portal25-8-radius2-v1" or "new-mobile-owned-navmesh10008-portal25-8-radius2-v1" &&
        r.Migration=="fresh-portal25-8-v1" && s.AdventurePlayers.TryGetValue(id,out var p) && p.MovementProfileId==r.WorldPolicy && p.MovementProfileRevision==1 &&
        p.Position.Map==MapOf(r).SourceGsMapId && p.FactionTravel is null && s.CombatTestWorld?.Players.ContainsKey(id)!=true;
    internal static bool Map8Binding(OnlineState s,uint id) => PortalBinding(s,id)&&s.AdventurePlayers[id].Position.Map==105 || s.MobileMetricRecords is not null && s.MobileMetricRecords.TryGetValue(id,out var r) && r is not null &&
        r.WorldPolicy==MobileMapDefinition.Resolve(8).WorldPolicy && r.Migration=="fresh-map8-binary64-v1" &&
        s.AdventurePlayers.TryGetValue(id,out var p) && p.MovementProfileId==r.WorldPolicy && p.MovementProfileRevision==1 &&
        p.Position.Map==105 && p.FactionTravel is null && s.CombatTestWorld?.Players.ContainsKey(id)!=true;
    internal static AdventurePosition Mirror(MetricPoint point,MobileMapDefinition? map=null)
    {
        map ??= MobileMapDefinition.Default;
        if(!MetricProjection.TryBusinessMirror(point,map,out var m))throw new InvalidDataException("metric_mirror_invalid");
        var p=new AdventurePosition(map.SourceGsMapId,m.XQ16,m.YQ16);
        if(p.XQ16<65536||p.YQ16<65536||p.XQ16>100000L*65536||p.YQ16>100000L*65536)throw new InvalidDataException("metric_business_position_domain");return p;
    }
    internal static bool Eligible(OnlineState s,uint id)=>
        s.SingleMapPlayerIdentity is not null?SingleMapPlayerStorePolicy.Binding(s,id):
        s.AdventurePlayers.TryGetValue(id,out var taskPlayer)&&taskPlayer.MobileTaskFlow is not null ? MobileTaskFlowPolicy.Eligible(s,id) :
        s.MobileTumoWorld is not null ? MobileTumoDemoPolicy.Eligible(s,id) :
        s.MobileFemaleProfile is not null ? MobileFemaleProfilePolicy.Eligible(s,id) :
        s.MobileMetricRecords.TryGetValue(id,out var metric)&&metric?.GrowthPolicy is not null
            ? MobileMetricGrowthPolicy.Eligible(s,id)
            : MobileRuntimePolicy.BaseEligible(s,id,preserveActualHp:true);
    internal static void Validate(OnlineState s)
    {
        if(s.MobileMetricRecords is null)throw new InvalidDataException("metric_records_missing");
        MobilePracticeSkillPolicy.Validate(s);
        MobileBasicAttackPolicy.Validate(s);
        MobileRetaliationPolicy.Validate(s);
        MobilePlayerDeathPolicy.Validate(s);
        MobileRootEnemyCombatPolicy.Validate(s);
        MobileRootMedicinePolicy.Validate(s);
        MobileSelfSupportPolicy.Validate(s);
        MobileWuxiangStorePolicy.Validate(s);
        MobileChanyuanStorePolicy.Validate(s);
        MobileMedicinePolicy.Validate(s);
        MobileMedicineShortcutPolicy.Validate(s);
        MobileHpMedicineShortcutPolicy.Validate(s);
        foreach(var (id,r) in s.MobileMetricRecords)
        {
            if(r is null||!Eligible(s,id)||s.MobileRuntimeRecords.ContainsKey(id))throw new InvalidDataException("metric_profile_incompatible");
            var p=s.AdventurePlayers[id];var v=r.Resources;var map=MapOf(r);
            if(r.CharacterId!=id||r.CharacterGeneration!=p.CharacterGeneration||r.Version!=1||!ValidPolicy(r)||r.GlobalR!=18||r.WorldPolicy!=map.WorldPolicy||
                r.Scene!=map.SceneIdentity||r.NavigationSchema!=NavSchema||r.ResumePolicy!=Resume||(s.SingleMapPlayerIdentity is not null?!SingleMapPlayerStorePolicy.Binding(s,id):map.AllowsPortalTravel ? !PortalBinding(s,id) : map.MobileMapId==8 ? !Map8Binding(s,id) : r.Migration is not("fresh-fixed1e6-v1" or "idle-fixed1e6-to-binary64-v1"))||
                r.Revision is <1 or >AdventureInitialPolicy.MaximumRevision||!Point(r).IsValid||!Facing(r).IsValid||Mirror(Point(r),map)!=p.Position||v is null||
                v.Hp!=p.Hp||v.MaxHp!=p.MaxHp||!(r.RootEnemyCombat is not null?MobileRootEnemyCombatPolicy.ValidHealth(r,v.Hp,v.MaxHp):MobilePlayerDeathPolicy.ValidHealth(r,v.Hp,v.MaxHp))||v.Hp>v.MaxHp||v.MaxHp is <1 or >1000000||v.Mp<0||v.Mp>v.MaxMp||v.MaxMp is <1 or >1000000||v.Third<0||v.Third>v.MaxThird||v.MaxThird is <1 or >1000000||v.Idle18C4 is <0 or >181)
                throw new InvalidDataException("metric_record_incompatible");
        }
    }
    private static bool ValidPolicy(StoredMobileMetric r) =>
        r.PreparedSingleMap is{} prepared?r.Migration is (SingleMapPlayerStorePolicy.Migration or SingleMapPlayerStorePolicy.PersistentMigration)&&r.Policy==NewMobileRepeatedMetricProfile.PolicyId&&r.PolicySha256==NewMobileMetricProfile.HashFor(prepared,true):
        r.Policy==NewMobileMetricProfile.PolicyId && r.PolicySha256==NewMobileMetricProfile.HashFor(MapOf(r),false) && MapOf(r).MobileMapId==25 ||
        r.Policy==NewMobileRepeatedMetricProfile.PolicyId && r.PolicySha256==NewMobileMetricProfile.HashFor(MapOf(r),true) && r.Migration is ("fresh-fixed1e6-v1" or "fresh-map8-binary64-v1" or "fresh-portal25-8-v1");
    internal static StoredMobileMetric Create(OnlineState s,uint id,bool repeated=false,MobileMapDefinition? map=null)
    {
        map ??= MobileMapDefinition.Default;
        if(s.MobileFemaleProfile is not null && (!repeated||map.MobileMapId!=25||map.AllowsPortalTravel))throw new InvalidDataException("mobile_female_metric_scope");
        if(repeated && s.MobileRuntimeRecords.ContainsKey(id))throw new InvalidDataException("repeated_fresh_save_required");
        if(!Eligible(s,id))throw new InvalidDataException("metric_enrollment_ineligible");
        var p=s.AdventurePlayers[id];MetricPoint point;NewMobileResourceState resources;string migration;
        var passive=MobileDachengPassivePolicy.Snapshot(s,id);
        int freshMaxHp=passive?.MaxHp??100,freshMaxMp=passive?.MaxMp??100;
        if(passive is not null&&(!repeated||!map.AllowsPortalTravel||s.MobileRuntimeRecords.ContainsKey(id)||s.MobileMetricRecords.ContainsKey(id)))
            throw new InvalidDataException("dacheng_fresh_metric_scope");
        if(s.SingleMapPlayerIdentity is not null)
        {
            if(!repeated||!ReferenceEquals(map,s.SingleMapPlayerMap)||p.Position!=Mirror(new(map.SpawnX,map.SpawnZ),map)||p.Hp!=100||p.MaxHp!=100)throw new InvalidDataException("single_map_player_fresh_metric");
            point=new(map.SpawnX,map.SpawnZ);resources=new(100,100,100,100,100,100);migration=SingleMapPlayerStorePolicy.MigrationFor(s.SingleMapPlayerIdentity);
        }
        else if(map.MobileMapId==8)
        {
            if(!repeated||s.MobileRuntimeRecords.ContainsKey(id)||p.Position!=Mirror(new(map.SpawnX,map.SpawnZ),map)||p.Hp!=100||p.MaxHp!=freshMaxHp)throw new InvalidDataException("metric_map8_fresh_required");
            point=new(map.SpawnX,map.SpawnZ);resources=new(100,freshMaxHp,100,freshMaxMp,100,100);migration="fresh-map8-binary64-v1";
        }
        else if(s.MobileRuntimeRecords.TryGetValue(id,out var idle))
        {
            point=MetricProjection.ImportInitialFixedMillion(idle.MetricXMillionths,idle.MetricZMillionths);
            resources=new(idle.Hp,idle.MaxHp,idle.Mp,idle.MaxMp,idle.ThirdResource,idle.MaxThirdResource);migration="idle-fixed1e6-to-binary64-v1";
        }
        else
        {
            if(p.Position!=AdventureInitialPolicy.Spawn||p.Hp!=100||p.MaxHp!=freshMaxHp)throw new InvalidDataException("metric_fresh_enrollment_required");
            var old=MobileRuntimePolicy.Metric(p.Position);point=MetricProjection.ImportInitialFixedMillion(old.X,old.Z);
            resources=new(checked((int)p.Hp),checked((int)p.MaxHp),100,freshMaxMp,100,100);migration="fresh-fixed1e6-v1";
        }
        if(map.AllowsPortalTravel)migration="fresh-portal25-8-v1";
        return new(){PreparedSingleMap=s.SingleMapPlayerMap,CharacterId=id,CharacterGeneration=p.CharacterGeneration,Version=1,Policy=repeated?NewMobileRepeatedMetricProfile.PolicyId:NewMobileMetricProfile.PolicyId,PolicySha256=NewMobileMetricProfile.HashFor(map,repeated),GlobalR=18,WorldPolicy=map.WorldPolicy,
            Scene=map.SceneIdentity,NavigationSchema=NavSchema,ResumePolicy=Resume,Migration=migration,Revision=1,
            XBits=Bits(point.X),ZBits=Bits(point.Z),FacingXBits=Bits(0),FacingZBits=Bits(1),Resources=StoredMobileMetricResources.From(resources)};
    }
}
internal sealed partial class BusinessStore
{
    private OnlineState CloneMetricState(){var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(State,Json),Json)!;BindSingleMapPlayerContext(next);return next;}
    private void CommitMetricRecord(uint id,StoredMobileMetric record)
    {
        var next=CloneMetricState();next.MobileRuntimeRecords.Remove(id);next.MobileMetricRecords[id]=record;
        var p=next.AdventurePlayers[id];var a=next.Gameplay.Actors[id];var mirror=MobileMetricStorePolicy.Mirror(MobileMetricStorePolicy.Point(record),MobileMetricStorePolicy.MapOf(record));
        p.Position=mirror;p.Hp=record.Resources.Hp;p.MaxHp=record.Resources.MaxHp;p.Revision=checked(p.Revision+1);
        // NEW mirror bookkeeping: an idle/facing/resource-only save changes no
        // LearningActor field. Preserve its business revision so live dialogues
        // survive idle ticks. Compare canonical positions as well: sub-cell motion
        // may quantize to the same script coordinates but must stale old choices.
        bool actorPositionChanged=a.Map!=mirror.Map||a.X!=mirror.ScriptX||a.Y!=mirror.ScriptY||
            State.MobileMetricRecords.TryGetValue(id,out var priorMetric)&&
            MobileMetricStorePolicy.Point(priorMetric)!=MobileMetricStorePolicy.Point(record);
        a.Map=mirror.Map;a.X=mirror.ScriptX;a.Y=mirror.ScriptY;
        if(actorPositionChanged)a.Revision=checked(a.Revision+1);
        State.MobileMetricRecords.EnsureCapacity(State.MobileMetricRecords.Count+1);
        Write(next); // One combined durable replacement precedes publication, including migration.
        var live=State.AdventurePlayers[id];var actor=State.Gameplay.Actors[id];
        live.Position=p.Position;live.Hp=p.Hp;live.MaxHp=p.MaxHp;live.Revision=p.Revision;
        actor.Map=a.Map;actor.X=a.X;actor.Y=a.Y;actor.Revision=a.Revision;
        State.MobileRuntimeRecords.Remove(id);State.MobileMetricRecords[id]=record;
    }
    internal StoredMobileMetric EnrollMobileMetric(uint id,bool repeated=false)
    {
        Validate(State);
        if(State.MobileMetricRecords.TryGetValue(id,out var existing))
        {
            if(existing.Policy!=(repeated?NewMobileRepeatedMetricProfile.PolicyId:NewMobileMetricProfile.PolicyId)) throw new InvalidDataException("metric_enrollment_profile_mismatch");
            return existing;
        }
        var record=MobileMetricStorePolicy.Create(State,id,repeated);CommitMetricRecord(id,record);return record;
    }
    internal StoredMobileMetric SaveMobileMetric(uint id,NewMobileMetricSnapshot snapshot)
    {
        var before=State.MobileMetricRecords[id];
        if(snapshot.PolicyId!=before.Policy||snapshot.WorldPolicy!=before.WorldPolicy||snapshot.State.Lifetime.Character!=id||
            snapshot.State.Lifetime.Generation!=checked((ulong)before.CharacterGeneration))throw new InvalidOperationException("metric_snapshot_owner_policy");
        var record=before with {Revision=checked(before.Revision+1),XBits=MobileMetricStorePolicy.Bits(snapshot.State.Position.X),ZBits=MobileMetricStorePolicy.Bits(snapshot.State.Position.Z),
            FacingXBits=MobileMetricStorePolicy.Bits(snapshot.State.Facing.X),FacingZBits=MobileMetricStorePolicy.Bits(snapshot.State.Facing.Z),Resources=StoredMobileMetricResources.From(snapshot.Resources)};
        CommitMetricRecord(id,record);return record;
    }
}

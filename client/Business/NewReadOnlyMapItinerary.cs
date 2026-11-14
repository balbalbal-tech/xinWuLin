using Jianxia2.Client.UI;
namespace Jianxia2.Client.Business;

// NEW display-only observer. This type has no transport, movement or NPC request API.
public sealed record ReadOnlyItineraryOwner(object Transport,int LocalGeneration,int ReceiveGeneration,
    string Character,long ConnectionGeneration,long LifeSequence,string Deployment);
public sealed record ReadOnlyItineraryPosition(ReadOnlyItineraryOwner Owner,uint Map,long Epoch,long Revision);
public sealed record ReadOnlyItineraryNpcProof(WorldMapCatalogNpc Source,long Generation,bool Alive);
public sealed class NewReadOnlyMapItinerary(TimeProvider? time=null)
{
    public enum Phase { None, WaitingForExplicitLeg, AwaitingPosition, AwaitingRoster, TargetReady, Stopped }
    readonly TimeProvider clock=time??TimeProvider.System;
    ReadOnlyItineraryPosition? current;
    WorldMapCatalog? catalog;
    IReadOnlyCollection<uint>? allowed;
    WorldMapCatalogNpc? targetNpc;
    uint destination,expectedMap;
    long issuedRevision,started;
    public Phase Stage {get;private set;}
    public string Reason {get;private set;}="";
    public uint Destination=>destination;
    public long Generation {get;private set;}
    public bool Active=>Stage is Phase.WaitingForExplicitLeg or Phase.AwaitingPosition or Phase.AwaitingRoster;
    public static bool SameOwner(ReadOnlyItineraryOwner a,ReadOnlyItineraryOwner b)=>
        ReferenceEquals(a.Transport,b.Transport)&&a.LocalGeneration==b.LocalGeneration&&a.ReceiveGeneration==b.ReceiveGeneration&&
        a.Character==b.Character&&a.ConnectionGeneration==b.ConnectionGeneration&&a.LifeSequence==b.LifeSequence&&a.Deployment==b.Deployment;
    bool Tracking=>Active||Stage==Phase.TargetReady;
    public void Unavailable(string reason){Clear();Stage=Phase.Stopped;Reason=reason;}
    public void Clear(){Generation++;Stage=Phase.None;Reason="";current=null;catalog=null;targetNpc=null;destination=expectedMap=0;}
    public void Stop(string reason){if(Stage==Phase.None)return;Stage=Phase.Stopped;Reason=reason;}
    public bool Start(ReadOnlyItineraryPosition at,WorldMapCatalog source,uint target,WorldMapCatalogNpc? npc=null,IReadOnlyCollection<uint>? allowedMaps=null)
    {
        Clear();allowed=allowedMaps?.ToArray();if(allowed is not null&&(!allowed.Contains(at.Map)||!allowed.Contains(target)))return false;
        if(at.Epoch<1||at.Revision<1||source.Find(at.Map) is null||source.Find(target) is null||
            string.IsNullOrWhiteSpace(at.Owner.Character)||at.Owner.LifeSequence<1||
            npc is not null&&(!npc.SourceNpc||npc.Monster||npc.MapId!=target||!source.Npcs.Any(x=>ReferenceEquals(x,npc))))return false;
        if(at.Map!=target&&source.PreviewPortalRoute(at.Map,target,allowed) is not{Count:>0})return false;
        current=at;catalog=source;destination=target;targetNpc=npc;started=clock.GetTimestamp();
        Stage=at.Map==target?Phase.AwaitingRoster:Phase.WaitingForExplicitLeg;return true;
    }
    // A real existing send attempt is not a success acknowledgement. No request is created here.
    public void ObserveDispatch(ReadOnlyItineraryPosition at,string portalKey)
    {
        if(!Active)return;
        if(Stage!=Phase.WaitingForExplicitLeg||!Scope(at)||catalog is null){Stop("当前行程范围已变化；没有自动续行。");return;}
        var portal=catalog.Portals.SingleOrDefault(x=>x.Key==portalKey&&x.SourceMapId==at.Map&&x.Available&&x.AvailabilityKnown);
        var route=catalog.PreviewPortalRoute(at.Map,destination,allowed);
        if(portal is null||route is not{Count:>0}||!route.Any(x=>x.SourceMapId==at.Map&&x.Key==portal.Key))
        {Stop("本次入口与路线参考不一致；已停止跟踪。");return;}
        expectedMap=portal.TargetMapId;issuedRevision=at.Revision;current=at;Stage=Phase.AwaitingPosition;
    }
    public void ObserveWriteUnknown(){if(Stage==Phase.AwaitingPosition)Stop("传送发送结果未确认；不会自动重试。");}
    bool Scope(ReadOnlyItineraryPosition at)=>current is{} prior&&SameOwner(prior.Owner,at.Owner)&&prior.Map==at.Map&&prior.Epoch==at.Epoch&&at.Revision>=prior.Revision;
    public void ObservePosition(ReadOnlyItineraryPosition at)
    {
        if(!Tracking)return;
        if(current is not{} prior||!SameOwner(prior.Owner,at.Owner)){Stop("角色、连接或生命范围已变化；已停止跟踪。");return;}
        if(at.Map==prior.Map&&at.Epoch==prior.Epoch)
        {if(at.Revision<prior.Revision)Stop("位置版本未确认；已停止跟踪。");else current=at;return;}
        if(Stage!=Phase.AwaitingPosition||at.Map!=expectedMap||at.Epoch!=prior.Epoch+1||at.Revision<=issuedRevision)
        {Stop("观察到非预期换图；请重新选择路线。");return;}
        current=at;catalog=null;Stage=Phase.AwaitingRoster;
    }
    public void ObserveRoster(ReadOnlyItineraryPosition at,WorldMapCatalog fresh,IReadOnlyList<ReadOnlyItineraryNpcProof> live,IReadOnlyCollection<uint>? allowedMaps=null)
    {
        if(!Tracking)return;
        allowed=allowedMaps?.ToArray();
        if(allowed is not null&&(!allowed.Contains(at.Map)||!allowed.Contains(destination))){Stop("当前地图范围已变化；已停止跟踪。");return;}
        if(!Scope(at)||fresh.Find(at.Map) is null||fresh.Find(destination) is null){Stop("新地图目录或所属范围未确认。");return;}
        if(Stage is not(Phase.AwaitingRoster or Phase.TargetReady))return;
        current=at;catalog=fresh;
        if(at.Map==destination)
        {
            if(targetNpc is{} target&&live.Count(x=>x.Alive&&x.Generation>0&&x.Source==target)!=1)
            {Stop("目标NPC的当前来源或生命代际未确认；没有自动靠近。");return;}
            Stage=Phase.TargetReady;Reason="已确认目标地图"+(targetNpc is null?"。":"与目标NPC新名单身份。")+"请自行选择后续操作；没有自动靠近或交互。";return;
        }
        if(fresh.PreviewPortalRoute(at.Map,destination,allowed) is not{Count:>0}){Stop("新地图没有已确认首段入口；已停止跟踪。");return;}
        Stage=Phase.WaitingForExplicitLeg;
    }
    public void Tick(ReadOnlyItineraryOwner? owner)
    {
        if(!Tracking)return;
        if(owner is null||current is null||!SameOwner(current.Owner,owner)){Stop("当前角色或连接未确认；已停止跟踪。");return;}
        double age=clock.GetElapsedTime(started,clock.GetTimestamp()).TotalSeconds;
        if(!double.IsFinite(age)||age<0||age>=120)Stop("路线跟踪已超时；不会自动重试或继续操作。");
    }
    public (long Generation,uint Map)? BrowseTarget(ReadOnlyItineraryOwner? owner)
    {
        Tick(owner);
        return Tracking?(Generation,destination):null;
    }
    public string Describe()=>Stage switch
    {
        Phase.None=>"NEW：尚未跟踪路线。",
        Phase.WaitingForExplicitLeg=>$"NEW：目标地图 {destination}；等待你显式选择本图入口，不会自动行走或传送。",
        Phase.AwaitingPosition=>"NEW：已观察到传送发送调用，等待服务器换图证据；不代表发送成功或已到达。",
        Phase.AwaitingRoster=>"NEW：等待当前地图完整新名单与所属范围确认。",
        _=>"NEW："+Reason
    };
}

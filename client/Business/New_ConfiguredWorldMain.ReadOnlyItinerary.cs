using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
    readonly NewReadOnlyMapItinerary readOnlyItinerary=new();
    // Read only existing proven ownership. Never starts or extends task-navigation authority.
    ReadOnlyItineraryOwner? ReadOnlyItineraryOwnerNow()
    {
        if(gracefulExitStarted||exiting||!connection.Connected||ordinaryLife.State is not{Hp:>0} life||
            lobbyAdmittedCharacter is not{} character||character.CharacterId!=ordinaryLifeCharacter||
            life.Scope.CharacterId!=character.CharacterId||life.Scope.ConnectionGeneration!=guideServerGeneration)return null;
        var lease=connection.CaptureReceiveLease();
        return lease.CanDrain?new(connection,generation,lease.Generation,character.CharacterId,guideServerGeneration,life.LifeSequence,
            catalogHash+":"+(populationInfo?.IdentitySha256??"")):null;
    }
    ReadOnlyItineraryPosition? ReadOnlyItineraryAt(NewConfiguredWorldPosition? p)=>p is not null&&ReadOnlyItineraryOwnerNow() is{} owner
        ?new(owner,p.ClientMapId,p.MapEpoch,p.Revision):null;
    void ConfigureReadOnlyItinerary()=>worldMap.ConfigureReadOnlyItinerary(()=>readOnlyItinerary.Describe()+(TravelResultNotice.Length==0?"":"\n"+TravelResultNotice),StartReadOnlyItinerary,()=>readOnlyItinerary.Clear(),ReadOnlyItineraryBrowseTarget);
    (long Generation,uint Map)? ReadOnlyItineraryBrowseTarget()
    {
        var target=readOnlyItinerary.BrowseTarget(ReadOnlyItineraryOwnerNow());
        return ready&&!taskNavigation.Active?target:null;
    }
    void StartReadOnlyItinerary(WorldMapCatalog source,uint target,WorldMapCatalogNpc? npc)
    {
        if(taskNavigation.Active||!ready||!NpcApproachAdmitted||travelSent||commandRevision is not null||queuedMove is not null||
            !ReferenceEquals(source,worldMapRuntimeCatalog)||ReadOnlyItineraryAt(position) is not{} at)
        {readOnlyItinerary.Unavailable("当前角色、完整名单或操作范围未确认；未启动跟踪。");return;}
        if(!readOnlyItinerary.Start(at,source,target,npc,source.Maps.Where(m=>FieldMapAllowed(m.Id)).Select(m=>m.Id).ToArray())){readOnlyItinerary.Unavailable("目标来源未确认；未启动跟踪。");return;}
        ObserveReadOnlyItineraryRoster();
    }
    void ObserveReadOnlyItineraryDispatch(NewConfiguredWorldTravelRequest request)
    {
        try {
        if(!readOnlyItinerary.Active)return;
        if(taskNavigation.Active||position is not{} p||request.MapEpoch!=p.MapEpoch||request.Revision!=p.Revision||ReadOnlyItineraryAt(p) is not{} at)
        {readOnlyItinerary.Stop("现有发送的所属范围未确认；已停止跟踪。");return;}
        var actual=portals.Where(x=>x.Available&&x.Portal.Key==request.PortalKey&&FieldPortalMemberAllowed(x.Portal)).Take(2).ToArray();
        if(actual.Length!=1){readOnlyItinerary.Stop("实际入口当前不可核验；已停止跟踪。");return;}
        readOnlyItinerary.ObserveDispatch(at,request.PortalKey);
        } catch(Exception) { readOnlyItinerary.Stop("只读行程观察失败；不改变既有发送。"); }
    }
    void ObserveReadOnlyItineraryPosition(NewConfiguredWorldPosition next)
    {
        if(ReadOnlyItineraryAt(next) is{} at)readOnlyItinerary.ObservePosition(at);
        else readOnlyItinerary.Stop("新位置的角色或连接未确认；已停止跟踪。");
    }
    void ObserveReadOnlyItineraryRoster()
    {
        if(readOnlyItinerary.Stage!=NewReadOnlyMapItinerary.Phase.AwaitingRoster||!ready||nextPage!=pages||pages<1||!NpcApproachAdmitted||
            worldMapRuntimeCatalog is not{} source||ReadOnlyItineraryAt(position) is not{} at||mountedEpoch!=at.Epoch)return;
        var proof=roster.Where(s=>s.Entity.IsNpc).Select(s=>
        {
            var e=s.Entity;
            var exact=source.Npcs.SingleOrDefault(n=>n.SourceNpc&&!n.Monster&&n.MapId==e.ClientMapId&&n.SpawnId==e.SourceId&&
                n.EntityId==e.EntityId&&n.PrototypeId==e.PrototypeId&&n.SourceRecordSha256==e.SourceRecordSha256&&
                n.Name==e.Name&&n.X==e.X&&n.Z==e.Z);
            return exact is null?null:new ReadOnlyItineraryNpcProof(exact,s.Generation,s.Alive);
        }).OfType<ReadOnlyItineraryNpcProof>().ToArray();
        readOnlyItinerary.ObserveRoster(at,source,proof,source.Maps.Where(m=>FieldMapAllowed(m.Id)).Select(m=>m.Id).ToArray());
    }
    void TickReadOnlyItinerary()
    {
        if(taskNavigation.Active)readOnlyItinerary.Stop("另一项任务导航已启动；此只读跟踪不参与自动续行。");
        readOnlyItinerary.Tick(ReadOnlyItineraryOwnerNow());ObserveReadOnlyItineraryRoster();worldMap?.RefreshReadOnlyItinerary();
    }
}

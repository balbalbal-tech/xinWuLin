using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private AdventureWorldState? SceneNpcWorld()
    {
        if(!LegacyGameplayEnabled||_combatTestMode||MobileBootstrapEnabled||!AdventureGameplayReady||
            !_authenticated||_leaving||!_inAdventure||_ui.Page!="adventure"||
            _cachedBusinessState is not{Adventure.Hp:>0} actor||actor.CharacterId!=_selected||
            _adventureMovement is not{Saved:true,Moving:false} m||
            _adventureWorld is not{Saved:true,Self.Hp:>0,Movement:{} wm} w||
            !((m.GsMap==100&&m.ClientMap==10025)||(m.GsMap==204&&m.ClientMap==10007))||
            m.CharacterId!=actor.CharacterId||m.CharacterGeneration!=actor.Generation||
            w.CharacterId!=actor.CharacterId||w.CharacterGeneration!=actor.Generation||
            wm.Session!=m.Session||!AdventureMapProfiles.Same(wm,m)||wm.PositionRevision!=m.PositionRevision||wm.Position!=m.Position||
            w.Self.Revision!=m.PositionRevision||actor.Adventure.Revision>m.PositionRevision||
            !_adventure.ReadyFor(m,_authenticationGeneration,_travelState?.MapEpoch)||
            _pendingAdventureMovement is not null||NpcApproachForeignBusy||_pendingTravel is not null)return null;
        return w;
    }
    private void ObserveOrdinarySceneNpcList()
    {
        var world=SceneNpcWorld();
        if(world is null){_ui.ResetOrdinarySceneNpcList();return;}
        var transport=_connection;long connection=_connectionGeneration,auth=_authenticationGeneration,epoch=_adventureEpoch;
        uint owner=world.CharacterId;int generation=world.CharacterGeneration;string session=world.Movement!.Session;
        int map=world.GsMap,clientMap=world.ClientMap;
        bool Scope()=>ReferenceEquals(transport,_connection)&&connection==_connectionGeneration&&auth==_authenticationGeneration&&
            epoch==_adventureEpoch&&SceneNpcWorld() is{} current&&current.CharacterId==owner&&current.CharacterGeneration==generation&&
            current.GsMap==map&&current.ClientMap==clientMap&&current.Movement!.Session==session;
        string identity=$"{connection}:{auth}:{epoch}:{owner}:{generation}:{session}:{map}:{clientMap}";
        _ui.ObserveOrdinarySceneNpcList(identity,()=>Scope()?SceneNpcWorld():null,(shown,key)=>
        {
            if(!Scope()||_ui.ModalOpen||SceneNpcWorld() is not{} current||
                shown.CharacterId!=current.CharacterId||shown.CharacterGeneration!=current.CharacterGeneration||
                shown.Movement is not{} old||old.Session!=current.Movement!.Session||
                old.PositionRevision!=current.Movement.PositionRevision||old.Position!=current.Movement.Position||
                shown.GsMap!=current.GsMap||shown.ClientMap!=current.ClientMap)return false;
            var selected=shown.Npcs.SingleOrDefault(n=>n.Key==key&&n.InteractionImplemented);
            var actual=current.Npcs.SingleOrDefault(n=>n.Key==key&&n.InteractionImplemented);
            if(selected is null||actual is null||selected!=actual)return false;
            ApproachStarterNpc(key); // Existing explicit approach/contact path; no direct transfer or commitment.
            return true; // Passed the current snapshot gate, not proof of a sent Move or successful dialogue.
        });
    }
}

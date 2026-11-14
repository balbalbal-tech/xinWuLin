using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    // NEW293 consumes only the existing, exact Xuanming world instance. It reads
    // records; accept/finish remain separate explicit server-validated commands.
    private string _quest293NpcReadId="";
    private Func<bool>? _quest293NpcReadCurrent;
    private void RetireQuest293NpcRead(){_quest293NpcReadCurrent=null;}
    private bool Quest293NpcReadCurrent(Quest293Wire wire)=>wire.Id!=_quest293NpcReadId||_quest293NpcReadCurrent?.Invoke()==true;
    private bool TryOpenQuest293Npc(string key)
    {
        if(key!=FactionTravelAssets.XuanmingKey)
        {RetireQuest293NpcRead();return false;}
        // Presence-only/disabled projection follows the original path unchanged.
        if(_adventureWorld?.Npcs.SingleOrDefault(n=>n.Key==key) is not {InteractionImplemented:true} npc)return false;
        if(!Quest283Owner||!npc.CanContact||!FactionTravelAssets.NpcValid(npc,204)||FactionTravelAssets.SourceSpawnId(npc)!=15285||
            Quest283ForeignBusy||NpcApproachMutationBusy||_pendingStarterStory is not null||_pendingAdventureMovement is not null||
            _quest293Wire is not null||_pending.Count>=32||_adventureMovement is not {Saved:true,Moving:false,GsMap:204,ClientMap:10007} movement||
            _adventureWorld is not {Saved:true,Self.Hp:>0} world||world.CharacterId!=_selected||world.CharacterGeneration!=movement.CharacterGeneration||world.GsMap!=204||world.ClientMap!=10007||
            world.Movement is not {Saved:true,Moving:false} observed||!SameNpcFacingMovement(observed,movement)||
            _adventure.Map is not{} map||map.MapId!=10007)return true;
        long connection=_connectionGeneration,authentication=_authenticationGeneration,epoch=_adventureEpoch;
        string? mapEpoch=_travelState?.MapEpoch;
        var path=_pathClient;long input=path?.LastInputSequence??0;
        bool Current()=>Quest283Owner&&_pendingAdventureMovement is null&&
            (!PathOwnsInput||ReferenceEquals(path,_pathClient)&&path is not null&&NpcFacingPathIsConfirmedIdle(path,movement,input))&&_connection.Connected&&connection==_connectionGeneration&&authentication==_authenticationGeneration&&
            epoch==_adventureEpoch&&ReferenceEquals(map,_adventure.Map)&&_travelState?.MapEpoch==mapEpoch&&
            _adventureMovement is {Saved:true,Moving:false} current&&SameNpcFacingMovement(current,movement)&&
            _adventureWorld is {Saved:true,Self.Hp:>0} latest&&latest.CharacterId==world.CharacterId&&latest.CharacterGeneration==world.CharacterGeneration&&
            latest.GsMap==204&&latest.ClientMap==10007&&latest.Movement is {Saved:true,Moving:false} freshObserved&&SameNpcFacingMovement(freshObserved,current)&&
            latest.Npcs.SingleOrDefault(n=>n.Key==key) is{} exact&&exact.CanContact&&exact.InteractionImplemented&&
            FactionTravelAssets.NpcValid(exact,204)&&exact.Position==npc.Position;
        if(!Current())return true;
        CancelNpcApproach();CancelFactionTravelNavigation();CloseStarterStory();CloseActiveSkills();CloseCombatSkills();
        if(!Current())return true;
        ReadQuest293();
        if(_quest293Wire is {Opcode:OrdinaryQuest293Op.Read} sent)
        {_quest293NpcReadId=sent.Id;_quest293NpcReadCurrent=Current;FaceDispatchedNpc(key);}
        return true;
    }
}

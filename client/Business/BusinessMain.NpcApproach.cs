using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // NEW client intent, never a position/quest authority. Original MoveToAction
    // invokes NPC OnClick only after successful arrival; the rebuilt navigation
    // and semantic NPC bindings remain the existing NEW replacement policies.
    private NpcApproachIntent? _npcApproach;
    private long _npcApproachRetirement;
    private sealed record NpcApproachIntent(string Key, uint Character, int Generation,
        long Epoch, long Connection, long Authentication, string Session, int GsMap, int ClientMap, long Sequence, Vec3 Destination, NpcPathOwnership? Path = null, string LegacyRequestId = "", int JournalTaskId = 0, long JournalEpoch = 0, long JournalNavigation = 0);
    private sealed record NpcPathOwnership(PathMovementClientSession Owner,PathBinding Binding,long Input,
        long WorldSequence,long BaselineServiceSequence,string ConfirmationRequest="",string RouteId="",long ServiceSequence=0,ulong ConfirmationSent=0,long RouteGeneration=0);
    private bool NpcApproachForeignBusy => CombatTestMutationPending || _pendingQuest283 is not null || _pendingStarterStory is not null || _pendingStarterTraining is not null ||
        _pendingNoviceHunting is not null || _pendingOrdinaryGrowth is not null || _pendingOrdinaryStorage is not null ||
        _pendingOrdinaryCrafting is not null || _ordinaryCraftingState?.Pending is not null ||
        _pendingOrdinaryCombat is not null || _pendingActiveSkill is not null || _pendingCombatSkill is not null;
    private bool NpcApproachMutationBusy => CombatTestMutationPending || _pendingQuest283 is { Opcode: Quest283Op.Commit } || _pendingTravel is { Opcode: FactionTravelOp.Commit } ||
        _pendingStarterStory is { Opcode: not (StarterStoryOp.StateRequest or StarterStoryOp.Open) } ||
        _pendingStarterTraining is { Opcode: not StarterTrainingOp.StateRequest } ||
        _pendingNoviceHunting is { Opcode: not NoviceHuntingOp.StateRequest } ||
        _pendingOrdinaryGrowth is { Opcode: not OrdinaryGrowthOp.StateRequest } ||
        _pendingOrdinaryStorage is { Opcode: not OrdinaryStorageOp.Open } ||
        _pendingOrdinaryCrafting is { Opcode: not OrdinaryCraftingOp.StateRequest } || _ordinaryCraftingState?.Pending is not null ||
        _pendingOrdinaryCombat is { Opcode: not OrdinaryCombatOp.StateRequest } || _pendingActiveSkill is { Opcode: not ActiveSkillOp.StateRequest } || _pendingCombatSkill is { Opcode: not CombatSkillOp.StateRequest };
    private void CancelNpcApproach() => RetireNpcApproachWithNotice();
    private object? RetireNpcApproachWithNotice(string? notice = null)
    {
        bool hadIntent = _npcApproach is not null;
        _npcApproach = null; // Retire before any UI callback can install a successor.
        _npcApproachRetirement++;
        return (hadIntent || notice is not null) && _ui?.Page == "adventure"
            ? _ui.WriteOwnedAdventureNotice(notice ?? "已取消自动交谈") : null;
    }
    private void ApproachStarterNpc(string key,int journalTaskId=0)
    {
        long journalEpoch=_starterStoryEpoch,journalNavigation=_ui.CombatTestNavigationRevision;
        long journalConnection=_connectionGeneration,journalAuthentication=_authenticationGeneration;
        uint journalCharacter=_selected;int? journalGeneration=_cachedBusinessState?.Generation;
        var journalMovement=_adventureMovement;
        bool JournalCurrent()=>journalTaskId==0||journalEpoch==_starterStoryEpoch&&journalNavigation==_ui.CombatTestNavigationRevision&&
            journalConnection==_connectionGeneration&&journalAuthentication==_authenticationGeneration&&
            journalCharacter==_selected&&journalGeneration==_cachedBusinessState?.Generation&&ReferenceEquals(journalMovement,_adventureMovement);
        if (key != CombatTestContract.NpcKey) CancelCombatTestNpc();
        if (_npcApproach is { } previous && previous.Key != key) CancelNpcApproach();
        if (!JournalCurrent())return;
        if (!AdventureGameplayReady || !_inAdventure || !_authenticated || _leaving || _ui.Page != "adventure" || _ui.ModalOpen ||
            PathConnectionFaulted || PathOwnsInput && _pathClient?.Phase != PathClientPhase.Active || NpcApproachMutationBusy || _pendingStarterStory is not null || _pendingAdventureMovement is not null ||
            _adventureMovement is not { Saved: true } movement || _cachedBusinessState is not { } actor ||
            actor.CharacterId != _selected || actor.Generation != movement.CharacterGeneration) return;
        var npc = _adventureWorld?.Npcs.SingleOrDefault(n => n.Key == key && n.InteractionImplemented);
        if (npc is null) return;
        if (_npcApproach is{Path:{} pendingPath} same && same.Key==key && NpcPathOwnerCurrent(pendingPath) &&
            pendingPath.Owner.AcceptedInput?.InputSequence!=pendingPath.Input && pendingPath.Owner.LastRejectedInputSequence!=pendingPath.Input)return;
        if (npc.CanContact && !movement.Moving && (!PathOwnsInput || _pathClient is{} idlePath &&
            (idlePath.LastInputSequence==0 || idlePath.AuthorityInputSequence==idlePath.LastInputSequence && idlePath.Authority is{Saved:true,Moving:false})))
        {
            var nearWorld=_adventureWorld;var nearTransport=_connection;var nearPath=_pathClient;
            long nearInput=nearPath?.LastInputSequence??0;
            long nearEpoch=_adventureEpoch,nearConnection=_connectionGeneration,nearAuthentication=_authenticationGeneration;
            long nearNavigation=_ui.CombatTestNavigationRevision,nearStory=_starterStoryEpoch;
            uint nearCharacter=_selected;long retired=_npcApproachRetirement+1;
            var notice=RetireNpcApproachWithNotice();
            if(_npcApproachRetirement!=retired||_npcApproach is not null||!JournalCurrent()||
                !ReferenceEquals(nearWorld,_adventureWorld)||!ReferenceEquals(nearTransport,_connection)||
                !ReferenceEquals(actor,_cachedBusinessState)||!ReferenceEquals(movement,_adventureMovement)||
                !ReferenceEquals(nearPath,_pathClient)||nearInput!=(_pathClient?.LastInputSequence??0)||PathConnectionFaulted||
                nearCharacter!=_selected||nearEpoch!=_adventureEpoch||nearConnection!=_connectionGeneration||
                nearAuthentication!=_authenticationGeneration||nearNavigation!=_ui.CombatTestNavigationRevision||nearStory!=_starterStoryEpoch||
                !AdventureGameplayReady||!_inAdventure||!_authenticated||_leaving||_ui.Page!="adventure"||_ui.ModalOpen||
                NpcApproachMutationBusy||_pendingStarterStory is not null||_pendingAdventureMovement is not null||
                notice is not null&&!_ui.OwnsAdventureNotice(notice))return;
            if(journalTaskId==0)OpenStarterNpc(key);
            else OpenApproachedTaskContact(new(key,_selected,actor.Generation,_adventureEpoch,_connectionGeneration,
                _authenticationGeneration,movement.Session,movement.GsMap,movement.ClientMap,movement.LastSequence,npc.Position,
                JournalTaskId:journalTaskId,JournalEpoch:journalEpoch,JournalNavigation:journalNavigation));
            return;
        }
        if (!CanSendAdventureMovement(AdventureMovementOp.Move)) return;
        var pathOwner=PathOwnsInput?_pathClient:null;long beforeInput=pathOwner?.LastInputSequence??0;
        // Original AutoPath keeps the NPC prototype's interaction distance.
        // The server still owns route acceptance, saved arrival and contact.
        if (_adventure.Map is not { } map || map.MapId!=movement.ClientMap || !map.TryNpcApproachDestination(movement.Position,npc.Position,out var approachPoint))
        { RetireNpcApproachWithNotice("附近没有可通行的交谈位置，请换个方向靠近"); return; }
        // The dispatch may synchronously retire this owner or admit another move.
        // A legacy request ID is usable only if this exact one-step send survives.
        var approachTransport=_connection;
        long approachEpoch=_adventureEpoch,approachConnection=_connectionGeneration,
            approachAuthentication=_authenticationGeneration,beforeSequence=_adventureSequence;
        uint approachCharacter=_selected;
        if(!JournalCurrent())return;
        MoveAdventure(approachPoint);
        if(!JournalCurrent())return; // Do not attach old return provenance to a newer navigation.
        NpcPathOwnership? route=null;
        if(pathOwner is not null)
        {
            if(!ReferenceEquals(pathOwner,_pathClient)||pathOwner.Phase!=PathClientPhase.Active||pathOwner.Binding is not{} binding||pathOwner.LastInputSequence!=beforeInput+1)return;
            route=new(pathOwner,binding,pathOwner.LastInputSequence,_adventureWorld!.Sequence,movement.LastSequence);
        }
        else
        {
            if (beforeSequence >= long.MaxValue - 1 || _adventureSequence != beforeSequence + 1 ||
                !ReferenceEquals(approachTransport,_connection) || approachEpoch != _adventureEpoch ||
                approachConnection != _connectionGeneration || approachAuthentication != _authenticationGeneration ||
                approachCharacter != _selected || !ReferenceEquals(actor,_cachedBusinessState) ||
                !ReferenceEquals(movement,_adventureMovement) || !_authenticated || _leaving || !_inAdventure ||
                _ui.Page != "adventure" || _ui.ModalOpen || PathOwnsInput || _npcApproach is not null ||
                _pendingAdventureMovement is not { Opcode: AdventureMovementOp.Move } pending ||
                pending.Epoch != approachEpoch || pending.Character != approachCharacter || pending.Generation != actor.Generation ||
                pending.Connection != approachConnection || pending.Authentication != approachAuthentication ||
                !ReferenceEquals(pending.Transport,approachTransport) || pending.Session != movement.Session) return;
        }
        _npcApproach = new(key, _selected, actor.Generation, _adventureEpoch, _connectionGeneration,
            _authenticationGeneration, movement.Session, movement.GsMap, movement.ClientMap, route is null?_adventureSequence:movement.LastSequence, npc.Position,route,route is null?_pendingAdventureMovement!.Id:"",journalTaskId,journalTaskId>0?journalEpoch:0,journalTaskId>0?journalNavigation:0);
        _ui.SetAdventureNotice("正在走向" + npc.Name + "，到达后交谈 · 空格取消");
    }
    private void RetireNpcApproachRejectedMove(string requestId)
    {
        // A matched negative reply is terminal for this local auto-talk intent,
        // not proof of fresh movement authority and not a request to stop walking.
        if (_npcApproach is not {Path:null} intent || intent.LegacyRequestId != requestId ||
            intent.Character != _selected || intent.Generation != _cachedBusinessState?.Generation ||
            intent.Epoch != _adventureEpoch || intent.Connection != _connectionGeneration ||
            intent.Authentication != _authenticationGeneration ||
            _adventureMovement is not {} movement || intent.Session != movement.Session ||
            intent.GsMap != movement.GsMap || intent.ClientMap != movement.ClientMap) return;
        _npcApproach = null; // No callback; the caller retains its existing rejection notice.
    }
    private void ProcessNpcApproach()
    {
        if (_npcApproach is not { } intent) return;
        if (!AdventureGameplayReady || !_inAdventure || !_authenticated || _leaving || _ui.Page != "adventure" || _ui.ModalOpen ||
            intent.Character != _selected || intent.Generation != _cachedBusinessState?.Generation ||
            intent.Epoch != _adventureEpoch || intent.Connection != _connectionGeneration ||
            intent.Authentication != _authenticationGeneration || _adventureMovement is not { } movement ||
            intent.Session != movement.Session || intent.GsMap != movement.GsMap || intent.ClientMap != movement.ClientMap || intent.Path is null && movement.LastSequence > intent.Sequence || NpcApproachMutationBusy ||
            _cachedBusinessState?.Adventure?.Hp<=0 || _adventureWorld?.Self is{} self && self.CharacterId==_selected && self.Hp<=0)
        { CancelNpcApproach(); return; }
        long serviceSequence=intent.Sequence;
        if(intent.Path is{} path)
        {
            if(!NpcPathOwnerCurrent(path)||path.Owner.LastRejectedInputSequence==path.Input){CancelNpcApproach();return;}
            if(path.Owner.AcceptedInput is not{} accepted||accepted.InputSequence!=path.Input)return;
            if(path.ServiceSequence==0)
            {
                if(path.ConfirmationRequest.Length>0&&unchecked(Time.GetTicksMsec()-path.ConfirmationSent)>=5000)
                {RetireNpcApproachWithNotice("自动交谈确认超时，请重新选择目标");return;}
                // Do not borrow an older pending World request. Only a fresh
                // GUID minted after this accepted input can confirm its service.
                if(_pendingAdventureWorld is null&&(path.ConfirmationSent==0||unchecked(Time.GetTicksMsec()-path.ConfirmationSent)>=500))RequestAdventureWorld();
                return;
            }
            if(accepted.RouteId!=path.RouteId||accepted.RouteGeneration!=path.RouteGeneration||movement.LastSequence>path.ServiceSequence){CancelNpcApproach();return;}
            serviceSequence=path.ServiceSequence;
            if(path.Owner.AuthorityInputSequence!=path.Input||path.Owner.Authority is not{Saved:true,Moving:false} cursor||
                cursor.PositionRevision!=movement.PositionRevision||cursor.XQ16!=movement.XQ16||cursor.YQ16!=movement.YQ16||
                (float)cursor.Position.X!=movement.Position.X||(float)cursor.Position.Z!=movement.Position.Z)return;
        }
        if (_pendingAdventureMovement is not null || movement.LastSequence < serviceSequence) return;
        if (movement.Code.Length > 0)
        { CancelNpcApproach(); return; }
        // Background read-only growth/world synchronization is common during walking.
        // Wait for it; it must not revoke the user's destination like a mutation.
        if (movement.Moving || !movement.Saved || NpcApproachForeignBusy) return;
        // Contact flags from an older world poll cannot prove arrival. Wait for
        // the world snapshot at this exact saved movement revision and sequence.
        if (_adventureWorld?.Movement is not { } worldMovement || worldMovement.Session != intent.Session ||
            worldMovement.CharacterId != intent.Character || worldMovement.CharacterGeneration != intent.Generation ||
            worldMovement.GsMap != intent.GsMap || worldMovement.ClientMap != intent.ClientMap ||
            worldMovement.PositionRevision != movement.PositionRevision || worldMovement.LastSequence != serviceSequence ||
            worldMovement.Position != movement.Position || worldMovement.Moving || !worldMovement.Saved) return;
        var world = _adventureWorld; var actor = _cachedBusinessState; var transport = _connection;
        long navigation = _ui.CombatTestNavigationRevision, story = _starterStoryEpoch;
        long retired = _npcApproachRetirement + 1;
        bool ArrivalCurrent()=>_npcApproachRetirement==retired && _npcApproach is null &&
            ReferenceEquals(world,_adventureWorld) && ReferenceEquals(actor,_cachedBusinessState) &&
            ReferenceEquals(transport,_connection) && ReferenceEquals(movement,_adventureMovement) &&
            intent.Character==_selected && intent.Generation==_cachedBusinessState?.Generation &&
            intent.Epoch==_adventureEpoch && intent.Connection==_connectionGeneration && intent.Authentication==_authenticationGeneration &&
            navigation==_ui.CombatTestNavigationRevision && story==_starterStoryEpoch &&
            AdventureGameplayReady && _inAdventure && _authenticated && !_leaving &&
            _ui.Page=="adventure" && !_ui.ModalOpen && !NpcApproachForeignBusy &&
            (intent.Path is null || NpcPathOwnerCurrent(intent.Path));
        var npc = world.Npcs.SingleOrDefault(n => n.Key == intent.Key && n.InteractionImplemented);
        var cancelNotice = RetireNpcApproachWithNotice();
        if(!ArrivalCurrent() || cancelNotice is null || !_ui.OwnsAdventureNotice(cancelNotice))return;
        if (npc is null || !npc.CanContact || npc.Position != intent.Destination)
        { _ui.SetAdventureNotice("尚未走到对方身旁，请重新选择路线"); return; }
        // A fresh State→Open still performs server ownership, contact and revision
        // checks. No accept/finish, purchase or other mutation is auto-selected.
        var arrivalNotice = _ui.WriteOwnedAdventureNotice("已走到" + npc.Name + "身旁");
        if(!ArrivalCurrent() || !_ui.OwnsAdventureNotice(arrivalNotice))return;
        OpenApproachedTaskContact(intent);
    }
    private bool NpcPathOwnerCurrent(NpcPathOwnership path)=>ReferenceEquals(path.Owner,_pathClient)&&
        path.Owner.Phase==PathClientPhase.Active&&path.Owner.Binding==path.Binding&&path.Owner.LastInputSequence==path.Input;
    private void NpcApproachWorldRequested(string id)
    {
        if(_npcApproach is not{Path:{} path} intent||path.ServiceSequence!=0||path.ConfirmationRequest.Length!=0||!NpcPathOwnerCurrent(path)||
            path.Owner.AcceptedInput is not{} accepted||accepted.InputSequence!=path.Input||path.Owner.LastRejectedInputSequence==path.Input)return;
        _npcApproach=intent with{Path=path with{ConfirmationRequest=id,RouteId=accepted.RouteId,RouteGeneration=accepted.RouteGeneration,ConfirmationSent=Time.GetTicksMsec()}};
    }
    private void NpcApproachWorldObserved(AdventureWorldState world)
    {
        if(_npcApproach is not{Path:{} path} intent||path.ServiceSequence!=0||world.RequestId.Length==0||world.RequestId!=path.ConfirmationRequest)return;
        if(!NpcPathOwnerCurrent(path)||path.Owner.AcceptedInput is not{} accepted||accepted.InputSequence!=path.Input||accepted.RouteId!=path.RouteId||accepted.RouteGeneration!=path.RouteGeneration||
            path.Owner.LastRejectedInputSequence==path.Input){CancelNpcApproach();return;}
        // This GUID was issued after the accepted input was actually consumed.
        // Strict World decoding/ownership ran first. Neither FIFO position nor
        // an unsolicited/old World alone can associate a service sequence.
        _npcApproach=intent with{Path=path with{ConfirmationRequest=""}};
        if(world.Sequence<=path.WorldSequence||!world.Saved||world.Movement is not{Saved:true} state||state.CharacterId!=intent.Character||
            state.CharacterGeneration!=intent.Generation||state.Session!=intent.Session||state.GsMap!=intent.GsMap||state.ClientMap!=intent.ClientMap||
            state.PositionRevision<accepted.PositionRevision||state.LastSequence<=path.BaselineServiceSequence)return;
        if(state.Code.Length>0){CancelNpcApproach();return;}
        bool endpoint=state.Destination.X==(float)accepted.Destination.X&&state.Destination.Z==(float)accepted.Destination.Z;
        if(!endpoint){CancelNpcApproach();return;}
        if(!state.Moving&&(path.Owner.AuthorityInputSequence!=path.Input||path.Owner.Authority is not{Saved:true,Moving:false} cursor||
            cursor.PositionRevision!=state.PositionRevision||cursor.XQ16!=state.XQ16||cursor.YQ16!=state.YQ16))return;
        _npcApproach=intent with{Path=path with{ConfirmationRequest="",ServiceSequence=state.LastSequence}};
    }

    private void NpcApproachWorldFailed(string id)
    {if(_npcApproach is{Path:{} path}&&path.ConfirmationRequest==id)CancelNpcApproach();}

}

using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private readonly AdventureNavigation? _adventureNavigation;
    private readonly AdventureCreationService? _adventureCreation;
    private readonly AdventureMovementService? _adventureMovement;
    private long _adventureWorldSequence;
    internal AdventureCreationService? AdventureCreation=>_adventureCreation;
    internal AdventureMovementService? AdventureMovement=>_adventureMovement;

    private AdventurePlayerSummary? AdventureSummary(uint id)
    {
        if(!_store.State.AdventurePlayers.TryGetValue(id,out var p))return null;
        return new(){CharacterId=id,CharacterGeneration=p.CharacterGeneration,Revision=p.Revision,
            AppearanceId=p.AppearanceId,Gender=p.Gender,Sect=p.Sect,Route=p.Route,Hp=p.Hp,MaxHp=p.MaxHp,
            Experience=p.Experience,PolicyId=p.PolicyId,PolicyVersion=p.PolicyVersion,PolicySha256=p.PolicySha256};
    }
    private void AdventureCatalog(Peer peer,string requestId)
    {
        int count=_store.State.Characters.Values.Count(c=>c.Account==peer.Account);
        string code=_adventureCreation is null?"adventure_not_enabled":peer.Character is not null?"leave_character_first":
            !AllBusinessSaved?"world_save_pending":count>=AdventureInitialPolicy.MaximumCharactersPerAccount?"adventure_character_slots_full":"";
        Send(peer,AdventureOp.CreationCatalog,new AdventureCreationCatalog{RequestId=requestId,Enabled=_adventureCreation is not null,
            CanCreate=code.Length==0,Code=code,PolicyId=_adventureCreation is null?"":MobileFemaleProfileEnabled?AdventureInitialPolicy.FemaleId:AdventureInitialPolicy.Id,
            PolicyVersion=_adventureCreation is null?0:MobileFemaleProfileEnabled?AdventureInitialPolicy.FemaleVersion:AdventureInitialPolicy.Version,PolicySha256=_adventureCreation is null?"":MobileFemaleProfileEnabled?AdventureInitialPolicy.FemaleSha256:AdventureInitialPolicy.Sha256,
            MaximumCharacters=AdventureInitialPolicy.MaximumCharactersPerAccount,OwnedCharacters=count,
            HeadgearFocusOffer=_adventureCreation?.HeadgearFocusEnabled==true?new(OrdinaryHeadgearFocusDefinitions.Policy,1,OrdinaryHeadgearFocusDefinitions.DefinitionSha256):null,
            Quest293Offer=_adventureCreation?.Quest293Enabled==true?new(Quest293Transactions.Quest293BirthPolicy.Id,1,Quest293Transactions.Quest293BirthPolicy.SourceSha256):null,
            RestOffer=_adventureCreation?.RestEnabled==true&&_ordinaryCrafting is not null?OrdinaryRestDefinitions.Identity:null,
            Choices=_adventureCreation is null?[]:MobileFemaleProfileEnabled?
                [new(AdventureInitialPolicy.FemaleAppearanceId,"female","女侠移动测试",AdventureInitialPolicy.FemaleId,AdventureInitialPolicy.FemaleVersion,AdventureInitialPolicy.FemaleSha256)]:_starterStory?.CityTourEnabled==true?
                [new(AdventureInitialPolicy.AppearanceId,"male","江湖新人"),
                 new(AdventureInitialPolicy.FemaleAppearanceId,"female","江湖女侠",AdventureInitialPolicy.FemaleId,AdventureInitialPolicy.FemaleVersion,AdventureInitialPolicy.FemaleSha256)]:
                [new(AdventureInitialPolicy.AppearanceId,"male","江湖新人")]});
    }
    private void CreateAdventure(Peer peer,AdventureCreateRequest request,string requestId,ushort requestOpcode=AdventureOp.Create)
    {
        bool rest=requestOpcode==OrdinaryRestOp.CreateCharacter;
        bool profileAllowed=AdventureInitialPolicy.RequestPolicyValid(request.PolicyId,request.PolicyVersion,request.Gender)&&
            (!MobileFemaleProfileEnabled||peer.FemaleProfileAccepted&&request.AppearanceId==AdventureInitialPolicy.FemaleAppearanceId&&request.Gender=="female")&&
            (request.Gender!="female"||MobileFemaleProfileEnabled||_starterStory?.CityTourEnabled==true);
        string code=_adventureCreation is null?"adventure_not_enabled":peer.Character is not null?"leave_character_first":
            rest&&!OrdinaryRestDefinitions.Known(request.RestIntent)||!rest&&request.RestIntent is not null?"adventure_rest_explicit_intent_required":
            !rest&&!profileAllowed?"adventure_policy_mismatch":!AllBusinessSaved?"world_save_pending":"";
        if(code.Length!=0)
        {Send(peer,AdventureOp.CreateResult,new AdventureCreateResult{RequestId=requestId,RequestOpcode=requestOpcode,Code=code,Saved=AllBusinessSaved,Characters=Characters(peer.Account!)});return;}
        // Rest's NEW-profile gate is checked inside CreateCore AFTER exact durable
        // nonce replay; a disabled/newly restricted offer does not erase a result.
        var result=rest?_adventureCreation!.CreateRest(peer.Account!,request.CreationId,request.Name,request.AppearanceId,request.Gender,
                request.PolicyId,request.PolicyVersion,new(request.RestIntent!.Id,request.RestIntent.Version,request.RestIntent.Sha256),profileAllowed):
            _adventureCreation!.Create(peer.Account!,request.CreationId,request.Name,request.AppearanceId,request.Gender,request.PolicyId,request.PolicyVersion);
        OrdinaryRestIdentity? identity=null;
        if(rest&&result.Accepted&&_store.State.AdventurePlayers.TryGetValue(result.CharacterId,out var created)&&created.RestCreation is{} marker&&
            OrdinaryRestCreationPolicy.Known(marker.Intent))identity=new(marker.Intent.Id,marker.Intent.Version,marker.Intent.Sha256);
        Send(peer,AdventureOp.CreateResult,new AdventureCreateResult{RequestId=requestId,RequestOpcode=requestOpcode,Accepted=result.Accepted,Saved=result.Saved&&AllBusinessSaved,
            Code=result.Code,CharacterId=result.CharacterId,WasReplay=result.WasReplay,Characters=Characters(peer.Account!),CreatedRestIdentity=identity});
    }
    private string? AdventureMovementAdmission(uint id)
    {
        if(!TravelAllowsMovement(id))return "map_loading";
        if(Jianxia2.BusinessHost.OrdinaryGrowth.OrdinaryGrowthService.TimerRevisionReserved(_store.State,id))return "ordinary_growth_timer_revision_reserved";
        if(_activeSkills?.HasPending(id)==true&&!_activeSkills.WholeMode(id))return "active_cast_pending";
        if(_npc.HasOwnedInteraction(new(id,_store.State.Gameplay.Actors[id].Generation)))return "interaction_active";
        if(!NonMovementBusinessSaved)return "world_save_pending";
        return null;
    }
    private void HandleAdventureMovement(Peer peer,uint id,Packet packet,string requestId)
    {
        if(_adventureMovement is null||!_store.State.AdventurePlayers.ContainsKey(id))
        {Result(peer,packet.Opcode,requestId,false,"adventure_character_required");return;}
        AdventureMovementReply result;
        switch(packet.Opcode)
        {
            case AdventureMovementOp.StateRequest:
                Read<EmptyRequest>(packet);
                var state=_adventureMovement.State(id,peer.Id);
                result=new(){RequestOpcode=packet.Opcode,Accepted=state is not null,Code=state is null?"movement_session_required":"",State=state};break;
            case AdventureMovementOp.Move:result=ExecuteAdventureMovement(peer,id,Read<AdventureMoveRequest>(packet),AdventureMovementOp.Move);ReleasePathForLegacy(peer,id);break;
            case AdventureMovementOp.Stop:result=ExecuteAdventureMovement(peer,id,Read<AdventureStopRequest>(packet),AdventureMovementOp.Stop);ReleasePathForLegacy(peer,id);break;
            default:throw new InvalidOperationException("adventure_movement_opcode");
        }
        Send(peer,AdventureMovementOp.Reply,result with{RequestId=requestId,RequestOpcode=packet.Opcode});
        PublishAdventureMovementEffects(peer,packet.Opcode,result.Accepted);
    }
    // Both legacy and negotiated-path commands use this exact Host orchestration.
    // Caller holds _gate. No protocol adapter may call Move around staged skills.
    private AdventureMovementReply ExecuteAdventureMovement(Peer peer,uint id,AdventureMovementCommand request,ushort op)
    {
        AdventureMovementReply result;
        if(op==AdventureMovementOp.Move)
        {
            var moveRequest=(AdventureMoveRequest)request;
            string moveCode=_adventureMovement!.PrepareMoveCode(id,peer.Id,moveRequest,
                _activeSkills?.OwnsWholeHold(id)==true&&CaptureWholeProposalSourcesSaved());
            bool staged=_activeSkills?.HasWholeProposalContext(id)==true;
            if(moveCode.Length==0&&staged&&!StageHostWholeLifecycle(id,Jianxia2.BusinessHost.ActiveSkills.WholeLifecycleChange.Movement))moveCode="whole_proposal_save_pending";
            result=moveCode.Length>0?new AdventureMovementReply{RequestOpcode=op,Accepted=false,Code=moveCode,State=_adventureMovement.State(id,peer.Id)}:
                _adventureMovement.Move(id,peer.Id,moveRequest);
        }
        else result=_adventureMovement!.Stop(id,peer.Id,(AdventureStopRequest)request);
        if(op==AdventureMovementOp.Move&&result.Accepted)
        {_ordinaryRetaliation?.Retire(peer.Id,id);_ordinaryLethalTraining?.Retire(peer.Id,id);if(_activeSkills?.HasWholeProposalContext(id)!=true)_activeSkills?.InterruptWhole(id,"movement");InvalidateStarterSessions(peer);}
        return result;
    }
    private void PublishAdventureMovementEffects(Peer peer,ushort op,bool accepted)
    {
        if(op==AdventureMovementOp.Move&&accepted&&_starterStoryEnabled)
        {PublishStarterStoryChanged(peer);PublishStarterTrainingChanged(peer);PublishNoviceHuntingChanged(peer);}
        if(op!=AdventureMovementOp.StateRequest){PublishOrdinaryGrowthChanged(peer);PublishAdventureWorlds();}
    }
    private void AdventureWorld(Peer peer,string requestId)
    {
        if(peer.MobileBootstrap)return;
        if(_adventureNavigation is null||_adventureMovement is null||peer.Character is not uint id||
            !_store.State.AdventurePlayers.TryGetValue(id,out var self))
        {Result(peer,AdventureOp.WorldRequest,requestId,false,"adventure_character_required");return;}
        var players=new List<AdventureVisiblePlayer>();
        foreach(uint visibleId in AuthenticatedWorldOwners().Order())
        {
            if(!_store.State.AdventurePlayers.TryGetValue(visibleId,out var p)||p.Position.Map!=self.Position.Map)continue;
            var actor=_store.State.Gameplay.Actors[visibleId];var owned=_store.State.Characters[visibleId];
            var movement=_adventureMovement.State(visibleId,_selected[visibleId]);
            var position=FactionTravel.AdventureMapCatalog.Project(p.Position);
            players.Add(new(visibleId,p.CharacterGeneration,owned.Name,p.AppearanceId,p.Gender,actor.Level,p.Hp,p.MaxHp,p.Revision,
                position,movement?.Destination??position,movement?.Moving==true));
        }
        var descriptor=_adventureMaps!.Descriptor(self.Position.Map);
        var response=new AdventureWorldState{CombatTestPolicy=_combatTest?.Enabled==true&&_store.State.CombatTestWorld is not null?CombatTestContract.Policy:null,RequestId=requestId,CharacterId=id,CharacterGeneration=self.CharacterGeneration,
            Sequence=checked(++_adventureWorldSequence),PolicyId=descriptor.PolicyId,PolicyVersion=descriptor.PolicyRevision,
            NavigationSha256=descriptor.NavigationSha256,GsMap=self.Position.Map,ClientMap=descriptor.ClientMap,MapName=descriptor.Name,
            Saved=AllBusinessSaved,Self=AdventureSummary(id)!,Movement=_adventureMovement.State(id,peer.Id),Players=players,
            // Only the explicitly enabled, source-pinned starter NPC callbacks are available.
            Npcs=AdventureMapNpcs(self)};
        if(WireJson.Encode(response).Length>FrameCodec.MaxPayload)throw new InvalidDataException("adventure_world_wire_budget");
        Send(peer,AdventureOp.World,response);
    }
    private void PublishAdventureWorlds()
    {
        if(_adventureMovement is null)return;
        foreach(var peer in _peers.Values.ToArray())
        {
            if(peer.MobileBootstrap)continue;
            if(peer.Character is not uint id||!_store.State.AdventurePlayers.ContainsKey(id)||!HasLiveIdentity(peer)||
                !_selected.TryGetValue(id,out long owner)||owner!=peer.Id)continue;
            var capture=peer.Capture;peer.Capture=null;
            try{AdventureWorld(peer,"");}finally{peer.Capture=capture;}
        }
    }
    private void TickAdventure(IReadOnlySet<uint> owners)
    {
        if(_adventureMovement is null)return;
        var changed=_adventureMovement.Tick(owners);
        ExpireStarterSessions();
        ExpireStarterTrainingSessions(); ExpireNoviceHuntingSessions();
        foreach(uint id in changed)
        {
            if(!_selected.TryGetValue(id,out long owner)||!_peers.TryGetValue(owner,out var peer)||!HasLiveIdentity(peer)||peer.MobileBootstrap)continue;
            var state=_adventureMovement.State(id,peer.Id);
            if(state is null)continue;
            var capture=peer.Capture;peer.Capture=null;
            try{Send(peer,AdventureMovementOp.Changed,new AdventureMovementReply{RequestOpcode=AdventureMovementOp.Changed,
                Accepted=true,State=state,Code=state.Code});}
            finally{peer.Capture=capture;}
            PublishOrdinaryGrowthChanged(peer);
        }
        if(changed.Count>0)PublishAdventureWorlds();
    }
}

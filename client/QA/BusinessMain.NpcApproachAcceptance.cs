using Godot;
using Jianxia2.Shared;
using System.Net;
using System.Net.Sockets;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    internal async Task RunNpcApproachAcceptance()
    {
        int checks=0;
        void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);checks++;GD.Print("PASS NPC_APPROACH "+name);}
        // Explicit controller fixture, with a real NavigationMesh query. Actual
        // source-nav/Host coverage is a separate live probe.
        using var navigationDoc=System.Text.Json.JsonDocument.Parse("""{"kind":"unity-native-navmesh-v16","vertices":[120,45,140,45,140,65,120,65],"polygons":[{"vertices":[0,1,2,3]}],"portals":[]} """);
        var approachMap=_adventure.BindNpcApproachNavigationForQa(Jianxia2.Shared.NavigationMesh.FromJson(navigationDoc.RootElement),10025);
        var destination=new Vec3(129.55599975585938f,0,52.40060043334961f);
        var endpoint=destination with{X=destination.X-.95f};
        string session=new string('b',32);
        void Setup(bool contact=false)
        {
            CancelNpcApproach();CloseStarterStory(false);_pending.Clear();_pendingAdventureMovement=null;
            _pendingOrdinaryGrowth=null;_pendingOrdinaryStorage=null;_pendingOrdinaryCrafting=null;_pendingActiveSkill=null;_pendingCombatSkill=null;_pendingStarterTraining=null;_pendingNoviceHunting=null;
            _selected=7;_authenticated=true;_inAdventure=true;_leaving=false;_adventureSequence=4;
            _cachedBusinessState=new(){CharacterId=7,Generation=1,GsMap=100,Revision=9,Level=1,Adventure=new(){CharacterId=7,CharacterGeneration=1,
                Revision=9,AppearanceId=1011,Gender="male",Hp=10,MaxHp=10,PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1,PolicySha256=new string('a',64)}};
            _ui.ShowAdventureWorld(_cachedBusinessState);
            _adventureMovement=new(){CharacterId=7,CharacterGeneration=1,Session=session,PositionRevision=8,LastSequence=4,Moving=false,Saved=true,
                GsMap=100,ClientMap=10025,PolicyId=AdventureEnvelope.MovementPolicy,PolicyVersion=1,NavigationSha256=AdventureEnvelope.NavigationHash,Speed=4,
                XQ16=1607L*65536,YQ16=2970L*65536,Position=new(125.55599975585938f,0,52.40060043334961f),Destination=new(125.55599975585938f,0,52.40060043334961f)};
            _travelState=new FactionTravelState{CharacterId=7,Generation=1,PlayerRevision=9,ActorRevision=9,Enabled=false,Saved=true,Phase="disabled",GsMap=100,ClientMap=10025,ProfileId=AdventureEnvelope.MovementPolicy,ProfileRevision=1,ProfileSemanticSha256=FactionTravelContract.QuanzhouSemanticSha256,NavigationSha256=AdventureEnvelope.NavigationHash,MovementSession=session,MapEpoch="initial"};
            _adventureWorld=new(){Movement=_adventureMovement,Npcs=[new("yesou","野叟","",destination,0,contact,true)]};
        }
        void Intent()
        {
            _npcApproach=new("yesou",7,1,_adventureEpoch,_connectionGeneration,_authenticationGeneration,session,100,10025,5,destination);
            _adventureMovement=_adventureMovement! with{LastSequence=5,Moving=true,Destination=destination};
        }
        void Arrival(bool contact=true)
        {
            _adventureMovement=_adventureMovement! with{Moving=false,Saved=true,Position=endpoint,Destination=endpoint,PositionRevision=9};
            _adventureWorld=_adventureWorld! with{Movement=_adventureMovement,Npcs=[new("yesou","野叟","",destination,0,contact,true)]};
        }
        foreach(var pair in new (string,Action)[]{
            ("character_change",()=>_selected=8),("generation_change",()=>_cachedBusinessState=_cachedBusinessState! with{Generation=2}),
            ("scene_epoch",()=>_adventureEpoch++),("connection_epoch",()=>_connectionGeneration++),
            ("authentication_epoch",()=>_authenticationGeneration++),("logout",()=>_authenticated=false),
            ("leaving",()=>_leaving=true),("movement_session",()=>_adventureMovement=_adventureMovement! with{Session="new"}),
            ("map_change",()=>_adventureMovement=_adventureMovement! with{GsMap=200}),
            ("new_sequence",()=>_adventureMovement=_adventureMovement! with{LastSequence=6}),
            ("server_failure",()=>_adventureMovement=_adventureMovement! with{Code="blocked"})})
        {Setup();Intent();pair.Item2();ProcessNpcApproach();Check(_npcApproach is null&&_pendingStarterStory is null,"cancel_"+pair.Item1);}
        Setup();Intent();ProcessNpcApproach();Check(_npcApproach is not null&&_pendingStarterStory is null,"moving_never_opens");
        _starterStoryReply=new();var movingIntent=_npcApproach;
        HandleStarterStoryPacket(new(StarterStoryOp.Changed,WireJson.Encode(new StarterStoryReply{RequestOpcode=StarterStoryOp.Changed,Saved=true})));
        Check(ReferenceEquals(movingIntent,_npcApproach),"unsolicited_closed_story_revocation_keeps_new_walk_intent");
        Arrival();_adventureMovement=_adventureMovement! with{Saved=false};ProcessNpcApproach();Check(_npcApproach is not null&&_pendingStarterStory is null,"unsaved_arrival_waits");
        Setup();Intent();Arrival();_adventureWorld=_adventureWorld! with{Movement=_adventureMovement! with{PositionRevision=8}};
        ProcessNpcApproach();Check(_npcApproach is not null&&_pendingStarterStory is null,"stale_contact_poll_waits");
        Setup();Intent();Arrival(false);ProcessNpcApproach();Check(_npcApproach is null&&_pendingStarterStory is null,"no_contact_does_not_open");
        Setup();Intent();Arrival();_adventureWorld=_adventureWorld! with{Npcs=[new("yesou","野叟","",destination with{X=destination.X+.1f},0,true,true)]};
        ProcessNpcApproach();Check(_npcApproach is null&&_pendingStarterStory is null,"npc_moved_since_click_rejects_old_destination");
        Setup();Intent();Arrival();_adventureWorld=_adventureWorld! with{Npcs=[]};ProcessNpcApproach();Check(_npcApproach is null&&_pendingStarterStory is null,"removed_npc_does_not_open");
        Setup();Intent();_pendingAdventureMovement=new("oldmove",AdventureMovementOp.Move,_adventureEpoch,7,1,session);ApproachStarterNpc("weapons");
        Check(_npcApproach is null,"different_npc_click_retires_old_target_before_move_reply");
        Setup();Intent();CloseStarterStory();Check(_npcApproach is null,"explicit_close_cancels");
        Setup();Intent();MoveAdventure(new(float.NaN,0,0));Check(_npcApproach is null,"new_ground_intent_cancels_even_if_invalid");
        Setup();Intent();_pendingAdventureMovement=new("moving",AdventureMovementOp.Move,_adventureEpoch,7,1,session);StopAdventureMovement();
        Check(_npcApproach is null&&_adventureStopQueued,"queued_stop_cancels_before_reply");_adventureStopQueued=false;
        foreach(var guard in new (string,Action)[]{
            ("growth",()=>_pendingOrdinaryGrowth=new("g",OrdinaryGrowthOp.Upgrade,0,0,7,1,new EmptyRequest(),0,0)),
            ("storage",()=>_pendingOrdinaryStorage=new("s",OrdinaryStorageOp.Transfer,0,0,0,7,1,new EmptyRequest(),0)),
            ("crafting",()=>_pendingOrdinaryCrafting=new("c",OrdinaryCraftingOp.Start,0,0,7,1,new EmptyRequest(),0)),
            ("combat_skill",()=>_pendingCombatSkill=new("k",CombatSkillOp.LearnOrUpgrade,0,7,1,0)),
            ("active_skill",()=>_pendingActiveSkill=new("a",ActiveSkillOp.Cast,0,7,1,session,0,0,0,0,0,35)),
            
            ("training",()=>_pendingStarterTraining=new("t",StarterTrainingOp.Attack,0,7,1,session,0,0,0,0,"")),
            ("hunting",()=>_pendingNoviceHunting=new("h",NoviceHuntingOp.Attack,0,7,1,session,0,0,0,0,"",Time.GetTicksMsec()))})
        {Setup();Intent();guard.Item2();ProcessNpcApproach();Check(_npcApproach is null&&_pendingStarterStory is null,"foreign_"+guard.Item1+"_cancels");}
        Setup();Intent();_pendingOrdinaryGrowth=new("poll",OrdinaryGrowthOp.StateRequest,0,0,7,1,new EmptyRequest(),0,0);
        ProcessNpcApproach();Check(_npcApproach is not null,"background_growth_poll_does_not_cancel_walk");
        Arrival();ProcessNpcApproach();Check(_npcApproach is not null&&_pendingStarterStory is null,"arrival_waits_for_background_read");
        Setup();Intent();_pendingCombatSkill=new("read",CombatSkillOp.StateRequest,0,7,1,0);ProcessNpcApproach();
        Check(_npcApproach is not null,"background_skill_poll_does_not_cancel_walk");
        using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();var accept=listener.AcceptTcpClientAsync();
        Check(await _connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"real_tcp_connected");using var peer=await accept;
        async Task<Packet> Read(){using var limit=new CancellationTokenSource(TimeSpan.FromSeconds(5));return await FrameCodec.ReadAsync(peer.GetStream(),limit.Token)??throw new Exception("tcp_closed");}
        Setup();_adventure.ReleaseNpcApproachNavigationForQa(approachMap);ApproachStarterNpc("yesou");
        Check(_npcApproach is null&&_pendingAdventureMovement is null&&peer.Available==0,"missing_map_never_moves_to_npc_center");
        approachMap=_adventure.BindNpcApproachNavigationForQa(Jianxia2.Shared.NavigationMesh.FromJson(navigationDoc.RootElement),999);
        ApproachStarterNpc("yesou");Check(_npcApproach is null&&_pendingAdventureMovement is null&&peer.Available==0,"old_map_never_plans_current_npc");
        _adventure.ReleaseNpcApproachNavigationForQa(approachMap);
        approachMap=_adventure.BindNpcApproachNavigationForQa(Jianxia2.Shared.NavigationMesh.FromJson(navigationDoc.RootElement),10025);
        Setup();_adventureMovement=_adventureMovement! with{Position=destination,Destination=destination};
        ApproachStarterNpc("yesou");Check(_npcApproach is null&&_pendingAdventureMovement is null&&peer.Available==0,"same_feet_stale_false_contact_fails_safely");
        Setup();ApproachStarterNpc("unsupported");Check(_npcApproach is null&&_pendingAdventureMovement is null,"unknown_npc_no_move");
        ApproachStarterNpc("yesou");var move=await Read();Check(move.Opcode==AdventureMovementOp.Move&&Math.Abs(move.Json<AdventureMoveRequest>().TargetX-endpoint.X)<.0001f&&Math.Abs(move.Json<AdventureMoveRequest>().TargetZ-endpoint.Z)<.0001f,"distant_click_sends_existing_move_to_contact_ring");
        Check(_npcApproach is not null&&_pendingStarterStory is null,"travel_intent_owns_no_dialogue");
        Check(_npcApproach!.Destination==destination&&_npcApproach.Destination!=endpoint,"intent_keeps_npc_identity_position_not_route_endpoint");
        var owner=_npcApproach;ApproachStarterNpc("yesou");Check(ReferenceEquals(owner,_npcApproach),"repeated_click_during_pending_move_no_duplicate");
        _pending.Clear();_pendingAdventureMovement=null;_adventureMovement=_adventureMovement! with{LastSequence=5};Arrival();
        ProcessNpcApproach();var state=await Read();Check(state.Opcode==StarterStoryOp.StateRequest&&_npcApproach is null,"saved_contact_arrival_fetches_fresh_state_once");
        var request=_pendingStarterStory;ProcessNpcApproach();Check(ReferenceEquals(request,_pendingStarterStory),"arrival_callback_one_shot");
        await Task.Delay(100);Check(peer.Available==0,"arrival_never_auto_accepts_or_finishes");
        Setup();Intent();_pendingStarterStory=new("busy",StarterStoryOp.Finish,_starterStoryEpoch,7,1,session,8,9,"","yesou",Time.GetTicksMsec());
        ProcessNpcApproach();Check(_npcApproach is null,"pending_mutation_cancels_approach");
        Setup(true);_adventureMovement=_adventureMovement! with{Position=destination,Destination=destination};ApproachStarterNpc("yesou");var nearby=await Read();Check(nearby.Opcode==StarterStoryOp.StateRequest&&_npcApproach is null,"nearby_npc_opens_without_move");
        Setup();Intent();StopAdventureMovement();var stop=await Read();Check(stop.Opcode==AdventureMovementOp.Stop&&_npcApproach is null,"explicit_stop_sends_existing_stop");
        Setup();ApproachStarterNpc("yesou");var oldMove=await Read();var oldId=_pendingAdventureMovement!.Id;
        CancelNpcApproach();var lateState=_adventureMovement! with{LastSequence=5,PositionRevision=9};
        Check(lateState.GsMap==_cachedBusinessState!.GsMap&&AdventureEnvelope.StateValid(lateState),"late_reply_fixture_map_and_shape_valid");
        HandleAdventureMovementPacket(new(AdventureMovementOp.Reply,WireJson.Encode(new AdventureMovementReply{RequestId=oldId,RequestOpcode=AdventureMovementOp.Move,Accepted=true,State=lateState})));
        ProcessNpcApproach();Check(_pendingAdventureMovement is null&&_adventureMovement!.LastSequence==5&&_pendingStarterStory is null&&_npcApproach is null,"late_accepted_move_after_cancel_never_opens_npc");
        ApproachStarterNpc("yesou");var newerMove=await Read();var newerIntent=_npcApproach;var newerPending=_pendingAdventureMovement;
        HandleAdventureMovementPacket(new(AdventureMovementOp.Reply,WireJson.Encode(new AdventureMovementReply{RequestId=oldId,RequestOpcode=AdventureMovementOp.Move,Accepted=false,Code="old_rejection",State=lateState})));
        Check(ReferenceEquals(newerIntent,_npcApproach)&&ReferenceEquals(newerPending,_pendingAdventureMovement),"late_old_move_rejection_preserves_new_approach");
        // Second-round combined controller regression. Existing movement and UI
        // commands use the real loopback transport; this is not a saved host fixture.
        foreach (var window in new (string Name, Action Open)[] {
            ("task_journal", OpenTaskJournal), ("inventory", OpenStarterInventory) })
        {
            Setup(); Intent(); var walking = _npcApproach;
            window.Open();
            Check(ReferenceEquals(walking, _npcApproach) && _pendingStarterStory is null,
                "combined_" + window.Name + "_moving_open_refused_without_stealing_intent");
            Arrival(); window.Open(); var query = await Read();
            Check(query.Opcode == StarterStoryOp.StateRequest && _npcApproach is null,
                "combined_" + window.Name + "_saved_arrival_retires_approach");
            var journalRequest = _pendingStarterStory; ProcessNpcApproach();
            Check(ReferenceEquals(journalRequest, _pendingStarterStory),
                "combined_" + window.Name + "_retired_approach_cannot_replace_query");
            await Task.Delay(30); Check(peer.Available == 0,
                "combined_" + window.Name + "_read_has_no_duplicate_or_award");
        }
        Setup(); Intent();
        _ordinaryGrowthCharacter = _selected; _ordinaryGrowthGeneration = _cachedBusinessState!.Generation;
        _ordinaryGrowthConnection = _connectionGeneration; _ordinaryGrowthAuthentication = _authenticationGeneration;
        OpenOrdinaryCrafting(); var craftingQuery = await Read();
        Check(_npcApproach is null && _ui.OrdinaryCraftingOpen && craftingQuery.Opcode == OrdinaryCraftingOp.StateRequest,
            "combined_life_crafting_window_retires_walk_and_only_reads");
        var craftingOwner = _pendingOrdinaryCrafting; ProcessNpcApproach();
        Check(ReferenceEquals(craftingOwner, _pendingOrdinaryCrafting) && _pendingStarterStory is null,
            "combined_crafting_query_preserved_no_npc_takeover");
        RetireOrdinaryCrafting(); _ui.CloseModal();
        Setup(); Intent(); OpenActiveSkills();
        Check(_npcApproach is null && _pendingStarterStory is null,
            "combined_active_skill_entry_retires_walk_before_readiness_check");
        CloseActiveSkills();
        Setup(); Intent(); _pendingOrdinaryCrafting = new("craft-on-wire", OrdinaryCraftingOp.Start,
            _connectionGeneration, _authenticationGeneration, _selected, 1, new EmptyRequest(), 0);
        var mutation = _pendingOrdinaryCrafting; OpenTaskJournal(); ProcessNpcApproach();
        Check(ReferenceEquals(mutation, _pendingOrdinaryCrafting) && _pendingStarterStory is null && _npcApproach is null,
            "combined_journal_cannot_replace_craft_mutation_or_resume_npc");
        _pendingOrdinaryCrafting = null;
        Setup();_adventure.ReleaseNpcApproachNavigationForQa(approachMap);_connection.Disconnect(false);GD.Print("NPC_APPROACH_PASS checks="+checks);
    }
}

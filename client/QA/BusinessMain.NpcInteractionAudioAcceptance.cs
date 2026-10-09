using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Shared;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using NavigationMesh = Jianxia2.Shared.NavigationMesh;
namespace Jianxia2.Client.Business;

// Native source models/map with explicitly injected controller envelopes and
// real outgoing loopback TCP. This is NOT a live authoritative Host acceptance.
public partial class BusinessMain
{
    internal async Task RunNpcInteractionAudioAcceptance()
    {
        var labels = new List<string>();
        string output = OS.GetEnvironment("NPC_AUDIO_OUTPUT"); Directory.CreateDirectory(output);
        bool rendered = OS.GetEnvironment("NPC_AUDIO_RENDERED") == "1";
        void Check(bool ok, string label) { if (!ok) throw new InvalidOperationException(label); labels.Add(label); GD.Print("PASS NPC_AUDIO " + label); }
        bool Angle(ActorView actor, float wanted) => Math.Abs(Mathf.AngleDifference(actor.NpcHeadingForQa, wanted)) < .0001;
        async Task Frame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        async Task Capture(string name)
        {
            if (!rendered) return;
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var image = GetViewport().GetTexture().GetImage();
            var colors = new HashSet<uint>();
            for (int y=0;y<image.GetHeight();y+=6) for (int x=0;x<image.GetWidth();x+=6) colors.Add(image.GetPixel(x,y).ToRgba32());
            Check(colors.Count > 64 && image.SavePng(Path.Combine(output,name+".png")) == Error.Ok, name+"_actual_rendered_pixels_saved");
        }
        using var listener = new TcpListener(IPAddress.Loopback,0); listener.Start(); var accept=listener.AcceptTcpClientAsync();
        Check(await _connection.ConnectAsync("127.0.0.1", ((IPEndPoint)listener.LocalEndpoint).Port), "loopback_connected"); using var peer=await accept;
        async Task<Packet> Read() { using var stop=new CancellationTokenSource(5000); return await FrameCodec.ReadAsync(peer.GetStream(),stop.Token) ?? throw new Exception("loopback_closed"); }
        var origin=new Vec3(125.556f,0,52.4006f); string session=new('a',32), token=new('b',64);
        var player=new AdventurePlayerSummary { CharacterId=7,CharacterGeneration=1,Revision=9,AppearanceId=1011,Gender="male",Hp=100,MaxHp=100,PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1,PolicySha256=token };
        var actor=new BusinessActorState { CharacterId=7,Generation=1,Revision=9,GsMap=100,Name="朝向边界测试",Level=1,Adventure=player };
        var movement=new AdventureMovementState { CharacterId=7,CharacterGeneration=1,Session=session,PositionRevision=8,LastSequence=4,Saved=true,Speed=4,GsMap=100,ClientMap=10025,
            PolicyId=AdventureEnvelope.MovementPolicy,PolicyVersion=1,NavigationSha256=AdventureEnvelope.NavigationHash,XQ16=1607L*65536,YQ16=2970L*65536,Position=origin,Destination=origin };
        var yesou=new AdventureVisibleNpc("yesou","野叟","npc_10045",origin with { X=origin.X+.8f },180,true,true);
        var weapons=new AdventureVisibleNpc("weapons","武器店老板","npc_10069",origin with { Z=origin.Z+.8f },180,true,true);
        var guide=new AdventureVisibleNpc(FactionTravelAssets.GuideKey,"门派接引人","npc_10041",new(77.800003f,0,53.099998f),180,true,true);
        var world=new AdventureWorldState { CharacterId=7,CharacterGeneration=1,Sequence=10,Saved=true,Self=player,Movement=movement,Npcs=[yesou,weapons,guide],
            GsMap=100,ClientMap=10025,PolicyId=movement.PolicyId,PolicyVersion=1,NavigationSha256=movement.NavigationSha256,MapName="泉州" };
        var travel=new FactionTravelState { CharacterId=7,Generation=1,PlayerRevision=9,ActorRevision=9,Saved=true,Enabled=false,Phase="disabled",GsMap=100,ClientMap=10025,
            ProfileId=movement.PolicyId,ProfileRevision=1,ProfileSemanticSha256=FactionTravelContract.QuanzhouSemanticSha256,NavigationSha256=movement.NavigationSha256,MovementSession=session,MapEpoch="initial" };
        var tasks = new[] {
            new StarterStoryTaskState(261,"问候","yesou","yesou",false,false,false,true,false,"","",[],[]),
            new StarterStoryTaskState(262,"拜访","yesou","weapons",false,false,false,false,false,"","",[],[]),
            new StarterStoryTaskState(263,"装备","weapons","weapons",false,false,false,false,false,"","",[],[]) };
        var story=new StarterStoryState(7,1,9,1,0,0,64,0,1000,0,0,tasks,[],0,StarterStoryEnvelope.Catalog,"new-original-starter261-263-atomic-v1");
        StarterStoryReply Reply(ushort op,string id,bool accepted=true) => new() { RequestId=id,RequestOpcode=op,Enabled=true,Accepted=accepted,Saved=true,SwitchPolicy="new-explicit-starter261-263-enable-v1",State=story,Code=accepted?"":"denied" };
        string lastHudBinding="";
        void Reset()
        {
            CloseStarterStory(false); CancelNpcApproach(); _pending.Clear(); _pendingAdventureMovement=null; _pendingAdventureWorld=null; _pendingTravel=null;
            _pendingStarterTraining=null; _pendingNoviceHunting=null; _pendingOrdinaryGrowth=null; _pendingOrdinaryStorage=null; _pendingOrdinaryCrafting=null; _pendingOrdinaryCombat=null; _pendingActiveSkill=null; _pendingCombatSkill=null;
            _pathClient=null; _pathFaultedConnection=null; _pathAwaitingWorld=false; _selected=7; _authenticated=true; _inAdventure=true; _leaving=false; _cachedBusinessState=actor;
            _adventureMovement=movement; _adventureWorld=world; _travelState=travel;
            string hudBinding=$"{actor.CharacterId}:{actor.Generation}:{actor.GsMap}:{player.AppearanceId}:{player.Gender}";
            if(lastHudBinding!=hudBinding) { _ui.ShowAdventureWorld(actor); lastHudBinding=hudBinding; }
            else { _ui.UpdateAdventureWorld(actor,movement); _ui.UpdateAdventurePlayer(player); }
            _adventure.Apply(actor,movement,_authenticationGeneration,"initial"); _adventure.ApplyWorld(world);
            if (_adventure.Player is { } fresh && _adventure.Map is { } freshMap)
            {
                fresh.ClearPredictedMotion(); fresh.ConfigureSnapshotMotion(4);
                fresh.UpdateState(freshMap.RenderActorPosition(movement.Position),false,false,true);
                fresh.SetSourceHeading(180);
            }
        }
        Reset(); var deadline=DateTime.UtcNow.AddSeconds(120);
        while (_adventure.Phase=="loading") { if(DateTime.UtcNow>deadline) throw new TimeoutException("native_view_load"); await Frame(); }
        _adventure.ApplyWorld(world); Check(_adventure.ReadyFor(movement,_authenticationGeneration,"initial"),"real_native_view_ready");
        var shown=_adventure.Player!; shown.SetProcess(false);
        Check(shown.NativePresentation && shown.SourceMeshCount>0,"real_native_male_mesh");
        int Plays() => _adventure.NpcAudioForQa?.NpcInteractionPlayCount ?? 0;
        Reset(); float before=shown.NpcHeadingForQa; int plays=Plays();
        ApproachStarterNpc("yesou"); var stateRequest=await Read(); Check(stateRequest.Opcode==StarterStoryOp.StateRequest && shown.NpcHeadingForQa==before,"nearby_click_state_read_does_not_face_yet");
        Check(Plays()==plays,"state_prefetch_has_no_click_sound");
        HandleStarterStoryPacket(new(StarterStoryOp.Reply,WireJson.Encode(Reply(StarterStoryOp.StateRequest,stateRequest.Json<Versioned>().RequestId))));
        Check(Plays()==plays+1,"fresh_open_plays_one_original_sound_before_reply");
        var open=await Read(); Check(open.Opcode==StarterStoryOp.Open && Angle(shown,-Mathf.Pi/2),"new_open_dispatch_faces_immediately_before_open_reply");
        shown._Process(1d/60); Check(Angle(shown,-Mathf.Pi/2),"legacy_idle_does_not_undo_interaction");
        await Capture("male-immediate-npc-facing");
        shown.SetSourceHeading(45); before=shown.NpcHeadingForQa;
        HandleStarterStoryPacket(new(StarterStoryOp.Reply,WireJson.Encode(Reply(StarterStoryOp.StateRequest,stateRequest.Json<Versioned>().RequestId))));
        Check(shown.NpcHeadingForQa==before,"duplicate_state_reply_never_refaces");
        Check(Plays()==plays+1,"duplicate_state_reply_is_silent");
        var rejected=Reply(StarterStoryOp.Open,open.Json<Versioned>().RequestId,false);
        HandleStarterStoryPacket(new(StarterStoryOp.Reply,WireJson.Encode(rejected)));
        Check(shown.NpcHeadingForQa==before,"rejected_open_reply_never_refaces_or_undoes_prior_click");
        HandleStarterStoryPacket(new(StarterStoryOp.Reply,WireJson.Encode(rejected))); Check(shown.NpcHeadingForQa==before,"duplicate_open_reply_never_refaces");
        Check(Plays()==plays+1,"rejected_and_duplicate_open_replies_are_silent");
        Reset(); plays=Plays(); ApproachStarterNpc("yesou"); stateRequest=await Read(); CloseStarterStory(false); before=shown.NpcHeadingForQa;
        HandleStarterStoryPacket(new(StarterStoryOp.Reply,WireJson.Encode(Reply(StarterStoryOp.StateRequest,stateRequest.Json<Versioned>().RequestId))));
        await Task.Delay(30); Check(peer.Available==0 && shown.NpcHeadingForQa==before,"cancelled_state_has_no_open_and_no_facing");
        Check(Plays()==plays,"cancelled_prefetch_is_silent");
        Reset(); plays=Plays(); _npcApproach=new("weapons",7,1,_adventureEpoch,_connectionGeneration,_authenticationGeneration,session,100,10025,4,weapons.Position);
        ProcessNpcApproach(); stateRequest=await Read(); Check(stateRequest.Opcode==StarterStoryOp.StateRequest,"arrival_requests_fresh_state_only");
        HandleStarterStoryPacket(new(StarterStoryOp.Reply,WireJson.Encode(Reply(StarterStoryOp.StateRequest,stateRequest.Json<Versioned>().RequestId))));
        open=await Read(); Check(open.Opcode==StarterStoryOp.Open && Angle(shown,0),"arrival_open_faces_current_target_once");
        ProcessNpcApproach(); await Task.Delay(30); Check(peer.Available==0,"arrival_does_not_repeat_dispatch");
        Check(Plays()==plays+1,"automatic_arrival_dispatch_plays_once");
        foreach (var (name,change) in new (string,Action)[] {
            ("not_implemented",()=>_adventureWorld=world with { Npcs=[yesou with { InteractionImplemented=false },weapons,guide] }),
            ("no_contact",()=>_adventureWorld=world with { Npcs=[yesou with { CanContact=false },weapons,guide] }),
            ("dead_authority",()=>_cachedBusinessState=actor with { Adventure=player with { Hp=0 } }),
            ("dead_world",()=>_adventureWorld=world with { Self=player with { Hp=0 } }),
            ("stale_world_revision",()=>_adventureWorld=world with { Movement=movement with { PositionRevision=7 } }),
            ("wrong_character",()=>_selected=8),("wrong_generation",()=>_cachedBusinessState=actor with { Generation=2 }),
            ("wrong_map",()=>_adventureMovement=movement with { GsMap=204,ClientMap=10007 }),
            ("moving",()=>_adventureMovement=movement with { Moving=true }),("unsaved",()=>_adventureMovement=movement with { Saved=false }),
            ("pending_move",()=>_pendingAdventureMovement=new("move",AdventureMovementOp.Move,_adventureEpoch,7,1,session)),
            ("pending_skill",()=>_pendingActiveSkill=new("skill",ActiveSkillOp.Cast,0,7,1,session,0,0,0,0,0,35)),
            ("wrong_map_epoch",()=>_travelState=travel with { MapEpoch=new('c',64) }),
            ("wrong_authentication",()=>_authenticationGeneration++),
            ("fatal_connection",()=>_pathFaultedConnection=_connection) })
        {
            Reset(); long auth=_authenticationGeneration; before=shown.NpcHeadingForQa; plays=Plays(); change(); FaceDispatchedNpc("yesou");
            Check(shown.NpcHeadingForQa==before,"guard_"+name); Check(Plays()==plays,"sound_guard_"+name); _authenticationGeneration=auth;
        }
        Reset(); plays=Plays(); ApproachStarterNpc("yesou"); stateRequest=await Read();
        HandleStarterStoryPacket(new(StarterStoryOp.Reply,WireJson.Encode(Reply(StarterStoryOp.StateRequest,stateRequest.Json<Versioned>().RequestId,false))));
        Check(Plays()==plays,"rejected_prefetch_is_silent");
        Reset(); plays=Plays(); _leaving=true; FaceDispatchedNpc("yesou"); _leaving=false;
        Check(Plays()==plays,"leaving_context_is_silent"); FaceDispatchedNpc("unknown"); Check(Plays()==plays,"unknown_npc_is_silent");
        var audio=_adventure.NpcAudioForQa!;
        Check(audio.EffectsOnly && audio.GetChildren().OfType<AudioStreamPlayer>().Count()==1 && !audio.GetChildren().Any(n=>n.Name=="SourceMusic"),"one_effects_only_owner_no_legacy_bgm");
        audio.ToggleMute(); Reset(); FaceDispatchedNpc("yesou"); Check(Plays()==plays && audio.Muted,"mute_survives_fresh_dispatch");
        audio.ToggleMute(); FaceDispatchedNpc("yesou"); Check(Plays()==++plays,"unmute_allows_next_fresh_dispatch");
        shown.Action("attack",.5); FaceDispatchedNpc("yesou"); Check(Plays()==plays,"direction_action_lock_is_silent_new_boundary"); shown._Process(.6);
        Reset(); shown.Position=_adventure.NpcTargetForQa("yesou")!.Position; before=shown.NpcHeadingForQa;
        FaceDispatchedNpc("yesou"); Check(Plays()==++plays && shown.NpcHeadingForQa==before,"valid_zero_direction_click_still_has_audio");
        Reset(); _travelState=travel with { Enabled=true,Phase="ready" };
        SendFactionTravel(FactionTravelOp.Open,new FactionTravelOpenRequest { NpcKey=guide.Key,Generation=1,ExpectedPlayerRevision=9,MovementSession=session });
        var travelOpen=await Read(); Check(travelOpen.Opcode==FactionTravelOp.Open && Plays()==++plays,"travel_fresh_open_has_audio");
        _pendingTravel=_pendingTravel! with { Sent=unchecked(Time.GetTicksMsec()-5000) }; ProcessFactionTravel(); var retry=await Read();
        Check(retry.Json<Versioned>().RequestId==travelOpen.Json<Versioned>().RequestId && Plays()==plays,"same_request_travel_retry_is_silent");
        Reset(); await RunNpcInteractionAudioLifeIngress(peer,Check); Reset();
        FaceDispatchedNpc("yesou"); var liveSound=audio.GetChildren().OfType<AudioStreamPlayer>().Single();
        Check(liveSound.Playing,"real_player_is_playing_on_dispatch");
        _adventure.Clear(false); Check(!liveSound.Playing,"map_clear_stops_audio_synchronously");
        audio.ToggleMute(); Reset(); deadline=DateTime.UtcNow.AddSeconds(120);
        while(_adventure.Phase=="loading") { if(DateTime.UtcNow>deadline)throw new TimeoutException("audio_reload"); await Frame(); }
        _adventure.ApplyWorld(world); plays=Plays(); FaceDispatchedNpc("yesou");
        Check(ReferenceEquals(audio,_adventure.NpcAudioForQa) && audio.Muted && Plays()==plays,"map_reload_reuses_owner_and_keeps_mute");
        Check(_adventure.GetChildren().OfType<GameAudio>().Count()==1,"map_reload_does_not_accumulate_audio_owners");
        audio.ToggleMute(); FaceDispatchedNpc("yesou"); Check(Plays()==plays+1,"new_map_valid_click_plays");
        RetireConnection(); Check(!liveSound.Playing,"connection_retirement_stops_audio_immediately");
        Check(_adventure.GetChildren().OfType<GameAudio>().Count()==1,"disconnect_retains_one_owner_without_recreating");
        File.WriteAllText(Path.Combine(output,"native-report.json"),JsonSerializer.Serialize(new {passed=true,count=labels.Count,checks=labels,
            scope="controlled authoritative fixtures, actual outgoing and life-ingress TCP, native source actors/map, real Godot decoder/player; no real Host transaction or audible device claim"},new JsonSerializerOptions{WriteIndented=true}));
    }
}

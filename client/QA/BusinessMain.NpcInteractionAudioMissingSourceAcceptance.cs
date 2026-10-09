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
    internal async Task RunNpcInteractionAudioMissingSourceAcceptance()
    {
        var labels = new List<string>();
        string output = OS.GetEnvironment("NPC_AUDIO_OUTPUT"); Directory.CreateDirectory(output);
        void Check(bool ok, string label) { if (!ok) throw new InvalidOperationException(label); labels.Add(label); GD.Print("PASS NPC_AUDIO " + label); }
        bool Angle(ActorView actor, float wanted) => Math.Abs(Mathf.AngleDifference(actor.NpcHeadingForQa, wanted)) < .0001;
        async Task Frame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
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
        Check(Plays()==plays,"missing_audio_never_plays_or_substitutes");
        var open=await Read(); Check(open.Opcode==StarterStoryOp.Open && Angle(shown,-Mathf.Pi/2),"new_open_dispatch_faces_immediately_before_open_reply");
        Check(_adventure.NpcAudioForQa?.NpcInteractionDiagnostic=="source_missing","missing_exact_resource_reported");
        Check(_pendingStarterStory?.Opcode==StarterStoryOp.Open,"missing_audio_keeps_real_open_pending");
        File.WriteAllText(Path.Combine(output,"missing-native-report.json"),JsonSerializer.Serialize(new{passed=true,count=labels.Count,checks=labels},new JsonSerializerOptions{WriteIndented=true}));
    }
}

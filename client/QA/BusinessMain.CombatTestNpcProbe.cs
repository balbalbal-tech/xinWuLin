using Godot;
using Jianxia2.Client.QA;
using Jianxia2.Client.UI;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private TcpListener? _combatProbeListener;private TcpClient? _combatProbePeer;private readonly List<string> _combatProbeChecks=[];
    private void ProbeCheck(bool ok,string label){if(!ok)throw new InvalidOperationException(label);_combatProbeChecks.Add(label);GD.Print("CHECK "+label);}
    private async Task ProbeFrames(int n){for(int i=0;i<n;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private static CombatTestState ProbeState()=>new(){CharacterId=7,Generation=2,ActorRevision=3,PlayerRevision=4,Revision=0,Enabled=true,Level=1,Hp=100,MaxHp=100,
        Map=100,SkillPageCount=1,SkillCatalogSha256=new string('a',64),LearnedSkillsSha256=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Array.Empty<byte>())).ToLowerInvariant(),ItemCatalogSha256=new string('c',64),
        InventoryFreeCells=64,InventoryMaximumWeight=1000,MenuToken=new string('d',32),MenuExpiresUnixMs=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()+30000,
        Menu=CombatTestEnvelope.TownActions.Select(x=>new CombatTestMenuOption(x,x,true)).ToArray()};
    private void ProbeOwner()
    {
        CombatTestLegacySkillSync = true; // Explicit legacy synthetic paging fixture.
        _authenticated=true;_inAdventure=true;_combatTestMode=true;_leaving=false;_selected=7;_connectionGeneration=1;_authenticationGeneration=1;
        var profile=AdventureMapProfiles.Quanzhou;
        var self=new AdventurePlayerSummary{CharacterId=7,CharacterGeneration=2,Revision=4,AppearanceId=1011,Gender="male",Hp=100,MaxHp=100,
            PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1,PolicySha256=new string('e',64)};
        _cachedBusinessState=new(){CharacterId=7,Generation=2,Revision=3,Name="NEW合成协议验收",Level=1,GsMap=100,Adventure=self};
        _adventureMovement=new(){CharacterId=7,CharacterGeneration=2,PositionRevision=4,Session=new string('f',32),GsMap=100,ClientMap=10025,
            PolicyId=profile.Policy,PolicyVersion=profile.Version,NavigationSha256=profile.NavigationHash,XQ16=1607L*65536,YQ16=2970L*65536,
            Position=new((float)profile.AnchorX,0,(float)profile.AnchorZ),Destination=new((float)profile.AnchorX,0,(float)profile.AnchorZ),Saved=true,Speed=4};
        _adventureWorld=new(){CharacterId=7,CharacterGeneration=2,Sequence=1,GsMap=100,ClientMap=10025,PolicyId=profile.Policy,PolicyVersion=profile.Version,
            NavigationSha256=profile.NavigationHash,MapName=profile.Name,Saved=true,CombatTestPolicy=CombatTestContract.Policy,Self=self,Movement=_adventureMovement,
            Npcs=[new(CombatTestContract.NpcKey,"战斗测试员","npc_10094",new(76,0,79),180,true,true)]};
        // Disabled travel is a synthetic control fixture. This does not claim
        // native Ready, real server selection or a tested scene resource load.
        _travelState=new(){CharacterId=7,Generation=2,Saved=true,Enabled=false,Phase="disabled",GsMap=100,ClientMap=10025,MovementSession=_adventureMovement.Session,
            ProfileId=profile.Policy,ProfileRevision=profile.Version,NavigationSha256=profile.NavigationHash,ActorRevision=3,PlayerRevision=4,ProfileSemanticSha256=FactionTravelContract.QuanzhouSemanticSha256};
        _combatTestState=ProbeState();_combatTestStateSession=_adventureMovement.Session;_combatTestStateMapEpoch=_travelState.MapEpoch;_combatTestStateViewEpoch=_adventure.LoadEpoch;_combatTestSaved=true;
    }
    private async Task<Packet> ProbeRead()
    {
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(4));
        return await FrameCodec.ReadAsync(_combatProbePeer!.GetStream(),timeout.Token)??throw new InvalidOperationException("probe_peer_closed");
    }
    private void ProbeDeliver(CombatTestReply reply)=>Handle(new Packet(CombatTestOp.Reply,WireJson.Encode(reply)));
    internal async Task RunCombatTestNpcRebuildProbe()
    {
        string output=OS.GetEnvironment("COMBAT_TEST_NPC_OUTPUT");int exit=1;string? error=null;object? producer=null;
        try
        {
            if(string.IsNullOrWhiteSpace(output))throw new InvalidOperationException("output_required");Directory.CreateDirectory(output);
            GetTree().Root.Size=new(1440,900);GetTree().Root.ContentScaleSize=new(1440,900);
            producer=CombatTestRuntimeProducer.Capture(typeof(BusinessMain).Assembly);
            _ui=new CombatTestNpcUiFixture();AddChild(_ui);_station=new StationView();AddChild(_station);_adventure=new AdventureView();AddChild(_adventure);
            InitializeCombatTest();ProbeOwner();await ProbeFrames(2);
            _combatProbeListener=new TcpListener(IPAddress.Loopback,0);_combatProbeListener.Start(1);
            var accept=_combatProbeListener.AcceptTcpClientAsync();ProbeCheck(await _connection.ConnectAsync("127.0.0.1",((IPEndPoint)_combatProbeListener.LocalEndpoint).Port),"real_loopback_connection_for_synthetic_protocol_fixture");
            _combatProbePeer=await accept;
            ProbeCheck(CombatTestSnapshotCurrent(out _),"fresh_snapshot_covers_all_admitted_watermarks");
            _adventureMovement=_adventureMovement! with{PositionRevision=5};ProbeCheck(!CombatTestSnapshotCurrent(out _),"new_movement_watermark_retires_old_snapshot");
            ProbeCheck(!SendCombatTestAction(new(){Action="level-60"}),"stale_last_gate_sends_no_command");_adventureMovement=_adventureMovement with{PositionRevision=4};
            _cachedBusinessState=_cachedBusinessState! with{Revision=4};ProbeCheck(!CombatTestSnapshotCurrent(out _),"new_actor_watermark_retires_old_snapshot");_cachedBusinessState=_cachedBusinessState with{Revision=3};
            RequestCombatTestState();var packet=await ProbeRead();var query=packet.Json<CombatTestStateRequest>();
            ProbeCheck(packet.Opcode==CombatTestOp.StateRequest&&_pendingCombatTest==query.RequestId,"production_dispatch_binds_exact_query");
            var good=new CombatTestReply{RequestId=query.RequestId,RequestOpcode=packet.Opcode,Accepted=true,Saved=true,State=ProbeState()};
            ProbeDeliver(good with{RequestId=new string('8',32)});ProbeCheck(_pendingCombatTest==query.RequestId,"unmatched_rpc_cannot_retire_pending");
            ProbeDeliver(good with{State=good.State! with{CharacterId=8}});ProbeCheck(_pendingCombatTest==query.RequestId,"wrong_owner_cannot_retire_pending");
            ProbeDeliver(good with{State=good.State! with{Generation=3}});ProbeCheck(_pendingCombatTest==query.RequestId,"wrong_generation_cannot_retire_pending");
            var wrongPage=ProbeState() with{LearnedSkillCount=49,SkillPageCount=2,SkillPage=1,Skills=[new(){SkillId=49,Name="page-one",Level=1,MaxLevel=1}]};
            ProbeDeliver(good with{State=wrongPage});ProbeCheck(_pendingCombatTest==query.RequestId,"wrong_skill_page_cannot_retire_or_apply_query");
            var wrongMap=ProbeState() with{Map=105,Menu=[new("travel-return","return",true),new("reset-monsters","reset",true)],Combat=new(){GsMap=105,ClientMap=10008,
                Epoch=new string('3',32),RulesSha256=new string('4',64),SourceCatalogSha256=new string('5',64),Monsters=Enumerable.Range(0,5).Select(i=>new CombatTestMonsterSnapshot{EntityId=105001+i,Generation=1,Revision=1,Name="synthetic",TemplateKey="synthetic",SourceKey="sort"+i,ModelResource="monster_10025",Hp=1,MaxHp=1}).ToArray()}};
            ProbeCheck(CombatTestEnvelope.Valid(wrongMap),"wrong_map_negative_control_is_otherwise_well_shaped");
            ProbeDeliver(good with{State=wrongMap});ProbeCheck(_pendingCombatTest==query.RequestId&&_combatTestState?.Map==100,"wrong_map_cannot_retire_or_apply_query");
            _authenticationGeneration=2;ProbeDeliver(good);ProbeCheck(_pendingCombatTest==query.RequestId,"old_auth_generation_cannot_apply");_authenticationGeneration=1;
            _adventureMovement=_adventureMovement! with{Session=new string('9',32)};ProbeDeliver(good);ProbeCheck(_pendingCombatTest==query.RequestId,"old_movement_session_cannot_apply");_adventureMovement=_adventureMovement with{Session=new string('f',32)};
            ProbeDeliver(good with{Saved=false});ProbeCheck(_authenticated&&_pendingCombatTest is null&&!_combatTestSaved,"unsaved_read_suspends_without_disconnect");
            RequestCombatTestState();packet=await ProbeRead();query=packet.Json<CombatTestStateRequest>();ProbeDeliver(good with{RequestId=query.RequestId});
            ProbeCheck(_combatTestSaved&&CombatTestSnapshotCurrent(out _),"later_saved_read_restores_canonical_snapshot");
            _combatTestNpcWanted=true;_combatTestNpcNavigation=_ui.CombatTestNavigationRevision;
            DispatchCombatTest(CombatTestOp.Open,new CombatTestOpenRequest{MovementSession=_adventureMovement.Session});packet=await ProbeRead();var open=packet.Json<CombatTestOpenRequest>();
            _ui.CombatTestNpcProbeOtherNavigation();ProbeDeliver(good with{RequestId=open.RequestId,RequestOpcode=CombatTestOp.Open});
            ProbeCheck(!_ui.CombatTestNpcOpen&&_combatTestSaved&&_pendingCombatTest is null,"late_open_after_modal_navigation_updates_state_without_reopening");_ui.CloseModal();
            _combatTestNpcWanted=true;_combatTestNpcNavigation=_ui.CombatTestNavigationRevision;
            DispatchCombatTest(CombatTestOp.Open,new CombatTestOpenRequest{MovementSession=_adventureMovement.Session});packet=await ProbeRead();open=packet.Json<CombatTestOpenRequest>();
            CancelCombatTestNpc();ProbeCheck(_pendingCombatTest==open.RequestId,"cancelled_open_keeps_read_owner_until_terminal");
            ProbeDeliver(good with{RequestId=open.RequestId,RequestOpcode=CombatTestOp.Open});ProbeCheck(!_ui.CombatTestNpcOpen&&_pendingCombatTest is null,"late_open_after_new_world_intent_does_not_reopen");
            _combatTestNpcWanted=true;_combatTestNpcNavigation=_ui.CombatTestNavigationRevision;
            DispatchCombatTest(CombatTestOp.Open,new CombatTestOpenRequest{MovementSession=_adventureMovement.Session});packet=await ProbeRead();open=packet.Json<CombatTestOpenRequest>();
            ProbeDeliver(good with{RequestId=open.RequestId,RequestOpcode=CombatTestOp.Open});await ProbeFrames(2);
            ProbeCheck(_ui.CombatTestNpcOpen,"matched_open_builds_original_npc_panel");
            var panel=_ui.CombatTestNpcProbePanel;ProbeCheck(panel?.SourcePath=="Assets/Resources/NpcMainWindow.prefab","original_npc_prefab_identity");
            ProbeCheck(CombatTestEnvelope.TownActions.All(a=>_ui.CombatTestNpcProbeButtons(a).Length>0),"five_independent_original_option_widgets");
            ProbeCheck(_ui.CombatTestNpcProbeButtons("travel-out").All(b=>!b.Disabled),"finite_105_client_profile_enables_explicit_fifth_option");
            _ui.ShowCombatTestNpcMenu(_combatTestState!,"NEW合成协议验收");ProbeCheck(ReferenceEquals(panel,_ui.CombatTestNpcProbePanel),"same_owner_poll_does_not_rebuild_private_atlas");
            int intents=0;_ui.CombatTestNpcActionRequested+=(_,_)=>intents++;
            var aliases=_ui.CombatTestNpcProbeButtons("level-60");foreach(var button in aliases)button.EmitSignal(Button.SignalName.Pressed);
            packet=await ProbeRead();var command=packet.Json<CombatTestActionRequest>();
            ProbeCheck(packet.Opcode==CombatTestOp.Command&&command.Action=="level-60"&&intents==1,"all_original_alias_signals_produce_one_pending_intent");
            ProbeCheck(command.ExpectedActorRevision==3&&command.ExpectedPlayerRevision==4&&command.ExpectedTestRevision==0&&command.OperationId.Length==32,"command_carries_canonical_cas_and_single_nonce");
            CancelCombatTestNpc();ProbeCheck(_pendingCombatTest==command.RequestId&&CombatTestMutationPending,"closing_menu_cannot_retire_pending_command");
            ProbeDeliver(good with{RequestId=command.RequestId,RequestOpcode=CombatTestOp.Command,State=ProbeState() with{ActorRevision=4,PlayerRevision=5,Revision=1,Level=60}});
            ProbeCheck(_pendingCombatTest is null&&_combatTestState?.Level==60&&_combatTestSaved&&!_ui.CombatTestNpcOpen,"saved_command_is_applied_after_menu_closed_without_popup");
            ProbeCheck(_combatTestIntentResolved==false,"saved_terminal_resolution_delivered_once_to_additional_hook");
            _combatTestState=ProbeState();_combatTestSaved=true;_ui.ShowCombatTestNpcMenu(_combatTestState!,"NEW合成协议验收");var oldButton=_ui.CombatTestNpcProbeButtons("level-60")[0];
            _ui.CombatTestNpcProbeOtherNavigation();oldButton.EmitSignal(Button.SignalName.Pressed);ProbeCheck(intents==1,"old_widget_callback_cannot_own_new_modal");
            _ui.CloseModal();_ui.ResetCombatTestNpcMenu();await ProbeFrames(3);
            exit=0;
        }
        catch(Exception e){error=e.GetType().Name+":"+e.Message;GD.PushError(error);}
        finally
        {
            FinishCombatTestNpcRebuildProbe();
            if(!string.IsNullOrWhiteSpace(output))File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{status=exit==0?"PASS":"FAIL",checks=_combatProbeChecks.Count,assertions=_combatProbeChecks,error,producer,syntheticOwner=true,syntheticWire=true,realTcpLoopback=true,realHost=false,nativeReady=false,rendered=false},new JsonSerializerOptions{WriteIndented=true}));
            GD.Print("COMBAT_TEST_NPC_REBUILD "+(exit==0?"PASS":"FAIL")+" checks="+_combatProbeChecks.Count);GetTree().Quit(exit);
        }
    }
    internal void FinishCombatTestNpcRebuildProbe(){_connection.Dispose();_combatProbePeer?.Dispose();_combatProbePeer=null;_combatProbeListener?.Stop();_combatProbeListener=null;}
}

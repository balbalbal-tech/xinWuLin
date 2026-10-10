using Godot;
using Jianxia2.Client.QA;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // Reuse the B probe's synthetic owner and bounded loopback transport helpers.
    // There is no authenticated Host or native scene in this recovery fixture.
    private CombatTestState RecoveryFieldOwner()
    {
        ProbeOwner();var profile=AdventureMapProfiles.CombatTest;string mapEpoch=new('a',64);
        var self=_cachedBusinessState!.Adventure! with{Revision=7,Hp=0,MaxHp=3000};
        _cachedBusinessState=_cachedBusinessState with{GsMap=105,Level=60,Revision=6,Adventure=self};
        _adventureMovement=_adventureMovement! with{GsMap=105,ClientMap=10008,PositionRevision=7,
            PolicyId=profile.Policy,PolicyVersion=profile.Version,NavigationSha256=profile.NavigationHash,
            XQ16=1000L*65536,YQ16=1000L*65536,Position=new((float)profile.AnchorX,0,(float)profile.AnchorZ),Destination=new((float)profile.AnchorX,0,(float)profile.AnchorZ)};
        _adventureWorld=_adventureWorld! with{GsMap=105,ClientMap=10008,PolicyId=profile.Policy,PolicyVersion=profile.Version,
            NavigationSha256=profile.NavigationHash,MapName=profile.Name,Self=self,Movement=_adventureMovement,Npcs=[]};
        _travelState=_travelState! with{Enabled=true,Phase="loading",GsMap=105,ClientMap=10008,MapEpoch=mapEpoch,
            ProfileId=profile.Policy,ProfileRevision=profile.Version,NavigationSha256=profile.NavigationHash,
            ActorRevision=6,PlayerRevision=7,MapLoadToken=new string('f',64),ProfileSemanticSha256=AdventureMapProfiles.CombatTestSemanticSha256,LastReceiptSha256=mapEpoch};
        string[] names=["小白兔","小灰兔","小黑兔","无赖","小野猪"];
        var state=ProbeState() with{Map=105,ActorRevision=6,PlayerRevision=7,Revision=5,Level=60,Hp=0,MaxHp=3000,
            MaxMana=70,Mana=0,MaxStamina=100,Stamina=0,MenuToken="",MenuExpiresUnixMs=0,
            LearnedSkillsSha256=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Array.Empty<byte>())).ToLowerInvariant(),
            Menu=[new("travel-return","return",true),new("reset-monsters","reset",false)],
            Combat=new(){GsMap=105,ClientMap=10008,Epoch=new string('b',32),RulesSha256=new string('c',64),SourceCatalogSha256=new string('d',64),
                Monsters=names.Select((name,i)=>new CombatTestMonsterSnapshot{EntityId=105001+i,Generation=1,Revision=1,TemplateKey=name,SourceKey="sort"+i,
                    Name=name,ModelResource=CombatTestMonsterProjection.ModelForTemplate(name)!,Hp=100,MaxHp=100,Level=2}).ToArray()}};
        _combatTestState=state;_combatTestStateSession=_adventureMovement.Session;_combatTestStateMapEpoch=mapEpoch;_combatTestStateViewEpoch=_adventure.LoadEpoch;_combatTestSaved=true;
        _ui.ShowAdventureWorld(_cachedBusinessState);return state;
    }
    private async Task RecoveryConnect()
    {
        _combatProbePeer?.Dispose();var accepting=_combatProbeListener!.AcceptTcpClientAsync();
        ProbeCheck(await _connection.ConnectAsync("127.0.0.1",((IPEndPoint)_combatProbeListener.LocalEndpoint).Port),"recovery_actual_outbound_loopback_connected");
        _combatProbePeer=await accepting;
    }
    internal async Task RunCombatTestRecoveryProbe()
    {
        string output=OS.GetEnvironment("COMBAT_TEST_RECOVERY_OUTPUT");int exit=1;string? error=null;object? producer=null;
        try
        {
            if(string.IsNullOrWhiteSpace(output))throw new InvalidOperationException("output_required");Directory.CreateDirectory(output);
            producer=CombatTestRuntimeProducer.Capture(typeof(BusinessMain).Assembly);
            _ui=new CombatTestNpcUiFixture();AddChild(_ui);_station=new StationView();AddChild(_station);_adventure=new AdventureView();AddChild(_adventure);
            InitializeCombatTest();var field=RecoveryFieldOwner();await ProbeFrames(2);
            _combatProbeListener=new TcpListener(IPAddress.Loopback,0);_combatProbeListener.Start(1);await RecoveryConnect();
            ProbeCheck(CombatTestEnvelope.Valid(field),"recovery_synthetic_field_is_well_shaped");
            ProbeCheck(FactionTravelEnvelope.StateValid(_travelState!),"recovery_synthetic_travel_passes_full_production_decoder");
            ProbeCheck(!AdventureGameplayReady&&!_adventure.IsReady,"recovery_does_not_claim_native_ready");
            ProbeCheck(CanReturnCombatTest(out _)&&field.Hp==0,"dead_loading_owner_can_request_server_return");
            ProbeCheck(!CanCastCombatTestSkill(35,1,out _),"dead_loading_owner_cannot_cast");
            RequestCombatTestState();var query=(await ProbeRead()).Json<CombatTestStateRequest>();var captured=_combatTestRequest!;
            ProbeCheck(captured.MapEpoch==_travelState!.MapEpoch&&captured.ViewEpoch==_adventure.LoadEpoch&&ReferenceEquals(captured.Movement,_adventureMovement),"read_captures_exact_map_view_and_immutable_movement");
            var reply=new CombatTestReply{RequestId=query.RequestId,RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,State=field};
            _travelState=_travelState with{MapEpoch=new string('e',64)};ProbeDeliver(reply);
            ProbeCheck(_pendingCombatTest==query.RequestId,"old_map_epoch_reply_cannot_retire_pending");_travelState=_travelState with{MapEpoch=captured.MapEpoch};
            _adventure.Clear(false);ProbeDeliver(reply);
            ProbeCheck(_pendingCombatTest is null&&_combatTestSaved&&_combatTestStateViewEpoch==captured.ViewEpoch&&_combatTestStateViewEpoch!=_adventure.LoadEpoch,
                "scene_retry_late_read_keeps_captured_view_epoch_instead_of_relabelling");
            ProbeCheck(CanReturnCombatTest(out _)&&!_adventure.CombatTestActorsReady,"late_saved_read_keeps_recovery_without_publishing_retired_native_scene");
            RequestCombatTestState();query=(await ProbeRead()).Json<CombatTestStateRequest>();
            reply=reply with{RequestId=query.RequestId};
            ReturnCombatTestToTown();var packet=await ProbeRead();var command=packet.Json<CombatTestActionRequest>();
            ProbeCheck(packet.Opcode==CombatTestOp.Command&&command.Action=="travel-return"&&command.TargetMap==100,"explicit_return_retires_only_read_and_sends_command");
            ProbeCheck(command.ExpectedActorRevision==6&&command.ExpectedPlayerRevision==7&&command.ExpectedTestRevision==5&&command.OperationId.Length==32&&command.MenuToken==""&&command.CombatEpoch=="","dead_return_uses_canonical_cas_nonce_and_no_unused_fields");
            ProbeDeliver(reply);ProbeCheck(_pendingCombatTest==command.RequestId,"late_cancelled_read_cannot_retire_return_command");
            ReturnCombatTestToTown();await ProbeFrames(2);ProbeCheck(_combatProbePeer!.Available==0&&_pendingCombatTest==command.RequestId,"second_return_does_not_replace_or_resend_pending_command");
            // The earlier accepted reply crossed WireJson; its admitted state is
            // a decoded instance, not the original local fixture object.
            var admittedBeforeWrongDestination=_combatTestState!;
            string? pendingBeforeWrongDestination=_pendingCombatTest;
            var watermarksBeforeWrongDestination=(admittedBeforeWrongDestination.Map,admittedBeforeWrongDestination.ActorRevision,
                admittedBeforeWrongDestination.PlayerRevision,admittedBeforeWrongDestination.Revision);
            ProbeCheck(!ReferenceEquals(admittedBeforeWrongDestination,field)&&watermarksBeforeWrongDestination==(105,6L,7L,5L),
                "earlier_wire_reply_is_decoded_current_state_with_original_watermarks");
            ProbeDeliver(new(){RequestId=command.RequestId,RequestOpcode=CombatTestOp.Command,Accepted=true,Saved=true,State=field with{ActorRevision=7,PlayerRevision=8,Revision=6}});
            ProbeCheck(_pendingCombatTest==pendingBeforeWrongDestination&&pendingBeforeWrongDestination==command.RequestId&&
                ReferenceEquals(_combatTestState,admittedBeforeWrongDestination)&&
                (_combatTestState!.Map,_combatTestState.ActorRevision,_combatTestState.PlayerRevision,_combatTestState.Revision)==watermarksBeforeWrongDestination,
                "saved_travel_reply_still_on_departure_map_cannot_confirm_return");
            var town=ProbeState() with{ActorRevision=7,PlayerRevision=8,Revision=6,Level=60,Hp=3000,MaxHp=3000};
            ProbeDeliver(new(){RequestId=command.RequestId,RequestOpcode=CombatTestOp.Command,Accepted=true,Saved=false,State=town});
            ProbeCheck(!_authenticated&&_selected==0&&_pendingCombatTest is null&&_ui.Page=="login","accepted_unsaved_return_requires_new_login_reconciliation");
            field=RecoveryFieldOwner();await RecoveryConnect();
            ReturnCombatTestToTown();command=(await ProbeRead()).Json<CombatTestActionRequest>();
            await ToSignal(GetTree().CreateTimer(5.1),SceneTreeTimer.SignalName.Timeout);ProcessCombatTest();
            ProbeCheck(!_authenticated&&_selected==0&&_pendingCombatTest is null&&!_connection.Connected,
                "actual_five_second_unknown_command_timeout_requires_login_without_new_nonce_retry");
            field=RecoveryFieldOwner();await RecoveryConnect();
            _adventureMovement=_adventureMovement! with{PositionRevision=8};ReturnCombatTestToTown();await ProbeFrames(2);
            ProbeCheck(_pendingCombatTest is null&&_combatProbePeer!.Available==0,"new_movement_watermark_blocks_stale_return_before_send");_adventureMovement=_adventureMovement with{PositionRevision=7};
            ReturnCombatTestToTown();command=(await ProbeRead()).Json<CombatTestActionRequest>();
            ProbeDeliver(new(){RequestId=command.RequestId,RequestOpcode=CombatTestOp.Command,Accepted=true,Saved=true,State=town});
            packet=await ProbeRead();ProbeCheck(packet.Opcode==BusinessOp.StateRequest,"saved_return_requests_new_canonical_actor_instead_of_assigning_map");
            ProbeCheck(!_inAdventure&&_adventureMovement is null&&_combatTestState is null&&_cachedBusinessState?.GsMap==105,"saved_return_retires_old_geometry_without_local_map_fabrication");
            exit=0;
        }
        catch(Exception e){error=e.GetType().Name+":"+e.Message;GD.PushError(error);}
        finally
        {
            FinishCombatTestNpcRebuildProbe();
            if(!string.IsNullOrWhiteSpace(output))File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{status=exit==0?"PASS":"FAIL",checks=_combatProbeChecks.Count,assertions=_combatProbeChecks,error,producer,syntheticOwner=true,syntheticWire=true,realTcpLoopback=true,realHost=false,nativeReady=false,rendered=false},new JsonSerializerOptions{WriteIndented=true}));
            GD.Print("COMBAT_TEST_RECOVERY "+(exit==0?"PASS":"FAIL")+" checks="+_combatProbeChecks.Count);GetTree().Quit(exit);
        }
    }
}

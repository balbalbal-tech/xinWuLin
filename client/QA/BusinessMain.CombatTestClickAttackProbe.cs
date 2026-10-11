using Godot;
using Jianxia2.Client.QA;
using Jianxia2.Shared;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace Jianxia2.Client.Business;

// Synthetic admitted owner/observations, real production input/controller,
// original native map/models/UI and real outbound GameConnection frames.
// It neither runs a Host nor proves server acceptance, damage or screen pixels.
public partial class BusinessMain
{
    private readonly List<string> _attackChecks = [];
    private readonly ConcurrentQueue<(int Ordinal, Packet Packet)> _attackPackets = new();
    private readonly ConcurrentQueue<AttackFrameRecord> _attackFrameRecords = new();
    private sealed record AttackFrameRecord(int Ordinal, string Phase, ushort Opcode, int Bytes, string Sha256, string PrivatePayloadPath);
    private string _attackPhase="prepare";
    private int _attackCaseBaseline;
    private TcpListener? _attackListener;
    private TcpClient? _attackPeer;
    private CancellationTokenSource? _attackReadCancel;
    private Task? _attackReader;
    private string? _attackReaderError;
    private int _attackPhysicalDowns;
    private bool _attackDisposed, _attackNativeReady, _attackConnected;
    private int _attackTotalFrames, _attackTotalBytes;
    private static readonly Vec3 AttackArrival = new(43.047934f, 0, 50.666993f);
    private void AttackCheck(bool okay, string label)
    { if (!okay) throw new InvalidOperationException(label); _attackChecks.Add(label); GD.Print("PASS CLICK_ATTACK_CONTROLLER " + label); }
    private async Task AttackFrames(int count = 2)
    { for (int i = 0; i < count; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    private async Task AttackUntil(Func<bool> predicate, string phase)
    {
        long start = Stopwatch.GetTimestamp();
        while (!predicate())
        { if (_attackReaderError is not null || Stopwatch.GetElapsedTime(start).TotalSeconds >= 4) throw new InvalidOperationException(phase); await AttackFrames(1); }
    }
    private async Task AttackReadLoop()
    {
        try
        {
            while (!_attackReadCancel!.IsCancellationRequested)
            {
                var packet = await FrameCodec.ReadAsync(_attackPeer!.GetStream(), _attackReadCancel!.Token);
                if (packet is null) throw new IOException("outbound_peer_closed");
                int ordinal=Interlocked.Increment(ref _attackTotalFrames), bytes=Interlocked.Add(ref _attackTotalBytes,packet.Payload.Length);
                if(ordinal>128||bytes>1024*1024)throw new InvalidDataException("outbound_capture_bound_exceeded");
                // ReadLoop does no filesystem I/O. Retain immutable copies for
                // one batch write only after the real reader has stopped.
                packet=new Packet(packet.Opcode,packet.Payload.ToArray());
                string relative=$"private-outbound/frame-{ordinal:D6}.bin", capturedPhase=Volatile.Read(ref _attackPhase);
                _attackFrameRecords.Enqueue(new(ordinal,capturedPhase,packet.Opcode,packet.Payload.Length,
                    Convert.ToHexString(SHA256.HashData(packet.Payload)).ToLowerInvariant(),relative));
                _attackPackets.Enqueue((ordinal,packet));
                if(packet.Opcode is not (AdventureMovementOp.Move or AdventureMovementOp.StateRequest or AdventureOp.WorldRequest or BusinessOp.StateRequest or
                    BusinessOp.EventsRequest or CombatTestOp.StateRequest or CombatTestOp.Open or CombatTestOp.Command))throw new InvalidDataException("unexpected_outbound_opcode");
                if(packet.Opcode==CombatTestOp.Command && packet.Json<CombatTestActionRequest>().Action!="cast-skill")throw new InvalidDataException("unexpected_noncast_command");
            }
        }
        catch (OperationCanceledException) when (_attackReadCancel!.IsCancellationRequested) { }
        catch (Exception ex) { if (_attackReadCancel?.IsCancellationRequested != true) _attackReaderError = ex.GetType().Name; }
    }
    private Packet[] AttackMoves => _attackPackets.Where(p => p.Ordinal > _attackCaseBaseline && p.Packet.Opcode == AdventureMovementOp.Move).Select(p=>p.Packet).ToArray();
    private Packet[] AttackCommands => _attackPackets.Where(p => p.Ordinal > _attackCaseBaseline && p.Packet.Opcode == CombatTestOp.Command).Select(p=>p.Packet).ToArray();
    private async Task AttackCounts(int moves, int casts, string label)
    {
        await Task.Delay(80); await AttackFrames(2);
        AttackCheck(_attackReaderError is null && AttackMoves.Length == moves && AttackCommands.Length == casts, label);
        AttackCheck(AttackCommands.All(p => p.Json<CombatTestActionRequest>().Action == "cast-skill"), label + "_only_cast_commands");
    }
    private async Task AttackDown(Vector2 point)
    {
        AttackCheck(point.IsFinite() && GetViewport().GetVisibleRect().HasPoint(point), "pointer_inside_viewport");
        using var motion = new InputEventMouseMotion { Position = point, GlobalPosition = point };
        GetViewport().PushInput(motion, true); await AttackFrames(1);
        using var down = new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = true, ButtonMask = MouseButtonMask.Left };
        _attackPhysicalDowns++; GetViewport().PushInput(down, true); await AttackFrames(1);
        AttackCheck(_combatTestTargetPointerOwned, "actual_entity_down_owns_release");
    }
    private async Task AttackUp(Vector2 point)
    {
        using var up = new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = false };
        GetViewport().PushInput(up, true); await AttackFrames(2);
        AttackCheck(!_combatTestTargetPointerOwned, "actual_entity_release_ownership_consumed");
    }
    private async Task AttackClick(Vector2 point) { await AttackDown(point); await AttackUp(point); }
    private Vector2 AttackPoint(long id = 105001) => _adventure.CombatTestTargetScreenPoint(id) ?? throw new InvalidOperationException("real_mesh_bounds_missing");
    private static CombatTestState AttackSnapshot()
    {
        string[] names = ["小白兔", "小灰兔", "小黑兔", "无赖", "小野猪"];
        Vec3[] positions = [new(42.62778f,0,48.60556f),new(44.8125f,0,51.82084f),new(46.375f,0,53.30834f),new(39.5f,0,53.09f),new(40.29583f,0,47.15417f)];
        return new() { Enabled=true,CharacterId=7,Generation=2,Map=105,Revision=1,ActorRevision=3,PlayerRevision=4,
            Level=60,Hp=3000,MaxHp=3000,Mana=70,MaxMana=70,Stamina=100,MaxStamina=100,EquippedWeaponType=2,
            CombatManaCost=1,CombatStaminaCost=0,CombatCooldownMs=0,SkillPageCount=1,LearnedSkillCount=2,
            SkillCatalogSha256=new string('a',64),LearnedSkillsSha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("24:1\n78:1"))).ToLowerInvariant(),
            Skills=[new(){SkillId=24,Name="斩魔刀法",Faction=1,Route=2,Level=1,MaxLevel=1,Executable=true,ExecutionKind="test-proxy-single-impact",WeaponRequirement=8},
                new(){SkillId=78,Name="玉女剑法",Faction=7,Route=8,Level=1,MaxLevel=1,Executable=true,ExecutionKind="test-proxy-single-impact",WeaponRequirement=4}],
            Combat=new(){Epoch=new string('b',32),GsMap=105,ClientMap=10008,RulesSha256=new string('c',64),SourceCatalogSha256=new string('d',64),
                Monsters=names.Select((n,i)=>new CombatTestMonsterSnapshot{EntityId=105001+i,Generation=1,Revision=1,TemplateKey=n,SourceKey="sort"+i,Name=n,
                    ModelResource=CombatTestMonsterProjection.ModelForTemplate(n)!,Position=positions[i],Level=2,Hp=50,MaxHp=50}).ToArray()} };
    }
    private static AdventureMovementState AttackPosition(AdventureMovementState state, Vec3 point)
    {
        var map = AdventureMapProfiles.CombatTest;
        long x=(long)Math.Round((map.AnchorGsX+(point.X-map.AnchorX)/.32)*65536d), y=(long)Math.Round((map.AnchorGsY-(point.Z-map.AnchorZ)/.16)*65536d);
        Vec3 quantized=new((float)(map.AnchorX+.32*(x/65536d-map.AnchorGsX)),0,(float)(map.AnchorZ-.16*(y/65536d-map.AnchorGsY)));
        return state with { XQ16=x,YQ16=y,Position=quantized,Destination=quantized,Moving=false,Saved=true };
    }
    private void AttackInstallState(Vec3 position, bool fresh = false)
    {
        // Explicit fixture boundary only, never a production recovery or reply.
        CancelCombatTestClickAttack("synthetic_fixture_boundary");ClearCombatTestTargetInput();_combatTestTargetPointerOwned=false;
        _pending.Clear();_pendingCombatTest=null;_combatTestRequest=null;_pendingAdventureMovement=null;_adventureSequence=0;_adventureStopQueued=false;
        _ui.CloseModal();ResetCombatTestSkillUi();
        _authenticated=true;_inAdventure=true;_combatTestMode=true;_leaving=false;_selected=7;_connectionGeneration=1;_authenticationGeneration=1;
        var profile=AdventureMapProfiles.CombatTest;
        var self=new AdventurePlayerSummary{CharacterId=7,CharacterGeneration=2,Revision=4,AppearanceId=1011,Gender="male",Hp=3000,MaxHp=3000,
            PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1,PolicySha256=new string('e',64)};
        _cachedBusinessState=new(){CharacterId=7,Generation=2,Revision=3,Name="点击攻击合成验收",Level=60,GsMap=105,Adventure=self};
        _adventureMovement=AttackPosition(new(){CharacterId=7,CharacterGeneration=2,PositionRevision=4,Session=new string('f',32),GsMap=105,ClientMap=10008,
            PolicyId=profile.Policy,PolicyVersion=profile.Version,NavigationSha256=profile.NavigationHash,Speed=4},position);
        _travelState=new(){CharacterId=7,Generation=2,Saved=true,Enabled=true,Phase="ready",GsMap=105,ClientMap=10008,MovementSession=_adventureMovement.Session,
            MapEpoch="initial",ProfileId=profile.Policy,ProfileRevision=profile.Version,NavigationSha256=profile.NavigationHash,
            ActorRevision=3,PlayerRevision=4,ProfileSemanticSha256=AdventureMapProfiles.CombatTestSemanticSha256};
        _combatTestState=AttackSnapshot();_combatTestStateSession=_adventureMovement.Session;_combatTestStateMapEpoch="initial";_combatTestSaved=true;
        if(fresh)_adventure.QaBeginMonsterView(_adventureMovement,1,"initial");
        _combatTestStateViewEpoch=_adventure.LoadEpoch;
        AttackCheck(_adventure.ApplyCombatTest(_combatTestState,_adventureMovement,1,"initial",_adventure.LoadEpoch),"matching_synthetic_projection_admitted");
        if(fresh)_adventure.QaPublishMonsterGeometry();
        AttackWorld();
        _ui.ShowAdventureWorld(_cachedBusinessState);ObserveCombatTestSkillState(_combatTestState,true,false);
        AttackCheck(_ui.SkillUiProbeBook.Select(24,1)&&_ui.SkillUiProbeBook.Bind(0),"fixture_keeps_wrong_weapon_gs24_explicit_binding");
        _ui.RefreshCombatTestSkillsHud();
        AttackCheck(AdventureGameplayReady&&_adventure.CombatTestActorsReady&&_adventure.QaCombatActorReferences().Length==5,"actual_map_five_native_models_and_real_ready_gate");
        _attackNativeReady=true;
        AttackCheck(CombatTestSnapshotCurrent(out _)&&FindCombatTestLearnedSkill(78) is not null,"complete_current_learned_collection");
        _attackCaseBaseline=Volatile.Read(ref _attackTotalFrames); // History is append-only; a case advances only its view.
    }
    private void AttackWorld()
    {
        var movement=_adventureMovement!;var p=AdventureMapProfiles.CombatTest;
        _adventureWorld=new(){CharacterId=7,CharacterGeneration=2,Sequence=1,GsMap=105,ClientMap=10008,PolicyId=p.Policy,PolicyVersion=p.Version,
            NavigationSha256=p.NavigationHash,MapName=p.Name,Saved=true,CombatTestPolicy=CombatTestContract.Policy,Self=_cachedBusinessState!.Adventure!,Movement=movement};
        _adventure.Apply(_cachedBusinessState,movement,1,"initial");_adventure.ApplyWorld(_adventureWorld);
    }
    private void AttackMovementReply(AdventureMoveRequest sent, bool accepted, AdventureMovementState state, string code="")
    {
        var packet=new Packet(AdventureMovementOp.Reply,WireJson.Encode(new AdventureMovementReply{RequestId=sent.RequestId,RequestOpcode=AdventureMovementOp.Move,Accepted=accepted,Code=code,State=state}));
        AttackCheck(AdventureEnvelope.TryMovement(packet,out _),"synthetic_move_reply_passes_real_wire_shape");
        HandleAdventureMovementPacket(packet);
    }
    internal async Task RunCombatTestClickAttackProbe()
    {
        string output=OS.GetEnvironment("COMBAT_TEST_CLICK_ATTACK_OUTPUT");Exception? failure=null;object? producer=null;
        try
        {
            if(string.IsNullOrWhiteSpace(output))throw new InvalidOperationException("output_required");Directory.CreateDirectory(output);Directory.CreateDirectory(Path.Combine(output,"private-outbound"));
            GetTree().Root.Size=new(1280,800);GetTree().Root.ContentScaleSize=new(1280,800);
            producer=CombatTestRuntimeProducer.Capture(typeof(BusinessMain).Assembly);
            _ui=new SkillUiFixture();AddChild(_ui);_station=new StationView();AddChild(_station);_adventure=new AdventureView();AddChild(_adventure);InitializeCombatTest();
            _attackListener=new TcpListener(IPAddress.Loopback,0);_attackListener.Start(1);var accept=_attackListener.AcceptTcpClientAsync();
            AttackCheck(await _connection.ConnectAsync("127.0.0.1",((IPEndPoint)_attackListener.LocalEndpoint).Port),"real_game_connection_outbound_loopback");
            _attackConnected=true;_attackPeer=await accept;_attackReadCancel=new();_attackReader=AttackReadLoop();
            AttackInstallState(AttackArrival,true);await AttackFrames(3);
            _attackPhase="label-first-select";
            Vector2 label=_adventure.QaCombatTargetLabelPoint(105001)??throw new InvalidOperationException("real_label_bounds_missing");
            AttackCheck(_adventure.TryHitCombatTest(label,out var labelTarget)&&labelTarget.EntityId==105001,"actual_label_name_hp_hit_is_same_entity");
            await AttackClick(label);AttackCheck(_adventure.SelectedCombatTestTarget?.EntityId==105001&&!_combatTestClickAttack.PendingAttack,"first_label_click_selection_only");
            await AttackCounts(0,0,"first_label_click_zero_move_zero_cast");
            _attackPhase="far-owned-approach";
            await AttackClick(AttackPoint());await AttackUntil(()=>AttackMoves.Length==1,"far_move_not_sent");
            var move=AttackMoves.Single().Json<AdventureMoveRequest>();
            AttackCheck(_pendingAdventureMovement?.Id==move.RequestId,"approach_frame_matches_current_production_pending_request");
            AttackCheck(_combatTestClickAttack.PendingAttack,"own_pending_move_does_not_retire_attack");
            ProcessCombatTestClickAttack();await AttackCounts(1,0,"pending_approach_zero_cast");
            var endpoint=new Vec3((float)move.TargetX,0,(float)move.TargetZ);
            var moving=_adventureMovement! with{LastSequence=move.Sequence,Moving=true,Destination=endpoint};
            AttackMovementReply(move,true,moving);ProcessCombatTestClickAttack();await AttackCounts(1,0,"accepted_but_moving_zero_cast");
            var stopped=AttackPosition(moving,endpoint) with{PositionRevision=5};
            _adventureMovement=stopped;AttackWorld();ProcessCombatTestClickAttack();await AttackCounts(1,0,"stale_combat_watermark_blocks_arrival_cast");
            _combatTestState=_combatTestState! with{PlayerRevision=5};
            ProcessCombatTestClickAttack();await AttackUntil(()=>AttackCommands.Length==1,"arrival_cast_not_sent");
            var cast=AttackCommands.Single().Json<CombatTestActionRequest>();
            AttackCheck(cast.SkillId==78&&cast.SkillLevel==1&&cast.TargetId==105001&&cast.TargetGeneration==1&&cast.ExpectedTargetRevision==1,"saved_arrival_one_exact_target_compatible_cast");
            AttackCheck(!_combatTestClickAttack.PendingAttack&&_pendingCombatTest==cast.RequestId&&_ui.CombatTestSkillBindings[0]?.SkillId==24,"dispatch_retired_before_unknown_reply_and_hud_unchanged");
            for(int i=0;i<5;i++){ProcessCombatTestClickAttack();await AttackFrames(1);}await AttackClick(AttackPoint());
            await AttackCounts(1,1,"unknown_cast_no_automatic_replay_or_ground_move");
            _attackPhase="new-down-retires-before-up";
            AttackInstallState(AttackArrival);await AttackFrames(2);await AttackClick(AttackPoint());await AttackClick(AttackPoint());
            await AttackUntil(()=>AttackMoves.Length==1,"second_approach_not_sent");
            await AttackDown(AttackPoint(105002));AttackCheck(!_combatTestClickAttack.PendingAttack,"new_entity_down_retires_old_waiting_intent");
            ProcessCombatTestClickAttack();await AttackCounts(1,0,"held_new_entity_down_does_not_dispatch_old_cast");
            await AttackUp(AttackPoint(105002));AttackCheck(_adventure.SelectedCombatTestTarget?.EntityId==105002&&!_combatTestClickAttack.PendingAttack,"new_target_release_only_selects");
            _attackPhase="reject-move-before-near-click";
            var rabbit=AttackSnapshot().Combat!.Monsters[0].Position;
            AttackCheck(_adventure.Map!.TryCombatTestAttackDestination(AttackArrival,rabbit,out var near),"near_case_uses_real_safe_nav_endpoint");
            AttackInstallState(near);await AttackFrames(2);
            MoveAdventure(new(-100,0,-100));await AttackUntil(()=>AttackMoves.Length==1,"negative_move_not_sent");
            var rejected=AttackMoves.Single().Json<AdventureMoveRequest>();
            AttackCheck(_pendingAdventureMovement?.Id==rejected.RequestId,"rejected_move_frame_is_this_fixture_current_request");
            AttackMovementReply(rejected,false,_adventureMovement!,"combat_test_destination_not_walkable");
            AttackCheck(_pendingAdventureMovement is null&&_adventureSequence>_adventureMovement!.LastSequence,"rejected_move_keeps_local_sequence_ahead_of_service");
            await AttackClick(AttackPoint());await AttackClick(AttackPoint());await AttackUntil(()=>AttackCommands.Length==1,"near_cast_after_rejection_not_sent");
            await AttackCounts(1,1,"near_second_click_after_prior_rejection_adds_no_move");
            var nearCast=AttackCommands.Single().Json<CombatTestActionRequest>();
            AttackCheck(nearCast.RequestId==_pendingCombatTest&&nearCast.SkillId==78&&nearCast.TargetId==105001,"near_cast_frame_matches_current_pending_and_target");
            _attackPhase="modal-and-stale-release";
            AttackInstallState(AttackArrival);await AttackFrames(2);var point=AttackPoint();await AttackDown(point);
            _ui.CombatTestNpcProbeOtherNavigation();await AttackUp(point);await AttackCounts(0,0,"modal_between_down_up_consumes_release_without_world_action");
            _ui.CloseModal();await AttackFrames(2);await AttackDown(point);_combatTestState=_combatTestState! with{Combat=_combatTestState.Combat! with{Monsters=_combatTestState.Combat!.Monsters.Select((m,i)=>i==0?m with{Generation=2}:m).ToArray()}};
            await AttackUp(point);await AttackCounts(0,0,"stale_entity_generation_release_is_consumed_not_ground_navigation");
            _attackPhase="drag-consumed";
            AttackInstallState(AttackArrival);await AttackFrames(2);point=AttackPoint();await AttackDown(point);
            using(var drag=new InputEventMouseMotion{Position=point+new Vector2(24,0),GlobalPosition=point+new Vector2(24,0),ButtonMask=MouseButtonMask.Left})GetViewport().PushInput(drag,true);
            await AttackFrames(1);await AttackUp(point);await AttackCounts(0,0,"dragged_target_gesture_never_becomes_attack_or_ground_move");
            _attackPhase="known-resource-and-cooldown-gates";
            AttackInstallState(AttackArrival);await AttackFrames(2);_combatTestState=_combatTestState! with{Mana=0};
            await AttackClick(AttackPoint());await AttackClick(AttackPoint());await AttackCounts(0,0,"known_insufficient_mana_prevents_approach_and_cast");
            AttackCheck(!_combatTestClickAttack.PendingAttack,"insufficient_resource_does_not_latch_approach");
            AttackInstallState(AttackArrival);await AttackFrames(2);_combatTestState=_combatTestState! with{Stamina=0,CombatStaminaCost=1};
            await AttackClick(AttackPoint());await AttackClick(AttackPoint());await AttackCounts(0,0,"known_insufficient_stamina_prevents_approach_and_cast");
            AttackInstallState(AttackArrival);await AttackFrames(2);_combatTestState=_combatTestState! with{Combat=_combatTestState!.Combat! with{CooldownUntilMs=10000}};
            await AttackClick(AttackPoint());await AttackClick(AttackPoint());await AttackCounts(0,0,"known_cooldown_prevents_approach_and_cast");
            _attackPhase="explicit-wrong-weapon";
            AttackInstallState(near);await AttackFrames(2);await AttackClick(AttackPoint());CastCombatTestSkill(24,1);
            await AttackCounts(0,0,"explicit_gs24_sword_rejection_never_uses_default_fallback");
            AttackCheck(!CanCastCombatTestSkill(24,1,out var reason)&&reason.Contains("单刀")&&reason.Contains("长剑"),"explicit_weapon_reason_names_required_and_current");
        }
        catch(Exception ex){failure=ex;}
        finally
        {
            try{DisposeCombatTestClickAttackProbe();}catch(Exception ex){failure??=ex;}
            if(_attackReader is not null)try{await _attackReader.WaitAsync(TimeSpan.FromSeconds(4));}catch(Exception ex){failure??=ex;}
            if(_attackReaderError is not null)failure??=new IOException("outbound_reader_"+_attackReaderError);
            _attackReadCancel?.Dispose();
            bool loadsQuiescent=false, adventureFreed=false, stationFreed=false, uiFreed=false;
            int adventureActiveLoads=-1,stationActiveLoads=-1;
            object? outboundEvidence=null;
            try
            {
                await AttackUntil(()=> (_adventure is null || !GodotObject.IsInstanceValid(_adventure) || _adventure.ActiveLoads==0) &&
                    (_station is null || !GodotObject.IsInstanceValid(_station) || _station.ActiveLoads==0),"native_loads_not_quiescent_before_cleanup");
                adventureActiveLoads=_adventure is not null&&GodotObject.IsInstanceValid(_adventure)?_adventure.ActiveLoads:0;
                stationActiveLoads=_station is not null&&GodotObject.IsInstanceValid(_station)?_station.ActiveLoads:0;
                loadsQuiescent=adventureActiveLoads==0&&stationActiveLoads==0;
            }
            catch(Exception ex){failure??=ex;}
            if(loadsQuiescent)
            {
                foreach(var node in new Node?[]{_adventure,_station,_ui})if(node is not null&&GodotObject.IsInstanceValid(node))node.QueueFree();
                await AttackFrames(3);
                adventureFreed=_adventure is null||!GodotObject.IsInstanceValid(_adventure);
                stationFreed=_station is null||!GodotObject.IsInstanceValid(_station);uiFreed=_ui is null||!GodotObject.IsInstanceValid(_ui);
                try{AttackCheck(adventureFreed&&stationFreed&&uiFreed,"native_ui_world_children_released_after_quiescent_loads");}catch(Exception ex){failure??=ex;}
            }
            if(!string.IsNullOrWhiteSpace(output)&&Directory.Exists(output))try
            {
                var captured=_attackPackets.ToArray();var records=_attackFrameRecords.ToArray();
                if(_attackReader is not null&&!_attackReader.IsCompleted)throw new InvalidOperationException("outbound_reader_not_stopped");
                if(captured.Length!=records.Length||captured.Length!=_attackTotalFrames)throw new InvalidOperationException("incomplete_outbound_capture");
                foreach(var entry in captured)
                {
                    var record=records.Single(x=>x.Ordinal==entry.Ordinal);
                    if(Convert.ToHexString(SHA256.HashData(entry.Packet.Payload)).ToLowerInvariant()!=record.Sha256)throw new InvalidOperationException("outbound_capture_changed");
                    File.WriteAllBytes(Path.Combine(output,record.PrivatePayloadPath),entry.Packet.Payload);
                }
                byte[] index=Encoding.UTF8.GetBytes(JsonSerializer.Serialize(records,new JsonSerializerOptions{WriteIndented=true})+"\n");
                File.WriteAllBytes(Path.Combine(output,"PRIVATE_OUTBOUND_INDEX.json"),index);
                outboundEvidence=new{path="PRIVATE_OUTBOUND_INDEX.json",bytes=index.Length,sha256=Convert.ToHexString(SHA256.HashData(index)).ToLowerInvariant(),frames=records.Length};
            }
            catch(Exception ex){failure??=ex;}
            if(!string.IsNullOrWhiteSpace(output))File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{status=failure is null?"PASS":"FAIL",checks=_attackChecks.Count,assertions=_attackChecks,
                phase=_attackPhase,error=failure is null?null:failure.GetType().Name+":"+failure.Message,producer,physicalDownCount=_attackPhysicalDowns,syntheticOwner=true,syntheticInbound=true,
                realProductionInput=_attackChecks.Contains("actual_entity_down_owns_release"),realNativeMapAndFiveModels=_attackNativeReady,
                transportConnected=_attackConnected,actualOutboundFrames=_attackTotalFrames,realOutboundGameConnection=_attackConnected&&_attackTotalFrames>0,realHost=false,serverDamageTested=false,renderedPixels=false,loadsQuiescent,adventureActiveLoads,stationActiveLoads,adventureFreed,stationFreed,uiFreed,
                cleanupComplete=loadsQuiescent&&adventureFreed&&stationFreed&&uiFreed&&(_attackReader?.IsCompleted??true),outboundEvidence},new JsonSerializerOptions{WriteIndented=true}));
            if(failure is not null)GD.PrintErr("CLICK_ATTACK_CONTROLLER_FAIL "+_attackPhase+" "+failure.GetType().Name+":"+failure.Message);
            GD.Print("CLICK_ATTACK_CONTROLLER "+(failure is null?"PASS":"FAIL")+" checks="+_attackChecks.Count);GetTree().Quit(failure is null?0:1);
        }
    }
    internal void DisposeCombatTestClickAttackProbe()
    { if(_attackDisposed)return;_attackDisposed=true;_attackReadCancel?.Cancel();_connection.Dispose();_attackPeer?.Dispose();_attackListener?.Stop(); }
}

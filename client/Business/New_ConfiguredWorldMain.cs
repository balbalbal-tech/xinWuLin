using Godot;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.Networking;
using Jianxia2.Client.UI;
using Jianxia2.Client.World;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// The normal Business scene routes here only for the separate NEW profile.
// This is a playable controller, not a QA scene: actual TCP, movement, saved travel, entities and world-map UI.
public partial class NewConfiguredWorldMain:Node
{
    private IReadOnlyDictionary<uint,string> navigationIdentities=new Dictionary<uint,string>();
    private GameConnection connection=new();private NewConfiguredWorldClientOptions? options;
    private NewConfiguredWorldPopulationInfo? populationInfo;private NewConfiguredWorldConfiguration? configuration;private string catalogHash="";
    private NewConfiguredWorldPosition? position;private NewConfiguredPortalStatus[] portals=[];
    private readonly List<NewConfiguredEntityState> roster=[];private HashSet<uint> playable=[];
    private int nextPage,pages,generation;private long mountedEpoch;private uint mapFacingMountedMap;private bool exiting,connecting,ready;
    private Node3D? world;private MapLoader? map;private ActorView? hero;private Camera3D? camera;
    private NewConfiguredWorldPresentation? presentation;private ConfiguredWorldMapView worldMap=null!;
    private HeaderStatusLabel status=null!;private string? pendingPortal;private bool travelSent;
    private (double X,double Z)? queuedMove;private long? commandRevision;private long commandEpoch;
    private double noStateSeconds;
    private string headerTooltipText="";
    private NewConfiguredNpcSourceCatalog? npcSource;private NewConfiguredNpcReadView npcView=null!;
    private readonly NewConfiguredNpcReadClientState npcClient=new();
    private NewConfiguredQuest1201Client questClient=null!;
    private NewConfiguredQuest1202Client quest1202=null!;
    private NewConfiguredManualLevelClient manualLevel=null!;
    private NewManualClientContext? ManualContext=>!gracefulExitStarted&&options?.ManualLevelEnabled==true&&combatJoined&&guideServerGeneration>0&&position is not null?new(generation,guideServerGeneration,position.ClientMapId,position.MapEpoch,position.Revision):null;
    private bool ManualOpenAllowed()=>!RecordedQuestJournalOpen&&!TrainingEquipmentOpen&&!CharacterOpen&&PlayerHealthAllowsAction&&ready&&!travelSent&&commandRevision is null&&queuedMove is null&&!worldMap.IsOpen&&!npcView.IsOpen&&!questClient.IsOpen&&!quest1202.IsOpen&&!guide1203.IsOpen&&!GenericTalkOpen;
    private NewConfiguredGuide1203Client guide1203=null!;private long guideServerGeneration;
    private NewConfiguredGuideClientContext? GuideContext=>!gracefulExitStarted&&options?.GuideEnabled==true&&combatJoined&&guideServerGeneration>0&&position is not null&&position.ClientMapId==1?new(generation,guideServerGeneration,position.ClientMapId,1,position.MapEpoch,position.Revision):null;
    private bool GuideInteractionAllowed()=>!RecordedQuestJournalOpen&&!TrainingEquipmentOpen&&!CharacterOpen&&PlayerHealthAllowsAction&&ready&&!travelSent&&commandRevision is null&&queuedMove is null&&!worldMap.IsOpen&&!npcView.IsOpen&&npcClient.Pending is null&&!questClient.IsOpen&&!quest1202.IsOpen&&!guide1203.IsOpen&&!manualLevel.IsOpen&&!GenericTalkOpen;
    private NewConfiguredGuide1203Npc? GuideNpc(uint id){var row=roster.SingleOrDefault(r=>r.Entity.EntityId==id);if(row is null||position is null)return null;var e=row.Entity;return new(e.EntityId,e.SourceId,e.PrototypeId,row.Generation,e.ClientMapId,position.MapEpoch,e.Role,e.SourceTable,e.SourceRecordSha256,row.Alive);}
    private readonly NewConfiguredCombatClientState combatClient=new();
    private NewConfiguredCombatClientRegistry? combatRegistry;
    private long combatPendingAt;private bool combatJoined;
    private readonly TimeProvider combatClock=TimeProvider.System;
    private NewConfiguredCombatClientContext? CombatContext=>!gracefulExitStarted&&AnyCombat&&combatJoined&&position is not null&&position.ClientMapId==1?new(ExpectedCombatMode,generation,position.ClientMapId,position.MapEpoch):null;
    public override void _Ready()
    {
        gracefulMainThread=System.Environment.CurrentManagedThreadId;
        var canvas=new CanvasLayer{Name="ConfiguredWorldInterface"};AddChild(canvas);
        // Keep recovery controls reachable independently of an arbitrarily long diagnostic.
        var header=new VBoxContainer{Theme=Ui.MakeTheme()};canvas.AddChild(header);
        header.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.TopWide);header.OffsetLeft=12;header.OffsetRight=-12;header.OffsetTop=12;
        // NEW source HUD occupies the original top-left; retain diagnostics on the right.
        header.AnchorLeft=.45f;header.OffsetLeft=12;
        var actions=new HFlowContainer{SizeFlagsHorizontal=Control.SizeFlags.ExpandFill};header.AddChild(actions);
        // World-map access belongs to the original source HUD and the existing M shortcut.
        CreateExplorerStopButton(actions);
        var reconnect=new Button{Text="重新连接"};actions.AddChild(reconnect);reconnect.Pressed+=Connect;
        var quit=new Button{Text="退出"};actions.AddChild(quit);quit.Pressed+=()=>{if(!gracefulExitStarted)GetTree().Quit();};
        status=new HeaderStatusLabel{Text="NEW 独立测试世界 · 连接中…",AutowrapMode=TextServer.AutowrapMode.WordSmart,
            MaxLinesVisible=2,TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis,
            SizeFlagsHorizontal=Control.SizeFlags.ExpandFill,MouseFilter=Control.MouseFilterEnum.Stop};header.AddChild(status);
        CreateExplorerMinimap(canvas);worldMap=new ConfiguredWorldMapView();canvas.AddChild(worldMap);worldMap.ConfigureRuntimeMonsterPosition(CaptureWorldMapRuntimeMonster);
        // NEW read-only current intent; never a command or a server acknowledgement.
        worldMap.ConfigurePortalIntent(() =>
            !gracefulExitStarted && !exiting && configuration is not null && connection.Connected && ready &&
            position is { } intentPosition && intentPosition.MapEpoch == mountedEpoch &&
            worldMapRuntimeCatalog is { } intentCatalog && pendingPortal is { } intentKey
                ? new WorldMapPortalIntentSnapshot(intentCatalog, intentPosition.ClientMapId,
                    intentPosition.MapEpoch, intentKey, travelSent)
                : null);worldMap.PortalWalkRequested+=SelectPortal;ConfigureWorldMapNpcEntry();ConfigureWorldMapPointEntry();ConfigureReadOnlyItinerary();
        npcView=new NewConfiguredNpcReadView();canvas.AddChild(npcView);npcView.Closed+=()=>{CancelNpcApproach();npcClient.Cancel();CloseNpcStatus();};
        questClient=new();canvas.AddChild(questClient);questClient.Configure((opcode,request)=>GuardBusinessSend(()=>connection.SendAsync(opcode,request)),()=>position,message=>status.Text=message);
        quest1202=new();canvas.AddChild(quest1202);quest1202.Configure(request=>GuardBusinessSend(()=>connection.SendAsync(NewConfiguredCombatProtocol.Quest1202Action,request)),()=>position,()=>CombatContext,()=>CurrentCombatInstance,message=>status.Text=message);
        guide1203=new();canvas.AddChild(guide1203);guide1203.Configure(()=>GuideContext,GuideNpc,q=>GuardBusinessSend(()=>connection.SendPacketAsync(new Packet(NewConfiguredGuide1203Protocol.Action,NewConfiguredGuide1203Protocol.Encode(q)))),GuideInteractionAllowed,()=>{CloseNpc();worldMap.Close();},message=>status.Text=message,Fail);
        CreateConfirmedTaskRecords(canvas);
        manualLevel=new();canvas.AddChild(manualLevel);manualLevel.Configure(()=>ManualContext,q=>GuardBusinessSend(()=>connection.SendAsync(NewConfiguredManualLevelProtocol.Action,q)),()=>options?.ManualLevelEnabled==true,ManualOpenAllowed,()=>{CloseNpc();worldMap.Close();},message=>status.Text=message,Fail,()=>FieldManualEntryAllowsIssue&&(!PlayerHealthEnabled||HasPlayerHealthRosterAck)&&(!SourceTalkFamilyEnabled||HasTalkFamilyRosterAck)&&(!OrdinaryPlayerLifeEnabled||!travelSent&&OrdinaryLifeWorldCurrent&&ordinaryLife.WorldAdmitted));
        CreateGenericTalk1204(canvas);CreateTalkFamily(canvas);CreateKillTask(canvas);CreateDefaultGeneric(canvas);
        CreateFieldAiNotice(canvas,header.Theme);CreatePlayerHealthView(canvas,header.Theme);CreateBasicAttackBar(canvas,header.Theme);
        CreateInventoryView(canvas);CreateSourceHud(canvas);CreateLobbyViews(canvas);CreateDefault1267View(canvas);
        Connect();
    }
    private static byte[] ReadBounded(string path,int maximum)
    {using var f=System.IO.File.OpenRead(path);if(f.Length is <1||f.Length>maximum)throw new InvalidDataException("configured_world_input_budget");var b=new byte[(int)f.Length];f.ReadExactly(b);return b;}
    private async void Connect()
    {
        if(moveAckRetirement is not null||gracefulExitStarted||exiting||connecting)return;
        moveAckTicket=null;
        travelResults.Retire();RetireDefault1267Session();RetireExplorerStop();RetireLobby();CloseCharacter();RetireOrdinaryMotionSession();
        genericTalk?.Invalidate(false);defaultGenericNegotiated=false;defaultGenericView?.Invalidate(false);defaultKillView?.Invalidate(false);defaultGuide1206View?.Invalidate(false);
        RetireRecordedQuestJournalSession();RetireTrainingEquipmentSession();RetireInventory();inventoryNegotiated=false;RetirePlayerHealthSession();manualLevel.Invalidate();guide1203.Invalidate();guideServerGeneration=0;quest1202.Invalidate();npcStatusClient.Invalidate();connecting=true;combatJoined=false;int own=++generation;ready=false;pendingPortal=null;travelSent=false;queuedMove=null;commandRevision=null;position=null;roster.Clear();worldMap.Close();ClearWorld();
        connection.Dispose();connection=new();var transport=connection;
        status.Text="NEW 独立存档 · 正在连接本机服务器…";
        try
        {
            // A repaired catalog/population file must be reread on every explicit retry.
            // Publish only a complete local input snapshot, never the partially loaded _Ready state.
            configuration=null;populationInfo=null;catalogHash="";combatRegistry=null;
            var inputs=NewConfiguredWorldClientInputs.Load(OS.GetCmdlineUserArgs());
            options=inputs.Options;RequireDefault1267BridgeComplete();UpdateFieldAiNotice();navigationIdentities=inputs.NavigationIdentities;configuration=inputs.Configuration;populationInfo=inputs.Population;catalogHash=inputs.CatalogSha256;npcSource=inputs.NpcSource;npcClient.Reset();BindGenericTalk1204(inputs.GenericTalkBinding);BindTalkFamily(inputs.TalkFamilyBinding);BindKillTask(inputs.KillTaskBinding);BindDefaultGeneric(inputs.DefaultGenericComposite,inputs.DefaultGuide1206);
            if(options.All31CombatEnabled)all31Registry=XinWuLin.All31SourceMonsters.All31Registry.LoadFile(options.All31CombatRegistry!);
            ConfigureFieldAiV2();ConfigureFieldAiV3();ConfigureFieldAiV4();UpdateFieldAiNotice();
            if(options.CombatEnabled)combatRegistry=NewConfiguredCombatClientRegistry.Load(options.CombatRegistry!);
            if(options.OrdinaryLobbyEnabled)
            {
                string managementCredential=System.Text.Encoding.ASCII.GetString(ReadBounded(options.DirectoryTokenFile!,128)).Trim();
                if(managementCredential.Length!=64||managementCredential.Any(c=>!char.IsAsciiHexDigit(c)))throw new InvalidDataException("ordinary_lobby_credential_shape");
                if(!await transport.ConnectAsync("127.0.0.1",options.Port))throw new IOException("无法连接角色目录服务器");
                if(gracefulExitStarted||exiting||own!=generation||!ReferenceEquals(transport,connection))return;
                BeginLobby(transport,own,managementCredential);return;
            }
            RequireDefault1267DirectJoinAllowed();if(options.KillExperience is not null)throw new InvalidDataException("kill_experience_directory_selection_required");
            string token=System.Text.Encoding.ASCII.GetString(ReadBounded(options.TokenFile,128)).Trim();
            if(token.Length!=64||token.Any(c=>!char.IsAsciiHexDigit(c)))throw new InvalidDataException("configured_world_token_shape");
            if(!await transport.ConnectAsync("127.0.0.1",options.Port))throw new IOException("无法连接 NEW 世界服务器");
            if(gracefulExitStarted||exiting||own!=generation||!ReferenceEquals(transport,connection))return;
            await transport.SendAsync(NewConfiguredWorldContract.JoinRequest,new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"local","新侠客",catalogHash,token,npcSource?.IdentitySha256,options.QuestPolicy is null?null:NewConfiguredQuest1201Protocol.PolicySha256,AnyCombat?ExpectedCombatMode:null,AnyCombat?ExpectedCombatRegistry:null,options.GuideEnabled?NewConfiguredGuide1203Protocol.Mode:null,options.GuideEnabled?NewConfiguredGuide1203Protocol.PolicyId:null,options.ManualLevelEnabled?NewConfiguredManualLevelProtocol.Mode:null){TravelResultMode=RequestedTravelResultMode,ObservedPreparedStrikeMode=RequestedObservedPreparedStrikeMode,WindupPresentationMode=options.WindupPresentationEnabled?NewFieldWindupPresentation.Mode:null,WindupFeedbackMode=options.WindupFeedbackEnabled?NewFieldWindupFeedback.Mode:null,RecordedQuestLogMode=RequestedRecordedQuestLogMode,TrainingEquipmentMode=RequestedTrainingEquipmentMode,OrdinaryWarningMode=RequestedOrdinaryWarningMode,OrdinaryMotionMode=BeginOrdinaryMotionRequest(),DefaultGenericBindingIdentity=DefaultGenericOwnedIdentity,InventoryReadMode=options.InventoryReadEnabled?NewConfiguredInventoryRead.Mode:null,GenericTalkMode=options.KillTaskEnabled?NewConfiguredKillTask.Mode:SourceTalkFamilyEnabled?NewConfiguredTalkFamily.Mode:options.GenericTalkEnabled?NewGenericTalk1204Protocol.Mode:null,GenericTalkBindingIdentity=options.KillTaskEnabled?killTaskInput?.Composite.Identity:SourceTalkFamilyEnabled?talkFamilyBinding?.Identity:genericTalkBinding?.Identity,PlayerHealthMode=options.PlayerHealthEnabled?ExpectedPlayerHealthMode:null,PlayerHealthTransferEnabled=PlayerHealthTransferRequested?true:null,NpcStatusMode=options.NpcStatusEnabled?NewNpcQuestStatusProtocol.Profile:null,FieldAiMode=options.FieldAiEnabled?(options.FieldAiV4Enabled?NewConfiguredMapScopedFieldPresentation.Mode:options.FieldAiV3Enabled?NewConfiguredFieldPresentationV3.Mode:options.FieldAiV2Enabled?NewConfiguredFieldPresentationV2.Mode:NewConfiguredFieldAiProtocol.Mode):null,FieldAiPolicyIdentity=options.FieldAiV4Enabled?fieldAiV4Bundle!.Identity:options.FieldAiV3Enabled?fieldAiV3Policy!.Identity:options.FieldAiV2Enabled?fieldAiV2Policy!.Identity:null});
        }
        catch(Exception e)when(NewConfiguredWorldClientInputs.IsRecoverable(e)){if(own==generation)Fail(e.Message);}
        finally{if(own==generation)connecting=false;}
    }
    private static T Decode<T>(Packet packet)=>JsonSerializer.Deserialize<T>(packet.Payload,NewConfiguredWorldContract.Json)??throw new InvalidDataException("configured_world_packet_null");
    private partial class HeaderStatusLabel:Label
    {
        public override Control _MakeCustomTooltip(string forText)
        {
            // Godot owns and frees this fresh content with its PopupPanel.
            // Keep the full diagnostic, including long unbroken resource paths.
            float width=Math.Clamp(GetViewportRect().Size.X-40,80,640);
            return new Label{Text=forText,CustomMinimumSize=new Vector2(width,0),
                AutowrapMode=TextServer.AutowrapMode.WordSmart,MouseFilter=Control.MouseFilterEnum.Ignore};
        }
    }
    private void RefreshHeaderTooltip()
    {
        // Preserve the complete current diagnostic without repeatedly assigning the tooltip.
        if(status is null)return;
        string text=status.Text;if(text!=headerTooltipText){headerTooltipText=text;status.TooltipText=text;}
    }
    public override void _Process(double delta)
    {
        if(moveAckRetirement is not null)return;
        TickTravelResult();RefreshNpcReadPendingNotice();
        if(gracefulExitStarted){RetireNativeMapLoading();worldMap?.RefreshPortalIntentNotice();TickGracefulExit();return;}
        TickReadOnlyItinerary();RefreshHeaderTooltip();RefreshExplorerStop(delta);
        if(exiting||configuration is null){worldMap?.RefreshPortalIntentNotice();return;}
        if(connection.Notices.TryDequeue(out var notice)){while(connection.Notices.TryDequeue(out _)){}Fail("连接已断开："+notice);return;}
        if(connection.Connected)
        {
            int own=generation;var transport=connection;var captured=transport.CaptureReceiveLease();
            ConnectionReceiveDispatcher.Drain(transport,()=>!gracefulExitStarted&&!exiting&&own==generation&&ReferenceEquals(transport,connection),packet=>ReceiveDefault1267OrOther(new(transport,own,captured.Generation),packet),
                ()=>Fail("连接已断开"),maximumPackets:64,rejected:e=>Fail("数据被拒绝："+e.Message),
                rejectException:NewConfiguredWorldClientInputs.IsRecoverable);
        }
        if(!TickConfiguredMoveAck())return;
        if(PumpNativeMapLoading())return;
        RefreshDefault1267();TickPreparedStrike();TickObservedPreparedStrike();RefreshLobby();AdmitDefaultGuide1206Owner();RefreshTrainingEquipment();RefreshInventory();TickPlayerHealth();TickOrdinaryWarning();TickRecordedTaskNavigation();TickNpcApproach();TickFieldAi();TickOrdinaryPose();TickOrdinarySegmentReplay(delta);TickOrdinaryMotion();TickGuideDestination();TickClickAttack();RefreshBasicAttackBar();RefreshSourceHud();
        presentation?.RefreshPortalFeedback(pendingPortal,travelSent);RefreshMapFacing();RefreshExplorerMinimap();worldMap.RefreshPortalIntentNotice();
        if(!ready||position is null||hero is null||camera is null||map is null)return;
        if((PlayerHealthEnabled||OrdinaryPlayerLifeEnabled)&&!PlayerHealthAllowsAction){camera.Position=hero.Position+new Vector3(0,14.001f,0);return;}
        if(options?.All31CombatEnabled==true&&(all31Client.WaitingForHealth||all31Client.AttackPending)&&combatClock.GetElapsedTime(combatPendingAt,combatClock.GetTimestamp()).TotalSeconds>=30){Fail("NEW全图战斗响应超时；不自动重试，请显式重连");return;}
        if(options?.CombatEnabled==true&&(combatClient.WaitingForHealth||combatClient.AttackPending)&&combatClock.GetElapsedTime(combatPendingAt,combatClock.GetTimestamp()).TotalSeconds>=30){Fail("NEW战斗响应超时；不自动重试攻击，请显式重连核对状态");return;}
        if(NewConfiguredNpcReadExpiryNotice.TryExpire(npcClient,out string npcExpiryNotice)){CloseNpc();status.Text=npcExpiryNotice;}
        if(map.UsesExperimentalPointRoad)
        {
            var visual=map.AdvanceConfiguredRoadPresentation(delta);
            if(visual.Moving)hero.FacePoint(visual.Point);
            // Frame-by-frame source-validated doubles already interpolate; bypass ActorView's unverified chord lerp only for the explicitly selected NEW source-road maps.
            hero.UpdateState(visual.Point,visual.Moving,PlayerHealthHeroDead,true);
        }
        camera.Position=hero.Position+new Vector3(0,14.001f,0);
        noStateSeconds+=delta;
        if(noStateSeconds>.3&&!map.UsesExperimentalPointRoad)hero.UpdateState(map.RenderConfiguredActorPosition(position.X,position.Z),false,PlayerHealthHeroDead);
        TickPortalTravel();
    }
    // Keep the existing post-frame admission and contact checks together. Called
    // only after the normal ready/owner gates above; this does not grant entry.
    private void TickPortalTravel()
    {
        if(position is null)return;
        if(TravelResultAllowsDispatch&&FieldPortalTravelAllowed&&pendingPortal is{ } key&&!travelSent&&commandRevision is null&&queuedMove is null&&(options?.FieldAiV4Enabled!=true||manualLevel.CanEnterWorld))
        {
            var p=portals.FirstOrDefault(s=>s.Portal.Key==key&&s.Available)?.Portal;
            if(p is null||!FieldPortalMemberAllowed(p)){pendingPortal=null;return;}
            if(PortalContactReady(p))
            {if(!BeginPlayerHealthTravel(p))return;travelSent=true;CancelNpcApproach();if(options?.FieldAiV4Enabled==true)ClearFieldAiMap();_ =SendWarningFencedTravel(new NewConfiguredWorldTravelRequest(position.MapEpoch,position.Revision,key));}
        }
    }
    private void Receive(Packet packet)
    {
        switch(packet.Opcode)
        {
            case NewConfiguredTravelResultProtocol.Result:
                AcceptTravelResult(NewConfiguredTravelResultProtocol.Decode<NewTravelCorrelatedResult>(packet.Payload));break;
            case NewConfiguredWorldStopProtocol.Result:
                AcceptExplorerStop(Decode<NewConfiguredWorldStopResult>(packet));break;
            case NewConfiguredWorldContract.JoinResult:
                var join=Decode<NewConfiguredWorldJoinResult>(packet);
                if(!NewConfiguredWorldIdentityGate.MatchesResult(join,catalogHash)||join.Position is null||(join.NpcSourceSha256??"")!=(npcSource?.IdentitySha256??"")||(join.QuestPolicySha256??"")!=(options?.QuestPolicy is null?"":NewConfiguredQuest1201Protocol.PolicySha256)||(join.CombatMode??"")!=ExpectedCombatMode||(join.CombatRegistrySha256??"")!=ExpectedCombatRegistry)throw new InvalidDataException("configured_world_join_rejected:"+join.Code);
                if((join.GuideMode??"")!=(options?.GuideEnabled==true?NewConfiguredGuide1203Protocol.Mode:"")||(join.GuidePolicyId??"")!=(options?.GuideEnabled==true?NewConfiguredGuide1203Protocol.PolicyId:"")||(options?.GuideEnabled==true?join.GuideConnectionGeneration is null or <=0:join.GuideConnectionGeneration is not null))throw new InvalidDataException("guide1203_join_scope");
                if((join.ManualLevelMode??"")!=(options?.ManualLevelEnabled==true?NewConfiguredManualLevelProtocol.Mode:""))throw new InvalidDataException("manual_level_join_mode");
                AdmitTravelResultJoin(join);AdmitDefault1267JoinIntent(join);AdmitObservedPreparedStrikeJoin(join);AdmitInventoryJoin(join);AdmitFieldAiJoin(join);AdmitPlayerHealthJoin(join);AdmitOrdinaryWarningJoin(join);AdmitGenericTalk1204Join(join);AdmitDefaultGenericJoin(join);AdmitTrainingEquipmentJoin(join);AdmitRecordedQuestJournalJoin(join);
                guideServerGeneration=join.GuideConnectionGeneration??0;AdmitOrdinaryReactionJoin(join);AdmitOrdinaryPoseJoin(join);AdmitOrdinaryMotionJoin(join);
                npcStatusClient.Join(options?.NpcStatusEnabled==true,join.NpcStatusMode);
                combatJoined=AnyCombat;questClient.ResetSession();quest1202.ResetSession();
                if(options?.All31CombatEnabled==true){all31JoinInstance=join.All31CombatInstanceId??"";all31JoinSubset=join.All31MapSubsetSha256??"";all31JoinEpoch=join.Position.MapEpoch;if(all31JoinInstance.Length!=32||all31JoinSubset.Length!=64)throw new InvalidDataException("all31_join_identity_missing");guide1203.AuthenticateSession(generation,guideServerGeneration);}
                AcceptPosition(join.Position);if(GuideContext is{} guideContext){if(options?.All31CombatEnabled==true)guide1203.ResumeAuthenticatedMap(guideContext);else guide1203.Authenticate(guideContext);}if(ManualContext is{} manualContext){if(trainingEquipmentNegotiated)manualLevel.AuthenticateTrainingEquipment(manualContext,admittedDefault1267,admittedDefault1267 is null&&admittedKillExperience is null?null:lobbyJoining?.Character.CharacterId??throw new InvalidDataException("manual_selected_character_missing"),admittedKillExperience);else if(defaultGenericNegotiated)manualLevel.AuthenticateNormalGeneric(manualContext);else if(options?.KillTaskEnabled==true)manualLevel.AuthenticateKillTask(manualContext);else if(SourceTalkFamilyEnabled)manualLevel.AuthenticateTalkFamily(manualContext);else manualLevel.Authenticate(manualContext,options?.GenericTalkEnabled==true);}CompleteLobbyJoin(join);CompleteDefault1267Join(join);status.Text="已连接 NEW 世界 · 等待地图与实体…";break;
            case NewConfiguredManualLevelProtocol.Reply:
            case NewConfiguredManualLevelProtocol.State:
                if(options?.ManualLevelEnabled!=true)throw new InvalidDataException("manual_level_reply_wrong_profile");manualLevel.Receive(packet.Opcode,Decode<NewManualLevelReply>(packet));break;
            case NewConfiguredOrdinaryPoseProtocol.State:AcceptOrdinaryPose(Decode<NewOrdinaryMonsterPosePage>(packet));break;
            case NewConfiguredWorldContract.State:
                var worldState=Decode<NewConfiguredWorldState>(packet);AcceptPosition(worldState.Position);ObserveDefault1267World(worldState);break;
            case NewConfiguredWorldContract.Roster:
                AcceptRoster(Decode<NewConfiguredWorldRosterPage>(packet));break;
            case NewConfiguredGuide1203Protocol.Reply:
                if(GuideContext is null){if(options?.All31CombatEnabled==true)break;throw new InvalidDataException("guide1203_reply_without_admitted_mode");}guide1203.Receive(Decode<NewConfiguredGuide1203Reply>(packet));manualLevel.RequestRefresh();break;
            case NewConfiguredPlayerHealthProtocol.StateReply:AcceptPlayerHealth(MapOwnedPlayerHealthEnabled?NewConfiguredMapOwnedPlayerHealthProtocol.Decode<NewPlayerHealthMessage>(packet.Payload):NewConfiguredPlayerHealthProtocol.Decode<NewPlayerHealthMessage>(packet.Payload));break;
            case NewConfiguredFieldAiProtocol.Frame:if(options?.FieldAiV4Enabled==true)AcceptFieldAiV4Part(packet.Payload);else if(options?.FieldAiV3Enabled==true)AcceptFieldAiV3Part(packet.Payload);else if(options?.FieldAiV2Enabled==true)AcceptFieldAiV2Part(NewConfiguredFieldPresentationV2.Decode(packet.Payload));else AcceptFieldAiFrame(NewConfiguredFieldAiProtocol.Decode<NewFieldAiFrame>(packet.Payload));break;
            case NewConfiguredOrdinaryWarningProtocol.State:AcceptOrdinaryWarning(NewConfiguredOrdinaryWarningProtocol.Decode<NewOrdinaryWarningState>(packet.Payload));break;
            case NewConfiguredOrdinaryPlayerLifeProtocol.State:AcceptOrdinaryPlayerLife(NewConfiguredOrdinaryPlayerLifeProtocol.Decode<NewOrdinaryPlayerLifeMessage>(packet.Payload));break;
            case NewConfiguredOrdinaryReactionProtocol.Facing:AcceptOrdinaryReaction(Decode<NewConfiguredOrdinaryReaction>(packet));break;
            case NewConfiguredAll31CombatProtocol.HealthPage:AcceptAll31Health(Decode<NewConfiguredAll31HealthPage>(packet));break;
            case NewConfiguredObservedPreparedStrikeRouteProtocol.Reply:AcceptObservedPreparedStrike(NewObservedPreparedStrikeClientState.Decode(packet.Payload));break;
            case NewConfiguredPreparedStrikeRouteProtocol.Reply:AcceptPreparedStrike(NewPreparedStrikeClientState.Decode(packet.Payload));break;
            case NewConfiguredAll31CombatProtocol.Result:AcceptAll31Result(Decode<NewConfiguredAll31AttackResult>(packet));break;
            case NewConfiguredCombatProtocol.HealthPage:
                AcceptCombatHealth(Decode<NewConfiguredCombatHealthPage>(packet));break;
            case NewConfiguredCombatProtocol.Result:
                AcceptCombatResult(Decode<NewConfiguredCombatResult>(packet));break;
            case NewConfiguredCombatProtocol.Quest1202Result:
                if(!combatJoined||!AnyCombat)throw new InvalidDataException("quest1202_not_admitted");var questResult=Decode<NewConfiguredQuest1202Result>(packet);if(position?.ClientMapId==1&&(options?.All31CombatEnabled!=true||questResult.MapEpoch==position.MapEpoch&&questResult.MapId==1))quest1202.Receive(questResult);if(GuideContext is not null)guide1203.RequestRefresh();manualLevel.RequestRefresh();break;
            case NewConfiguredQuest1201Protocol.Result:
                if(options?.QuestPolicy is null)throw new InvalidDataException("quest1201_not_enabled");if(position?.ClientMapId==1)questClient.Receive(Decode<NewConfiguredQuest1201Result>(packet));if(GuideContext is not null)guide1203.RequestRefresh();manualLevel.RequestRefresh();break;
            case NewConfiguredGuide1206.Reply:
                ReceiveDefaultGuide1206(packet);break;
            case NewConfiguredTalkFamily.Reply:
                if(defaultGenericNegotiated)defaultGenericView.Receive(NewConfiguredTalkFamily.DecodeReply(packet.Payload));else{if(!SourceTalkFamilyEnabled)throw new InvalidDataException("talk_family_not_negotiated");talkFamilyView.Receive(NewConfiguredTalkFamily.DecodeReply(packet.Payload));}manualLevel.RequestRefresh();break;
            case NewGenericTalk1204Protocol.Reply:
                if(options?.GenericTalkEnabled!=true)throw new InvalidDataException("generic1204_not_negotiated");genericTalk.Receive(Decode<NewGenericTalk1204Reply>(packet));manualLevel.RequestRefresh();break;
            case NewNpcQuestStatusProtocol.Reply:
                AcceptNpcStatus(Decode<NewNpcQuestStatusReply>(packet));break;
            case NewConfiguredNpcReadProtocol.Result:
                AcceptNpc(Decode<NewConfiguredNpcReadResult>(packet));break;
            case NewConfiguredWorldContract.Rejected:
                var rejected=Decode<NewConfiguredWorldRejected>(packet);
                // V1 travel outcomes require their exact request, never this generic opcode.
                bool correlatedTravel=travelResults.Agreement is not null;
                if(rejected.NpcRequestId is null&&taskNavigation.Active)CancelRecordedTaskNavigation();
                npcApproach.ObserveRejected(rejected);guideDestination.ObserveRejected(rejected);
                if(rejected.NpcRequestId is not null)
                {if(npcClient.Reject(rejected)){CloseNpc();status.Text="NPC操作未完成（需重新点击）："+rejected.Code;}break;}
                RetireRejectedExplorerStop(rejected);
                if(!correlatedTravel)ObservePlayerHealthTravelRejection(rejected);
                bool retireTravel=!correlatedTravel&&ObserveFieldManualRejection(rejected);
                if(position is not null&&rejected.MapEpoch==position.MapEpoch)
                {moveAckTicket=null;worldMap.ClearPointWalkFeedback();CancelClickAttack();commandRevision=null;if(queuedMove is null&&(!correlatedTravel||!travelSent))pendingPortal=null;if(retireTravel)travelSent=false;status.Text=NewConfiguredPortalFeedback.RejectedAction(rejected.Code)+FieldManualRecoveryNotice+(correlatedTravel?" · "+TravelResultNotice:"");}
                break;
            default:throw new InvalidDataException("configured_world_unexpected_opcode");
        }
    }
    private void AcceptPosition(NewConfiguredWorldPosition next)
    {
        NewConfiguredWorldContract.Validate(next);
        if(SourceTalkFamilyEnabled&&next.ClientMapId!=1)throw new InvalidDataException("talk_family_source_map1_only");
        if(!FieldMapAllowed(next.ClientMapId))throw new InvalidDataException("field_position_not_owned_member");
        if(options?.CombatEnabled==true&&next.ClientMapId!=1)throw new InvalidDataException("combat_fixed_map1_only");
        var configuredRow=configuration!.Maps.SingleOrDefault(m=>m.ClientMapId==next.ClientMapId)??throw new InvalidDataException("configured_world_unknown_map");
        NewConfiguredWorldNavigationPolicy.RequireRuntimeAdmission(configuredRow,options!.NavigationUse);
        if(position is{ } before)
        {
            if(next.MapEpoch<before.MapEpoch||next.Revision<before.Revision)throw new InvalidDataException("configured_world_stale_state");
            if(next.MapEpoch==before.MapEpoch&&next.ClientMapId!=before.ClientMapId)throw new InvalidDataException("configured_world_map_epoch");
        }
        ObserveConfiguredMoveAck(next);
        if(commandRevision is long revision&&commandEpoch==next.MapEpoch&&next.Revision>revision)commandRevision=null;
        bool changed=position?.MapEpoch!=next.MapEpoch;
        bool moving=position is{ } previous&&(Math.Abs(previous.X-next.X)+Math.Abs(previous.Z-next.Z)>.00001);
        bool npcStatusScopeChanged=position is not null&&(position.MapEpoch!=next.MapEpoch||position.Revision!=next.Revision||position.X!=next.X||position.Z!=next.Z);
        bool preserveTaskNavigation=changed&&ObserveTaskNavigationPosition(next);
        ObserveReadOnlyItineraryPosition(next);
        position=next;noStateSeconds=0;ObservePlayerHealthPosition(next);
        if(npcStatusScopeChanged&&SourceTalkFamilyEnabled){talkFamilyView.Invalidate(false);ClearKillTaskContact(false);manualLevel.RequestRefresh();}
        if(npcStatusScopeChanged){CloseNpcStatus();if(npcView.IsOpen&&npcClient.Pending is null&&npcClient.Menu is{} currentMenu)ShowNpcStatus(currentMenu,null);}
        if(changed){ready=false;pendingPortal=null;travelSent=false;queuedMove=null;commandRevision=null;roster.Clear();nextPage=pages=0;worldMap.Close();ClearWorld(preserveTaskNavigation);BeginFieldManualEntry();BeginPlayerHealthRosterEntry();UpdateFieldAiNotice();}
        else ObserveFieldManualPosition();
        if(ready&&map is not null&&hero is not null)
        {if(map.UsesExperimentalPointRoad)map.TargetConfiguredRoadPresentation(next.X,next.Z);else if(!ApplyOrdinaryMotionPosition(next,moving&&!PlayerHealthHeroDead))hero.UpdateState(map.RenderConfiguredActorPosition(next.X,next.Z),moving&&!PlayerHealthHeroDead,PlayerHealthHeroDead);worldMap.SetLocation(next.ClientMapId,next.X,next.Z,next.MapEpoch);FlushMove();}
        ObservePlayerHealthWorld();
    }
    private void AcceptRoster(NewConfiguredWorldRosterPage page)
    {
        if(nativeMapLoad is not null)throw new InvalidDataException("map_preparation_roster_while_pending");
        if(position is null||page.MapEpoch!=position.MapEpoch||page.Page!=nextPage||page.Pages is <1 or >NewConfiguredWorldEntryProtocol.MaximumRosterPages||
            page.Page>=page.Pages||page.Entities is null||page.Entities.Length>NewConfiguredWorldEntryProtocol.EntitiesPerPage||page.Portals is null||page.Portals.Length>NewConfiguredWorldEntryProtocol.EntitiesPerPage||page.PlayableMapIds is null)throw new InvalidDataException("configured_world_roster_scope");
        ValidateFieldRosterScope(page);ValidateTalkFamilyRoster(page);
        if(page.Page==0){if(page.PopulationSha256!=populationInfo?.IdentitySha256)throw new InvalidDataException("configured_world_population_server_identity");NewConfiguredWorldNavigationPolicy.ValidateRuntimeMapSet(configuration!,page.PlayableMapIds,options!.NavigationUse);pages=page.Pages;roster.Clear();portals=[];playable=page.PlayableMapIds.ToHashSet();}
        else if(page.Pages!=pages||page.PlayableMapIds.Length!=0||page.PopulationSha256.Length!=0)throw new InvalidDataException("configured_world_roster_sequence");
        if(page.Entities.Any(e=>e.Entity.ClientMapId!=position.ClientMapId||e.Entity.EntityId==0||e.Generation<1))throw new InvalidDataException("configured_world_roster_entity");
        roster.AddRange(page.Entities);portals=portals.Concat(page.Portals).ToArray();nextPage++;
        if(nextPage==pages)
        {
            if(roster.Count>NewConfiguredPopulationContract.MaximumEntitiesPerMap||roster.Select(e=>e.Entity.EntityId).Distinct().Count()!=roster.Count||portals.Select(p=>p.Portal.Key).Distinct().Count()!=portals.Length)throw new InvalidDataException("configured_world_roster_duplicate");
            if(TryStartNativeMapLoading(page,prepared=>Mount(prepared),(staged,actors)=>Mount(staged:staged,stagedActors:actors)))return;
            Mount();
        }
        _ =AcknowledgeRoster(page);
    }
    private async Task AcknowledgeRoster(NewConfiguredWorldRosterPage page)
    {
  using var gracefulCallback=TrackGracefulBusinessCallback();
  try
  {
        if(gracefulExitStarted)return;
        int own=generation;var transport=connection;
        bool healthEntry=PlayerHealthEnabled||OrdinaryPlayerLifeEnabled;bool familyEntry=SourceTalkFamilyEnabled;bool observedEntry=healthEntry||options?.FieldAiV4Enabled==true||familyEntry;int writtenReceiveGeneration=-1;
        try
        {
            var ack=new NewConfiguredWorldRosterAck(page.MapEpoch,page.Page);
            if(observedEntry)
            {
                // Success is local socket write only, never proof of server receipt/admission.
                // SendAsync/SendPacketAsync intentionally swallow transport failures; do not use their Task completion as a write receipt.
                var lease=transport.CaptureReceiveLease();int outcome=-1;
                await transport.SendPacketObservedAsync(new Packet(NewConfiguredWorldEntryProtocol.RosterAck,WireJson.Encode(ack)),CancellationToken.None,value=>Interlocked.Exchange(ref outcome,(int)value));
                if(Volatile.Read(ref outcome)!=(int)GameConnection.BinaryWriteOutcome.SocketWriteCompleted||!transport.IsReceiveGeneration(lease.Generation)||!transport.Connected)
                {if(!exiting&&own==generation&&ReferenceEquals(transport,connection))Fail("NEW入场ACK本地写入未确认；未解锁当前范围，请显式重连");return;}
                writtenReceiveGeneration=lease.Generation;
            }
            else await transport.SendAsync(NewConfiguredWorldEntryProtocol.RosterAck,ack);
        }
        catch(Exception e)when(observedEntry&&NewConfiguredWorldClientInputs.IsRecoverable(e))
        {if(!exiting&&own==generation&&ReferenceEquals(transport,connection))Fail("NEW入场ACK未确认；未解锁当前范围，请显式重连："+e.Message);return;}
        if(!gracefulExitStarted&&!exiting&&own==generation&&ReferenceEquals(transport,connection))CompleteOrdinaryLifeRosterPage(own,transport,writtenReceiveGeneration,page);
        if(!gracefulExitStarted&&!exiting&&own==generation&&ReferenceEquals(transport,connection)&&page.Page==page.Pages-1&&nextPage==pages&&ready&&position?.MapEpoch==page.MapEpoch)
        {if(familyEntry)CompleteTalkFamilyRosterAck(own,transport,page.MapEpoch,writtenReceiveGeneration);AcknowledgeFieldManualEntry();CompletePlayerHealthRosterAck(own,transport,page.MapEpoch);if(GuideContext is not null)guide1203.ReadAfterRoster();if(ManualContext is not null)manualLevel.ReadAfterRoster();}
      }
  catch(Exception gracefulError)
  {if(gracefulExitStarted)RecordGracefulApplicationFault("callback_AcknowledgeRoster_failed:"+gracefulError.GetType().Name);throw;}
 }
    private void Mount(NewPreparedNativeMap? prepared=null,MapLoader.NewStagedNativeInstallation? staged=null,NativeMapActors? stagedActors=null)
    {
        if(position is null||!playable.Contains(position.ClientMapId))throw new InvalidDataException("configured_world_assets_not_admitted");
        var row=configuration!.Maps.Single(m=>m.ClientMapId==position.ClientMapId);
        NewConfiguredWorldNavigationPolicy.RequireRuntimeAdmission(row,options!.NavigationUse);
        if(prepared is not null&&staged is not null||staged is null&&stagedActors is not null||staged is not null&&stagedActors is null)throw new InvalidDataException("map_install_duplicate_or_missing_source");
        var candidate=staged?.TakeRoot()??new Node3D{Name="ConfiguredWorld_"+row.ClientMapId,Visible=false};
        try{AddChild(candidate);}catch{try{stagedActors?.Dispose();if(staged is not null)staged.Loader.UnloadMap();}finally{candidate.Free();}throw;}
        try
        {
            candidate.AddChild(new WorldEnvironment{Environment=new Godot.Environment{BackgroundMode=Godot.Environment.BGMode.Color,BackgroundColor=new Color("203c3c"),AmbientLightSource=Godot.Environment.AmbientSource.Color,AmbientLightColor=Colors.White,AmbientLightEnergy=1}});
            string? expectedNavigationIdentity=null;
            if((options.All31CombatEnabled||options.SourceContracts is not null)&&!navigationIdentities.TryGetValue(row.ClientMapId,out expectedNavigationIdentity))throw new InvalidDataException("configured_world_navigation_identity_missing");
            var loader=staged?.Loader??new MapLoader();if(staged is null)candidate.AddChild(loader);
            if(staged is not null&&(!ReferenceEquals(loader.GetParent(),candidate)||!staged.Matches(row.ResourceDirectory+"/map.json",expectedNavigationIdentity)))throw new InvalidDataException("staged_map_mount_identity");
            if(row.ExperimentalNavigation is not null)
            {if(prepared is not null||staged is not null)throw new InvalidDataException("map_preparation_native_only");loader.LoadConfiguredWorldRoadMap(row,configuration.Profile,configuration.UnityRevision,options.NavigationUse,expectedNavigationIdentity);}
            else if(staged is not null){/* Resources already built; registration waits until final mount. */}
            else if(prepared is not null)loader.InstallConfiguredNative(prepared,row.ResourceDirectory+"/map.json",expectedNavigationIdentity);
            else loader.LoadConfiguredWorldMap(row.ResourceDirectory+"/map.json",expectedNavigationIdentity);
            loader.ResetConfiguredRoadPresentation(position.X,position.Z);
            if(staged is not null)loader.ActivateStagedRenderOrder();
            var avatar=stagedActors?.Hero??new ActorView();
            if(stagedActors is null){candidate.AddChild(avatar);if(options.SourceMotionEnabled||options.All31MotionEnabled)avatar.InitializeNewWorldMotionHero(1,OrdinaryHeroDisplayName,Colors.White);else avatar.Initialize(1,OrdinaryHeroDisplayName,TrainingAssets.Model,Colors.White);}
            else{stagedActors.RequireMount(candidate,loader,position);avatar.ActivatePreparedSourceOrder();}
            ConfigureHeroMotion(avatar,loader.UsesExperimentalPointRoad);avatar.UpdateState(loader.RenderConfiguredActorPosition(position.X,position.Z),false,PlayerHealthHeroDead,true);
            var view=stagedActors?.View??new NewConfiguredWorldPresentation();if(stagedActors is null)candidate.AddChild(view);
            long epoch=position.MapEpoch;
            if(stagedActors is not null)view.ActivatePreparedActors();
            else view.Mount(loader,row.ClientMapId,epoch,
                roster.Where(e=>!e.Entity.IsPortal).Select(s=>{var e=s.Entity;var resource=NewConfiguredPresentationPolicy.KnownResource(e.PrototypeId,e.ModelId);return new NewConfiguredEntityPresentation(e.EntityId,e.ClientMapId,e.PrototypeId,e.ModelId,e.Name,e.Role,e.X,e.Y,e.Z,e.Heading,resource??"",resource is not null,false,e.SourceId,s.Generation,s.Alive);}),
                portals.Select(s=>{var p=s.Portal;var source=roster.FirstOrDefault(e=>e.Entity.IsPortal&&e.Entity.SourceId==p.SpawnId)?.Entity;return new NewConfiguredPortalPresentation(p.Key,p.SourceClientMapId,p.SpawnId,p.PrototypeId,p.Name,p.X,source?.Y??0,p.Z,source?.Heading??0,p.TargetClientMapId,s.Available,s.Code);}),
                expected=>!exiting&&position?.MapEpoch==expected);
            var cam=new Camera3D{Name="ConfiguredWorldCamera",Projection=Camera3D.ProjectionType.Orthogonal,Size=loader.CameraSize,Near=.001f,Far=20.001f,RotationDegrees=new Vector3(-90,0,0),Current=true,Position=avatar.Position+new Vector3(0,14.001f,0)};candidate.AddChild(cam);
            if(staged is not null){stagedActors!.MarkTransferred();candidate.ProcessMode=ProcessModeEnum.Inherit;}
            world=candidate;map=loader;hero=avatar;camera=cam;presentation=view;mountedEpoch=epoch;mapFacingMountedMap=row.ClientMapId;candidate.Visible=true;ready=true;
            if(options.All31CombatEnabled)BindAll31Map();
            if(options.CombatEnabled){if(CombatContext is not { } context||combatRegistry is null)throw new InvalidDataException("combat_mount_inputs");combatClient.Bind(context,combatRegistry,roster);view.AdmitNewCombatTargets(combatRegistry.Rows.Keys.ToArray());combatPendingAt=combatClock.GetTimestamp();}
            var catalog=BuildWorldMapCatalog();
            worldMapRuntimeCatalog=catalog;worldMap.SetCatalog(catalog);worldMap.SetLocation(position.ClientMapId,position.X,position.Z,position.MapEpoch);
            worldMap.BindMapFacingOwner(position.ClientMapId,position.MapEpoch,avatar.GetInstanceId());if(ExplorerStopProfile)explorerMinimap?.BindOwner(position.ClientMapId,position.MapEpoch,avatar.GetInstanceId());else explorerMinimap?.RetireOwner();
            status.Text=(admittedKillExperience is not null?"NEW schema24限定击杀经验新档；真实已提交经验与任务共用升级账本 · ":trainingEquipmentNegotiated?"NEW schema14训练伤害新建存档；攻击输入与装备状态以服务端确认为准，可能未命中 · ":options.KillTaskEnabled?"NEW 来源 Talk + Kill 测试：先完成同根对白前置，再记录普通怪物真实死亡；前言只读，进度仅取服务端 · ":SourceTalkFamilyEnabled?"NEW schema8来源对白任务族；职业由本次fresh配置选择；同根累计获得/可用经验分别显示 · ":options.GenericTalkEnabled?"NEW schema8职业2/源1204新建测试；同根经验与手动升级，不改HP/成长 · ":options.ManualLevelEnabled?"NEW真实schema5手动升级；只同存档回执余额，当前等级读派生账本；不改HP/成长 · ":"")+(options.All31MotionEnabled?"NEW全图来源动作候选；真实完成信号结束尸体；非原战斗时序 · ":"")+(options.SourceMotionEnabled?"NEW来源动作候选；原空手/部分无赖骨骼，回执后同播非原战斗时序 · ":"")+(options.All31CombatEnabled?(trainingEquipmentNegotiated?"NEW全31训练战斗；HP100/750ms，命中与伤害由服务端计算，末击不超过剩余HP；只读与复活限制遵循来源 · ":"NEW全31源标记保守战斗；固定HP100/每击25/750ms，9只读实体无HP，禁止复活遵循来源 · "):"")+(options.CombatEnabled?"NEW限图1源怪1087固定战斗；HP100/每击25/750ms，非原版数值 · ":"")+$"{row.DisplayName} · NEW 世界：已接入{playable.Count}图；配置目录{configuration.Maps.Length}条（非实装总数） · 点击行走 / 传送NPC / M世界地图"+(row.ExperimentalNavigation is null?"":$" · NEW{row.ClientMapId} 点角色 radius=0；非原NavMesh；未恢复半径/高度/动态障碍");
        }
        catch{candidate.QueueFree();throw;}
    }
    // NEW native-map display buffering: only already-received server points are replayed.
    // The two source-road maps retain their separate path/height presentation owner.
    private static void ConfigureHeroMotion(ActorView avatar,bool usesSourceRoad)
    {
        if(usesSourceRoad)return;
        avatar.ConfigureSnapshotMotion((float)NewConfiguredWorldContract.Speed, stopWhenCaughtUp:true);
        // Consume the display buffer before Main follows the hero with the camera.
        // Packets drained by Main become available on the following display frame.
        avatar.ProcessPriority=-1;
    }
    private WorldMapCatalog BuildWorldMapCatalog()
    {
        bool TravelBlocked(uint id)=>options?.SourceContracts is not null&&NewConfiguredMapSourceContracts.RequiresTravelAdmission(id);
        bool Allowed(uint id)=>playable.Contains(id)&&(options?.CombatEnabled!=true||id==1)&&FieldMapAllowed(id);
        var ids=configuration!.Maps.Select(m=>m.ClientMapId).ToHashSet();
        var detail=new Dictionary<string,WorldMapCatalogPortal>(StringComparer.Ordinal);
        foreach(var e in populationInfo!.Configuration.Entities.Where(e=>ids.Contains(e.ClientMapId)&&e.IsPortal&&e.DestinationMapId is not null&&ids.Contains(e.DestinationMapId.Value)))
        {
            string key="NEW-source-portal:"+e.ClientMapId+":"+e.SourceId;
            detail[key]=new(key,e.ClientMapId,e.SourceId,e.Name,e.X,e.Z,e.DestinationMapId!.Value,e.PlacementPolicy,false,TravelBlocked(e.ClientMapId)||TravelBlocked(e.DestinationMapId.Value)?"原版进出资格未验证；不可传送":"只读资料；当前地图尚未接入此传送点"){AvailabilityKnown=TravelBlocked(e.ClientMapId)||TravelBlocked(e.DestinationMapId.Value)||!Allowed(e.ClientMapId)||!Allowed(e.DestinationMapId.Value)||e.SourceMapType!=1||(e.DestinationMapType??1)!=1};
        }
        foreach(var source in configuration.Maps.Where(m=>Allowed(m.ClientMapId)&&!TravelBlocked(m.ClientMapId)))
        foreach(var target in configuration.Maps.Where(m=>Allowed(m.ClientMapId)&&!TravelBlocked(m.ClientMapId)&&m.ClientMapId!=source.ClientMapId))
        {
            string key=$"NEW-guide:{source.ClientMapId}:{target.ClientMapId}";
            detail[key]=new(key,source.ClientMapId,0xE0000000u+source.ClientMapId,"四海传送使",NewConfiguredWorldNavigationPolicy.ConfiguredEntry(source).X,NewConfiguredWorldNavigationPolicy.ConfiguredEntry(source).Z,target.ClientMapId,"NEW-configured-map-guide-network-v1",false,"需先进入来源地图");
        }
        foreach(var s in portals.Where(s=>ids.Contains(s.Portal.SourceClientMapId)&&ids.Contains(s.Portal.TargetClientMapId)))
        {var p=s.Portal;detail[p.Key]=new(p.Key,p.SourceClientMapId,p.SpawnId,p.Name,p.X,p.Z,p.TargetClientMapId,p.Rule,s.Available&&!TravelBlocked(p.SourceClientMapId)&&!TravelBlocked(p.TargetClientMapId)&&options?.CombatEnabled!=true,TravelBlocked(p.SourceClientMapId)||TravelBlocked(p.TargetClientMapId)?"原版进出资格未验证；不可传送":options?.CombatEnabled==true?"NEW战斗固定地图1；跨图请使用原只读模式":s.Code);}
        return new WorldMapCatalog(catalogHash,
            configuration.Maps.Select(m=>new WorldMapCatalogMap(m.ClientMapId,m.DisplayName,0,SourceTalkFamilyEnabled?(m.ClientMapId==1?"NEW来源对白任务族：当前配置源地图1，跨图关闭":"本次任务族测试仅开放源地图1；其他已接入地图请使用普通模式，不代表资源缺失"):options?.FieldAiEnabled==true?(FieldMapAllowed(m.ClientMapId)?ActiveFieldMapRestrictionNotice:"当前NEW野外配置未包含此图；仅配置参考"):options?.CombatEnabled==true&&m.ClientMapId!=1?"当前NEW战斗实验未接入；请用原31图只读模式":Allowed(m.ClientMapId)?(m.ExperimentalNavigation is null?"NEW 已接入（原GS映射未恢复）":$"NEW{m.ClientMapId} 隔离点角色实验；radius=0，非原NavMesh，未恢复高度/动态阻挡"):m.ExperimentalNavigation is not null?$"NEW {m.ClientMapId}源道路点角色候选；非原NavMesh，待引擎验收（未接入）":"当前资源集未匹配；配置参考（未接入）")),
            detail.Values,
            populationInfo.Configuration.Entities.Where(e=>ids.Contains(e.ClientMapId)).Select(e=>new WorldMapCatalogNpc(e.ClientMapId,e.SourceId,e.Name,e.X,e.Z,e.IsMonster,e.IsPortal?"传送点；缺少目的地时不可通行":"模型未确认时用无赖占位",SourceNpc:e.IsNpc,EntityId:e.EntityId,PrototypeId:e.PrototypeId,SourceRecordSha256:e.SourceRecordSha256)));
    }
    private void SelectPortal(WorldMapPortalSelection selection)
    {
        if(taskNavigationOwnCall==0)CancelRecordedTaskNavigation();
        if(!PlayerHealthAllowsAction)return;
        CloseNpc();
        if(!FieldPortalTravelAllowed){status.Text=ActiveFieldMapRestrictionNotice;return;}
        if(options?.CombatEnabled==true){status.Text="NEW战斗实验固定地图1；跨图请使用原31图只读模式";return;}
        if(!ready||travelSent||position is null||selection.OwnerEpoch!=mountedEpoch||selection.SourceMapId!=position.ClientMapId)return;
        var portal=portals.FirstOrDefault(s=>s.Portal.Key==selection.Key&&s.Portal.SpawnId==selection.SpawnId);
        if(portal is null||!FieldPortalMemberAllowed(portal.Portal))return;
        if(!portal.Available){status.Text=NewConfiguredPortalFeedback.Blocked(portal.Code);return;}
        worldMap.Close();pendingPortal=portal.Portal.Key;travelSent=false;queuedMove=null;
        var p=portal.Portal;
        if(commandRevision is not null||!PortalContactReady(p))Move(p.X,p.Z,preservePortal:true);
    }
    private long moveDispatchGeneration;
    private void Move(double x,double z,bool preservePortal=false,Func<bool>? admission=null)
    {
        long dispatch=++moveDispatchGeneration;
        bool Current()=>admission is null||dispatch==moveDispatchGeneration&&admission();
        if(!Current())return;
        worldMap?.ClearPointWalkFeedback();
        if(!Current())return;
        if(taskNavigationOwnCall==0)CancelRecordedTaskNavigation();
        if(!Current())return;
        CancelClickAttackForUserAction();
        if(!Current()||!PlayerHealthAllowsAction)return;
        CloseNpc();
        if(!Current()||!PlayerHealthAllowsAction||!ready||travelSent||position is null)return;
        if(!preservePortal)pendingPortal=null;
        queuedMove=(x,z);FlushMove();
    }
    private void FlushMove()
    {
        if(!PlayerHealthAllowsAction||!ready||travelSent||position is null||commandRevision is not null||queuedMove is not{ } target)return;
        queuedMove=null;commandRevision=position.Revision;commandEpoch=position.MapEpoch;
        var transport=connection;var lease=transport.CaptureReceiveLease();
        moveAckTicket=new(transport,generation,lease.Generation,position.MapEpoch,position.Revision,System.Environment.TickCount64);
        _=transport.SendAsync(NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(position.MapEpoch,position.Revision,target.X,target.Z));
    }
    public override void _UnhandledInput(InputEvent input)
    {
        if(gracefulExitStarted){GetViewport().SetInputAsHandled();return;}
        if(default1267State.IsOpen){if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape})CloseDefault1267();GetViewport().SetInputAsHandled();return;}
        if(RecordedQuestJournalOpen){if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape})CloseRecordedQuestJournal();GetViewport().SetInputAsHandled();return;}
        if(TrainingEquipmentOpen){if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape})CloseTrainingEquipment();GetViewport().SetInputAsHandled();return;}
        if(CharacterOpen){if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape})CloseCharacter();GetViewport().SetInputAsHandled();return;}
        if(InventoryOpen){if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape})inventoryView!.CloseTop();GetViewport().SetInputAsHandled();return;}
        if(HandleInventoryShortcut(input))return;
        if(!PlayerHealthAllowsAction||!TalkFamilyWorldAdmitted||!ready||position is null||camera is null||presentation is null)return;
        if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}&&npcClient.Pending is not null){CloseNpc();GetViewport().SetInputAsHandled();return;}
        if(questClient.IsOpen||quest1202.IsOpen||guide1203.IsOpen||manualLevel.IsOpen||GenericTalkOpen){if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.M}){CloseNpc();worldMap.Toggle();GetViewport().SetInputAsHandled();}else if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}){CloseNpc();GetViewport().SetInputAsHandled();}return;}
        if(npcView.IsOpen){if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}){CloseNpc();GetViewport().SetInputAsHandled();}return;}
        if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.M}){CloseNpc();worldMap.Toggle();GetViewport().SetInputAsHandled();return;}
        if(worldMap.IsOpen){if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}){worldMap.Close();GetViewport().SetInputAsHandled();}return;}
        if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}&&NewConfiguredPortalFeedback.CanCancelIntent(pendingPortal is not null,travelSent))
        {pendingPortal=null;queuedMove=null;presentation.RefreshPortalFeedback(null,false);status.Text="已取消传送意图；已发送的步行仍由服务器处理，不会自动传送";GetViewport().SetInputAsHandled();return;}
        if(HandleCancelBasicAttackShortcut(input))return;
        if(HandleTargetCycleShortcut(input))return;
        if(HandleNearestBasicAttackShortcut(input))return;
        if(HandleObservedPreparedStrikeShortcut(input))return;
        if(HandlePreparedStrikeShortcut(input))return;
        if(HandleBasicAttackShortcut(input))return;
        if(input is not InputEventMouseButton{Pressed:true,ButtonIndex:MouseButton.Left} click)return;
        if(presentation.TryPickPortal(camera,click.Position,out var key))
        {
            var p=portals.Single(s=>s.Portal.Key==key).Portal;
            if(portals.Count(s=>s.Portal.SpawnId==p.SpawnId)>1){CloseNpc();worldMap.Open();status.Text="四海传送使：在世界地图当前地图详情中选择目的地（NEW 临时路线）";}
            else SelectPortal(new(key,p.SourceClientMapId,p.SpawnId,position.MapEpoch));
        }
        else if(npcSource is not null&&presentation.TryPickNpc(camera,click.Position,out uint npcId))RequestNpcInteraction(npcId);
        else if(options?.All31CombatEnabled==true&&presentation.TryPickAll31Monster(camera,click.Position,out uint all31Monster))RequestClickAttack(all31Monster);
        else if(options?.CombatEnabled==true&&presentation.TryPickCombatMonster(camera,click.Position,out uint monsterId))AttackMonster(monsterId);
        else
        {
            var origin=camera.ProjectRayOrigin(click.Position);var direction=camera.ProjectRayNormal(click.Position);
            if(Math.Abs(direction.Y)>.000001){float t=-origin.Y/direction.Y;if(t>=0){var p=origin+direction*t;Move(p.X,-p.Z);}}
        }
        GetViewport().SetInputAsHandled();
    }
    private void AttackMonster(uint entityId)
    {
        if(!PlayerHealthAllowsAction||!ready||position is null||presentation is null||CombatContext is not { } context||travelSent||commandRevision is not null||queuedMove is not null)return;
        bool inputAllowed=!TrainingEquipmentOpen&&!worldMap.IsOpen&&!npcView.IsOpen&&!questClient.IsOpen&&!quest1202.IsOpen&&!guide1203.IsOpen&&!manualLevel.IsOpen&&!GenericTalkOpen;
        var request=combatClient.TryAttack(entityId,position.Revision,context,inputAllowed);
        if(request is null){status.Text="NEW战斗：等待完整服务器状态/上次响应，或目标已死亡；未发送攻击";return;}
        CloseNpc();pendingPortal=null;presentation.SelectNewCombatTarget(entityId);combatPendingAt=combatClock.GetTimestamp();
        ObserveSourceMotionIssued(request);ObserveFixedNumberIssued(request);
        _=connection.SendAsync(NewConfiguredCombatProtocol.Attack,request);
        status.Text="NEW固定规则攻击请求已发送；HP/死亡仅以服务器完整快照为准，模型为无赖占位";
    }
    private void AcceptCombatHealth(NewConfiguredCombatHealthPage value)
    {
        if(!ready||options?.CombatEnabled!=true||CombatContext is not { } context||presentation is null)throw new InvalidDataException("combat_health_before_admission");
        bool wasPending=combatClient.HealthPending||combatClient.AttackPending;
        if(!wasPending)combatPendingAt=combatClock.GetTimestamp();
        if(combatClient.AcceptHealth(value,context))
        {
            var completeRows=combatClient.Published.Values.ToArray();
            presentation.ApplyNewCombatSnapshot(context.MapEpoch,completeRows);
            ObserveFixedNumberHealth(completeRows);ObserveSourceMotionHealth(completeRows); // Presentation only AFTER full upstream admission + HP application.
        }
    }
    private void AcceptCombatResult(NewConfiguredCombatResult value)
    {
        if(!ready||options?.CombatEnabled!=true||CombatContext is not { } context)throw new InvalidDataException("combat_result_before_admission");
        if(combatClient.AcceptResult(value,context))
        {ObserveFixedNumberResult(value);ObserveSourceMotionResult(value);status.Text="NEW战斗服务器："+value.Code+"；不从结果包推算HP或任务击杀";}
    }
    private void CloseReadOnlyNpc(){CloseNpcStatus();npcClient.Cancel();npcView?.Close();}
    private void CloseNpc()=>CloseNpc(false,null);
    private void CloseNpc(bool localOnly,MoveAckRetirement? retirement)
    {
        if(!MoveAckCleanupCurrent(retirement))return;
        CloseDefault1267();if(!MoveAckCleanupCurrent(retirement))return;
        CloseTrainingEquipment(!localOnly);if(!MoveAckCleanupCurrent(retirement))return;
        defaultGenericView?.Invalidate(!localOnly);if(!MoveAckCleanupCurrent(retirement))return;
        defaultKillView?.Invalidate(!localOnly);if(!MoveAckCleanupCurrent(retirement))return;
        defaultGuide1206View?.Invalidate(!localOnly);if(!MoveAckCleanupCurrent(retirement))return;
        CancelNpcApproach();if(!MoveAckCleanupCurrent(retirement))return;
        genericTalk?.Invalidate(!localOnly);if(!MoveAckCleanupCurrent(retirement))return;
        talkFamilyView?.Invalidate(!localOnly);if(!MoveAckCleanupCurrent(retirement))return;
        ClearKillTaskContact(!localOnly);if(!MoveAckCleanupCurrent(retirement))return;
        manualLevel?.Cancel(!localOnly);if(!MoveAckCleanupCurrent(retirement))return;
        CancelSourceMotion();if(!MoveAckCleanupCurrent(retirement))return;
        CloseReadOnlyNpc();if(!MoveAckCleanupCurrent(retirement))return;
        questClient?.Invalidate(!localOnly);if(!MoveAckCleanupCurrent(retirement))return;
        quest1202?.Invalidate();if(!MoveAckCleanupCurrent(retirement))return;
        guide1203?.Cancel(!localOnly);if(!MoveAckCleanupCurrent(retirement))return;
    }
    private void OpenNpc(uint id)
    {
        if(!PlayerHealthAllowsAction||!ready||position is null||npcSource is null||travelSent||commandRevision is not null)return;
        var state=roster.SingleOrDefault(x=>x.Entity.EntityId==id&&x.Entity.IsNpc&&x.Alive);if(state is null)return;
        CloseNpc();pendingPortal=null;queuedMove=null;
        var npcOpenTransport=connection;int npcOpenOwner=generation,npcOpenReceiveGeneration=npcOpenTransport.CaptureReceiveLease().Generation;
        var npcOpenRequest=npcClient.Open(position,state);
        var npcOpenSend=npcOpenTransport.SendAsync(NewConfiguredNpcReadProtocol.Open,npcOpenRequest);
        status.Text=defaultGenericNegotiated?"NEW 默认同根配置任务：菜单只打开服务端核验；1201/1202/1203保留原独立权威，资格/能力/奖励均以服务端为准":SourceTalkFamilyEnabled?"NEW来源对白任务族：核验真实NPC/角色/范围；既有1201/1202/1203独立核验保留，其余未知任务仍只读":options?.All31CombatEnabled==true&&position.ClientMapId!=1?"本图NPC来源只读；任务1201/1202/1203仅在源地图1执行":options?.GuideEnabled==true?"NEW NPC：1201/1202/1203独立核验；1203仅NEW地点替代，未恢复原陪同/战斗剧情":options?.CombatEnabled==true?"NEW NPC：1201/1202为独立服务端核验入口，其余来源菜单只读":options?.QuestPolicy is null?"NEW NPC：正在核验来源身份与距离；只读资料，不接取/完成任务":"NEW NPC：正在核验来源身份与距离；仅任务1201可进入独立NEW核验界面，其余任务/功能只读";
        if(!npcOpenSend.IsFaulted&&!npcOpenSend.IsCanceled)PresentNpcReadPending(npcOpenRequest,npcOpenOwner,npcOpenTransport,npcOpenReceiveGeneration);
    }
    private void ReadNpc(string key,int page)
    {
        if(!PlayerHealthAllowsAction||!ready||position is null||npcClient.Pending is not null||npcClient.Menu is null)return;
        if(NewConfiguredNpcReadExpiryNotice.TryExpire(npcClient,out string npcExpiryNotice)){CloseNpc();status.Text=npcExpiryNotice;return;}
        if(TryOpenDefault1267Choice(key))return;
        if(TryOpenDefaultGenericChoice(key)||TryOpenKillTaskChoice(key)||TryOpenTalkFamilyChoice(key))return;
        if(options?.GenericTalkEnabled==true&&position.ClientMapId==1&&key is "quest:1204:publisher" or "quest:1204:verifier")
        {var target=roster.SingleOrDefault(x=>x.Entity.EntityId==npcClient.Menu.EntityId&&x.Alive&&x.Entity.IsNpc);if(target is null)return;CloseNpc();worldMap.Close();genericTalk.Activate(target);return;}
        if(options?.QuestPolicy is not null&&position.ClientMapId==1&&key is "quest:1201:publisher" or "quest:1201:verifier")
        {
            var target=roster.SingleOrDefault(x=>x.Entity.EntityId==npcClient.Menu.EntityId&&x.Alive&&x.Entity.IsNpc);
            if(target is null)return;CloseNpc();worldMap.Close();questClient.Activate(target,position);return;
        }
        if(AnyCombat&&position.ClientMapId==1&&key is "quest:1202:publisher" or "quest:1202:verifier")
        {
            var target=roster.SingleOrDefault(x=>x.Entity.EntityId==npcClient.Menu.EntityId&&x.Alive&&x.Entity.IsNpc);
            if(target is null)return;CloseNpc();worldMap.Close();quest1202.Activate(target,position);return;
        }
        if(options?.GuideEnabled==true&&position.ClientMapId==1&&key is "quest:1203:publisher" or "quest:1203:verifier")
        {
            var target=roster.SingleOrDefault(x=>x.Entity.EntityId==npcClient.Menu.EntityId&&x.Alive&&x.Entity.IsNpc);
            if(target is null)return;CloseNpc();worldMap.Close();guide1203.OpenNpc(target,key.EndsWith(":publisher",StringComparison.Ordinal)?NewConfiguredGuideAction.Accept:NewConfiguredGuideAction.Submit);return;
        }
        CloseNpcStatus();npcView.SetPending(true);
        var npcReadTransport=connection;int npcReadOwner=generation,npcReadReceiveGeneration=npcReadTransport.CaptureReceiveLease().Generation;
        var npcReadRequest=npcClient.Read(position,key,page);
        _=npcReadTransport.SendAsync(NewConfiguredNpcReadProtocol.Read,npcReadRequest);
        PresentNpcReadPending(npcReadRequest,npcReadOwner,npcReadTransport,npcReadReceiveGeneration);
    }
    private void AcceptNpc(NewConfiguredNpcReadResult value)
    {
        // Full issued target/key/page correlation; late canceled/retired requests cannot reopen any panel.
        if(!ready||position is null||npcSource is null)return;
        bool npcHadPending=npcClient.Pending is not null,npcHadMenu=npcClient.Menu is not null;
        if(!npcClient.Accept(value,position,roster,npcSource))
        {if(npcClient.Pending is null&&npcClient.Menu is null){CloseReadOnlyNpc();if(npcHadPending||npcHadMenu)status.Text=NewConfiguredNpcReadExpiryNotice.ForExpired(npcHadPending,npcHadMenu);}return;}
        worldMap.Close();if(!ShowNpcStatus(value,null))return;RequestNpcStatus(value);
        status.Text=value.NpcName+(defaultGenericNegotiated?" · 配置任务仅核验入口；接取/对白确认/提交须在原任务界面显式操作并获服务端准许":SourceTalkFamilyEnabled?" · 配置任务进入来源对白任务族核验；既有1201/1202/1203保留独立核验，其余未实现菜单只读":options?.All31CombatEnabled==true&&position?.ClientMapId!=1?" · 本图来源只读；1201/1202/1203仅源地图1执行":options?.GuideEnabled==true?" · 1201/1202/1203独立核验；1203仅NEW地点替代，未执行原剧情":options?.CombatEnabled==true?" · 来源菜单不执行；任务1201/1202可进入NEW服务端核验，其余任务/功能仍只读":options?.QuestPolicy is null?" · NEW 来源只读交互：任务条件/接取/完成/奖励未实现":" · 来源菜单只读；任务1201可进入NEW核验界面，其余任务/功能未实现");
    }
    private void ClearWorld(bool preserveTaskNavigation=false,MoveAckRetirement? retirement=null)
    {
        if(!MoveAckCleanupCurrent(retirement))return;
        RetireNativeMapLoading();if(!MoveAckCleanupCurrent(retirement))return;
        ClearDefault1267World();if(!MoveAckCleanupCurrent(retirement))return;
        worldMap?.RetireSourcePointOwner();if(!MoveAckCleanupCurrent(retirement))return;
        ClearCombatNumbers();if(!MoveAckCleanupCurrent(retirement))return;
        if(!preserveTaskNavigation)CancelRecordedTaskNavigation();if(!MoveAckCleanupCurrent(retirement))return;
        RetireOrdinaryWarning(retirement is null);if(!MoveAckCleanupCurrent(retirement))return;
        RetireOrdinaryMotionEntry();if(!MoveAckCleanupCurrent(retirement))return;
        CloseRecordedQuestJournal(false);if(!MoveAckCleanupCurrent(retirement))return;
        CloseTrainingEquipment(false);if(!MoveAckCleanupCurrent(retirement))return;
        RetireInventory();if(!MoveAckCleanupCurrent(retirement))return;
        CancelClickAttack();if(!MoveAckCleanupCurrent(retirement))return;
        if(OrdinaryPlayerLifeEnabled)manualLevel?.SuspendWorldEntryReads();if(!MoveAckCleanupCurrent(retirement))return;
        ClearFieldManualEntry();if(!MoveAckCleanupCurrent(retirement))return;
        ClearTalkFamilyEntry();if(!MoveAckCleanupCurrent(retirement))return;
        ClearKillTaskContact(false);if(!MoveAckCleanupCurrent(retirement))return;
        playerHealthRosterAck.Clear();if(!MoveAckCleanupCurrent(retirement))return;
        ClearSourceMotion();if(!MoveAckCleanupCurrent(retirement))return;
        CloseNpc(retirement is not null,retirement);if(!MoveAckCleanupCurrent(retirement))return;
        combatClient.Reset();if(!MoveAckCleanupCurrent(retirement))return;
        ClearAll31Map();if(!MoveAckCleanupCurrent(retirement))return;
        presentation?.Clear();if(!MoveAckCleanupCurrent(retirement))return;
        moveAckTicket=null;
        if(world is{ } retired&&GodotObject.IsInstanceValid(retired))
        {
            retired.Visible=false;if(!MoveAckCleanupCurrent(retirement))return;
            if(retirement is null){retired.GetParent()?.RemoveChild(retired);retired.QueueFree();}
            else
            {
            if(GodotObject.IsInstanceValid(retired)&&!retired.IsQueuedForDeletion())retired.GetParent()?.RemoveChild(retired);
            if(!MoveAckCleanupCurrent(retirement))return;
            if(GodotObject.IsInstanceValid(retired)&&!retired.IsQueuedForDeletion())retired.QueueFree();
            if(!MoveAckCleanupCurrent(retirement))return;
            }
        }
        worldMap?.RetireMapFacingOwner();if(!MoveAckCleanupCurrent(retirement))return;
        explorerMinimap?.RetireOwner();if(!MoveAckCleanupCurrent(retirement))return;
        mapFacingMountedMap=0;world=null;map=null;hero=null;camera=null;presentation=null;mountedEpoch=0;ready=false;
    }
    private void RefreshMapFacing()
    {
        if(worldMap is null)return;
        if(!ready||position is not{} p||mountedEpoch!=p.MapEpoch||map is null||mapFacingMountedMap!=p.ClientMapId||
            hero is null||!GodotObject.IsInstanceValid(hero)||hero.IsQueuedForDeletion()||!hero.IsInsideTree()||
            world is null||!GodotObject.IsInstanceValid(world)||world.IsQueuedForDeletion()||!world.IsInsideTree()||!world.IsAncestorOf(hero))
        {worldMap.HideMapFacing();return;}
        worldMap.UpdateMapFacing(p.ClientMapId,p.MapEpoch,hero.GetInstanceId(),hero.DisplayHeadingRadians);
    }
    private void Fail(string reason)=>Fail(reason,null);
    private void Fail(string reason,MoveAckRetirement? retirement)
    {
        if(retirement is null&&moveAckRetirement is not null)return;
        if(!MoveAckCleanupCurrent(retirement))return;
        if(gracefulExitStarted){RecordGracefulApplicationFault(reason);return;}
        moveAckTicket=null;
        travelResults.Retire();if(!MoveAckCleanupCurrent(retirement))return;
        RetireDefault1267Session();if(!MoveAckCleanupCurrent(retirement))return;
        RetireExplorerStop();if(!MoveAckCleanupCurrent(retirement))return;
        if(retirement is not null)RetireOrdinaryWarning(false);if(!MoveAckCleanupCurrent(retirement))return;
        RetireLobby();if(!MoveAckCleanupCurrent(retirement))return;
        RetireOrdinaryMotionSession();if(!MoveAckCleanupCurrent(retirement))return;
        defaultGenericNegotiated=false;if(!MoveAckCleanupCurrent(retirement))return;
        defaultGenericView?.Invalidate(false);if(!MoveAckCleanupCurrent(retirement))return;
        defaultKillView?.Invalidate(false);if(!MoveAckCleanupCurrent(retirement))return;
        defaultGuide1206View?.Invalidate(false);if(!MoveAckCleanupCurrent(retirement))return;
        RetirePlayerHealthSession();if(!MoveAckCleanupCurrent(retirement))return;
        npcStatusClient.Invalidate();if(!MoveAckCleanupCurrent(retirement))return;
        manualLevel?.Invalidate();if(!MoveAckCleanupCurrent(retirement))return;
        guide1203?.Invalidate();if(!MoveAckCleanupCurrent(retirement))return;
        guideServerGeneration=0;combatJoined=false;if(retirement is null)generation++;
        connecting=false;ready=false;position=null;pendingPortal=null;travelSent=false;queuedMove=null;commandRevision=null;
        if(retirement is null)connection.Disconnect(false);
        if(!MoveAckCleanupCurrent(retirement))return;
        worldMap?.Close();if(!MoveAckCleanupCurrent(retirement))return;
        ClearWorld(false,retirement);if(!MoveAckCleanupCurrent(retirement))return;
        status.Text="NEW 世界未就绪："+reason;if(!MoveAckCleanupCurrent(retirement))return;
        GD.PushWarning(status.Text);
    }
    public override void _ExitTree(){moveAckTicket=null;RetireNativeMapLoading();travelResults.Retire();npcReadPendingNotice=null;if(gracefulExitStarted){ExitGracefulTree();return;}RetireDefault1267Session();RetireRecordedQuestJournalSession();RetireTrainingEquipmentSession();RetireOrdinaryWarningSession();RetireLobby();RetireOrdinaryMotionSession();defaultGenericNegotiated=false;defaultGenericView?.Invalidate(false);defaultKillView?.Invalidate(false);defaultGuide1206View?.Invalidate(false);CancelNpcApproach();genericTalk?.Invalidate(false);talkFamilyView?.Invalidate(false);ClearKillTaskContact(false);ClearTalkFamilyEntry();playerHealthRosterAck.Clear();playerHealth.Invalidate();npcStatusClient.Invalidate();manualLevel?.Invalidate();ClearAll31Map();ClearSourceMotion();guide1203?.Invalidate();guideServerGeneration=0;combatClient.Reset();combatJoined=false;questClient?.Invalidate(false);exiting=true;generation++;connection.Dispose();presentation?.Clear();SourceModelLoader.Clear();}
}



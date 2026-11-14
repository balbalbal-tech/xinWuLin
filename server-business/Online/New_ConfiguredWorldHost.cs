using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// One authenticated local owner, one serialized authoritative session; no GS/maps_s/Lua entry.
public static partial class NewConfiguredWorldHost
{
    public static Task RunAsync(int port,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,
        NewConfiguredWorldTravel travel,NewConfiguredWorldSave save,CancellationToken stop,NewConfiguredNpcSourceCatalog? npcSource=null,bool npcStatusEnabled=false,bool inventoryReadEnabled=false,bool ordinaryWarningEnabled=false,bool travelResultEnabled=false)
 => RunAsync(port,catalog,population,travel,new NewConfiguredNativePersistence(save),stop,npcSource,npcStatusEnabled,inventoryReadEnabled,ordinaryWarningEnabled,travelResultEnabled:travelResultEnabled);
    public static async Task RunAsync(int port,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,
        NewConfiguredWorldTravel travel,INewConfiguredWorldPersistence save,CancellationToken stop,NewConfiguredNpcSourceCatalog? npcSource=null,bool npcStatusEnabled=false,bool inventoryReadEnabled=false,bool ordinaryWarningEnabled=false,bool travelResultEnabled=false)
    {
        if(inventoryReadEnabled&&save is not NewConfiguredManualLevelWorldSave)throw new InvalidOperationException("inventory_manual_level_owner_required");
        var listener=new TcpListener(IPAddress.Loopback,port);listener.Start(1);
        Console.WriteLine($"NEW configured world listening 127.0.0.1:{port}; local access-token file required; no legacy account or save migration.");
        try
        {
            while(!stop.IsCancellationRequested&&!save.IsFaulted)
            {
                using var socket=await listener.AcceptTcpClientAsync(stop);socket.NoDelay=true;
                try{await Serve(socket.GetStream(),catalog,population,travel,save,stop,npcSource,npcStatusEnabled,inventoryReadEnabled,ordinaryWarningEnabled,travelResultEnabled:travelResultEnabled);}
                catch(Exception e)when(e is IOException or SocketException or OperationCanceledException or InvalidDataException or JsonException or InvalidOperationException)
                {if(!stop.IsCancellationRequested)Console.WriteLine("CONFIGURED_WORLD_SESSION_CLOSED "+e.GetType().Name+":"+e.Message);}
            }
        }
        catch(OperationCanceledException)when(stop.IsCancellationRequested){}
        finally{listener.Stop();}
    }
    private static T Read<T>(Packet packet)
    {
        using var doc=JsonDocument.Parse(packet.Payload,new JsonDocumentOptions{MaxDepth=16});
        static void Unique(JsonElement value)
        {
            if(value.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in value.EnumerateObject()){if(!names.Add(p.Name))throw new InvalidDataException("configured_world_duplicate_field");Unique(p.Value);}}
            else if(value.ValueKind==JsonValueKind.Array)foreach(var v in value.EnumerateArray())Unique(v);
        }
        Unique(doc.RootElement);
        return JsonSerializer.Deserialize<T>(packet.Payload,NewConfiguredWorldContract.Json)??throw new InvalidDataException("configured_world_empty_request");
    }
    // HP revival alone drains bounded, strictly old, well-formed readonly observations.
    // No task/capability/write intent or duplicate Revive is ever executed or silently accepted here.
    private static long ReadPlayerReviveQueuedEpoch(Packet packet,NewConfiguredWorldPosition current,long connection,string instance,bool npcStatusAvailable,bool manualAvailable,string? prototypePolicyIdentity=null,bool fullRoster=false,bool mapScoped=false)
    {
        long epoch,revision;uint map;
        if(packet.Opcode==NewNpcQuestStatusProtocol.Request&&npcStatusAvailable)
        {
            var r=Read<NewNpcQuestStatusRequest>(packet);if(!NewNpcQuestStatusProtocol.Shape(r))throw new InvalidDataException("player_revive_queued_npc_shape");
            epoch=r.Epoch;revision=r.WorldRevision;map=r.Map;
        }
        else if(packet.Opcode==NewConfiguredFieldAiProtocol.Poll)
        {
            if(mapScoped)
            {
                var v4=NewConfiguredMapScopedFieldPresentation.DecodePoll(packet.Payload);var scope=v4.Scope;
                if(scope.ConnectionGeneration!=connection||scope.RuntimeMapId!=current.RuntimeMapId||scope.InstanceId!=instance||scope.PolicyIdentity!=prototypePolicyIdentity||scope.MapId!=current.ClientMapId||scope.MapEpoch>=current.MapEpoch||v4.WorldRevision>=current.Revision)throw new InvalidDataException("player_revive_queued_v4_field_owner_or_epoch");
                return scope.MapEpoch;
            }
            if(fullRoster)
            {
                var v3=NewConfiguredFieldPresentationV3.DecodePoll(packet.Payload);var scope=v3.Scope;
                if(scope.ConnectionGeneration!=connection||scope.RuntimeMapId!=current.RuntimeMapId||scope.InstanceId!=instance||scope.PolicyIdentity!=prototypePolicyIdentity||scope.MapId!=current.ClientMapId||scope.MapEpoch>=current.MapEpoch||v3.WorldRevision>=current.Revision)throw new InvalidDataException("player_revive_queued_v3_field_owner_or_epoch");
                return scope.MapEpoch;
            }
            if(prototypePolicyIdentity is not null)
            {
                var v2=NewConfiguredFieldPresentationV2.DecodePoll(packet.Payload);var scope=v2.Scope;
                if(scope.ConnectionGeneration!=connection||scope.RuntimeMapId!=current.RuntimeMapId||scope.InstanceId!=instance||scope.PolicyIdentity!=prototypePolicyIdentity||scope.MapId!=current.ClientMapId||scope.MapEpoch>=current.MapEpoch||v2.WorldRevision>=current.Revision)throw new InvalidDataException("player_revive_queued_v2_field_owner_or_epoch");
                return scope.MapEpoch;
            }
            var r=NewConfiguredFieldAiProtocol.Decode<NewFieldAiPoll>(packet.Payload);
            if(r.ConnectionGeneration!=connection||r.RuntimeMapId!=current.RuntimeMapId||r.InstanceId!=instance)throw new InvalidDataException("player_revive_queued_field_owner");
            epoch=r.MapEpoch;revision=r.WorldRevision;map=r.MapId;
        }
        else if(packet.Opcode==NewConfiguredManualLevelProtocol.Action&&manualAvailable)
        {
            var r=Read<NewManualLevelRequest>(packet);if(!NewConfiguredManualLevelProtocol.Shape(r)||r.Operation!=NewManualLevelOperation.Read)throw new InvalidDataException("player_revive_queued_manual_read_only");
            epoch=r.MapEpoch;revision=r.WorldRevision;map=r.MapId;
        }
        else throw new InvalidDataException("player_revive_queued_read_only");
        if(map!=current.ClientMapId||epoch>=current.MapEpoch||revision>=current.Revision)throw new InvalidDataException("player_revive_queued_old_scope_only");
        return epoch;
    }
    // Bounded by the existing 64 retired packets per roster page; never execute a retired ACK.
    internal static long ReadRetiredOrdinaryWarning(Packet packet,NewOrdinaryPlayerLifeState before)
    {
        var request=NewConfiguredOrdinaryWarningProtocol.Decode<NewOrdinaryWarningRequest>(packet.Payload);
        if(request.Identity.Scope!=before.Scope||request.Identity.LifeSequence!=before.LifeSequence)throw new InvalidDataException("ordinary_warning_retired_owner");
        return request.Identity.Scope.MapEpoch;
    }
    private static long ReadOrdinaryLifeQueuedEpoch(Packet packet,NewOrdinaryPlayerLifeState before)
    {
        if(packet.Opcode==NewConfiguredOrdinaryPlayerLifeProtocol.Read)
        {
            var r=NewConfiguredOrdinaryPlayerLifeProtocol.Decode<NewOrdinaryPlayerLifeRead>(packet.Payload);
            if(r.Scope!=before.Scope||r.WorldRevision<1||r.WorldRevision>before.WorldRevision)throw new InvalidDataException("ordinary_life_old_read_scope");return r.Scope.MapEpoch;
        }
        if(packet.Opcode==NewConfiguredManualLevelProtocol.Action)
        {
            var r=Read<NewManualLevelRequest>(packet);if(!NewConfiguredManualLevelProtocol.Shape(r)||r.Operation!=NewManualLevelOperation.Read||r.MapId!=before.Scope.MapId||r.MapEpoch!=before.Scope.MapEpoch||r.WorldRevision<1||r.WorldRevision>before.WorldRevision)throw new InvalidDataException("ordinary_life_old_manual_read");return r.MapEpoch;
        }
        if(packet.Opcode==NewNpcQuestStatusProtocol.Request)
        {
            var r=Read<NewNpcQuestStatusRequest>(packet);if(!NewNpcQuestStatusProtocol.Shape(r)||r.Map!=before.Scope.MapId||r.Epoch!=before.Scope.MapEpoch||r.WorldRevision<1||r.WorldRevision>before.WorldRevision)throw new InvalidDataException("ordinary_life_old_status_read");return r.Epoch;
        }
        throw new InvalidDataException("ordinary_life_roster_readonly_required");
    }
    // Ordinary Travel retires observations from the exact old owner, never queued writes.
    private static long RequireRetiredEquipmentRead(Packet packet,NewOrdinaryPlayerLifeState before,NewConfiguredWorldPosition current,NewDefault1267Agreement? agreement=null,NewKillExperienceAgreement? killExperience=null)
    {
        var r=NewTrainingEquipmentProtocol.DecodeRequest(packet.Payload,agreement,killExperience);var o=r.Owner;
        if(r.Operation!=NewTrainingEquipmentOperation.Read||o.CharacterId!=before.Scope.CharacterId||o.Connection!=before.Scope.ConnectionGeneration||o.Map!=before.Scope.MapId||o.Epoch!=before.Scope.MapEpoch||o.LifeSequence!=before.LifeSequence||o.WorldRevision>before.WorldRevision||current.MapEpoch!=checked(before.Scope.MapEpoch+1)||current.Revision!=checked(before.WorldRevision+1))throw new InvalidDataException("training_equipment_retired_read_only");
        return o.Epoch;
    }
    // Retired read only, exact old character/connection/life entry; never execute it.
    private static long RequireRetiredQuestLogRead(Packet packet,NewOrdinaryPlayerLifeState before,NewConfiguredWorldPosition current)
    {
        var o=NewRecordedQuestLogProtocol.DecodeRequest(packet.Payload).Owner;
        if(o.CharacterId!=before.Scope.CharacterId||o.ConnectionGeneration!=before.Scope.ConnectionGeneration||o.MapId!=before.Scope.MapId||o.MapEpoch!=before.Scope.MapEpoch||o.LifeSequence!=before.LifeSequence||o.WorldRevision>before.WorldRevision||current.MapEpoch!=checked(before.Scope.MapEpoch+1)||current.Revision!=checked(before.WorldRevision+1))throw new InvalidDataException("recorded_quest_log_retired_owner");
        return o.MapEpoch;
    }
    private static long ReadOrdinaryTravelQueuedEpoch(Packet packet,NewOrdinaryPlayerLifeState before,NewConfiguredWorldPosition current)
    {
        if(current.MapEpoch!=checked(before.Scope.MapEpoch+1)||current.Revision!=checked(before.WorldRevision+1))
            throw new InvalidDataException("ordinary_travel_read_transition");
        return ReadOrdinaryLifeQueuedEpoch(packet,before);
    }
    private static long ReadPlayerTransferQueuedEpoch(Packet packet,NewMapScopedPlayerHealthAuthority.TransferTicket ticket,NewConfiguredWorldPosition current,bool npcStatusAvailable,bool manualAvailable)
    {
        var before=ticket.Before;var scope=before.Scope;
        if(current!=ticket.Proposal.After||current.MapEpoch!=scope.MapEpoch+1||current.Revision!=before.WorldRevision+1)throw new InvalidDataException("player_transfer_drain_target_transition");
        long epoch,revision;uint map;
        if(packet.Opcode==NewNpcQuestStatusProtocol.Request&&npcStatusAvailable)
        {
            var r=Read<NewNpcQuestStatusRequest>(packet);if(!NewNpcQuestStatusProtocol.Shape(r))throw new InvalidDataException("player_transfer_queued_npc_shape");epoch=r.Epoch;revision=r.WorldRevision;map=r.Map;
        }
        else if(packet.Opcode==NewConfiguredFieldAiProtocol.Poll)
        {
            var r=NewConfiguredMapScopedFieldPresentation.DecodePoll(packet.Payload);var q=r.Scope;
            if(q.ConnectionGeneration!=scope.ConnectionGeneration||q.MapId!=scope.MapId||q.RuntimeMapId!=scope.RuntimeMapId||q.MapEpoch!=scope.MapEpoch||q.InstanceId!=scope.InstanceId||q.PolicyIdentity!=ticket.Bundle.RequireMap(scope.MapId).Identity)throw new InvalidDataException("player_transfer_queued_field_exact_source");epoch=q.MapEpoch;revision=r.WorldRevision;map=q.MapId;
        }
        else if(packet.Opcode==NewConfiguredManualLevelProtocol.Action&&manualAvailable)
        {
            var r=Read<NewManualLevelRequest>(packet);if(!NewConfiguredManualLevelProtocol.Shape(r)||r.Operation!=NewManualLevelOperation.Read)throw new InvalidDataException("player_transfer_queued_manual_read_only");epoch=r.MapEpoch;revision=r.WorldRevision;map=r.MapId;
        }
        else throw new InvalidDataException("player_transfer_queued_read_only");
        if(map!=scope.MapId||epoch!=scope.MapEpoch||revision<1||revision>before.WorldRevision)throw new InvalidDataException("player_transfer_queued_exact_old_source_only");return epoch;
    }
    // A legal readonly refresh can already be on the wire when collection Travel starts.
    // This is scoped to that exact retired source entry; it never executes a level write.
    private static long ReadCollectionTravelQueuedEpoch(Packet packet,NewConfiguredWorldPosition before,NewConfiguredWorldPosition current)
    {
        if(current.MapEpoch!=checked(before.MapEpoch+1)||current.Revision!=checked(before.Revision+1)||packet.Opcode!=NewConfiguredManualLevelProtocol.Action)
            throw new InvalidDataException("field_travel_queued_read_transition");
        var r=Read<NewManualLevelRequest>(packet);
        if(!NewConfiguredManualLevelProtocol.Shape(r)||r.Operation!=NewManualLevelOperation.Read||r.MapId!=before.ClientMapId||r.MapEpoch!=before.MapEpoch||r.WorldRevision>before.Revision)
            throw new InvalidDataException("field_travel_queued_old_manual_read_only");
        return r.MapEpoch;
    }
    internal static Task ServeSelected(Stream stream,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,
        NewConfiguredWorldTravel travel,NewConfiguredManualLevelWorldSave save,NewOrdinaryCharacterSelectionAuthorization selection,CancellationToken stop,NewConfiguredNpcSourceCatalog? npcSource,bool npcStatusEnabled=false,bool inventoryReadEnabled=false,bool ordinaryWarningEnabled=false,bool preparedStrikeEnabled=false,bool observedPreparedStrikeEnabled=false,bool travelResultEnabled=false)
        =>Serve(stream,catalog,population,travel,save,stop,npcSource,npcStatusEnabled,inventoryReadEnabled,ordinaryWarningEnabled,selection,preparedStrikeEnabled,observedPreparedStrikeEnabled,travelResultEnabled);
    private static async Task Serve(Stream stream,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,
        NewConfiguredWorldTravel travel,INewConfiguredWorldPersistence save,CancellationToken stop,NewConfiguredNpcSourceCatalog? npcSource,bool npcStatusEnabled,bool inventoryReadEnabled,bool ordinaryWarningEnabled=false,NewOrdinaryCharacterSelectionAuthorization? selection=null,bool preparedStrikeEnabled=false,bool observedPreparedStrikeEnabled=false,bool travelResultEnabled=false)
    {
        using var joinDeadline=CancellationTokenSource.CreateLinkedTokenSource(stop);joinDeadline.CancelAfter(TimeSpan.FromSeconds(15));
        var first=await FrameCodec.ReadAsync(stream,joinDeadline.Token);
        if(first?.Opcode!=NewConfiguredWorldContract.JoinRequest)throw new InvalidDataException("configured_world_join_required");
        var join=Read<NewConfiguredWorldJoinRequest>(first);
        var combatSave=save as NewConfiguredCombatWorldSave;var guideSave=save as NewConfiguredGuideWorldSave;var all31Save=save as NewConfiguredAll31WorldSave;var manualSave=save as NewConfiguredManualLevelWorldSave;bool all31Enabled=all31Save is not null||manualSave is not null;bool combatEnabled=combatSave is not null||guideSave is not null||all31Enabled;bool guideEnabled=guideSave is not null||all31Enabled;
        var default1267Selection=manualSave?.Default1267Selection;
        bool killExperienceRoot=manualSave?.Aggregate.IsKillExperienceProfile==true;
        bool killExperienceNegotiated=killExperienceRoot&&selection is not null&&join.KillExperience==NewKillExperienceAgreement.Current&&join.Default1267 is null&&!preparedStrikeEnabled&&!observedPreparedStrikeEnabled&&!travelResultEnabled&&manualSave!.DefaultGenericBinding is not null;
        if((killExperienceRoot||join.KillExperience is not null)&&!killExperienceNegotiated)
        {await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinResult,new NewConfiguredWorldJoinResult(false,"kill_experience_explicit_selected_identity_required",catalog.IdentitySha256,null),stop);return;}
        var killExperienceAgreement=killExperienceNegotiated?NewKillExperienceAgreement.Current:null;
        bool default1267Negotiated=default1267Selection is not null&&manualSave is not null&&default1267Selection.Matches(manualSave)&&selection is not null&&join.Default1267==NewDefault1267HostSession.Agreement(default1267Selection);
        if((default1267Selection is not null&&!default1267Negotiated)||(join.Default1267 is not null&&!default1267Negotiated))
        {await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinResult,new NewConfiguredWorldJoinResult(false,"default1267_explicit_selected_identity_required",catalog.IdentitySha256,null),stop);return;}
        var defaultGenericBinding=manualSave?.DefaultGenericBinding;
        bool defaultGenericNegotiated=defaultGenericBinding is not null&&join.DefaultGenericBindingIdentity==manualSave!.DefaultGenericIdentity;
        var genericBinding=manualSave?.GenericTalkBinding;var familyBinding=manualSave?.TalkFamilyBinding;var composite=manualSave?.TalkKill;
        string? genericMode=composite is not null?NewConfiguredKillTask.Mode:familyBinding is not null?NewConfiguredTalkFamily.Mode:genericBinding is not null?NewGenericTalk1204Protocol.Mode:null;string? genericIdentity=composite?.Input.Identity??familyBinding?.Identity??genericBinding?.Identity;
        bool mapScopedEnabled=manualSave?.IsRuntimeMapScopedProfile==true;var mapScopedConfiguration=manualSave?.MapScopedFieldConfiguration;
        uint fieldMap=mapScopedEnabled?save.Position.ClientMapId:3u; // Map-owned health follows the real current member, never a client-supplied map.
        bool fullRosterEnabled=manualSave?.IsRuntimeFullRosterProfile==true;var fullRosterConfiguration=manualSave?.FullRosterFieldConfiguration;
        bool prototypeEnabled=manualSave?.IsRuntimePrototypeProfile==true&&!fullRosterEnabled&&!mapScopedEnabled;var prototypeConfiguration=manualSave?.PrototypeFieldConfiguration;var fieldPolicyIdentity=mapScopedConfiguration?.Identity??fullRosterConfiguration?.Identity??prototypeConfiguration?.Identity;
        bool fieldEnabled=manualSave?.IsRuntimeFieldProfile==true||prototypeEnabled||fullRosterEnabled||mapScopedEnabled;string? fieldMode=mapScopedEnabled?NewConfiguredMapScopedFieldPresentation.Mode:fullRosterEnabled?NewConfiguredFieldPresentationV3.Mode:prototypeEnabled?NewConfiguredFieldPresentationV2.Mode:fieldEnabled?NewConfiguredFieldAiProtocol.Mode:null;
        if(fieldEnabled&&(mapScopedEnabled?mapScopedConfiguration is null:fullRosterEnabled?fullRosterConfiguration is null:prototypeEnabled?prototypeConfiguration is null:manualSave!.FieldConfiguration is null))throw new InvalidOperationException("field_explicit_server_configuration_required");
        var playerHealthConfiguration=manualSave?.PlayerHealthConfiguration;bool playerHealthEnabled=playerHealthConfiguration is not null;
        if(mapScopedEnabled&&(genericBinding is not null||familyBinding is not null||composite is not null))throw new InvalidOperationException("field_collection_generic_mutually_exclusive");
        bool windupPresentationNegotiated=join.WindupPresentationMode==NewFieldWindupPresentation.Mode&&mapScopedEnabled&&playerHealthConfiguration?.HitInterruptEnabled==true;
        if(join.WindupPresentationMode is not null&&!windupPresentationNegotiated){await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinResult,new NewConfiguredWorldJoinResult(false,"windup_presentation_not_supported",catalog.IdentitySha256,null),stop);return;}
        bool windupFeedbackNegotiated=join.WindupFeedbackMode==NewFieldWindupFeedback.Mode&&mapScopedEnabled&&playerHealthConfiguration?.HitInterruptEnabled==true;
        if(join.WindupFeedbackMode is not null&&!windupFeedbackNegotiated)
        {await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinResult,new NewConfiguredWorldJoinResult(false,"windup_feedback_not_supported",catalog.IdentitySha256,null),stop);return;}
        bool playerHealthTransfer=mapScopedEnabled&&playerHealthEnabled;
        if(playerHealthTransfer){playerHealthConfiguration!.RequireBundle(mapScopedConfiguration!);_=mapScopedConfiguration!.RequireMap(save.Position.ClientMapId);}
        if((familyBinding is not null||composite is not null)&&(fieldEnabled||playerHealthEnabled||save.Position.ClientMapId!=1))throw new InvalidOperationException("talk_family_native_map1_nonfield_only");
        if(playerHealthEnabled&&(!fieldEnabled||!playerHealthConfiguration!.Enabled||playerHealthConfiguration.IsMapOwned!=mapScopedEnabled))throw new InvalidOperationException("player_health_explicit_field_configuration_required");
        string playerHealthMode=mapScopedEnabled?NewConfiguredMapOwnedPlayerHealthProtocol.Mode:NewConfiguredPlayerHealthProtocol.Mode;int playerHealthVersion=mapScopedEnabled?2:1;
        string? combatMode=all31Enabled?NewConfiguredAll31CombatProtocol.Mode:combatEnabled?NewConfiguredCombatProtocol.Mode:null;string? registrySha=all31Enabled?NewConfiguredAll31CombatProtocol.RegistrySha256:combatEnabled?NewConfiguredCombatProtocol.RegistrySha256:null;
        // HOLD by default. Negotiate before directory authorization or any entry/epoch writes.
        bool warningNegotiated=ordinaryWarningEnabled&&join.OrdinaryWarningMode==NewConfiguredOrdinaryWarningProtocol.Mode;
        if((ordinaryWarningEnabled&&!warningNegotiated)||(join.OrdinaryWarningMode is not null&&!warningNegotiated)||
           warningNegotiated&&(manualSave is null||fieldEnabled||manualSave.OrdinaryProximityPolicy is null||manualSave.Aggregate.Read().PlayerLife is null))
        {await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinResult,new NewConfiguredWorldJoinResult(false,"ordinary_warning_not_supported",catalog.IdentitySha256,null),stop);return;}
        var equipmentAgreement=default1267Negotiated?NewDefault1267HostSession.Agreement(default1267Selection!):null;
        string equipmentMode=NewTrainingEquipmentProtocol.ModeFor(equipmentAgreement,killExperienceAgreement);
        bool equipmentProfile=manualSave?.Aggregate.IsTrainingDamageProfile==true;
        bool questLogNegotiated=equipmentProfile&&defaultGenericNegotiated&&!fieldEnabled&&join.RecordedQuestLogMode==NewRecordedQuestLogProtocol.Mode;
        if(join.RecordedQuestLogMode is not null&&!questLogNegotiated)
        {await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinResult,new NewConfiguredWorldJoinResult(false,"recorded_quest_log_not_supported",catalog.IdentitySha256,null),stop);return;}
        bool equipmentNegotiated=equipmentProfile&&defaultGenericNegotiated&&!fieldEnabled&&npcSource is not null&&join.TrainingEquipmentMode==equipmentMode;
        if(equipmentProfile&&!equipmentNegotiated||join.TrainingEquipmentMode is not null&&(join.TrainingEquipmentMode!=equipmentMode||!defaultGenericNegotiated||fieldEnabled))
        {await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinResult,new NewConfiguredWorldJoinResult(false,"training_equipment_profile_or_mode",catalog.IdentitySha256,null),stop);return;}
        if(join.DefaultGenericBindingIdentity is not null&&!defaultGenericNegotiated||join.PlayerHealthTransferEnabled!=(playerHealthTransfer?(bool?)true:null)||(join.GenericTalkMode??"")!=(genericMode??"")||(join.GenericTalkBindingIdentity??"")!=(genericIdentity??"")||(join.PlayerHealthMode??"")!=(playerHealthEnabled?playerHealthMode:"")||(join.FieldAiMode??"")!=(fieldMode??"")||(join.FieldAiPolicyIdentity??"")!=(fieldPolicyIdentity??"")||(join.ManualLevelMode??"")!=(manualSave is null?"":NewConfiguredManualLevelProtocol.Mode)||(join.GuideMode??"")!=(!guideEnabled?"":NewConfiguredGuide1203Protocol.Mode)||(join.GuidePolicyId??"")!=(!guideEnabled?"":NewConfiguredGuide1203Protocol.PolicyId)||(join.CombatMode??"")!=(combatMode??"")||(join.CombatRegistrySha256??"")!=(registrySha??"")||!NewConfiguredWorldIdentityGate.MatchesRequest(join,catalog.IdentitySha256)||!(selection is null?join.DirectorySelectionId is null&&save.Authorize(join.AccessToken):manualSave is not null&&manualSave.AuthorizeDirectorySelection(selection,stream,join.DirectorySelectionId,join.AccessToken))||(join.NpcSourceSha256??"")!=(npcSource?.IdentitySha256??"")||(join.QuestPolicySha256??"")!=((save as INewConfiguredQuestPersistence)?.Policy.Sha256??""))
        {await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinResult,new NewConfiguredWorldJoinResult(false,"profile_or_access_rejected",catalog.IdentitySha256,null),stop);return;}
        if(join.NpcStatusMode is not null&&(!npcStatusEnabled||manualSave is null||npcSource is null||join.NpcStatusMode!=NewNpcQuestStatusProtocol.Profile))
        {await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinResult,new NewConfiguredWorldJoinResult(false,"npc_status_not_supported",catalog.IdentitySha256,null),stop);return;}
        bool npcStatusNegotiated=npcStatusEnabled&&join.NpcStatusMode==NewNpcQuestStatusProtocol.Profile;
        if(join.InventoryReadMode is not null&&(!inventoryReadEnabled||manualSave is null||join.InventoryReadMode!=NewConfiguredInventoryRead.Mode))
        {await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinResult,new NewConfiguredWorldJoinResult(false,"inventory_read_not_supported",catalog.IdentitySha256,null),stop);return;}
        bool inventoryNegotiated=inventoryReadEnabled&&join.InventoryReadMode==NewConfiguredInventoryRead.Mode;
        bool motionNegotiated=join.OrdinaryMotionMode==NewConfiguredOrdinaryMotionTransport.Mode;
        if(join.OrdinaryMotionMode is not null&&(!motionNegotiated||manualSave is null||fieldEnabled||manualSave.Aggregate.Read().PlayerLife is null))
        {await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinResult,new NewConfiguredWorldJoinResult(false,"ordinary_motion_not_supported",catalog.IdentitySha256,null),stop);return;}
        if(!TryNegotiateObservedPreparedStrike(observedPreparedStrikeEnabled,preparedStrikeEnabled,join.ObservedPreparedStrikeMode,out bool observedPreparedNegotiated)||observedPreparedNegotiated&&(manualSave is null||fieldEnabled||selection is null||manualSave.Aggregate.StorageSchemaVersion!=14))
        {await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinResult,new NewConfiguredWorldJoinResult(false,"observed_prepared_strike_not_supported",catalog.IdentitySha256,null),stop);return;}
        bool sessionActive=true;bool fieldEntryUncertain=false;bool travelEntryUncertain=false;
        // Reconnecting invalidates every previous map epoch, pending path and portal choice.
        var hostGate=new object();
        var current=save.Position with{MapEpoch=checked(save.Position.MapEpoch+1),Revision=checked(save.Position.Revision+1)};if(!combatEnabled)save.Commit(current);
        using INewConfiguredCombatSession? combat=guideSave is not null?new NewConfiguredGuideCombatSession(guideSave,catalog,population,()=>current,serializedGate:hostGate):combatSave is not null?new NewConfiguredCombatSession(combatSave,catalog,population,()=>current,serializedGate:hostGate):null;
        var path=new Queue<NewConfiguredWorldPathPoint>();
        INewConfiguredAll31CombatSession? all31=null;
        NewConfiguredPreparedStrikeRoute? preparedRoute=null;NewConfiguredObservedPreparedStrikeRoute? observedPreparedRoute=null;bool preparedRosterReady=false;
        INewConfiguredAll31CombatSession? CreateAll31(NewConfiguredWorldPosition entry,NewConfiguredTravelAttempt? travelAttempt=null)
        {
            lock(hostGate)
            {
                preparedRosterReady=false;preparedRoute?.Dispose();preparedRoute=null;observedPreparedRoute?.Dispose();observedPreparedRoute=null;
                INewConfiguredAll31CombatSession? next=manualSave is not null?fieldEnabled?mapScopedEnabled?new NewConfiguredMapScopedFieldCombatSession(hostGate,manualSave,catalog,population,()=>current,entry,windupPresentationEnabled:windupPresentationNegotiated):fullRosterEnabled?new NewConfiguredFullRosterFieldCombatSession(hostGate,manualSave,catalog,population,()=>current,entry):prototypeEnabled?new NewConfiguredPrototypeFieldCombatSession(hostGate,manualSave,catalog,population,()=>current,entry):new NewConfiguredFieldCombatSession(hostGate,manualSave,catalog,population,()=>current,entry):new NewConfiguredManualLevelCombatSession(hostGate,manualSave,catalog,population,()=>current,entry,warningNegotiated,travelAttempt):all31Save is null?null:new NewConfiguredAll31CombatSession(hostGate,all31Save,catalog,population,()=>current,entry);
                if(next is NewConfiguredManualLevelCombatSession ordinary)
                {
                    if(observedPreparedNegotiated)observedPreparedRoute=new(hostGate,ordinary,true,()=>new(stream,sessionActive&&ReferenceEquals(all31,ordinary),preparedRosterReady,path.Count>0));
                    else preparedRoute=new(hostGate,ordinary,preparedStrikeEnabled,()=>new(stream,sessionActive&&ReferenceEquals(all31,ordinary),preparedRosterReady,path.Count>0));
                }
                return next;
            }
        }
        all31=CreateAll31(current);
        var field=all31 as INewConfiguredFieldRuntimeSession;
        using var ordinaryLife=manualSave is not null&&!fieldEnabled&&manualSave.Aggregate.Read().PlayerLife is not null?new NewConfiguredOrdinaryPlayerLifeSession(hostGate,manualSave,()=>current,()=>all31?.InstanceId??throw new InvalidOperationException("ordinary_life_map_owner"),()=>all31 is NewConfiguredManualLevelCombatSession ordinary?ordinary.OrdinaryLifeCheckpoint:throw new InvalidOperationException("ordinary_life_concrete_core_required"),()=>sessionActive):null;
        NewConfiguredTravelLedger? travelLedger=null;
        if(join.TravelResultMode is not null)
        {
            if(!travelResultEnabled||selection is null||default1267Selection is not null||join.TravelResultMode!=NewConfiguredTravelResultProtocol.Mode||manualSave is null||fieldEnabled||genericMode is not null||familyBinding is not null||composite is not null||ordinaryLife is null||all31 is not NewConfiguredManualLevelCombatSession||manualSave.OwnerLease is null)
                throw new InvalidDataException("travel_result_profile_not_supported");
            var agreement=new NewTravelAgreement(1,NewConfiguredTravelResultProtocol.Mode,Guid.NewGuid().ToString("N"),manualSave.Aggregate.Read().CharacterId,manualSave.ConnectionGeneration,catalog.IdentitySha256,population.IdentitySha256,registrySha!);
            NewConfiguredTravelResultProtocol.Validate(agreement);travelLedger=new(agreement);
        }
        using var manual=manualSave is null?null:new XinWuLin.All31ManualLevel.Authority.ManualLevelSession(hostGate,manualSave.Aggregate,manualSave.OwnerLease!,()=>new(manualSave.Aggregate.Read().CharacterId,manualSave.ConnectionGeneration,ordinaryLife?.IsAlive??true,true,NewConfiguredQuest1201Save.Stored(current)),manualSave.Aggregate.Read().CharacterId,manualSave.ConnectionGeneration,genericBinding is not null,familyBinding is not null||composite is not null,defaultGenericNegotiated,equipmentAgreement,killExperienceAgreement);
        using var lifetime=CancellationTokenSource.CreateLinkedTokenSource(stop);
        NewConfiguredPopulationSession? actors=null;
        using var npc=npcSource is null?null:new NewConfiguredNpcReadSession(npcSource);
        using var equipment=equipmentNegotiated?new NewTrainingEquipmentSession(hostGate,manualSave!,()=>current,()=>ordinaryLife!.Snapshot(),()=>actors?.Snapshot()??throw new InvalidOperationException("training_equipment_roster_unavailable"),()=>sessionActive,npcSource!,default1267:default1267Selection,killExperience:killExperienceAgreement):null;
        var genericOwner=manualSave?.OwnerLease;
        using var generic=genericBinding is null?null:new NewGenericTalk1204Session(hostGate,manualSave!.Aggregate,manualSave.OwnerLease!,manualSave.ConnectionGeneration,genericBinding,catalog,()=>current,()=>actors?.Snapshot()??throw new InvalidOperationException("generic1204_roster_unavailable"),()=>sessionActive&&!manualSave.IsFaulted&&ReferenceEquals(genericOwner,manualSave.OwnerLease));
        using var family=familyBinding is null?null:new NewTalkFamilyHostSession(hostGate,manualSave!,familyBinding,catalog,()=>current,()=>actors?.Snapshot()??throw new InvalidOperationException("talk_family_roster_unavailable"),()=>all31 is NewConfiguredManualLevelCombatSession ordinary?ordinary.TalkFamilyOwnedJournal:throw new InvalidOperationException("talk_family_ordinary_map_owner_required"),()=>sessionActive&&!manualSave!.IsFaulted&&ReferenceEquals(genericOwner,manualSave.OwnerLease));
        using var talkKill=composite is null?null:new NewTalkKillHostSession(hostGate,manualSave!,composite,catalog,()=>current,()=>actors?.Snapshot()??throw new InvalidOperationException("talk_family_roster_unavailable"),()=>all31 is NewConfiguredManualLevelCombatSession ordinary?ordinary.TalkFamilyOwnedJournal:throw new InvalidOperationException("talk_family_ordinary_map_owner_required"),()=>sessionActive&&!manualSave!.IsFaulted&&ReferenceEquals(genericOwner,manualSave.OwnerLease));
        using var normalGeneric=!defaultGenericNegotiated?null:new NewDefaultGenericQuestHostSession(hostGate,manualSave!,defaultGenericBinding!,manualSave!.DefaultGenericKillBinding!,catalog,()=>current,()=>actors?.Snapshot()??throw new InvalidOperationException("default_generic_roster_unavailable"),()=>all31 is NewConfiguredManualLevelCombatSession ordinary?ordinary.TalkFamilyOwnedJournal:throw new InvalidOperationException("default_generic_map_owner_required"),()=>sessionActive&&!manualSave!.IsFaulted&&ReferenceEquals(genericOwner,manualSave.OwnerLease),manualSave.DefaultGenericGuideBinding);
        using var default1267=default1267Negotiated?new NewDefault1267HostSession(manualSave!,catalog,npcSource!,()=>current,()=>actors?.Snapshot()??throw new InvalidOperationException("default1267_roster_missing"),()=>all31 is NewConfiguredManualLevelCombatSession ordinary?ordinary.TalkFamilyOwnedJournal:throw new InvalidOperationException("default1267_actual_journal_required"),()=>sessionActive&&!manualSave!.IsFaulted&&ReferenceEquals(genericOwner,manualSave.OwnerLease)):null;
        NewConfiguredInventoryReadAdapter? inventoryAdapter=null;NewConfiguredInventoryReadSession? inventorySession=null;bool inventoryRosterReady=false;
        void RetireInventory()
        {lock(hostGate){inventoryRosterReady=false;inventorySession?.Dispose();inventorySession=null;inventoryAdapter?.Dispose();inventoryAdapter=null;}}
        void BindInventory()
        {
            if(!inventoryNegotiated)return;
            lock(hostGate)
            {
                if(manualSave is null||all31 is not INewConfiguredInventoryReaderFactory factory||manualSave.OwnerLease is null)throw new InvalidOperationException("inventory_concrete_manual_owner_required");
                var lease=manualSave.OwnerLease;string character=manualSave.Aggregate.Read().CharacterId;long connection=manualSave.ConnectionGeneration;inventoryRosterReady=true;
                try
                {
                    inventoryAdapter=factory.CreateInventoryReader(hostGate,()=>new(character,connection,sessionActive&&inventoryRosterReady&&!manualSave.IsFaulted&&ReferenceEquals(lease,manualSave.OwnerLease),current));
                    inventorySession=new NewConfiguredInventoryReadSession(hostGate,inventoryAdapter,true);
                }
                catch{RetireInventory();throw;}
            }
        }
        var questLog=questLogNegotiated?new NewRecordedQuestLogSession(hostGate,manualSave!.Aggregate,manualSave.DefaultGenericGuideBinding?.Deployment??defaultGenericBinding!.Deployment,manualSave.Aggregate.Read().CharacterId,manualSave.ConnectionGeneration,()=>current,()=>sessionActive&&!manualSave.IsFaulted&&manualSave.OwnerLease is not null&&all31 is NewConfiguredManualLevelCombatSession):null;
        var npcStatus=npcStatusNegotiated?new NewNpcQuestStatusSession(hostGate,manualSave!.Aggregate,manualSave.Aggregate.Read().CharacterId,manualSave.ConnectionGeneration,()=>current,()=>actors?.Snapshot()??throw new InvalidDataException("npc_status_roster_missing"),()=>sessionActive&&!manualSave.IsFaulted&&manualSave.OwnerLease is not null,npcSource!,defaultGenericNegotiated&&!fieldEnabled?(manualSave.DefaultGenericGuideBinding?.Deployment??defaultGenericBinding!.Deployment):null):null;
        NewConfiguredQuest1201Session? quest=save is INewConfiguredQuestPersistence questSave&&(!all31Enabled||current.ClientMapId==1)?new NewConfiguredQuest1201Session(questSave,()=>current,()=>actors?.Snapshot()??throw new InvalidOperationException("quest1201_roster_unavailable"),npcSource!):null;
        INewConfiguredKillQuestSession? killQuest=manualSave is not null?new NewConfiguredManualLevelQuest1202Session(manualSave,()=>current,()=>actors?.Snapshot()??throw new InvalidOperationException("quest1202_roster_unavailable"),npcSource!):all31Save is not null?new NewConfiguredAll31Quest1202Session(all31Save,()=>current,()=>actors?.Snapshot()??throw new InvalidOperationException("quest1202_roster_unavailable"),npcSource!):guideSave is not null?new NewConfiguredGuideQuest1202Session(guideSave,()=>current,()=>actors?.Snapshot()??throw new InvalidOperationException("quest1202_roster_unavailable"),npcSource!):combatSave is not null?new NewConfiguredQuest1202Session(combatSave,()=>current,()=>actors?.Snapshot()??throw new InvalidOperationException("quest1202_roster_unavailable"),npcSource!):null;
        using INewConfiguredGuideSession? guide=manualSave is not null?new NewConfiguredManualLevelGuide1203Session(hostGate,manualSave,()=>current,()=>actors?.Snapshot()??throw new InvalidOperationException("guide1203_roster_unavailable"),npcSource!):all31Save is not null?new NewConfiguredAll31Guide1203Session(hostGate,all31Save,()=>current,()=>actors?.Snapshot()??throw new InvalidOperationException("guide1203_roster_unavailable"),npcSource!):guideSave is null?null:new NewConfiguredGuide1203Session(hostGate,guideSave,()=>current,()=>actors?.Snapshot()??throw new InvalidOperationException("guide1203_roster_unavailable"),npcSource!);
        // Revision advances for accepted commands/transitions, not interpolation ticks; TCP orders pose samples.
        long lastExplorerStopRequest=0;
        Task<Packet?>? pending=null;double previous=Stopwatch.GetTimestamp()/(double)Stopwatch.Frequency;
        using var motion=motionNegotiated?new NewOrdinaryMotionLifecycleAuthority(manualSave!.ConnectionGeneration,catalog.ContainsSegment):null;
        NewConfiguredMotionOwner? motionOwner=null;long motionLife=0,motionRevision=0;bool motionEntryReady=false;
        var motionFrames=new Queue<NewConfiguredMotionLifecycle>();
        void ClearPath(NewConfiguredMotionPhase phase=NewConfiguredMotionPhase.Cancelled)
        {
            equipment?.Invalidate();
            if(motion is not null&&motionEntryReady&&motionOwner is not null)
            {try{var terminal=motion.Stop(motionOwner,motionLife,motionRevision,phase);if(terminal is not null)motionFrames.Enqueue(terminal);}catch(InvalidOperationException error){throw new InvalidDataException("ordinary_motion_authority_failed",error);}}
            path.Clear();
        }
        void ObserveMotionStep()
        {
            if(motion is not null&&motionEntryReady&&motion.Active)motionFrames.Enqueue(motion.ObserveResolvedStep(motionOwner!,motionLife,motionRevision,current.X,current.Z,path.Count));
        }
        async Task FlushMotion()
        {
            while(motionFrames.TryDequeue(out var frame))await FrameCodec.WriteJsonAsync(stream,NewConfiguredOrdinaryMotionTransport.Frame,frame,stop);
        }
        long playerLifeSequence=1,lastPlayerReviveRequest=0,playerTransferSequence=0;
        async Task Roster(bool playerRevive=false,NewConfiguredWorldPosition? retiredFieldPosition=null,NewMapScopedPlayerHealthAuthority.TransferTicket? healthTransfer=null,NewConfiguredWorldPosition? inventoryRetiredPosition=null,NewOrdinaryPlayerLifeState? retiredOrdinaryLife=null,NewOrdinaryPlayerLifeState? retiredWarningOwner=null,NewOrdinaryPlayerLifeState? retiredOrdinaryTravelOwner=null)
        {
            lock(hostGate)preparedRosterReady=false;
            RetireInventory();equipment?.Invalidate();
            motionEntryReady=false;motionFrames.Clear();
            lock(hostGate){npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();generic?.BeginRoster();family?.BeginRoster();talkKill?.BeginRoster();normalGeneric?.BeginRoster();default1267?.BeginRoster();actors?.Dispose();actors=NewConfiguredPopulationSession.Create(population,current.ClientMapId,current.MapEpoch);}
            var entities=actors.Snapshot().Entities;if(combat is not null)entities=combat.ProjectRoster(entities);if(all31 is not null)entities=all31.ProjectRoster(entities);var portals=combat is not null||familyBinding is not null||composite is not null||playerHealthEnabled&&!playerHealthTransfer||fieldEnabled&&!mapScopedEnabled?[]:mapScopedEnabled?travel.ForMap(current.ClientMapId).Where(p=>mapScopedConfiguration!.Maps.ContainsKey(p.Portal.SourceClientMapId)&&mapScopedConfiguration.Maps.ContainsKey(p.Portal.TargetClientMapId)&&(!playerHealthTransfer||p.Portal.SourceClientMapId!=p.Portal.TargetClientMapId)).ToArray():travel.ForMap(current.ClientMapId).ToArray();
            // Every page is acknowledged before the next, so a slow scene load cannot overflow GameConnection's bounded queue.
            int pages=Math.Max(1,(Math.Max(entities.Length,portals.Length)+NewConfiguredWorldEntryProtocol.EntitiesPerPage-1)/NewConfiguredWorldEntryProtocol.EntitiesPerPage);
            if(pages>NewConfiguredWorldEntryProtocol.MaximumRosterPages)throw new InvalidDataException("configured_world_roster_budget");
            int discardedHealthTransferReads=0,discardedOrdinaryTravelReads=0;
            for(int page=0;page<pages;page++)
            {
                var payload=new NewConfiguredWorldRosterPage(current.MapEpoch,page,pages,
                    entities.Skip(page*NewConfiguredWorldEntryProtocol.EntitiesPerPage).Take(NewConfiguredWorldEntryProtocol.EntitiesPerPage).ToArray(),
                    portals.Skip(page*NewConfiguredWorldEntryProtocol.EntitiesPerPage).Take(NewConfiguredWorldEntryProtocol.EntitiesPerPage).ToArray(),page==0?((familyBinding is not null||composite is not null)?[1u]:mapScopedEnabled?mapScopedConfiguration!.Maps.Keys.Order().ToArray():fieldEnabled?[fieldMap]:catalog.PlayableMaps.Select(m=>m.ClientMapId).ToArray()):[],page==0?population.IdentitySha256:"");
                await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.Roster,payload,stop);
                using var timeout=CancellationTokenSource.CreateLinkedTokenSource(stop);timeout.CancelAfter(TimeSpan.FromSeconds(120));
                Packet? reply=null;
                for(int stale=0;stale<65;stale++)
                {
                    reply=await FrameCodec.ReadAsync(stream,timeout.Token);
                    if(reply?.Opcode==NewConfiguredWorldEntryProtocol.RosterAck)break;
                    if(reply?.Opcode==NewConfiguredTravelResultProtocol.Request)
                    {
                        var duplicate=NewConfiguredTravelResultProtocol.Decode<NewTravelCorrelatedRequest>(reply.Payload);
                        if(travelLedger is null||!travelLedger.TryReplay(duplicate,out var oldAttempt)||oldAttempt is null)throw new InvalidDataException("travel_roster_requires_existing_attempt");
                        var replay=oldAttempt.Observe();
                        await FrameCodec.WriteJsonAsync(stream,NewConfiguredTravelResultProtocol.Result,replay,stop);
                        if(replay.Outcome==NewTravelOutcome.OutcomeUnknown)throw new InvalidDataException("travel_entry_outcome_requires_reconnect_no_retry");
                        if(stale==64)throw new InvalidDataException("travel_roster_replay_budget");continue;
                    }

                    if(reply?.Opcode==NewDefault1267Protocol.Request&&default1267 is not null)
                    {
                        var old=Read<NewDefault1267Request>(reply);
                        if(old.MapEpoch>=current.MapEpoch||!NewDefault1267Protocol.RequestShape(old,default1267.Negotiation() with{MapEpoch=old.MapEpoch}))throw new InvalidDataException("default1267_roster_retired_scope");
                        if(stale==64)throw new InvalidDataException("default1267_roster_drain_budget");continue;
                    }
                    long epoch=reply?.Opcode==NewConfiguredOrdinaryWarningProtocol.Request&&warningNegotiated&&retiredWarningOwner is not null
                        ?ReadRetiredOrdinaryWarning(reply,retiredWarningOwner)
                        :reply?.Opcode==NewConfiguredInventoryRead.Request&&inventoryNegotiated
                        ?NewConfiguredInventoryRosterDrain.RequireRetired(NewConfiguredInventoryRead.DecodeRequest(reply.Payload),manualSave!.Aggregate.Read().CharacterId,manualSave.ConnectionGeneration,inventoryRetiredPosition,current)
                        :reply?.Opcode==NewRecordedQuestLogProtocol.Request&&questLogNegotiated&&(retiredOrdinaryTravelOwner??retiredOrdinaryLife) is{} retiredQuestLogOwner
                        ?RequireRetiredQuestLogRead(reply,retiredQuestLogOwner,current)
                        :reply?.Opcode==NewTrainingEquipmentProtocol.Request&&equipmentNegotiated&&(retiredOrdinaryTravelOwner??retiredOrdinaryLife) is{} retiredEquipmentOwner
                        ?RequireRetiredEquipmentRead(reply,retiredEquipmentOwner,current,equipmentAgreement,killExperienceAgreement)
                        :retiredOrdinaryTravelOwner is not null?ReadOrdinaryTravelQueuedEpoch(reply??throw new InvalidDataException("ordinary_travel_roster_closed"),retiredOrdinaryTravelOwner,current)
                        :retiredOrdinaryLife is not null?ReadOrdinaryLifeQueuedEpoch(reply??throw new InvalidDataException("ordinary_life_roster_closed"),retiredOrdinaryLife):healthTransfer is not null?ReadPlayerTransferQueuedEpoch(reply??throw new InvalidDataException("player_transfer_roster_closed"),healthTransfer,current,npcStatus is not null,manual is not null):retiredFieldPosition is not null&&reply?.Opcode==NewConfiguredManualLevelProtocol.Action?ReadCollectionTravelQueuedEpoch(reply,retiredFieldPosition,current):playerRevive?ReadPlayerReviveQueuedEpoch(reply??throw new InvalidDataException("player_revive_roster_closed"),current,manualSave!.ConnectionGeneration,field!.InstanceId,npcStatus is not null,manual is not null,mapScopedEnabled?mapScopedConfiguration!.RequireMap(current.ClientMapId).Identity:fieldPolicyIdentity,fullRosterEnabled,mapScopedEnabled):reply?.Opcode switch
                    {
                        NewConfiguredWorldContract.MoveRequest=>Read<NewConfiguredWorldMoveRequest>(reply).MapEpoch,
                        NewConfiguredWorldContract.TravelRequest=>Read<NewConfiguredWorldTravelRequest>(reply).MapEpoch,
                        NewNpcQuestStatusProtocol.Request when npcStatus is not null=>Read<NewNpcQuestStatusRequest>(reply).Epoch,
                        NewGenericTalk1204Protocol.Request when generic is not null=>Read<NewGenericTalk1204Request>(reply).MapEpoch,
                        NewConfiguredKillTaskTransport.Request when talkKill is not null||normalGeneric is not null=>NewConfiguredKillTask.DecodeRequest(reply.Payload).Scope.MapEpoch,
                        NewConfiguredTalkFamily.Request when family is not null||talkKill is not null||normalGeneric is not null=>NewConfiguredTalkFamily.DecodeRequest(reply.Payload).Scope.MapEpoch,
                        NewConfiguredNpcReadProtocol.Open or NewConfiguredNpcReadProtocol.Read when npc is not null=>Read<NewConfiguredNpcReadRequest>(reply).MapEpoch,
                        >=NewConfiguredQuest1201Protocol.Inspect and <=NewConfiguredQuest1201Protocol.Cancel when quest is not null||all31Enabled=>Read<NewConfiguredQuest1201Request>(reply).MapEpoch,
                        NewConfiguredGuide1203Protocol.Action when guide is not null&&NewConfiguredGuide1203Protocol.TryDecode(reply.Payload,out var queued)=>queued!.MapEpoch,
                        NewConfiguredAll31CombatProtocol.Attack when all31 is not null=>Read<NewConfiguredAll31Attack>(reply).MapEpoch,
                        NewConfiguredFieldAiProtocol.Poll when field is not null=>mapScopedEnabled?NewConfiguredMapScopedFieldPresentation.DecodePoll(reply.Payload).Scope.MapEpoch:fullRosterEnabled?NewConfiguredFieldPresentationV3.DecodePoll(reply.Payload).Scope.MapEpoch:prototypeEnabled?NewConfiguredFieldPresentationV2.DecodePoll(reply.Payload).Scope.MapEpoch:NewConfiguredFieldAiProtocol.Decode<NewFieldAiPoll>(reply.Payload).MapEpoch,
                        NewConfiguredCombatProtocol.Attack when combat is not null=>Read<NewConfiguredCombatAttack>(reply).MapEpoch,
                        NewConfiguredCombatProtocol.Quest1202Action when killQuest is not null=>Read<NewConfiguredQuest1202Action>(reply).MapEpoch,
                        _=>throw new InvalidDataException("configured_world_roster_ack_required")
                    };
                    if((retiredOrdinaryTravelOwner is not null||(equipmentNegotiated||questLogNegotiated)&&retiredOrdinaryLife is not null)&&++discardedOrdinaryTravelReads>64)throw new InvalidDataException("ordinary_travel_read_drain_budget");
                    if(healthTransfer is not null&&++discardedHealthTransferReads>64)throw new InvalidDataException("player_transfer_read_drain_budget");
                    if(epoch>=current.MapEpoch||stale==64)throw new InvalidDataException("configured_world_roster_command_scope");
                    // Input queued before target State was received is stale, not a reason to destroy the new map owner.
                }
                if(reply?.Opcode!=NewConfiguredWorldEntryProtocol.RosterAck)throw new InvalidDataException("configured_world_roster_ack_required");
                var ack=Read<NewConfiguredWorldRosterAck>(reply);
                if(ack.MapEpoch!=current.MapEpoch||ack.Page!=page)throw new InvalidDataException("configured_world_roster_ack_scope");
            }
            if(generic is not null)lock(hostGate){generic.CompleteRosterAcknowledgement();}
            if(family is not null)lock(hostGate){family.CompleteRosterAcknowledgement();}
            if(talkKill is not null)lock(hostGate){talkKill.CompleteRosterAcknowledgement();}
            if(normalGeneric is not null)lock(hostGate){normalGeneric.CompleteRosterAcknowledgement();}
            if(default1267 is not null)lock(hostGate){default1267.CompleteRoster();}
            // No runtime AI exists until the final real page ACK has been validated.
            if(field is not null)lock(hostGate){field.CompleteRosterAcknowledgement(actors!);if(playerHealthEnabled&&healthTransfer is null){if(playerHealthTransfer)((NewConfiguredMapScopedFieldCombatSession)field).EnablePlayerHealth(playerHealthConfiguration!,playerLifeSequence,playerTransferSequence);else field.EnablePlayerHealth(playerHealthConfiguration!,playerLifeSequence);}}
            lock(hostGate)preparedRosterReady=true;
            // Rebind only after every actual roster ACK and concrete combat owner is ready.
            BindInventory();
            if(motion is not null)lock(hostGate)
            {
                var life=ordinaryLife!.Snapshot();motionFrames.Clear();
                motionOwner=new(manualSave!.ConnectionGeneration,current.ClientMapId,current.MapEpoch);
                motionLife=life.LifeSequence;motionRevision=current.Revision;
                motion.Enter(motionOwner,motionLife,motionRevision,life.Hp>0,current.X,current.Z);
                motionEntryReady=catalog.NavigationStatus(current.ClientMapId).OriginalNativeNavigation;
            }
        }
        async Task TickOrdinaryOwner()
        {
                if(ordinaryLife is not null&&field is null&&all31 is NewConfiguredManualLevelCombatSession ordinaryCounter)
                {
                    NewOrdinaryPlayerLifeMessage[] damage;NewOrdinaryMonsterPosePage[] poses;
                    lock(hostGate)
                    {
                        long tick=Environment.TickCount64;poses=ordinaryCounter.TickOrdinaryChase(tick);
                        if(poses.Length>0){npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();default1267?.Invalidate();}
                        damage=ordinaryCounter.TryOrdinaryRetaliation(ordinaryLife,tick);
                        if(damage.Length>0)
                        {
                            // Damage commits revoke durable capability roots; immediately retire visible operation grants too.
                            npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();default1267?.Invalidate();
                            if(damage.Any(message=>message.State.Hp==0))ClearPath(NewConfiguredMotionPhase.Died);
                        }
                    }
                    await OrdinaryPosePages(poses);
                    foreach(var message in damage)await OrdinaryLifeMessage(message);
                    foreach(var warning in ordinaryCounter.DrainOrdinaryWarnings())await FrameCodec.WriteJsonAsync(stream,NewConfiguredOrdinaryWarningProtocol.State,warning,stop);
                    await FlushMotion();
                }
        }
        void ReconcileOwnedDeaths()
        {
            if(talkKill is not null)lock(hostGate){talkKill.ReconcileAfterAttackAcknowledged();}
            if(normalGeneric is not null)lock(hostGate){normalGeneric.ReconcileCommittedDeaths();}
        }
        async Task OrdinaryReaction()
        {
            if(field is null&&all31 is NewConfiguredManualLevelCombatSession ordinaryReactionSession)
            {
                NewConfiguredOrdinaryReaction? reaction;lock(hostGate)reaction=ordinaryReactionSession.TakeOrdinaryReaction();
                if(reaction is not null)await FrameCodec.WriteJsonAsync(stream,NewConfiguredOrdinaryReactionProtocol.Facing,reaction,stop);
            }
        }
        async Task OrdinaryPosePages(NewOrdinaryMonsterPosePage[] pages){foreach(var page in pages){NewConfiguredOrdinaryPoseProtocol.Validate(page);await FrameCodec.WriteJsonAsync(stream,NewConfiguredOrdinaryPoseProtocol.State,page,stop);}}
        async Task Health(){if(all31 is not null)foreach(var page in all31.Health())await FrameCodec.WriteJsonAsync(stream,NewConfiguredAll31CombatProtocol.HealthPage,page,stop);if(combat is not null)foreach(var page in combat.Health())await FrameCodec.WriteJsonAsync(stream,NewConfiguredCombatProtocol.HealthPage,page,stop);if(field is null&&all31 is NewConfiguredManualLevelCombatSession ordinaryPose){NewOrdinaryMonsterPosePage[] pages;lock(hostGate)pages=ordinaryPose.OrdinaryPoses();await OrdinaryPosePages(pages);}}
        async Task Progress(){if(killQuest is not null)await FrameCodec.WriteJsonAsync(stream,NewConfiguredCombatProtocol.Quest1202Result,killQuest.Progress(),stop);}
        async Task State()
        {
            NewConfiguredWorldState state;
            lock(hostGate){if(path.Count==0){normalGeneric?.TryCommittedGuideVisit();default1267?.TryCommittedVisit();}state=new(current){Default1267=default1267?.Scope(path.Count>0)};}
            await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.State,state,stop);
        }
        async Task PlayerHealthMessage(NewPlayerHealthMessage message){if(mapScopedEnabled)NewConfiguredMapOwnedPlayerHealthProtocol.Validate(message);else NewConfiguredPlayerHealthProtocol.Validate(message);await FrameCodec.WriteJsonAsync(stream,NewConfiguredPlayerHealthProtocol.StateReply,message,stop);}
        async Task PlayerHealthSnapshot(){if(playerHealthEnabled){NewPlayerHealthState snapshot;lock(hostGate)snapshot=field!.PlayerHealthSnapshot()!;await PlayerHealthMessage(new(playerHealthVersion,playerHealthMode,0,true,"Snapshot",snapshot));}}
        async Task OrdinaryLifeMessage(NewOrdinaryPlayerLifeMessage message){NewConfiguredOrdinaryPlayerLifeProtocol.Validate(message);await FrameCodec.WriteJsonAsync(stream,NewConfiguredOrdinaryPlayerLifeProtocol.State,message,stop);}
        async Task OrdinaryLifeSnapshot(){if(ordinaryLife is not null)await OrdinaryLifeMessage(new(1,NewConfiguredOrdinaryPlayerLifeProtocol.Mode,0,true,"Snapshot",ordinaryLife.Snapshot()));}
        async Task Reject(string code)=>await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.Rejected,new NewConfiguredWorldRejected(code,current.MapEpoch,current.Revision),stop);
        try
        {
            await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinResult,new NewConfiguredWorldJoinResult(true,"",catalog.IdentitySha256,current,npcSource?.IdentitySha256,(save as INewConfiguredQuestPersistence)?.Policy.Sha256,combatMode,registrySha,guide is null?null:NewConfiguredGuide1203Protocol.Mode,guide is null?null:NewConfiguredGuide1203Protocol.PolicyId,guide is null?null:manualSave?.ConnectionGeneration??all31Save?.ConnectionGeneration??current.MapEpoch,all31?.InstanceId,all31?.MapSubsetSha256,manualSave is null?null:NewConfiguredManualLevelProtocol.Mode){TravelResultAgreement=travelLedger?.Agreement,KillExperience=killExperienceAgreement,Default1267=default1267?.Scope(false),ObservedPreparedStrikeMode=observedPreparedNegotiated?NewConfiguredObservedPreparedStrikeProtocol.Mode:null,WindupPresentationMode=windupPresentationNegotiated?NewFieldWindupPresentation.Mode:null,WindupFeedbackMode=windupFeedbackNegotiated?NewFieldWindupFeedback.Mode:null,OrdinaryWarningMode=warningNegotiated?NewConfiguredOrdinaryWarningProtocol.Mode:null,OrdinaryMotionMode=motionNegotiated?NewConfiguredOrdinaryMotionTransport.Mode:null,OrdinaryPoseMode=ordinaryLife is not null?NewConfiguredOrdinaryPoseProtocol.Mode:null,OrdinaryReactionMode=manualSave is not null&&!fieldEnabled?NewConfiguredOrdinaryReactionProtocol.Mode:null,OrdinaryReactionCharacterId=manualSave is not null&&!fieldEnabled?manualSave.Aggregate.Read().CharacterId:null,OrdinaryPlayerLifeMode=ordinaryLife is null?null:NewConfiguredOrdinaryPlayerLifeProtocol.Mode,OrdinaryPlayerLifeCharacterId=ordinaryLife is null?null:manualSave!.Aggregate.Read().CharacterId,OrdinaryPlayerLifeConnectionGeneration=ordinaryLife is null?null:manualSave!.ConnectionGeneration,InventoryReadMode=inventoryNegotiated?NewConfiguredInventoryRead.Mode:null,TrainingEquipmentMode=equipmentNegotiated?equipmentMode:null,RecordedQuestLogMode=questLogNegotiated?NewRecordedQuestLogProtocol.Mode:null,GenericTalkMode=genericMode,GenericTalkBindingIdentity=genericIdentity,DefaultGenericBindingIdentity=defaultGenericNegotiated?manualSave!.DefaultGenericIdentity:null,PlayerHealthMode=playerHealthEnabled?playerHealthMode:null,PlayerHealthTransferEnabled=playerHealthTransfer?true:null,NpcStatusMode=npcStatusNegotiated?NewNpcQuestStatusProtocol.Profile:null,FieldAiMode=fieldMode,FieldAiPolicyIdentity=fieldPolicyIdentity,FieldAiConnectionGeneration=fieldEnabled?manualSave!.ConnectionGeneration:null},stop);
            await Roster();await Health();await Progress();await State();await PlayerHealthSnapshot();await OrdinaryLifeSnapshot();pending=FrameCodec.ReadAsync(stream,lifetime.Token);
            while(!stop.IsCancellationRequested)
            {
                var ready=await Task.WhenAny(pending,Task.Delay(50,stop));
                if(ready==pending)
                {
                    var packet=await pending;if(packet is null)break;
                    // Never leave a concurrent receive when map transfer enters stop-and-wait roster delivery.
                    pending=null;
                    if(travelLedger is not null&&packet.Opcode==NewConfiguredWorldContract.JoinRequest)throw new InvalidDataException("travel_transport_duplicate_join");
                    NewConfiguredTravelAttempt? correlatedTravel=null;bool correlatedFailure=false;
                    if(packet.Opcode==NewConfiguredTravelResultProtocol.Request)
                    {
                        if(travelLedger is null)throw new InvalidDataException("travel_result_not_negotiated");
                        var q=NewConfiguredTravelResultProtocol.Decode<NewTravelCorrelatedRequest>(packet.Payload);
                        // Replay precedes any new health/owner gate: never manufacture a different terminal.
                        if(travelLedger.TryReplay(q,out var oldAttempt))
                        {
                            var replay=oldAttempt!.Observe();
                            await FrameCodec.WriteJsonAsync(stream,NewConfiguredTravelResultProtocol.Result,replay,stop);
                            if(replay.Outcome==NewTravelOutcome.OutcomeUnknown)throw new InvalidDataException("travel_entry_outcome_requires_reconnect_no_retry");
                            pending=FrameCodec.ReadAsync(stream,lifetime.Token);continue;
                        }
                        correlatedTravel=travelLedger.Reserve(q);
                        packet=new Packet(NewConfiguredWorldContract.TravelRequest,JsonSerializer.SerializeToUtf8Bytes(new NewConfiguredWorldTravelRequest(q.Owner.MapEpoch,q.WorldRevision,q.Target.PortalKey),NewConfiguredWorldContract.Json));
                    }
                    else if(travelLedger is not null&&packet.Opcode==NewConfiguredWorldContract.TravelRequest)throw new InvalidDataException("travel_legacy_after_agreement");
                    try
                    {
                        if(correlatedTravel is{} bound)
                        {
                            var q=bound.Request;var life=ordinaryLife!.Snapshot();
                            var target=travel.ForMap(current.ClientMapId).SingleOrDefault(p=>p.Portal.Key==q.Target.PortalKey)?.Portal;
                            if(q.Owner!=life.Scope||q.LifeSequence!=life.LifeSequence||q.WorldRevision!=current.Revision||life.WorldRevision!=current.Revision||!ordinaryLife.IsAlive||target is null||target.SpawnId!=q.Target.SpawnId||target.PrototypeId!=q.Target.PrototypeId||target.TargetClientMapId!=q.Target.TargetMapId||target.TeleportPointId!=q.Target.TeleportPointId)
                                throw new InvalidOperationException("travel_request_owner_or_target");
                        }
                        // Dead players may observe field/NPC status or explicitly request revival, never move,
                        // attack, level up or execute tasks. A presentation cue is not a damage permission.
                        bool deadReadOnly=(playerHealthEnabled&&!field!.PlayerAlive&&packet.Opcode==NewConfiguredManualLevelProtocol.Action&&manual is not null&&Read<NewManualLevelRequest>(packet).Operation==NewManualLevelOperation.Read)||(inventoryNegotiated&&packet.Opcode==NewConfiguredInventoryRead.Request);
                        if(playerHealthEnabled&&!field!.PlayerAlive&&!deadReadOnly&&packet.Opcode is not (NewConfiguredPlayerHealthProtocol.ReviveRequest or NewConfiguredFieldAiProtocol.Poll or NewNpcQuestStatusProtocol.Request))throw new InvalidOperationException(packet.Opcode==NewConfiguredWorldContract.TravelRequest?"configured_world_travel_player_dead":"player_dead_actions_disabled");
                        bool ordinaryDead=ordinaryLife is not null&&!ordinaryLife.IsAlive;
                        bool ordinaryReadOnly=(equipmentNegotiated&&packet.Opcode==NewTrainingEquipmentProtocol.Request&&NewTrainingEquipmentProtocol.DecodeRequest(packet.Payload,equipmentAgreement,killExperienceAgreement).Operation is NewTrainingEquipmentOperation.Read or NewTrainingEquipmentOperation.Cancel)||(warningNegotiated&&packet.Opcode==NewConfiguredOrdinaryWarningProtocol.Request)||(inventoryNegotiated&&packet.Opcode==NewConfiguredInventoryRead.Request)||(packet.Opcode==NewNpcQuestStatusProtocol.Request&&npcStatus is not null)||(packet.Opcode==NewConfiguredManualLevelProtocol.Action&&manual is not null&&Read<NewManualLevelRequest>(packet).Operation==NewManualLevelOperation.Read);
                        // Only negotiated schema22 requests reach their typed rejection handlers while dead.
                        // Those handlers reject before writes; a generic rejection loses the issued RequestId.
                        bool default1267CorrelatedReply=default1267 is not null&&
                            (packet.Opcode==NewDefault1267Protocol.Request||
                             equipment is not null&&packet.Opcode==NewTrainingEquipmentProtocol.Request||
                             manual is not null&&packet.Opcode==NewConfiguredManualLevelProtocol.Action);
                        // Default14 training has no default1267 session, but still needs
                        // the existing handlers to correlate a certain death rejection.
                        bool training14CorrelatedReply=default1267 is null&&equipmentNegotiated&&
                            (equipment is not null&&packet.Opcode==NewTrainingEquipmentProtocol.Request||
                             manual is not null&&packet.Opcode==NewConfiguredManualLevelProtocol.Action);
                        if(ordinaryDead&&!ordinaryReadOnly&&!default1267CorrelatedReply&&!training14CorrelatedReply&&packet.Opcode is not(NewConfiguredOrdinaryPlayerLifeProtocol.Read or NewConfiguredOrdinaryPlayerLifeProtocol.Revive))throw new InvalidOperationException("ordinary_player_dead_actions_disabled");
                        if(packet.Opcode==NewDefault1267Protocol.Request)
                        {
                            if(default1267 is null)throw new InvalidOperationException("default1267_not_negotiated");
                            NewDefault1267Reply result;NewDefault1267Negotiation negotiated;
                            lock(hostGate){result=default1267.Handle(packet.Payload,path.Count>0);negotiated=default1267.Negotiation();}
                            await FrameCodec.WriteAsync(stream,NewDefault1267Protocol.Response,NewDefault1267ReplyCodec.Encode(result,negotiated,result.RequestId),stop);
                            await State();
                        }
                        else if(packet.Opcode==NewConfiguredOrdinaryWarningProtocol.Request&&warningNegotiated&&all31 is NewConfiguredManualLevelCombatSession warningSession)
                        {warningSession.OrdinaryWarningRequest(NewConfiguredOrdinaryWarningProtocol.Decode<NewOrdinaryWarningRequest>(packet.Payload),Environment.TickCount64);}
                        else if(packet.Opcode==NewConfiguredOrdinaryPlayerLifeProtocol.Read&&ordinaryLife is not null)
                        {await OrdinaryLifeMessage(ordinaryLife.Read(NewConfiguredOrdinaryPlayerLifeProtocol.Decode<NewOrdinaryPlayerLifeRead>(packet.Payload)));}
                        else if(packet.Opcode==NewConfiguredOrdinaryPlayerLifeProtocol.Revive&&ordinaryLife is not null)
                        {
                            var request=NewConfiguredOrdinaryPlayerLifeProtocol.Decode<NewOrdinaryPlayerLifeRevive>(packet.Payload);
                            NewOrdinaryPlayerLifeState before;bool accepted;lock(hostGate)accepted=ordinaryLife.TryBeginRevive(request,out before);
                            if(!accepted)await OrdinaryLifeMessage(new(1,NewConfiguredOrdinaryPlayerLifeProtocol.Mode,request.RequestId,false,"Rejected:death_scope_or_sequence",before));
                            else
                            {
                                var old=all31;var beforePosition=current;NewOrdinaryPlayerLifeMessage revived;
                                try
                                {
                                    lock(hostGate)
                                    {
                                        ClearPath();npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();default1267?.Invalidate();
                                        var entry=catalog.Entry(current.ClientMapId,checked(current.MapEpoch+1),checked(current.Revision+1));
                                        fieldEntryUncertain=true;var next=CreateAll31(entry)??throw new InvalidOperationException("ordinary_life_new_entry_required");
                                        current=entry;all31=next;revived=ordinaryLife.CompleteRevive(request,before,entry);fieldEntryUncertain=false;normalGeneric?.BeginRoster();default1267?.BeginRoster();
                                    }
                                    await State();await Roster(inventoryRetiredPosition:beforePosition,retiredOrdinaryLife:before,retiredWarningOwner:before);await Health();await Progress();await State();await OrdinaryLifeMessage(revived);
                                }
                                catch(Exception error)when(error is InvalidOperationException or InvalidDataException or JsonException){throw new InvalidDataException("ordinary_life_revive_entry_failed",error);}
                                finally{old?.Dispose();}
                            }
                        }
                        else if(packet.Opcode==NewRecordedQuestLogProtocol.Request&&questLog is not null)
                        {
                            var request=NewRecordedQuestLogProtocol.DecodeRequest(packet.Payload);
                            var reply=questLog.Read(request);
                            await FrameCodec.WriteAsync(stream,NewRecordedQuestLogProtocol.Reply,NewRecordedQuestLogProtocol.EncodeReply(reply),stop);
                        }
                        else if(packet.Opcode==NewTrainingEquipmentProtocol.Request&&equipment is not null)
                        {
                            var request=NewTrainingEquipmentProtocol.DecodeRequest(packet.Payload,equipment.Default1267,equipment.KillExperience);NewTrainingEquipmentReply reply;
                            lock(hostGate){reply=equipment.Handle(request);}
                            await FrameCodec.WriteAsync(stream,NewTrainingEquipmentProtocol.Reply,NewTrainingEquipmentProtocol.EncodeReply(reply,equipment.Default1267,equipment.KillExperience),stop);
                            if(equipment.IsFaulted||save.IsFaulted)break;
                        }
                        else if(packet.Opcode==NewConfiguredInventoryRead.Request&&inventoryNegotiated)
                        {
                            var request=NewConfiguredInventoryRead.DecodeRequest(packet.Payload);
                            System.Collections.Immutable.ImmutableArray<ReadOnlyMemory<byte>> frames;
                            lock(hostGate)
                            {
                                frames=inventorySession is not null?inventorySession.Read(hostGate,request):System.Collections.Immutable.ImmutableArray.Create<ReadOnlyMemory<byte>>(NewConfiguredInventoryRead.EncodeReply(new(NewConfiguredInventoryRead.Version,NewConfiguredInventoryRead.Mode,request.RequestId,request.Owner,"Rejected","not_ready")));
                            }
                            // Send one immutable captured root; do not clear movement or touch task capabilities.
                            foreach(var body in frames)await FrameCodec.WriteAsync(stream,NewConfiguredInventoryRead.Reply,body.ToArray(),stop);
                        }
                        else if(packet.Opcode==NewConfiguredPlayerHealthProtocol.ReviveRequest&&playerHealthEnabled)
                        {
                            var request=mapScopedEnabled?NewConfiguredMapOwnedPlayerHealthProtocol.Decode<NewPlayerHealthReviveRequest>(packet.Payload):NewConfiguredPlayerHealthProtocol.Decode<NewPlayerHealthReviveRequest>(packet.Payload);
                            NewFieldPlayerReviveIntent? intent=null;NewPlayerHealthState snapshot;bool accepted;
                            lock(hostGate){accepted=request.RequestId>lastPlayerReviveRequest&&field!.TryBeginPlayerRevive(request,out intent);lastPlayerReviveRequest=Math.Max(lastPlayerReviveRequest,request.RequestId);snapshot=field!.PlayerHealthSnapshot()!;}
                            if(!accepted)await PlayerHealthMessage(new(playerHealthVersion,playerHealthMode,request.RequestId,false,"Rejected:death_scope_or_replay",snapshot));
                            else
                            {
                                // Any partial entry/ACK failure closes the session; no positive proof or false heal.
                                var old=field!;var inventoryBeforeRevive=current;
                                try
                                {
                                    lock(hostGate)
                                    {
                                        ClearPath();npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();default1267?.Invalidate();
                                        var entry=catalog.Entry(mapScopedEnabled?current.ClientMapId:fieldMap,checked(current.MapEpoch+1),checked(current.Revision+1));
                                        var next=(INewConfiguredFieldRuntimeSession)CreateAll31(entry)!;
                                        current=entry;all31=next;field=next;playerLifeSequence=intent!.NextLifeSequence;
                                    }
                                    await State();await Roster(playerRevive:true,inventoryRetiredPosition:inventoryBeforeRevive);await Health();await Progress();await State();
                                    NewPlayerHealthState revived;lock(hostGate){old.RetirePlayerAfterReviveEntry(intent!,field!);revived=field!.PlayerHealthSnapshot()!;}
                                    await PlayerHealthMessage(new(playerHealthVersion,playerHealthMode,intent!.RequestId,true,"Revived",revived,intent.Proof));
                                }
                                catch(Exception e)when(e is InvalidOperationException or InvalidDataException or JsonException){throw new InvalidDataException("player_health_revive_entry_failed",e);}
                                finally{old.Dispose();}
                            }
                        }
                        else if(packet.Opcode==NewConfiguredWorldStopProtocol.Request)
                        {
                            var request=Read<NewConfiguredWorldStopRequest>(packet);
                            NewConfiguredWorldStopResult result;
                            lock(hostGate)
                            {
                                // Positive native-explorer owner only. Never a field, life,
                                // manual, combat or negotiated motion cancellation capability.
                                bool explorer=save is NewConfiguredNativePersistence&&!combatEnabled&&
                                    combat is null&&all31 is null&&field is null&&ordinaryLife is null&&
                                    motion is null&&manual is null&&equipment is null;
                                string? rejected=!explorer?"configured_world_stop_explorer_only":
                                    request.RequestId<=0||request.RequestId<=lastExplorerStopRequest?"configured_world_stop_request_order":
                                    request.MapEpoch!=current.MapEpoch||request.Revision!=current.Revision?"configured_world_stale_scope":null;
                                if(rejected is not null)result=new(request.RequestId,false,rejected,current);
                                else
                                {
                                    var stopped=current with{Revision=checked(current.Revision+1)};
                                    // Persist first: a failed save must not produce a success receipt.
                                    save.Commit(stopped);current=stopped;ClearPath();
                                    npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();
                                    generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();default1267?.Invalidate();
                                    lastExplorerStopRequest=request.RequestId;
                                    result=new(request.RequestId,true,"Stopped",current);
                                }
                            }
                            await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldStopProtocol.Result,result,stop);
                            await State();
                        }
                        else if(packet.Opcode==NewConfiguredWorldContract.MoveRequest)
                        {
                            var move=Read<NewConfiguredWorldMoveRequest>(packet);
                            if(move.MapEpoch!=current.MapEpoch||move.Revision!=current.Revision)throw new InvalidOperationException("configured_world_stale_scope");
                            var route=catalog.FindAuthoritativePath(current.ClientMapId,current.X,current.Z,move.TargetX,move.TargetZ)??throw new InvalidOperationException("configured_world_no_path");
                            lock(hostGate){npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();default1267?.Invalidate();long nextRevision=checked(current.Revision+1);if(motion is not null&&motionEntryReady){try{var acceptedMotion=motion.AcceptRoute(motionOwner!,motionLife,nextRevision,current.X,current.Z,route);motionRevision=nextRevision;motionFrames.Enqueue(acceptedMotion);}catch(InvalidOperationException error){throw new InvalidDataException("ordinary_motion_authority_failed",error);}}equipment?.Invalidate();path.Clear();foreach(var point in route)path.Enqueue(point);current=current with{Revision=nextRevision};}await State();if(ordinaryLife is not null)await Health();
                        }
                        else if(packet.Opcode==NewConfiguredWorldContract.TravelRequest)
                        {
                            if(familyBinding is not null||composite is not null)throw new InvalidOperationException("talk_family_source_map1_travel_disabled");
                            if(playerHealthTransfer&&playerTransferSequence==long.MaxValue)throw new InvalidOperationException("player_health_transfer_sequence_exhausted");
                            if(playerHealthEnabled&&!playerHealthTransfer)throw new InvalidOperationException("player_health_all_travel_disabled");
                            if(fieldEnabled&&!mapScopedEnabled)throw new InvalidOperationException("NEW_map3_field_experiment_travel_disabled");
                            if(combat is not null)throw new InvalidOperationException("NEW_combat_profile_map1_only");
                            var request=Read<NewConfiguredWorldTravelRequest>(packet);
                            var proposal=travel.Prepare(current,request.PortalKey,request.MapEpoch,request.Revision);travel.ValidateCommit(current,proposal);
                            var retiredOrdinaryTravelOwner=ordinaryLife?.Snapshot();
                            var retiredWarningOwner=warningNegotiated?retiredOrdinaryTravelOwner:null;
                            if(mapScopedEnabled)
                            {
                                // Real guide/source contact was checked above. Membership grants no shortcut around it.
                                _=mapScopedConfiguration!.RequireMap(current.ClientMapId);_=mapScopedConfiguration.RequireMap(proposal.After.ClientMapId);
                                NewMapScopedPlayerHealthAuthority.TransferTicket? healthTransfer=null;
                                try
                                {
                                    lock(hostGate)
                                    {
                                        ClearPath();npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();
                                        fieldEntryUncertain=true;
                                        healthTransfer=NewMapScopedFieldTravelTransition.Commit(hostGate,manualSave!,travel,proposal,ref current,ref all31,ref field,
                                            entry=>(NewConfiguredMapScopedFieldCombatSession)CreateAll31(entry)!,playerHealthTransfer?checked(playerTransferSequence+1):0);
                                        fieldEntryUncertain=false;
                                    }
                                    await State();await Roster(retiredFieldPosition:proposal.Before,healthTransfer:healthTransfer,inventoryRetiredPosition:proposal.Before);await Health();await Progress();await State();
                                    if(healthTransfer is not null)
                                    {
                                        NewPlayerHealthMessage transferred;
                                        lock(hostGate){transferred=((NewConfiguredMapScopedFieldCombatSession)field!).CompletePlayerTransfer(healthTransfer);if(transferred.State.LifeSequence!=playerLifeSequence)throw new InvalidDataException("player_health_transfer_life_changed");playerTransferSequence=transferred.TransferProof!.Sequence;}
                                        await PlayerHealthMessage(transferred);
                                    }
                                }
                                catch(Exception error)when(healthTransfer is not null&&(error is InvalidOperationException or InvalidDataException or JsonException))
                                {throw new InvalidDataException("player_health_transfer_entry_failed",error);}
                                finally{healthTransfer?.Dispose();}
                            }
                            else
                            {
                            lock(hostGate){npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();default1267?.Invalidate();if(all31Enabled){
                                    if(correlatedTravel is not null){correlatedTravel.BeforeMutation(proposal.After);travelEntryUncertain=true;}
                                    save.Commit(current);var next=CreateAll31(proposal.After,correlatedTravel);var old=all31;current=proposal.After;all31=next;old?.Dispose();normalGeneric?.BeginRoster();default1267?.BeginRoster();quest?.Dispose();quest=current.ClientMapId==1?new NewConfiguredQuest1201Session((INewConfiguredQuestPersistence)save,()=>current,()=>actors?.Snapshot()??throw new InvalidOperationException("quest_roster"),npcSource!):null;
                                }else{save.Commit(proposal.After);current=proposal.After;}ClearPath();}
                            correlatedTravel?.Observe();
                            await State();await Roster(inventoryRetiredPosition:proposal.Before,retiredWarningOwner:retiredWarningOwner,retiredOrdinaryTravelOwner:retiredOrdinaryTravelOwner);await Health();await Progress();await State();await OrdinaryLifeSnapshot();
                            if(correlatedTravel is not null)travelEntryUncertain=false;
                            }
                        }
                        else if(packet.Opcode==NewConfiguredManualLevelProtocol.Action&&manual is not null)
                        {
                            var request=Read<NewManualLevelRequest>(packet);NewManualLevelReply result;
                            lock(hostGate){bool contact=request.Operation is NewManualLevelOperation.Open or NewManualLevelOperation.Confirm;
                                // Wrong-scope requests cannot stop movement or commit a new pose.
                                if(contact&&(default1267 is null||ordinaryLife?.IsAlive==true)&&ordinaryLife?.IsAlive!=false&&NewConfiguredManualLevelProtocol.Shape(request)&&request.MapId==current.ClientMapId&&request.MapEpoch==current.MapEpoch&&request.WorldRevision==current.Revision){ClearPath();npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();default1267?.Invalidate();save.Commit(current);}
                                result=manual.Handle(request);if(composite is not null&&result.Prompt is{} prompt)result=result with{Prompt=prompt with{Notice=NewConfiguredKillTaskTransport.ManualLevelNotice}};
                            }
                            await FrameCodec.WriteJsonAsync(stream,request.Operation==NewManualLevelOperation.Read?NewConfiguredManualLevelProtocol.State:NewConfiguredManualLevelProtocol.Reply,result,stop);
                            if(manual.IsFaulted||save.IsFaulted)break;
                        }
                        else if(packet.Opcode==NewConfiguredGuide1203Protocol.Action&&guide is not null)
                        {
                            NewConfiguredGuide1203Reply result;
                            lock(hostGate)
                            {
                                // Read/Cancel observe or retire a Guide capability; they must not stop ordinary walking
                                // or cancel unrelated1201/1202/source-NPC capabilities. Only contact actions persist live pose.
                                bool contactAction=NewConfiguredGuide1203Protocol.TryDecode(packet.Payload,out var intent)&&intent!.Operation is NewConfiguredGuideOperation.Open or NewConfiguredGuideOperation.Confirm;
                                if(contactAction&&all31Enabled&&current.ClientMapId!=1)throw new InvalidOperationException("all31_quest_map1_only");
                                if(contactAction){ClearPath();npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();default1267?.Invalidate();save.Commit(current);}
                                result=guide.Handle(packet.Payload);
                            }
                            await FrameCodec.WriteJsonAsync(stream,NewConfiguredGuide1203Protocol.Reply,result,stop);if(save.IsFaulted||guide.IsFaulted)break;await State();
                        }
                        else if(packet.Opcode==NewConfiguredFieldAiProtocol.Poll&&field is not null)
                        {
                            if(field is NewConfiguredMapScopedFieldCombatSession mapScopedSession)
                            {
                                var request=NewConfiguredMapScopedFieldPresentation.DecodePoll(packet.Payload);NewFieldMapScopedFramePart[] parts;
                                lock(hostGate)parts=mapScopedSession.Poll(request,windupPresentationNegotiated);
                                foreach(var part in parts)await FrameCodec.WriteJsonAsync(stream,NewConfiguredMapScopedFieldPresentation.FrameOpcode,part,stop);
                            }
                            else if(field is NewConfiguredFullRosterFieldCombatSession fullRosterSession)
                            {
                                var request=NewConfiguredFieldPresentationV3.DecodePoll(packet.Payload);NewFieldV3FramePart[] parts;
                                lock(hostGate)parts=fullRosterSession.Poll(request);
                                foreach(var part in parts)await FrameCodec.WriteJsonAsync(stream,NewConfiguredFieldPresentationV3.FrameOpcode,part,stop);
                            }
                            else if(field is NewConfiguredPrototypeFieldCombatSession prototypeSession)
                            {
                                var request=NewConfiguredFieldPresentationV2.DecodePoll(packet.Payload);NewFieldV2FramePart[] parts;
                                lock(hostGate)parts=prototypeSession.Poll(request);
                                foreach(var part in parts)await FrameCodec.WriteJsonAsync(stream,NewConfiguredFieldPresentationV2.FrameOpcode,part,stop);
                            }
                            else
                            {
                                var request=NewConfiguredFieldAiProtocol.Decode<NewFieldAiPoll>(packet.Payload);NewFieldAiFrame frame;
                                lock(hostGate)frame=((NewConfiguredFieldCombatSession)field).Poll(request);
                                await FrameCodec.WriteJsonAsync(stream,NewConfiguredFieldAiProtocol.Frame,frame,stop);
                            }
                        }
                        else if(packet.Opcode==NewConfiguredObservedPreparedStrikeRouteProtocol.Request)
                        {
                            NewObservedPreparedStrikeRouteReply reply;
                            lock(hostGate)reply=observedPreparedRoute?.Handle(packet.Payload)??new(0,false,"Rejected:owner_not_admitted",null,null);
                            await FrameCodec.WriteJsonAsync(stream,NewConfiguredObservedPreparedStrikeRouteProtocol.Reply,reply,stop);
                            if(all31?.IsFaulted==true)break;
                        }
                        else if(packet.Opcode==NewConfiguredPreparedStrikeRouteProtocol.Request)
                        {
                            NewPreparedStrikeRouteReply reply;
                            lock(hostGate)reply=preparedRoute?.Handle(packet.Payload)??new(0,false,"Rejected:owner_not_admitted",null,null);
                            await FrameCodec.WriteJsonAsync(stream,NewConfiguredPreparedStrikeRouteProtocol.Reply,reply,stop);
                            if(all31?.IsFaulted==true)break;
                        }
                        else if(packet.Opcode==NewConfiguredAll31CombatProtocol.Attack&&all31 is not null)
                        {
                            var request=Read<NewConfiguredAll31Attack>(packet);
                            var result=ExecuteOwnedAttack(hostGate,all31,request,field is not null,
                                ()=>{if(request.MapId==current.ClientMapId&&request.MapEpoch==current.MapEpoch&&request.WorldRevision==current.Revision){ClearPath();npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();default1267?.Invalidate();}},
                                ()=>{ClearPath();npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();default1267?.Invalidate();});
                            await FrameCodec.WriteJsonAsync(stream,NewConfiguredAll31CombatProtocol.Result,windupFeedbackNegotiated?result:result with{WindupFeedback=null},stop);if(all31.IsFaulted)break;if(result.Code=="Committed"){if(talkKill is not null)lock(hostGate){talkKill.ReconcileAfterAttackAcknowledged();}if(normalGeneric is not null)lock(hostGate){normalGeneric.ReconcileCommittedDeaths();}await Health();await Progress();}await State();
                            if(field is null&&all31 is NewConfiguredManualLevelCombatSession ordinaryReactionSession)
                            {
                                NewConfiguredOrdinaryReaction? reaction;lock(hostGate)reaction=ordinaryReactionSession.TakeOrdinaryReaction();
                                if(reaction is not null)await FrameCodec.WriteJsonAsync(stream,NewConfiguredOrdinaryReactionProtocol.Facing,reaction,stop);
                            }
                        }
                        else if(packet.Opcode==NewConfiguredCombatProtocol.Attack&&combat is not null)
                        {
                            var request=Read<NewConfiguredCombatAttack>(packet);NewConfiguredCombatResult result;
                            lock(hostGate){ClearPath();npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();default1267?.Invalidate();result=combat.Attack(request);}await FrameCodec.WriteJsonAsync(stream,NewConfiguredCombatProtocol.Result,result,stop);
                            if(combat.IsFaulted)break;if(result.Code=="Committed"){await Health();await Progress();}await State();
                        }
                        else if(packet.Opcode==NewConfiguredCombatProtocol.Quest1202Action&&killQuest is not null)
                        {
                            var request=Read<NewConfiguredQuest1202Action>(packet);NewConfiguredQuest1202Result result;
                            lock(hostGate){if(all31Enabled&&request.Action=="Progress")result=killQuest.Progress();else{if(all31Enabled&&current.ClientMapId!=1)throw new InvalidOperationException("all31_quest_map1_only");ClearPath();save.Commit(current);npc?.Invalidate();quest?.Invalidate();guide?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();default1267?.Invalidate();result=killQuest.Handle(request);}}
                            await FrameCodec.WriteJsonAsync(stream,NewConfiguredCombatProtocol.Quest1202Result,result,stop);if(save.IsFaulted)break;await State();
                        }
                        else if(NewConfiguredQuest1201Protocol.IsRequest(packet.Opcode)&&quest is not null)
                        {
                            var request=Read<NewConfiguredQuest1201Request>(packet);
                            // Stop before synchronizing the trusted live position. No client supplies aggregate context.
                            NewConfiguredQuest1201Result result;lock(hostGate){ClearPath();save.Commit(current);npc?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();default1267?.Invalidate();result=quest.Handle(packet.Opcode,request);}
                            await FrameCodec.WriteJsonAsync(stream,NewConfiguredQuest1201Protocol.Result,result,stop);
                            if(save.IsFaulted)break;await State();
                        }
                        else if(packet.Opcode==NewConfiguredGuide1206.Request&&normalGeneric is not null&&manualSave?.DefaultGenericGuideBinding is not null)
                        {
                            var request=NewConfiguredGuide1206.DecodeRequest(packet.Payload);NewGuide1206Reply reply;
                            lock(hostGate){reply=normalGeneric.HandleGuide1206(request);if(reply.Status!="Rejected"&&request.Operation!=NewGuide1206Operation.Cancel){ClearPath();npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();}}
                            await FrameCodec.WriteJsonAsync(stream,NewConfiguredGuide1206.Reply,reply,stop);if(save.IsFaulted)break;await State();
                        }
                        else if(packet.Opcode==NewConfiguredKillTaskTransport.Request&&(talkKill is not null||normalGeneric is not null))
                        {
                            var request=NewConfiguredKillTask.DecodeRequest(packet.Payload);NewKillTaskReply reply;
                            lock(hostGate){reply=normalGeneric is not null?normalGeneric.HandleKill(request):talkKill!.HandleKill(request);if(reply.Status!="Rejected"&&request.Operation!=NewKillTaskOperation.Cancel){ClearPath();npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();}}
                            await FrameCodec.WriteJsonAsync(stream,NewConfiguredKillTaskTransport.Reply,reply,stop);if(save.IsFaulted)break;await State();
                        }
                        else if(packet.Opcode==NewConfiguredTalkFamily.Request&&(family is not null||talkKill is not null||normalGeneric is not null))
                        {
                            var request=NewConfiguredTalkFamily.DecodeRequest(packet.Payload);NewTalkFamilyReply reply;
                            lock(hostGate){reply=normalGeneric is not null?normalGeneric.Handle(request):family is not null?family.Handle(request):talkKill!.HandleTalk(request);if(reply.Status!="Rejected"&&request.Operation!=NewTalkFamilyOperation.Cancel){ClearPath();npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();}}
                            await FrameCodec.WriteJsonAsync(stream,NewConfiguredTalkFamily.Reply,reply,stop);if(save.IsFaulted)break;await State();
                        }
                        else if(packet.Opcode==NewGenericTalk1204Protocol.Request&&generic is not null)
                        {
                            var request=Read<NewGenericTalk1204Request>(packet);NewGenericTalk1204Reply reply;
                            lock(hostGate){if(generic.MayFreezeFor(request)){ClearPath();save.Commit(current);npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();}reply=generic.Handle(request);}
                            await FrameCodec.WriteJsonAsync(stream,NewGenericTalk1204Protocol.Reply,reply,stop);if(save.IsFaulted)break;await State();
                        }
                        else if(packet.Opcode==NewNpcQuestStatusProtocol.Request&&npcStatus is not null)
                        {
                            var request=Read<NewNpcQuestStatusRequest>(packet);
                            try{var observed=npcStatus.Read(request);await FrameCodec.WriteJsonAsync(stream,NewNpcQuestStatusProtocol.Reply,observed,stop);}
                            catch(InvalidDataException)
                            {
                                // Rejections also leave path, original NPC tokens and all task capabilities alone.
                                await FrameCodec.WriteJsonAsync(stream,NewNpcQuestStatusProtocol.Reply,new NewNpcQuestStatusReply(1,NewNpcQuestStatusProtocol.Profile,request.RequestId,request.ViewGeneration,false,"status_read_rejected",manualSave!.ConnectionGeneration,current.ClientMapId,current.MapEpoch,current.Revision,0,"",request.Entity,request.Spawn,request.Prototype,request.Generation,npcSource!.IdentitySha256,"",[]),stop);
                            }
                        }
                        else if(packet.Opcode is NewConfiguredNpcReadProtocol.Open or NewConfiguredNpcReadProtocol.Read && npc is not null && actors is not null)
                        {
                            var request=Read<NewConfiguredNpcReadRequest>(packet);
                            lock(hostGate){quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();default1267?.Invalidate();}
                            try
                            {
                                NewConfiguredNpcReadResult result;lock(hostGate){result=packet.Opcode==NewConfiguredNpcReadProtocol.Open?npc.Open(request,current,actors.Snapshot()):npc.Read(request,current,actors.Snapshot());ClearPath();if(default1267 is not null)save.Commit(current);}
                                // Reading freezes pending walking, but does not accept/complete a quest or write a reward.
                                await FrameCodec.WriteJsonAsync(stream,NewConfiguredNpcReadProtocol.Result,result,stop);
                            }
                            catch(InvalidOperationException error)
                            {await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.Rejected,new NewConfiguredWorldRejected(error.Message,current.MapEpoch,current.Revision,request.RequestId),stop);}
                            await State();
                        }
                        else throw new InvalidOperationException("configured_world_opcode_rejected");
                        if(default1267 is not null)await State(); // Publish the latest acknowledged same-root CAS after every accepted action.
                    }
                    catch(InvalidOperationException e)
                    {if(correlatedTravel is null){await Reject(e.Message);await State();}else correlatedFailure=true;}
                    finally {correlatedTravel?.Finish();}
                    if(correlatedTravel is not null)
                    {
                        var terminal=correlatedTravel.Observe();
                        await FrameCodec.WriteJsonAsync(stream,NewConfiguredTravelResultProtocol.Result,terminal,stop);
                        if(terminal.Outcome==NewTravelOutcome.OutcomeUnknown||correlatedFailure&&terminal.Outcome==NewTravelOutcome.Committed)
                            throw new InvalidDataException("travel_entry_outcome_requires_reconnect_no_retry");
                    }
                    pending=FrameCodec.ReadAsync(stream,lifetime.Token);
                }
                double now=Stopwatch.GetTimestamp()/(double)Stopwatch.Frequency,remaining=Math.Min(.25,Math.Max(0,now-previous))*NewConfiguredWorldContract.Speed;previous=now;
                bool changed=false;
                lock(hostGate){
                if(ordinaryLife is not null&&!ordinaryLife.IsAlive)ClearPath(NewConfiguredMotionPhase.Died);
                while(path.TryPeek(out var target)&&remaining>0)
                {
                    double dx=target.X-current.X,dz=target.Z-current.Z,d=Math.Sqrt(dx*dx+dz*dz);
                    if(!catalog.TryResolveMovementStep(current.ClientMapId,current.X,current.Z,target.X,target.Z,out var resolved)){ClearPath(NewConfiguredMotionPhase.Blocked);break;}
                    if(d<=remaining){current=current with{X=resolved.X,Z=resolved.Z};remaining-=d;path.Dequeue();changed=true;ObserveMotionStep();}
                    else{double x=current.X+dx/d*remaining,z=current.Z+dz/d*remaining;if(!catalog.TryResolveMovementStep(current.ClientMapId,current.X,current.Z,x,z,out var step)){ClearPath(NewConfiguredMotionPhase.Blocked);break;}current=current with{X=step.X,Z=step.Z};remaining=0;changed=true;ObserveMotionStep();}
                }
                if(changed&&path.Count==0){save.Commit(current);if(motion is not null&&motionEntryReady&&motion.Active)motionFrames.Enqueue(motion.Arrived(motionOwner!,motionLife,motionRevision,current.X,current.Z,true));}}
                if(changed)await State();
                await FlushMotion();
                // Never invoke source population lifecycle timers as a second combat authority.
                if(all31 is not null)
                {
                    bool respawn=false,ticked=false;
                    lock(hostGate)
                    {
                        // Moving ordinary owners persist a pose only when a real respawn is due.
                        // Keep the same pose fence and never clear or otherwise alter the accepted route.
                        if(path.Count==0||all31 is NewConfiguredManualLevelCombatSession ordinaryLifecycle&&ordinaryLifecycle.HasDueOrdinaryRespawn())
                        {
                            save.Commit(current);ticked=true;respawn=all31.Tick();
                            if(respawn){guide?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();default1267?.Invalidate();}
                        }
                    }
                    if(respawn){await Health();await Progress();}if(ticked&&all31.IsFaulted)break;
                }
                // Ordinary AI/health is awaited exactly once regardless of the negotiated mode.
                await TickOrdinaryOwner();
                var observedPreparedEvent=await AdvanceObservedPreparedAfterOrdinaryAsync(()=>Task.CompletedTask,()=>{lock(hostGate)return observedPreparedRoute?.Advance();});
                if(observedPreparedEvent is not null)
                {
                    if(observedPreparedEvent.RequiresCommittedReconciliation)lock(hostGate){ClearPath();npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();default1267?.Invalidate();}
                    var state=observedPreparedEvent.State;
                    var reply=new NewObservedPreparedStrikeRouteReply(0,state.Phase is "Committed" or "Cancelled",state.Code,state.Scope,state);
                    if(!await PublishOwnedAttackAsync(state.Phase,()=>FrameCodec.WriteJsonAsync(stream,NewConfiguredObservedPreparedStrikeRouteProtocol.Reply,reply,stop),()=>all31?.IsFaulted??true,ReconcileOwnedDeaths,Health,Progress,State,state.Phase=="Committed"?OrdinaryReaction:()=>Task.CompletedTask))break;
                }
                var preparedEvent=await AdvancePreparedAfterOrdinaryAsync(()=>Task.CompletedTask,()=>{lock(hostGate)return preparedRoute?.Advance();});
                if(preparedEvent is not null)
                {
                    if(preparedEvent.RequiresCommittedReconciliation)lock(hostGate){ClearPath();npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();default1267?.Invalidate();}
                    var state=preparedEvent.State;
                    var reply=new NewPreparedStrikeRouteReply(0,state.Phase is "Committed" or "Cancelled",state.Code,state.Scope,state);
                    if(!await PublishOwnedAttackAsync(state.Phase,()=>FrameCodec.WriteJsonAsync(stream,NewConfiguredPreparedStrikeRouteProtocol.Reply,reply,stop),()=>all31?.IsFaulted??true,ReconcileOwnedDeaths,Health,Progress,State,state.Phase=="Committed"?OrdinaryReaction:()=>Task.CompletedTask))break;
                }
                if(field is not null)
                {
                    NewFieldPlayerContact[] contacts=[];
                    lock(hostGate)
                    {
                        field.TickRuntime();if(playerHealthEnabled)contacts=field.DrainPlayerContacts();
                        if(contacts.Any(c=>c.Died)){ClearPath();npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();default1267?.Invalidate();}
                    }
                    if(field.IsFaulted)break;
                    foreach(var contact in contacts)await PlayerHealthMessage(new(playerHealthVersion,playerHealthMode,0,true,"ContactDamage",contact.After));
                }
                if(combat is not null&&path.Count==0){bool respawn;lock(hostGate){save.Commit(current);respawn=combat.Tick();if(respawn){guide?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();default1267?.Invalidate();}}if(respawn){await Health();await Progress();}if(combat.IsFaulted)break;}
            }
        }
        finally
        {
            lock(hostGate){preparedRosterReady=false;preparedRoute?.Dispose();preparedRoute=null;observedPreparedRoute?.Dispose();observedPreparedRoute=null;}
            lifetime.Cancel();RetireInventory();lock(hostGate){family?.Dispose();talkKill?.Dispose();normalGeneric?.Dispose();generic?.Dispose();sessionActive=false;guide?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();default1267?.Invalidate();killQuest?.Invalidate();actors?.Dispose();if(!fieldEntryUncertain&&!travelEntryUncertain&&!save.IsFaulted&&!(combat?.IsFaulted??false)&&!(all31?.IsFaulted??false))save.Commit(current);all31?.Dispose();quest?.Dispose();}
            if(pending is not null)try{await pending;}catch(Exception e)when(e is IOException or OperationCanceledException or ObjectDisposedException){}
        }
    }
}

using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.World;
using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private Action<Exception>? _travelLiveFailure;
    internal void WriteFactionTravelLiveFailure(Exception error)=>_travelLiveFailure?.Invoke(error);
    internal async Task RunFactionTravelLiveProbe()
    {
        string output=OS.GetEnvironment("FACTION_TRAVEL_LIVE_OUTPUT");
        if(output.Length==0)throw new InvalidOperationException("explicit_isolated_output_required");
        Directory.CreateDirectory(output);var cases=new List<string>();var captures=new List<object>();
        var json=new JsonSerializerOptions{WriteIndented=true};
        void Report(bool passed,string failure="")=>File.WriteAllText(Path.Combine(output,"travel-live.json"),JsonSerializer.Serialize(new{
            passed,failure,cases,captures,scope="Rendered real BusinessMain with separately launched production Host class in an isolated QA harness. Real FIFO replies are delayed/dropped only in named tests; a test clock expires one resume ticket. The isolated map tree contains one clearly identified user-provided test texture, not byte-proven original art. Random account credentials stay in memory; no existing user account or plaintext ticket captured"},json));
        _travelLiveFailure=e=>Report(false,e.GetType().Name+":"+e.Message);
        void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);cases.Add(name);GD.Print("PASS FACTION_TRAVEL_LIVE "+name);}
        async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        async Task Until(Func<bool> predicate,string stage,double seconds=60)
        {var deadline=DateTime.UtcNow.AddSeconds(seconds);while(!predicate()){if(DateTime.UtcNow>=deadline)throw new TimeoutException(stage+";notice="+_ui.AdventureNotice);await Frame();}}
        async Task Capture(string name)
        {
            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            using var pixels=GetViewport().GetTexture().GetImage();var colors=new HashSet<uint>();
            for(int y=0;y<pixels.GetHeight();y+=8)for(int x=0;x<pixels.GetWidth();x+=8)colors.Add(pixels.GetPixel(x,y).ToRgba32());
            Check(colors.Count>64,name+"_actual_rendered_pixels");
            Check(pixels.SavePng(Path.Combine(output,name+".png"))==Error.Ok,name+"_capture_saved");
            captures.Add(new{name,pixelSha256=Convert.ToHexString(SHA256.HashData(pixels.GetData())).ToLowerInvariant(),colors=colors.Count});
        }
        int RequestCount(ushort opcode)
        {using var trace=JsonDocument.Parse(File.ReadAllText(Path.Combine(output,"trace.json")));return trace.RootElement.GetProperty("counts").TryGetProperty(opcode.ToString(),out var count)?count.GetInt32():0;}
        void Press(string name)
        {var b=_ui.FindChildren(name,"Button",true,false).OfType<Button>().FirstOrDefault(b=>b.IsVisibleInTree()&&!b.Disabled)??throw new InvalidOperationException("missing_enabled_ui_"+name);b.EmitSignal(Button.SignalName.Pressed);}
        async Task InputMouse(Vector2 point,bool down)
        {
            GetViewport().PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,ButtonMask=down?MouseButtonMask.Left:0,Pressed=down},true);
            for(int i=0;i<3;i++)await Frame();
        }
        async Task Click(Vector2 point){await InputMouse(point,true);await InputMouse(point,false);}
        async Task KeyTap(Key key)
        {
            GetViewport().PushInput(new InputEventKey{Pressed=true,Echo=false,Keycode=key},true);await Frame();
            GetViewport().PushInput(new InputEventKey{Pressed=false,Echo=false,Keycode=key},true);await Frame();
        }
        bool CurrentPathIdle()
        {
            if(!PathOwnsInput)return true;
            if(_pathClient is not {Phase:PathClientPhase.Active} path||_adventureMovement is not{} movement)return false;
            if(path.LastInputSequence==0)return path.ActivationAuthority is{Saved:true,Moving:false} activation&&activation.Session==movement.Session&&activation.PositionRevision==movement.PositionRevision&&activation.XQ16==movement.XQ16&&activation.YQ16==movement.YQ16;
            return path.AuthorityInputSequence==path.LastInputSequence&&path.Authority is{Saved:true,Moving:false} cursor&&cursor.PositionRevision==movement.PositionRevision&&cursor.XQ16==movement.XQ16&&cursor.YQ16==movement.YQ16;
        }
        async Task Idle(string label)
        {await Until(()=>AdventureGameplayReady&&_adventureMovement is{Moving:false,Saved:true}&&_pendingAdventureMovement is null&&!NpcApproachForeignBusy&&_pendingStarterStory is null&&!_ui.ModalOpen&&CurrentPathIdle(),label);}
        async Task PointerMovementAndNpc(string label,bool pathEnabled)
        {
            PathMovementEnabledForQa=pathEnabled;
            if(pathEnabled)await Until(()=>_pathClient?.Phase==PathClientPhase.Active,label+"_qa_path_negotiated");
            else {ProcessPathMovement();Check(_pathClient is null,label+"_legacy_default");}
            await Idle(label+"_pointer_ready");
            Vec3 start=_adventureMovement!.Position;Vector2? target=null;
            foreach(var delta in new[]{new Vector2(2.2f,0),new Vector2(-2.2f,0),new Vector2(0,2.2f),new Vector2(0,-2.2f)})
            {
                var candidate=new Vec3(start.X+delta.X,0,start.Z+delta.Y);var point=_adventure.ScreenPoint(candidate);
                if(!_adventure.Map!.IsWalkable(new(candidate.X,candidate.Z))||point is not{} screen||!GetViewport().GetVisibleRect().Grow(-25).HasPoint(screen)||SourceClickGesture.IsPointerOverGui(GetViewport(),screen)||_adventure.TryStarterNpc(screen,out _)||_adventure.TryStaticTransfer(screen,out _))continue;
                target=screen;break;
            }
            Check(target is not null,label+"_visible_original_ground_target");var before=_adventure.Player!.Position;
            await Click(target!.Value);
            await Until(()=>_adventure.Player!.Position.DistanceTo(before)>.01&&_adventure.Player.CurrentClip=="run",label+"_pointer_moves_native_running_actor");
            await KeyTap(Key.Space);await Idle(label+"_pointer_stop_saved");
            await Until(()=>_adventure.Player!.CurrentClip=="idle",label+"_stop_idle");
            Check(_adventureMovement!.PositionRevision>0,label+"_server_owned_movement");
            var npc=_adventureWorld!.Npcs.Where(n=>n.InteractionImplemented&&!FactionTravelAssets.IsTravelNpc(n.Key)).OrderBy(n=>Vec3.Distance(n.Position,_adventureMovement!.Position)).First();
            Check(npc.InteractionImplemented,label+"_respects_actual_host_npc_capability");
            if(!npc.CanContact){MoveAdventure(npc.Position);await Idle(label+"_back_to_source_npc");}
            await Until(()=>_adventureWorld?.Npcs.Single(n=>n.Key==npc.Key).CanContact==true&&_adventureWorld.Movement is{Saved:true,Moving:false} observed&&_adventureMovement is{Saved:true,Moving:false} current&&observed.Session==current.Session&&observed.PositionRevision==current.PositionRevision&&observed.LastSequence==current.LastSequence&&observed.Position==current.Position&&CurrentPathIdle(),label+"_npc_current_world_and_command_contact");
            await Until(()=>_adventure.Player!.Position.DistanceTo(_adventure.Map!.RenderActorPosition(_adventureMovement!.Position))<.0001f,label+"_npc_camera_settled");await Frame();await Frame();
            await Capture(label+"-npc-before-click");
            var npcPoint=_adventure.ScreenPoint(npc.Position)??throw new InvalidOperationException("npc_pointer_projection");
            Check(_adventure.TryStarterNpc(npcPoint,out string key)&&key==npc.Key&&!SourceClickGesture.IsPointerOverGui(GetViewport(),npcPoint),label+"_source_npc_pointer_target");
            GD.Print("TRAVEL_NPC_POINTER "+JsonSerializer.Serialize(new{label,npc=npc.Key,ready=AdventureGameplayReady,moving=_adventureMovement!.Moving,saved=_adventureMovement.Saved,revision=_adventureMovement.PositionRevision,worldRevision=_adventureWorld!.Movement!.PositionRevision,contact=_adventureWorld.Npcs.Single(n=>n.Key==npc.Key).CanContact,input=_pathClient?.LastInputSequence,authorityInput=_pathClient?.AuthorityInputSequence}));
            await InputMouse(npcPoint,true);Check(_starterPressedNpc==npc.Key,label+"_actual_pointer_press_owned");await InputMouse(npcPoint,false);
            await Until(()=>_starterStoryReply?.Menu?.NpcKey==npc.Key&&_pendingStarterStory is null&&_ui.ModalOpen,label+"_pointer_npc_menu");
            await Capture(label+"-npc-menu");await KeyTap(Key.Escape);await Idle(label+"_npc_close");
        }
        async Task HiddenTravelNavigation(string label,ushort opcode,Key shortcut)
        {
            await Idle(label+"_navigation_ready");
            var keyboardConnection=_connection;long keyboardAuth=_authenticationGeneration,keyboardGeneration=_connectionGeneration;uint keyboardCharacter=_selected;
            bool SameKeyboardOwner()=>ReferenceEquals(keyboardConnection,_connection)&&keyboardAuth==_authenticationGeneration&&keyboardGeneration==_connectionGeneration&&keyboardCharacter==_selected&&_authenticated;
            File.WriteAllText(Path.Combine(output,"arm-travel-reply"),opcode+":"+label);
            OpenFactionTravelNpc(FactionTravelContract.Guide);
            await Until(()=>File.Exists(Path.Combine(output,"paused-"+label)),label+"_actual_reply_held");
            Check(_pendingTravel?.Opcode==opcode&&!_ui.FactionTravelOpen,label+"_hidden_pending_window");
            if(OS.GetEnvironment("FACTION_TRAVEL_CUA_KEYS")=="1")
            {
                File.WriteAllText(Path.Combine(output,"await-key-"+label),shortcut.ToString());
                await Until(()=>File.Exists(Path.Combine(output,"keyboard-done-"+label)),label+"_cloud_keyboard_actions_completed",120);
                await Until(()=>!SameKeyboardOwner()||_pendingTravel is null&&!_ui.ModalOpen&&_starterStoryView==""&&_pendingStarterStory is null,label+"_cloud_keyboard_close_consumed");
                Check(SameKeyboardOwner()&&_pendingTravel is null&&!_ui.ModalOpen&&_starterStoryView==""&&_pendingStarterStory is null,label+"_cloud_keyboard_closed_new_navigation");
                Check(true,label+"_actual_cloud_keyboard_received");
            }
            else {await KeyTap(shortcut);await KeyTap(shortcut);}
            Check(_pendingTravel is null&&_travelNpcIntent==""&&!_travelPreflight,label+"_real_key_chain_retires_hidden_owner");
            File.WriteAllText(Path.Combine(output,"release-"+label),"release_original_bytes");
            var pendingBeforeBarrier=_pending.Keys.ToHashSet();Send(BusinessOp.StateRequest,new EmptyRequest());
            string barrier=_pending.Single(p=>!pendingBeforeBarrier.Contains(p.Key)&&p.Value.Opcode==BusinessOp.StateRequest).Key;
            await Until(()=>!SameKeyboardOwner()||!_pending.ContainsKey(barrier),label+"_same_connection_fifo_barrier");
            Check(SameKeyboardOwner()&&_cachedBusinessState?.RequestId==barrier,label+"_actual_state_reply_consumed_after_retired_travel_reply");
            for(int i=0;i<45;i++)await Frame();
            Check(!_ui.FactionTravelOpen&&_travelState?.Menu is null&&_pendingTravel is null&&_starterStoryView=="",label+"_late_real_reply_cannot_reopen_closed_new_view");
        }
        async Task StaticTransferSelection(string label,int spawn,string sourceKey,string sourceName,Vec3 source)
        {
            Check(_adventure.StaticTransferObjectCount==3,label+"_three_original_static_objects");
            Vec3? destination=null;
            foreach(float radius in new[]{.5f,1f,1.5f,2f,2.5f})
            {
                foreach(var offset in new[]{new Vector2(radius,0),new Vector2(-radius,0),new Vector2(0,radius),new Vector2(0,-radius)})
                {var at=new Vec3(source.X+offset.X,0,source.Z+offset.Y);if(_adventure.Map!.IsWalkable(new(at.X,at.Z))){destination=at;break;}}
                if(destination is not null)break;
            }
            Check(destination is not null,label+"_static_nearby_real_navigation");MoveAdventure(destination!.Value);
            await Until(()=>_adventureMovement is{Moving:false,Saved:true} m&&_pendingAdventureMovement is null&&Vec3.Distance(m.Position,destination.Value)<.05,label+"_walk_to_static_source",120);
            await Idle(label+"_static_ready");
            await Until(()=>_adventure.Player!.Position.DistanceTo(_adventure.Map!.RenderActorPosition(_adventureMovement!.Position))<.0001f,label+"_static_camera_settled");
            var point=_adventure.StaticTransferScreenPoint((uint)spawn)??throw new InvalidOperationException("static_north_projection");
            Check(_adventure.TryStaticTransfer(point,out var key)&&key==sourceKey&&!SourceClickGesture.IsPointerOverGui(GetViewport(),point),label+"_static_source_identity");
            long revision=_adventureMovement!.PositionRevision,sequence=_adventureMovement.LastSequence,input=_pathClient?.LastInputSequence??0;var position=_adventureMovement.Position;
            ushort[] writes=[AdventureMovementOp.Move,AdventureMovementOp.Stop,PathMovementOp.Intent,FactionTravelOp.Commit,StarterStoryOp.Open];var writeCounts=writes.Select(RequestCount).ToArray();
            await Click(point);await Click(point);for(int i=0;i<12;i++)await Frame();
            Check(_ui.AdventureNotice.Contains(sourceName+"：目的地暂未开放",StringComparison.Ordinal),label+"_truthful_unavailable_selection_notice");
            Check(_adventureMovement.Position==position&&_adventureMovement.PositionRevision==revision&&_adventureMovement.LastSequence==sequence&&(_pathClient?.LastInputSequence??0)==input&&_pendingTravel is null&&_travelIntent is null,label+"_static_click_never_moves_or_transfers");
            Check(writes.Select(RequestCount).SequenceEqual(writeCounts),label+"_static_selection_sends_no_wire_mutation");
            await Capture(label+"-static-unavailable");
        }
        Check(DisplayServer.GetName()!="headless","rendered_mode_required");
        string genderFilter=OS.GetEnvironment("FACTION_TRAVEL_GENDER");
        Check(genderFilter is "" or "male" or "female","finite_requested_gender_scope");
        foreach(var appearance in new[]{(Id:1011u,Gender:"male"),(Id:10212u,Gender:"female")}.Where(a=>genderFilter.Length==0||a.Gender==genderFilter))
        {
            string account="travel"+Guid.NewGuid().ToString("N")[..12];
            string password=Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(20));
            Authenticate(account,password,true);
            await Until(()=>_authenticated&&_adventureCatalog is{CanCreate:true},"registered_catalog");
            CreateAdventureCharacter("往返验收"+Guid.NewGuid().ToString("N")[..6],appearance.Id,appearance.Gender);
            await Until(()=>_pendingAdventureCreate is null&&_adventureCreationIntent is null&&_ui.FindChild("EnterSelectedCharacter",true,false)is Button{Disabled:false},"created_character");
            Press("EnterSelectedCharacter");
            await Until(()=>AdventureGameplayReady&&_travelState is{Enabled:true,Phase:"ready"}&&_adventureWorld is not null&&_adventure.Map?.MapId==10025,"initial_map_ready",120);
            Check(_adventure.ReadyFor(_adventureMovement!,_authenticationGeneration,_travelState!.MapEpoch),appearance.Gender+"_initial_ready_bound");
            Check(_cachedBusinessState!.Adventure!.AppearanceId==appearance.Id,appearance.Gender+"_appearance_retained");
            await PointerMovementAndNpc(appearance.Gender,appearance.Gender=="female");
            if(appearance.Gender=="male")await StaticTransferSelection(appearance.Gender+"-281",281,"static:25:1:281:1167","泉州-罗浮山",new Vec3(123.61000061035156f,0,22.51569938659668f));
            await StaticTransferSelection(appearance.Gender+"-282",282,"static:25:1:282:1166","泉州-泉州府北",new Vec3(117.9229965209961f,0,77.54789733886719f));
            if(appearance.Gender=="male")await StaticTransferSelection(appearance.Gender+"-283",283,"static:25:1:283:1165","泉州-泉州府西",new Vec3(30.767099380493164f,0,79.61900329589844f));
            var oldStaticEpoch=_adventure.StaticTransferEpoch;var oldPathSession=_pathClient;string? oldPathEpoch=_pathClient?.Binding?.WorldEpoch;
            var guide=_adventureWorld!.Npcs.Single(n=>n.Key==FactionTravelContract.Guide);
            Check(guide.ModelResource=="npc_10041",appearance.Gender+"_original_guide_identity");
            await Until(()=>!NpcApproachForeignBusy&&_pendingStarterStory is null&&_pendingAdventureMovement is null,"initial_background_sync_idle");
            ApproachStarterNpc(guide.Key);
            await Until(()=>_travelState?.Menu is{NpcKey:FactionTravelContract.Guide}&&_ui.FactionTravelOpen,"walk_and_open_guide",90);
            var origin=_adventureMovement!;var before=_adventureWorld!.Self;var oldConnection=_connection;int? fight=_cachedBusinessState.FightState;
            Check(!origin.Moving&&origin.Saved&&_adventureWorld.Npcs.Single(n=>n.Key==guide.Key).CanContact,appearance.Gender+"_guide_saved_contact");
            if(appearance.Gender=="male")
            {
                CloseFactionTravel();
                await HiddenTravelNavigation("hidden-state-f4",FactionTravelOp.StateRequest,Key.F4);
                await HiddenTravelNavigation("hidden-open-f6",FactionTravelOp.Open,Key.F6);
                OpenFactionTravelNpc(guide.Key);await Until(()=>_travelState?.Menu is{NpcKey:FactionTravelContract.Guide}&&_ui.FactionTravelOpen,"guide_reopened_after_navigation_negatives");
            }
            await Capture(appearance.Gender+"-01-guide");Press("FactionTravelCommit");
            await Until(()=>AdventureGameplayReady&&_travelState is{Phase:"ready",GsMap:204}&&_adventure.Map?.MapId==10007&&_adventureWorld?.GsMap==204&&_travelIntent is null,"shaolin_cold_ready",120);
            Check(!ReferenceEquals(oldConnection,_connection)&&_adventureMovement!.Session!=origin.Session,appearance.Gender+"_fresh_physical_connection_and_session");
            Check(_travelState!.Away&&_adventureMovement!.XQ16==1501*65536L&&_adventureMovement!.YQ16==3328*65536L,appearance.Gender+"_gs_source_arrival_not_camp");
            Check(_adventureWorld!.Npcs.Count==2&&!_adventureWorld.Npcs.Any(n=>n.Key==FactionTravelContract.Guide),appearance.Gender+"_finite_shaolin_world");
            Check(_adventure.StaticTransferObjectCount==0&&!_adventure.SelectStaticTransfer("static:25:1:282:1166",oldStaticEpoch,out _),appearance.Gender+"_source_static_objects_and_old_epoch_retired");
            Check(_adventure.Map!.TrySampleActorGround(_adventureMovement!.Position,out _),appearance.Gender+"_real_arrival_ground");
            PathMovementEnabledForQa=true;ProcessPathMovement();
            Check(_pathClient is null&&!PathOwnsInput,appearance.Gender+"_shaolin_never_negotiates_quanzhou_path");PathMovementEnabledForQa=appearance.Gender=="female";
            var minimap=_ui.FindChild("OriginalQuanzhouMiniMap",true,false) as CanvasItem;
            Check(minimap is not null&&!minimap.IsVisibleInTree(),appearance.Gender+"_quanzhou_minimap_hidden");
            Check(_adventureWorld.Self.Experience==before.Experience&&_adventureWorld.Self.Hp==before.Hp&&_adventureWorld.Self.AppearanceId==before.AppearanceId,appearance.Gender+"_travel_preserves_player_values");
            await Capture(appearance.Gender+"-02-shaolin-arrival");
            var xuanci=_adventureWorld.Npcs.Single(n=>n.Key==FactionTravelContract.XuanCi);MoveAdventure(xuanci.Position);
            await Until(()=>_pendingAdventureMovement is null&&_adventureMovement is{Moving:false,Saved:true} m&&Vec3.Distance(m.Position,xuanci.Position)<.05&&_adventureWorld?.Npcs.Single(n=>n.Key==FactionTravelContract.XuanCi).CanContact==true,"walk_to_xuanci",90);
            Check(!_adventureWorld!.Npcs.Single(n=>n.Key==FactionTravelContract.XuanCi).InteractionImplemented,appearance.Gender+"_quest283_not_opened_by_travel");
            await Capture(appearance.Gender+"-03-xuanci");
            ApproachStarterNpc(FactionTravelContract.JingYuan);
            await Until(()=>_travelState?.Menu is{NpcKey:FactionTravelContract.JingYuan}&&_ui.FactionTravelOpen,"walk_and_open_jingyuan",90);
            Check(_ui.FactionTravelText.Contains("NEW临时规则",StringComparison.Ordinal),appearance.Gender+"_return_rule_explicitly_new");
            await Capture(appearance.Gender+"-04-jingyuan-return");var shaolinConnection=_connection;int commitsBeforeReturn=RequestCount(FactionTravelOp.Commit);
            if(appearance.Gender=="male")File.WriteAllText(Path.Combine(output,"drop-next-commit-ack"),"drop_only_actual_return_commit_reply");
            Press("FactionTravelCommit");string returnOperation=_travelIntent!.OperationId;
            await Until(()=>AdventureGameplayReady&&_travelState is{Phase:"ready",GsMap:100,Away:false}&&_adventure.Map?.MapId==10025&&_adventureWorld?.GsMap==100&&_travelIntent is null,"return_cold_ready",120);
            Check(!ReferenceEquals(shaolinConnection,_connection),appearance.Gender+"_return_new_connection");
            Check(_travelState!.LastOperationId==returnOperation&&RequestCount(FactionTravelOp.Commit)==commitsBeforeReturn+1,appearance.Gender+"_single_return_operation_no_new_id_retry");
            if(appearance.Gender=="male")Check(File.Exists(Path.Combine(output,"dropped-commit-ack")),"actual_lost_commit_ack_recovered_via_cold_receipt_query");
            Check(_adventureMovement!.XQ16==origin.XQ16&&_adventureMovement.YQ16==origin.YQ16&&_cachedBusinessState!.FightState==fight,appearance.Gender+"_exact_q16_and_fight_return");
            Check(_adventureWorld!.Self.Experience==before.Experience&&_adventureWorld.Self.Hp==before.Hp&&_adventureWorld.Self.AppearanceId==before.AppearanceId,appearance.Gender+"_roundtrip_preserves_player_values");
            Check(!_adventureWorld.Npcs.Any(n=>n.Key is FactionTravelContract.JingYuan or FactionTravelContract.XuanCi),appearance.Gender+"_no_shaolin_npcs_leak_back");
            Check(_adventure.StaticTransferObjectCount==3&&_adventure.StaticTransferEpoch!=oldStaticEpoch,appearance.Gender+"_source_static_layer_rebuilt_once");
            if(appearance.Gender=="female")
            {await Until(()=>_pathClient?.Phase==PathClientPhase.Active,"return_new_qa_path_authority");Check(!ReferenceEquals(oldPathSession,_pathClient)&&_pathClient!.Binding!.WorldEpoch!=oldPathEpoch,appearance.Gender+"_return_never_reuses_old_path_epoch");}
            await Capture(appearance.Gender+"-05-returned");
            if(appearance.Gender=="female")
            {
                await Idle("expired_resume_source_idle");uint ownedCharacter=_selected;
                File.WriteAllText(Path.Combine(output,"expire-next-resume"),"expire_only_next_resume_in_isolated_host");
                OpenFactionTravelNpc(guide.Key);await Until(()=>_travelState?.Menu is{NpcKey:FactionTravelContract.Guide}&&_ui.FactionTravelOpen,"expiry_test_real_guide_menu");
                Press("FactionTravelCommit");
                await Until(()=>File.Exists(Path.Combine(output,"resume-ticket-expired"))&&!_authenticated&&!_authPending&&_ui.Page=="login"&&_travelIntent is null,"real_expired_resume_returns_to_login");
                Check(_travelResumeTicket.Length==0&&!_connection.Connected,"expired_resume_never_grants_passwordless_selection");
                Authenticate(account,password,false);await Until(()=>_authenticated&&_ui.Page=="characters","explicit_normal_login_after_expiry");
                OnRequest(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=ownedCharacter});
                await Until(()=>AdventureGameplayReady&&_travelState is{GsMap:204,Phase:"ready",Away:true}&&_adventure.Map?.MapId==10007,"normal_login_cold_loads_actual_committed_shaolin",120);
                Check(_pathClient is null&&!PathOwnsInput,"expired_recovery_shaolin_stays_legacy");
                ApproachStarterNpc(FactionTravelContract.JingYuan);await Until(()=>_travelState?.Menu is{NpcKey:FactionTravelContract.JingYuan}&&_ui.FactionTravelOpen,"expiry_cold_load_jingyuan_new_return");
                Press("FactionTravelCommit");await Until(()=>AdventureGameplayReady&&_travelState is{GsMap:100,Phase:"ready",Away:false}&&_travelIntent is null,"expiry_cold_load_normal_return_ready",120);
                Check(_adventureMovement!.XQ16==origin.XQ16&&_adventureMovement.YQ16==origin.YQ16,"expiry_cold_load_preserves_departure_receipt");
            }
            Logout();password="";
            await Until(()=>!_authenticated&&!_logoutPending&&_ui.Page=="login","explicit_logout");
            Check(_travelResumeTicket.Length==0&&_travelIntent is null,appearance.Gender+"_logout_clears_ephemeral_recovery");
        }
        Report(true);GD.Print($"FACTION_TRAVEL_LIVE_PASS checks={cases.Count}");
    }
}

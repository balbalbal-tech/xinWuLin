using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System.Text.Json;
using System.Security.Cryptography;
namespace Jianxia2.Client.Business;

// Production controller/TCP test. Only normal source UI callbacks and engine
// keyboard/mouse events; never assigns a player state or invokes UI fixtures.
public partial class BusinessMain
{
    internal async Task RunRoleBagPreviewLiveAcceptance()
    {
        string output = OS.GetEnvironment("ROLE_BAG_LIVE_OUTPUT");
        if (output.Length == 0 || DisplayServer.GetName() == "headless") throw new InvalidOperationException("live_display_and_output_required");
        Directory.CreateDirectory(output); List<string> cases = []; List<object> identities = []; List<object> replies = [];
        void Check(bool value, string name) { if (!value) throw new InvalidOperationException(name); cases.Add(name); GD.Print("ROLE_BAG_LIVE_CHECK " + name); }
        async Task Frame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        async Task Frames() { for (int i=0;i<4;i++) await Frame(); }
        async Task Until(Func<bool> predicate,string name,int seconds=90) { var end=DateTime.UtcNow.AddSeconds(seconds); while(!predicate()) { if(DateTime.UtcNow>end) throw new TimeoutException(name); await Frame(); } }
        IEnumerable<Node> Walk(Node n) { if(n.IsQueuedForDeletion())yield break; yield return n; foreach(var c in n.GetChildren())foreach(var d in Walk(c))yield return d; }
        T Node<T>(string name)where T:Godot.Node => Walk(_ui).OfType<T>().Single(n=>n.Name==name);
        void Press(string name) {var button=Node<Button>(name);Check(button.IsVisibleInTree()&&!button.Disabled,"source_callback_available_"+name);button.EmitSignal(BaseButton.SignalName.Pressed);}
        void KeyPress(Key key) {GetViewport().GuiReleaseFocus();Input.ParseInputEvent(new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=true});Input.ParseInputEvent(new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=false});}
        async Task Pointer(string name)
        {
            var button=Node<Button>(name);var point=button.GetGlobalTransformWithCanvas()*(button.Size/2);Check(button.IsVisibleInTree()&&!button.Disabled&&GetViewport().GetVisibleRect().HasPoint(point),"actual_pointer_target_"+name);
            GetViewport().GuiReleaseFocus();GetViewport().PushInput(new InputEventMouseMotion{Position=point,GlobalPosition=point},true);
            GetViewport().PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true},true);await Frames();
            GetViewport().PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();
        }
        async Task Capture(string name) {await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);using var pixels=GetViewport().GetTexture().GetImage();Check(pixels.SavePng(Path.Combine(output,name+".png"))==Error.Ok,"live_capture_"+name);}
        SourceRolePreview Preview()=>Walk(_ui).OfType<SourceRolePreview>().Single();
        StarterStoryObservedForQa=reply=>replies.Add(new{reply.RequestOpcode,reply.Accepted,reply.Code,characterId=reply.State?.CharacterId,revision=reply.State?.Revision,hasInventoryContext=reply.InventoryContext is not null});
        try
        {
            foreach(var female in new[]{false,true})
            {
                string gender=female?"female":"male";uint appearance=female?10212u:1011u;
                string account="preview"+Guid.NewGuid().ToString("N")[..12];string password=Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(20));
                Press("RegisterButton");Node<LineEdit>("RegistrationUsername").Text=account;Node<LineEdit>("RegistrationPassword").Text=password;Press("RegisterConfirmButton");
                await Until(()=>_authenticated&&_adventureCatalog is {CanCreate:true}&&_ui.FindChild("CreateCharacterButton",true,false)is Button,"fresh_creator");
                Check(_selected==0&&_adventureCatalog!.OwnedCharacters==0,gender+"_normal_fresh_account_no_seed");
                if(female)await Pointer("CharacterBody_10212");
                Node<LineEdit>("CharacterName").Text=(female?"预览女侠":"预览男侠")+Guid.NewGuid().ToString("N")[..6];Press("CreateCharacterButton");
                await Until(()=>_pendingAdventureCreate is null&&_ui.FindChild("EnterSelectedCharacter",true,false)is Button{Disabled:false},"creation_saved");
                Press("EnterSelectedCharacter");
                await Until(()=>_inAdventure&&_adventure.IsReady&&_adventureWorld is not null&&_adventureMovement is {Moving:false,Saved:true},"world_loaded");
                uint characterId=_selected;string firstSession=_adventureMovement!.Session;
                Check(_cachedBusinessState?.Adventure is {} saved&&saved.CharacterId==characterId&&saved.AppearanceId==appearance&&saved.Gender==gender,gender+"_authenticated_wire_identity");
                Check(_adventure.Player?.ModelPath==AdventureAvatarAssets.Model(appearance,gender),gender+"_real_world_model_matches_wire");
                Check(SourceRolePreview.LivePreviews==0,gender+"_creator_selector_preview_released_in_world");
                async Task OpenBag(string phase)
                {
                    await Until(()=>CanSendStarterStory(StarterStoryOp.StateRequest),"bag_request_ready");KeyPress(Key.I);
                    await Until(()=>_starterStoryView=="inventory"&&_pendingStarterStory is null&&_starterStoryReply?.InventoryContext is not null&&_ui.ModalOpen,"real_inventory_reply");await Frames();
                    Check(_authenticated&&_connection.Connected&&_selected==characterId,phase+"_real_authenticated_tcp_session");
                    Check(_starterStoryReply!.State?.CharacterId==characterId&&_starterStoryReply.Menu is null,phase+"_server_inventory_context_owned");
                    var preview=Preview();Check(preview.Name=="RoleBagSelectedCharacterPreview"&&preview.GetMeta("appearance_id").AsUInt32()==appearance&&preview.GetMeta("gender").AsString()==gender,phase+"_panel_bound_to_actual_selected_identity");
                    AdventureAvatarAssets.VerifyLoaded(preview,appearance,gender);Check(SourceRolePreview.LivePreviews==1&&SourceRolePreview.LiveCachedModels==1,phase+"_one_original_preview_cache");
                    Check(Walk(preview).OfType<ActorView>().Single().ModelPath==_adventure.Player!.ModelPath,phase+"_bag_and_world_exact_same_original_appearance");
                    await Capture(phase);
                }
                async Task CloseBag() {KeyPress(Key.Escape);await Until(()=>!_ui.ModalOpen&&_starterStoryView==""&&_pendingStarterStory is null,"bag_closed");Check(SourceRolePreview.LivePreviews==0&&SourceRolePreview.LiveCachedModels==0,gender+"_actual_close_releases_preview");}
                async Task<Action> JournalOwnershipChecks()
                {
                    var before = WireJson.Encode(_cachedBusinessState!);
                    var storyBefore = WireJson.Encode(_starterStoryReply!.State!);
                    var worldNode = _adventure.Player!.GetInstanceId();
                    // Actual StateRequest is sent, then presentation is cancelled
                    // immediately before the receive loop can publish its reply.
                    Press("StarterOpenJournal");
                    Check(_starterStoryView == "journal" && _pendingStarterStory is not null, gender+"_journal_actual_pending_state_request");
                    KeyPress(Key.Escape); await Frames();
                    Check(_starterStoryView == "" && _pendingStarterStory is null && !_ui.ModalOpen, gender+"_journal_cancelled_reply_cannot_reopen");
                    Check(SourceRolePreview.LivePreviews == 0, gender+"_journal_cancel_does_not_spawn_bag_preview");
                    Press("StarterOpenJournal");
                    await Until(()=>_starterStoryView=="journal" && _pendingStarterStory is null && _starterStoryReply?.State is not null && _ui.ModalOpen,"journal_actual_state_reply");
                    await Frames();
                    Check(_starterStoryReply!.State!.CharacterId==characterId && _ui.TaskJournalRowCount==_starterStoryReply.State.Tasks.Count,gender+"_journal_owned_authoritative_rows");
                    Check(storyBefore.SequenceEqual(WireJson.Encode(_starterStoryReply.State)) && before.SequenceEqual(WireJson.Encode(_cachedBusinessState!)),gender+"_journal_read_only_preserves_all_authoritative_state");
                    Check(_adventure.Player!.GetInstanceId()==worldNode && SourceRolePreview.LivePreviews==0,gender+"_journal_preserves_world_and_preview_ownership");
                    var callbacks=Node<Button>("TaskJournalNavigate").GetSignalConnectionList(BaseButton.SignalName.Pressed).Select(c=>c["callable"].AsCallable()).ToArray();
                    Check(callbacks.Length>0,gender+"_journal_original_status_has_real_callback");
                    await Capture(gender+"-integrated-journal");
                    KeyPress(Key.Escape); await Frames();
                    Check(_starterStoryView==""&&!_ui.ModalOpen,gender+"_journal_actual_close_retires_ownership");
                    return ()=> { foreach(var callback in callbacks)callback.Call(); };
                }
                await Frames();var originalWorldOffsets=Walk(_adventure).OfType<MeshInstance3D>().ToDictionary(m=>m,m=>m.SortingOffset);
                void CheckWorldOffsets(string phase) => Check(originalWorldOffsets.All(pair=>GodotObject.IsInstanceValid(pair.Key)&&pair.Key.SortingOffset==pair.Value),gender+"_world_sorting_offsets_unchanged_"+phase);
                await OpenBag(gender+"-fresh-world-bag");CheckWorldOffsets("open");await CloseBag();await Frames();CheckWorldOffsets("close");var staleJournalCallbacks=await JournalOwnershipChecks();await OpenBag(gender+"-reopened-bag");staleJournalCallbacks();await Frames();Check(_starterStoryView=="inventory"&&_pendingAdventureMovement is null&&_adventureMovement is {Moving:false},gender+"_retired_journal_callback_cannot_replace_bag_or_navigate");CheckWorldOffsets("reopen");
                var worldActor=_adventure.Player!;var worldId=worldActor.GetInstanceId();var worldTransform=worldActor.Transform;
                var worldFacing=worldActor.FindChild("Facing",true,false) as Node3D??throw new InvalidOperationException("world_facing_missing");
                var facingTransform=worldFacing.Transform;var actorState=WireJson.Encode(_cachedBusinessState!);
                var previewActor=Walk(Preview()).OfType<ActorView>().Single();
                var worldNodeIds=Walk(worldActor).Select(n=>n.GetInstanceId()).ToHashSet();
                Check(!ReferenceEquals(worldActor,previewActor)&&!Walk(previewActor).Any(n=>worldNodeIds.Contains(n.GetInstanceId())),gender+"_preview_owns_disjoint_actor_and_animation_nodes");
                var worldAnimations=Walk(worldActor).OfType<AnimationPlayer>().Select(n=>n.GetInstanceId()).ToHashSet();
                Check(Walk(previewActor).OfType<AnimationPlayer>().Any()&&!Walk(previewActor).OfType<AnimationPlayer>().Any(n=>worldAnimations.Contains(n.GetInstanceId())),gender+"_preview_animation_instance_independent");
                var ordering=(System.Collections.IDictionary)typeof(SourceRenderOrder).GetField("Entries",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic)!.GetValue(null)!;
                var worldMeshIds=Walk(worldActor).OfType<MeshInstance3D>().Select(n=>n.GetInstanceId()).Where(id=>ordering.Contains(id)).ToArray();
                var previewMeshIds=Walk(previewActor).OfType<MeshInstance3D>().Select(n=>n.GetInstanceId()).ToArray();
                Check(worldMeshIds.Length>0&&previewMeshIds.Length>0,gender+"_world_and_preview_have_distinct_tracked_meshes");
                float heading=Preview().Heading;await Pointer("RoleBagRotateCharacter");Check(Preview().Heading==Mathf.PosMod(heading+30,360),gender+"_actual_bag_mouse_rotation");CheckWorldOffsets("rotate");
                Check(_adventure.Player!.GetInstanceId()==worldId&&worldActor.Transform.IsEqualApprox(worldTransform)&&worldFacing.Transform.IsEqualApprox(facingTransform)&&WireJson.Encode(_cachedBusinessState!).SequenceEqual(actorState),gender+"_rotate_does_not_change_world_actor_facing_or_authority");
                await CloseBag();
                Check(_adventure.Player!.GetInstanceId()==worldId&&worldActor.Transform.IsEqualApprox(worldTransform)&&worldFacing.Transform.IsEqualApprox(facingTransform)&&WireJson.Encode(_cachedBusinessState!).SequenceEqual(actorState),gender+"_close_does_not_change_world_actor_facing_or_authority");
                Check(worldMeshIds.All(id=>ordering.Contains(id))&&previewMeshIds.All(id=>!ordering.Contains(id)),gender+"_close_unregisters_only_preview_render_entries");
                await CloseBag();KeyPress(Key.Escape);await Until(()=>_selected==0&&_ui.Page=="characters"&&!_leaving,"source_escape_reselect_page");
                Check(SourceRolePreview.LivePreviews==1,gender+"_leave_only_selector_preview");Press("CharacterLogoutButton");await Until(()=>_ui.Page=="login"&&!_logoutPending&&!_authenticated,"real_logout");
                Check(SourceRolePreview.LivePreviews==0&&SourceRolePreview.LiveCachedModels==0,gender+"_real_logout_zero_preview");
                Node<LineEdit>("Username").Text=account;Node<LineEdit>("Password").Text=password;Press("LoginButton");
                await Until(()=>_authenticated&&_ui.Page=="characters"&&_adventureCatalog is not null,"real_relogin");Press("EnterSelectedCharacter");
                await Until(()=>_inAdventure&&_adventure.IsReady&&_adventureWorld is not null&&_adventureMovement is {Moving:false,Saved:true},"relogin_world");
                Check(_selected==characterId&&_adventureMovement!.Session!=firstSession,gender+"_relogin_same_saved_character_new_session");staleJournalCallbacks();await Frames();Check(_starterStoryView==""&&_pendingAdventureMovement is null&&_adventureMovement is {Moving:false},gender+"_old_journal_callback_cannot_cross_relogin_owner");await OpenBag(gender+"-relogin-bag");
                identities.Add(new{gender,appearance,characterId,authenticated=true,reselectedAfterLogout=true});await CloseBag();KeyPress(Key.Escape);await Until(()=>_ui.Page=="characters"&&!_leaving,"final_leave");Press("CharacterLogoutButton");await Until(()=>_ui.Page=="login"&&!_logoutPending&&!_authenticated,"final_logout");
            }
            Check(SourceRolePreview.LivePreviews==0&&SourceRolePreview.LiveCachedModels==0,"all_live_preview_resources_released");
            File.WriteAllText(Path.Combine(output,"live-report.json"),JsonSerializer.Serialize(new{success=true,scope="Production BusinessHost TCP; fresh ordinary male/female registration and creation; no seeds, imports, synthetic responses or story progression",input="Retained source callbacks, engine I/Esc keyboard and actual preview mouse press/release; not human mouse evidence",cases,identities,replies,display=DisplayServer.GetName()},new JsonSerializerOptions{WriteIndented=true}));
            GD.Print("ROLE_BAG_LIVE_PASS checks="+cases.Count);
        }
        catch(Exception error) {File.WriteAllText(Path.Combine(output,"live-report.json"),JsonSerializer.Serialize(new{success=false,error=error.Message,cases,identities,replies},new JsonSerializerOptions{WriteIndented=true}));throw;}
        finally {StarterStoryObservedForQa=null;}
    }
}

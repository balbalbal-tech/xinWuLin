using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System.Security.Cryptography;
using System.Text.Json;
using NavigationMesh = Jianxia2.Shared.NavigationMesh;
using RandomNumberGenerator = System.Security.Cryptography.RandomNumberGenerator;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private Action<Exception>? _cityTourLiveFailureWriter;
    internal void WriteCityTourLiveFailure(Exception error) => _cityTourLiveFailureWriter?.Invoke(error);

    internal async Task RunCityTourLiveAcceptance(bool female = false, bool training = false)
    {
        int clothingTask = female ? 265 : 264, accessoryTask = female ? 267 : 266;
        string clothingKey = female ? "womens-clothing" : "mens-clothing";
        string sourceCatalog = female ? StarterStoryEnvelope.FemaleCityCatalog : StarterStoryEnvelope.CityCatalog;
        string output = OS.GetEnvironment("CITY_TOUR_LIVE_QA_OUTPUT");
        if (output.Length == 0) throw new InvalidOperationException("explicit_story_output_required");
        Directory.CreateDirectory(output);
        var cases = new List<string>(); var captures = new List<object>(); var events = new List<object>();
        var replies = new List<StarterStoryReply>();
        var options = new JsonSerializerOptions { WriteIndented = true };
        int movementRequests = 0, movementTicks = 0;
        AdventureMoveRequest? lastMove = null;
        string stage = "startup";
        void Check(bool value, string name)
        {
            if (!value) throw new InvalidOperationException(name);
            cases.Add(name); GD.Print("PASS CITY_TOUR_LIVE " + name);
        }
        object? Movement() => _adventureMovement is not { } s ? null : new
        { s.Position, s.Destination, s.PositionRevision, s.LastSequence, s.Moving, s.Saved, s.Code };
        void Trace(string name, object? detail = null)
        {
            stage = name; events.Add(new { stage, detail, movement = Movement(), frame = Engine.GetProcessFrames() });
            File.WriteAllText(Path.Combine(output, "city-events.json"), JsonSerializer.Serialize(events, options));
        }
        void Report(bool success, Exception? error = null)
        {
            File.WriteAllText(Path.Combine(output, "city-tour-live-report.json"), JsonSerializer.Serialize(new
            {
                success, stage, errorType = error?.GetType().Name, failedCheck = error?.Message,
                engine = Engine.GetVersionInfo()["string"].AsString(), display = DisplayServer.GetName(),
                cases, captures, movementRequests, movementTicks,
                acceptedMutations = replies.Count(r => r.Accepted && !r.WasReplay && r.RequestOpcode is StarterStoryOp.Accept or StarterStoryOp.Finish or StarterStoryOp.Equip or StarterStoryOp.Unequip),
                sourceCatalogSha256 = sourceCatalog, firstCatalogSha256 = StarterStoryEnvelope.Catalog,
                authority = "Fresh normal registration and creation; production TCP, scheduler movement, source-backed task state, owned inventory and persistence. No actor import, teleport, synthetic reply or direct reward mutation.",
                input = "Engine-injected mouse press/release for ground travel, NPC selection and retained bag/item actions; retained original UI button callbacks for onboarding and dialogue; real E/I/F3/F4/Esc shortcuts.",
                limits = (training?"Includes source273 through NEW owned HP30 / hit10 / cooldown700ms adapter. Original monster10013 visual and original act_j1_m1/w1 clips, NEW selection and fallen pose. ":"")+"Finite source-pinned 261-263 plus " + (female ? "female265/267" : "male264/266") + "/268-272 under explicit NEW enable policy. Guard uses converted idle stand_133; Unity export default walk_21 equivalence is unproved. No use/Body/growth/274. Scripted rendered acceptance, not a human mouse pass or full original GS parity. Original GS is never executed."
            }, options) + "\n");
        }
        _cityTourLiveFailureWriter = error => { Trace("failure", new { previousStage = stage, error.Message }); Report(false, error); };
        StarterStoryObservedForQa = reply =>
        {
            replies.Add(reply);
            Trace("production_story_reply", new { reply.RequestOpcode, reply.Accepted, reply.Saved, reply.WasReplay, reply.Code,
                revision = reply.State?.Revision, experience = reply.State?.Experience, cash = reply.State?.Cash,
                npc = reply.Menu?.NpcKey, effects = reply.Effects });
        };
        AdventureMoveRequestedForQa = request => { movementRequests++; lastMove = request; };
        async Task Frame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        async Task Frames(int count = 3) { for (int i = 0; i < count; i++) await Frame(); }
        async Task Until(Func<bool> predicate, string name, double seconds = 30)
        {
            var deadline = DateTime.UtcNow.AddSeconds(seconds);
            while (!predicate()) { if (DateTime.UtcNow >= deadline) throw new TimeoutException(name); await Frame(); }
        }
        IEnumerable<Node> CurrentTree(Node node)
        {
            if (node.IsQueuedForDeletion()) yield break;
            yield return node;
            foreach (var child in node.GetChildren()) foreach (var current in CurrentTree(child)) yield return current;
        }
        T UiNode<T>(string name) where T : Node => CurrentTree(_ui).OfType<T>().SingleOrDefault(n => n.Name == name) ?? throw new InvalidOperationException("missing_story_ui_" + name);
        Button Press(string name)
        {
            var button = UiNode<Button>(name);
            if (!button.IsVisibleInTree() || button.Disabled) throw new InvalidOperationException("unavailable_story_ui_" + name);
            button.EmitSignal(Button.SignalName.Pressed); return button;
        }
        async Task<Button> PointerPress(string name)
        {
            var button = UiNode<Button>(name);
            Vector2 point = button.GetGlobalTransformWithCanvas() * (button.Size / 2);
            Check(button.IsVisibleInTree() && !button.Disabled && GetViewport().GetVisibleRect().HasPoint(point), name + "_real_pointer_target_visible");
            GetViewport().GuiReleaseFocus();
            GetViewport().PushInput(new InputEventMouseMotion { Position = point, GlobalPosition = point }, true);
            GetViewport().PushInput(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, ButtonMask = MouseButtonMask.Left, Pressed = true }, true);
            await Frames(2);
            GetViewport().PushInput(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = false }, true);
            return button;
        }
        void ReadableOwnedItem(string name)
        {
            var button = UiNode<Button>(name);
            var label = button.GetNode<Label>("StarterOwnedItemName");
            Check(label.IsVisibleInTree() && label.GetThemeFontSize("font_size") * Math.Abs(label.GetGlobalTransformWithCanvas().Scale.Y) >= 14,
                name + "_owned_name_at_least14_rendered_pixels");
            if (name.StartsWith("StarterEquippedItem_", StringComparison.Ordinal))
                Check(CurrentTree(button.GetParent()).OfType<Control>().Where(c => c.HasMeta("unity_name") && c.GetMeta("unity_name").AsString() is "$bgCover" or "$icon").All(c => !c.IsVisibleInTree()) &&
                    CurrentTree(button.GetParent()).OfType<Jianxia2.Client.UI.SourcePrefabImage>().Where(i => i.IsVisibleInTree()).All(i => label.ZIndex > i.ZIndex),
                    "equipped_unproven_icon_and_inactive_source_cover_remain_hidden");
        }
        void KeyPress(Key key)
        {
            GetViewport().GuiReleaseFocus();
            Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = true });
            Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = false });
        }
        async Task MouseClick(Vector2 screen)
        {
            GetViewport().GuiReleaseFocus();
            Check(GetViewport().GetVisibleRect().HasPoint(screen), "mouse_target_inside_viewport");
            Check(!SourceClickGesture.IsPointerOverGui(GetViewport(), screen), "mouse_target_outside_retained_gui");
            // ParseInputEvent takes containing-window coordinates. The inverse
            // embedder transform is applied by Godot before controller input.
            Vector2 window = GetViewport().GetFinalTransform() * screen;
            Input.ParseInputEvent(new InputEventMouseButton { Position = window, GlobalPosition = window, ButtonIndex = MouseButton.Left, Pressed = true });
            await Frame();
            Input.ParseInputEvent(new InputEventMouseButton { Position = window, GlobalPosition = window, ButtonIndex = MouseButton.Left, Pressed = false });
        }
        async Task Capture(string name)
        {
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var pixels = GetViewport().GetTexture().GetImage();
            var colors = new HashSet<uint>();
            for (int y = 0; y < pixels.GetHeight(); y += 6) for (int x = 0; x < pixels.GetWidth(); x += 6) colors.Add(pixels.GetPixel(x, y).ToRgba32());
            Check(colors.Count > 64, name + "_rendered_pixels");
            Check(pixels.SavePng(Path.Combine(output, name + ".png")) == Error.Ok, name + "_capture_saved");
            captures.Add(new { name, colors = colors.Count, pixelSha256 = Convert.ToHexString(SHA256.HashData(pixels.GetData())).ToLowerInvariant() });
        }
        StarterStoryState State() => _starterStoryReply?.State ?? throw new InvalidOperationException("story_state_required");
        StarterStoryTaskState TaskState(int id) => State().Tasks.Single(t => t.TaskId == id);
        async Task Close()
        {
            if (_starterStoryView != "" || _ui.ModalOpen) KeyPress(Key.Escape);
            await Until(() => _starterStoryView == "" && !_ui.ModalOpen && _pendingStarterStory is null, "story_modal_closed");
            await Frames();
        }
        async Task Inventory(Key key = Key.I)
        {
            await Close(); await Until(()=>CanSendStarterStory(StarterStoryOp.StateRequest),"inventory_context_request_ready"); KeyPress(key);
            await Until(() => _starterStoryView == "inventory" && _pendingStarterStory is null && _starterStoryReply?.InventoryContext is not null && _ui.ModalOpen, "inventory_server_context");
            Check(_starterStoryReply!.Menu is null, "inventory_does_not_require_or_open_npc_menu");
        }
        using var navDocument = JsonDocument.Parse(NavigationMesh.DecodePayload(Godot.FileAccess.GetFileAsBytes("res://assets/maps/10025_quanzhou/navigation.json.gz"), true));
        var navigation = NavigationMesh.FromJson(navDocument.RootElement.GetProperty("navigation"));
        async Task WalkToNpc(string key)
        {
            await Close();
            var deadline = DateTime.UtcNow.AddSeconds(150);
            int clicks = 0;
            while (_adventureWorld?.Npcs.Single(n => n.Key == key).CanContact != true)
            {
                if (DateTime.UtcNow >= deadline || ++clicks > 100) throw new TimeoutException("click_route_to_" + key);
                await Until(() => CanSendAdventureMovement(AdventureMovementOp.Move) && _adventureMovement is { Moving: false, Saved: true } && _pendingAdventureMovement is null, "route_ready");
                // A saved server arrival precedes the render actor's smooth
                // convergence. Plan the next fixed-screen click only once the
                // following camera is stable; keep the original .01 tolerance.
                await Until(() => _adventure.Player is { } player && _adventure.Map is { } map &&
                    player.Position.DistanceTo(map.RenderActorPosition(_adventureMovement!.Position)) < .0001f, "rendered_actor_settled_before_click");
                await Frames(2);
                if (_adventureWorld?.Npcs.Single(n => n.Key == key).CanContact == true) break;
                Vec3 start = _adventureMovement!.Position;
                Vec3 target = _adventureWorld!.Npcs.Single(n => n.Key == key).Position;
                var route = navigation.FindPath(start, target) ?? throw new InvalidOperationException("source_route_missing_" + key);
                Vec3 waypoint = route.First(p => Vec3.Distance(start, p) > .01f);
                Vector2? screen = null; Vec3 destination = default;
                // Keep each destination visible and clear of the retained HUD
                // and NPC hitboxes. Authority remains the server path planner.
                foreach (float distance in new[] { 2.2f, 1.8f, 1.3f, .8f, .4f })
                {
                    float fraction = Math.Min(1, distance / Vec3.Distance(start, waypoint));
                    var candidate = new Vec3(start.X + (waypoint.X - start.X) * fraction, 0, start.Z + (waypoint.Z - start.Z) * fraction);
                    var projected = _adventure.ScreenPoint(candidate);
                    if (projected is not { } point || !GetViewport().GetVisibleRect().Grow(-20).HasPoint(point) ||
                        SourceClickGesture.IsPointerOverGui(GetViewport(), point) || _adventure.TryStarterNpc(point, out _)) continue;
                    screen = point; destination = candidate; break;
                }
                if (screen is not { } click) throw new InvalidOperationException("no_visible_source_route_click_" + key);
                Check(_adventure.TryDestination(click, out var picked) && Vec3.Distance(picked, destination) < .01f, "route_projection_round_trip");
                int before = movementRequests; long revision = _adventureMovement.PositionRevision; lastMove = null;
                Trace("ground_click_planned", new { npc = key, clicks, start, destination, screen = new { x = click.X, y = click.Y } });
                await MouseClick(click);
                await Until(() => movementRequests == before + 1 && _adventureMovement is { Moving: true }, "ground_click_started_real_server_route");
                Trace("ground_click_request", new { lastMove!.TargetX, lastMove.TargetZ, expected = destination });
                Check(lastMove is not null && Vec3.Distance(new((float)lastMove.TargetX, 0, (float)lastMove.TargetZ), destination) < .01f, "ground_click_actual_request_matches_target");
                Check(Vec3.Distance(start, _adventureMovement!.Position) < Vec3.Distance(start, destination), "ground_route_starts_before_arrival_without_teleport");
                var previous = _adventureMovement;
                var moveDeadline = DateTime.UtcNow.AddSeconds(10);
                while (_adventureMovement!.Moving || _pendingAdventureMovement is not null)
                {
                    if (DateTime.UtcNow >= moveDeadline) throw new TimeoutException("bounded_ground_click_arrival");
                    await Frame();
                    if (_adventureMovement.PositionRevision != previous.PositionRevision)
                    {
                        Check(_adventureMovement.PositionRevision > previous.PositionRevision && _adventureMovement.Saved, "route_revision_saved_and_monotonic");
                        movementTicks++; previous = _adventureMovement;
                    }
                }
                Check(_adventureMovement.PositionRevision > revision && Vec3.Distance(_adventureMovement.Position, destination) < .01f, "ground_click_arrival_matches_target_without_teleport");
                Check(_starterStoryView == "" && !_ui.ModalOpen, "walking_keeps_story_ownership_closed");
                Trace("ground_click_arrived", new { npc = key, clicks, destination });
            }
            Check(_adventureWorld!.Npcs.Single(n => n.Key == key).InteractionImplemented, key + "_production_contact_implemented");
        }
        async Task Talk(string key, bool mouse = true)
        {
            await Close();
            await Until(()=>CanSendStarterStory(StarterStoryOp.StateRequest),"npc_context_request_ready");
            if (mouse)
            {
                var npc = _adventureWorld!.Npcs.Single(n => n.Key == key);
                Vector2 screen = _adventure.ScreenPoint(npc.Position) ?? throw new InvalidOperationException("source_npc_projection");
                Check(_adventure.TryStarterNpc(screen, out string picked) && picked == key, "source_npc_hitbox_identity");
                int before = movementRequests; await MouseClick(screen);
                Check(movementRequests == before, "npc_click_does_not_submit_ground_movement");
            }
            else KeyPress(Key.E);
            await Until(() => _pendingStarterStory is null && _starterStoryReply?.Menu?.NpcKey == key && _ui.ModalOpen, "source_menu_" + key);
            Check(_starterStoryReply!.Accepted && _starterStoryReply.Saved && _starterStoryReply.Enabled, "source_menu_saved_under_explicit_new_switch");
        }
        async Task NpcGestureBoundaries(string key)
        {
            await Close();
            Vector2 NpcPoint() => _adventure.ScreenPoint(_adventureWorld!.Npcs.Single(n => n.Key == key).Position) ?? throw new InvalidOperationException("npc_gesture_projection");
            void Mouse(Vector2 point, bool pressed)
            {
                Vector2 window = GetViewport().GetFinalTransform() * point;
                Input.ParseInputEvent(new InputEventMouseButton { Position = window, GlobalPosition = window, ButtonIndex = MouseButton.Left, Pressed = pressed });
            }
            Vector2 point = NpcPoint();
            Check(_adventure.TryStarterNpc(point, out var picked) && picked == key && !SourceClickGesture.IsPointerOverGui(GetViewport(), point), "npc_negative_input_gates_open");
            int requests = movementRequests, observed = replies.Count;
            Mouse(point, true); await Frame();
            Check(_starterPressedNpc == key, "npc_press_captures_source_identity");
            Vector2 excursion = GetViewport().GetFinalTransform() * (point + new Vector2(80, 0));
            Input.ParseInputEvent(new InputEventMouseMotion { Position = excursion, GlobalPosition = excursion, ButtonMask = MouseButtonMask.Left });
            await Frame();
            // Returning to the original point does not undo the held drag.
            Vector2 origin = GetViewport().GetFinalTransform() * point;
            Input.ParseInputEvent(new InputEventMouseMotion { Position = origin, GlobalPosition = origin, ButtonMask = MouseButtonMask.Left });
            Mouse(point, false); await Frames();
            Check(_pendingStarterStory is null && _starterStoryView == "" && replies.Count == observed && movementRequests == requests, "npc_drag_return_release_opens_no_dialogue_or_ground_route");
            Mouse(point, true); await Frame();
            Check(_starterPressedNpc == key, "second_npc_press_captures_identity");
            KeyPress(Key.Escape);
            await Until(() => _selected == 0 && _ui.Page == "characters" && !_leaving, "leave_during_held_npc_press");
            Check(_starterPressedNpc == "" && _pendingStarterStory is null, "scene_leave_retires_held_npc_identity");
            Mouse(point, false); await Frames();
            Press("EnterSelectedCharacter");
            await Until(() => _inAdventure && _adventure.IsReady && _adventureWorld is not null && _adventureMovement is { Moving: false, Saved: true }, "reenter_after_held_npc_press", 90);
            Mouse(NpcPoint(), false); await Frames();
            Check(_starterPressedNpc == "" && _pendingStarterStory is null && _starterStoryView == "" && !_ui.ModalOpen && movementRequests == requests,
                "old_npc_release_cannot_open_new_scene_dialogue");
        }
        async Task CommitTask(int id, bool finish)
        {
            var offered = _starterStoryReply!.Menu!.Tasks.Single(t => t.TaskId == id);
            var pages = finish ? offered.FinishDialogue : offered.AcceptDialogue;
            long revision = State().Revision; int responses = replies.Count;
            Press("StarterTask_" + id);
            for (int i = 0; i < pages.Count; i++)
            {
                Check(_ui.StarterStoryTaskId == id && _ui.StarterStoryDialoguePage == i && _ui.StarterStoryText == pages[i], "task" + id + "_" + (finish ? "finish" : "accept") + "_source_page_" + i);
                Check(State().Revision == revision && _pendingStarterStory is null, "reading_source_page_is_read_only");
                if (i == 0) await Capture("task" + id + (finish ? "-finish" : "-accept"));
                var continueButton = Press("StarterDialogueContinue");
                if (i == pages.Count - 1)
                {
                    string? pendingId = _pendingStarterStory?.Id;
                    Check(pendingId is not null && continueButton.Disabled, "final_source_page_blocks_repeated_submission");
                    continueButton.EmitSignal(Button.SignalName.Pressed);
                    Check(_pendingStarterStory?.Id == pendingId, "repeated_source_callback_keeps_single_pending_command");
                }
            }
            await Until(() => _pendingStarterStory is null && State().Revision > revision && (finish ? TaskState(id).Completed : TaskState(id).Accepted), "saved_task" + id + (finish ? "_finish" : "_accept"));
            ushort opcode = finish ? StarterStoryOp.Finish : StarterStoryOp.Accept;
            Check(replies.Skip(responses).Count(r => r.RequestOpcode == opcode && r.Accepted && !r.WasReplay) == 1, "one_actual_accepted_task_command_" + id + "_" + opcode);
            Check(_starterStoryReply!.Saved && State().Level == 1, "task_commit_saved_without_invented_level_up");
            await Frames();
        }

        Check(DisplayServer.GetName() != "headless", "actual_rendering_required");
        string account = "city" + Guid.NewGuid().ToString("N")[..12];
        string password = Convert.ToHexString(RandomNumberGenerator.GetBytes(20));
        string character = "城中问路" + Guid.NewGuid().ToString("N")[..8];
        Press("RegisterButton");
        UiNode<LineEdit>("RegistrationUsername").Text = account;
        UiNode<LineEdit>("RegistrationPassword").Text = password; Press("RegisterConfirmButton");
        await Until(() => _authenticated && _adventureCatalog is { CanCreate: true } && _ui.FindChild("CreateCharacterButton", true, false) is Button, "fresh_account_original_creator");
        Check(_selected == 0 && _adventureCatalog!.OwnedCharacters == 0, "normal_registration_has_no_imported_character");
        if (female)
        {
            await PointerPress("CharacterBody_10212"); await Frames();
            Check(CurrentTree(_ui).OfType<ActorView>().Any(a => a.ModelPath == AdventureAvatarAssets.FemaleModel), "ordinary_female_original_preview");
            await Capture("00-female-original-creator");
        }
        UiNode<LineEdit>("CharacterName").Text = character; Press("CreateCharacterButton");
        await Until(() => _pendingAdventureCreate is null && _ui.FindChild("EnterSelectedCharacter", true, false) is Button { Disabled: false }, "normal_character_creation_saved");
        Press("EnterSelectedCharacter");
        await Until(() => _inAdventure && _adventure.IsReady && _adventureWorld is not null && _adventureMovement is { Moving: false, Saved: true }, "normal_quanzhou_loaded", 90);
        if (female)
        {
            Check(_cachedBusinessState?.Adventure is {AppearanceId:10212,Gender:"female",Sect:0,Route:0}, "ordinary_female_saved_cosmetic_without_school");
            Check(_adventure.Player?.ModelPath == AdventureAvatarAssets.FemaleModel, "actual_world_loads_original_female");
            Check(_adventureWorld!.Npcs.Any(n => n.Key == "womens-clothing") && _adventureWorld.Npcs.All(n => n.Key != "mens-clothing"), "female_world_uses_exact_branch_shop");
            await Capture("00-female-original-quanzhou");
            foreach (var key in new[] {Key.W,Key.A,Key.S,Key.D,Key.Up,Key.Down,Key.Left,Key.Right})
            {
                await Until(() => _pendingAdventureMovement is null && _adventureMovement is {Moving:false,Saved:true}, "female_idle_input_ready");
                var old = _adventureMovement!; int sent = movementRequests;
                GetViewport().GuiReleaseFocus();
                Input.ParseInputEvent(new InputEventKey {Keycode=key,PhysicalKeycode=key,Pressed=true});
                var timer=System.Diagnostics.Stopwatch.StartNew();
                do { await Frame(); } while(timer.Elapsed.TotalSeconds < .45);
                Check(Input.IsPhysicalKeyPressed(key), "female_directional_key_physically_held_"+key);
                Input.ParseInputEvent(new InputEventKey {Keycode=key,PhysicalKeycode=key,Pressed=false});await Frames();
                Check(movementRequests==sent && _adventureMovement is {Moving:false,Saved:true} current && current.Position==old.Position && current.PositionRevision==old.PositionRevision,
                    "female_click_only_no_directional_movement_"+key);
            }
        }
        uint characterId = _selected;
        await Inventory();
        Check(State() is { Experience: 0, Cash: 0, Level: 1, Task3359: 0 } && State().Items.Count == 0 && State().Tasks.All(t => !t.Accepted && !t.Completed), "fresh_source_story_without_seeded_progress");
        await Capture("01-empty-original-bag");
        await WalkToNpc("yesou"); await NpcGestureBoundaries("yesou"); await Talk("yesou", mouse: true);
        Check(_starterStoryReply!.Menu is { SourceSpawnId: 24849, SourceEntryId: 1116, NpcName: "野叟" }, "pinned_yesou_source_identity");
        // Leave before accepting, then prove a retired source-button callback
        // cannot turn a dismissed page into a task command.
        long untouched = State().Revision;
        Press("StarterTask_261");
        var retiredButton = UiNode<Button>("StarterDialogueContinue");
        var retiredCallbacks = retiredButton.GetSignalConnectionList(Button.SignalName.Pressed)
            .Select(connection => connection["callable"].AsCallable()).ToArray();
        Check(retiredCallbacks.Length > 0, "original_dialogue_callback_captured_before_close");
        KeyPress(Key.Escape);
        await Until(() => _starterStoryView == "" && !_ui.ModalOpen && _pendingStarterStory is null, "escape_dismisses_uncommitted_source_page");
        foreach (var callback in retiredCallbacks) callback.Call();
        Check(_pendingStarterStory is null && _starterStoryView == "", "dismissed_source_callback_cannot_submit");
        await Frames(); await Talk("yesou", mouse: false);
        Check(State().Revision == untouched && !TaskState(261).Accepted, "abandoned_dialogue_preserves_server_state");
        await CommitTask(261, false); Check(State().Experience == 0, "accept261_grants_no_reward");
        await CommitTask(261, true); Check(State().Experience == 10 && State().MainTaskNew1B == 1, "finish261_exact10exp_and_source_metric");
        await CommitTask(262, false); Check(State().Task3359 == 2 && State().Items.Count == 0, "accept262_does_not_grant_bracer");
        await WalkToNpc("weapons"); await Talk("weapons");
        Check(_starterStoryReply!.Menu is { SourceSpawnId: 24834, SourceEntryId: 1438, NpcName: "武器店老板" }, "pinned_weapons_source_identity");
        await CommitTask(262, true);
        Check(State().Experience == 20 && State().Items.Count == 1 && State().Items.Single() is
            { Genre: 0, Detail: 0, Particular: 10015, Quantity: 1, EquipmentSlot: 0, Weight: 35 }, "finish262_exact10exp_and_single_owned_source_bracer");
        long instance = State().Items.Single().InstanceId;
        await CommitTask(263, false);
        Check(!TaskState(263).ObjectiveMet && UiNode<Button>("StarterTask_263").Disabled, "task263_finish_unavailable_until_owned_bracer_equipped");
        await Inventory(Key.F4); ReadableOwnedItem("StarterBagItem_" + instance); await Capture("02-owned-bracer-original-bag");
        await PointerPress("StarterBagItem_" + instance);
        await Until(() => CurrentTree(_ui).OfType<Button>().Any(b => b.Name == "StarterEquipItem_" + instance && b.IsVisibleInTree()), "actual_bag_pointer_opens_item_tip");
        await Capture("03-original-bracer-item-tip");
        long beforeEquip = State().Revision;
        var equipButton = await PointerPress("StarterEquipItem_" + instance);
        string? equipPending = _pendingStarterStory?.Id;
        equipButton.EmitSignal(Button.SignalName.Pressed);
        Check(equipPending is not null && _pendingStarterStory?.Id == equipPending, "repeated_equip_callback_keeps_single_pending_command");
        await Until(() => _pendingStarterStory is null && State().Revision > beforeEquip && State().Items.Single().EquipmentSlot == 2, "real_owned_bracer_equipped");
        Check(State().Items.Single().BagCell == -1 && TaskState(263).ObjectiveMet && State().Items.Single().InstanceId == instance, "source_slot2_updates_condition7000_without_new_item");
        ReadableOwnedItem("StarterEquippedItem_" + instance); await Capture("04-equipped-bracer-original-bag");
        await Close(); await Inventory(Key.F3);
        Check(UiNode<Button>("StarterEquippedItem_" + instance).IsVisibleInTree(), "F3_reopens_owned_equipment");
        await Talk("weapons"); await CommitTask(263, true);
        Check(State() is { Experience: 30, Cash: 50, Level: 1, Task3359: 3, Task3378: 0, MainTaskNew1B: 1 } &&
            State().Tasks.Where(t => t.TaskId <= 263).All(t => t.Completed && !t.Accepted) && State().Tasks.Count == (training?11:10) && State().InventoryVersion == 1, "first_three_exact30exp50cash_before_city_adoption");
        Check(State().Items.Count == 1 && State().Items.Single().InstanceId == instance && State().Items.Single().EquipmentSlot == 2, "final_reward_instance_remains_owned_and_equipped");
        Check(State().Tasks.Where(t => t.TaskId >= 264).All(t => !t.Accepted && !t.Completed), "first_three_leave_city_tasks_uncompleted");
        var cityLegs = new (int Id, string Target, long Experience, long Cash, int Items)[] {
            (clothingTask,clothingKey,50,50,2), (accessoryTask,"accessories",70,50,3), (268,"medicine",110,50,4),
            (269,"general-store",150,100,4), (270,"yesou",190,150,4), (271,"city-guard",230,200,4), (272,"martial-teacher",310,200,4)
        };
        foreach (var leg in cityLegs)
        {
            long beforeExperience = State().Experience, beforeCash = State().Cash;
            int beforeItems = State().Items.Count;
            await CommitTask(leg.Id, false);
            Check(State().InventoryVersion == 2 && State().Experience == beforeExperience && State().Cash == beforeCash && State().Items.Count == beforeItems,
                "accept" + leg.Id + "_adoption_without_early_rewards");
            Check(State().MainTaskNew6B == (leg.Id >= 268 ? 1 : 0), "accept" + leg.Id + "_source_New6B_metric");
            await WalkToNpc(leg.Target);
            if (leg.Target != "yesou")
            {
                var visual = _adventure.CityTourVisualEvidence(leg.Target);
                Trace("city_source_visual", visual);
                await Capture("npc-" + leg.Target + "-original-model");
            }
            await Talk(leg.Target);
            Check(TaskState(leg.Id).ObjectiveMet && _starterStoryReply!.Menu!.Tasks.Single(t => t.TaskId == leg.Id).CanFinish, "city" + leg.Id + "_empty_finish_condition_needs_no_bag_use_or_new_equipment");
            await CommitTask(leg.Id, true);
            Check(State().Experience == leg.Experience && State().Cash == leg.Cash && State().Items.Count == leg.Items && State().Level == 1,
                "finish" + leg.Id + "_exact_original_rewards_without_growth");
            if (leg.Id == clothingTask) Check(State().Items.Single(i => i.Genre == 2) is { Detail: 96, Particular: 1, Quantity: 1, EquipmentSlot: 0 }, "unopened_source_upper_garment_bag_owned");
            if (leg.Id == accessoryTask) Check(State().Items.Single(i => i.Detail == 102) is { Genre: 0, Particular: 45, Quantity: 1, EquipmentSlot: 0 }, "original_jade_owned_unequipped");
            if (leg.Id == 268) Check(State().Items.Single(i => i.Genre == 1) is { Detail: 0, Particular: 2, Quantity: 20, EquipmentSlot: 0 }, "original_medicine_one_stack20_owned");
        }
        Check(State() is { Experience: 310, Cash: 200, Level: 1, Task3359: 10, Task3378: 0, MainTaskNew1B: 1, MainTaskNew6B: 1, InventoryVersion: 2 } &&
            State().Tasks.Where(t=>t.TaskId<273).All(t => t.Completed && !t.Accepted) && (!training || !TaskState(273).Accepted), "city_complete_exact_state_before_training");
        Check(movementRequests >= 23 && movementTicks > movementRequests, "full_city_journey_real_click_routes_with_intermediate_server_ticks");
        await Inventory(); await Capture("05-complete-city-original-bag");
        foreach (var item in State().Items.Where(i => i.SourceCatalogSha256 == sourceCatalog).ToArray())
        {
            await Inventory();
            ReadableOwnedItem("StarterBagItem_" + item.InstanceId);
            if (item.Quantity > 1) Check(UiNode<Button>("StarterBagItem_" + item.InstanceId).GetNode<Label>("StarterOwnedItemName").Text.Contains("×" + item.Quantity), "source_stack_count_readable_in_owned_bag_label");
            long untouchedItemRevision = State().Revision; int observedBeforeItem = replies.Count;
            await PointerPress("StarterBagItem_" + item.InstanceId); await Frames();
            Check(CurrentTree(_ui).OfType<Jianxia2.Client.UI.SourcePrefabView>().Any(v => v.IsVisibleInTree() && v.Name.ToString().Contains("LegacyItemTips")), "city_item_original_tip_visible_" + item.Particular);
            var itemTip = CurrentTree(_ui).OfType<Jianxia2.Client.UI.SourcePrefabView>().Single(v => v.IsVisibleInTree() && v.Name.ToString().Contains("LegacyItemTips"));
            var note = CurrentTree(itemTip.Object("$itemFlagInfo")!).OfType<Label>().Single();
            Check(note.IsVisibleInTree() && note.GetLineCount() == 1 && note.Text == (item.Genre == 0 ? "装备暂未开放" : "使用暂未开放"), "city_unavailable_note_single_line_without_count_overlap_" + item.Particular);
            Check(!CurrentTree(_ui).OfType<Button>().Any(b => b.IsVisibleInTree() && b.Name.ToString().StartsWith("StarterEquipItem_")), "city_item_no_unproved_use_or_equipment_action_" + item.Particular);
            Check(State().Revision == untouchedItemRevision && replies.Count == observedBeforeItem && _pendingStarterStory is null,
                "city_item_inspection_is_read_only_" + item.Particular);
            await Capture("item-" + item.Genre + "-" + item.Detail + "-" + item.Particular + "-unavailable-action");
        }
        if(training)
        {
            await Close();await WalkToNpc("martial-teacher");await Talk("martial-teacher");
            Check(State().StarterTraining is {Adopted:false,KillCount:0} && _starterStoryReply!.Menu!.Tasks.Single(t=>t.TaskId==273).CanAccept,"ordinary273_available_only_after_real272");
            await CommitTask(273,false);await Close();
            await Until(()=>_starterTrainingState is {QuestAccepted:true,KillCount:0} && _adventure.StarterTrainingActors.Count==3 && _pendingStarterTraining is null,"training_three_real_owned_posts_loaded");
            Check(State() is {Experience:310,Cash:200,Task3359:11} && State().StarterTraining is {MainTaskNew11B:1},"accept273_source_counter_and_metric_without_reward");
            Check(_adventure.StarterTrainingActors.Values.All(a=>a.ModelPath==StarterTrainingAssets.Model && a.SourceMeshCount>0),"three_original_monster10013_posts_no_player_clones");
            Check(_adventure.Player?.ModelPath==(female?StarterTrainingAssets.FemaleModel:TrainingAssets.Model),"real_gender_original_geometry_with_new_training_clip_selection");
            Check(_adventure.Player!.TrainingClipLength("attack")==1 && (!female || _adventure.Player.TrainingClipTrackCount("attack")==50),"original_training_attack_one_second_and_female123_source_channels_50_imported_tracks");
            var trainingReplies=new List<StarterTrainingReply>();
            StarterTrainingObservedForQa=r=>
            {
                trainingReplies.Add(r);
                File.WriteAllText(Path.Combine(output,"training-server-replies.json"),JsonSerializer.Serialize(trainingReplies.Select(v=>new
                {v.RequestOpcode,v.Accepted,v.Saved,v.WasReplay,v.Code,state=v.State is not {} t?null:new
                {t.CharacterId,t.CharacterGeneration,t.Revision,t.PositionRevision,t.PolicyId,t.SourceCatalogSha256,t.Adopted,t.QuestAccepted,t.QuestCompleted,t.KillCount,t.TriggerCompleted,t.AttackDamage,t.AttackCooldownMs,t.AttackRange,t.ServerUnixMs,t.NextAttackUnixMs,t.Targets}}),options));
            };
            await Capture("training-three-owned-original-posts");
            async Task WalkToTraining(Vec3 destination)
            {
                int clicks=0;
                Vec3 target=destination with{Z=destination.Z-.8f};
                while(Vec3.Distance(_adventureMovement!.Position,target)>1.35f || !navigation.ContainsSegment(_adventureMovement.Position,target))
                {
                    if(++clicks>30)throw new TimeoutException("training_reachable_ground_route");
                    await Until(()=>_adventureMovement is {Moving:false,Saved:true} && _pendingAdventureMovement is null && _pendingStarterTraining is null,"training_walk_ready");
                    await Until(()=>_adventure.Player!.Position.DistanceTo(_adventure.Map!.RenderActorPosition(_adventureMovement!.Position))<.0001f,"training_camera_settled");await Frames(2);
                    var start=_adventureMovement!.Position;
                    var route=navigation.FindPath(start,destination)??throw new InvalidOperationException("training_route_missing");
                    var waypoint=route.First(p=>Vec3.Distance(start,p)>.01f);
                    Vector2? screen=null;
                    foreach(float distance in new[]{1.8f,1.3f,.8f,.4f})
                    {
                        float fraction=Math.Min(1,distance/Vec3.Distance(start,waypoint));var point3=new Vec3(start.X+(waypoint.X-start.X)*fraction,0,start.Z+(waypoint.Z-start.Z)*fraction);
                        if(_adventure.ScreenPoint(point3) is not {} point || !GetViewport().GetVisibleRect().Grow(-20).HasPoint(point) || SourceClickGesture.IsPointerOverGui(GetViewport(),point) || _adventure.TryStarterNpc(point,out _) || _adventure.TryStarterTrainingTarget(point,out _))continue;
                        screen=point;break;
                    }
                    if(screen is not {} click)throw new InvalidOperationException("training_no_clear_ground_click");
                    int count=movementRequests;await MouseClick(click);await Until(()=>movementRequests==count+1,"training_real_ground_intent");
                    await Until(()=>_pendingAdventureMovement is null && _adventureMovement is {Moving:false,Saved:true},"training_real_saved_arrival");
                }
            }
            // Target2 is visibly within the scene from the first approach,
            // but outside the NEW authoritative interaction radius.
            await WalkToTraining(new Vec3(64,0,78.8f));
            await Until(()=>CanSendStarterTraining(StarterTrainingOp.Attack),"training_range_probe_ready");
            int rangeReplies=trainingReplies.Count,rangeMoves=movementRequests;
            await MouseClick(_adventure.StarterTrainingScreenPoint(2)!.Value);await Frames(3);
            Check(_pendingStarterTraining is null && trainingReplies.Count==rangeReplies && movementRequests==rangeMoves && _ui.AdventureNotice.Contains("走近"),"distant_target_click_rejected_without_movement_or_damage");
            for(int id=1;id<=3;id++)
            {
                var anchor=StarterTrainingEnvelope.Anchors[id-1];await WalkToTraining(anchor with{Z=anchor.Z+.8f});
                await Until(()=>CanSendStarterTraining(StarterTrainingOp.Attack),"training_owned_attack_context_after_movement");
                Check(Vec3.Distance(_adventureMovement!.Position,anchor)<1.5f,"training_real_contact_range_"+id);
                for(int strike=1;strike<=3;strike++)
                {
                    await Until(()=>CanSendStarterTraining(StarterTrainingOp.Attack) && _starterTrainingState!.NextAttackUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),"training_cooldown_and_revision_ready");
                    int beforeEffects=_adventure.StarterTrainingHitEffects,beforeRequests=movementRequests;long beforeRevision=_starterTrainingState!.Revision;
                    var screen=_adventure.StarterTrainingScreenPoint(id)??throw new InvalidOperationException("training_target_screen");
                    Check(_adventure.TryStarterTrainingTarget(screen,out int picked)&&picked==id,"training_scene_hitbox_identity_"+id);
                    await MouseClick(screen);
                    await Until(()=>_pendingStarterTraining is null && _starterTrainingState!.Revision>beforeRevision && _starterTrainingState.Targets.Single(t=>t.TargetId==id).Hp==30-strike*10,"training_admitted_hit_reply_no_busy_deadlock");
                    Check(movementRequests==beforeRequests,"target_click_never_becomes_ground_movement");
                    Check(_adventure.StarterTrainingHitEffects==beforeEffects+1 && _adventure.Player?.CurrentClip=="attack","one_committed_reply_restarts_original_attack_clip");
                    Check(_adventure.Player!.TrainingPlaybackPosition<.5,"each_original_attack_restarts_near_frame_zero");
                    Check(_starterTrainingState!.KillCount==id-1+(strike==3?1:0),"only_real_zero_hp_death_increments_progress");
                    if(id==1 && strike==1)
                    {
                        await Until(()=>CanSendStarterTraining(StarterTrainingOp.Attack),"reply_first_world_revision_handoff");
                        int observed=trainingReplies.Count;long heldRevision=_starterTrainingState.Revision;int heldEffects=_adventure.StarterTrainingHitEffects;
                        Check(_starterTrainingState.NextAttackUnixMs>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),"rapid_click_occurs_inside_server_cooldown");
                        await MouseClick(_adventure.StarterTrainingScreenPoint(id)!.Value);
                        await Until(()=>trainingReplies.Count>observed && _pendingStarterTraining is null,"rapid_click_server_rejection_returned");
                        Check(trainingReplies.Last() is {Accepted:false,Code:"starter_training_cooldown"} && _starterTrainingState.Revision==heldRevision && _adventure.StarterTrainingHitEffects==heldEffects,"rapid_click_cooldown_rejects_without_hp_or_effect_replay");
                    }
                    if(strike==1)
                    {
                        await Until(()=>_adventure.Player!.TrainingPlaybackPosition>=.12 && _adventure.Player.CurrentClip=="attack","original_attack_timeline_really_advances");
                        await Capture("training-target"+id+"-original-attack");
                    }
                    if(strike==3)
                    {
                        Check(_adventure.StarterTrainingActors[id].Dead,"server_death_sets_visible_fallen_post");
                        await Capture("training-target"+id+"-committed-death");
                    }
                }
                int acceptedBefore=trainingReplies.Count(r=>r.Accepted&&r.RequestOpcode==StarterTrainingOp.Attack),effectsBefore=_adventure.StarterTrainingHitEffects;
                await MouseClick(_adventure.StarterTrainingScreenPoint(id)!.Value);await Frames(3);
                Check(_pendingStarterTraining is null && trainingReplies.Count(r=>r.Accepted&&r.RequestOpcode==StarterTrainingOp.Attack)==acceptedBefore && _adventure.StarterTrainingHitEffects==effectsBefore,"dead_target_reclick_no_attack_or_effect_replay");
            }
            await Until(()=>_starterTrainingState is {KillCount:3,TriggerCompleted:true} && _adventureMovement!.PositionRevision==_starterTrainingState.PositionRevision,"three_committed_deaths_and_world_sync");
            Check(trainingReplies.Count(r=>r.Accepted&&!r.WasReplay&&r.RequestOpcode==StarterTrainingOp.Attack)==9,"nine_real_attacks_three_real_deaths");
            await Inventory();Check(State() is {Experience:310,Cash:200} && State().Items.Count==4,"training_no_kill_exp_no_drop_no_early_reward");
            await WalkToNpc("martial-teacher");await Talk("martial-teacher");await Frames();
            Check(!_adventure.StarterTrainingLabelsVisible,"training_status_labels_never_cover_original_npc_dialogue");
            Check(_starterStoryReply!.Menu!.Tasks.Single(t=>t.TaskId==273).CanFinish && State().StarterTraining is {KillCount:3,TriggerCompleted:true},"actual_return_walk_enables_source273_turnin");
            await CommitTask(273,true);await Close();
            await Until(()=>_starterTrainingState is {QuestCompleted:true} && _adventure.StarterTrainingActors.Count==0,"turnin_removes_all_training_posts");
            await Inventory();Check(State() is {Experience:390,Cash:700,Task3359:11,Level:1},"source273_exact80exp500cash_once");
            Check(!female || _adventure.Player?.ModelPath==AdventureAvatarAssets.FemaleModel,"female_original_ordinary_closure_restored_after_training");
            await Capture("training-source273-complete-original-bag");StarterTrainingObservedForQa=null;
        }
        await Inventory();
        var finalState = State();
        Vec3 savedPosition = _adventureMovement!.Position;
        string retiredMovementSession = _adventureMovement.Session;
        await Close();
        Check(_authenticated && _inAdventure && _selected == characterId && _connection.Connected, "live_authenticated_session_before_cold_host_stop");
        long retiredConnection = _connectionGeneration;
        File.WriteAllText(Path.Combine(output, "restart-request.json"), JsonSerializer.Serialize(new { characterId, stateSha256 = Convert.ToHexString(SHA256.HashData(WireJson.Encode(finalState))).ToLowerInvariant() }, options));
        Trace("cold_host_restart_requested");
        await Until(() => File.Exists(Path.Combine(output, "restart-ready.json")), "production_host_cold_restart_ready", 90);
        await Until(() => _connectionGeneration > retiredConnection && !_authenticated && _ui.Page == "login" && !_connection.Connected,
            "old_connection_retired_after_real_host_shutdown");
        Check(_pendingStarterTraining is null && _starterTrainingState is null && _adventure.StarterTrainingActors.Count==0 && _pendingStarterStory is null && _starterStoryReply is null && _starterPressedNpc == "", "cold_disconnect_retires_story_session_generation_and_held_gesture");
        UiNode<LineEdit>("Username").Text = account; UiNode<LineEdit>("Password").Text = password; Press("LoginButton");
        await Until(() => _authenticated && _ui.Page == "characters" && _adventureCatalog is not null, "relogin_completed_story_account");
        Press("EnterSelectedCharacter");
        await Until(() => _inAdventure && _adventure.IsReady && _adventureWorld is not null && _adventureMovement is { Moving: false, Saved: true }, "reenter_completed_story", 90);
        await Inventory();
        Check(_selected == characterId && _adventureMovement!.Session != retiredMovementSession && Vec3.Distance(_adventureMovement.Position, savedPosition) < .0001f, "relogin_same_saved_character_new_movement_session");
        Check(WireJson.Encode(State()).SequenceEqual(WireJson.Encode(finalState)), "cold_relogin_retains_exact_city_tasks_rewards_and_equipment");
        await Capture("06-cold-relogin-persisted-city-chain");
        await Close(); KeyPress(Key.Escape);
        await Until(() => _ui.Page == "characters" && !_leaving, "final_story_leave");
        if (female)
        {
            bool held=false; _adventure.BeforeBuild=stop=>{held=true;return Task.Delay(Timeout.Infinite,stop);};
            Press("EnterSelectedCharacter");await Until(()=>held,"female_delayed_world_load_started");
            Logout();await Until(()=>_ui.Page=="login"&&!_logoutPending&&_adventure.ActiveLoads==0,"female_logout_cancels_delayed_world_load");
            Check(!_adventure.IsReady&&_adventure.CreatedScenes==_adventure.ReleasedScenes,"female_retired_scene_cannot_publish_after_logout");
            _adventure.BeforeBuild=null;
        }
        else Press("CharacterLogoutButton"); await Until(() => _ui.Page == "login" && !_logoutPending, "final_story_logout");
        Check(replies.Count(r => r.Accepted && !r.WasReplay && r.RequestOpcode == StarterStoryOp.Accept) == (training?11:10) &&
            replies.Count(r => r.Accepted && !r.WasReplay && r.RequestOpcode == StarterStoryOp.Finish) == (training?11:10) &&
            replies.Count(r => r.Accepted && !r.WasReplay && r.RequestOpcode == StarterStoryOp.Equip) == 1, training?"exactly_twenty_three_real_story_mutations":"exactly_twenty_one_real_story_mutations");
        StarterStoryObservedForQa = null; AdventureMoveRequestedForQa = null;
        Trace("completed", new { characterId, instance, finalState.Experience, finalState.Cash }); Report(true);
    }
}

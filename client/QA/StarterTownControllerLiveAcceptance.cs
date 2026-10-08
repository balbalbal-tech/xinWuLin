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
    private Action<Exception>? _starterTownLiveFailureWriter;
    internal void WriteStarterTownLiveFailure(Exception error) => _starterTownLiveFailureWriter?.Invoke(error);

    internal async Task RunStarterTownLiveAcceptance(bool female = false, bool ordinaryGrowth = false,bool noviceHunting=false)
    {
        bool training = true;
        int clothingTask = female ? 265 : 264, accessoryTask = female ? 267 : 266;
        string clothingKey = female ? "womens-clothing" : "mens-clothing";
        string sourceCatalog = female ? StarterStoryEnvelope.FemaleCityCatalog : StarterStoryEnvelope.CityCatalog;
        const string townCatalog = "86c437a2f7185f115e62953311ebc47412e60529925fb4cb74f6e2904cabe85a";
        string contractPath = OS.GetEnvironment("STARTER_TOWN_SOURCE_CONTRACT");
        byte[] contractBytes = File.ReadAllBytes(contractPath);
        if (Convert.ToHexString(SHA256.HashData(contractBytes)).ToLowerInvariant() != townCatalog)
            throw new InvalidDataException("town_original_contract_hash");
        using var townContract = JsonDocument.Parse(contractBytes);
        string output = OS.GetEnvironment("STARTER_TOWN_LIVE_QA_OUTPUT");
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
            cases.Add(name); GD.Print("PASS STARTER_TOWN_LIVE " + name);
        }
        object? Movement() => _adventureMovement is not { } s ? null : new
        { s.Position, s.Destination, s.PositionRevision, s.LastSequence, s.Moving, s.Saved, s.Code };
        void Trace(string name, object? detail = null)
        {
            stage = name; events.Add(new { stage, detail, movement = Movement(), frame = Engine.GetProcessFrames() });
            File.WriteAllText(Path.Combine(output, "town-events.json"), JsonSerializer.Serialize(events, options));
        }
        void Report(bool success, Exception? error = null)
        {
            File.WriteAllText(Path.Combine(output, "starter-town-live-report.json"), JsonSerializer.Serialize(new
            {
                success, stage, errorType = error?.GetType().Name, failedCheck = error?.Message,
                engine = Engine.GetVersionInfo()["string"].AsString(), display = DisplayServer.GetName(),
                cases, captures, movementRequests, movementTicks,
                acceptedMutations = replies.Count(r => r.Accepted && !r.WasReplay && r.RequestOpcode is StarterStoryOp.Accept or StarterStoryOp.Finish or StarterStoryOp.Equip or StarterStoryOp.Unequip or StarterStoryOp.TeacherOther or StarterStoryOp.TeamCreate or StarterStoryOp.TeamDisband),
                sourceCatalogSha256 = sourceCatalog, firstCatalogSha256 = StarterStoryEnvelope.Catalog, townCatalogSha256 = townCatalog,
                authority = "Fresh normal registration and creation; production TCP, scheduler movement, source-backed task state, owned inventory and persistence. No actor import, teleport, synthetic reply or direct reward mutation.",
                input = "Engine-injected ground/NPC/bag mouse presses, town dialogue/team mouse presses and source-panel wheel events; retained original callbacks for261-273/onboarding; real E/I/F3/F4/Esc shortcuts. No direct position assignment or directional-key travel.",
                limits = noviceHunting ? "Fresh ordinary source261-282, actual finite10rabbit/5tail NEW policy, receipt-backed recipe1, nine manual level purchases1-10 and cold restart. Original resources, controller-driven actual input, no human mouse claim. Source7003 and task283 remain blocked." : "Fresh ordinary source261-273 followed by source274-278. Original task/dialogue/reward rows are pinned; teacher AntiEnthrallment=0, omitted Unknown7001/7002, one-person team and GS-to-Unity NPC pairing are explicit NEW policies. No tuition, skill20, general team system,279+, original GS execution or human mouse acceptance is claimed."
            }, options) + "\n");
        }
        _starterTownLiveFailureWriter = error => { Trace("failure", new { previousStage = stage, error.Message }); Report(false, error); };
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
            int trainingTarget = _adventure.TryStarterTrainingTarget(screen, out int foundTrainingTarget) ? foundTrainingTarget : 0;
            var trainingPointerSamples = new List<object>();
            void TrainingPointerTrace(string phase)
            {
                if (trainingTarget == 0) return;
                trainingPointerSamples.Add(new { phase, target = trainingTarget, pressedTarget = _starterPressedTarget,
                    trainingEpoch = _starterTrainingEpoch, needsRefresh = _starterTrainingNeedsRefresh,
                    pendingOpcode = _pendingStarterTraining?.Opcode, canAttack = CanSendStarterTraining(StarterTrainingOp.Attack),
                    revision = _starterTrainingState?.Revision, moving = _adventureMovement?.Moving,
                    notice = _ui.AdventureNotice, geometry = _adventure.StarterTownTrainingPointerEvidence(trainingTarget, screen) });
            }
            bool rabbitTarget=_adventure.TryNoviceHuntingTarget(screen,out int rabbitId);
            void RabbitTrace(string phase){if(rabbitTarget)Trace("rabbit_pointer_"+phase,new{rabbitId,screen,window,pressed=_rabbitPressedTarget,epoch=_rabbitTrainingEpoch,refresh=_rabbitTrainingNeedsRefresh,pending=_pendingNoviceHunting?.Opcode,canAttack=CanSendNoviceHunting(NoviceHuntingOp.Attack),revision=_rabbitTrainingState?.Revision,moving=_adventureMovement?.Moving,npcPressed=_starterPressedNpc,notice=_ui.AdventureNotice});}
            RabbitTrace("before_down");
            TrainingPointerTrace("before_down");
            Input.ParseInputEvent(new InputEventMouseButton { Position = window, GlobalPosition = window, ButtonIndex = MouseButton.Left, Pressed = true });
            TrainingPointerTrace("after_down");RabbitTrace("after_down");
            await Frame();
            TrainingPointerTrace("before_up");RabbitTrace("before_up");
            Input.ParseInputEvent(new InputEventMouseButton { Position = window, GlobalPosition = window, ButtonIndex = MouseButton.Left, Pressed = false });
            TrainingPointerTrace("after_up");RabbitTrace("after_up");
            if (trainingTarget != 0) Trace("training_pointer_gesture", trainingPointerSamples);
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
        StarterStoryTaskState MenuTask(int id) => _starterStoryReply!.Menu!.Tasks.Single(t => t.TaskId == id);
        Rect2 CanvasBounds(Control control)
        {
            var transform = control.GetGlobalTransformWithCanvas();
            var corners = new[] { Vector2.Zero, new Vector2(control.Size.X, 0), control.Size, new Vector2(0, control.Size.Y) }
                .Select(point => transform * point).ToArray();
            var minimum = new Vector2(corners.Min(point => point.X), corners.Min(point => point.Y));
            var maximum = new Vector2(corners.Max(point => point.X), corners.Max(point => point.Y));
            return new Rect2(minimum, maximum - minimum);
        }
        bool TransientNoticeVisible() => CurrentTree(_ui).OfType<Jianxia2.Client.UI.SourcePrefabView>()
            .Any(view => view.SourcePath == "Assets/Resources/PromptBubblingBox.prefab" && view.IsVisibleInTree());
        void CheckTransientNotice(string expectedText, string label)
        {
            var notice = CurrentTree(_ui).OfType<Jianxia2.Client.UI.SourcePrefabView>()
                .Single(view => view.SourcePath == "Assets/Resources/PromptBubblingBox.prefab" && view.IsVisibleInTree());
            var text = UiNode<Label>("AdventureTransientNoticeText");
            Check(notice.IsAncestorOf(text) && notice.Name == "UnityLegacyPromptBubblingBox", label + "_retains_original_prompt_resource");
            Check(text.IsVisibleInTree() && text.Text == expectedText,
                label + "_complete_actual_reward_text_in_original_notice expected="+expectedText+" actual="+text.Text+" current="+_ui.AdventureNotice);
            Check(text.GetMinimumSize().X <= text.Size.X + 1 && text.GetMinimumSize().Y <= text.Size.Y + 1,
                label + "_complete_text_fits_rendered_label");
            var background = notice.Component<Jianxia2.Client.UI.SourcePrefabImage>("Bg")
                ?? throw new InvalidDataException("original_notice_background_required");
            Check(background.ZIndex == 3500 && text.ZIndex == 3501 && !background.ZAsRelative && !text.ZAsRelative,
                label + "_original_background0_text1_order_preserved_without_depth_saturation");
            Check(text.GetThemeColor("font_color").IsEqualApprox(Colors.White), label + "_original_white_text_color_preserved");
            Rect2 textBounds = CanvasBounds(text), backgroundBounds = CanvasBounds(background);
            Trace("source_notice_geometry_before_checks", new { label, text = text.Text,
                textPosition = text.Position, textSize = text.Size, backgroundPosition = background.Position, backgroundSize = background.Size,
                textBounds = new { x = textBounds.Position.X, y = textBounds.Position.Y, width = textBounds.Size.X, height = textBounds.Size.Y },
                backgroundBounds = new { x = backgroundBounds.Position.X, y = backgroundBounds.Position.Y, width = backgroundBounds.Size.X, height = backgroundBounds.Size.Y } });
            Check(GetViewport().GetVisibleRect().Grow(1).Encloses(textBounds) && GetViewport().GetVisibleRect().Grow(1).Encloses(backgroundBounds),
                label + "_text_and_original_background_within_viewport");
            Check(backgroundBounds.Grow(1).Encloses(textBounds), label + "_original_background_covers_full_text");
            Check(background.Position.IsEqualApprox(text.Position - new Vector2(20, 4)) &&
                background.Size.IsEqualApprox(text.Size + new Vector2(40, 8)), label + "_original_notice_anchor_padding20_4");
            Check(CurrentTree(notice).OfType<Control>().All(control => control.MouseFilter == Control.MouseFilterEnum.Ignore),
                label + "_original_notice_is_mouse_ignore");
            var npc = CurrentTree(_ui).OfType<Jianxia2.Client.UI.SourcePrefabView>()
                .SingleOrDefault(view => view.Name == "UnityLegacyNpcMainWindow" && view.IsVisibleInTree());
            if (npc is not null)
            {
                var buttons = CurrentTree(npc).OfType<Button>().Where(button => button.IsVisibleInTree() && !button.Disabled &&
                    button.Name.ToString().StartsWith("Starter", StringComparison.Ordinal)).ToArray();
                Check(buttons.Length > 0 && buttons.All(button => !backgroundBounds.Intersects(CanvasBounds(button))),
                    label + "_notice_does_not_cover_active_npc_choices");
                Check(buttons.All(button => text.ZIndex > button.ZIndex), label + "_notice_draws_above_original_npc_choice_layer");
            }
            Trace("unobscured_source_notice_geometry", new { label, text = text.Text, source = notice.SourcePath,
                bounds = new { x = textBounds.Position.X, y = textBounds.Position.Y, width = textBounds.Size.X, height = textBounds.Size.Y },
                background = new { x = backgroundBounds.Position.X, y = backgroundBounds.Position.Y, width = backgroundBounds.Size.X, height = backgroundBounds.Size.Y } });
        }
        void CheckStarterCashRow(string label, long? expected = null)
        {
            var panel = CurrentTree(_ui).OfType<Jianxia2.Client.UI.SourcePrefabView>()
                .Single(view => view.Name == "UnityLegacyRoleBagForm" && view.IsVisibleInTree());
            var prefix = UiNode<Label>("StarterCashUnit");
            var value = panel.Component<Label>("$dollarTxt") ?? throw new InvalidDataException("original_dollar_value_label_required");
            var row = value.GetParent().GetParent();
            Check(panel.SourcePath == "Assets/Resources/RoleBagForm.prefab" && prefix.GetParent().GetParent() == row,
                label + "_original_cash_row_binding");
            Check(prefix.IsVisibleInTree() && value.IsVisibleInTree() && prefix.Text == "铜钱：" &&
                value.Text == State().Cash.ToString(System.Globalization.CultureInfo.InvariantCulture) && (!expected.HasValue || State().Cash == expected.Value),
                label + "_visible_copper_prefix_and_exact_server_cash");
            Check(CurrentTree(row).OfType<Label>().Where(text => text.IsVisibleInTree()).All(text => !text.Text.Contains("金币", StringComparison.Ordinal)),
                label + "_cash_row_has_no_gold_prefix");
            Check(GetViewport().GetVisibleRect().Grow(1).Encloses(CanvasBounds(prefix)) && GetViewport().GetVisibleRect().Grow(1).Encloses(CanvasBounds(value)),
                label + "_copper_prefix_and_value_inside_viewport");
        }
        async Task NoticeClearsOnActualLeave()
        {
            Check(TransientNoticeVisible(), "real273_reward_notice_active_before_character_leave");
            var saved = State(); byte[] encoded = WireJson.Encode(saved); uint character = _selected;
            Vec3 position = _adventureMovement!.Position; string session = _adventureMovement.Session;
            // Same intent bound to the production character-leave UI, never a
            // direct actor/profile/position edit or fabricated server reply.
            LeaveCharacter();
            await Until(() => _selected == 0 && _ui.Page == "characters" && !_leaving, "actual_leave_after273_completed");
            Check(!TransientNoticeVisible() && _ui.AdventureNotice == "", "actual_leave_clears_active_notice_and_status");
            Press("EnterSelectedCharacter");
            await Until(() => _inAdventure && _adventure.IsReady && _adventureWorld is not null && _adventureMovement is { Moving:false, Saved:true },
                "actual_reselect_after273_completed", 90);
            Check(!TransientNoticeVisible(), "reselected_character_does_not_inherit_old_reward_notice");
            await Inventory();
            Check(_selected == character && _adventureMovement!.Session != session && Vec3.Distance(_adventureMovement.Position, position) < .0001f &&
                WireJson.Encode(State()).SequenceEqual(encoded), "actual_leave_reselect_preserves_exact273_story_and_saved_position");
            await Capture("notice-cleared-after-real273-leave-reselect");
        }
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
            CheckStarterCashRow("ordinary_inventory");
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
        void CheckTownDialogue(StarterStoryTaskState task)
        {
            var menu = _starterStoryReply!.Menu!;
            string[] Original(string kind, string npcKey) => npcKey != menu.NpcKey ? [] :
                townContract.RootElement.GetProperty("dialogue").EnumerateArray()
                .Select(row => row.GetProperty("cells").EnumerateArray().Select(cell => cell.GetString()!).ToArray())
                .Single(cells => cells[0] == task.TaskId.ToString(System.Globalization.CultureInfo.InvariantCulture) && cells[1] == kind)
                .Skip(2).Take(20).TakeWhile(line => line.Length != 0)
                .Select(line => line.Replace("NpcName", "<color=green>" + menu.NpcName + "<color>", StringComparison.Ordinal)
                    .Replace("PlayerName", "<color=green>" + _cachedBusinessState!.Name + "<color>", StringComparison.Ordinal)
                    .Replace("<sex>", female ? "女侠" : "大侠", StringComparison.Ordinal)).ToArray();
            Check(task.AcceptDialogue.SequenceEqual(Original("get_talk", task.FromNpcKey)) &&
                task.FinishDialogue.SequenceEqual(Original("finish_talk", task.ToNpcKey)), "town" + task.TaskId + "_exact_hash_pinned_original_dialogue_and_order");
        }
        async Task<Button> TownPress(string name)
        {
            var button = UiNode<Button>(name);
            // Wheel the real retained source clipping region if a long source
            // page has placed its choice below the visible original panel.
            for (Node? parent = button.GetParent(); parent is not null; parent = parent.GetParent())
            {
                if (parent is not Jianxia2.Client.UI.SourceScrollRegion scroll) continue;
                for (int wheel = 0; wheel < 30; wheel++)
                {
                    Vector2 center = button.GetGlobalTransformWithCanvas() * (button.Size / 2);
                    Vector2 local = scroll.GetGlobalTransformWithCanvas().AffineInverse() * center;
                    if (new Rect2(Vector2.Zero, scroll.Size).Grow(-2).HasPoint(local)) break;
                    Vector2 point = scroll.GetGlobalTransformWithCanvas() * (scroll.Size / 2);
                    var direction = local.Y < 0 ? MouseButton.WheelUp : MouseButton.WheelDown;
                    GetViewport().PushInput(new InputEventMouseMotion { Position = point, GlobalPosition = point }, true);
                    GetViewport().PushInput(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = direction, Pressed = true }, true);
                    GetViewport().PushInput(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = direction, Pressed = false }, true);
                    await Frames(2);
                }
                Check(new Rect2(Vector2.Zero, scroll.Size).HasPoint(scroll.GetGlobalTransformWithCanvas().AffineInverse() *
                    (button.GetGlobalTransformWithCanvas() * (button.Size / 2))), name + "_inside_original_clip_after_real_wheel");
            }
            return await PointerPress(name);
        }
        Callable[] Callbacks(Button button) => button.GetSignalConnectionList(Button.SignalName.Pressed)
            .Select(connection => connection["callable"].AsCallable()).ToArray();
        async Task TownMutation(string buttonName, ushort opcode, Func<bool> result, string label)
        {
            long revision = State().Revision; int observed = replies.Count;
            var button = await TownPress(buttonName);
            string? pending = _pendingStarterStory?.Id;
            Check(pending is not null && button.Disabled, label + "_owns_single_pending_request");
            button.EmitSignal(Button.SignalName.Pressed);
            Check(_pendingStarterStory?.Id == pending, label + "_repeat_callback_does_not_send_again");
            await Until(() => _pendingStarterStory is null && State().Revision > revision && result(), label + "_saved_production_reply");
            Check(replies.Skip(observed).Count(reply => reply.RequestOpcode == opcode && reply.Accepted && !reply.WasReplay) == 1,
                label + "_exactly_one_accepted_mutation");
            Check(_starterStoryReply!.Saved && _starterStoryReply.Menu is not null && _ui.ModalOpen, label + "_fresh_menu_remains_owned");
            await Frames();
        }
        async Task CommitTask(int id, bool finish)
        {
            var offered = _starterStoryReply!.Menu!.Tasks.Single(t => t.TaskId == id);
            if (id is >= 274 and <=278) CheckTownDialogue(offered);
            var pages = finish ? offered.FinishDialogue : offered.AcceptDialogue;
            long revision = State().Revision; int responses = replies.Count;
            if (id >= 274) await TownPress("StarterTask_" + id); else Press("StarterTask_" + id);
            for (int i = 0; i < pages.Count; i++)
            {
                Check(_ui.StarterStoryTaskId == id && _ui.StarterStoryDialoguePage == i && _ui.StarterStoryText == pages[i], "task" + id + "_" + (finish ? "finish" : "accept") + "_source_page_" + i);
                Check(State().Revision == revision && _pendingStarterStory is null, "reading_source_page_is_read_only");
                if (i == 0 || id >= 274) await Capture("task" + id + (finish ? "-finish" : "-accept") + (id >= 274 ? "-page" + i : ""));
                var pageCallbacks = id >= 274 ? Callbacks(UiNode<Button>("StarterDialogueContinue")) : Array.Empty<Callable>();
                var continueButton = id >= 274 ? await TownPress("StarterDialogueContinue") : Press("StarterDialogueContinue");
                if (id >= 274 && i < pages.Count - 1)
                {
                    foreach (var callback in pageCallbacks) callback.Call();
                    Check(_ui.StarterStoryDialoguePage == i + 1 && _pendingStarterStory is null && State().Revision == revision,
                        "town" + id + "_retired_page_" + i + "_cannot_advance_again_or_commit");
                }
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
            var committedReply = replies.Skip(responses).Single(r => r.RequestOpcode == opcode && r.Accepted && !r.WasReplay);
            long copper = committedReply.Effects.Where(e => e.Kind == "cash").Sum(e => e.After - e.Before);
            if (copper > 0)
            {
                string expectedCopper = "铜钱 +" + copper;
                Check(_ui.AdventureNotice.Contains(expectedCopper, StringComparison.Ordinal) && !_ui.AdventureNotice.Contains("银两", StringComparison.Ordinal),
                    "task" + id + "_actual_reward_notice_uses_copper_unit");
                string committedRewardNotice=_ui.AdventureNotice;
                await Frames(2);
                await Capture("task" + id + "-reward-copper-before-geometry-check");
                CheckTransientNotice(committedRewardNotice, "task" + id + "_copper_reward");
                Trace("cash_reward_notice", new { taskId = id, copper, text = _ui.AdventureNotice });
                await Capture("task" + id + "-reward-copper-unobscured");
                if (id == 263)
                {
                    string menuToken = _starterStoryReply!.Menu!.Session;
                    long heldRevision = State().Revision;
                    var elapsed = System.Diagnostics.Stopwatch.StartNew();
                    await Until(() => !TransientNoticeVisible(), "real_eight_second_source_notice_expiry", 11);
                    Check(elapsed.Elapsed.TotalSeconds >= 7 && elapsed.Elapsed.TotalSeconds <= 11,
                        "source_notice_expires_after_real_eight_second_interval");
                    Check(_starterStoryView == "npc" && _ui.ModalOpen && _pendingStarterStory is null &&
                        _starterStoryReply!.Menu?.Session == menuToken && State().Revision == heldRevision,
                        "notice_expiry_preserves_original_npc_menu_ownership_and_revision");
                    await Capture("task263-notice-expired-npc-menu-retained");
                }
            }
            await Frames();
        }

        Check(DisplayServer.GetName() != "headless", "actual_rendering_required");
        string storagePreviewAuth = OS.GetEnvironment("STORAGE_PREVIEW_QA_AUTH");
        if (storagePreviewAuth.Length > 0)
        {
            using var auth = JsonDocument.Parse(File.ReadAllText(storagePreviewAuth));
            uint fixtureCharacter = auth.RootElement.GetProperty("characterId").GetUInt32();
            UiNode<LineEdit>("Username").Text = auth.RootElement.GetProperty("username").GetString()!;
            UiNode<LineEdit>("Password").Text = auth.RootElement.GetProperty("password").GetString()!; Press("LoginButton");
            await Until(() => _authenticated && _ui.Page == "characters" && _adventureCatalog is not null, "earned_fixture_normal_login");
            Press("EnterSelectedCharacter");
            await Until(() => _inAdventure && _adventure.IsReady && _adventureWorld is not null && _adventureMovement is {Moving:false,Saved:true}, "earned_fixture_world", 90);
            Check(_selected == fixtureCharacter && _cachedBusinessState?.Adventure?.Gender == auth.RootElement.GetProperty("gender").GetString(), "exact_backend_earned_character_selected");
            await WalkToNpc("storage");await Inventory();await Close();
            await RunOrdinaryStorageLiveSlice(Talk, Close, Inventory, Capture, Check, TownPress);
            await Close(); KeyPress(Key.Escape); await Until(() => _ui.Page == "characters" && !_leaving, "focused_leave");
            Press("CharacterLogoutButton"); await Until(() => _ui.Page == "login" && !_logoutPending && !_authenticated, "focused_logout");
            Check(Jianxia2.Client.UI.SourceRolePreview.LivePreviews == 0 && Jianxia2.Client.UI.SourceRolePreview.LiveCachedModels == 0, "focused_logout_no_orphan_preview_or_cache");
            File.WriteAllText(Path.Combine(output,"storage-preview-focused-report.json"), JsonSerializer.Serialize(new { success=true, cases, captures, movementRequests, movementTicks,
                scope="Real rendered production TCP storage slice using original QA credentials from fresh backend-earned261-282 fixture; setup uses accelerated real scheduler; no fabricated player, rewards or replies", display=DisplayServer.GetName() }, options));
            StarterStoryObservedForQa = null; return;
        }
        string account = "town" + Guid.NewGuid().ToString("N")[..12];
        string password = Convert.ToHexString(RandomNumberGenerator.GetBytes(20));
        string privateAuth=OS.GetEnvironment("NOVICE_PRIVATE_QA_AUTH");
        if(noviceHunting&&!string.IsNullOrEmpty(privateAuth)){File.WriteAllText(privateAuth,JsonSerializer.Serialize(new{username=account,password}));if(!OperatingSystem.IsWindows())File.SetUnixFileMode(privateAuth,UnixFileMode.UserRead|UnixFileMode.UserWrite);}
        string character = "城镇访友" + Guid.NewGuid().ToString("N")[..8];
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
            State().Tasks.Where(t => t.TaskId <= 263).All(t => t.Completed && !t.Accepted) && State().Tasks.Count == (noviceHunting?20:16) && State().InventoryVersion == 1, "first_three_exact30exp50cash_before_city_adoption");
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
            async Task SettleTrainingPointer(int id)
            {
                // A stopped server snapshot may precede the last display lerp.
                // Admit one real click only after three distinct stable frames.
                var samples = new List<object>();
                Vector3? lastPlayer = null, lastCamera = null; Vector2? lastPoint = null;
                long lastViewEpoch = -1, lastInputEpoch = -1, lastRevision = -1;
                ulong lastActor = 0, lastCameraInstance = 0, lastFrame = ulong.MaxValue;
                var deadline = DateTime.UtcNow.AddSeconds(30);
                while (samples.Count < 3)
                {
                    if (DateTime.UtcNow >= deadline) throw new TimeoutException("training_pointer_stable_frames_" + id);
                    await Frame(); ulong frame = Engine.GetProcessFrames();
                    if (frame == lastFrame) continue; lastFrame = frame;
                    if (!CanSendStarterTraining(StarterTrainingOp.Attack) || _starterTrainingNeedsRefresh ||
                        _adventureMovement is not { Moving:false, Saved:true } movement ||
                        _adventure.Player is not { } player || _adventure.Map is not { } map ||
                        _adventure.StarterTownCameraProbe is not { } camera ||
                        _adventure.StarterTrainingScreenPoint(id) is not { } point ||
                        player.Position.DistanceSquaredTo(map.RenderActorPosition(movement.Position)) > .00000001f ||
                        !_adventure.TryStarterTrainingTarget(point, out int picked) || picked != id)
                    { samples.Clear(); lastPlayer = null; lastCamera = null; lastPoint = null; continue; }
                    bool same = lastPlayer is { } p && lastCamera is { } c && lastPoint is { } q &&
                        player.GetInstanceId() == lastActor && camera.Instance == lastCameraInstance &&
                        camera.Epoch == lastViewEpoch && _starterTrainingEpoch == lastInputEpoch && movement.PositionRevision == lastRevision &&
                        player.Position.DistanceSquaredTo(p) <= .00000001f && camera.Position.DistanceSquaredTo(c) <= .00000001f &&
                        point.DistanceSquaredTo(q) <= .0001f;
                    if (!same) samples.Clear();
                    samples.Add(new { frame, inputEpoch = _starterTrainingEpoch, geometry = _adventure.StarterTownTrainingPointerEvidence(id, point) });
                    lastPlayer = player.Position; lastCamera = camera.Position; lastPoint = point;
                    lastActor = player.GetInstanceId(); lastCameraInstance = camera.Instance;
                    lastViewEpoch = camera.Epoch; lastInputEpoch = _starterTrainingEpoch; lastRevision = movement.PositionRevision;
                }
                Check(samples.Count == 3, "training_pointer_three_stable_frames_" + id);
                Trace("training_stable_pointer_admission", new { target = id, samples });
            }
            // Target2 is visibly within the scene from the first approach,
            // but outside the NEW authoritative interaction radius.
            await WalkToTraining(new Vec3(64,0,78.8f));
            await Until(()=>CanSendStarterTraining(StarterTrainingOp.Attack),"training_range_probe_ready");
            await SettleTrainingPointer(2);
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
                    await SettleTrainingPointer(id);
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
            await CommitTask(273,true);await NoticeClearsOnActualLeave();await Close();
            await Until(()=>_starterTrainingState is {QuestCompleted:true} && _adventure.StarterTrainingActors.Count==0,"turnin_removes_all_training_posts");
            await Inventory();Check(State() is {Experience:390,Cash:700,Task3359:11,Level:1},"source273_exact80exp500cash_once");
            Check(!female || _adventure.Player?.ModelPath==AdventureAvatarAssets.FemaleModel,"female_original_ordinary_closure_restored_after_training");
            await Capture("training-source273-complete-original-bag");StarterTrainingObservedForQa=null;
        }
        await Close(); await WalkToNpc("martial-teacher"); await Talk("martial-teacher");
        Check(State() is { Experience:390, Cash:700, Task3359:11, Task3378:0, StarterTown.Adopted:false } &&
            TaskState(273).Completed && !TaskState(274).Accepted, "town_requires_real_completed273_without_seeded_state");
        string originalItems = JsonSerializer.Serialize(State().Items);
        CheckTownDialogue(MenuTask(274));
        await CommitTask(274, false);
        Check(State() is { Experience:390, Cash:700, Task3359:12, Task3378:0, StarterTown.TeacherVisited:false } &&
            State().StarterTown!.OmittedUnknownActionIds.SequenceEqual(new[] {7001,7002}) && UiNode<Button>("StarterTask_274").Disabled,
            "accept274_records_unknown_actions_and_cannot_finish_before_actual_teacher_event");
        await Capture("town274-teacher-other-original-menu");
        long beforeTeacherClose = State().Revision;
        var retiredTeacher = Callbacks(UiNode<Button>("StarterTeacherOther"));
        await TownPress("StarterDialogueClose");
        await Until(() => _starterStoryView == "" && !_ui.ModalOpen && _pendingStarterStory is null, "teacher_ui_close_retires_menu");
        foreach (var callback in retiredTeacher) callback.Call();
        Check(_pendingStarterStory is null && State().Revision == beforeTeacherClose && State().Task3378 == 0,
            "closed_teacher_callback_cannot_set3378");
        await Talk("martial-teacher");
        foreach (var callback in retiredTeacher) callback.Call();
        Check(_pendingStarterStory is null && State().Revision == beforeTeacherClose && !State().StarterTown!.TeacherVisited,
            "fresh_teacher_menu_rejects_retired_other_callback");
        await TownMutation("StarterTeacherOther", StarterStoryOp.TeacherOther,
            () => State() is { Task3378:1, StarterTown.TeacherVisited:true }, "teacher_other");
        Check(State() is { Experience:390, Cash:700 } && MenuTask(274).CanFinish,
            "actual_teacher_event_sets3378_without_tuition_or_early_reward");
        await CommitTask(274, true);
        Check(State() is { Experience:470, Cash:700, Task3378:0 }, "finish274_exact80exp_and3378_reset");
        foreach (var leg in new[] { (Id:275, Key:"restaurant", Spawn:24869u, Entry:1466u, Name:"酒楼老板", Exp:630L, Cash:750L),
            (Id:276, Key:"escort", Spawn:24873u, Entry:1462u, Name:"镖师", Exp:790L, Cash:800L) })
        {
            long experience = State().Experience, cash = State().Cash;
            await CommitTask(leg.Id, false);
            Check(State().Experience == experience && State().Cash == cash, "town_accept" + leg.Id + "_no_early_reward");
            await WalkToNpc(leg.Key);
            Trace("town_source_visual", _adventure.StarterTownVisualEvidence(leg.Key));
            await Capture("town-npc-" + leg.Key + "-original-model");
            await Talk(leg.Key);
            Check(_starterStoryReply!.Menu is { } menu && menu.SourceSpawnId == leg.Spawn && menu.SourceEntryId == leg.Entry && menu.NpcName == leg.Name,
                "town" + leg.Id + "_actual_source_role_identity");
            await CommitTask(leg.Id, true);
            Check(State().Experience == leg.Exp && State().Cash == leg.Cash, "town_finish" + leg.Id + "_exact160exp50cash");
        }
        await CommitTask(277, false); await WalkToNpc("yesou"); await Talk("yesou");
        Check(State().StarterTown!.Team is null && !TaskState(277).ObjectiveMet && UiNode<Button>("StarterTask_277").Disabled,
            "task277_requires_real_team_membership");
        await TownMutation("StarterTeamChange", StarterStoryOp.TeamCreate, () => State().StarterTown!.Team is not null, "team_first_create");
        var firstTeam = State().StarterTown!.Team!;
        Check(firstTeam.Members is { Count:1 } && firstTeam.LeaderId == characterId && firstTeam.LeaderGeneration == State().Generation &&
            firstTeam.Members[0].CharacterId == characterId && firstTeam.Members[0].Generation == State().Generation && MenuTask(277).CanFinish,
            "owned_one_person_team_satisfies277");
        CheckTownDialogue(MenuTask(277));
        long beforeBack = State().Revision;
        await TownPress("StarterTask_277");
        Check(_ui.StarterStoryTaskId == 277 && _ui.StarterStoryDialoguePage == 0, "task277_original_finish_page_opened");
        var retiredContinue = Callbacks(UiNode<Button>("StarterDialogueContinue"));
        await TownPress("StarterDialogueBack");
        Check(_ui.StarterStoryTaskId == 0 && UiNode<Button>("StarterTeamChange").TooltipText == "解散队伍（1人）",
            "Return_preserves_town_team_actions_and_current_membership");
        foreach (var callback in retiredContinue) callback.Call();
        Check(_pendingStarterStory is null && !TaskState(277).Completed && State().Revision == beforeBack,
            "Return_retired_dialogue_callback_cannot_finish277");
        await Capture("town277-return-preserves-team-menu");
        var retiredTeam = Callbacks(UiNode<Button>("StarterTeamChange"));
        await TownPress("StarterDialogueClose");
        await Until(() => _starterStoryView == "" && !_ui.ModalOpen && _pendingStarterStory is null, "town_ui_close_retires_menu");
        foreach (var callback in retiredTeam) callback.Call();
        Check(_pendingStarterStory is null && State().StarterTown!.Team!.TeamId == firstTeam.TeamId && State().Revision == beforeBack,
            "closed_team_callback_cannot_disband");
        int beforeTravel = movementRequests;
        await WalkToNpc("city-guard"); await WalkToNpc("yesou");
        foreach (var callback in retiredTeam) callback.Call();
        Check(_starterStoryView == "" && _pendingStarterStory is null && movementRequests > beforeTravel,
            "actual_source_click_movement_keeps_retired_town_actions_closed");
        await Talk("yesou");
        Check(State().StarterTown!.Team!.TeamId == firstTeam.TeamId && MenuTask(277).CanFinish && State() is { Experience:790, Cash:800 },
            "one_person_team_survives_real_walk_and_fresh_npc_context");
        await TownMutation("StarterTeamChange", StarterStoryOp.TeamDisband, () => State().StarterTown!.Team is null, "team_disband");
        Check(!TaskState(277).ObjectiveMet && UiNode<Button>("StarterTask_277").Disabled, "disband_removes277_finish_permission");
        await Capture("town277-disband-removes-finish");
        await TownMutation("StarterTeamChange", StarterStoryOp.TeamCreate, () => State().StarterTown!.Team is not null, "team_recreate");
        Check(State().StarterTown!.Team!.TeamId != firstTeam.TeamId && MenuTask(277).CanFinish, "recreate_uses_new_owned_team_identity");
        await CommitTask(277, true);
        Check(State() is { Experience:950, Cash:800, Task3359:15 }, "finish277_exact160exp_without_cash");
        await CommitTask(278, false);
        Check(State() is { Experience:950, Cash:800, Task3359:16, StarterTown.MainTaskNew16B:1 }, "accept278_original_counter_and_metric_without_reward");
        await WalkToNpc("storage");
        Trace("town_source_visual", _adventure.StarterTownVisualEvidence("storage"));
        await Capture("town-npc-storage-original-model"); await Talk("storage");
        Check(_starterStoryReply!.Menu is { SourceSpawnId:24881, SourceEntryId:2318, NpcName:"物品保管人" }, "task278_actual_original_storage_role_contact");
        await CommitTask(278, true);
        Check(State() is { Experience:1110, Cash:850, Task3359:16, Task3378:0, Level:1 } && State().Tasks.Where(task=>task.TaskId<=278).All(task => task.Completed && !task.Accepted),
            "ordinary261_to278_exact_source_rewards_and_completion");
        Check(JsonSerializer.Serialize(State().Items) == originalItems && State().InventoryVersion == 2,
            "town_preserves_all_four_original_owned_items_and_slot2_equipment");
        Check(replies.Count(reply => reply.Accepted && !reply.WasReplay && reply.RequestOpcode == StarterStoryOp.TeacherOther) == 1 &&
            replies.Count(reply => reply.Accepted && !reply.WasReplay && reply.RequestOpcode == StarterStoryOp.TeamCreate) == 2 &&
            replies.Count(reply => reply.Accepted && !reply.WasReplay && reply.RequestOpcode == StarterStoryOp.TeamDisband) == 1,
            "exactly_one_teacher_event_two_team_creates_one_disband");
        await Capture("town278-completed-original-dialogue");
        var retiredReloginTeam = Callbacks(UiNode<Button>("StarterTeamChange"));
        await Inventory();
        CheckStarterCashRow("completed278_cash850", 850);
        await Capture("completed278-visible-copper850-original-bag");
        Check(TransientNoticeVisible(), "real278_reward_notice_active_before_growth_or_disconnect");
        if (ordinaryGrowth)
        {
            await RunOrdinaryGrowthLiveAcceptance(output);
            Check(!TransientNoticeVisible(), "original278_notice_expires_normally_during_manual_growth");
            await Inventory();
        }
        if(noviceHunting)
        {
            await Close();await Talk("storage");await CommitTask(279,false);await Close();
            File.WriteAllText(Path.Combine(output,"rabbit-video-start"),"Real-time original rabbit combat; NEW fixed10/700ms, finite10/5tail policy");
            await Until(()=>_rabbitTrainingState is {Adopted:true}&&_adventure.NoviceHuntingActors.Count==10&&_pendingNoviceHunting is null,"rabbit10original_models_loaded");
            Check(_adventure.NoviceHuntingActors.Values.All(a=>a.ModelPath==NoviceHuntingAssets.Model&&a.TrainingClipTrackCount("idle")>0&&a.TrainingClipTrackCount("hurt")>0&&a.TrainingClipTrackCount("death")>0&&Math.Abs(a.TrainingClipLength("idle")-1)<.04&&Math.Abs(a.TrainingClipLength("hurt")-1)<.04&&Math.Abs(a.TrainingClipLength("death")-1)<.04),"source_white_rabbit_verified_closure_and_keyed_original_clips");
            for(int id=1;id<=10;id++)
            {
                var anchor=NoviceHuntingEnvelope.Anchors[id-1];
                CloseStarterStory(); await Until(()=>!_ui.ModalOpen&&_pendingStarterStory is null,"rabbit_walk_no_dialogue");
                MoveAdventure(anchor with{Z=anchor.Z+.6f});
                await Until(()=>_pendingAdventureMovement is null&&_adventureMovement is {Moving:false,Saved:true} m&&Vec3.Distance(m.Position,anchor)<1.4f,"rabbit_real_movement_contact",90);
                await Frames(8);
                for(int hit=1;hit<=5;hit++)
                {
                    await Until(()=>CanSendNoviceHunting(NoviceHuntingOp.Attack)&&_rabbitTrainingState!.NextAttackUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),"rabbit_cooldown_context_ready");
                    await Frames(3);var screen=_adventure.NoviceHuntingScreenPoint(id)??throw new InvalidOperationException("rabbit_screen");
                    Check(_adventure.TryNoviceHuntingTarget(screen,out int picked)&&picked==id,"rabbit_hitbox_identity_"+id);
                    if(id==1&&hit==1)
                    {
                        long heldRevision=_rabbitTrainingState!.Revision;var windowPoint=GetViewport().GetFinalTransform()*screen;
                        Input.ParseInputEvent(new InputEventMouseButton{Position=windowPoint,GlobalPosition=windowPoint,ButtonIndex=MouseButton.Left,Pressed=true});await Frame();
                        Input.ParseInputEvent(new InputEventMouseMotion{Position=windowPoint+new Vector2(24,0),GlobalPosition=windowPoint+new Vector2(24,0),Relative=new Vector2(24,0)});await Frames(2);
                        Input.ParseInputEvent(new InputEventMouseMotion{Position=windowPoint,GlobalPosition=windowPoint,Relative=new Vector2(-24,0)});await Frames(2);
                        Input.ParseInputEvent(new InputEventMouseButton{Position=windowPoint,GlobalPosition=windowPoint,ButtonIndex=MouseButton.Left,Pressed=false});await Frames(3);
                        Check(_pendingNoviceHunting is null&&_rabbitTrainingState.Revision==heldRevision&&_rabbitTrainingState.Targets.Single(t=>t.TargetId==id).Hp==50,"actual_rabbit24pixel_drag_return_never_attacks");
                    }
                    long rev=_rabbitTrainingState!.Revision;int effects=_adventure.NoviceHuntingHitEffects;
                    await MouseClick(screen);
                    await Until(()=>_pendingNoviceHunting is null&&_rabbitTrainingState!.Revision>rev&&_rabbitTrainingState.Targets.Single(t=>t.TargetId==id).Hp==50-hit*10,"rabbit_authoritative_hit");
                    Check(_adventure.NoviceHuntingHitEffects==effects+1&&_adventure.Player!.CurrentClip=="attack"&&_adventure.Player.TrainingPlaybackOwner=="novice-hunting","rabbit_original_attack_once");
                    var retainedActor=_adventure.Player;string retainedModel=retainedActor!.ModelPath;if(_starterTrainingState is {} old273)_adventure.ApplyStarterTraining(old273);
                    Check(ReferenceEquals(retainedActor,_adventure.Player)&&_adventure.Player!.ModelPath==retainedModel&&_adventure.Player.CurrentClip=="attack","completed273_refresh_preserves_current_rabbit_clip_and_model");
                    if(id==1&&hit==1){Check(_adventure.NoviceHuntingActors[id].CurrentClip=="hurt","rabbit_original_hurt_clip");await Capture("rabbit-original-hurt");}
                    if(hit==5){Check(_adventure.NoviceHuntingActors[id].CurrentClip=="death","rabbit_original_death_clip");if(id==1)await Capture("rabbit-original-committed-death");}
                }
                if(_rabbitTrainingState!.Targets.Single(t=>t.TargetId==id).LootAvailable)
                {
                    await Until(()=>CanSendNoviceHunting(NoviceHuntingOp.Pickup),"rabbit_pickup_ready");await Frames(3);
                    long rev=_rabbitTrainingState.Revision;
                    await MouseClick(_adventure.NoviceHuntingScreenPoint(id)!.Value);
                    await Until(()=>_pendingNoviceHunting is null&&_rabbitTrainingState!.Revision>rev&&_rabbitTrainingState.Targets.Single(t=>t.TargetId==id).PickedUp,"rabbit_actual_owned_pickup");
                }
            }
            await Inventory();Check(State().Items.Count(i=>i.Name=="兔尾")==5&&State().Experience==1130,"five_real_tail_instances20killEXP");await Capture("rabbit-five-owned-tails-original-bag");
            await PointerPress("StarterBagItem_"+State().Items.First(i=>i.Name=="兔尾").InstanceId);await Frames();
            var tailTip=CurrentTree(_ui).OfType<Jianxia2.Client.UI.SourcePrefabView>().Single(v=>v.IsVisibleInTree()&&v.Name.ToString().Contains("LegacyItemTips"));
            Check(tailTip.Component<Jianxia2.Client.UI.SourcePrefabImage>("$itemIcon") is {} tailIcon&&tailIcon.IsVisibleInTree()&&ReferenceEquals(tailIcon.Texture,Jianxia2.Client.UI.SourceIcons.Get("UI_Item:coll_002a0")),"original_tail_tooltip_icon_visible");await Capture("rabbit-tail-original-tooltip");
            await Close();await WalkToNpc("storage");await Talk("storage");await CommitTask(279,true);
            Check(State().Experience==1430&&State().Items.All(i=>i.Name!="兔尾"),"279consumes5tails_source300EXP");
            await CommitTask(280,false);await WalkToNpc("baixiaosheng");await Talk("baixiaosheng");await Capture("baixiaosheng-original-npc-dialogue");await CommitTask(280,true);string completed280Notice=_ui.AdventureNotice;RequestNoviceHuntingState();await Until(()=>_pendingNoviceHunting is null,"completed279_late_read_refresh");await Frames(3);Check(_ui.AdventureNotice==completed280Notice,"completed279_late_refresh_preserves280_notice");
            await CommitTask(281,false);await WalkToNpc("yesou");await Talk("yesou");await CommitTask(281,true);await CommitTask(282,false);
            Check(State() is {Experience:2430,Cash:900,Task3359:20}&&State().Items.Any(i=>i.Detail==96&&i.Particular==79),"281headgear282actual_food_required");
            await Capture("novice281-headgear282-crafting-dialogue");await Close();
            OpenStarterNpc("yesou");
            var closingPending=_pendingStarterStory??throw new InvalidOperationException("expected_pending_npc_read");
            var retiredReply=_starterStoryReply! with{RequestId=closingPending.Id,RequestOpcode=closingPending.Opcode};
            uint closingCharacter=_selected;long closingEpoch=_starterStoryEpoch;
            KeyPress(Key.Escape);await Frames(3);
            Check(_selected==closingCharacter&&_inAdventure&&_starterStoryEpoch>closingEpoch&&_pendingStarterStory is null&&_starterStoryView==""&&!_ui.ModalOpen,"single_escape_closes_pending_dialogue_without_logout");
            HandleStarterStoryPacket(new Packet(StarterStoryOp.Reply,WireJson.Encode(retiredReply)));await Frames(3);
            Check(_selected==closingCharacter&&_inAdventure&&_pendingStarterStory is null&&_starterStoryView==""&&!_ui.ModalOpen,"retired_dialogue_reply_cannot_reopen_after_escape");
            KeyPress(Key.F5);await Until(()=>_ui.OrdinarySkillsOpen,"282originalF5basic_page");Press("OrdinaryCombatLifeTab");await Until(()=>_ui.OrdinaryCraftingOpen&&CraftingFresh&&_pendingOrdinaryCrafting is null,"282originalF5production_ready");
            var craftPanel=UiNode<Jianxia2.Client.UI.SourcePrefabView>("UnityLegacySkillForm");var craftIcon=craftPanel.Component<Jianxia2.Client.UI.SourcePrefabImage>("$Scicon")!;float iconAlpha=craftIcon.SelfModulate.A*craftIcon.Tint.A;for(Node? at=craftIcon;at is not null;at=at.GetParent())if(at is CanvasItem canvas)iconAlpha*=canvas.Modulate.A;
            Check(craftIcon.IsVisibleInTree()&&iconAlpha>.1f&&craftIcon.Texture is AtlasTexture originalLoaf&&originalLoaf.GetSize()==new Vector2(80,80)&&originalLoaf.Region==new Rect2(1316,1798,70,76),"282original_loaf_icon_visible_in_tree80logical");
            await PointerPress("OrdinaryCraftingStart");await Until(()=>_ordinaryCraftingState?.Pending is not null&&_pendingOrdinaryCrafting is null,"282real_recipe1_started");await Capture("282-original-F5-production-progress");
            await Until(()=>_ordinaryCraftingState is {Pending:null,Stamina:98,LastReceipt.Status:"completed"},"282real_loaf_completed");await Close();await Inventory();
            Check(State().Items.Count(i=>i.Name=="窝头")==1,"282real_receipt_backed_loaf_in_bag");await Capture("282-crafted-loaf-original-bag");
            await PointerPress("StarterBagItem_"+State().Items.Single(i=>i.Name=="窝头").InstanceId);await Frames();
            var loafTip=CurrentTree(_ui).OfType<Jianxia2.Client.UI.SourcePrefabView>().Single(v=>v.IsVisibleInTree()&&v.Name.ToString().Contains("LegacyItemTips"));
            Check(loafTip.Component<Jianxia2.Client.UI.SourcePrefabImage>("$itemIcon") is {} loafIcon&&loafIcon.IsVisibleInTree()&&ReferenceEquals(loafIcon.Texture,Jianxia2.Client.UI.SourceIcons.Get("UI_Item:food_001a0")),"original_loaf_tooltip_icon_visible");await Capture("282-loaf-original-tooltip");
            await Close();await Talk("yesou");await CommitTask(282,true);Check(State() is {Experience:2930,Cash:900}&&State().Items.All(i=>i.Name!="窝头"),"282actual_consumption500EXP");await Capture("282-source-turnin-completed");
            File.WriteAllText(Path.Combine(output,"rabbit-video-stop"),"End real-time combat/pickup/quest/craft sequence");
            await Close();await Inventory();
            for(int target=2;target<=10;target++)
            {
                await Until(()=>_ui.OrdinaryGrowthCanUpgrade&&_pendingOrdinaryGrowth is null,"earned_growth_ready_"+target);
                var before=_ordinaryGrowthState!;await PointerPress("OrdinaryBagLevelUp");
                await Until(()=>_ordinaryGrowthState?.Level==target&&_pendingOrdinaryGrowth is null,"manual_purchase_"+target);
                Check(_ordinaryGrowthState!.Experience==before.Experience-before.NextCost,"actual_source_growth_cost_"+target);
                await Until(()=>_ordinaryGrowthState is {PendingTimer:false}&&_pendingOrdinaryGrowth is null,"source2024timer_"+target);
            }
            await Until(()=>State() is {Level:10,Experience:358,Cash:900}&&_ordinaryGrowthState is {Potential:28},"actual_manual10_358EXP28potential");await Capture("novice-manual10-original-bag358EXP28potential");
            await Close();await WalkToNpc("storage");await Inventory();
        }
        if (noviceHunting && OS.GetEnvironment("ORDINARY_STORAGE_LIVE") == "1") await RunOrdinaryStorageLiveSlice(Talk, Close, Inventory, Capture, Check, TownPress);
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
        Check(!TransientNoticeVisible() && _ui.AdventureNotice == "", "cold_host_disconnect_clears_active_adventure_notice");
        Check(_pendingStarterTraining is null && _starterTrainingState is null && _adventure.StarterTrainingActors.Count==0 && _pendingStarterStory is null && _starterStoryReply is null && _starterPressedNpc == "", "cold_disconnect_retires_story_session_generation_and_held_gesture");
        UiNode<LineEdit>("Username").Text = account; UiNode<LineEdit>("Password").Text = password; Press("LoginButton");
        await Until(() => _authenticated && _ui.Page == "characters" && _adventureCatalog is not null, "relogin_completed_story_account");
        Press("EnterSelectedCharacter");
        await Until(() => _inAdventure && _adventure.IsReady && _adventureWorld is not null && _adventureMovement is { Moving: false, Saved: true }, "reenter_completed_story", 90);
        await Inventory();
        Check(_selected == characterId && _adventureMovement!.Session != retiredMovementSession && Vec3.Distance(_adventureMovement.Position, savedPosition) < .0001f, "relogin_same_saved_character_new_movement_session");
        Check(WireJson.Encode(State()).SequenceEqual(WireJson.Encode(finalState)), "cold_relogin_retains_exact_town_tasks_rewards_team_and_equipment");
        CheckStarterCashRow("cold_relogin_cash", noviceHunting?900:850);
        Check(!TransientNoticeVisible(), "cold_relogin_does_not_inherit_old_reward_notice");
        await Capture("06-cold-relogin-persisted-town-chain");
        await Close(); await Talk("storage");
        long reloginRevision = State().Revision;
        foreach (var callback in retiredReloginTeam) callback.Call();
        Check(_pendingStarterStory is null && State().Revision == reloginRevision &&
            State().StarterTown!.Team!.TeamId == finalState.StarterTown!.Team!.TeamId,
            "cold_relogin_old_team_callback_cannot_mutate_new_authentication_or_npc_context");
        await Frames();
        Check(WireJson.Encode(State()).SequenceEqual(WireJson.Encode(finalState)), "cold_relogin_retired_callback_keeps_exact_saved_state");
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
        Check(!TransientNoticeVisible() && _ui.AdventureNotice == "", "final_logout_clears_adventure_notice");
        Check(replies.Count(r => r.Accepted && !r.WasReplay && r.RequestOpcode == StarterStoryOp.Accept) == (noviceHunting?20:16) &&
            replies.Count(r => r.Accepted && !r.WasReplay && r.RequestOpcode == StarterStoryOp.Finish) == (noviceHunting?20:16) &&
            replies.Count(r => r.Accepted && !r.WasReplay && r.RequestOpcode == StarterStoryOp.Equip) == 1, noviceHunting?"exactly_twenty_accepts_twenty_finishes_and_one_equip":"exactly_sixteen_accepts_sixteen_finishes_and_one_equip");
        StarterStoryObservedForQa = null; AdventureMoveRequestedForQa = null;
        Trace("completed", new { characterId, instance, finalState.Experience, finalState.Cash }); Report(true);
    }
}

using Godot;
using Jianxia2.Shared;
using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private Action<Exception>? _adventureLiveFailureWriter;
    internal void WriteAdventureLiveFailure(Exception error) => _adventureLiveFailureWriter?.Invoke(error);
    internal async Task RunAdventureLiveAcceptance()
    {
        var cases = new List<string>(); var captures = new List<object>();
        string output = OS.GetEnvironment("ADVENTURE_LIVE_QA_OUTPUT");
        if (output.Length == 0) throw new InvalidOperationException("explicit_output_required");
        Directory.CreateDirectory(output);
        var diagnostics = new List<object>();
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        object Point2(Vector2 p) => new { x = p.X, y = p.Y };
        object Transform(Transform2D t) => new { x = Point2(t.X), y = Point2(t.Y), origin = Point2(t.Origin) };
        object? SafeMovement() => _adventureMovement is not { } state ? null : new
        { state.PositionRevision, state.LastSequence, state.Position, state.Destination, state.Moving, state.Saved, state.Code, state.XQ16, state.YQ16 };
        void Trace(string stage, object? detail = null)
        {
            diagnostics.Add(new { stage, detail, movement = SafeMovement(), frame = Engine.GetProcessFrames() });
            File.WriteAllText(Path.Combine(output, "movement-diagnostics.json"), JsonSerializer.Serialize(diagnostics, jsonOptions));
        }
        _adventureLiveFailureWriter = error =>
        {
            Trace("failure", new { kind = error.GetType().Name, check = error.Message });
            File.WriteAllText(Path.Combine(output, "adventure-live-report.json"), JsonSerializer.Serialize(new
            { success = false, errorType = error.GetType().Name, failedCheck = error.Message, cases, captures,
                limits = "Partial rendered production-host run. No full-flow pass is claimed." }, jsonOptions));
        };
        bool traceInput = false;
        int moveRequestCount = 0;
        Vector2? receivedClickPosition = null;
        Vec3? actualClickRequest = null;
        AdventureMovementState? previousMovement = null;
        var probe = new Jianxia2.Client.QA.AdventureLiveInputProbe
        {
            InputObserved = input =>
            {
                if (!traceInput || input is not InputEventMouseButton { ButtonIndex: MouseButton.Left } mouse) return;
                if (!mouse.Pressed) receivedClickPosition = mouse.Position;
                bool picked = _adventure.TryDestination(mouse.Position, out var target);
                Trace("received_viewport_mouse", new { mouse.Pressed, position = Point2(mouse.Position), globalPosition = Point2(mouse.GlobalPosition), picked, target });
            },
            FrameObserved = () =>
            {
                if (!traceInput || _adventureMovement is null || _adventureMovement == previousMovement) return;
                previousMovement = _adventureMovement; Trace("server_movement_observed");
            }
        };
        AddChild(probe);
        AdventureMoveRequestedForQa = request =>
        {
            moveRequestCount++;
            if (traceInput)
            {
                actualClickRequest = new((float)request.TargetX, 0, (float)request.TargetZ);
                Trace("actual_move_request", new { request.TargetX, request.TargetZ, request.Sequence, request.CharacterId, request.CharacterGeneration });
            }
        };
        void Check(bool ok, string name) { if (!ok) throw new InvalidOperationException(name); cases.Add(name); GD.Print("PASS ADVENTURE_LIVE " + name); }
        async Task Frame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        async Task Seconds(double seconds)
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            do { await Frame(); } while (clock.Elapsed.TotalSeconds < seconds);
        }
        async Task Until(Func<bool> predicate, string stage, double seconds = 45)
        {
            var deadline = DateTime.UtcNow.AddSeconds(seconds);
            while (!predicate()) { if (DateTime.UtcNow >= deadline) throw new TimeoutException(stage); await Frame(); }
        }
        async Task Capture(string name)
        {
            var concealedPasswords = _ui.FindChildren("*", "LineEdit", true, false).OfType<LineEdit>()
                .Where(field => field.Secret && field.IsVisibleInTree()).ToArray();
            foreach (var field in concealedPasswords) field.Visible = false;
            try
            {
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                using var pixels = GetViewport().GetTexture().GetImage();
                var colors = new HashSet<uint>();
                for (int y = 0; y < pixels.GetHeight(); y += 6) for (int x = 0; x < pixels.GetWidth(); x += 6) colors.Add(pixels.GetPixel(x, y).ToRgba32());
                Check(colors.Count > 64, name + "_real_rendered_pixels");
                Check(pixels.SavePng(Path.Combine(output, name + ".png")) == Error.Ok, name + "_capture_saved");
                captures.Add(new { name, colors = colors.Count, pixelSha256 = Convert.ToHexString(SHA256.HashData(pixels.GetData())).ToLowerInvariant() });
            }
            finally
            {
                foreach (var field in concealedPasswords) if (GodotObject.IsInstanceValid(field)) field.Visible = true;
            }
        }
        T UiNode<T>(string name) where T : Node => _ui.FindChild(name, true, false) as T ?? throw new InvalidOperationException("missing_ui_" + name);
        void Press(string name) { var button = UiNode<Button>(name); if (button.Disabled) throw new InvalidOperationException("disabled_ui_" + name); button.EmitSignal(Button.SignalName.Pressed); }
        void KeyEvent(Key key, bool pressed) => Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = key, Keycode = key, Pressed = pressed });
        async Task CheckIgnoredMovementKey(Key key)
        {
            GetViewport().GuiReleaseFocus();
            Check(_adventure.IsReady && _ui.Page == "adventure" && !_ui.ModalOpen && !_ui.TextFocused && GetWindow().HasFocus() &&
                _connection.Connected && CanSendAdventureMovement(AdventureMovementOp.Move), key + "_movement_input_gates_open");
            var before = _adventureMovement!;
            int requestsBefore = moveRequestCount;
            long sequenceBefore = _adventureSequence;
            Check(!before.Moving && before.Saved && _pendingAdventureMovement is null, key + "_starts_saved_and_stopped");
            var clock = System.Diagnostics.Stopwatch.StartNew();
            int heldFrames = 0;
            bool physicalHeld = true, gatesOpen = true, unchangedDuringHold = true;
            KeyEvent(key, true);
            try
            {
                do
                {
                    await Frame(); heldFrames++;
                    physicalHeld &= Input.IsPhysicalKeyPressed(key);
                    gatesOpen &= GetWindow().HasFocus() && _adventure.IsReady && _ui.Page == "adventure" && !_ui.ModalOpen && !_ui.TextFocused &&
                        _connection.Connected && CanSendAdventureMovement(AdventureMovementOp.Move);
                    unchangedDuringHold &= _adventureMovement is { Moving: false, Saved: true } current &&
                        current.Position == before.Position && current.Destination == before.Destination &&
                        current.PositionRevision == before.PositionRevision && current.LastSequence == before.LastSequence &&
                        moveRequestCount == requestsBefore && _adventureSequence == sequenceBefore && _pendingAdventureMovement is null;
                } while (clock.Elapsed.TotalSeconds < .45 || heldFrames < 3);
            }
            finally { KeyEvent(key, false); }
            double heldSeconds = clock.Elapsed.TotalSeconds;
            Check(physicalHeld && heldFrames >= 3 && heldSeconds >= .45, key + "_physical_key_held_past_former_throttle");
            Check(gatesOpen, key + "_ready_focused_and_unblocked_throughout_hold");
            Check(unchangedDuringHold, key + "_no_move_request_position_or_revision_change_while_held");
            await Seconds(.2);
            Check(!Input.IsPhysicalKeyPressed(key), key + "_physical_key_released");
            Check(moveRequestCount == requestsBefore && _adventureSequence == sequenceBefore && _pendingAdventureMovement is null,
                key + "_release_sends_no_movement_request");
            Check(_adventureMovement is { Moving: false, Saved: true } after && after.Position == before.Position &&
                after.Destination == before.Destination && after.PositionRevision == before.PositionRevision && after.LastSequence == before.LastSequence,
                key + "_release_keeps_position_revision_and_stopped_state");
            Trace("ignored_directional_key", new { key = key.ToString(), heldFrames, heldSeconds,
                physicalHeld, gatesOpen, moveRequests = moveRequestCount - requestsBefore });
        }
        string account = "adventure" + Guid.NewGuid().ToString("N")[..12];
        string password = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(20));
        string character = "泉州侠客" + Guid.NewGuid().ToString("N")[..8];
        int RegistryCount() => ((System.Collections.IDictionary)(typeof(Jianxia2.Client.World.SourceRenderOrder).GetField("Entries", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!.GetValue(null)!)).Count;
        int baselineRegistry = RegistryCount();
        Check(DisplayServer.GetName() != "headless", "actual_rendering_required");
        await Capture("01-original-login");
        Press("RegisterButton");
        UiNode<LineEdit>("RegistrationUsername").Text = account; UiNode<LineEdit>("RegistrationPassword").Text = password; Press("RegisterConfirmButton");
        await Until(() => _authenticated && _adventureCatalog is { CanCreate: true } && _ui.FindChild("CreateCharacterButton", true, false) is Button, "empty_account_creation_catalog");
        Check(_selected == 0 && _adventureCatalog!.OwnedCharacters == 0, "registered_empty_account_catalog");
        await Capture("02-original-creator");
        UiNode<LineEdit>("CharacterName").Text = character; Press("CreateCharacterButton");
        await Until(() => _pendingAdventureCreate is null && _ui.FindChild("EnterSelectedCharacter", true, false) is Button { Disabled: false }, "persisted_creation_result");
        Check(_adventureCreationIntent is null, "saved_creation_result_received");
        await Capture("03-original-selector");
        Press("EnterSelectedCharacter");
        await Until(() => _inAdventure && _adventure.IsReady && _adventureWorld is not null, "original_quanzhou_loaded", 90);
        Check(_cachedBusinessState?.Adventure is { AppearanceId: 1011, Gender: "male", Sect: 0, Route: 0 }, "server_new_player_without_school");
        Check(_adventure.Map?.MapId == 10025 && _adventure.Player?.SourceMeshCount == 4, "original_map_and_four_part_player");
        Check(_adventureWorld!.Npcs.Count == 5, "five_actual_world_npcs");
        await Capture("04-original-quanzhou-idle");
        Vec3 start = _adventureMovement!.Position;
        var candidate = new[] { new Vec3(start.X + 2, 0, start.Z), new Vec3(start.X - 2, 0, start.Z), new Vec3(start.X, 0, start.Z + 2), new Vec3(start.X, 0, start.Z - 2) }
            .First(p => _adventure.Map!.IsWalkableSegment(new(start.X, start.Z), new(p.X, p.Z)));
        Vector2 screen = _adventure.ScreenPoint(candidate) ?? throw new InvalidOperationException("destination_projection");
        traceInput = true;
        bool roundTrip = _adventure.TryDestination(screen, out var pickedDirectly);
        // ParseInputEvent accepts the containing window's input coordinates;
        // Godot applies the inverse embedder transform before _Input. Do not
        // send an already-local camera coordinate through that transform twice.
        Vector2 windowInput = GetViewport().GetFinalTransform() * screen;
        Trace("planned_click", new
        {
            start, candidate, viewportScreen = Point2(screen), injectedWindowPosition = Point2(windowInput), directPick = pickedDirectly, roundTrip,
            directError = Vec3.Distance(candidate, pickedDirectly), renderGround = _adventure.Map!.RenderActorPosition(candidate).Y,
            windowSize = new { x = GetWindow().Size.X, y = GetWindow().Size.Y },
            viewportSize = Point2(GetViewport().GetVisibleRect().Size),
            screenTransform = Transform(GetViewport().GetScreenTransform()), finalTransform = Transform(GetViewport().GetFinalTransform()),
            injection = "Input.ParseInputEvent with viewport-to-embedder transformed window coordinates"
        });
        Check(roundTrip && Vec3.Distance(candidate, pickedDirectly) < .01f, "camera_ground_round_trip_within_original_tolerance");
        Check(!Jianxia2.Client.World.SourceClickGesture.IsPointerOverGui(GetViewport(), screen), "ground_click_outside_original_ui");
        Input.ParseInputEvent(new InputEventMouseButton { Position = windowInput, GlobalPosition = windowInput, ButtonIndex = MouseButton.Left, Pressed = true }); await Frame();
        Input.ParseInputEvent(new InputEventMouseButton { Position = windowInput, GlobalPosition = windowInput, ButtonIndex = MouseButton.Left, Pressed = false });
        await Until(() => _adventureMovement is { Moving: true } && Vec3.Distance(start, _adventureMovement.Position) > .1f, "mouse_target_server_tick");
        Trace("accepted_click_in_motion", new { candidate, serverDestination = _adventureMovement!.Destination, destinationError = Vec3.Distance(candidate, _adventureMovement.Destination) });
        Check(receivedClickPosition is { } received && received.DistanceTo(screen) < .01f, "injected_window_click_received_in_expected_viewport_domain");
        Check(actualClickRequest is { } requested && Vec3.Distance(requested, candidate) < .01f, "actual_click_request_matches_original_candidate_tolerance");
        Check(actualClickRequest is { } sent && Vec3.Distance(sent, _adventureMovement.Destination) < .0001f, "server_destination_matches_actual_click_request");
        Check(Vec3.Distance(start, _adventureMovement!.Position) < 2, "mouse_destination_did_not_teleport");
        await Until(() => _adventure.Player?.CurrentClip == "run", "server_run_clip"); await Capture("05-original-player-running");
        await Until(() => _adventureMovement is { Moving: false, Saved: true }, "click_arrival_saved");
        Trace("stopped_after_click", new { candidate, actualFinal = _adventureMovement!.Position, finalError = Vec3.Distance(_adventureMovement.Position, candidate), _adventureMovement.Code });
        Check(Vec3.Distance(_adventureMovement!.Position, candidate) < .01f, "server_arrived_at_click_destination");
        traceInput = false;
        await Until(() => _pendingAdventureMovement is null, "click_reply_settled_before_key_negatives");
        foreach (var key in new[] { Key.W, Key.A, Key.S, Key.D, Key.Up, Key.Left, Key.Down, Key.Right })
            await CheckIgnoredMovementKey(key);

        // A second actual ground click starts a route; Space must stop that route
        // before arrival without relying on the removed directional-key branch.
        Vec3 beforeStopClick = _adventureMovement!.Position;
        Vector2 stopScreen = _adventure.ScreenPoint(start) ?? throw new InvalidOperationException("stop_destination_projection");
        Check(_adventure.TryDestination(stopScreen, out var stopPicked) && Vec3.Distance(stopPicked, start) < .01f,
            "stop_click_camera_ground_round_trip_within_original_tolerance");
        Check(!Jianxia2.Client.World.SourceClickGesture.IsPointerOverGui(GetViewport(), stopScreen), "stop_ground_click_outside_original_ui");
        Vector2 stopWindowInput = GetViewport().GetFinalTransform() * stopScreen;
        actualClickRequest = null; traceInput = true;
        Input.ParseInputEvent(new InputEventMouseButton { Position = stopWindowInput, GlobalPosition = stopWindowInput, ButtonIndex = MouseButton.Left, Pressed = true }); await Frame();
        Input.ParseInputEvent(new InputEventMouseButton { Position = stopWindowInput, GlobalPosition = stopWindowInput, ButtonIndex = MouseButton.Left, Pressed = false });
        await Until(() => _adventureMovement is { Moving: true } && Vec3.Distance(beforeStopClick, _adventureMovement.Position) > .1f, "second_click_server_tick_before_space_stop");
        Check(actualClickRequest is { } stopRequest && Vec3.Distance(stopRequest, start) < .01f &&
            Vec3.Distance(stopRequest, _adventureMovement!.Destination) < .0001f, "space_stop_route_uses_actual_click_destination");
        long beforeStopSequence = _adventureMovement!.LastSequence;
        KeyEvent(Key.Space, true); KeyEvent(Key.Space, false);
        await Until(() => _adventureMovement is { Moving: false, Saved: true } &&
            _adventureMovement.LastSequence > beforeStopSequence && _pendingAdventureMovement is null, "space_stops_server_route");
        Check(Vec3.Distance(_adventureMovement!.Position, start) > .1f, "space_stopped_before_click_arrival");
        Check(_adventureMovement.Destination == _adventureMovement.Position, "space_clears_pending_destination");
        var manuallyStopped = _adventureMovement;
        await Seconds(.45);
        Check(_adventureMovement is { Moving: false, Saved: true } && _adventureMovement.Position == manuallyStopped.Position &&
            _adventureMovement.PositionRevision == manuallyStopped.PositionRevision, "manual_stop_keeps_position_revision_without_latent_route");
        traceInput = false;
        Vec3 saved = _adventureMovement!.Position; uint id = _selected; string retiredSession = _adventureMovement.Session;
        await Capture("06-original-player-stopped");
        KeyEvent(Key.Escape, true); KeyEvent(Key.Escape, false);
        await Until(() => _selected == 0 && _ui.Page == "characters" && !_leaving, "back_retired_world");
        Check(!_adventure.IsReady && _adventure.ActiveLoads == 0 && _adventure.CreatedScenes == _adventure.ReleasedScenes, "back_releases_scene_ownership");
        Check(RegistryCount() == baselineRegistry, "back_clears_static_renderer_registry");
        bool heldBeforeBuild = false;
        _adventure.BeforeBuild = stop => { heldBeforeBuild = true; return Task.Delay(Timeout.Infinite, stop); };
        Press("EnterSelectedCharacter"); await Until(() => heldBeforeBuild, "interruptible_actual_asset_load");
        Logout(); await Until(() => _ui.Page == "login" && !_logoutPending && _adventure.ActiveLoads == 0, "logout_cancels_active_load");
        Check(!_adventure.IsReady && RegistryCount() == baselineRegistry, "cancelled_load_never_publishes_scene");
        _adventure.BeforeBuild = null;
        UiNode<LineEdit>("Username").Text = account; UiNode<LineEdit>("Password").Text = password; Press("LoginButton");
        await Until(() => _authenticated && _ui.Page == "characters" && _adventureCatalog is not null, "relogin_same_account");
        Press("EnterSelectedCharacter"); await Until(() => _inAdventure && _adventure.IsReady && _adventureWorld is not null, "reenter_saved_world", 90);
        Check(_selected == id && Vec3.Distance(_adventureMovement!.Position, saved) < .0001f, "same_persisted_character_position");
        Check(_adventureMovement.Session != retiredSession && !_adventureMovement.Moving, "relogin_new_session_no_latent_path");
        await Capture("07-persisted-quanzhou-relogin");
        Logout(); await Until(() => _ui.Page == "login" && !_logoutPending, "final_logout");
        AdventureMoveRequestedForQa = null; probe.QueueFree();
        File.WriteAllText(Path.Combine(output, "adventure-live-report.json"), JsonSerializer.Serialize(new
        { success = true, engine = Engine.GetVersionInfo()["string"].AsString(), display = DisplayServer.GetName(), account, characterId = id, cases, captures,
            limits = "Original UI and production TCP tested by scripted engine input. No human mouse test, original GS movement equivalence, NPC quest interaction, school membership or combat claim." }, new JsonSerializerOptions { WriteIndented = true }));
    }
}

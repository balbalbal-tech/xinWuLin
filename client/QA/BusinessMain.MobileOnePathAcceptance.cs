using Godot;
using Jianxia2.Client.QA;
using Jianxia2.Client.World;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using System.Security.Cryptography;
using RandomNumberGenerator = System.Security.Cryptography.RandomNumberGenerator;
using System.Text.Json;
using Environment = System.Environment;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    internal async Task RunMobileOnePathLiveAcceptance(MobileBootstrapAcceptanceRelay relay, string output)
    {
        var passed = new List<string>(); var events = new List<object>(); string stage = "start"; bool success = false; string? failure = null;
        void Check(bool ok, string name)
        { stage = name; if (!ok) throw new InvalidOperationException(name); passed.Add(name); GD.Print("PASS MOBILE_ONE_PATH_LIVE " + name); }
        async Task Frame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        async Task Until(Func<bool> condition, string name, double seconds = 90)
        {
            stage = name; long deadline = Environment.TickCount64 + (long)(seconds * 1000);
            while (!condition())
            {
                if (relay.Failed || Environment.TickCount64 >= deadline || _mobile?.Phase == MobileBootstrapPhase.Failed) throw new TimeoutException(name);
                await Frame();
            }
        }
        async Task Frames(int n) { for (int i = 0; i < n; i++) await Frame(); }
        T Ui<T>(string name) where T : Node => _ui.FindChild(name, true, false) as T ?? throw new InvalidOperationException("qa_ui_node_missing");
        void Press(string name) { var b = Ui<Button>(name); if (b.Disabled) throw new InvalidOperationException("qa_button_disabled"); b.EmitSignal(Button.SignalName.Pressed); }
        int Sent(ushort opcode) => relay.Trace.Count(x => x.Direction == "client_to_host" && x.Opcode == opcode);
        Vector2? receivedPress = null;
        var inputProbe = new MobileOnePathInputProbe(); AddChild(inputProbe);
        inputProbe.Observed = (route, mouse) =>
        {
            if (mouse.Pressed && route == "unhandled") receivedPress = mouse.Position;
            bool hasPick = _adventure.TryMobileDestination(mouse.Position, out var pick);
            events.Add(new { label = "input_route", route, mouse.Pressed, position = new[] { mouse.Position.X, mouse.Position.Y },
                modal = _ui.ModalOpen, phase = _mobile?.Phase.ToString(), ready = _mobile?.OnePath?.CanClick,
                heroReady = _adventure.HeroReady, hasPick, pick });
        };
        async Task Click(Vector2 p)
        {
            GetViewport().GuiReleaseFocus();
            // ParseInputEvent takes window coordinates, not Camera.UnprojectPosition's viewport coordinates.
            Vector2 window = GetViewport().GetFinalTransform() * p;
            events.Add(new { label = "inject_click", viewportPosition = new[] { p.X, p.Y }, windowPosition = new[] { window.X, window.Y },
                viewportSize = new[] { GetViewport().GetVisibleRect().Size.X, GetViewport().GetVisibleRect().Size.Y },
                windowSize = new[] { GetWindow().Size.X, GetWindow().Size.Y },
                finalTransform = GetViewport().GetFinalTransform().ToString(), screenTransform = GetViewport().GetScreenTransform().ToString(),
                modal = _ui.ModalOpen, guiHit = SourceClickGesture.IsPointerOverGui(GetViewport(), p), canClick = _mobile?.OnePath?.CanClick });
            Input.ParseInputEvent(new InputEventMouseMotion { Position = window, GlobalPosition = window });
            Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, ButtonMask = MouseButtonMask.Left, Position = window, GlobalPosition = window, Pressed = true });
            await Frame();
            Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Position = window, GlobalPosition = window, Pressed = false });
            await Frame();
        }
        try
        {
            Check(MobileBootstrapEnabled && _mobileOnePathEnabled && !LegacyGameplayEnabled && _station is null, "actual_businessmain_metric_optin");
            Press("RegisterButton");
            Ui<LineEdit>("RegistrationUsername").Text = "motionqa" + Guid.NewGuid().ToString("N")[..12];
            Ui<LineEdit>("RegistrationPassword").Text = Convert.ToHexString(RandomNumberGenerator.GetBytes(20));
            Press("RegisterConfirmButton");
            await Until(() => _authenticated && _mobileCatalog is { CanCreate: true } && _ui.FindChild("CreateCharacterButton", true, false) is Button, "real_register_catalog");
            Ui<LineEdit>("CharacterName").Text = "行走验证" + Guid.NewGuid().ToString("N")[..8]; Press("CreateCharacterButton");
            await Until(() => _ui.FindChild("EnterSelectedCharacter", true, false) is Button { Disabled: false }, "real_character_created");
            Press("EnterSelectedCharacter");
            await Until(() => _adventure.HeroReady && _mobile?.OnePath is { CanClick: true }, "real_model_and_speed57_ready");
            await Until(() => _adventure.MobileNpcStatus == "rendered", "real_source_npc_sample_ready");
            var owner = _mobile!; var motion = owner.OnePath!; var hero = _adventure.Player!; var connection = owner.Connection;
            var origin = motion.Motion.Position; int meshes = hero.SourceMeshCount; long creates = owner.CreateCount; int scenes = _adventure.CreatedScenes;
            Check(owner.EnableOnePath && owner.RequireGodotPresentation && ReferenceEquals(_connection, connection) && _pending.Count == 0 && _keepalive.SentCount == 0,
                "one_facade_connection_writer_owner");
            Check(hero.NativePresentation && meshes > 0 && hero.ModelPath == "res://assets/characters/player_unity_1011.gltf" && _adventure.Map?.MapId == 10025,
                "actual_map_and_hero_art_loaded");
            await Until(() => Sent(57) == 1, "exact_speed_ack_sent");
            Check(Sent(45) == 1 && Sent(47) == 0 && Sent(49) == 0, "no_movement_before_real_click");
            var nav = MobileOnePathState.LoadNavigation(ProjectSettings.GlobalizePath("res://assets/maps/10025_quanzhou/navigation.json.gz"));
            Vector2? screen = null; Vec3 requested = default;
            foreach (var offset in new[] { new Vec3(1.5f, 0, 0), new Vec3(-1.5f, 0, 0), new Vec3(0, 0, 1.5f), new Vec3(0, 0, -1.5f) })
            {
                var candidate = new Vec3(origin.X + offset.X, 0, origin.Z + offset.Z);
                if (!nav.ContainsSegment(new(origin.X, 0, origin.Z), candidate) || _adventure.ScreenPoint(candidate) is not { } at ||
                    !GetViewport().GetVisibleRect().HasPoint(at) || SourceClickGesture.IsPointerOverGui(GetViewport(), at) ||
                    !_adventure.TryMobileDestination(at, out var actual) || !nav.ContainsSegment(new(origin.X, 0, origin.Z), actual)) continue;
                screen = at; requested = actual; break;
            }
            Check(screen.HasValue, "real_scene_clear_click_available");
            var clickAt = screen ?? throw new InvalidOperationException("missing_click");
            Check(!_ui.ModalOpen && GetViewport().GetVisibleRect().HasPoint(clickAt) && !SourceClickGesture.IsPointerOverGui(GetViewport(), clickAt), "click_is_visible_unobstructed_ground");
            relay.HoldNext(49); await Click(clickAt);
            await Until(() => Sent(47) == 1 && motion.Used, "actual_ground_input_emits_one47", 15);
            Check(receivedPress is { } received && received.DistanceTo(clickAt) < .01f, "window_input_reaches_expected_viewport_unhandled_position");
            await Until(() => motion.Motion.Position != origin, "local_prediction_moves_before_terminal49");
            Check(!motion.Finished && !motion.CanClick && ReferenceEquals(hero, _adventure.Player), "prediction_is_not_durable_completion");
            events.Add(new { label = "prediction", origin, requested, predicted = motion.Motion.Position, renderedX = hero.Position.X, renderedZ = hero.Position.Z });
            await Click(clickAt); await Frames(3); Check(Sent(47) == 1, "overlap_click_no_second47");
            await Until(() => relay.Held, "real_host_terminal49_observed", 20);
            Check(!motion.Finished, "held_terminal_not_locally_fabricated"); relay.ReleaseHeld();
            await Until(() => motion.Finished, "actual_authoritative_terminal49_consumed"); await Frames(3);
            var final = motion.Motion.Position;
            Check(Math.Sqrt(Math.Pow(final.X - requested.X, 2) + Math.Pow(final.Z - requested.Z, 2)) < .006 && !motion.Motion.Moving,
                "terminal_actual_position_at_target");
            Check(Math.Abs(hero.Position.X - final.X) < .006 && Math.Abs(hero.Position.Z + final.Z) < .006, "one_renderer_z_reflection");
            Check(ReferenceEquals(hero, _adventure.Player) && hero.SourceMeshCount == meshes && owner.CreateCount == creates && _adventure.CreatedScenes == scenes,
                "motion_does_not_reload_hero_art_or_scene");
            await Click(clickAt); await Frames(3);
            Check(Sent(47) == 1 && Sent(57) == 1 && Sent(49) == 0 && Sent(48) == 0 && Sent(54) == 0, "onepath_no_echo_no_proof_no_next_click");
            var trace = relay.Trace;
            Check(trace.Single(x => x.Direction == "client_to_host" && x.Opcode == 57).Sequence < trace.Single(x => x.Direction == "client_to_host" && x.Opcode == 47).Sequence,
                "same_writer57_precedes47");
            Check(trace.Count(x => x.Direction == "host_to_client" && x.Opcode == 49 && x.PayloadBytes == 36) == 1, "one_actual36byte_terminal49");
            Check(!_inAdventure && _adventureWorld is null && _adventureMovement is null && ReferenceEquals(connection, owner.Connection), "legacy_authority_never_created");
            events.Add(new { label = "terminal", final, heroGuid = owner.HeroGuid.Raw, epoch = motion.Settings!.SpeedEpoch, creates, meshes, scenes });
            GetViewport().GuiReleaseFocus(); Input.ParseInputEvent(new InputEventKey { Keycode = Key.Escape, PhysicalKeycode = Key.Escape, Pressed = true });
            await Frame(); Input.ParseInputEvent(new InputEventKey { Keycode = Key.Escape, PhysicalKeycode = Key.Escape, Pressed = false });
            await Until(() => _ui.Page == "characters" && !_leaving && _adventure.ActiveLoads == 0, "actual_escape_leaves_scope");
            Check(_adventure.CreatedScenes == _adventure.ReleasedScenes && _adventure.MobileActorCount == 0 && owner.OnePath is null && !motion.Ready,
                "exit_retires_motion_scene_actor_ownership");
            long retiredScope = owner.ScopeEpoch; Check(!owner.RequestOnePath(new(requested.X, 0, requested.Z)) && !owner.RequestOnePathStop(), "retired_movement_callbacks_cannot_send");
            Logout(); await Until(() => _mobile is null && _ui.Page == "login", "actual_logout_disconnects");
            Check(!connection.Connected && !owner.CompleteMapLoad(retiredScope) && Sent(47) == 1 && Sent(49) == 0, "no_old_writer_after_disposal");
            success = true;
        }
        catch (Exception error) { failure = error.GetType().Name; throw; }
        finally
        {
            inputProbe.Observed = null; inputProbe.QueueFree();
            relay.ReleaseHeld();
            File.WriteAllText(Path.Combine(output, "mobile-one-path-live-report.json"), JsonSerializer.Serialize(new {
                status = success ? "PASS" : "FAIL", kind = DisplayServer.GetName() == "headless" ? "HEADLESS_ENGINE_ONE_PATH_FLOW" : "GRAPHICAL_ENGINE_ONE_PATH_FLOW",
                tests = passed.Count, passed, failedStage = success ? null : stage, failureKind = failure, events, trace = relay.Trace,
                actualBusinessMain = true, actualHostConnection = true, visualAcceptance = false, videoRequested = false
            }, new JsonSerializerOptions { WriteIndented = true }));
        }
    }
}

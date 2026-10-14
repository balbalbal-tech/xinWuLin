using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.QA;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System.Security.Cryptography;
using System.Text.Json;
using Environment = System.Environment;
using FileAccess = System.IO.FileAccess;
using RandomNumberGenerator = System.Security.Cryptography.RandomNumberGenerator;

namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    internal static BusinessMain CreateMobileBootstrapAcceptance(int port)
    {
        var main = new BusinessMain { WorldProfileOverride = BusinessWorldProfile.MobileDecompressedBootstrapV1 };
        main._port = port; return main;
    }
    internal async Task RunMobileBootstrapLiveAcceptance(MobileBootstrapAcceptanceRelay relay, string output, string? hostControl)
    {
        var passed = new List<string>(); var events = new List<object>(); var captures = new List<object>();
        string stage = "profile"; bool success = false; string? failureKind = null;
        bool graphical = DisplayServer.GetName() != "headless";
        bool hostSamplingChecked = false, explicit83Checked = false;
        int hostCommandSequence = 1;
        if (hostControl is not null)
        {
            if (!Path.IsPathRooted(hostControl)) throw new InvalidOperationException("absolute_qa_host_control_required");
            using var ownerDocument = JsonDocument.Parse(File.ReadAllText(Path.Combine(hostControl, "owner.json")));
            if (ownerDocument.RootElement.GetProperty("schema").GetString() != "mobile-bootstrap-qa-owned-output-v1")
                throw new InvalidOperationException("qa_host_control_owner_mismatch");
        }
        var options = new JsonSerializerOptions { WriteIndented = true };
        void Check(bool condition, string label)
        {
            stage = label; if (!condition) throw new InvalidOperationException(label);
            passed.Add(label); events.Add(new { label, frame = Engine.GetProcessFrames(), milliseconds = Environment.TickCount64 });
            GD.Print("PASS MOBILE_BOOTSTRAP_LIVE " + label);
        }
        async Task Frame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        async Task Until(Func<bool> condition, string name, double seconds = 90)
        {
            stage = name; long deadline = Environment.TickCount64 + (long)(seconds * 1000);
            while (!condition())
            {
                if (relay.Failed || Environment.TickCount64 >= deadline) throw new TimeoutException(name);
                await Frame();
            }
        }
        async Task Frames(int count) { for (int i = 0; i < count; i++) await Frame(); }
        T UiNode<T>(string name) where T : Node => _ui.FindChild(name, true, false) as T ?? throw new InvalidOperationException("qa_ui_node_missing");
        void Press(string name)
        {
            var button = UiNode<Button>(name); if (button.Disabled) throw new InvalidOperationException("qa_ui_button_disabled");
            button.EmitSignal(Button.SignalName.Pressed);
        }
        int Outgoing45() => relay.Trace.Count(f => f.Direction == "client_to_host" && f.Opcode == 45);
        void Escape() => Input.ParseInputEvent(new InputEventKey { Keycode = Key.Escape, PhysicalKeycode = Key.Escape, Pressed = true });
        async Task HostCommand(string action, int milliseconds = 0)
        {
            string directory = hostControl ?? throw new InvalidOperationException("qa_host_control_missing");
            string name = hostCommandSequence.ToString("D6", System.Globalization.CultureInfo.InvariantCulture);
            string path = Path.Combine(directory, "commands", name + ".json");
            string pending = path + ".pending";
            object command = action == "advance" ? new { action, milliseconds } : new { action };
            using (var file = new FileStream(pending, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            { JsonSerializer.Serialize(file, command); file.Flush(true); }
            File.Move(pending, path, false);
            string result = Path.Combine(directory, "commands", name + ".result.json");
            await Until(() => File.Exists(result), "host_command_" + action, 15);
            using var document = JsonDocument.Parse(File.ReadAllText(result));
            if (document.RootElement.GetProperty("sequence").GetInt32() != hostCommandSequence || document.RootElement.GetProperty("action").GetString() != action)
                throw new InvalidDataException("qa_host_command_result_mismatch");
            hostCommandSequence++;
        }
        async Task Capture(string name)
        {
            if (!graphical) return;
            var secrets = _ui.FindChildren("*", "LineEdit", true, false).OfType<LineEdit>().Where(n => n.Secret && n.IsVisibleInTree()).ToArray();
            foreach (var secret in secrets) secret.Visible = false;
            try
            {
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                using var pixels = GetViewport().GetTexture().GetImage();
                if (pixels.SavePng(Path.Combine(output, name + ".png")) != Error.Ok) throw new IOException("qa_capture_failed");
                captures.Add(new { name, width = pixels.GetWidth(), height = pixels.GetHeight(), sha256 = Convert.ToHexString(SHA256.HashData(pixels.GetData())).ToLowerInvariant() });
            }
            finally { foreach (var secret in secrets) if (GodotObject.IsInstanceValid(secret)) secret.Visible = true; }
        }
        IEnumerable<ActorView> Actors(Node node)
        {
            foreach (Node child in node.GetChildren())
            {
                if (child is ActorView actor) yield return actor;
                foreach (var actorChild in Actors(child)) yield return actorChild;
            }
        }
        try
        {
            Check(ParseWorldProfile([]) == BusinessWorldProfile.Legacy, "default_profile_remains_legacy");
            Check(ParseWorldProfile(["--business-world-profile", MobileWorldProfileFlag]) == BusinessWorldProfile.MobileDecompressedBootstrapV1, "explicit_profile_parsed_before_ready");
            foreach (var invalid in new[] { new[] { "--business-world-profile" }, new[] { "--business-world-profile", "unknown" },
                new[] { "--business-world-profile", "legacy", "--business-world-profile", MobileWorldProfileFlag } })
            {
                bool rejected = false; try { _ = ParseWorldProfile(invalid); } catch (InvalidDataException) { rejected = true; }
                Check(rejected, "invalid_profile_flag_rejected_" + passed.Count);
            }
            bool conflict = false;
            try { _ = ParseWorldProfile(["--business-world-profile", "legacy"], BusinessWorldProfile.MobileDecompressedBootstrapV1); }
            catch (InvalidDataException) { conflict = true; }
            Check(conflict, "conflicting_explicit_profile_rejected");
            Check(MobileBootstrapEnabled && !LegacyGameplayEnabled && _station is null && _pending.Count == 0, "actual_businessmain_has_only_mobile_owner_initialized");
            await Capture("01-login");
            string account = "mobqa" + Guid.NewGuid().ToString("N")[..12];
            string password = Convert.ToHexString(RandomNumberGenerator.GetBytes(20));
            Press("RegisterButton"); UiNode<LineEdit>("RegistrationUsername").Text = account;
            UiNode<LineEdit>("RegistrationPassword").Text = password; Press("RegisterConfirmButton");
            await Until(() => _authenticated && _mobileCatalog is { CanCreate: true } && _ui.FindChild("CreateCharacterButton", true, false) is Button, "real_host_empty_account_catalog");
            Check(_mobile is { RequireGodotPresentation: true } && _mobileCatalog!.Choices.All(x => x.AppearanceId == 1011 && x.Gender == "male"), "real_host_only_male1011_catalog");
            await Capture("02-creator");
            relay.HoldNext(AdventureOp.CreateResult);
            string characterName = "联通侠客" + Guid.NewGuid().ToString("N")[..8];
            UiNode<LineEdit>("CharacterName").Text = characterName; Press("CreateCharacterButton");
            await Until(() => relay.Held, "server_accepted_create_reply_held");
            string stableCreationId = _mobileCreation?.Id ?? throw new InvalidOperationException("qa_creation_intent_missing");
            Press("CharacterCreateBack");
            Check(_mobileCreateIntent is null && _mobileCreation?.Id == stableCreationId, "cancelled_ui_keeps_stable_creation_identity");
            relay.ReleaseHeld();
            await Until(() => _mobileListIntent is null && _mobileCatalog is not null && _ui.FindChild("EnterSelectedCharacter", true, false) is Button { Disabled: false }, "cancelled_create_reloaded_from_server_authority");
            Check(_selected == 0 && _mobile!.Phase == MobileBootstrapPhase.Authenticated, "accepted_create_not_undone_or_auto_selected");
            Check(_mobileCatalog!.OwnedCharacters == 1, "cancelled_accepted_create_exists_once_on_server");
            Press("OpenCharacterCreate");
            relay.HoldNext(AdventureOp.CreateResult);
            UiNode<LineEdit>("CharacterName").Text = characterName; Press("CreateCharacterButton");
            await Until(() => relay.Held, "same_creation_intent_retry_reply_held");
            Check(_mobileCreation?.Id == stableCreationId, "same_creation_intent_retry_preserves_creation_id");
            relay.ReleaseHeld();
            await Until(() => _mobileCreation is null && _mobileCatalogIntent is null && _mobileCatalog is not null && _ui.FindChild("EnterSelectedCharacter", true, false) is Button { Disabled: false }, "same_intent_retry_accepted");
            Check(_mobileCatalog!.OwnedCharacters == 1, "creation_retry_does_not_duplicate_server_character");
            await Capture("03-selector");

            foreach (bool beforePublish in new[] { false, true })
            {
                var reached = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                Task Wait(CancellationToken stop) { reached.TrySetResult(); return release.Task.WaitAsync(stop); }
                if (beforePublish) _adventure.BeforePublish = Wait; else _adventure.BeforeBuild = Wait;
                int readyBefore = Outgoing45();
                try
                {
                    Press("EnterSelectedCharacter");
                    await Until(() => reached.Task.IsCompleted, beforePublish ? "at_before_publish" : "at_before_build");
                    Check(_mobile!.Phase == MobileBootstrapPhase.Loading && !_adventure.GeometryReady && Outgoing45() == readyBefore,
                        "held_geometry_does_not_send45_" + beforePublish);
                    long keepaliveBefore = _mobile.KeepaliveAckCount;
                    await Until(() => _mobile is { } owner && owner.KeepaliveAckCount > keepaliveBefore, "keepalive_during_held_geometry", 15);
                    Check(_adventure.ActiveLoads > 0, "geometry_held_while_keepalive_remains_responsive_" + beforePublish);
                    GetViewport().GuiReleaseFocus(); Escape(); await Frame();
                    Input.ParseInputEvent(new InputEventKey { Keycode = Key.Escape, PhysicalKeycode = Key.Escape, Pressed = false });
                    await Until(() => !_leaving && _mobile is { Phase: MobileBootstrapPhase.Authenticated } && _ui.Page == "characters", "escape_returns_to_authoritative_list");
                }
                finally { release.TrySetResult(); _adventure.BeforeBuild = null; _adventure.BeforePublish = null; }
                await Until(() => _adventure.ActiveLoads == 0, "cancelled_loads_reach_zero");
                Check(Outgoing45() == readyBefore && _adventure.CreatedScenes == _adventure.ReleasedScenes && _adventure.MobileActorCount == 0,
                    "cancelled_geometry_releases_all_scenes_and_never45_" + beforePublish);
                await Until(() => _ui.FindChild("EnterSelectedCharacter", true, false) is Button { Disabled: false }, "selector_reenabled_after_cancel");
            }

            int beforeReady = Outgoing45(); Press("EnterSelectedCharacter");
            await Until(() => _adventure.GeometryReady && _adventure.HeroReady && _mobile?.Presentation.Hero is not null, "real_map_and_wire_hero_render_ready");
            Check(Outgoing45() == beforeReady + 1 && relay.Trace.Where(f => f.Direction == "client_to_host" && f.Opcode == 45).All(f => f.PayloadBytes == 0), "current_geometry_sends_exactly_one_empty45");
            Check(_adventure.Map?.MapId == 10025 && _adventure.Player is { NativePresentation: true, SourceMeshCount: > 0 } hero &&
                hero.ModelPath == "res://assets/characters/player_unity_1011.gltf", "actual_map_and_original_hero_model_loaded");
            Check(Actors(_adventure).Count(a => a.ModelPath == "res://assets/characters/player_unity_1011.gltf") == 1, "exactly_one_original_hero_actor");
            Check(_ui.Page == "adventure" && _pending.Count == 0 && !_inAdventure && _adventureWorld is null && _adventureMovement is null,
                "mobile_world_has_no_fabricated_legacy_authority");
            if (hostControl is not null)
            {
                // Optional separate real-Host QA runner owns sampling/retirement.
                // No production wire debug command or local NPC is introduced.
                Check(_mobile!.Presentation.Npcs.Count == 0 && _adventure.MobileNpcStatus == "absent", "hero_and45_independent_of_held_source_sample");
                for (int advance = 0; advance < 3; advance++) await HostCommand("advance", 56);
                await Until(() => _adventure.MobileNpcStatus == "rendered", "source_sampled_npc_rendered");
                hostSamplingChecked = true;
            }
            else await Until(() => _adventure.MobileNpcStatus == "rendered", "source_sampled_npc_rendered");
            var npc = Actors(_adventure).Single(a => a.ModelPath == "res://assets/characters/npc_10045.gltf");
            Check(npc.NativePresentation && npc.SourceMeshCount > 0 && _adventure.MobileActorCount == 2, "source_npc_and_hero_exact_actor_count");
            var npcClosure = MobileBootstrapAssets.VerifyActor(ProjectSettings.GlobalizePath("res://"), false, CancellationToken.None);
            MobileBootstrapAssets.VerifyLoaded(npc, npcClosure);
            Check(npcClosure.Count == 2 && npcClosure.Any(model => model.Path == "res://assets/characters/wea_npc_10040_spear.gltf"), "actual_npc_spear_dependency_closure_loaded");
            events.Add(new { label = "npc_loaded_source_closure", models = npcClosure.Select(model => new { model.Path, files = model.Files.Select(file => new { file.Name, file.Bytes }).ToArray() }).ToArray() });
            await Capture("04-static-world");
            events.Add(new { label = "actual_model_identity", actors = Actors(_adventure).Select(a => new { a.ModelPath, a.NativePresentation, a.SourceMeshCount }).ToArray(), geometryReady = _adventure.GeometryReady, heroReady = _adventure.HeroReady, npcStatus = _adventure.MobileNpcStatus });
            int firstInputTrace = relay.Trace.Length;
            foreach (ushort opcode in new ushort[] { 2004, 2011, 2012, 2700, 1900 })
            { OnRequest(opcode, new EmptyRequest()); Send(opcode, new EmptyRequest()); }
            // Exercise previously direct legacy writers as deferred-callback
            // entry points. Their immutable capability guard must precede any
            // legacy state dereference, pending mutation or transport access.
            var currentOwner = _mobile;
            SendPathMovement(new PathStop { Version = 1, RequestId = "qa_forbidden", Binding = null!, InputSequence = 0, CancelThroughInputSequence = 0 }); SendOrdinaryGrowth(OrdinaryGrowthOp.StateRequest);
            QueueOrdinaryStorage(OrdinaryStorageOp.Open, new EmptyRequest());
            SendOrdinaryCrafting(OrdinaryCraftingOp.StateRequest);
            SendFactionTravel(FactionTravelOp.StateRequest, new EmptyRequest());
            _ = SendQuest283(Quest283Op.StateRequest, new EmptyRequest());
            DispatchCombatTest(CombatTestOp.StateRequest, new EmptyRequest()); RequestIndependentSkills();
            CloseStarterStory(); ProcessOrdinaryStorage(); ProcessOrdinaryGrowth(); ProcessOrdinaryCrafting(); ProcessFactionTravel();
            _ = ProcessConnectionKeepalive();
            Check(ReferenceEquals(currentOwner, _mobile) && _pending.Count == 0 && _keepalive.SentCount == 0,
                "direct_legacy_writer_callbacks_cannot_acquire_network_or_pending_owner");
            GetViewport().GuiReleaseFocus();
            Input.ParseInputEvent(new InputEventKey { Keycode = Key.Space, PhysicalKeycode = Key.Space, Pressed = true });
            Input.ParseInputEvent(new InputEventKey { Keycode = Key.Space, PhysicalKeycode = Key.Space, Pressed = false });
            Vector2 center = GetViewport().GetVisibleRect().Size / 2;
            Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Position = center, GlobalPosition = center, Pressed = true });
            Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Position = center, GlobalPosition = center, Pressed = false });
            await Frames(10);
            Check(relay.Trace.Skip(firstInputTrace).Where(f => f.Direction == "client_to_host").All(f => f.Opcode == Op.Ping), "ground_space_and_legacy_callbacks_send_zero_forbidden_requests");
            Check(!_mobile!.ObservedOpcodes.Any(op => op is 2005 or 2013 or 2014 or 2703 or 1901), "mobile_host_emits_no_legacy_world_packets");
            if (hostControl is not null)
            {
                await HostCommand("retire");
                await Until(() => _adventure.MobileNpcStatus == "removed" && _adventure.MobileActorCount == 1, "explicit83_removes_only_source_npc");
                Check(_adventure.HeroReady && _mobile!.Presentation.Npcs.Count == 0, "npc83_keeps_world_and_hero_ready");
                explicit83Checked = true; await Capture("05-explicit-npc-retirement");
            }
            GetViewport().GuiReleaseFocus(); Escape(); await Frame();
            Input.ParseInputEvent(new InputEventKey { Keycode = Key.Escape, PhysicalKeycode = Key.Escape, Pressed = false });
            await Until(() => _ui.Page == "characters" && !_leaving && _adventure.ActiveLoads == 0, "leave_returns_to_list_after_real_world");
            Check(_adventure.CreatedScenes == _adventure.ReleasedScenes && _adventure.MobileActorCount == 0 && _mobile!.Presentation.Map is null,
                "world_leave_retires_all_scene_and_actor_ownership");
            var oldOwner = _mobile ?? throw new InvalidOperationException("qa_owner_missing_after_leave"); long oldScope = oldOwner.ScopeEpoch;
            Logout(); await Until(() => _mobile is null && _ui.Page == "login", "logout_retires_real_session");
            Check(!oldOwner.Connection.Connected && !oldOwner.CompleteMapLoad(oldScope), "retired_owner_cannot_emit_old45_after_logout");
            success = true;
        }
        catch (Exception error) { failureKind = error.GetType().Name; throw; }
        finally
        {
            relay.ReleaseHeld();
            File.WriteAllText(Path.Combine(output, "mobile-bootstrap-live-report.json"), JsonSerializer.Serialize(new {
                status = success ? "PASS" : "FAIL", kind = graphical ? "GRAPHICAL_ENGINE_STATIC_FLOW" : "HEADLESS_ENGINE_STATIC_FLOW",
                tests = passed.Count, passed, failedStage = success ? null : stage, failureKind, events, captures, trace = relay.Trace,
                productionHostConnection = true, realBusinessMain = true, visualAcceptance = false,
                humanVisualReviewRequired = true, hostSamplingChecked, explicit83Checked,
                remaining = new[] { "Human local visual review", "Missing/corrupt resource and import interruption tests", "Session replacement/reconnect stress through UI", "Legacy/default scene smoke" }
            }, options));
        }
    }
}

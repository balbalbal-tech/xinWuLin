using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.Client.Business;

// QA only. Reads actual production controller/Host state. Never assigns a World,
// movement authority, NPC position, Ready flag, task or reward.
public partial class BusinessMain
{
    private Action<Exception>? _xuanmingLiveFailure;
    internal void WriteXuanmingLiveFailure(Exception e) => _xuanmingLiveFailure?.Invoke(e);
    internal async Task RunXuanmingLiveProbe()
    {
        string output = OS.GetEnvironment("XUANMING_LIVE_OUTPUT"), profile = OS.GetEnvironment("XUANMING_LIVE_PROFILE");
        string runId = OS.GetEnvironment("XUANMING_RUN_ID");
        if (output.Length == 0 || profile.Length == 0 || runId.Length != 32 || !runId.All(char.IsAsciiHexDigit))
            throw new InvalidOperationException("fresh_run_and_private_profile_required");
        using var auth = JsonDocument.Parse(File.ReadAllBytes(profile)); var a = auth.RootElement;
        string user = a.GetProperty("username").GetString()!, password = a.GetProperty("password").GetString()!;
        uint character = a.GetProperty("characterId").GetUInt32();
        var checks = new List<string>(); var captures = new List<object>(); var witnesses = new List<object>(); string stage = "starting";
        Directory.CreateDirectory(output);
        void Report(bool passed, string failure = "") => File.WriteAllText(Path.Combine(output, "xuanming-live.json"), JsonSerializer.Serialize(new {
            passed, failure, stage, runId, processId = System.Environment.ProcessId, checks, captures, witnesses,
            actualHost = true, actualRenderedGui = true, syntheticWorld = false,
            limits = "Godot retained-control pointer injection and production sender; not OS mouse/Windows. Near views use unchanged gameplay camera. Separate QA overview uses a temporary camera only; actor transforms and original source art unchanged. Runtime-only user map PNG remains pixel-equivalence unverified. Cold login is a new authenticated connection, not a Host restart. No Quest283 commit or Quest293 expansion."
        }, new JsonSerializerOptions { WriteIndented = true }));
        _xuanmingLiveFailure = e => Report(false, e.GetType().Name + ":" + e.Message);
        void Check(bool value, string name) { if (!value) throw new InvalidOperationException(name); checks.Add(name); GD.Print("PASS XUANMING_LIVE " + name); }
        async Task Frame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        async Task Frames(int n = 3) { for (int i = 0; i < n; i++) await Frame(); }
        async Task Until(Func<bool> predicate, string name, double seconds = 120)
        {
            stage = name; ulong deadline = Time.GetTicksMsec() + (ulong)(seconds * 1000);
            while (!predicate()) { if (Time.GetTicksMsec() >= deadline) throw new TimeoutException(name + ";notice=" + _ui.AdventureNotice); await Frame(); }
        }
        IEnumerable<Node> Nodes(Node node)
        { if (node.IsQueuedForDeletion()) yield break; yield return node; foreach (var c in node.GetChildren()) foreach (var n in Nodes(c)) yield return n; }
        int Count(ushort opcode)
        { using var t = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(output, "trace.json"))); return t.RootElement.GetProperty("counts").TryGetProperty(opcode.ToString(), out var v) ? v.GetInt32() : 0; }
        async Task Idle(string name) => await Until(() => AdventureGameplayReady && _travelState is { Phase: "ready" } &&
            _adventureMovement is { Saved: true, Moving: false } && _pendingAdventureMovement is null && _pendingTravel is null &&
            _pendingQuest283 is null && !NpcApproachForeignBusy && !_ui.ModalOpen, name);
        async Task ClickButton(string name)
        {
            var b = Nodes(_ui).OfType<Button>().Single(x => x.Name == name && x.IsVisibleInTree() && !x.Disabled);
            Vector2 point = b.GetGlobalTransformWithCanvas() * (b.Size / 2);
            Check(GetViewport().GetVisibleRect().HasPoint(point), "visible_retained_control_" + name);
            GetViewport().GuiReleaseFocus(); GetViewport().PushInput(new InputEventMouseMotion { Position = point, GlobalPosition = point }, true);
            GetViewport().PushInput(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, ButtonMask = MouseButtonMask.Left, Pressed = true }, true);
            GetViewport().PushInput(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = false }, true);
            await Frames();
        }
        async Task Capture(string name, string view)
        {
            await Frames(); await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var pixels = GetViewport().GetTexture().GetImage(); var colors = new HashSet<uint>();
            for (int y = 0; y < pixels.GetHeight(); y += 8) for (int x = 0; x < pixels.GetWidth(); x += 8) colors.Add(pixels.GetPixel(x, y).ToRgba32());
            Check(colors.Count > 64, "actual_rendered_pixels_" + name);
            Check(pixels.SavePng(Path.Combine(output, name + ".png")) == Error.Ok, "saved_capture_" + name);
            captures.Add(new { name, view, width = pixels.GetWidth(), height = pixels.GetHeight(), pixelSha256 = Convert.ToHexString(SHA256.HashData(pixels.GetData())).ToLowerInvariant(), colors = colors.Count }); Report(false, "running");
        }
        void NativeWitness(string name)
        {
            var world = _adventureWorld!;
            Check(world.GsMap == 204 && world.ClientMap == 10007 && world.Npcs.Count == 3 && world.Npcs.Select(n => n.Key).ToHashSet().SetEquals(new[] {
                FactionTravelAssets.ReturnKey, FactionTravelAssets.XuanciKey, FactionTravelAssets.XuanmingKey }), name + "_three_exact_host_identities");
            Check(_adventure.ReadyFor(_adventureMovement!, _authenticationGeneration, _travelState!.MapEpoch), name + "_unchanged_ready_three_native_models");
            foreach (var n in world.Npcs)
            {
                Check(FactionTravelAssets.NpcValid(n, 204), name + "_exact_source_identity_" + n.Key);
                var native = Nodes(_adventure).OfType<ActorView>().Single(x => x.EntityId == FactionTravelAssets.SourceSpawnId(n));
                Check(native.NativePresentation && native.SourceMeshCount > 0 && native.ModelPath == "res://assets/characters/" + n.ModelResource + ".gltf" &&
                    (name != "arrival" || native.SourceHeadingDegrees == 180) && native.CurrentClip == "idle" && Nodes(native).OfType<Label3D>().Any(l => l.Text == n.Name), name + "_native_model_idle_heading_label_" + n.Key);
                witnesses.Add(new { stage = name, n.Key, n.Name, n.ModelResource, n.Position, n.CanContact, n.InteractionImplemented, sourceSpawn = native.EntityId, native.SourceMeshCount, native.SourceHeadingDegrees });
            }
            Check(!world.Npcs.Single(n => n.Key == FactionTravelAssets.XuanmingKey).CanContact && !world.Npcs.Single(n => n.Key == FactionTravelAssets.XuanmingKey).InteractionImplemented,
                name + "_xuanming_false_contact_and_interaction");
        }
        async Task Login()
        {
            Authenticate(user, password, false); await Until(() => _authenticated && _ui.Page == "characters", "authenticated_existing_private_account");
            OnRequest(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = character });
            await Until(() => AdventureGameplayReady && _travelState is { Phase: "ready" } && _adventureWorld is not null && _quest283State is { Saved: true }, "real_host_native_selection", 150);
            await Idle("selected_idle"); Check(_selected == character && _adventure.Player?.NativePresentation == true, "actual_selected_native_player");
        }
        async Task GoNpc(string key, string name)
        {
            CloseQuest283(); CloseStarterStory(); CloseFactionTravel(); await Idle(name + "_idle"); ApproachStarterNpc(key);
            await Until(() => _adventureMovement is { Saved: true, Moving: false } && _adventureWorld!.Npcs.Any(n => n.Key == key && n.CanContact && n.InteractionImplemented) &&
                _travelState?.Menu?.NpcKey == key, name + "_real_navigation_and_menu", 150);
            Check(_adventure.ReadyFor(_adventureMovement!, _authenticationGeneration, _travelState!.MapEpoch), name + "_original_camera_ready");
        }
        Check(DisplayServer.GetName() != "headless", "actual_rendered_mode_required");
        if (OS.GetEnvironment("XUANMING_LIVE_MODE") == "cold-return")
        {
            await Login(); Check(_travelState is { GsMap: 204, Away: true }, "cold_real_shaolin_checkpoint"); NativeWitness("cold_shaolin");
            Vec3 npc = _adventureWorld!.Npcs.Single(n => n.Key == FactionTravelAssets.ReturnKey).Position;
            Vec3 beside = new(npc.X + .75f, npc.Y, npc.Z);
            Check(_adventure.Map!.IsWalkable(new(beside.X, beside.Z)), "qa_nearby_point_real_navigation");
            MoveAdventure(beside);
            await Until(() => _pendingAdventureMovement is null && _adventureMovement is { Saved: true, Moving: false } m && Vec3.Distance(m.Position, beside) < .05f &&
                _adventureWorld?.Movement is { Saved: true, Moving: false } observed && observed.PositionRevision == m.PositionRevision &&
                _adventureWorld.Npcs.Single(n => n.Key == FactionTravelAssets.ReturnKey).CanContact, "real_nearby_point_server_contact", 120);
            Check(Vec3.Distance(_adventureMovement!.Position, npc) > .65f, "player_beside_not_overlapping_original_jingyuan");
            await GoNpc(FactionTravelAssets.ReturnKey, "cold_jingyuan"); NativeWitness("cold_jingyuan_menu");
            await Capture("05-jingyuan-menu", "unchanged gameplay camera; actual cold204, nearby server-contact point");
            await ClickButton("FactionTravelCommit");
            await Until(() => AdventureGameplayReady && _travelState is { Phase: "ready", GsMap: 100, Away: false } && _travelIntent is null && _adventureWorld?.GsMap == 100, "cold_segment_real_return_ready", 150);
            await Idle("cold_segment_return_idle");
            Check(_adventureMovement!.XQ16 == a.GetProperty("originXQ16").GetInt64() && _adventureMovement.YQ16 == a.GetProperty("originYQ16").GetInt64() &&
                _cachedBusinessState!.FightState == a.GetProperty("originFightState").GetInt32(), "cold_segment_exact_original_departure_q16_fight_return");
            Check(!_adventureWorld!.Npcs.Any(n => n.Key is FactionTravelAssets.ReturnKey or FactionTravelAssets.XuanciKey or FactionTravelAssets.XuanmingKey) && Count(Quest283Op.Commit) == 0, "cold_segment_no_shaolin_leak_or_quest_commit");
            await Capture("06-returned", "unchanged gameplay camera; segmented cold204 to100 return, not uninterrupted roundtrip");
            Logout(); password = ""; await Until(() => !_authenticated && !_logoutPending, "cold_segment_final_logout");
            Report(true); GD.Print("XUANMING_LIVE_PASS checks=" + checks.Count + " runId=" + runId + " processId=" + System.Environment.ProcessId); return;
        }
        await Login(); Check(_travelState!.GsMap == 100 && !_travelState.Away, "checkpoint_starts_in_quanzhou");
        await GoNpc(FactionTravelAssets.GuideKey, "guide");
        var origin = _adventureMovement!; var before = _adventureWorld!.Self; int? fight = _cachedBusinessState!.FightState; var oldConnection = _connection;
        await ClickButton("FactionTravelCommit");
        await Until(() => AdventureGameplayReady && _travelState is { Phase: "ready", GsMap: 204, Away: true } && _adventureWorld?.GsMap == 204 && _travelIntent is null, "real_arrival_three_native_ready", 150);
        Check(!ReferenceEquals(oldConnection, _connection) && _adventureMovement!.Session != origin.Session, "real_departure_reconnect");
        NativeWitness("arrival"); await Capture("01-shaolin-arrival", "unchanged gameplay camera");

        // Preserve genuine282-only history. Xuanci remains an interactive target,
        // but the actual Host must refuse Finish Open until283 was accepted.
        await Until(() => _adventureWorld?.Npcs.Single(n => n.Key == FactionTravelAssets.XuanciKey).InteractionImplemented == true, "actual_quest283_capability_and_fresh_world");
        await Idle("before_xuanci");
        Vec3 xuanci = _adventureWorld!.Npcs.Single(n => n.Key == FactionTravelAssets.XuanciKey).Position;
        MoveAdventure(xuanci);
        await Until(() => _pendingAdventureMovement is null && _adventureMovement is { Saved: true, Moving: false } m && Vec3.Distance(m.Position, xuanci) < .401f &&
            _adventureWorld?.Movement is { Saved: true, Moving: false } observed && observed.PositionRevision == m.PositionRevision && observed.Session == m.Session &&
            _adventureWorld.Npcs.Single(n => n.Key == FactionTravelAssets.XuanciKey).CanContact, "real_walk_to_xuanci_contact", 150);
        await Idle("xuanci_contact_idle"); await Frames();
        var xuanciPoint = _adventure.ScreenPoint(xuanci) ?? throw new InvalidOperationException("xuanci_source_projection");
        Check(_adventure.TryStarterNpc(xuanciPoint, out string xuanciHit) && xuanciHit == FactionTravelAssets.XuanciKey &&
            !SourceClickGesture.IsPointerOverGui(GetViewport(), xuanciPoint), "real_xuanci_source_pointer_target");
        int xuanciOpens = Count(Quest283Op.Open);
        GetViewport().PushInput(new InputEventMouseButton { Position = xuanciPoint, GlobalPosition = xuanciPoint, ButtonIndex = MouseButton.Left, ButtonMask = MouseButtonMask.Left, Pressed = true }, true);
        Check(_starterPressedNpc == FactionTravelAssets.XuanciKey, "real_xuanci_pointer_press_owned"); await Frame();
        GetViewport().PushInput(new InputEventMouseButton { Position = xuanciPoint, GlobalPosition = xuanciPoint, ButtonIndex = MouseButton.Left, Pressed = false }, true);
        await Until(() => Count(Quest283Op.Open) == xuanciOpens + 1 && _pendingQuest283 is null &&
            _quest283State is { Phase: "unaccepted", Code: "quest283_acceptance_required", Menu: null } && _quest283PresentedMenu is null,
            "real_xuanci_open_original_acceptance_gate_refusal", 15);
        Check(_ui.AdventureNotice.Contains("quest283_acceptance_required", StringComparison.Ordinal) && Count(Quest283Op.Commit) == 0,
            "xuanci_gate_refusal_displayed_without_task_commit");
        NativeWitness("xuanci_original_gate_refusal");
        await Capture("02-xuanci-original-gate-refusal", "unchanged gameplay camera; real pointer and Host Open refusal: quest283_acceptance_required; no task accepted or rewarded");
        CloseQuest283(); CloseStarterStory(); await Idle("before_xuanming");
        Vec3 target = _adventureWorld!.Npcs.Single(n => n.Key == FactionTravelAssets.XuanmingKey).Position;
        MoveAdventure(target);
        await Until(() => _pendingAdventureMovement is null && _adventureMovement is { Saved: true, Moving: false } m && Vec3.Distance(m.Position, target) < .401f &&
            _adventureWorld?.Movement is { Saved: true, Moving: false } observed && observed.PositionRevision == m.PositionRevision && observed.Session == m.Session,
            "actual_wire_walk_near_original_xuanming", 150);
        await Idle("xuanming_idle"); NativeWitness("near_xuanming");
        var point = _adventure.ScreenPoint(target) ?? throw new InvalidOperationException("xuanming_source_projection");
        Check(GetViewport().GetVisibleRect().Grow(-20).HasPoint(point) && !_adventure.TryStarterNpc(point, out _), "visible_xuanming_not_an_interactive_npc_hit");
        ushort[] noWrites = [FactionTravelOp.Open, FactionTravelOp.Commit, Quest283Op.Open, Quest283Op.Commit, StarterStoryOp.Open];
        int[] counts = noWrites.Select(Count).ToArray(); ApproachStarterNpc(FactionTravelAssets.XuanmingKey); await Frames(12);
        Check(noWrites.Select(Count).SequenceEqual(counts) && _npcApproach is null && !_ui.ModalOpen && _pendingQuest283 is null && _pendingTravel is null, "xuanming_selection_cannot_open_or_commit_any_task");
        await Capture("03-xuanming-near", "unchanged gameplay camera; original native npc_10052");

        // Overview has an explicitly labelled separate camera. Production camera,
        // model transforms and original source geometry remain untouched.
        var liveCamera = GetViewport().GetCamera3D() ?? throw new InvalidOperationException("production_camera_missing");
        var actorPositions = _adventureWorld!.Npcs.Select(n => _adventure.Map!.RenderActorPosition(n.Position)).ToArray();
        Vector3 center = actorPositions.Aggregate(Vector3.Zero, (v, p) => v + p) / actorPositions.Length;
        var overview = new Camera3D { Name = "XuanmingQaOverviewCamera", Projection = Camera3D.ProjectionType.Orthogonal, Size = 48,
            Near = .001f, Far = 80, Position = new(center.X, actorPositions.Max(p => p.Y) + 30, center.Z), RotationDegrees = new(-90, 0, 0) };
        var marker = new CanvasLayer(); var label = new Label { Text = "QA 总览视角 · NPC原位置与原模型未变", Position = new(24, 80) }; marker.AddChild(label); AddChild(marker); AddChild(overview);
        overview.MakeCurrent(); await Frames();
        try
        {
            foreach (var n in _adventureWorld.Npcs)
            {
                var p = _adventure.Map!.RenderActorPosition(n.Position); var screen = overview.UnprojectPosition(p);
                Check(!overview.IsPositionBehind(p) && GetViewport().GetVisibleRect().Grow(-30).HasPoint(screen), "overview_original_position_visible_" + n.Key);
            }
            NativeWitness("qa_overview"); await Capture("04-three-npcs-qa-overview", "explicit QA camera only; all three real native NPCs at original positions");
        }
        finally { liveCamera.MakeCurrent(); overview.QueueFree(); marker.QueueFree(); await Frames(); }
        Check(GetViewport().GetCamera3D() == liveCamera && liveCamera.Size == 7, "unchanged_production_camera_restored");
        await GoNpc(FactionTravelAssets.ReturnKey, "jingyuan"); NativeWitness("jingyuan_menu");
        await Capture("05-jingyuan-menu", "unchanged gameplay camera; real return Open");
        await ClickButton("FactionTravelCommit");
        await Until(() => AdventureGameplayReady && _travelState is { Phase: "ready", GsMap: 100, Away: false } && _travelIntent is null && _adventureWorld?.GsMap == 100, "real_return_ready", 150);
        await Idle("returned_idle");
        Check(_adventureMovement!.XQ16 == origin.XQ16 && _adventureMovement.YQ16 == origin.YQ16 && _cachedBusinessState!.FightState == fight, "exact_saved_departure_q16_and_fight_return");
        Check(!_adventureWorld!.Npcs.Any(n => n.Key is FactionTravelAssets.ReturnKey or FactionTravelAssets.XuanciKey or FactionTravelAssets.XuanmingKey), "no_shaolin_npc_leak_in_quanzhou");
        Check(_adventureWorld.Self.Experience == before.Experience && _adventureWorld.Self.AppearanceId == before.AppearanceId && Count(Quest283Op.Commit) == 0, "no_quest283_commit_or_reward");
        await Capture("06-returned", "unchanged gameplay camera");
        Logout(); await Until(() => !_authenticated && !_logoutPending && _ui.Page == "login", "logout_before_cold_login");
        await Login(); Check(_travelState!.GsMap == 100 && !_travelState.Away && _adventureMovement!.XQ16 == origin.XQ16 && _adventureMovement.YQ16 == origin.YQ16, "new_authenticated_connection_preserves_return");
        Logout(); password = ""; await Until(() => !_authenticated && !_logoutPending, "final_logout");
        Report(true); GD.Print("XUANMING_LIVE_PASS checks=" + checks.Count + " runId=" + runId + " processId=" + System.Environment.ProcessId);
    }
}

using Godot;
using Jianxia2.Shared;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // Synthetic envelope checks cover rejection/presentation only. The separate
    // live scene and its real host fixture establish source gameplay effects.
    internal async Task RunWantedExperienceBoundaryAcceptance()
    {
        int assertions = 0; long revision = 1;
        var cases = new List<string>();
        void Check(bool value, string name)
        { assertions++; if (!value) throw new InvalidOperationException(name); cases.Add(name); GD.Print("PASS WANTED_EXPERIENCE_BOUNDARY " + name); }
        async Task Until(Func<bool> condition)
        {
            var deadline = DateTime.UtcNow.AddSeconds(10);
            while (!condition()) { if (DateTime.UtcNow >= deadline) throw new TimeoutException("wanted_experience_boundary_timeout"); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        }
        WantedCombatPlayerView Player(long experience = 477_675_627, long threshold = 477_764_379, int level = 86,
            string policy = "source-ordinary-exp-v1") => new("new-experience-boundary", 1, "NEW explicit controller fixture",
                new(100, 10, 21, 100, 10, 2, 0, 0, 0), 100, 100, 100, 5000, 6000, level, experience, threshold, policy);
        WantedCombatSnapshot Snapshot(WantedCombatPlayerView player, long value) => new(7, value, value, "new-experience-boundary", 1,
            new string('a', 64), player, [], 0);
        WantedCombatReply Reply(string id, WantedCombatPlayerView player, long value) => new() { RequestId = id,
            RequestOpcode = WantedCombatOp.StateRequest, CharacterId = 1, Generation = 1, Accepted = true, Saved = true, Snapshot = Snapshot(player, value) };
        void Inject(WantedCombatReply reply, bool push = false)
        { _connection.Incoming.Enqueue(new(push ? WantedCombatOp.Changed : WantedCombatOp.Reply, WireJson.Encode(reply))); _Process(0); }
        void Raw(JsonNode json)
        { _connection.Incoming.Enqueue(new(WantedCombatOp.Reply, Encoding.UTF8.GetBytes(json.ToJsonString()))); _Process(0); }
        bool Busy(string id, WantedCombatReply? shown) => _pendingWantedCombat?.Id == id && _pending.ContainsKey(id) &&
            ReferenceEquals(shown, _wantedCombatReply) && _ui.WantedCombatBusy;
        using var peer = new UiScriptedPeer(); _port = peer.Port;
        Authenticate("experiencecontrollerfixture", Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24)), false);
        await peer.Accept(); var auth = (await peer.Read(Op.AuthLogin)).Json<AuthRequest>();
        await peer.Send(Op.AuthResult, new AuthResult { RequestId = auth.RequestId, Success = true, RuntimeMode = "gs-business-lua55-online-v1",
            Characters = [new() { Id = 1, Name = "明确经验控制器测试角色", Level = 86, MapId = 100 }] });
        await Until(() => _authenticated && _ui.Page == "characters");
        OnRequest(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 1 });
        var selected = (await peer.Read(Op.CharacterSelect)).Json<CharacterSelectRequest>();
        await peer.Send(Op.Result, new ActionResult { RequestId = selected.RequestId, RequestOpcode = Op.CharacterSelect, Success = true });
        await peer.Send(BusinessOp.State, new BusinessActorState { CharacterId = 1, Generation = 1, Name = "明确经验控制器测试角色", Level = 86,
            GsMap = 100, MapName = "泉州", X = 1607, Y = 2970, Cash = 40000, Saved = true, InitializationProvenance = "explicit-new-controller-fixture" });
        await Until(() => _ui.Page == "business");
        var events = (await peer.Read(BusinessOp.EventsRequest)).Json<BusinessEventsRequest>();
        await peer.Send(BusinessOp.EventsPage, new BusinessEventsPage { RequestId = events.RequestId, CharacterId = 1 });
        await Until(() => _pendingEvents is null);
        EnterWantedCombat(); var close = (await peer.Read(BusinessOp.NpcClose)).Json<EmptyRequest>();
        await peer.Send(Op.Result, new ActionResult { RequestId = close.RequestId, RequestOpcode = BusinessOp.NpcClose, Success = true });
        string id = (await peer.Read(WantedCombatOp.StateRequest)).Json<WantedCombatStateRequest>().RequestId;
        var first = Reply(id, Player(), revision);
        foreach (var invalid in new[] {
            Player(level: 0), Player(level: 100), Player(experience: -1), Player(experience: 2_000_000_001),
            Player(threshold: 0), Player(threshold: -1), Player(threshold: 2_000_000_001),
            Player(policy: ""), Player(policy: "SOURCE-ORDINARY-EXP-V1"), Player(policy: "source-ordinary-exp-v2"), Player(policy: null!) })
        {
            Inject(first with { Snapshot = Snapshot(invalid, revision) });
            Check(Busy(id, null), "invalid_source_domain_or_exact_policy_preserves_pending_" + assertions);
        }
        foreach (string field in new[] { "level", "experience", "nextLevelExperience", "experiencePolicy" })
        {
            var json = JsonNode.Parse(WireJson.Encode(first))!; json["snapshot"]!["player"]!.AsObject().Remove(field); Raw(json);
            Check(Busy(id, null), "source_missing_required_" + field);
            json = JsonNode.Parse(WireJson.Encode(first))!; json["snapshot"]!["player"]![field] = null; Raw(json);
            Check(Busy(id, null), "source_null_required_" + field);
            if (field == "experiencePolicy") continue;
            json = JsonNode.Parse(WireJson.Encode(first))!; json["snapshot"]!["player"]![field] = "1"; Raw(json);
            Check(Busy(id, null), "source_quoted_numeric_" + field);
        }
        foreach (var invalid in new[] { first with { CharacterId = 2 }, first with { Generation = 2 }, first with { RequestId = "foreign" },
            first with { RequestOpcode = WantedCombatOp.Attack } })
        { Inject(invalid); Check(Busy(id, null), "source_identity_fence_preserves_pending_" + assertions); }
        Inject(first);
        Check(_pendingWantedCombat is null && _wantedCombatReply!.Snapshot!.Player == Player(), "valid_source_player_accepted_without_mutation");
        Check(_ui.WantedCombatStateText.Contains("已存经验 477675627") && _ui.WantedCombatStateText.Contains("还差 88752") &&
            !_ui.WantedCombatStateText.Contains("已达经验门槛"), "below_threshold_shows_actual_exp_and_remaining");
        async Task<string> Refresh()
        { RequestWantedCombat(WantedCombatOp.StateRequest); return (await peer.Read(WantedCombatOp.StateRequest)).Json<WantedCombatStateRequest>().RequestId; }
        foreach (var player in new[] { Player(experience: 477_764_379), Player(experience: 477_853_131), Player(experience: 2_000_000_000),
            Player(experience: 0, threshold: 48, level: 1), Player(experience: 2_000_000_000, threshold: 2_000_000_000, level: 99) })
        {
            var shownState = _wantedCombatReply!.Snapshot; string previousText = _ui.WantedCombatStateText; id = await Refresh();
            // Refresh legitimately retires a dialogue by replacing its envelope;
            // its authoritative player/snapshot and presentation stay intact.
            Check(Busy(id, _wantedCombatReply) && ReferenceEquals(shownState, _wantedCombatReply!.Snapshot) &&
                _ui.WantedCombatStateText == previousText, "request_alone_cannot_change_exp_or_level_" + assertions);
            Inject(Reply(id, player, ++revision));
            Check(_pendingWantedCombat is null && _wantedCombatReply!.Snapshot!.Player == player &&
                _ui.WantedCombatStateText.Contains($"实际等级 {player.Level} · 已存经验 {player.Experience}"), "source_actual_level_and_full_stored_exp_displayed_" + assertions);
            Check(_ui.WantedCombatStateText.Contains("手动成长需在成长页核对服务器资格") && _ui.WantedCombatStateText.Contains("经验不会自动提升等级"),
                "source_manual_growth_requires_server_eligibility_and_no_auto_level_" + assertions);
            if (player.Level == 99)
                Check(_ui.WantedCombatStateText.Contains("经验存储上限 2000000000") && _ui.WantedCombatStateText.Contains("不代表可升至100级") &&
                    !_ui.WantedCombatStateText.Contains("已达经验门槛") && !_ui.WantedCombatStateText.Contains("下级经验门槛"), "level99_row100_is_storage_cap_only");
            else Check(_ui.WantedCombatStateText.Contains("已达经验门槛") == (player.Experience >= player.NextLevelExperience), "source_readiness_uses_actual_exp_" + assertions);
            string hud = Jianxia2.Client.QA.WantedCombatLiveHud.ExperienceText(player);
            Check(hud.Contains($"Actual level {player.Level}   Stored EXP {player.Experience}") && hud.Contains("Manual growth requires server eligibility"), "qa_hud_honest_actual_exp_and_level_" + assertions);
            if (player.Level == 99) Check(hud.Contains("row 100 does not unlock level 100") && !hud.Contains("EXP threshold reached"), "qa_hud_level99_has_no_upgrade_readiness");
        }
        id = await Refresh(); var accepted = _wantedCombatReply;
        Inject(Reply(id, Player(), revision - 1)); Check(Busy(id, accepted), "source_stale_revision_cannot_rollback_exp");
        _connectionGeneration++; Inject(Reply(id, Player(), revision + 1)); Check(Busy(id, accepted), "source_connection_generation_fence"); _connectionGeneration--;
        _authenticationGeneration++; Inject(Reply(id, Player(), revision + 1)); Check(Busy(id, accepted), "source_authentication_generation_fence"); _authenticationGeneration--;
        var pushed = Reply("", Player(experience: 477_764_379), ++revision) with { RequestOpcode = WantedCombatOp.Changed };
        Inject(pushed, true);
        Check(_pendingWantedCombat is null && !_pending.ContainsKey(id) && _wantedCombatReply!.Snapshot!.Player!.Experience == 477_764_379, "valid_source_push_retires_owned_pending");
        var afterPush = _wantedCombatReply; Inject(Reply(id, Player(), revision - 1));
        Check(ReferenceEquals(afterPush, _wantedCombatReply), "late_source_reply_cannot_undo_threshold_crossing");
        id = await Refresh();
        var legacy = Player(experience: 1_000, threshold: 1_000_000, level: 90, policy: "explicit-known-no-level-change-v1");
        Inject(Reply(id, legacy, ++revision));
        Check(_pendingWantedCombat is null && _ui.WantedCombatStateText.Contains("等级 90 · 经验 1000/1000000") &&
            !_ui.WantedCombatStateText.Contains("手动升级"), "legacy_presentation_is_unchanged");
        id = await Refresh(); var legacyShown = _wantedCombatReply;
        Inject(Reply(id, legacy with { Experience = legacy.NextLevelExperience }, revision + 1));
        Check(Busy(id, legacyShown), "legacy_exact_threshold_remains_rejected");
        Inject(Reply(id, legacy with { Level = 100, Experience = 2_000_000_001, NextLevelExperience = 2_000_000_002 }, ++revision));
        Check(_pendingWantedCombat is null, "legacy_domain_is_not_silently_replaced_by_source_domain");
        id = await Refresh(); Logout(); var logout = (await peer.Read(Op.Logout)).Json<EmptyRequest>();
        Inject(Reply(id, Player(experience: 2_000_000_000), revision + 1));
        Check(!_inWantedCombat && _wantedCombatReply is null && _pendingWantedCombat is null && _ui.Page == "login", "logout_retires_source_exp_reply");
        await peer.Send(Op.Result, new ActionResult { RequestId = logout.RequestId, RequestOpcode = Op.Logout, Success = true }); await Until(() => !_logoutPending);
        Check(_ui.GetChildCount() == 0 && Jianxia2.Client.UI.SourceFonts.CachedFontCount == 0 && _wantedCombat.CreatedScenes == 0,
            "experience_boundary_does_not_claim_original_ui_or_models");
        string report = JsonSerializer.Serialize(new { success = true, assertions, cases,
            mode = "explicit-synthetic-experience-controller-envelopes", originalUiRendered = false,
            engine = Engine.GetVersionInfo()["string"].AsString(),
            limits = "Controller validation and text only; no source execution, real host rewards, manual upgrade, original UI or rendered model claim." }, new JsonSerializerOptions { WriteIndented = true });
        string path = OS.GetEnvironment("WANTED_EXPERIENCE_QA_REPORT"); if (path.Length > 0) File.WriteAllText(path, report + "\n"); GD.Print(report);
    }
}

using Godot;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.Business;

// Acceptance only: the production controller owns authentication, framing,
// snapshots, F5/list rendering and crafting. No state setter or synthetic reply.
public partial class BusinessMain
{
    internal async Task RunLifeSkillLearningLiveAcceptance()
    {
        string output = OS.GetEnvironment("LIFE_SKILL_LEARNING_OUTPUT");
        string phase = OS.GetEnvironment("LIFE_SKILL_LEARNING_PHASE");
        string account = OS.GetEnvironment("LIFE_SKILL_LEARNING_ACCOUNT");
        string password = OS.GetEnvironment("LIFE_SKILL_LEARNING_PASSWORD");
        bool cold = phase == "cold", female = OS.GetEnvironment("LIFE_SKILL_LEARNING_FEMALE") == "1";
        if (output.Length == 0 || phase is not ("learn" or "cold") || account.Length == 0 || password.Length == 0)
            throw new InvalidOperationException("life_skill_live_arguments_required");
        Directory.CreateDirectory(output);
        List<string> checks = [];
        List<OrdinaryCraftingReply> received = [];
        OrdinaryCraftingObservedForQa = received.Add;
        void Check(bool value, string label)
        {
            if (!value) throw new InvalidOperationException(label);
            checks.Add(label); GD.Print("PASS LIFE_SKILL_LEARNING " + label);
        }
        async Task Frame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        async Task Frames() { for (int i = 0; i < 5; i++) await Frame(); }
        async Task Until(Func<bool> predicate, string label)
        {
            var end = DateTime.UtcNow.AddSeconds(90);
            while (!predicate()) { if (DateTime.UtcNow >= end) throw new TimeoutException(label + ":" + _craftingNotice); await Frame(); }
        }
        IEnumerable<Node> Nodes(Node node)
        {
            if (node.IsQueuedForDeletion()) yield break;
            yield return node;
            foreach (var child in node.GetChildren()) foreach (var descendant in Nodes(child)) yield return descendant;
        }
        T Find<T>(string name) where T : Node => Nodes(_ui).OfType<T>().Single(n => n.Name == name);
        Button[] Rows() => Nodes(_ui).OfType<Button>().Where(b => b.Name.ToString().StartsWith("LifeSkillJournal_")).ToArray();
        void Press(string name) => Find<Button>(name).EmitSignal(Button.SignalName.Pressed);
        void KeyPress(Key key)
        {
            GetViewport().GuiReleaseFocus();
            Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = true });
            Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = false });
        }
        async Task Mouse(string name)
        {
            var button = Find<Button>(name); var point = button.GetGlobalTransformWithCanvas() * (button.Size / 2);
            Check(button.IsVisibleInTree() && !button.Disabled && GetViewport().GetVisibleRect().HasPoint(point), name + "_visible_mouse_target");
            GetViewport().GuiReleaseFocus();
            GetViewport().PushInput(new InputEventMouseMotion { Position = point, GlobalPosition = point }, true);
            GetViewport().PushInput(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, ButtonMask = MouseButtonMask.Left, Pressed = true }, true);
            await Frame();
            GetViewport().PushInput(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = false }, true);
            await Frames();
        }
        async Task Capture(string name)
        {
            await Frames(); await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var image = GetViewport().GetTexture().GetImage();
            Check(image.SavePng(Path.Combine(output, phase + "-" + name + ".png")) == Error.Ok, name + "_captured");
        }
        async Task Open()
        {
            KeyPress(Key.F5);
            await Until(() => _ui.OrdinarySkillsOpen, "f5_original_basic_page");
            await Mouse("OrdinaryCombatLifeTab");
            await Until(() => _ui.OrdinaryCraftingOpen && CraftingFresh && _pendingOrdinaryCrafting is null, "f5_saved_authority");
        }
        bool LearnedAuthority() => CraftingFresh && _cachedBusinessState is { Saved: true } actor &&
            _ordinaryCraftingState is { Adopted: true } craft && actor.Revision >= craft.ActorRevision &&
            actor.Skills.SequenceEqual(new[] { new BusinessSkill(1, 1, 1) });
        void LearnedRow(string label)
        {
            Check(CraftingFresh && _craftingConfirmed && _ordinaryCraftingState is { Adopted: true } && _cachedBusinessState is { Saved: true }, label + "_saved_adoption_proof");
            Check(_cachedBusinessState!.Skills.SequenceEqual(new[] { new BusinessSkill(1, 1, 1) }), label + "_exact_server_skill_1_1_1");
            Check(!Nodes(_ui).OfType<Label>().Any(l => l.IsVisibleInTree() && l.Text == "未学习"), label + "_no_stale_empty_title");
            Check(Rows().Length == 1 && Rows()[0].Name == "LifeSkillJournal_1" && Rows()[0].IsVisibleInTree(), label + "_one_original_list_row");
            Check(Rows()[0].TooltipText.Contains("GS生活技能 1") && Rows()[0].TooltipText.Contains("1 / 1") && Rows()[0].TooltipText.Contains("新增适配入口"), label + "_exact_level_max_and_new_adapter_label");
            Check(Nodes(_ui).OfType<Label>().Any(l => l.IsVisibleInTree() && l.Text == "家传技艺"), label + "_original_family_name");
            Check(Find<Button>("LifeSkillJournalPrevious").Disabled && Find<Button>("LifeSkillJournalNext").Disabled, label + "_no_fabricated_pages");
        }
        Check(DisplayServer.GetName() != "headless", "rendered_display");
        Check(_selected == 0 && _cachedBusinessState is null && _ordinaryCraftingState is null && Rows().Length == 0, "new_client_has_no_learning_cache");
        if (!cold)
        {
            Press("RegisterButton"); Find<LineEdit>("RegistrationUsername").Text = account; Find<LineEdit>("RegistrationPassword").Text = password; Press("RegisterConfirmButton");
            await Until(() => _authenticated && _adventureCatalog is { CanCreate: true } && Nodes(_ui).OfType<Button>().Any(b => b.Name == "CreateCharacterButton"), "register");
            Check(_adventureCatalog!.OwnedCharacters == 0, "fresh_account_has_no_imported_character");
            if (female) Press("CharacterBody_10212");
            Find<LineEdit>("CharacterName").Text = "生活" + Guid.NewGuid().ToString("N")[..8]; Press("CreateCharacterButton");
            await Until(() => _pendingAdventureCreate is null && Nodes(_ui).OfType<Button>().Any(b => b.Name == "EnterSelectedCharacter" && !b.Disabled), "ordinary_create");
        }
        else
        {
            Find<LineEdit>("Username").Text = account; Find<LineEdit>("Password").Text = password; Press("LoginButton");
            await Until(() => _authenticated && _ui.Page == "characters" && _adventureCatalog is not null, "cold_password_login");
            Check(_adventureCatalog!.OwnedCharacters == 1, "cold_account_retains_one_character");
        }
        Press("EnterSelectedCharacter");
        await Until(() => _inAdventure && _adventure.IsReady && _adventureWorld is not null && _adventureMovement is { Moving: false, Saved: true }, "ordinary_world");
        await Open();
        Check(_cachedBusinessState is { Level: 1, Cash: 0, CanContactLiFengShou: false } && _cachedBusinessState.Adventure?.Experience == 0, "ordinary_level_economy_and_npc_gate_unchanged");
        if (!cold)
        {
            Check(_ordinaryCraftingState is { Adopted: false, Stamina: 100, CanStart: true, Pending: null, LastReceipt: null } && _cachedBusinessState!.Skills.Count == 0, "fresh_preview_does_not_grant_learning");
            await Mouse("OrdinaryCraftingLifeTab");
            Check(Rows().Length == 0 && Nodes(_ui).OfType<Label>().Any(l => l.IsVisibleInTree() && l.Text == "未学习" && l.TooltipText == "尚未学习生活技能"), "original_list_empty_before_learning");
            await Capture("01-unlearned");
            KeyPress(Key.Escape); await Frames(); await Open();
            await Until(() => _ordinaryCraftingState?.CanStart == true && CraftingFresh &&
                _pendingOrdinaryCrafting is null && _pendingOrdinaryGrowth is null && _pendingStarterStory is null &&
                _pendingStarterTraining is null && _pendingNoviceHunting is null && _pendingAdventureMovement is null &&
                _adventureMovement is { Moving: false, Saved: true }, "production_start_input_ready");
            await Mouse("OrdinaryCraftingStart");
            await Until(() => received.Any(r => r.RequestOpcode == OrdinaryCraftingOp.Start && r.Accepted && r.Saved && r.State is { Adopted: true, Pending: not null }) && _pendingOrdinaryCrafting is null, "actual_start_saved_reply");
            Check(true, "actual_tcp_start_acknowledges_saved_learning");
            await Until(LearnedAuthority, "learned_actor_push");
            await Mouse("OrdinaryCraftingLifeTab"); LearnedRow("after_learning");
            await Until(() => _ordinaryCraftingState is { Pending: null, Stamina: 98, LastReceipt.Status: "completed" } && LearnedAuthority(), "production_timer_completion");
            Check(received.Any(r => r.Accepted && r.Saved && r.State?.LastReceipt?.Status == "completed"), "actual_tcp_completion_saved_reply");
        }
        else
        {
            Check(_ordinaryCraftingState is { Adopted: true, Pending: null, Stamina: 98, LastReceipt.Status: "completed" }, "cold_authority_retains_completed_learning");
            await Mouse("OrdinaryCraftingLifeTab");
        }
        await Until(LearnedAuthority, "current_saved_learned_authority");
        LearnedRow(cold ? "cold_relog" : "completed_learning");
        uint character = _selected; var actorSnapshot = _cachedBusinessState!; var craftSnapshot = _ordinaryCraftingState!;
        long item = craftSnapshot.LastReceipt!.ItemInstanceId;
        Check(item > 0, "retained_completed_item_identity");
        await Capture("02-learned-list");
        await Mouse("LifeSkillJournal_1");
        Check(Rows().Length == 0 && Find<Button>("OrdinaryCraftingStart").IsVisibleInTree(), "owned_family_returns_to_existing_recipe_controls");
        await Mouse("OrdinaryCraftingLifeTab"); LearnedRow("repeat_tab");
        KeyPress(Key.Escape); await Frames(); Check(!_ui.ModalOpen, "escape_closes_list");
        await Open(); await Mouse("OrdinaryCraftingLifeTab"); LearnedRow("reopened_list");
        KeyPress(Key.Escape); await Frames(); KeyPress(Key.I);
        await Until(() => _starterStoryView == "inventory" && _pendingStarterStory is null && _starterStoryReply?.State?.Items.Any(i => i.InstanceId == item) == true, "real_bag_product");
        Check(_starterStoryReply!.State!.Items.Count == 1, "one_product_no_duplicate_learning_grant");
        KeyPress(Key.Escape); await Frames(); KeyPress(Key.Escape);
        await Until(() => _selected == 0 && _ui.Page == "characters" && !_leaving, "leave_character");
        Check(_ordinaryCraftingState is null && Rows().Length == 0, "character_retirement_clears_learning_ui");
        Press("CharacterLogoutButton"); await Until(() => _ui.Page == "login" && !_logoutPending, "logout");
        Check(_cachedBusinessState is null && _ordinaryCraftingState is null && Rows().Length == 0, "logout_clears_all_learning_authority");
        OrdinaryCraftingObservedForQa = null;
        File.WriteAllText(Path.Combine(output, phase + "-report.json"), JsonSerializer.Serialize(new
        {
            Passed = true, Phase = phase, Female = female, Checks = checks, CharacterId = character,
            Skills = actorSnapshot.Skills, ActorRevision = actorSnapshot.Revision,
            Craft = craftSnapshot, ItemInstanceId = item,
            Authority = "Production BusinessMain + authenticated TCP + real server timer; no imported actor, direct state writes or synthetic replies",
            Limits = "NEW ordinary family1 adoption only; not ordinary skill3 NPC learning, source-original adoption, gathering or full parity"
        }, new JsonSerializerOptions { WriteIndented = true }));
        GD.Print($"LIFE_SKILL_LEARNING_LIVE_PASS {phase} {checks.Count}");
    }
}

using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.Business;

// Only the retained bag and item-tip controls create positive use intents.
// Genuine captured replies are redelivered solely as negative stale-owner probes.
public partial class BusinessMain
{
    internal async Task RunHeadgearUseLiveAcceptance()
    {
        string output = OS.GetEnvironment("HEADGEAR_UI_OUTPUT");
        string authPath = OS.GetEnvironment("HEADGEAR_UI_AUTH");
        bool cold = OS.GetEnvironment("HEADGEAR_UI_PHASE") == "cold";
        if (output.Length == 0 || authPath.Length == 0 || DisplayServer.GetName() == "headless")
            throw new InvalidOperationException("headgear_actual_display_and_private_fixture_required");
        Directory.CreateDirectory(output);
        using var auth = JsonDocument.Parse(File.ReadAllText(authPath));
        string account = auth.RootElement.GetProperty("username").GetString()!;
        string password = auth.RootElement.GetProperty("password").GetString()!;
        uint character = auth.RootElement.GetProperty("characterId").GetUInt32();
        string gender = auth.RootElement.GetProperty("gender").GetString()!;
        int choice = gender == "male" ? 2 : 38;
        List<string> checks = []; List<StarterStoryReply> replies = [];
        StarterStoryObservedForQa = reply => replies.Add(reply);
        void Check(bool value, string label)
        { if (!value) throw new InvalidOperationException(label); checks.Add(label); GD.Print("HEADGEAR_UI_CHECK " + label); }
        async Task Frame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        async Task Frames() { for (int n = 0; n < 4; n++) await Frame(); }
        async Task Until(Func<bool> condition, string label, int seconds = 90)
        {
            var deadline = DateTime.UtcNow.AddSeconds(seconds);
            while (!condition()) { if (DateTime.UtcNow > deadline) throw new TimeoutException(label); await Frame(); }
        }
        IEnumerable<Node> Tree(Node root)
        { if (root.IsQueuedForDeletion()) yield break; yield return root; foreach (var child in root.GetChildren()) foreach (var node in Tree(child)) yield return node; }
        T Find<T>(string name) where T : Node => Tree(_ui).OfType<T>().Single(n => n.Name == name);
        void Press(string name)
        {
            var button = Find<Button>(name);
            Check(button.IsVisibleInTree() && !button.Disabled, "available_original_callback_" + name);
            button.EmitSignal(BaseButton.SignalName.Pressed);
        }
        void KeyPress(Key key)
        {
            GetViewport().GuiReleaseFocus();
            Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = true });
            Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = false });
        }
        async Task<Button> Pointer(string name)
        {
            var button = Find<Button>(name); var point = button.GetGlobalTransformWithCanvas() * (button.Size / 2);
            Check(button.IsVisibleInTree() && !button.Disabled && GetViewport().GetVisibleRect().HasPoint(point), "actual_pointer_target_" + name);
            GetViewport().GuiReleaseFocus();
            GetViewport().PushInput(new InputEventMouseMotion { Position = point, GlobalPosition = point }, true);
            GetViewport().PushInput(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, ButtonMask = MouseButtonMask.Left, Pressed = true }, true);
            await Frame();
            GetViewport().PushInput(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = false }, true);
            return button;
        }
        async Task Capture(string name)
        {
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var image = GetViewport().GetTexture().GetImage();
            Check(image.SavePng(Path.Combine(output, name + ".png")) == Error.Ok, "actual_render_capture_" + name);
        }
        async Task Enter(uint id)
        {
            await Until(() => _authenticated && _ui.Page == "characters" && _adventureCatalog is not null, "authenticated_character_list");
            Press("SelectCharacter_" + id); Press("EnterSelectedCharacter");
            await Until(() => _inAdventure && _adventure.IsReady && _adventureWorld is not null && _adventureMovement is { Moving: false, Saved: true }, "actual_world_ready");
            Check(_selected == id, "selected_authoritative_character_" + id);
        }
        async Task Login()
        {
            Find<LineEdit>("Username").Text = account; Find<LineEdit>("Password").Text = password; Press("LoginButton");
            await Enter(character);
        }
        async Task Bag()
        {
            await Until(() => CanSendStarterStory(StarterStoryOp.StateRequest) && _pendingOrdinaryGrowth is null, "bag_controller_ready");
            KeyPress(Key.I);
            await Until(() => _starterStoryView == "inventory" && _pendingStarterStory is null && _starterStoryReply?.InventoryContext is not null && _ui.ModalOpen, "owned_inventory_reply");
            await Frames();
            Check(Tree(_ui).OfType<SourcePrefabView>().Any(p => p.SourcePath.EndsWith("/RoleBagForm.prefab", StringComparison.Ordinal)), "retained_original_bag_form");
            Check(SourceRolePreview.LivePreviews == 1, "single_owned_bag_preview");
        }
        async Task CloseBag()
        {
            KeyPress(Key.Escape);
            await Until(() => !_ui.ModalOpen && _starterStoryView == "" && _pendingStarterStory is null, "bag_dismissed");
            await Frames(); Check(SourceRolePreview.LivePreviews == 0, "dismiss_releases_preview");
        }
        async Task LogoutOriginal()
        {
            if (_ui.ModalOpen) await CloseBag();
            KeyPress(Key.Escape); await Until(() => _selected == 0 && _ui.Page == "characters" && !_leaving, "actual_character_leave");
            Press("CharacterLogoutButton"); await Until(() => _ui.Page == "login" && !_logoutPending && !_authenticated, "actual_logout");
        }
        Callable[] Callbacks(Button button) => button.GetSignalConnectionList(BaseButton.SignalName.Pressed).Select(c => c["callable"].AsCallable()).ToArray();
        void Invoke(IEnumerable<Callable> callbacks) { foreach (var callback in callbacks) callback.Call(); }
        void Report(bool passed, Exception? error = null)
        {
            File.WriteAllText(Path.Combine(output, "live-report.json"), JsonSerializer.Serialize(new
            {
                passed, error = error?.Message, phase = cold ? "cold" : "use", gender, choice, character, checks,
                replies = replies.Select(r => new { r.RequestOpcode, r.Accepted, r.Saved, r.WasReplay, r.Code, character = r.State?.CharacterId, revision = r.State?.Revision }),
                input = "Actual engine pointer press/release on retained bag item and original Use control; source login callbacks; no human mouse claim",
                authority = "Fresh earned281 fixture committed and hashed before UI; production TCP; no grant, task, actor or inventory injection",
                lateProbe = "Captured genuine reply redelivered locally only after owner cancellation, relog or actual actor switch",
                display = DisplayServer.GetName()
            }, new JsonSerializerOptions { WriteIndented = true }));
        }
        try
        {
            await Login(); await Bag();
            Check(_starterStoryReply!.State!.Tasks.Any(t => t.TaskId == 281 && t.Completed), "actual281_completed_before_UI");
            if (cold)
            {
                var cap = _starterStoryReply.State.Items.Single(i => i.Genre == 0 && i.Detail == 103 && i.Particular == choice);
                Check(cap.BagCell >= 0 && cap.EquipmentSlot == 0 && cap.Quantity == 1 && cap.Weight == 5 && cap.RequiredLevel == 8, "cold_exact_owned_unequipped_cap");
                Check(_starterStoryReply.State.Items.All(i => !(i.Genre == 2 && i.Detail == 96 && i.Particular == 79)), "cold_no_consumed_bag_resurrection");
                await Pointer("StarterBagItem_" + cap.InstanceId); await Frames();
                Check(!Tree(_ui).OfType<Button>().Any(b => b.IsVisibleInTree() && (b.Name.ToString().StartsWith("StarterUseHeadgear_") || b.Name.ToString().StartsWith("StarterEquipItem_"))), "cold_cap_has_no_use_or_equip_action");
                await Capture("cold-original-bag-cap-tooltip"); await LogoutOriginal(); Report(true); return;
            }
            var before = _starterStoryReply.State;
            var bag = before.Items.Single(i => i.Genre == 2 && i.Detail == 96 && i.Particular == 79);
            Check(bag.BagCell >= 0 && bag.Quantity == 1, "actual_earned281_bag_ready");
            await Pointer("StarterBagItem_" + bag.InstanceId); await Frames();
            var cancelled = Callbacks(Find<Button>("StarterUseHeadgear_" + bag.InstanceId));
            Check(cancelled.Length > 0, "original_use_callback_bound");
            await Capture("before-use-original-item-tip"); await CloseBag(); await Bag();
            var currentBefore = WireJson.Encode(_starterStoryReply!.State!); Invoke(cancelled); await Frames();
            Check(_pendingStarterStory is null && currentBefore.SequenceEqual(WireJson.Encode(_starterStoryReply.State!)), "cancelled_use_callback_cannot_acquire_new_bag");
            await Pointer("StarterBagItem_" + bag.InstanceId); await Frames();
            var useCallbacks = Callbacks(Find<Button>("StarterUseHeadgear_" + bag.InstanceId));
            var world = _adventure.Player!; string model = world.ModelPath; var transform = world.Transform;
            var button = await Pointer("StarterUseHeadgear_" + bag.InstanceId);
            var pending = _pendingStarterStory;
            Check(pending is { Opcode: StarterStoryOp.UseHeadgear }, "actual_Use_pointer_owns_pending_request");
            Invoke(useCallbacks);
            Check(ReferenceEquals(pending, _pendingStarterStory), "repeated_use_during_pending_cannot_send_second_intent");
            await Until(() => _pendingStarterStory is null && replies.Any(r => r.RequestOpcode == StarterStoryOp.UseHeadgear && r.Accepted && r.Saved && !r.WasReplay), "original_use_reply_accepted_by_inventory_token", 20);
            await Until(() => _cachedBusinessState?.Adventure?.Revision == _starterStoryReply?.State?.Revision, "saved_actor_snapshot_caught_up");
            await Frames(); var after = _starterStoryReply!.State!;
            var capAfter = after.Items.Single(i => i.Genre == 0 && i.Detail == 103 && i.Particular == choice);
            Check(after.Items.Count == before.Items.Count && after.Items.All(i => i.InstanceId != bag.InstanceId) && capAfter.BagCell == bag.BagCell && capAfter.Quantity == 1, "one_bag_atomically_replaced_in_same_cell");
            Check(after.CurrentWeight == before.CurrentWeight + 5 && after.Level == before.Level && after.Experience == before.Experience && after.Cash == before.Cash, "only_weight_changes_no_level_EXP_or_cash");
            Check(capAfter.EquipmentSlot == 0 && ReferenceEquals(world, _adventure.Player) && world.ModelPath == model && world.Transform.IsEqualApprox(transform), "no_autoequip_or_world_appearance_change");
            Check(replies.Count(r => r.RequestOpcode == StarterStoryOp.UseHeadgear && r.Accepted && !r.WasReplay) == 1, "exactly_one_committed_UI_use_reply");
            await Capture("after-use-original-bag"); await Pointer("StarterBagItem_" + capAfter.InstanceId); await Frames();
            Check(!Tree(_ui).OfType<Button>().Any(b => b.IsVisibleInTree() && (b.Name.ToString().StartsWith("StarterUseHeadgear_") || b.Name.ToString().StartsWith("StarterEquipItem_"))), "cap_tip_has_no_use_or_equip_action");
            await Capture("after-use-cap-tooltip");
            var genuine = replies.Last(r => r.RequestOpcode == StarterStoryOp.UseHeadgear && r.Accepted && !r.WasReplay);
            void Late() { HandleStarterStoryPacket(new Packet(StarterStoryOp.Reply, WireJson.Encode(genuine))); Invoke(useCallbacks); }
            await CloseBag(); Late(); await Frames();
            Check(!_ui.ModalOpen && _starterStoryView == "" && _pendingStarterStory is null, "closed_owner_rejects_genuine_late_reply_and_callback");
            await Until(() => CanSendStarterStory(StarterStoryOp.StateRequest) && _pendingOrdinaryGrowth is null, "newer_bag_request_ready");
            Press("StarterOpenInventory"); var newerPending = _pendingStarterStory;
            Check(newerPending is { Opcode: StarterStoryOp.StateRequest } && newerPending.Id != genuine.RequestId, "newer_actual_bag_request_pending");
            Late();
            Check(ReferenceEquals(newerPending, _pendingStarterStory), "old_use_reply_cannot_retire_newer_pending_bag_request");
            await Until(() => _pendingStarterStory is null && _starterStoryView == "inventory" && _starterStoryReply?.InventoryContext is not null, "newer_bag_reply_retains_ownership");
            await CloseBag();
            for (int round = 0; round < 2; round++)
            {
                await Bag(); var held = _starterStoryReply; Late(); await Frames();
                Check(ReferenceEquals(held, _starterStoryReply) && _starterStoryReply!.State!.Items.Any(i => i.InstanceId == capAfter.InstanceId), "reopen_rejects_prior_owner_" + round);
                await CloseBag();
            }
            await LogoutOriginal(); await Login(); Late(); await Frames();
            Check(_selected == character && !_ui.ModalOpen && _pendingStarterStory is null, "relogin_rejects_old_reply_owner");
            await Bag(); Check(_starterStoryReply!.State!.Items.Any(i => i.InstanceId == capAfter.InstanceId), "same_account_relogin_keeps_cap");
            await Capture("relogin-owned-cap"); await CloseBag();
            KeyPress(Key.Escape); await Until(() => _ui.Page == "characters" && !_leaving && _adventureCatalog is { Enabled: true, CanCreate: true } && _pendingAdventureCatalog is null, "switch_actor_selector");
            Press("OpenCharacterCreate"); await Until(() => _ui.FindChild("CreateCharacterButton", true, false) is Button, "second_actor_creator");
            Find<LineEdit>("CharacterName").Text = "迟到回执" + Guid.NewGuid().ToString("N")[..6]; Press("CreateCharacterButton");
            await Until(() => _pendingAdventureCreate is null && _ui.FindChild("EnterSelectedCharacter", true, false) is Button { Disabled: false }, "second_normal_actor_saved");
            Press("EnterSelectedCharacter"); await Until(() => _inAdventure && _adventure.IsReady && _adventureMovement is { Moving: false, Saved: true }, "second_actor_world");
            Check(_selected != character && _cachedBusinessState!.Adventure!.Experience == 0, "different_real_fresh_actor_selected");
            var actor = WireJson.Encode(_cachedBusinessState!); Late(); await Frames();
            Check(!_ui.ModalOpen && _pendingStarterStory is null && actor.SequenceEqual(WireJson.Encode(_cachedBusinessState!)), "late_old_character_reply_cannot_replace_new_actor");
            await Bag(); Late(); await Frames();
            Check(_starterStoryReply!.State!.CharacterId == _selected && _starterStoryReply.State.Items.All(i => i.Detail != 103), "new_actor_bag_never_receives_former_cap");
            await Capture("different-actor-stale-reply-guard"); await LogoutOriginal(); Report(true);
        }
        catch (Exception error) { Report(false, error); throw; }
        finally { StarterStoryObservedForQa = null; }
    }
}

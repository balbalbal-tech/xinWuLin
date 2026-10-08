using Godot;
using Jianxia2.Shared;
using System.Text.Json;
using System.Security.Cryptography;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private async Task RunOrdinaryGrowthLiveAcceptance(string output)
    {
        List<string> checks = []; List<OrdinaryGrowthReply> replies = []; List<object> captures = [];
        void Check(bool condition, string name)
        { if (!condition) throw new InvalidOperationException("ordinary_growth_live:" + name); checks.Add(name); GD.Print("PASS ORDINARY_GROWTH_LIVE " + name); }
        async Task Frame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        async Task Frames(int count = 3) { for (int i = 0; i < count; i++) await Frame(); }
        async Task Until(Func<bool> condition, string name)
        {
            var end = DateTime.UtcNow.AddSeconds(30);
            while (!condition()) { if (DateTime.UtcNow >= end) throw new TimeoutException("ordinary_growth_live:" + name); await Frame(); }
        }
        IEnumerable<Node> Nodes(Node root)
        {
            if (root.IsQueuedForDeletion()) yield break;
            yield return root; foreach (var child in root.GetChildren()) foreach (var node in Nodes(child)) yield return node;
        }
        Button Button(string name) => Nodes(_ui).OfType<Button>().Single(b => b.Name == name);
        void KeyPress(Key key)
        {
            GetViewport().GuiReleaseFocus();
            Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = true });
            Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = false });
        }
        async Task Close()
        {
            if (_ui.ModalOpen || _starterStoryView != "") KeyPress(Key.Escape);
            await Until(() => !_ui.ModalOpen && _starterStoryView == "" && _pendingStarterStory is null, "close-modal"); await Frames();
        }
        async Task Inventory()
        {
            await Close(); KeyPress(Key.I);
            await Until(() => _ui.ModalOpen && _starterStoryView == "inventory" && _pendingStarterStory is null, "open-original-bag");
            await Until(() => _ui.OrdinaryGrowthCanUpgrade || _ordinaryGrowthState is { Level: 8 }, "bag-growth-authority");
        }
        async Task Mouse(Button button)
        {
            var point = button.GetGlobalTransformWithCanvas() * (button.Size / 2);
            Check(button.IsVisibleInTree() && !button.Disabled && GetViewport().GetVisibleRect().HasPoint(point), button.Name + "-visible-real-target");
            GetViewport().GuiReleaseFocus();
            GetViewport().PushInput(new InputEventMouseMotion { Position = point, GlobalPosition = point }, true);
            GetViewport().PushInput(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, ButtonMask = MouseButtonMask.Left, Pressed = true }, true);
            await Frames(2);
            GetViewport().PushInput(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = false }, true);
        }
        async Task Capture(string name)
        {
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var pixels = GetViewport().GetTexture().GetImage();
            Check(pixels.SavePng(Path.Combine(output, name + ".png")) == Error.Ok, name + "-saved");
            captures.Add(new { Name = name, PixelSha256 = Convert.ToHexString(SHA256.HashData(pixels.GetData())).ToLowerInvariant() });
        }
        OrdinaryGrowthObservedForQa = reply => replies.Add(reply);
        await Close();
        await Until(() => _ordinaryGrowthState is { Level: 1, Experience: 1110, Potential: 0, NextCost: 10, CanUpgrade: true } && _ui.OrdinaryGrowthCanUpgrade, "real-earned278-growth-view");
        var originalStory = _starterStoryReply!.State!;
        var originalActor = _cachedBusinessState!;
        int hp = _ordinaryGrowthPlayer!.Hp, maxHp = _ordinaryGrowthPlayer.MaxHp;
        Check(originalStory.Cash == 850 && originalStory.Tasks.All(t => t.Completed), "real1110EXP850cash-earned-from-source278");
        await Inventory(); await Capture("ordinary-growth-01-earned1110-bag"); await Close();
        for (int target = 2; target <= 8; target++)
        {
            if (target % 2 == 1) await Inventory(); else await Close();
            await Until(() => _ui.OrdinaryGrowthCanUpgrade && _pendingOrdinaryGrowth is null, "source-upgrade-eligible");
            var before = _ordinaryGrowthState!; int count = replies.Count(r => r.RequestOpcode == OrdinaryGrowthOp.Upgrade && r.Accepted && !r.WasReplay);
            string name = target % 2 == 0 ? "OrdinaryManualLevelUp" : "OrdinaryBagLevelUp";
            await Mouse(Button(name));
            // A second actual press before timer completion cannot create a purchase.
            if (GodotObject.IsInstanceValid(Button("OrdinaryManualLevelUp"))) Check(!_ui.OrdinaryGrowthCanUpgrade, "busy-or-timer-disables-doubleclick:" + target);
            await Until(() => _ordinaryGrowthState?.Level == target && _pendingOrdinaryGrowth is null, "one-level-confirmed");
            Check(_ordinaryGrowthState!.Experience == before.Experience - before.NextCost && _ordinaryGrowthState.Potential == before.Potential + 3,
                "server-source-one-level-arithmetic:" + target);
            Check(_ordinaryGrowthPlayer!.Hp == hp && _ordinaryGrowthPlayer.MaxHp == maxHp, "no-autoheal-or-HP-refresh:" + target);
            if (target == 2) await Capture("ordinary-growth-02-hud-upgrade");
            await Until(() => _ordinaryGrowthState is { PendingTimer: false } && _pendingOrdinaryGrowth is null, "one-shot-timer-completed");
            Check(replies.Count(r => r.RequestOpcode == OrdinaryGrowthOp.Upgrade && r.Accepted && !r.WasReplay) == count + 1, "one-request-one-purchase:" + target);
        }
        await Until(() => _starterStoryReply?.State is { Level: 8, Experience: 146 } && _cachedBusinessState is { Level: 8 }, "canonical-story-and-actor-refresh");
        var final = _ordinaryGrowthState!;
        Check(final is { Level: 8, Experience: 146, Potential: 21, NextCost: 643, CanUpgrade: false, PendingTimer: false } && !_ui.OrdinaryGrowthCanUpgrade, "normal-earned-limit8-and-insufficient643");
        Check(_starterStoryReply!.State!.Cash == 850 && JsonSerializer.Serialize(_starterStoryReply.State.Items) == JsonSerializer.Serialize(originalStory.Items), "source-owned-inventory-cash-preserved");
        // Delayed real snapshots captured from the earlier genuine journey must
        // not overwrite either canonical revision stream. No synthetic success.
        Check(!OrdinaryGrowthActorObserved(originalActor) && !OrdinaryGrowthStoryCurrent(originalStory), "earlier-genuine-actor-and-story-snapshots-retired");
        await Inventory();
        Check(_ui.OrdinaryGrowthText.Contains("等级 8", StringComparison.Ordinal) && _ui.OrdinaryGrowthText.Contains("潜能 21", StringComparison.Ordinal) &&
            _ui.OrdinaryGrowthText.Contains("经验 146", StringComparison.Ordinal) && _ui.OrdinaryGrowthText.Contains("643", StringComparison.Ordinal), "authoritative-cost-potential-EXP-readable-in-bag");
        foreach (var field in new[] { (Name: "$FittingLabel", Value: "8"), (Name: "$CharmLabel", Value: "21") })
        {
            var owner = Nodes(_ui).OfType<Control>().Single(n => n.HasMeta("unity_name") && n.GetMeta("unity_name").AsString() == field.Name);
            var label = owner.GetChildren().OfType<Label>().Single();
            var bounds = label.GetGlobalRect(); var viewport = GetViewport().GetVisibleRect();
            Check(label.IsVisibleInTree() && label.Text == field.Value && label.GetThemeFontSize("font_size") * Math.Abs(label.GetGlobalTransformWithCanvas().Scale.Y) >= 14 &&
                viewport.HasPoint(bounds.Position) && viewport.HasPoint(bounds.End), "actual-original-stat-row-visible-readable:" + field.Name);
        }
        await Capture("ordinary-growth-03-level8-potential21-bag");
        await Close(); await Inventory(); Check(!_ui.OrdinaryGrowthCanUpgrade && Button("OrdinaryBagLevelUp").Disabled, "close-reopen-retains-insufficient-exp-state");
        File.WriteAllText(Path.Combine(output, "ordinary-growth-live-report.json"), JsonSerializer.Serialize(new { Passed = true, Checks = checks, Captures = captures,
            Final = final, Hp = hp, MaxHp = maxHp, ActualManualPurchases = 7, OriginalResource = "MainWindow/$Manuallevelup",
            Input = "Actual engine mouse presses on recovered HUD and bag buttons after fresh original261–278 journey",
            FullOriginalSkillCount = 0, OriginalGsExecuted = false }, new JsonSerializerOptions { WriteIndented = true }));
        OrdinaryGrowthObservedForQa = null;
    }
}

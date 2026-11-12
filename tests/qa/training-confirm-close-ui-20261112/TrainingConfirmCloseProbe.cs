using Godot;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;

// Source-only until separately compiled and accepted. Actual NEW training View,
// real reducer and exact Main Open/Refresh/Close, with named local suppliers.
// Synthetic committed replies are never evidence of Host/Store persistence.
public partial class TrainingConfirmCloseProbe : Node
{
    private int cases, assertions, pointerBytes;
    private NewConfiguredWorldMain? active;
    private static string H(char c) => new(c, 64);
    private static void Need(bool ok, string why)
    { if (!ok) throw new InvalidDataException(why); }
    private void A(bool ok, string name)
    {
        Need(ok, name); assertions++;
        GD.Print("ASSERT " + active!.TestCase + " " + name + " PASS");
    }
    private static IEnumerable<Node> Nodes(Node root)
    {
        yield return root;
        foreach (Node child in root.GetChildren())
            foreach (Node nested in Nodes(child)) yield return nested;
    }
    private async Task Frames(bool pump = true)
    {
        for (int i = 0; i < 4; i++)
        {
            if (pump && active is not null && GodotObject.IsInstanceValid(active) && !active.IsQueuedForDeletion())
                active.TestPump();
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        }
    }
    private static Button Button(NewTrainingEquipmentView view, string role) =>
        Nodes(view).OfType<Button>().Single(b => b.Name == "NewTrainingEquipment" + role &&
            GodotObject.IsInstanceValid(b) && !b.IsQueuedForDeletion());
    private static Label Body(NewTrainingEquipmentView view) =>
        Nodes(view).OfType<Label>().Single(l => l.Name == "NewTrainingEquipmentBody" &&
            GodotObject.IsInstanceValid(l) && !l.IsQueuedForDeletion());
    private bool Eligible(Button button, Vector2 point, bool disabled)
    {
        if (!GodotObject.IsInstanceValid(button) || button.IsQueuedForDeletion() ||
            !button.IsVisibleInTree() || button.Disabled != disabled ||
            button.MouseFilter == Control.MouseFilterEnum.Ignore ||
            !GetViewport().GetVisibleRect().HasPoint(point)) return false;
        var t = button.GetGlobalTransformWithCanvas();
        if (!float.IsFinite(t.Determinant()) || Mathf.Abs(t.Determinant()) < .000001f) return false;
        if (!new Rect2(Vector2.Zero, button.Size).HasPoint(t.AffineInverse() * point)) return false;
        for (Node? n = button.GetParent(); n is not null; n = n.GetParent())
            if (n is Control c && c.ClipContents)
            {
                var x = c.GetGlobalTransformWithCanvas();
                if (!float.IsFinite(x.Determinant()) || Mathf.Abs(x.Determinant()) < .000001f ||
                    !new Rect2(Vector2.Zero, c.Size).HasPoint(x.AffineInverse() * point)) return false;
            }
        return true;
    }
    private void Diagnostic(Button button, Vector2 at, string phase)
    {
        var bounds = button.GetGlobalTransformWithCanvas() * new Rect2(Vector2.Zero, button.Size);
        string row = JsonSerializer.Serialize(new {
            kind = "training_pointer", testCase = active?.TestCase, phase, target = button.Name.ToString(),
            visible = button.IsVisibleInTree(), button.Disabled,
            bounds = new[] { bounds.Position.X, bounds.Position.Y, bounds.Size.X, bounds.Size.Y },
            viewport = new[] { GetViewport().GetVisibleRect().Size.X, GetViewport().GetVisibleRect().Size.Y },
            point = new[] { at.X, at.Y }, hovered = GetViewport().GuiGetHoveredControl()?.GetPath().ToString()
        });
        pointerBytes += System.Text.Encoding.UTF8.GetByteCount(row) + 1;
        Need(pointerBytes <= 16384, "pointer_diagnostic_total_16KiB"); GD.Print(row);
    }
    private async Task<Vector2> Hover(Button button, bool disabled = false)
    {
        Need(GodotObject.IsInstanceValid(button) && !button.IsQueuedForDeletion(), "pointer_target_live");
        var bounds = button.GetGlobalTransformWithCanvas() * new Rect2(Vector2.Zero, button.Size);
        var viewport = GetViewport().GetVisibleRect();
        Need(bounds.Size.X > 0 && bounds.Size.Y > 0 &&
            float.IsFinite(bounds.Position.X) && float.IsFinite(bounds.Position.Y) &&
            float.IsFinite(bounds.Size.X) && float.IsFinite(bounds.Size.Y) &&
            viewport.Encloses(bounds), "full_native_button_inside_viewport");
        Vector2 at = bounds.GetCenter();
        Need(Eligible(button, at, disabled), "pointer_pre_motion_eligible");
        GetViewport().PushInput(new InputEventMouseMotion { Position = at, GlobalPosition = at }, true);
        await Frames();
        Diagnostic(button, at, disabled ? "disabled_hover" : "enabled_hover");
        Need(ReferenceEquals(GetViewport().GuiGetHoveredControl(), button) &&
            Eligible(button, at, disabled), "actual_exact_button_owns_hover");
        return at;
    }
    private void Mouse(Button button, Vector2 at, bool down, bool disabled)
    {
        Need(ReferenceEquals(GetViewport().GuiGetHoveredControl(), button) &&
            Eligible(button, at, disabled), "actual_pointer_gate_before_event");
        GetViewport().PushInput(new InputEventMouseButton {
            Position = at, GlobalPosition = at, ButtonIndex = MouseButton.Left, Pressed = down
        }, true);
    }
    private async Task Click(Button button, bool disabled = false)
    {
        var at = await Hover(button, disabled);
        Mouse(button, at, true, disabled);
        // Do not pump or rewrite Enabled before the real release.
        Mouse(button, at, false, disabled);
        await Frames();
    }
    private async Task<int> DoubleConfirmBeforeRefresh(Button button)
    {
        var at = await Hover(button);
        int pressed = 0;
        void ObservedNativePressed() => pressed++;
        button.Pressed += ObservedNativePressed; // Observe actual signal, never emit it.
        try
        {
            // Both complete input cycles are deliberately within one fixture pump gap.
            // Real Main callback consumes capability synchronously but does not Present.
            Mouse(button, at, true, false); Mouse(button, at, false, false);
            Mouse(button, at, true, false); Mouse(button, at, false, false);
            Diagnostic(button, at, "two_complete_clicks_before_fixture_refresh");
            return pressed;
        }
        finally { button.Pressed -= ObservedNativePressed; }
    }
    private void RequireFont()
    {
        const string path = "res://assets/fonts/simhei.ttf";
        using var f = Godot.FileAccess.Open(path, Godot.FileAccess.ModeFlags.Read);
        Need(f is not null && f.GetLength() == 9753388UL, "original_font_size");
        byte[] b = f!.GetBuffer(9753388);
        Need(b.LongLength == 9753388 && f.GetLength() == 9753388UL &&
            Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant() ==
            "aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8",
            "original_font_exact_bytes");
    }
    private static NewTrainingEquipmentSnapshot Snapshot(NewTrainingEquipmentClientContext c, bool equipped, bool after) =>
        new(c.Owner, NewTrainingEquipmentProtocol.SchemaVersion, NewTrainingEquipmentProtocol.StorageProfile,
            NewTrainingEquipmentProtocol.PolicySha256, after ? 11 : 10, H(after ? 'b' : 'a'), H('c'),
            NewTrainingEquipmentProtocol.RawKey, NewTrainingEquipmentProtocol.DisplayItemType, 1, true, equipped,
            H('d'), H(after ? 'f' : 'e'), NewTrainingEquipmentProtocol.DamagePolicySha256,
            // Synthetic legal input range, not a claim to reproduce server item construction.
            NewTrainingEquipmentProtocol.UnarmedBaseDamage + (equipped ? NewTrainingEquipmentProtocol.SourceWeaponMinimum : 0),
            NewTrainingEquipmentProtocol.UnarmedBaseDamage + (equipped ? NewTrainingEquipmentProtocol.SourceWeaponMinimum : 0),
            NewTrainingEquipmentProtocol.UnarmedBaseDamage + (equipped ? NewTrainingEquipmentProtocol.SourceWeaponMaximum : 0));
    private static NewTrainingEquipmentReply Reply(NewTrainingEquipmentRequest request, string code,
        NewTrainingEquipmentSnapshot state, NewTrainingEquipmentPrompt? prompt = null) =>
        new(1, NewTrainingEquipmentProtocol.Mode, request.RequestId, true, code, state, prompt);
    private static bool Exact(NewTrainingEquipmentRequest r, NewTrainingEquipmentClientContext c, long id,
        NewTrainingEquipmentOperation op, NewTrainingEquipmentAction action) =>
        r.RequestId == id && r.Operation == op && r.Action == action && r.Owner == c.Owner &&
        r.Default1267 is null && r.Version == 1 && r.Mode == NewTrainingEquipmentProtocol.Mode && r.NpcEntity == 0;

    private async Task Case(NewTrainingEquipmentAction action)
    {
        string name = action == NewTrainingEquipmentAction.Equip ? "equip_confirm_close_late" : "unequip_confirm_close_late";
        var host = new NewConfiguredWorldMain { Name = "TrainingUiFixture" };
        active = host; AddChild(host); host.TestSetup(name);
        int beforeAssertions = assertions;
        Exception? failure = null;
        try
        {
            var c = host.TestContext;
            bool initiallyEquipped = action == NewTrainingEquipmentAction.Unequip;
            var before = Snapshot(c, initiallyEquipped, false);
            var committed = Snapshot(c, !initiallyEquipped, true);
            Need(NewTrainingEquipmentProtocol.SnapshotShape(before) &&
                NewTrainingEquipmentProtocol.SnapshotShape(committed), "legal_synthetic_snapshot_setup");
            host.TestExplicitOpen(); await Frames();
            Need(host.TestRequests.Count == 1 &&
                Exact(host.TestRequests[0], c, 1, NewTrainingEquipmentOperation.Read, NewTrainingEquipmentAction.None) &&
                host.TestAllOpenSinks(1), "real_open_read1_setup");
            var initial = host.TestSupplyReply(Reply(host.TestRequests[0], "state", before));
            await Frames();
            var view = host.TestView; var text = Body(view);
            Need(initial.Visible && !initial.AcceptedCommit && host.TestState.Last == before &&
                view.IsVisibleInTree() && text.Text.Contains("总持有 1", StringComparison.Ordinal), "initial_actual_view");
            var font = text.GetThemeFont("font");
            Need(font is FontFile ff && !ff.AllowSystemFallback &&
                ff.GetMeta("source_font_path").AsString() == "res://assets/fonts/simhei.ttf" &&
                ff.GetMeta("source_font_sha256").AsString() == "aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8",
                "actual_primary_source_font");
            Need(Button(view, "Claim").Disabled && Button(view, "ReturnInventory").Disabled &&
                Button(view, initiallyEquipped ? "Equip" : "Unequip").Disabled, "out_of_scope_actions_disabled");

            await Click(Button(view, initiallyEquipped ? "Unequip" : "Equip"));
            var prepare = host.TestRequests.Last();
            A(host.TestRequests.Count == 2 && Exact(prepare, c, 2, NewTrainingEquipmentOperation.Prepare, action) &&
                prepare.ExpectedStoreRevision == 10 && prepare.ExpectedAggregateSha == H('a') &&
                prepare.Ticket == Guid.Empty && host.TestState.MutationPending && !host.TestState.ConfirmPending &&
                !host.TestRequests.Any(r => r.Operation == NewTrainingEquipmentOperation.Confirm),
                "01_real_action_only_prepare");
            var ticket = Guid.Parse(initiallyEquipped ? "22222222-2222-4222-8222-222222222222" : "11111111-1111-4111-8111-111111111111");
            var prepared = host.TestSupplyReply(Reply(prepare, "prepared", before,
                new(ticket, action, 10000, NewTrainingEquipmentProtocol.Notice)));
            await Frames();
            var confirmButton = Button(view, "Confirm");
            Need(prepared.Visible && !prepared.AcceptedCommit && !confirmButton.Disabled &&
                confirmButton.Text == (initiallyEquipped ? "确认卸下这一件" : "确认装备这一件"),
                "prepared_real_confirm_label");
            int actualPresses = await DoubleConfirmBeforeRefresh(confirmButton);
            var confirm = host.TestRequests.Last();
            A(actualPresses == 2 && host.TestRequests.Count == 3 &&
                Exact(confirm, c, 3, NewTrainingEquipmentOperation.Confirm, action) &&
                confirm.ExpectedStoreRevision == 10 && confirm.ExpectedAggregateSha == H('a') &&
                confirm.Ticket == ticket && host.TestState.ConfirmPending &&
                host.TestState.PromptAction == NewTrainingEquipmentAction.None && host.TestState.Last == before,
                "02_two_real_clicks_one_consumed_confirm");
            await Frames();
            Need(confirmButton.Disabled, "actual_refresh_disabled_confirm");
            int disabledSignals = 0; void DisabledPressed() => disabledSignals++;
            confirmButton.Pressed += DisabledPressed;
            try { await Click(confirmButton, true); }
            finally { confirmButton.Pressed -= DisabledPressed; }
            A(disabledSignals == 0 && confirmButton.Disabled && host.TestRequests.Count == 3 &&
                host.TestState.ConfirmPending && !host.TestState.OutcomeUnknown,
                "03_disabled_real_click_no_signal_or_request");

            long oldView = host.TestState.ViewGeneration;
            await Click(Button(view, "Close"));
            A(!view.Visible && !view.IsVisibleInTree() && !host.TestState.IsOpen &&
                host.TestState.ViewGeneration > oldView && host.TestState.ConfirmPending &&
                host.TestRequests.Count == 3 && !host.TestRequests.Any(r => r.Operation == NewTrainingEquipmentOperation.Cancel),
                "04_real_close_preserves_pending_no_cancel");
            GD.Print("CONTROLLED_REPLY_BOUNDARY " + name +
                " synthetic matched Confirm3; client correlation only; no Host/Store persistence");
            var late = host.TestSupplyReply(Reply(confirm, "committed", committed));
            await Frames();
            A(!late.Visible && late.AcceptedCommit && !view.Visible && !host.TestState.IsOpen &&
                !host.TestState.Pending && !host.TestState.OutcomeUnknown && !host.TestState.Faulted &&
                host.TestState.Last == committed && host.TestState.VerifiedSnapshot?.State == committed &&
                host.TestRequests.Count == 3,
                "05_correlated_late_reply_stays_hidden");
            host.TestExplicitOpen();
            Need(host.TestState.Last is null && host.TestRequests.Count == 4 &&
                !Body(view).Text.Contains("并保存", StringComparison.Ordinal), "fresh_read_pending_no_stale_success");
            var read = host.TestRequests.Last();
            Need(Exact(read, c, 4, NewTrainingEquipmentOperation.Read, NewTrainingEquipmentAction.None) &&
                read.Ticket == Guid.Empty && read.ExpectedStoreRevision == -1 && read.ExpectedAggregateSha == "",
                "new_explicit_read4");
            var fresh = host.TestSupplyReply(Reply(read, "state", committed));
            await Frames();
            var current = Body(view).Text;
            A(fresh.Visible && !fresh.AcceptedCommit && view.IsVisibleInTree() &&
                host.TestState.Last == committed && host.TestRequests.Count == 4 && host.TestAllOpenSinks(2) &&
                !GodotObject.IsInstanceValid(confirmButton) && !ReferenceEquals(Button(view, "Confirm"), confirmButton) &&
                Button(view, "Confirm").Disabled &&
                current.Contains("总持有 1", StringComparison.Ordinal) &&
                current.Contains(initiallyEquipped ? "武器登记：未装备" : "武器登记：已装备（同一件，占用1）", StringComparison.Ordinal) &&
                current.Contains("服务端确认存档版本 11", StringComparison.Ordinal) &&
                !current.Contains("并保存", StringComparison.Ordinal),
                "06_explicit_read_current_projection_no_replay");
        }
        catch (Exception e) { failure = e; }
        finally
        {
            var owned = Nodes(host).ToArray(); active = null; host.QueueFree(); await Frames(false);
            Need(owned.All(n => !GodotObject.IsInstanceValid(n)), "entire_case_tree_freed");
        }
        if (failure is not null) throw failure;
        Need(assertions - beforeAssertions == 6, "exact_six_business_assertions");
        cases++; GD.Print("CASE " + name + " PASS");
    }
    public async Task RunVerified()
    {
        RequireFont();
        GetTree().Root.Size = new Vector2I(960, 540);
        GetTree().Root.ContentScaleSize = Vector2I.Zero;
        await Frames(false);
        Need(GetTree().Root.Size == new Vector2I(960, 540) &&
            GetTree().Root.ContentScaleSize == Vector2I.Zero &&
            GetViewport().GetVisibleRect() == new Rect2(0, 0, 960, 540), "actual_960x540_viewport");
        GD.Print("VIEWPORT_READY actual960x540; real NEW panel; no original-form claim");
        await Case(NewTrainingEquipmentAction.Equip);
        await Case(NewTrainingEquipmentAction.Unequip);
        Need(cases == 2 && assertions == 12, "exact_two_cases_twelve_business_assertions");
        GD.Print("PASS training Confirm/Close boundary: 2 cases, 12 business assertions; real View/state and exact Main Open/Refresh/Close; actual mouse; controlled owner/reply/send/appearance suppliers; no fullMain/Host/Store/TCP/OSinput/GPU proof.");
    }
}

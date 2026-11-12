using Godot;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;

// Source-only until separately compiled and accepted. Actual NEW training View,
// real reducer and exact Main Open/Refresh/Close, with named local suppliers.
// Synthetic committed replies are never evidence of Host/Store persistence.
public partial class TrainingUnknownRecoveryProbe : Node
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

    private async Task Case()
    {
        const string name = "confirm_timeout_new_session_read_old_reply_retired";
        var host = new NewConfiguredWorldMain { Name = "TrainingUnknownFixture" };
        active = host; AddChild(host); host.TestSetup(name);
        int beforeAssertions = assertions;
        Exception? failure = null;
        try
        {
            var oldContext = host.TestContext;
            var before = Snapshot(oldContext, false, false);
            var committed = Snapshot(oldContext, true, true);
            host.TestExplicitOpen(); await Frames();
            Need(host.TestRequests.Count == 1 &&
                Exact(host.TestRequests[0], oldContext, 1, NewTrainingEquipmentOperation.Read, NewTrainingEquipmentAction.None),
                "setup_real_initial_read1");
            host.TestSupplyReply(Reply(host.TestRequests[0], "state", before)); await Frames();
            var view = host.TestView; var font = Body(view).GetThemeFont("font");
            Need(font is FontFile ff && !ff.AllowSystemFallback &&
                ff.GetMeta("source_font_sha256").AsString() == "aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8",
                "setup_actual_original_font");
            await Click(Button(view, "Equip"));
            var prepare = host.TestRequests.Last();
            Need(host.TestRequests.Count == 2 &&
                Exact(prepare, oldContext, 2, NewTrainingEquipmentOperation.Prepare, NewTrainingEquipmentAction.Equip),
                "setup_real_prepare2");
            var ticket = Guid.Parse("33333333-3333-4333-8333-333333333333");
            host.TestSupplyReply(Reply(prepare, "prepared", before,
                new(ticket, NewTrainingEquipmentAction.Equip, 10000, NewTrainingEquipmentProtocol.Notice)));
            await Frames();
            var oldConfirmButton = Button(view, "Confirm");
            await Click(oldConfirmButton);
            var confirm = host.TestRequests.Last();
            Need(host.TestRequests.Count == 3 &&
                Exact(confirm, oldContext, 3, NewTrainingEquipmentOperation.Confirm, NewTrainingEquipmentAction.Equip) &&
                confirm.Ticket == ticket && confirm.ExpectedStoreRevision == 10 && confirm.ExpectedAggregateSha == H('a'),
                "setup_actual_explicit_confirm3");
            host.TestAdvance(29999); await Frames();
            A(host.TestState.ConfirmPending && !host.TestState.OutcomeUnknown && view.IsVisibleInTree() &&
                host.TestRequests.Count == 3 && host.TestState.Last == before &&
                Body(view).Text.Contains("武器登记：未装备", StringComparison.Ordinal),
                "01_before_deadline_pending_no_optimistic_success");

            host.TestAdvance(1); await Frames();
            GD.Print("CONTROLLED_TIME_BOUNDARY exact real Tick at 30000ms; supplied TimeProvider, not wall-clock waiting");
            string[] blocked = ["Read", "Claim", "Equip", "Unequip", "Confirm", "ReturnInventory"];
            A(host.TestState.OutcomeUnknown && host.TestState.ConfirmPending && view.IsVisibleInTree() &&
                blocked.All(role => Button(view, role).Disabled) && !Button(view, "Close").Disabled &&
                Body(view).Text.Contains("提交结果未知；请重新连接读取，不自动重试", StringComparison.Ordinal) &&
                host.TestRequests.Count == 3,
                "02_at_deadline_unknown_actual_actions_disabled");
            int disabledSignals = 0; void ObserveDisabled() => disabledSignals++;
            var readButton = Button(view, "Read"); var confirmButton = Button(view, "Confirm");
            readButton.Pressed += ObserveDisabled; confirmButton.Pressed += ObserveDisabled;
            try { await Click(readButton, true); await Click(confirmButton, true); }
            finally { readButton.Pressed -= ObserveDisabled; confirmButton.Pressed -= ObserveDisabled; }
            A(disabledSignals == 0 && host.TestState.OutcomeUnknown && host.TestState.ConfirmPending &&
                host.TestRequests.Count == 3,
                "03_unknown_real_read_confirm_clicks_no_signal_or_send");

            await Click(Button(view, "Close"));
            host.TestExplicitOpen(); await Frames();
            A(!view.Visible && !host.TestState.IsOpen && host.TestState.OutcomeUnknown &&
                host.TestState.ConfirmPending && host.TestRequests.Count == 3 &&
                !host.TestRequests.Any(r => r.Operation == NewTrainingEquipmentOperation.Cancel),
                "04_real_close_same_session_reopen_still_blocked");
            GD.Print("CONTROLLED_REPLY_BOUNDARY timely synthetic server commit delivered late to client; no expired-capability or persistence claim");
            var late = host.TestSupplyReply(Reply(confirm, "committed", committed));
            host.TestExplicitOpen(); await Frames();
            A(!late.Visible && late.AcceptedCommit && host.TestState.OutcomeUnknown &&
                !host.TestState.Pending && host.TestState.Last == committed &&
                host.TestState.VerifiedSnapshot is null && !view.Visible && !host.TestState.IsOpen &&
                host.TestRequests.Count == 3 && !host.TestState.Faulted,
                "05_late_receipt_never_unlocks_unknown_session");

            GD.Print("CONTROLLED_SESSION_BOUNDARY supplied new transport/local/reader/character/connection/epoch; real retirement and Authenticate; no socket or character-selection UI");
            host.TestRetireAndSupplyNewSession(); await Frames();
            var current = host.TestContext;
            A(!ReferenceEquals(current.Transport, oldContext.Transport) &&
                current.LocalGeneration == 2 && current.ReceiveGeneration == 2 &&
                current.Owner.CharacterId != oldContext.Owner.CharacterId && current.Owner.Connection == 12 &&
                !host.TestState.OutcomeUnknown && !host.TestState.Faulted &&
                !host.TestState.IsOpen && !view.Visible && host.TestState.Last is null &&
                host.TestState.VerifiedSnapshot is null && host.TestRequests.Count == 3 &&
                host.TestAppearanceRetirements == 1,
                "06_new_authentication_resets_lock_without_automatic_request");

            host.TestExplicitOpen(); await Frames();
            var read4 = host.TestRequests.Last();
            Need(host.TestRequests.Count == 4 &&
                Exact(read4, current, 4, NewTrainingEquipmentOperation.Read, NewTrainingEquipmentAction.None),
                "setup_new_owner_explicit_read4");
            var oldDuringRead = host.TestSupplyReply(Reply(confirm, "committed", committed));
            await Frames();
            var newConfirm = Button(view, "Confirm"); int newDisabledSignals = 0;
            void ObserveNewDisabled() => newDisabledSignals++;
            newConfirm.Pressed += ObserveNewDisabled;
            try { await Click(newConfirm, true); }
            finally { newConfirm.Pressed -= ObserveNewDisabled; }
            A(!oldDuringRead.Visible && !oldDuringRead.AcceptedCommit &&
                host.TestState.Pending && !host.TestState.ConfirmPending && host.TestState.Last is null &&
                host.TestState.VerifiedSnapshot is null && view.IsVisibleInTree() && newConfirm.Disabled &&
                newDisabledSignals == 0 && !GodotObject.IsInstanceValid(oldConfirmButton) &&
                host.TestRequests.Count == 4 && !host.TestState.OutcomeUnknown,
                "07_old_owner_reply_cannot_promote_pending_new_view_or_button");

            // Independently supplied current owner's data, intentionally different
            // from the old committed equipped snapshot. No ownership transfer inferred.
            var currentRead = Snapshot(current, false, false) with {
                StoreRevision = 20, AggregateSha256 = H('c'), InventorySha256 = H('d'),
                ClaimReceiptSha256 = H('e'), LastOperationReceiptSha256 = H('f')
            };
            host.TestSupplyReply(Reply(read4, "state", currentRead)); await Frames();
            await Click(Button(view, "Read"));
            var read5 = host.TestRequests.Last();
            Need(host.TestRequests.Count == 5 &&
                Exact(read5, current, 5, NewTrainingEquipmentOperation.Read, NewTrainingEquipmentAction.None),
                "setup_actual_current_read_button5");
            host.TestSupplyReply(Reply(read5, "state", currentRead)); await Frames();
            var proof = host.TestState.VerifiedSnapshot; var last = host.TestState.Last;
            var replay = host.TestSupplyReply(Reply(confirm, "committed", committed)); await Frames();
            string body = Body(view).Text;
            A(!replay.Visible && !replay.AcceptedCommit && ReferenceEquals(proof, host.TestState.VerifiedSnapshot) &&
                ReferenceEquals(last, host.TestState.Last) && host.TestState.Last == currentRead &&
                !host.TestState.Pending && !host.TestState.OutcomeUnknown && view.IsVisibleInTree() &&
                Button(view, "Confirm").Disabled && !Button(view, "Read").Disabled &&
                body.Contains("总持有 1", StringComparison.Ordinal) &&
                body.Contains("武器登记：未装备", StringComparison.Ordinal) &&
                body.Contains("服务端确认存档版本 20", StringComparison.Ordinal) &&
                !body.Contains("并保存", StringComparison.Ordinal) && !body.Contains("结果未知", StringComparison.Ordinal) &&
                host.TestRequests.Count == 5 &&
                host.TestRequests.Count(r => r.Operation == NewTrainingEquipmentOperation.Prepare) == 1 &&
                host.TestRequests.Count(r => r.Operation == NewTrainingEquipmentOperation.Confirm) == 1,
                "08_current_readonly_projection_survives_old_receipt_without_replay");
        }
        catch (Exception e) { failure = e; }
        finally
        {
            var owned = Nodes(host).ToArray(); active = null; host.QueueFree(); await Frames(false);
            Need(owned.All(n => !GodotObject.IsInstanceValid(n)), "entire_case_tree_freed");
        }
        if (failure is not null) throw failure;
        Need(assertions - beforeAssertions == 8, "exact_eight_business_assertions");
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
        await Case();
        Need(cases == 1 && assertions == 8, "exact_one_case_eight_business_assertions");
        GD.Print("PASS training Unknown recovery: 1 case, 8 business assertions; real View/state and exact Main Open/Refresh/Close/RetireSession; actual mouse; controlled clock/owner/reply/send/appearance suppliers; no fullMain/Host/Store/TCP/OSinput/GPU proof.");
    }
}

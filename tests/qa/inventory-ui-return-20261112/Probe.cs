using Godot;
using System.Collections.Immutable;
using System.Reflection;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;

// Test-only native component composition. Actual View/State classes are unchanged.
// No Main, transport, world admission, Host or persisted Store is implemented here.
public partial class Probe : Node
{
    private int assertions, cases;
    private static string H(char c) => new(c, 64);
    private void A(bool value, string name)
    {
        if (!value) throw new InvalidOperationException(name);
        assertions++;
    }
    private static IEnumerable<Node> Nodes(Node node)
    {
        yield return node;
        foreach (Node child in node.GetChildren()) foreach (var nested in Nodes(child)) yield return nested;
    }
    private static T Field<T>(object owner, string name) =>
        (T)(owner.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(owner)
            ?? throw new InvalidOperationException("missing_actual_field:" + name));
    private async Task Frames()
    {
        for (int i = 0; i < 4; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
    }
    private int pointerDiagnosticBytes;
    private void PointerDiagnostic(Control control, Rect2 bounds, Rect2 viewport, string phase,
        Vector2? point = null, Control? hovered = null)
    {
        var record = System.Text.Json.JsonSerializer.Serialize(new
        {
            kind = "pointer_diagnostic", phase, target = control.Name.ToString(),
            visible = control.IsVisibleInTree(), queued = control.IsQueuedForDeletion(),
            disabled = control is BaseButton button && button.Disabled,
            bounds = new[] { bounds.Position.X, bounds.Position.Y, bounds.Size.X, bounds.Size.Y },
            viewport = new[] { viewport.Position.X, viewport.Position.Y, viewport.Size.X, viewport.Size.Y },
            point = point is Vector2 at ? new[] { at.X, at.Y } : null,
            hovered = hovered is null ? null : hovered.GetPath().ToString()
        });
        pointerDiagnosticBytes += System.Text.Encoding.UTF8.GetByteCount(record) + 1;
        A(pointerDiagnosticBytes <= 32768, "pointer_diagnostic_total_32KiB");
        GD.Print(record);
    }
    private bool PointIsEligible(Control control, Vector2 point, Rect2 viewport)
    {
        if (!GodotObject.IsInstanceValid(control) || control.IsQueuedForDeletion() ||
            !control.IsVisibleInTree() || control.MouseFilter == Control.MouseFilterEnum.Ignore ||
            control is BaseButton button && button.Disabled || !viewport.HasPoint(point)) return false;
        var transform = control.GetGlobalTransformWithCanvas();
        if (!float.IsFinite(transform.Determinant()) || Mathf.Abs(transform.Determinant()) < .000001f) return false;
        var local = transform.AffineInverse() * point;
        if (!new Rect2(Vector2.Zero, control.Size).HasPoint(local)) return false;
        // Respect the actual retained depth-aware control hit test, not merely its bounding box.
        if (control is SourceDepthButton depth && !depth._HasPoint(local)) return false;
        for (Node? node = control.GetParent(); node is not null; node = node.GetParent())
            if (node is Control parent && parent.ClipContents)
            {
                var parentTransform = parent.GetGlobalTransformWithCanvas();
                if (!float.IsFinite(parentTransform.Determinant()) || Mathf.Abs(parentTransform.Determinant()) < .000001f ||
                    !new Rect2(Vector2.Zero, parent.Size).HasPoint(parentTransform.AffineInverse() * point)) return false;
            }
        return true;
    }
    private async Task Click(Control control)
    {
        A(GodotObject.IsInstanceValid(control) && !control.IsQueuedForDeletion(), "pointer_target_alive");
        var viewport = GetViewport().GetVisibleRect();
        var bounds = control.GetGlobalTransformWithCanvas() * new Rect2(Vector2.Zero, control.Size);
        PointerDiagnostic(control, bounds, viewport, "before");
        A(control.IsVisibleInTree() && bounds.Size.X > 0 && bounds.Size.Y > 0 &&
            float.IsFinite(bounds.Position.X) && float.IsFinite(bounds.Position.Y) &&
            float.IsFinite(bounds.Size.X) && float.IsFinite(bounds.Size.Y), "pointer_target_visible_finite:" + control.Name);
        // Narrow exception for the retained 4000x4000 close background, not a global relaxation.
        bool closeBackground = control.Name == "ReadonlyItemDetailsBack" && control is SourceDepthButton close &&
            close.SourceView is { SourcePath: "Assets/Resources/ItemTips.prefab" } &&
            ReferenceEquals(close.SourceView.Component<Button>("$closeBg"), control);
        if (!closeBackground)
            A(viewport.Grow(.5f).Encloses(bounds), "pointer_target_inside_viewport:" + control.Name);
        var area = bounds.Intersection(viewport).Grow(-4);
        A(area.Size.X > 0 && area.Size.Y > 0, "pointer_visible_interior:" + control.Name);
        var fractions = closeBackground
            ? new[] { new Vector2(.5f, .5f), new Vector2(.1f, .1f), new Vector2(.9f, .1f),
                new Vector2(.1f, .9f), new Vector2(.9f, .9f), new Vector2(.5f, .1f),
                new Vector2(.5f, .9f), new Vector2(.1f, .5f), new Vector2(.9f, .5f) }
            : new[] { new Vector2(.5f, .5f) };
        Vector2? selected = null;
        foreach (var fraction in fractions)
        {
            var candidate = area.Position + area.Size * fraction;
            if (!PointIsEligible(control, candidate, viewport)) continue;
            GetViewport().PushInput(new InputEventMouseMotion { Position = candidate, GlobalPosition = candidate }, true);
            await Frames();
            A(GodotObject.IsInstanceValid(control) && !control.IsQueuedForDeletion(), "pointer_target_survives_motion");
            var hovered = GetViewport().GuiGetHoveredControl();
            PointerDiagnostic(control, control.GetGlobalTransformWithCanvas() * new Rect2(Vector2.Zero, control.Size),
                GetViewport().GetVisibleRect(), "after_motion", candidate, hovered);
            // The exact Button must own hover. A child/overlay or geometric overlap alone is insufficient.
            if (!ReferenceEquals(hovered, control) || !PointIsEligible(control, candidate, GetViewport().GetVisibleRect())) continue;
            selected = candidate;
            break;
        }
        A(selected.HasValue, "pointer_no_verified_visible_hit:" + control.Name);
        var at = selected!.Value;
        A(ReferenceEquals(GetViewport().GuiGetHoveredControl(), control) &&
            PointIsEligible(control, at, GetViewport().GetVisibleRect()), "pointer_verified_before_press");
        GetViewport().PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = MouseButton.Left, Pressed = true }, true);
        await Frames();
        GetViewport().PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = MouseButton.Left, Pressed = false }, true);
        await Frames();
    }
    private void RequireResources()
    {
        // Exact full resource closure, before creating any actual view. No fallback.
        var assets = new (string Path, long Bytes, string Sha)[]
        {
            ("res://assets/fonts/simhei.ttf", 9753388L, "aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8"),
            ("res://assets/ui/source/UI_BG_9edae7ec1a.png", 2741649L, "9edae7ec1a956039676080ebdb6fc1c44f60b7df4c1ec7500682267c270751ec"),
            ("res://assets/ui/source/simhei_aa4560dd8f.ttf", 9753388L, "aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8"),
            ("res://assets/ui/source/UI_Common_ad1d1c5a29.png", 140580L, "ad1d1c5a295a4ca98dc79ea9110f48e15374949edb34cdd8c5d113da79a5cbb4"),
            ("res://assets/ui/source/UI_Item_1_48766e6738.png", 5747703L, "48766e6738720d16a9a9df6dfba6e1b9cad3e146a9dbcb5f921bbb61060571c0"),
            ("res://assets/ui/source/UI_Icon_0329f7e3ca.png", 2308429L, "0329f7e3ca3e45a7586e6105ede2308e1d1627cad6df9e97ae6bad7db72c26aa"),
            ("res://assets/ui/source/UTM CAFETA_98_04d2424978.ttf", 166836L, "04d2424978ab93cd524970aff21200ec88358176992af718ecd9fe96be5ae4b8"),
            ("res://assets/ui/source/UTM CAFETA_73_04d2424978.ttf", 166836L, "04d2424978ab93cd524970aff21200ec88358176992af718ecd9fe96be5ae4b8"),
            ("res://assets/ui/source/LegacyRoleBagForm.json", 657315L, "ba11b856835d336ea154c713ab1ec99b2457acc345dc4f0beb4282e2d909f5ce"),
            ("res://assets/ui/source/beibaogezi_bg001_fbad40f8eb.png", 104063L, "fbad40f8eb2294f2ce9fb2d01bae030f6c183d26e89b76c2339b7315b0e12dbc"),
            ("res://assets/ui/source/UI_Button_f88be553bf.png", 427602L, "f88be553bf1d7ea72a38559e8f26c27bba15bc17a3c28da92e579f8c9d25cc5e"),
            ("res://assets/ui/source/UI_BG_1_389440ff29.png", 209472L, "389440ff29add23342494cb3dddca0d53343b608327def6a1c40bb89e4707d89"),
            ("res://assets/ui/source/form_tbg_33bc8db3e7.png", 40457L, "33bc8db3e7bffd0d02ba88c4bc84e936ad5b8676031b42e3817f3669e86ac58d"),
            ("res://assets/ui/source/UI_Item_d6c2b728b1.png", 4680734L, "d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3"),
            ("res://assets/ui/source/LegacyItemTips.json", 94625L, "f6d720ac0279dac434599090fa335b825348c487184c3d0f58e9cc9b7ccc67ce"),
            ("res://assets/ui/source/UTM CAFETA_107_04d2424978.ttf", 166836L, "04d2424978ab93cd524970aff21200ec88358176992af718ecd9fe96be5ae4b8"),
        };
        foreach (var asset in assets)
        {
            using var file = Godot.FileAccess.Open(asset.Path, Godot.FileAccess.ModeFlags.Read);
            A(file is not null && file.GetLength() == (ulong)asset.Bytes, "resource_length:" + asset.Path);
            byte[] bytes = file!.GetBuffer(asset.Bytes);
            A(bytes.LongLength == asset.Bytes && file.GetLength() == (ulong)asset.Bytes &&
                Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant() == asset.Sha,
                "resource_sha256:" + asset.Path);
        }
    }
    private void RequireActualTrainingIcon(Fixture f)
    {
        var loaded = Nodes(f.View).OfType<NewConfiguredInventorySourceIcon>()
            .Where(icon => icon.IsVisibleInTree())
            .Select(icon => typeof(NewConfiguredInventorySourceIcon).GetField("loaded", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(icon))
            .OfType<NewLoadedInventorySourceIcon>().ToArray();
        A(NewMobileItemDirectory.TryResolve(NewTrainingEquipmentProtocol.RawKey, out var entry) && entry is not null,
            "training_1009_verified_directory_entry");
        A(loaded.Any(icon => icon.Source == entry!.Icon && GodotObject.IsInstanceValid(icon.Texture) &&
            icon.Texture.GetWidth() > 0 && icon.Texture.GetHeight() > 0), "actual_visible_1009_icon_loaded_without_fallback");
    }
    private sealed class Clock : TimeProvider
    {
        public override long TimestampFrequency => 1000;
        public override long GetTimestamp() => 0;
    }
    private sealed class Fixture
    {
        public readonly NewConfiguredInventoryReadClientState Bag = new(new Clock());
        public readonly NewTrainingEquipmentClientState Training = new(new Clock());
        public readonly NewConfiguredSourceInventoryView View = new();
        public readonly NewTrainingEquipmentView Panel = new();
        public readonly NewInventoryClientOwner Initial = new(new object(), 1, 1, new("ui-return-fixture", 1, 25, 1, 1));
        public NewInventoryClientOwner Current;
        public readonly NewTrainingEquipmentClientContext Context;
        public NewInventoryReadRequest? Pending;
        public int Reads, Returns, TrainingOpens, Cancels, Mutations, ExplicitRefreshes;
        public long Revision;
        private bool configured;
        public Fixture()
        {
            Current = Initial;
            Context = new(Initial.Transport, Initial.LocalGeneration, Initial.ReceiveGeneration, new("ui-return-fixture", 1, 25, 1, 1, 1));
        }
        public SourcePrefabView Form => Nodes(View).OfType<SourcePrefabView>().Single(v => v.SourcePath == "Assets/Resources/RoleBagForm.prefab");
        public LineEdit Query => (LineEdit)View.FindChild("ReadonlyInventorySearch", true, false);
        public OptionButton Category => (OptionButton)View.FindChild("ReadonlyInventoryCategory", true, false);
        public OptionButton Order => (OptionButton)View.FindChild("ReadonlyInventoryOrder", true, false);
        public Label Status => ((VBoxContainer)View.FindChild("ReadonlyInventoryProjection", true, false)).GetChildren().OfType<Label>().Single();
        public Label Rows => ((Control)View.FindChild("ConfirmedInventoryRows", true, false)).GetChildren().OfType<Label>().Single();
        public Button Button(string name) => Nodes(View).OfType<Button>().Single(b => b.Name == name);
        public Button ReturnButton => Nodes(Panel).OfType<Button>().Single(b => b.Name == "NewTrainingEquipmentReturnInventory");
        public string Projection => Query.Text + "|" + Category.Selected + "|" + Order.Selected + "|" + Status.Text + "|" + Rows.Text;
        public void Request()
        {
            Pending = Bag.Refresh(Current) ?? throw new InvalidOperationException("fixture_read_not_admitted");
            Reads++;
        }
        public void Setup(Probe host)
        {
            host.AddChild(View); host.AddChild(Panel);
            View.Configure(Bag, () => Current, Request, () => { }); configured = true;
            // Auth/world/transport are explicit local test suppliers. The missing join
            // is intentional; the actual detail action must choose explicit refresh.
            View.ConfigureTraining(() => true, () => null, () => { TrainingOpens++; }, () => Training.OutcomeUnknown);
            View.ConfigureTrainingReadRefresh(() => Bag.Loading ? "pending" : "", () => { ExplicitRefreshes++; Request(); });
            Bag.Activate(Current, NewConfiguredInventoryRead.Mode);
            View.Open(); Request(); Deliver(25);
        }
        public static ImmutableArray<NewInventoryReadRow> Data(int count) => Enumerable.Range(0, count)
            .Select(i => new NewInventoryReadRow(i == 0 ? NewTrainingEquipmentProtocol.RawKey : NewTrainingEquipmentProtocol.RawKey + "-fixture-" + i.ToString("D2"), i == 0 ? 1 : i + 1))
            .OrderBy(r => r.RawKey, StringComparer.Ordinal).ToImmutableArray();
        public void Deliver(int count)
        {
            var q = Pending ?? throw new InvalidOperationException("no_pending_fixture_read");
            var rows = Data(count); Revision++;
            var scope = new NewInventoryReadScope(q.Owner.CharacterId, q.Owner.ConnectionGeneration, q.Owner.MapId, q.Owner.MapEpoch, q.Owner.WorldRevision,
                Revision, H((char)('a' + Revision)), NewConfiguredInventoryRead.InventorySha256(rows));
            var ingress = new NewInventoryClientIngress(Current.Transport, Current.LocalGeneration, Current.ReceiveGeneration);
            var reply = new NewInventoryReadReply(1, NewConfiguredInventoryRead.Mode, q.RequestId, q.Owner, "Page", "ok", scope, new(count, 0, 1, rows));
            Bag.Receive(ingress, Current, true, NewConfiguredInventoryRead.EncodeReply(reply));
            Pending = null; View.Render();
        }
        public void Filters(string query = "1009", int category = 1, int order = 1)
        {
            Query.Text = query; Query.EmitSignal(LineEdit.SignalName.TextChanged, query);
            Category.Select(category); Category.EmitSignal(OptionButton.SignalName.ItemSelected, (long)category);
            Order.Select(order); Order.EmitSignal(OptionButton.SignalName.ItemSelected, (long)order);
            View.Render();
        }
        public void ReadyTraining()
        {
            Training.Authenticate(Context, NewTrainingEquipmentProtocol.PolicySha256);
            var q = Training.Open(Context) ?? throw new InvalidOperationException("training_open");
            Training.Receive(Reply(q, "state", Snapshot()), Context);
        }
        public NewTrainingEquipmentSnapshot Snapshot() => new(Context.Owner, NewTrainingEquipmentProtocol.SchemaVersion,
            NewTrainingEquipmentProtocol.StorageProfile, NewTrainingEquipmentProtocol.PolicySha256, 1, H('b'), H('c'),
            NewTrainingEquipmentProtocol.RawKey, 1009, 1, true, false, H('d'), H('e'), NewTrainingEquipmentProtocol.DamagePolicySha256, 25, 25, 25);
        public static NewTrainingEquipmentReply Reply(NewTrainingEquipmentRequest q, string code, NewTrainingEquipmentSnapshot value, NewTrainingEquipmentPrompt? prompt = null) =>
            NewTrainingEquipmentProtocol.DecodeReply(NewTrainingEquipmentProtocol.EncodeReply(new(1, NewTrainingEquipmentProtocol.Mode, q.RequestId, true, code, value, prompt)));
        public void ShowTraining()
        {
            View.Close(); PresentPanel();
        }
        public void PresentPanel()
        {
            Panel.Present(true, Training.ViewGeneration, Training.Status, Training.Display(Context), false, false, false, false, false,
                Training.PromptAction, () => { throw new InvalidOperationException("unexpected_training_read"); },
                _ => { Mutations++; throw new InvalidOperationException("unexpected_mutation"); },
                () => { Mutations++; throw new InvalidOperationException("unexpected_confirm"); }, () => { },
                Training.CanReturnToInventory(Context), Return);
        }
        // Explicit test composition of actual state gates and actual View.Open.
        // This is NOT a replacement Main method nor a claim to execute Main routing.
        public void Return()
        {
            if (!Training.CanReturnToInventory(Context) || Current != Initial) return;
            var cancel = Training.Close(Context); if (cancel is not null) Cancels++;
            Panel.Retire(); Returns++;
            Bag.Activate(Current, NewConfiguredInventoryRead.Mode); View.Open(); Request();
        }
        public void Retire()
        {
            try { if (configured) View.Close(); }
            finally
            {
                try { if (GodotObject.IsInstanceValid(Panel) && Panel.IsInsideTree()) Panel.Retire(); }
                finally
                {
                    if (GodotObject.IsInstanceValid(View)) View.QueueFree();
                    if (GodotObject.IsInstanceValid(Panel)) Panel.QueueFree();
                }
            }
        }
    }
    private async Task Case(string name, Func<Fixture, Task> action)
    {
        var f = new Fixture();
        try { f.Setup(this); await Frames(); RequireActualTrainingIcon(f); await action(f); }
        finally
        {
            try { f.Retire(); }
            finally
            {
                await Frames();
                A(!GodotObject.IsInstanceValid(f.View), "inventory_view_freed_after_cleanup");
                A(!GodotObject.IsInstanceValid(f.Panel), "training_view_freed_after_cleanup");
            }
        }
        cases++; GD.Print("CASE " + name + " PASS");
    }
    public override async void _Ready()
    {
        try
        {
            RequireResources();
            GetTree().Root.Size = new(960, 540); GetTree().Root.ContentScaleSize = Vector2I.Zero;
            await Case("detail_back_preserves_filter_page_and_rebinds", async f =>
            {
                f.Filters(); await Frames(); await Click(f.Button("ReadonlyInventoryLastPage"));
                A(f.Status.Text.Contains("第 2/2 页"), "filtered_nonfirst_page");
                string before = f.Projection; int reads = f.Reads;
                await Click(f.Button("ReadonlyItemDetails0")); A(f.View.DetailOpen && !f.Form.Visible, "actual_detail_hides_source");
                await Click(f.Button("ReadonlyItemDetailsBack"));
                A(!f.View.DetailOpen && f.Form.Visible && f.Projection == before && f.Reads == reads, "back_keeps_projection_without_request");
                f.Filters("fixture-24", 1, 2); await Frames();
                A(f.Status.Text.Contains("1/25 条库存") && f.Rows.Text.Contains("fixture-24"), "current_inputs_work_after_back");
            });
            await Case("hidden_detail_rejects_captured_inputs_and_paging", async f =>
            {
                f.Filters(); await Frames();
                var text = Field<Delegate>(f.View, "inventoryChanged");
                var category = Field<Delegate>(f.View, "inventoryCategoryChanged");
                var order = Field<Delegate>(f.View, "inventoryOrderChanged");
                string before = f.Projection; await Click(f.Button("ReadonlyItemDetails0"));
                string query = f.Query.Text; int selectedCategory = f.Category.Selected, selectedOrder = f.Order.Selected;
                f.Query.Text = "hidden-attempt"; text.DynamicInvoke(f.Query.Text); f.Query.Text = query;
                f.Category.Select(0); category.DynamicInvoke(0L); f.Category.Select(selectedCategory);
                f.Order.Select(2); order.DynamicInvoke(2L); f.Order.Select(selectedOrder);
                foreach (var button in Nodes(f.View).OfType<Button>().Where(b => b.Name == "ReadonlyInventoryFirstPage" || b.Name == "ReadonlyInventoryLastPage" || b.Text == "上一页" || b.Text == "下一页")) button.EmitSignal(Button.SignalName.Pressed);
                await Frames(); A(f.View.DetailOpen && !f.Form.Visible && f.Projection == before, "hidden_actual_controls_no_projection_change");
                await Click(f.Button("ReadonlyItemDetailsBack")); f.Filters("fixture-23"); await Frames();
                A(f.Rows.Text.Contains("fixture-23") && f.Reads == 1, "back_reenables_only_current_local_input");
            });
            await Case("missing_root_refresh_preserves_filter_and_clamps", async f =>
            {
                f.Filters("1009", 0, 1); await Frames(); await Click(f.Button("ReadonlyInventoryLastPage"));
                A(f.Status.Text.Contains("第 3/3 页") && f.Rows.Text.Contains("水火棍"), "training_row_last_filtered_page");
                await Click(f.Button("ReadonlyItemDetails0"));
                await Click(f.Button("ReadonlyItemTrainingEquipment"));
                A(!f.View.DetailOpen && f.Bag.Loading && f.Reads == 2 && f.ExplicitRefreshes == 1 && f.TrainingOpens == 0, "actual_missing_root_action_one_read");
                A(f.Query.Text == "1009" && f.Order.Selected == 1 && f.Category.Selected == 0, "refresh_preserves_filter_controls");
                f.Deliver(1); await Frames(); A(f.Status.Text.Contains("第 1/1 页") && f.Rows.Text.Contains("水火棍"), "replacement_snapshot_clamps_page");
                f.Filters("no-match", 0, 1); await Frames();
                A(f.Rows.Text == "" && f.Status.Text.Contains("第 1/1 页") && f.Button("ReadonlyInventoryLastPage").Disabled && f.Reads == 2 && f.Mutations == 0, "zero_match_no_fabricated_rows_or_request");
            });
            await Case("actual_training_return_opens_fresh_default_bag", async f =>
            {
                f.Filters(); await Frames(); await Click(f.Button("ReadonlyInventoryLastPage"));
                f.ReadyTraining(); f.ShowTraining(); await Frames(); await Click(f.ReturnButton);
                A(f.Returns == 1 && f.Cancels == 1 && f.Reads == 2 && f.Bag.Loading && !f.Panel.Visible, "real_return_button_composes_single_fresh_read");
                A(f.Query.Text == "" && f.Category.Selected == 0 && f.Order.Selected == 0, "actual_open_resets_filter_controls");
                f.Deliver(25); await Frames(); A(f.Status.Text.Contains("第 1/3 页") && f.Mutations == 0, "fresh_reply_default_first_page");
            });
            await Case("reopened_view_rejects_old_input_lease", async f =>
            {
                f.Filters(); await Frames(); var oldText = Field<Delegate>(f.View, "inventoryChanged"); var oldCategory = Field<Delegate>(f.View, "inventoryCategoryChanged"); var oldOrder = Field<Delegate>(f.View, "inventoryOrderChanged");
                f.ReadyTraining(); f.ShowTraining(); await Frames(); await Click(f.ReturnButton); f.Deliver(25); await Frames();
                string before = f.Projection;
                f.Query.Text = "retired-attempt"; oldText.DynamicInvoke(f.Query.Text); f.Query.Text = "";
                f.Category.Select(1); oldCategory.DynamicInvoke(1L); f.Category.Select(0);
                f.Order.Select(2); oldOrder.DynamicInvoke(2L); f.Order.Select(0); await Frames();
                A(f.Projection == before && !f.View.DetailOpen && f.Reads == 2, "retired_filter_delegates_cannot_adopt_reopened_view");
                f.Filters("fixture-22"); await Frames(); A(f.Rows.Text.Contains("fixture-22") && f.Status.Text.Contains("1/25 条库存"), "new_input_lease_is_live");
            });
            await Case("owner_replacement_retires_detail_and_inputs", async f =>
            {
                f.Filters("1009", 0, 1); await Frames(); await Click(f.Button("ReadonlyInventoryLastPage"));
                var old = Field<Delegate>(f.View, "inventoryChanged");
                await Click(f.Button("ReadonlyItemDetails0"));
                var retiredDetailAction = f.Button("ReadonlyItemTrainingEquipment");
                f.Current = f.Initial with { ReceiveGeneration = 2 }; f.View.Render();
                // Invoke before queued deletion is processed, never EmitSignal on a disposed native button.
                retiredDetailAction.EmitSignal(Button.SignalName.Pressed);
                old.DynamicInvoke("stale"); f.Button("ReadonlyInventoryLastPage").EmitSignal(Button.SignalName.Pressed); await Frames();
                A(!f.View.Visible && !f.View.DetailOpen && !f.Bag.IsOpen && f.Reads == 1, "same_transport_new_reader_retires_without_reopen");
            });
            await Case("pending_prepared_unknown_never_reset_bag", async f =>
            {
                f.Filters(); await Frames(); f.ReadyTraining(); f.ShowTraining(); await Frames();
                string query = f.Query.Text; int reads = f.Reads;
                var q = f.Training.Prepare(f.Context, NewTrainingEquipmentAction.Equip, false, 0) ?? throw new InvalidOperationException("prepare_precondition");
                f.PresentPanel(); f.ReturnButton.EmitSignal(Button.SignalName.Pressed); f.Return();
                A(f.Returns == 0 && f.Reads == reads && f.Query.Text == query && f.ReturnButton.Disabled, "pending_return_does_not_open_or_reset");
                f.Training.Receive(Fixture.Reply(q, "prepared", f.Snapshot(), new(Guid.NewGuid(), NewTrainingEquipmentAction.Equip, 10000, NewTrainingEquipmentProtocol.Notice)), f.Context);
                f.PresentPanel(); f.ReturnButton.EmitSignal(Button.SignalName.Pressed); f.Return();
                A(f.Returns == 0 && f.Reads == reads && f.Query.Text == query && f.Training.CanConfirm(f.Context), "prepared_return_does_not_open_or_reset");
                var confirm = f.Training.Confirm(f.Context, f.Training.ViewGeneration) ?? throw new InvalidOperationException("confirm_precondition");
                f.Training.TransportFailed(confirm.RequestId); f.PresentPanel(); f.ReturnButton.EmitSignal(Button.SignalName.Pressed); f.Return();
                await Frames(); A(f.Training.OutcomeUnknown && f.Returns == 0 && f.Reads == reads && f.Query.Text == query && !f.View.Visible, "unknown_preserved_no_bag_reset_or_retry");
            });
            A(cases == 7, "seven_component_scenarios");
            GD.Print($"PASS inventory real-view return boundaries: {cases} cases, {assertions} assertions; actual inventory/training controls and states; explicit owner/world/reply/route doubles; no Main/Host/Store/TCP/OS-input/GPU proof.");
            GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr(error); GetTree().Quit(1); }
    }
}

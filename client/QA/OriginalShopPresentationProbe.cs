using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using System.Text.Json;
namespace Jianxia2.Client.QA;

// Synthetic UI only. No account, host, server, network, currency, inventory,
// character initialization, save, or admitted original stock exists here.
public partial class OriginalShopPresentationProbe : Node
{
    private int _checks;
    private readonly List<object> _controls = [];
    private string _output = "";
    private void Check(bool value, string label) { if (!value) throw new InvalidOperationException(label); _checks++; }
    public override async void _Ready()
    {
        try
        {
            _output = OS.GetEnvironment("ORIGINAL_SHOP_UI_OUTPUT");
            if (_output.Length == 0 || Directory.Exists(_output)) throw new InvalidOperationException("fresh_output_directory_required");
            Directory.CreateDirectory(_output);
            var view = new OriginalShopPresentationView { Name = "OriginalShopPresentation" }; AddChild(view);
            Check(view.Open(OriginalShopUiFixture.Create(), OriginalShopUiFixture.UiType), "open_synthetic");
            await Frames();
            Check(view.Store!.SourceNodeCount == 133 && view.Cost!.SourceNodeCount == 28, "exact_source_graphs");
            var root = new SourceFormScope(view.Store.Object("NpcStoreForm")!);
            Check(root.Members.Count == 3 && !root.Members.ContainsKey("m_bagGrid"), "root_scope_stops_at_subforms");
            var store = new SourceFormScope(root.Require("m_NpcSotreBagForm", "1422012382876098"));
            Check(store.Require("m_bagGrid").GetMeta("unity_file_id").AsString() == "1533662763483070", "store_not_mainbag_grid");
            var first = Find<Button>(view, "OriginalShopRow_0"); var second = Find<Button>(view, "OriginalShopRow_1");
            var eighth = Find<Button>(view, "OriginalShopRow_7");
            Check(Math.Abs(first.GetGlobalRect().Position.X - second.GetGlobalRect().Position.X) < .1f && second.GetGlobalRect().Position.Y > first.GetGlobalRect().Position.Y,
                "source_vertical_grid_order");
            Check(eighth.GetGlobalRect().Position.X > first.GetGlobalRect().Position.X && Math.Abs(eighth.GetGlobalRect().Position.Y - first.GetGlobalRect().Position.Y) < .1f,
                "source_seven_rows_then_next_column");
            Check(FindAll<Button>(view).Count(b => b.Name.ToString().StartsWith("OriginalShopRow_")) == 35, "35_reused_stock_cells");
            foreach (string member in new[] { "m_buyBtn", "m_sellBtn", "m_repairBtn", "m_jianDingBtn" })
                Check(store.Component<Button>(member).Disabled, "inert_original_action:" + member);
            foreach (string name in new[] { "OriginalShopRow_0", "OriginalShopRow_34", "OriginalShopNext", "OriginalShopBuybackLayout" }) Record(Find<Button>(view, name));
            await Screenshot("01-store-synthetic-ui.png");
            await Click(first);
            Check(view.Model.Selected?.Id == 1 && view.Model.Quantity == 1 && view.Cost!.Visible, "real_pointer_select_opens_cost");
            Check(view.Model.DisplayCost is { Gold: 1, Silver: 23, Copper: 45 }, "source_display_denominations");
            var quantity = Find<LineEdit>(view, "OriginalShopQuantity"); await Type(quantity, "3");
            Check(view.Model.Quantity == 3 && view.Model.DisplayCost?.Total == 37035 && view.Model.SourceDirectModeCount == 10, "chosen_count_independent_of_direct_count");
            await Click(Find<Button>(view, "OriginalShopQuantityAdd"));
            Check(view.Model.Quantity == 4, "pointer_add_quantity");
            await Click(Find<Button>(view, "OriginalShopQuantitySubtract"));
            Check(view.Model.Quantity == 3, "pointer_subtract_quantity");
            foreach (string name in new[] { "OriginalShopQuantity", "OriginalShopQuantityAdd", "OriginalShopCancelQuantity", "OriginalShopTransactionBlocked" }) Record(Find<Control>(view, name));
            Check(Find<Button>(view, "OriginalShopTransactionBlocked").Disabled && !view.Model.CanTransact, "confirm_structurally_blocked");
            CheckLabelBoxes(view.Cost!);
            File.WriteAllText(Path.Combine(_output, "cost-label-geometry.json"), JsonSerializer.Serialize(FindAll<Label>(view.Cost!).Select(l => new { l.Text,
                node = l.GetParent().Name.ToString(), position = l.Position.ToString(), bounds = l.GetGlobalRect().ToString(), parentPosition = ((Control)l.GetParent()).Position.ToString() }), new JsonSerializerOptions { WriteIndented = true }));
            await Screenshot("02-cost-synthetic-ui.png");
            await Type(quantity, "-1");
            Check(view.Model.Quantity is null && view.Model.DisplayCost is null, "invalid_input_clears_cost");
            Check(view.Cost!.Component<Label>("$goldNum")!.Text == "—", "unknown_cost_not_previous_price");
            await Type(quantity, "999");
            Check(Find<Button>(view, "OriginalShopQuantityAdd").Disabled, "upper_bound_control_disabled");
            await Click(Find<Button>(view, "OriginalShopCancelQuantity"));
            Check(view.Model.Selected is null && !view.Cost!.Visible, "pointer_cancel_returns_store");
            await Click(Find<Button>(view, "OriginalShopNext"));
            Check(view.Model.Page == 1 && view.Model.VisibleRows.Count == 1, "pointer_next_page");
            Check(!Find<Button>(view, "OriginalShopRow_0").Disabled && Find<Button>(view, "OriginalShopRow_1").Disabled, "partial_page_clears_old_cells");
            await Click(Find<Button>(view, "OriginalShopPrevious"));
            Check(view.Model.Page == 0, "pointer_previous_page");
            await Click(Find<Button>(view, "OriginalShopBuybackLayout"));
            Check(view.Buyback is { Visible: true, SourceNodeCount: 25 }, "exact_buyback_source_graph");
            Check(FindAll<Button>(view.Buyback!).Where(b => b.Name.ToString() == "Button").All(b => b.Disabled), "buyback_items_never_active");
            CheckLabelBoxes(view.Buyback!);
            Record(Find<Button>(view, "OriginalShopBuybackm_BackBtn"));
            await Screenshot("03-buyback-unbound-source-layout.png");
            await Click(Find<Button>(view, "OriginalShopBuybackm_BackBtn"));
            Check(view.Buyback?.Visible == false && view.Model.IsOpen, "pointer_back_preserves_store");
            var oldClose = Find<Button>(view, "OriginalShopClose_1422012382876098");
            var oldCallbacks = oldClose.GetSignalConnectionList(BaseButton.SignalName.Pressed).Select(d => d["callable"].AsCallable()).ToArray();
            view.Close();
            Check(!view.Model.IsOpen && view.Model.Selected is null && !view.Visible && view.Store is null && view.Cost is null && view.Buyback is null, "close_retires_all_subforms");
            Check(view.Open(OriginalShopUiFixture.Create(1), OriginalShopUiFixture.UiType), "reopen_new_session");
            foreach (var old in oldCallbacks) old.Call();
            Check(view.Model.IsOpen, "old_close_callback_cannot_close_reopened_session");
            await Frames();
            await Click(Find<Button>(view, "OriginalShopRow_0"));
            Check(view.Model.Selected is not null, "reopened_selection_works");
            long stale = view.Model.SelectionEpoch;
            await Escape();
            Check(view.Model.Selected is null && view.Model.IsOpen, "escape_cancels_dialog_only");
            await Escape();
            Check(!view.Model.IsOpen && !view.Visible, "escape_closes_all_forms");
            view.Close();
            Check(!view.Model.SetQuantity("3", stale), "late_quantity_after_close_rejected");
            Check(!view.Open(null, 30) && !view.Model.IsOpen && !view.Visible, "unknown_source_rejected_by_view");
            view.Close(); view.Close();
            Check(!view.Model.CanTransact, "all_flows_zero_transactions");
            File.WriteAllText(Path.Combine(_output, "report.json"), JsonSerializer.Serialize(new { passed = true, checks = _checks,
                scope = "SYNTHETIC UI only; no original stock, merchant or transaction admission", controls = _controls }, new JsonSerializerOptions { WriteIndented = true }));
            GD.Print("ORIGINAL_SHOP_PRESENTATION_UI_PASS checks=" + _checks); GetTree().Quit();
        }
        catch (Exception e) { GD.PrintErr(e); GetTree().Quit(1); }
    }
    private async Task Frames() { for (int i = 0; i < 4; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    // All injected events use viewport-local coordinates, including under window stretch.
    // ParseInputEvent would treat pointer positions as window coordinates and scale them twice.
    private async Task Type(LineEdit input, string value)
    {
        input.GrabFocus(); input.SelectAll();
        GetViewport().PushInput(new InputEventKey { Keycode = Key.Backspace, Pressed = true }, true);
        GetViewport().PushInput(new InputEventKey { Keycode = Key.Backspace, Pressed = false }, true);
        foreach (char c in value)
        {
            GetViewport().PushInput(new InputEventKey { Keycode = (Key)c, Unicode = c, Pressed = true }, true);
            GetViewport().PushInput(new InputEventKey { Keycode = (Key)c, Unicode = c, Pressed = false }, true);
        }
        await Frames(); Check(input.Text == value, "real_key_input:" + value);
    }
    private async Task Escape()
    {
        GetViewport().PushInput(new InputEventKey { Keycode = Key.Escape, Pressed = true }, true);
        GetViewport().PushInput(new InputEventKey { Keycode = Key.Escape, Pressed = false }, true);
        await Frames();
    }
    private async Task Click(Button button)
    {
        Check(!button.Disabled && button.IsVisibleInTree(), "clickable:" + button.Name);
        // Retained pagination arrows are rotated. GetGlobalRect().Center is
        // not a valid hit point for rotated Controls; use the full transform.
        Vector2 p = button.GetGlobalTransformWithCanvas() * (button.Size / 2);
        GetViewport().PushInput(new InputEventMouseMotion { Position = p, GlobalPosition = p }, true);
        await Frames();
        GD.Print("SHOP_POINTER " + button.Name + " rect=" + button.GetGlobalRect() + " point=" + p + " hovered=" + GetViewport().GuiGetHoveredControl()?.GetPath());
        GetViewport().PushInput(new InputEventMouseButton { Position = p, GlobalPosition = p, ButtonIndex = MouseButton.Left, Pressed = true }, true);
        await Frames();
        GetViewport().PushInput(new InputEventMouseButton { Position = p, GlobalPosition = p, ButtonIndex = MouseButton.Left, Pressed = false }, true);
        await Frames();
    }
    private void Record(Control control)
    {
        var bounds = control.GetGlobalTransformWithCanvas() * new Rect2(Vector2.Zero, control.Size);
        Check(control.IsVisibleInTree() && GetViewport().GetVisibleRect().Encloses(bounds), "visible_bounds:" + control.Name);
        _controls.Add(new { name = control.Name.ToString(), bounds = new[] { bounds.Position.X, bounds.Position.Y, bounds.Size.X, bounds.Size.Y } });
    }
    private void CheckLabelBoxes(SourcePrefabView view)
    {
        foreach (var label in FindAll<Label>(view).Where(l => l.IsVisibleInTree()))
        {
            if (label.GetParent() is not Control owner || !owner.HasMeta("unity_file_id")) continue;
            var source = view.SerializedNode(owner).GetProperty("components").EnumerateArray()
                .SingleOrDefault(c => c.TryGetProperty("kind", out var kind) && kind.GetString() == "text");
            if (source.ValueKind != JsonValueKind.Object) continue;
            var rect = source.GetProperty("rect");
            Check(label.Size.X <= rect[2].GetSingle() + .1f && label.Size.Y <= rect[3].GetSingle() + .1f, "authored_label_box:" + owner.Name);
        }
    }
    private async Task Screenshot(string name)
    {
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        using var image = GetViewport().GetTexture().GetImage(); Check(image.SavePng(Path.Combine(_output, name)) == Error.Ok, "screenshot:" + name);
    }
    private static T Find<T>(Node root, string name) where T : Node => FindAll<T>(root).Single(n => n.Name == name);
    private static IEnumerable<T> FindAll<T>(Node root) where T : Node
    {
        if (root.IsQueuedForDeletion()) yield break;
        if (root is T item) yield return item;
        foreach (var child in root.GetChildren()) foreach (var found in FindAll<T>(child)) yield return found;
    }
}

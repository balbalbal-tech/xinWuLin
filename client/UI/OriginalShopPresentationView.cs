using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

/// <summary>Reusable, read-only original store presentation. No production NPC
/// route calls this view. All server mutations remain structurally absent.</summary>
public partial class OriginalShopPresentationView : Control
{
    public OriginalShopPresentation Model { get; } = new();
    public SourcePrefabView? Store { get; private set; }
    public SourcePrefabView? Cost { get; private set; }
    public SourcePrefabView? Buyback { get; private set; }
    private SourceFormScope _store = null!, _cost = null!, _count = null!;
    private readonly List<Cell> _cells = [];
    private Label _notice = null!;
    private LineEdit _input = null!;
    private Button _next = null!, _previous = null!, _add = null!, _subtract = null!;
    private bool _building, _writingInput;
    private long _viewSession, _boundSelection = -1;
    private LineEdit.TextChangedEventHandler? _quantityChanged;
    private readonly List<(Button Button, Action Callback)> _quantityActions = [];
    private readonly Dictionary<Button, long> _quantityDownEpoch = [];
    private sealed record Cell(Control Root, Button Button, Label Identity)
    { public Action? Callback; public long DownEpoch; }

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore; Ui.Fill(this); Model.Changed += Render;
        _notice = new Label { Name = "OriginalShopSourceBoundary", Position = new(16, 12), Size = new(1850, 66),
            MouseFilter = MouseFilterEnum.Ignore, ZAsRelative = false, ZIndex = 3999 };
        _notice.AddThemeFontOverride("font", SourceFonts.Load(SourceFonts.CjkFallbackPath));
        _notice.AddThemeFontSizeOverride("font_size", 22);
        _notice.AddThemeColorOverride("font_color", Ui.Gold); AddChild(_notice); Visible = false;
    }
    public override void _ExitTree() { Model.Changed -= Render; Model.Close(); }
    public bool Open(ShopPresentationCatalog? catalog, uint clientUiType)
    {
        if (!IsInsideTree()) throw new InvalidOperationException("shop_view_requires_scene_tree");
        Close();
        try { Build(); return Model.Open(catalog, clientUiType); }
        catch { Close(); throw; }
    }
    public void Close()
    {
        _building = true;
        try
        {
            _viewSession++; _boundSelection = -1; _quantityChanged = null; _quantityActions.Clear(); _quantityDownEpoch.Clear();
            Model.Close();
            foreach (var view in new[] { Cost, Buyback, Store })
                if (view is not null && GodotObject.IsInstanceValid(view)) { RemoveChild(view); view.QueueFree(); }
            Store = Cost = Buyback = null; _cells.Clear(); Visible = false;
        }
        finally { _building = false; }
    }
    public override void _UnhandledKeyInput(InputEvent e)
    {
        if (e is not InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape } || !Model.IsOpen) return;
        if (Model.Selected is not null) Model.CancelSelection(Model.SelectionEpoch);
        else if (Buyback?.Visible == true) { Buyback.Visible = false; Render(); }
        else Close();
        GetViewport().SetInputAsHandled();
    }
    private static void DisableAll(SourcePrefabView view)
    {
        foreach (var (_, button) in view.Buttons())
        { button.Disabled = true; button.TooltipText = "原交易协议与服务端规则待核实"; }
        foreach (var input in SourcePrefabView.Descendants(view).OfType<LineEdit>()) input.Editable = false;
    }
    private void Build()
    {
        _building = true;
        try
        {
            long session = _viewSession;
            Action Active(Action action) => () => { if (session == _viewSession && Model.IsOpen) action(); };
            Store = SourcePrefabView.Create(this, "LegacyNpcStoreForm"); Store.ShowRoot(); DisableAll(Store);
            var root = new SourceFormScope(Store.Object("NpcStoreForm") ?? throw new InvalidDataException("shop_source_root_missing"));
            var main = new SourceFormScope(root.Require("m_MainBagForm", "1563745647884904"));
            var sub = new SourceFormScope(root.Require("m_SubBagForm", "1968764083412985"));
            _store = new(root.Require("m_NpcSotreBagForm", "1422012382876098")); // Source misspelling retained.
            foreach (var scope in new[] { main, sub, _store })
                scope.Bind("m_CloseBtn", Active(Close), "OriginalShopClose_" + scope.Root.GetMeta("unity_file_id").AsString());
            // These are the source MainBag/SubBag graphs, not a second inventory.
            // No bag snapshot has been supplied. Hide authored item samples and
            // explain the unbound state instead of showing an invented balance.
            foreach (var scope in new[] { main, sub })
            {
                var grid = scope.Require("m_bagGrid"); var template = Store.GridTemplate(grid) ?? throw new InvalidDataException("shop_bag_template_missing");
                template.Visible = false; grid.TooltipText = "尚未接入已有行囊快照";
                scope.Root.TooltipText = "只读原布局；已有行囊控制器尚未接入";
                foreach (var slot in CloneGrid(Store, grid, 30))
                    foreach (var button in new[] { slot }.Concat(SourcePrefabView.Descendants(slot)).OfType<Button>())
                    { button.Disabled = true; button.TooltipText = "已有行囊未接入；空布局不表示实际空格"; }
            }
            main.Text("m_dollarTxt", "已有行囊尚未接入");
            foreach (string name in new[] { "m_glodTxt", "m_silverTxt", "m_copperTxt" }) main.Text(name, "—");
            sub.Text("m_pageLbl", "—");
            _previous = _store.Bind("m_leftBtn", Active(() => Model.ChangePage(-1, Model.Epoch)), "OriginalShopPrevious");
            _next = _store.Bind("m_rightBtn", Active(() => Model.ChangePage(1, Model.Epoch)), "OriginalShopNext");
            _store.Component<Label>("m_pageText").HorizontalAlignment = HorizontalAlignment.Center;
            var buybackButton = _store.Bind("m_buyBackBtn", Active(ShowBuybackLayout), "OriginalShopBuybackLayout");
            buybackButton.TooltipText = "查看原回购布局；服务端回购记录未接入";
            var stockGrid = _store.Require("m_bagGrid", "1533662763483070");
            foreach (var slot in CloneGrid(Store, stockGrid, OriginalShopPresentation.PageSize))
            {
                var button = slot.GetChildren().OfType<Button>().Single();
                button.Name = "OriginalShopRow_" + _cells.Count;
                var label = new Label { Name = "OriginalShopRowIdentity", Position = button.Position, Size = button.Size,
                    MouseFilter = MouseFilterEnum.Ignore, AutowrapMode = TextServer.AutowrapMode.Arbitrary,
                    HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
                    ZAsRelative = false, ZIndex = button.ZIndex + 1 };
                label.AddThemeFontOverride("font", SourceFonts.Load(SourceFonts.CjkFallbackPath));
                label.AddThemeFontSizeOverride("font_size", 20); slot.AddChild(label);
                var cell = new Cell(slot, button, label); _cells.Add(cell);
                button.ButtonDown += () => cell.DownEpoch = Model.Epoch;
            }
            Cost = SourcePrefabView.Create(this, "LegacyBuyCostForm"); Cost.ShowRoot(); Cost.SetLegacyLayerOffset(1500); DisableAll(Cost);
            _cost = new(Cost.Object("BuyCostForm") ?? throw new InvalidDataException("shop_cost_root_missing"));
            _count = new(_cost.Require("m_countInputObj", "1884222269845236"));
            _input = _count.Component<LineEdit>("m_countLbl"); _input.Editable = true; _input.MaxLength = 16;
            _input.Name = "OriginalShopQuantity";
            _add = _count.Component<Button>("m_addBtn"); _add.Name = "OriginalShopQuantityAdd";
            _subtract = _count.Component<Button>("m_subBtn"); _subtract.Name = "OriginalShopQuantitySubtract";
            _cost.Component<Button>("m_cancelBtn").Name = "OriginalShopCancelQuantity";
            _cost.Component<Button>("m_closeBg").Name = "OriginalShopCancelBackground";
            foreach (var button in new[] { _add, _subtract, _cost.Component<Button>("m_cancelBtn"), _cost.Component<Button>("m_closeBg") })
                button.ButtonDown += () => _quantityDownEpoch[button] = Model.SelectionEpoch;
            var cancelLabel = SourcePrefabView.Descendants(_cost.Require("m_cancelBtn")).OfType<Label>().Single();
            SourcePrefabView.SetSourceText(cancelLabel, "返回");
            _cost.Text("m_confirmBtnName", "交易待恢复");
            var confirm = _cost.Component<Button>("m_buyBtn"); confirm.Name = "OriginalShopTransactionBlocked";
            confirm.Disabled = true; confirm.TooltipText = OriginalShopPresentation.TransactionBlocker;
            // The original price/unit glyphs are presentation only, not proof
            // that any particular server currency would be deducted.
            Cost.Visible = false;
            FitCostLabels(); FitAuthoredLabel(Store, _store.Component<Label>("m_pageText"));
        }
        finally { _building = false; }
    }
    private static IEnumerable<Control> CloneGrid(SourcePrefabView view, Control grid, int count)
    {
        var config = view.SerializedNode(grid).GetProperty("components").EnumerateArray().Select(c => c.GetProperty("serialized"))
            .Single(c => c.TryGetProperty("m_template", out _));
        int line = config.GetProperty("maxPerLine").GetInt32(), arrangement = config.GetProperty("arrangement").GetInt32();
        var spacing = view.GridCell(grid);
        if (line <= 0 || spacing.X <= 0 || spacing.Y <= 0 || arrangement is not (0 or 1)) throw new InvalidDataException("shop_source_grid_invalid");
        var template = view.GridTemplate(grid) ?? throw new InvalidDataException("shop_source_template_missing"); template.Visible = false;
        for (int i = 0; i < count; i++)
        {
            var slot = view.CloneSubtree(template, grid);
            slot.Position = arrangement == 0 ? new(i % line * spacing.X, i / line * spacing.Y) : new(i / line * spacing.X, i % line * spacing.Y);
            foreach (string hidden in new[] { "$lock", "$don", "$careerLimitObj", "$attLimitObj", "$bindObj", "$flag", "select", "$quality", "$icon", "$num", "$itemObj" })
                if (SourcePrefabView.ChildNamed(slot, hidden) is { } child) child.Visible = false;
            yield return slot;
        }
    }
    private void ShowBuybackLayout()
    {
        if (!Model.IsOpen || Model.Selected is not null) return;
        if (Buyback is null)
        {
            Buyback = SourcePrefabView.Create(this, "LegacyNpcBackBuyForm"); Buyback.ShowRoot(); Buyback.SetLegacyLayerOffset(1500); DisableAll(Buyback);
            var scope = new SourceFormScope(Buyback.Object("NpcBackBuyForm") ?? throw new InvalidDataException("shop_buyback_root_missing"));
            foreach (var slot in CloneGrid(Buyback, scope.Require("m_bagGrid", "1354183890319567"), 20))
                foreach (var button in new[] { slot }.Concat(SourcePrefabView.Descendants(slot)).OfType<Button>()) button.Disabled = true;
            foreach (string member in new[] { "m_CloseBtn", "m_BackBtn" })
            {
                var original = Buyback; long session = _viewSession;
                scope.Bind(member, () => { if (session == _viewSession && ReferenceEquals(Buyback, original)) { original.Visible = false; Render(); } }, "OriginalShopBuyback" + member);
            }
            foreach (var label in SourcePrefabView.Descendants(Buyback).OfType<Label>())
            {
                if (label.Text.Contains("点击物品")) SourcePrefabView.SetSourceText(label, "回购记录尚未接入");
                if (label.GetParent().GetParent() == scope.Require("m_BackBtn")) SourcePrefabView.SetSourceText(label, "返回");
                FitAuthoredLabel(Buyback, label);
            }
        }
        Buyback.Visible = true; Render();
    }
    private void Render()
    {
        if (_building || Store is null || Cost is null) return;
        Visible = Model.IsOpen; if (!Visible) return;
        bool selected = Model.Selected is not null, buyback = Buyback?.Visible == true;
        _notice.Text = (Model.Origin == ShopPresentationOrigin.SyntheticUiFixture ? "SYNTHETIC UI · 界面测试数据，不是原商店货单" : "原客户端表只读审阅，不代表 GS 商店库存") +
            "\n" + (buyback ? "回购记录来源未接入；空布局不代表没有已售物品" : selected ? "仅显示客户端计价；服务端货单、币种与扣款规则待核实" : "点击条目查看数量与显示价格；交易尚未接通");
        _store.Text("m_pageText", Model.PageCount == 0 ? "0/0" : $"{Model.Page + 1}/{Model.PageCount}");
        FitAuthoredLabel(Store, _store.Component<Label>("m_pageText"));
        _previous.Disabled = selected || buyback || Model.Page == 0;
        _next.Disabled = selected || buyback || Model.PageCount == 0 || Model.Page + 1 >= Model.PageCount;
        var rows = Model.VisibleRows;
        for (int i = 0; i < _cells.Count; i++)
        {
            var cell = _cells[i]; var row = i < rows.Count ? rows[i] : null; long epoch = Model.Epoch;
            if (cell.Callback is not null) cell.Button.Pressed -= cell.Callback;
            cell.Callback = () =>
            {
                long down = cell.DownEpoch; cell.DownEpoch = 0;
                if (row is not null && Buyback?.Visible != true && (down == 0 || down == epoch)) Model.Select(row.Id, epoch);
            };
            cell.Button.Pressed += cell.Callback; cell.Button.Disabled = row is null || selected || buyback;
            cell.Button.MouseFilter = MouseFilterEnum.Stop;
            cell.Button.TooltipText = row is null ? "本页无条目" : $"{row.Name}\n客户端行 {row.Id} / itemTypeID {row.ItemTypeId}\n直接模式计数 {row.ItemCount}；数量框计数独立\ncostOptional={row.CostOptional}（币种含义未证）";
            cell.Identity.Text = row?.Name ?? ""; cell.Identity.Visible = row is not null;
            var item = SourcePrefabView.ChildNamed(cell.Root, "$itemObj"); if (item is not null) item.Visible = row is not null;
            var image = SourcePrefabView.ChildComponent<SourcePrefabImage>(cell.Root, "$icon");
            if (image is not null)
            {
                image.Texture = row?.IconKey is string key ? SourceIcons.Get(key) : null; image.QueueRedraw();
                if (image.GetParent() is Control icon) icon.Visible = image.Texture is not null;
                cell.Identity.Visible = row is not null && image.Texture is null;
            }
            if (SourcePrefabView.ChildComponent<Label>(cell.Root, "$num") is { } number)
            {
                SourcePrefabView.SetSourceText(number, row is null ? "" : "x" + row.ItemCount);
                ((Control)number.GetParent()).Visible = row is { ItemStack: not 1 };
            }
        }
        Cost.Visible = selected;
        if (!selected) return;
        if (_boundSelection != Model.SelectionEpoch)
        {
            _boundSelection = Model.SelectionEpoch; long selectionEpoch = _boundSelection, session = _viewSession;
            if (_quantityChanged is not null) _input.TextChanged -= _quantityChanged;
            _quantityChanged = text => { if (!_writingInput && session == _viewSession) Model.SetQuantity(text, selectionEpoch); };
            _input.TextChanged += _quantityChanged;
            foreach (var (button, callback) in _quantityActions) button.Pressed -= callback;
            _quantityActions.Clear();
            void BindQuantity(Button button, Action action)
            {
                Action callback = () => { _quantityDownEpoch.Remove(button, out long gesture); if (session == _viewSession && (gesture == 0 || gesture == selectionEpoch)) action(); };
                // These four controls persist throughout one source form. The
                // immutable callback token rejects old-selection callbacks.
                button.MouseFilter = MouseFilterEnum.Stop; button.Disabled = false;
                button.Pressed += callback; _quantityActions.Add((button, callback));
            }
            BindQuantity(_add, () => Model.AdjustQuantity(1, selectionEpoch));
            BindQuantity(_subtract, () => Model.AdjustQuantity(-1, selectionEpoch));
            BindQuantity(_cost.Component<Button>("m_cancelBtn"), () => Model.CancelSelection(selectionEpoch));
            BindQuantity(_cost.Component<Button>("m_closeBg"), () => Model.CancelSelection(selectionEpoch));
        }
        _cost.Text("m_itemName", Model.Selected!.Name);
        var cost = Model.DisplayCost;
        _cost.Text("m_goldNum", cost?.Gold.ToString() ?? "—"); _cost.Text("m_silverNum", cost?.Silver.ToString() ?? "—");
        _cost.Text("m_copperNum", cost?.Copper.ToString() ?? "—"); _cost.Text("m_weightNum", cost?.Weight?.ToString() ?? "—");
        if (Model.Quantity is uint quantity && _input.Text != quantity.ToString())
        { _writingInput = true; try { _input.Text = quantity.ToString(); } finally { _writingInput = false; } }
        _input.TooltipText = Model.QuantityError.Length > 0 ? "请输入 0–999 的整数；无效输入不会换算价格" : "原数量框范围 0–999；0 表示不购买";
        _add.Disabled = Model.Quantity is null or >= OriginalShopPresentation.QuantityMaximum;
        _subtract.Disabled = Model.Quantity is null or <= OriginalShopPresentation.QuantityMinimum;
        FitCostLabels();
    }
    private void FitCostLabels()
    {
        if (Cost is null) return;
        foreach (var label in SourcePrefabView.Descendants(Cost).OfType<Label>()) FitAuthoredLabel(Cost, label);
    }
    private static void FitAuthoredLabel(SourcePrefabView view, Label label)
    {
        if (label.HasMeta("shop_box_fitting") && label.GetMeta("shop_box_fitting").AsBool()) return;
        if (label.GetParent() is not Control owner || !owner.HasMeta("unity_file_id")) return;
        var component = view.SerializedNode(owner).GetProperty("components").EnumerateArray()
            .SingleOrDefault(c => c.TryGetProperty("kind", out var kind) && kind.GetString() == "text");
        if (component.ValueKind != System.Text.Json.JsonValueKind.Object) return;
        if (!label.HasMeta("shop_authored_box"))
        {
            // Retire only the renderer's resize callbacks for this component.
            // They can capture Godot's expanded initial minimum, not the source
            // rectangle, for labels containing initial localized source text.
            foreach (var connection in label.GetSignalConnectionList(Control.SignalName.MinimumSizeChanged))
                label.Disconnect(Control.SignalName.MinimumSizeChanged, connection["callable"].AsCallable());
            label.RemoveMeta("unity_resize_height"); label.SetMeta("shop_authored_box", true);
            label.MinimumSizeChanged += () =>
            {
                if (GodotObject.IsInstanceValid(label) && !label.IsQueuedForDeletion() &&
                    GodotObject.IsInstanceValid(view) && view.IsInsideTree()) FitAuthoredLabel(view, label);
            };
        }
        label.SetMeta("shop_box_fitting", true);
        try
        {
        var rect = component.GetProperty("rect"); var size = new Vector2(rect[2].GetSingle(), rect[3].GetSingle());
        label.AutowrapMode = TextServer.AutowrapMode.Off; label.ClipText = true;
        int fontSize = component.GetProperty("fontSize").GetInt32(); var font = label.GetThemeFont("font");
        while (fontSize > 1)
        {
            var measured = font.GetStringSize(label.Text, HorizontalAlignment.Left, -1, fontSize);
            if (measured.X <= size.X && measured.Y <= size.Y) break;
            fontSize--;
        }
        if (label.GetThemeFontSize("font_size") != fontSize) label.AddThemeFontSizeOverride("font_size", fontSize);
        label.Position = new Vector2(rect[0].GetSingle(), rect[1].GetSingle()); label.Size = size;
        }
        finally { label.SetMeta("shop_box_fitting", false); }
    }
}

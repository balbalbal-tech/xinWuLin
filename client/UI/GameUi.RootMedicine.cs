using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private object? _rootMedicineOwner, _rootMedicineHero, _rootMedicineBladeOwner;
    private RootMedicineSnapshot? _rootMedicine;
    private Func<MobileRootMedicineItem, bool>? _rootMedicineCanUse;
    private Func<MobileRootMedicineItem, long, bool>? _rootMedicineUse;
    private Func<bool>? _rootMedicineSupply;
    private bool _rootMedicineCanSupply;
    private long? _rootMedicineHp, _rootMedicineMaxHp, _rootMedicineMp, _rootMedicineMaxMp;
    private Button? _mobileRootMedicineSupply;
    private SourcePrefabView? _rootMedicineTip;
    private MobileRootMedicineItem? _rootMedicineTipItem;
    private long _rootMedicineTipEpoch;
    private string _rootMedicineLastError = "";
    private bool RootMedicineKnown => _rootMedicineOwner is not null && _rootMedicineHero is not null &&
        MobileRootMedicineV2Contract.AnyState(_rootMedicine?.Value);
    private bool RootMedicineTipOpen => MobileEquipmentOpen && _rootMedicineTip is { } tip &&
        GodotObject.IsInstanceValid(tip) && !tip.IsQueuedForDeletion() && ReferenceEquals(tip, _sourceItemTip);
    private bool RootMedicineHp(MobileRootMedicineItem item) => MobileRootMedicineQuickUse.IsHp(_rootMedicine?.Value,item);
    private string RootMedicineName(MobileRootMedicineItem item) => _rootMedicine?.Value?.ConfiguredGrant is{} g&&g.Item.SourceInstanceId==item.SourceInstanceId?g.Name:RootMedicineHp(item)?"续命丹":"无常散";
    private MobileRootMedicineItem? CurrentRootMedicine(long instance) => RootMedicineKnown ?
        _rootMedicine!.Value!.Items.SingleOrDefault(i => i.SourceInstanceId == instance) : null;
    private bool RootMedicineUseReady(MobileRootMedicineItem item) => RootMedicineKnown &&
        _rootMedicine is { State: MobileMedicineLoadState.Ready, Pending: false } &&
        ReferenceEquals(item, CurrentRootMedicine(item.SourceInstanceId)) && _rootMedicineCanUse?.Invoke(item) == true;
    internal static string RootMedicineReason(string? error) => error switch
    {
        MobileRootMedicineContract.DeadError => "角色已死亡，不能领取或使用药品。",
        MobileRootMedicineContract.FullError => "对应资源已满，没有消耗药品。",
        MobileRootMedicineContract.StaleError => "状态已变化，请确认最新数量后重试。",
        MobileRootMedicineContract.SupplyError => "本角色已领取过这批测试药。",
        MobileRootMedicineContract.PendingError => "正在等待药品操作完成，请勿重复点击。",
        "configured_medicine_lifetime_supply_used" => "本角色已领取过这件配置药，耗尽后不会补发。",
        "configured_medicine_disabled" => "配置药供给目前未开放。",
        "configured_medicine_supply_precondition" => "请先完成原测试药与8/9武器供给，再刷新状态。",
        "root_medicine_view_required" => "请重新打开K技能栏或背包，取得当前药品状态后再领取。",
        "root_medicine_view_expired" => "领取状态已过期，请重新打开K技能栏或背包刷新。",
        "root_medicine_waiting_for_completion" => "结果尚未确认；不会自动重复领取或使用。",
        null or "" => "",
        _ => "药品操作未完成，请查看最新状态后重试。"
    };
    internal void ObserveMobileRootMedicine(object owner, object hero, object bladeOwner, RootMedicineSnapshot snapshot, bool canSupply,
        long? hp, long? maxHp, long? mp, long? maxMp, Func<MobileRootMedicineItem, bool> canUse, Func<bool> supply,
        Func<MobileRootMedicineItem, long, bool> use, Func<MobileRootMedicineItem, long, bool>? quickUse = null)
    {
        bool ownerChanged = !ReferenceEquals(owner, _rootMedicineOwner) || !ReferenceEquals(hero, _rootMedicineHero);
        var oldTip = RootMedicineTipOpen ? _rootMedicineTipItem : null;
        bool changed = ownerChanged || !ReferenceEquals(snapshot.Value, _rootMedicine?.Value) || snapshot.State != _rootMedicine?.State ||
            snapshot.Pending != _rootMedicine?.Pending || snapshot.Error != _rootMedicine?.Error || hp != _rootMedicineHp || maxHp != _rootMedicineMaxHp || mp != _rootMedicineMp || maxMp != _rootMedicineMaxMp;
        // Bag callbacks capture exact authoritative item objects. A fresh
        // deserialized state must rebind even when all item values are equal.
        bool inventoryChanged = ownerChanged || !ReferenceEquals(snapshot.Value?.Items, _rootMedicine?.Value?.Items);
        _rootMedicineOwner = owner; _rootMedicineHero = hero; _rootMedicineBladeOwner = bladeOwner; _rootMedicine = snapshot;
        _rootMedicineCanSupply = canSupply; _rootMedicineCanUse = canUse; _rootMedicineSupply = supply; _rootMedicineUse = use;
        _rootMedicineHp = hp; _rootMedicineMaxHp = maxHp; _rootMedicineMp = mp; _rootMedicineMaxMp = maxMp;
        if (ownerChanged) { ResetMobileRootMedicineQuickUse(); _rootMedicineLastError = ""; }
        _rootMedicineQuickUse = quickUse;
        if (snapshot.Error != _rootMedicineLastError)
        {
            _rootMedicineLastError = snapshot.Error;
            if (snapshot.Error.Length > 0) SetAdventureNotice(RootMedicineReason(snapshot.Error), prominent: true);
        }
        RenderMobileRootMedicineSupply(); RenderMobileRootMedicineQuickUse();
        if (!MobileEquipmentOpen) { CloseMobileRootMedicineTip(); return; }
        if (inventoryChanged) { CloseMobileRootMedicineTip(); RenderMobileEquipment(); }
        if (changed && !ownerChanged && oldTip is { } old && CurrentRootMedicine(old.SourceInstanceId) is { } current &&
            old.SourceGeneration == current.SourceGeneration) OpenMobileRootMedicineTip(current);
        // Eligibility may change while the same authoritative item and tip remain.
        // Keep its explanation and native action hint consistent with Disabled.
        if (RootMedicineTipOpen && _rootMedicineTipItem is { } shown)
        {
            string status = RootMedicineTipStatus(shown);
            string description = RootMedicineTipDescription(shown, status);
            if (_rootMedicineTip!.Component<Label>("$itemDes") is { } detail && detail.Text != description)
                SourcePrefabView.SetSourceText(detail, description);
            foreach (var button in Tree(_rootMedicineTip).OfType<Button>().Where(b => b.Name == "MobileRootMedicineUseOne"))
            {
                button.Disabled = !RootMedicineUseReady(shown);
                if (button.TooltipText != status)
                {
                    // Retire an already-visible or pending native tooltip before changing its hint.
                    bool wasVisible = button.Visible;
                    button.Hide(); button.TooltipText = status; if (wasVisible) button.Show();
                }
            }
        }
    }
    internal void ResetMobileRootMedicine()
    {
        bool redraw = MobileEquipmentOpen && _rootMedicine?.Value?.Items.Length > 0;
        CloseMobileRootMedicineTip(); ResetMobileRootMedicineQuickUse(); _rootMedicineOwner = _rootMedicineHero = _rootMedicineBladeOwner = null;
        _rootMedicine = null; _rootMedicineCanUse = null; _rootMedicineUse = null; _rootMedicineSupply = null; _rootMedicineCanSupply = false;
        _rootMedicineHp = _rootMedicineMaxHp = _rootMedicineMp = _rootMedicineMaxMp = null; _rootMedicineLastError = "";
        RenderMobileRootMedicineSupply(); if (redraw) RenderMobileEquipment();
    }
    private void CreateMobileRootMedicineSupply(SourcePrefabView panel, Control basic, object bladeOwner, long epoch)
    {
        var table = SourcePrefabView.ChildNamed(basic, "$infoTable") ?? throw new InvalidDataException("root_medicine_status_anchor");
        var button = Ui.Button("领取测试药（各100，仅一次）", () =>
        {
            if (!TumoOwnerCurrent(bladeOwner, epoch) || !MobileTumoDemoOpen || !ReferenceEquals(panel, _mobileTumoPanel) ||
                _mobileRootMedicineSupply is not { } held || !GodotObject.IsInstanceValid(held) || !held.IsVisibleInTree() || held.Disabled ||
                !RootMedicineSupplyReady()) return;
            held.Disabled = true;
            bool queued = _rootMedicineSupply?.Invoke() == true;
            SetAdventureNotice(queued ? "领药请求已提交，等待服务器确认。" : "领药请求未发出，请等待状态同步后重试。", prominent: true);
        }, new Vector2(435, 54));
        button.Name = "MobileRootMedicineSupply"; button.FocusMode = FocusModeEnum.None; button.MouseFilter = MouseFilterEnum.Stop;
        button.Visible = false; button.Disabled = true; table.AddChild(button); _mobileRootMedicineSupply = button;
    }
    private bool RootMedicineSupplyReady() => RootMedicineKnown && _rootMedicine is { State: MobileMedicineLoadState.Ready, Pending: false, Value: {} value } && (!value.Granted||value.CanSupplyConfigured) && _rootMedicineCanSupply;
    private void RenderMobileRootMedicineSupply()
    {
        if (_mobileRootMedicineSupply is not { } button || !GodotObject.IsInstanceValid(button)) return;
        button.Visible = MobileTumoDemoOpen && _mobileTumoView is { RootCombat: true, SourceKnown: true } &&
            _rootMedicineOwner is not null && ReferenceEquals(_rootMedicineBladeOwner, _mobileTumoOwner);
        button.Disabled = !RootMedicineSupplyReady();
        bool configuredOffer=_rootMedicine?.Value is{CanSupplyConfigured:true};
        bool granted = RootMedicineKnown && _rootMedicine!.Value!.Granted;
        button.Text = configuredOffer ? "领取NEW配置药（终身1件）" : granted ? "测试药已领取（仅一次）" : "领取测试药（各100，仅一次）";
        string status = configuredOffer ? "NEW受信配置供给，终身只能领取1件，耗尽或重登不重置额度。" : _rootMedicine?.Pending == true ? "正在等待服务器确认；不会自动重试。" : !RootMedicineKnown ? "药品状态尚未同步。" :
            granted ? "本角色已领取；关闭面板后点击NEW HP/MP药位使用1个，或按 I/F4 打开背包。" : !_rootMedicineCanSupply ? "请停下并等待当前操作结束；死亡时不能领取。" : "NEW一次供给：续命丹、无常散各100，按99+1分栈。按 I/F4 在背包使用。";
        if (_rootMedicine?.Error.Length > 0) status += "\n" + RootMedicineReason(_rootMedicine.Error);
        button.TooltipText = status;
        if (!button.Visible || _mobileTumoPanel?.Object("$jiBenPage?") is not { } basic || SourcePrefabView.ChildComponent<Label>(basic, "$UpdataNeed") is not { } label) return;
        var table = (Control)button.GetParent(); var bounds = SourcePrefabView.BoundsIn(label, table);
        float top = bounds.End.Y + 8;
        if (_mobileBladeGasRefill is { Visible: true } gas && GodotObject.IsInstanceValid(gas)) top = gas.Position.Y + gas.Size.Y + 8;
        button.ZAsRelative = false; button.ZIndex = Math.Clamp(label.ZIndex + 1, -4000, 4000);
        button.AddThemeFontOverride("font", label.GetThemeFont("font")); button.AddThemeFontSizeOverride("font_size", label.GetThemeFontSize("font_size"));
        button.Position = new(bounds.Position.X, top); button.CustomMinimumSize = new(bounds.Size.X, 54); button.Size = button.CustomMinimumSize;
    }
    private void CloseMobileRootMedicineTip()
    {
        ++_rootMedicineTipEpoch;
        if (_rootMedicineTip is { } tip && GodotObject.IsInstanceValid(tip))
        { if (ReferenceEquals(_sourceItemTip, tip)) _sourceItemTip = null; tip.QueueFree(); }
        _rootMedicineTip = null; _rootMedicineTipItem = null;
    }
    private bool BindMobileRootMedicineSlot(SourcePrefabView panel, Control slot, long bagEpoch, uint slotNumber)
    {
        if (!RootMedicineKnown || _rootMedicine!.Value!.Items.SingleOrDefault(i => i.Storage == 1 && i.Slot == slotNumber) is not { } item) return false;
        var owner = _rootMedicineOwner; var hero = _rootMedicineHero;
        VisibleIn(slot, "$itemObj", true); var icon = MobileMedicineIcon.Get(RootMedicineHp(item), out string diagnostic);
        SpriteIn(slot, "$icon", icon); VisibleIn(slot, "$icon", icon is not null);
        TextIn(slot, "$num", item.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)); VisibleIn(slot, "$num", true);
        foreach (var button in Tree(slot).OfType<Button>())
        {
            button.Name = "MobileRootMedicineBagSlot" + item.Slot; button.Disabled = false;
            button.FocusMode = FocusModeEnum.None; button.MouseFilter = MouseFilterEnum.Stop;
            button.TooltipText = RootMedicineName(item) + " ×" + item.Count + "\n" + diagnostic + (item.SourceInstanceId>=10?"\nNEW临时复用资源药图标，非该物品原素材。":"");
            button.Pressed += () =>
            {
                if (!MobileEquipmentOpen || !ReferenceEquals(panel, _mobileEquipmentPanel) || bagEpoch != _mobileEquipmentEpoch ||
                    !ReferenceEquals(owner, _rootMedicineOwner) || !ReferenceEquals(hero, _rootMedicineHero) ||
                    !ReferenceEquals(item, CurrentRootMedicine(item.SourceInstanceId))) return;
                OpenMobileRootMedicineTip(item);
            };
        }
        return true;
    }
    private string RootMedicineTipStatus(MobileRootMedicineItem item)
    {
        bool hp = RootMedicineHp(item); string resource = hp ? "HP" : "MP";
        long? value = hp ? _rootMedicineHp : _rootMedicineMp, max = hp ? _rootMedicineMaxHp : _rootMedicineMaxMp;
        string status = _rootMedicine?.Pending == true ? "正在等待服务器结果，数量尚未确认。" : RootMedicineUseReady(item) ? "点击下方使用1个。" :
            _rootMedicineHp == 0 ? "角色已死亡，不能使用药品。" : value == max && max > 0 ? resource + "已满，不消耗药品。" : "请停下并等待状态同步。";
        if (_rootMedicine?.Error.Length > 0) status += "\n" + RootMedicineReason(_rootMedicine.Error);
        return status;
    }
    private string RootMedicineTipDescription(MobileRootMedicineItem item, string status)
    {
        bool hp = RootMedicineHp(item); string resource = hp ? "HP" : "MP";
        long? value = hp ? _rootMedicineHp : _rootMedicineMp, max = hp ? _rootMedicineMaxHp : _rootMedicineMaxMp;
        int percent=MobileRootMedicineQuickUse.Definition(_rootMedicine?.Value,item)?.Percent??60;
        return "单次恢复最大" + resource + "的" + percent + "%，不超过上限。\n" +
            (value is { } current && max is { } maximum ? $"实际{resource}：{current}/{maximum}\n" : $"实际{resource}：未同步\n") +
            (item.SourceInstanceId>=10?"NEW终身1件额度；原冷却未实现，等级仅作元数据。\nNEW复用HP/MP药图标，不是本物品原素材。\n":"本角色各100个，仅领取一次；死亡时不能吃药。\n") + status;
    }
    private void OpenMobileRootMedicineTip(MobileRootMedicineItem item)
    {
        if (!MobileEquipmentOpen || !RootMedicineKnown || !ReferenceEquals(item, CurrentRootMedicine(item.SourceInstanceId)) ||
            _rootMedicine?.Value is not { } state || _rootMedicineOwner is not { } owner || _rootMedicineHero is not { } hero) return;
        CloseMobileMedicineTip(); CloseMobileRootMedicineTip(); var bag = _mobileEquipmentPanel;
        long epoch = _rootMedicineTipEpoch, bagEpoch = _mobileEquipmentEpoch;
        if (_sourceItemTip is { } old && GodotObject.IsInstanceValid(old)) old.QueueFree();
        var tip = SourcePrefabView.Create(_modal, "LegacyItemTips", exclusiveTextureLifetime: true);
        _rootMedicineTip = _sourceItemTip = tip; _rootMedicineTipItem = item;
        tip.ShowRoot(); tip.SetLegacyLayerOffset(1500); tip.MouseFilter = MouseFilterEnum.Stop;
        foreach (var (_, button) in tip.Buttons()) button.Disabled = true;
        if (tip.Bind("$closeBg", () =>
        {
            if (epoch != _rootMedicineTipEpoch || !ReferenceEquals(tip, _rootMedicineTip)) return;
            CloseMobileRootMedicineTip();
        }, "MobileRootMedicineTipClose") is { } close) close.Disabled = false;
        bool hp = RootMedicineHp(item); string resource = hp ? "HP" : "MP";
        string status = RootMedicineTipStatus(item);
        tip.SetText("$itemName", RootMedicineName(item)); tip.SetText("$itemClass", item.SourceInstanceId>=10?"NEW封闭适配 · 原GS数值":"NEW测试供给 · 原药效果");
        tip.SetText("$itemDurable", "—"); tip.SetText("$itemCount_Bag", item.Count.ToString()); tip.SetText("$itemCount_Bank", "—");
        tip.SetText("$itemStack", item.Count + "/" + (_rootMedicine?.Value?.ConfiguredGrant is{} g&&g.Item.SourceInstanceId==item.SourceInstanceId?g.MaximumStack:99)); tip.SetText("$itemFlagInfo", "不可装备 · 服务器背包slot" + item.Slot);
        tip.SetText("$itemDes", RootMedicineTipDescription(item, status));
        foreach (string name in new[] { "$gold", "$sliver", "$coin" }) tip.SetText(name, "—");
        foreach (string name in new[] { "$miJiAttr", "$LinshiEquipInfo" }) tip.SetVisible(name, false);
        var icon = MobileMedicineIcon.Get(hp, out string diagnostic); SpriteIn(tip, "$itemIcon", icon); tip.SetVisible("$itemIcon", icon is not null);
        if (SourcePrefabView.ChildComponent<SourcePrefabImage>(tip, "$itemIcon") is { } image) image.TooltipText = "NEW外观映射 · " + diagnostic;
        var grid = tip.Object("$btnGrid?") ?? throw new InvalidDataException("root_medicine_original_actions_missing");
        var template = tip.GridTemplate(grid) ?? throw new InvalidDataException("root_medicine_original_action_template_missing"); template.Visible = false;
        var row = tip.CloneSubtree(template, grid); TextIn(row, "$name", "使用1个");
        foreach (var button in Tree(row).OfType<Button>())
        {
            button.Name = "MobileRootMedicineUseOne"; button.Disabled = !RootMedicineUseReady(item);
            button.FocusMode = FocusModeEnum.None; button.MouseFilter = MouseFilterEnum.Stop; button.TooltipText = status;
            button.Pressed += () =>
            {
                if (epoch != _rootMedicineTipEpoch || !ReferenceEquals(owner, _rootMedicineOwner) || !ReferenceEquals(hero, _rootMedicineHero) ||
                    !GodotObject.IsInstanceValid(button) || button.IsQueuedForDeletion() || button.Disabled || !RootMedicineTipOpen ||
                    bagEpoch != _mobileEquipmentEpoch || !ReferenceEquals(bag, _mobileEquipmentPanel) ||
                    state.Revision != _rootMedicine?.Value?.Revision || !RootMedicineUseReady(item)) return;
                button.Disabled = true;
                bool queued = _rootMedicineUse?.Invoke(item, state.Revision) == true;
                SetAdventureNotice(queued ? "使用请求已提交，等待库存与" + resource + "确认。" : "使用请求未发出，请确认最新状态后重试。", prominent: true);
            };
        }
    }
}

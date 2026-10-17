using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private readonly MobileMedicineFeedback _mobileMedicineFeedback = new();
    private object? _mobileMedicineBagOwner, _mobileMedicineBagHero;
    private MobileMedicineSnapshot? _mobileMedicineBagSnapshot;
    private Func<MobileMedicineItem, long, bool>? _mobileMedicineUse;
    private Func<bool>? _mobileMedicineRefresh;
    private bool _mobileMedicineCanUse,_mobileHpMedicineCanUse;
    private long? _mobileMedicineMp, _mobileMedicineMaxMp, _mobileMedicineHp, _mobileMedicineMaxHp;
    private MobileMedicineItem? CurrentMedicineItem(bool hp)=>hp?_mobileMedicineBagSnapshot?.HpItem:_mobileMedicineBagSnapshot?.Item;
    private bool CurrentMedicineCanUse(bool hp)=>hp?_mobileHpMedicineCanUse:_mobileMedicineCanUse;
    private SourcePrefabView? _mobileMedicineTip;
    private MobileMedicineItem? _mobileMedicineTipItem;
    private long _mobileMedicineTipEpoch;
    private bool MobileMedicineTipOpen => MobileEquipmentOpen && _mobileMedicineTip is { } tip &&
        GodotObject.IsInstanceValid(tip) && !tip.IsQueuedForDeletion() && ReferenceEquals(tip, _sourceItemTip);

    internal void ObserveMobileMedicineBag(object owner, object hero, MobileMedicineSnapshot snapshot, bool canUse,
        long? mp, long? maxMp, Func<bool> refresh, Func<MobileMedicineItem, long, bool> use, bool canUseHp=false, long? hp=null, long? maxHp=null)
    {
        ObserveMobileMedicineFeedback(owner, hero, snapshot);
        bool ownerChanged = !ReferenceEquals(owner, _mobileMedicineBagOwner) || !ReferenceEquals(hero, _mobileMedicineBagHero);
        bool inventoryChanged = ownerChanged || !ReferenceEquals(snapshot.Item, _mobileMedicineBagSnapshot?.Item) || !ReferenceEquals(snapshot.HpItem, _mobileMedicineBagSnapshot?.HpItem);
        bool tipChanged = inventoryChanged || !ReferenceEquals(snapshot.Value, _mobileMedicineBagSnapshot?.Value) ||
            snapshot.State != _mobileMedicineBagSnapshot?.State || snapshot.Error != _mobileMedicineBagSnapshot?.Error ||
            snapshot.UsePending != _mobileMedicineBagSnapshot?.UsePending || canUse != _mobileMedicineCanUse || mp != _mobileMedicineMp || maxMp != _mobileMedicineMaxMp || canUseHp != _mobileHpMedicineCanUse || hp != _mobileMedicineHp || maxHp != _mobileMedicineMaxHp;
        var previousTipItem = MobileMedicineTipOpen ? _mobileMedicineTipItem : null;
        _mobileMedicineBagOwner = owner; _mobileMedicineBagHero = hero; _mobileMedicineBagSnapshot = snapshot;
        _mobileHpMedicineCanUse=canUseHp; _mobileMedicineHp=hp; _mobileMedicineMaxHp=maxHp;
        _mobileMedicineCanUse = canUse; _mobileMedicineUse = use; _mobileMedicineRefresh = refresh; _mobileMedicineMp = mp; _mobileMedicineMaxMp = maxMp;
        if (!MobileEquipmentOpen) { CloseMobileMedicineTip(); return; }
        if (inventoryChanged) { CloseMobileMedicineTip(); RenderMobileEquipment(); }
        if (tipChanged && !ownerChanged && previousTipItem is { } old && CurrentMedicineItem(old.IsHpMedicine) is { } current &&
            old.SourceInstanceId == current.SourceInstanceId && old.SourceGeneration == current.SourceGeneration)
            OpenMobileMedicineTip(current);
    }
    private void ObserveMobileMedicineFeedback(object owner, object hero, MobileMedicineSnapshot snapshot)
    {
        if (_mobileMedicineFeedback.Observe(owner, hero, snapshot) is { } feedback)
            SetAdventureNotice(feedback, prominent: true);
    }
    internal void ResetMobileMedicineBag()
    {
        _mobileMedicineFeedback.Reset();
        bool redraw = MobileEquipmentOpen && (_mobileMedicineBagSnapshot?.Item is not null || _mobileMedicineBagSnapshot?.HpItem is not null);
        CloseMobileMedicineTip(); _mobileMedicineBagOwner = _mobileMedicineBagHero = null;
        _mobileMedicineBagSnapshot = null; _mobileMedicineUse = null; _mobileMedicineRefresh = null; _mobileMedicineCanUse = false;
        _mobileMedicineMp = _mobileMedicineMaxMp = _mobileMedicineHp = _mobileMedicineMaxHp = null; _mobileHpMedicineCanUse=false;
        if (redraw) RenderMobileEquipment();
    }
    private void CloseMobileMedicineTip()
    {
        _mobileMedicineTipEpoch++;
        if (_mobileMedicineTip is { } tip && GodotObject.IsInstanceValid(tip))
        {
            if (ReferenceEquals(_sourceItemTip, tip)) _sourceItemTip = null;
            tip.QueueFree();
        }
        _mobileMedicineTip = null; _mobileMedicineTipItem = null;
    }
    private void BindMobileMedicineSlot(SourcePrefabView panel, Control slot, long bagEpoch, bool hp=false)
    {
        if (CurrentMedicineItem(hp) is not { Storage: 1, Count: > 0, CanEquip: false } item || item.Slot!=(hp?7u:6u) || item.IsHpMedicine!=hp) return;
        object? owner = _mobileMedicineBagOwner, hero = _mobileMedicineBagHero;
        if (owner is null || hero is null) return;
        VisibleIn(slot, "$itemObj", true);
        var icon = MobileMedicineIcon.Get(item.IsHpMedicine, out string diagnostic);
        SpriteIn(slot, "$icon", icon); VisibleIn(slot, "$icon", icon is not null);
        TextIn(slot, "$num", item.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)); VisibleIn(slot, "$num", true);
        foreach (var button in Tree(slot).OfType<Button>())
        {
            button.Name = hp?"MobileHpMedicineBagSlot7":"MobileMedicineBagSlot6"; button.Disabled = false; button.MouseFilter = MouseFilterEnum.Stop; button.FocusMode = FocusModeEnum.None;
            button.TooltipText = item.Name + " ×" + item.Count + "\n" + diagnostic;
            button.Pressed += () =>
            {
                if (!MobileEquipmentOpen || !ReferenceEquals(panel, _mobileEquipmentPanel) || bagEpoch != _mobileEquipmentEpoch ||
                    !ReferenceEquals(owner, _mobileMedicineBagOwner) || !ReferenceEquals(hero, _mobileMedicineBagHero) ||
                    !ReferenceEquals(item, CurrentMedicineItem(item.IsHpMedicine))) return;
                _mobileMedicineRefresh?.Invoke(); // One real query per explicit tip-open, never a per-frame poll.
                OpenMobileMedicineTip(item);
            };
        }
    }
    private void OpenMobileMedicineTip(MobileMedicineItem item)
    {
        if (!MobileEquipmentOpen || !ReferenceEquals(item, CurrentMedicineItem(item.IsHpMedicine)) ||
            _mobileMedicineBagSnapshot?.Value is not { } state || _mobileMedicineBagOwner is not { } owner || _mobileMedicineBagHero is not { } hero) return;
        bool hp=item.IsHpMedicine; bool canUse=CurrentMedicineCanUse(hp); string resource=hp?"HP":"MP";
        CloseMobileMedicineTip(); long epoch = _mobileMedicineTipEpoch, bagEpoch = _mobileEquipmentEpoch;
        var bag = _mobileEquipmentPanel; var snapshot = _mobileMedicineBagSnapshot;
        if (_sourceItemTip is { } old && GodotObject.IsInstanceValid(old)) old.QueueFree();
        var tip = SourcePrefabView.Create(_modal, "LegacyItemTips", exclusiveTextureLifetime: true);
        _sourceItemTip = _mobileMedicineTip = tip; _mobileMedicineTipItem = item;
        tip.ShowRoot(); tip.SetLegacyLayerOffset(1500); tip.MouseFilter = MouseFilterEnum.Stop;
        foreach (var (_, button) in tip.Buttons()) button.Disabled = true;
        if (tip.Bind("$closeBg", CloseMobileMedicineTip, "MobileMedicineTipClose") is { } close) close.Disabled = false;
        tip.SetText("$itemName", item.Name); tip.SetText("$itemClass", "NEW练习药品");
        tip.SetText("$itemDurable", "—"); tip.SetText("$itemCount_Bag", item.Count.ToString());
        tip.SetText("$itemCount_Bank", "—"); tip.SetText("$itemStack", item.Count + "/99");
        string status = snapshot.UsePending ? $"正在等待服务器使用结果；数量与{resource}尚未确认。" : snapshot.State switch
        {
            MobileMedicineLoadState.Loading => "正在查询服务器药品状态…",
            MobileMedicineLoadState.Error => "药品操作未完成：" + snapshot.Error,
            MobileMedicineLoadState.Unknown => "药品状态尚未同步。",
            _ => canUse ? "服务器允许单次使用。" : $"当前不能使用，请核对实际{resource}与角色状态。"
        };
        if (snapshot.Error.Length > 0 && snapshot.UsePending) status += "\n" + snapshot.Error;
        tip.SetText("$itemFlagInfo", $"服务器背包slot{item.Slot} · 不可装备");
        string effect=hp?"GS续命丹(1/0/42)：单次恢复最大HP的60%，以服务器实际结算为准。\nNEW：30001仅借用原图外观；不能复活，死亡与生命反转状态拒绝使用。\n":"GS无常散(1/0/45)：单次恢复最大MP的60%，以服务器实际结算为准。\nNEW：31257仅借用原图外观，不表示原一元复始丹的效果；此页仅使用1个。\n";
        long? current=hp?_mobileMedicineHp:_mobileMedicineMp, maximum=hp?_mobileMedicineMaxHp:_mobileMedicineMaxMp;
        tip.SetText("$itemDes", effect+(current is {} value&&maximum is {} max?$"实际{resource}：{value}/{max}\n":$"实际{resource}：未同步\n")+status);
        foreach (string name in new[] { "$gold", "$sliver", "$coin" }) tip.SetText(name, "—");
        foreach (string name in new[] { "$miJiAttr", "$LinshiEquipInfo" }) tip.SetVisible(name, false);
        var icon = MobileMedicineIcon.Get(item.IsHpMedicine, out string diagnostic);
        SpriteIn(tip, "$itemIcon", icon); tip.SetVisible("$itemIcon", icon is not null);
        if (SourcePrefabView.ChildComponent<SourcePrefabImage>(tip, "$itemIcon") is { } image) image.TooltipText = diagnostic;
        if (icon is null) tip.SetText("$itemFlagInfo", "不可装备 · " + diagnostic);
        var grid = tip.Object("$btnGrid?") ?? throw new InvalidDataException("mobile_medicine_original_item_actions_missing");
        var template = tip.GridTemplate(grid) ?? throw new InvalidDataException("mobile_medicine_original_item_action_template_missing");
        template.Visible = false;
        var row = tip.CloneSubtree(template, grid); TextIn(row, "$name", "使用1个");
        foreach (var button in Tree(row).OfType<Button>())
        {
            button.Name = hp?"MobileHpMedicineUseOne":"MobileMedicineUseOne"; button.Disabled = !canUse || snapshot.UsePending;
            button.MouseFilter = MouseFilterEnum.Stop; button.FocusMode = FocusModeEnum.None; button.TooltipText = status;
            button.Pressed += () =>
            {
                if (button.Disabled || !MobileMedicineTipOpen || epoch != _mobileMedicineTipEpoch || bagEpoch != _mobileEquipmentEpoch ||
                    !ReferenceEquals(bag, _mobileEquipmentPanel) || !ReferenceEquals(owner, _mobileMedicineBagOwner) ||
                    !ReferenceEquals(hero, _mobileMedicineBagHero) || !ReferenceEquals(item, CurrentMedicineItem(item.IsHpMedicine)) ||
                    state.Revision != _mobileMedicineBagSnapshot?.Value?.Revision || !CurrentMedicineCanUse(hp)) return;
                bool queued = _mobileMedicineUse?.Invoke(item, state.Revision) == true;
                if (queued) foreach (var action in Tree(row).OfType<Button>()) action.Disabled = true;
                SetMobileBootstrapNotice(queued ? $"使用请求已提交，等待服务器库存与{resource}同步。" : "使用请求未发出，请等待状态同步后重开物品详情。");
            };
        }
        if(hp)BindMobileHpMedicineShortcutTip(tip, grid, template, row, item, state.Revision, owner, hero, epoch, bagEpoch);
        else BindMobileMedicineShortcutTip(tip, grid, template, row, item, state.Revision, owner, hero, epoch, bagEpoch);
    }

    private SourcePrefabView? _mobileMedicineClaimPanel;
    private object? _mobileMedicineClaimToken;
    private Button? _mobileMedicineClaimButton,_mobileHpMedicineClaimButton;
    internal bool MobileMedicineClaimOpen => _section == "mobile-medicine-claim" && ModalOpen && _mobileMedicineClaimPanel is { } p &&
        GodotObject.IsInstanceValid(p) && ReferenceEquals(p, _sourcePanel);
    internal bool MobileMedicineClaimCurrent(object token) => MobileMedicineClaimOpen && ReferenceEquals(token, _mobileMedicineClaimToken);
    internal void CloseMobileMedicineClaim()
    {
        if (MobileMedicineClaimOpen) CloseModal();
        _mobileMedicineClaimPanel = null; _mobileMedicineClaimToken = null; _mobileMedicineClaimButton = _mobileHpMedicineClaimButton = null;
    }
    internal void ShowMobileMedicineClaimError(string message)
    {
        if (!MobileMedicineClaimOpen || _mobileMedicineClaimPanel is not { } panel) return;
        panel.SetRichText("$connectLbl", GsText(message), "野叟");
        DisableMobileMedicineClaimButtons();
    }
    private void DisableMobileMedicineClaimButtons()
    {
        if(_mobileMedicineClaimButton is {} mp&&GodotObject.IsInstanceValid(mp))mp.Disabled=true;
        if(_mobileHpMedicineClaimButton is {} hp&&GodotObject.IsInstanceValid(hp))hp.Disabled=true;
    }
    internal void ShowMobileMedicineClaim(MobileMedicineSnapshot snapshot, object token, string actor, bool contactQueued, Func<bool> claim, Action close, Func<bool>? claimHp=null)
    {
        if (Page != "adventure" || ModalOpen && !MobileMedicineClaimOpen) return;
        var panel = OpenRetainedPanel("LegacyNpcMainWindow", "mobile-medicine-claim", exclusiveTextureLifetime: true);
        _mobileMedicineClaimPanel = panel; _mobileMedicineClaimToken = token; _mobileMedicineClaimButton = _mobileHpMedicineClaimButton = null;
        panel.Bind("$bgBtn", () => { });
        var grid = panel.Object("$selectGrid?") ?? throw new InvalidDataException("mobile_medicine_source_grid");
        var template = panel.GridTemplate(grid) ?? throw new InvalidDataException("mobile_medicine_source_template"); template.Visible = false;
        var state = snapshot.Value;
        bool canClaim = contactQueued && snapshot.State == MobileMedicineLoadState.Ready && !snapshot.UsePending &&
            state is { Enabled: true, Saved: true, Claimed: false, CanClaim: true, LearningToken.Length: > 0 };
        bool canClaimHp=claimHp is not null&&contactQueued&&snapshot.State==MobileMedicineLoadState.Ready&&!snapshot.UsePending&&state is {Enabled:true,Saved:true,HpClaimed:false,CanClaimHp:true,LearningToken.Length:>0};
        string status = snapshot.State switch
        {
            MobileMedicineLoadState.Loading => "正在等待服务器领药状态…",
            MobileMedicineLoadState.Error => "领药操作未完成：" + snapshot.Error,
            MobileMedicineLoadState.Ready when state is { Claimed: true } => "无常散已领取（服务器保存记录），不能再次领取同种药品。",
            MobileMedicineLoadState.Ready when canClaim => "服务器允许领取，请点击下方确认。",
            MobileMedicineLoadState.Ready => "当前未获领取许可：" + (state?.Code ?? "状态未同步"),
            _ => "药品状态尚未取得"
        };
        string text = "野叟\n无常散（练习映射）\n" + status +
            "\nNEW一次性练习供给：99个，实际领取后放入原背包第7格（slot6）。\n单次使用恢复最大MP的60%，库存与MP以服务器为准。\n图标31257仅为原资源外观映射；不授予快捷栏，不可装备。";
        if (snapshot.Item is { } item) text += "\n服务器无常散数量：" + item.Count;
        if(claimHp is not null)text+="\n续命丹（NEW练习映射）：一次领取99个，原背包第8格（slot7）。单次恢复最大HP的60%，不可复活，不可装备，图标30001仅为原资源外观。\n"+(state?.HpClaimed==true?"续命丹已领取，此角色不能再次领取。":canClaimHp?"服务器允许领取续命丹。":"续命丹当前未获领取许可。")+(snapshot.HpItem is {} hpItem?" 服务器数量："+hpItem.Count:"");
        var rich = panel.SetRichText("$connectLbl", GsText(text), "野叟", actor);
        float row = panel.GridCell(grid).Y; Rect2? original = panel.PanelClip(grid); Rect2 bounds = original ?? default;
        if (rich is not null && original is Rect2 clip)
        {
            var owner = (Control)rich.GetParent(); var rect = SourcePrefabView.BoundsIn(rich, (Control)grid.GetParent());
            float shown = Math.Min(rich.Size.Y, Math.Max(30, grid.Position.Y + clip.End.Y - rect.Position.Y - 17 - row*(claimHp is null?2:3)));
            var content = new Control { Name = "MobileMedicineClaimText", Position = rich.Position, MouseFilter = MouseFilterEnum.Ignore };
            owner.AddChild(content); rich.Reparent(content, false); rich.Position = Vector2.Zero;
            var scroll = panel.MakeScroll(owner, new(content.Position, new(rich.Size.X, shown)), content, "MobileMedicineClaimTextScroll");
            scroll.ZIndex = rich.ZIndex; scroll.ZAsRelative = false;
            float top = rect.Position.Y + shown + 17 - grid.Position.Y;
            bounds = new(clip.Position.X, top, clip.Size.X, Math.Max(0, clip.End.Y - top));
        }
        Add(state is { Claimed: true } ? "无常散已领取" : "领取无常散99个（NEW）", "MobileMedicineClaimConfirm", 0, canClaim,
            () => { if (claim()) DisableMobileMedicineClaimButtons(); }, true);
        if(claimHp is not null)Add(state is {HpClaimed:true}?"续命丹已领取":"领取续命丹99个（NEW）","MobileHpMedicineClaimConfirm",1,canClaimHp,()=>{if(claimHp())DisableMobileMedicineClaimButtons();},true);
        Add("离开", "MobileMedicineClaimClose", claimHp is null?1:2, true, close, false);
        if (original is not null)
        {
            var content = new Control { Name = "MobileMedicineClaimOptions", MouseFilter = MouseFilterEnum.Ignore }; grid.AddChild(content);
            foreach (var child in grid.GetChildren().OfType<Control>().Where(c => c.HasMeta("unity_file_id")).ToArray())
            { var position = child.Position; child.Reparent(content, false); child.Position = position; }
            panel.MakeScroll(grid, bounds, content, "MobileMedicineClaimOptionsScroll");
        }
        grid.GetParent().MoveChild(grid, -1);
        void Add(string label, string name, int index, bool enabled, Action action, bool primary)
        {
            var item = panel.CloneSubtree(template, grid); item.Position = template.Position + new Vector2(0, bounds.Position.Y - (original?.Position.Y ?? 0) + index * row);
            TextIn(item, "$nameLbl", label); var button = FirstButton(item) ?? throw new InvalidDataException("mobile_medicine_source_button");
            button.Name = name; button.Disabled = !enabled;
            button.Pressed += () => { if (MobileMedicineClaimCurrent(token) && !button.Disabled) action(); };
            if (primary) { if(name=="MobileHpMedicineClaimConfirm")_mobileHpMedicineClaimButton=button;else _mobileMedicineClaimButton = button; }
        }
    }
}

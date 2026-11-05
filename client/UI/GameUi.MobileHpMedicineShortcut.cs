using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _mobileHpMedicineShortcutHud;
    private Control? _mobileHpMedicineShortcutSlot;
    private object? _mobileHpMedicineShortcutOwner, _mobileHpMedicineShortcutHero;
    private long _mobileHpMedicineShortcutScope = -1, _mobileHpMedicineShortcutEpoch;
    private MobileMedicineShortcutSnapshot? _mobileHpMedicineShortcutSnapshot;
    private MobileMedicineSnapshot? _mobileHpMedicineShortcutMedicine;
    private bool _mobileHpMedicineShortcutCanBind, _mobileHpMedicineShortcutCanPress;
    private Func<MobileMedicineItem, long, bool, bool>? _mobileHpMedicineShortcutSet;
    private Func<bool>? _mobileHpMedicineShortcutUse;

    internal void ResetMobileHpMedicineShortcut()
    {
        ++_mobileHpMedicineShortcutEpoch;
        _mobileHpMedicineShortcutOwner = _mobileHpMedicineShortcutHero = null; _mobileHpMedicineShortcutScope = -1;
        _mobileHpMedicineShortcutSnapshot = null; _mobileHpMedicineShortcutMedicine = null;
        _mobileHpMedicineShortcutCanBind = _mobileHpMedicineShortcutCanPress = false;
        _mobileHpMedicineShortcutSet = null; _mobileHpMedicineShortcutUse = null; _mobileHpMedicineShortcutSlot = null;
        if (_mobileHpMedicineShortcutHud is not { } old) return;
        _mobileHpMedicineShortcutHud = null;
        if (!GodotObject.IsInstanceValid(old)) return;
        old.Visible = false; old.GetParent()?.RemoveChild(old); old.QueueFree();
    }

    internal void ObserveMobileHpMedicineShortcut(object owner, object hero, long scope, MobileMedicineShortcutSnapshot shortcut,
        MobileMedicineSnapshot medicine, bool canBind, Func<MobileMedicineItem, long, bool, bool> set, Func<bool> use)
    {
        if (WantedEnvelopeProbeOnly || Page != "adventure") { ResetMobileHpMedicineShortcut(); return; }
        bool changedOwner = !ReferenceEquals(owner, _mobileHpMedicineShortcutOwner) ||
            !ReferenceEquals(hero, _mobileHpMedicineShortcutHero) || scope != _mobileHpMedicineShortcutScope ||
            _mobileHpMedicineShortcutHud is { } oldHud && (!GodotObject.IsInstanceValid(oldHud) || oldHud.IsQueuedForDeletion());
        bool changedTip = changedOwner || _mobileHpMedicineShortcutSnapshot is not { } previous ||
            previous.Sequence != shortcut.Sequence || !ReferenceEquals(previous.Slots, shortcut.Slots) || previous.State != shortcut.State ||
            previous.UseIntentPending != shortcut.UseIntentPending || previous.Error != shortcut.Error || canBind != _mobileHpMedicineShortcutCanBind;
        if (changedOwner) ResetMobileHpMedicineShortcut();
        _mobileHpMedicineShortcutOwner = owner; _mobileHpMedicineShortcutHero = hero; _mobileHpMedicineShortcutScope = scope;
        _mobileHpMedicineShortcutSnapshot = shortcut; _mobileHpMedicineShortcutMedicine = medicine;
        _mobileHpMedicineShortcutCanBind = canBind; _mobileHpMedicineShortcutSet = set; _mobileHpMedicineShortcutUse = use;
        bool bound = shortcut.Slots.Count == 33 && shortcut.Slots[31] == 34501;
        _mobileHpMedicineShortcutCanPress = MobileMedicineFeedback.CanPress(shortcut, medicine, true);
        if (bound && _mobileHpMedicineShortcutHud is null) BuildMobileHpMedicineShortcutHud(owner, hero, scope);
        if (_mobileHpMedicineShortcutHud is { } hud && _mobileHpMedicineShortcutSlot is { } slot)
        {
            hud.Visible = bound && !ModalOpen;
            string diagnostic = "";
            var icon = medicine.HpItem is not null ? MobileMedicineIcon.Get(true, out diagnostic) : null;
            SpriteIn(slot, "$Icon", icon); VisibleIn(slot, "$Icon", icon is not null);
            TextIn(slot, "$level", medicine.HpItem is { } item ? "x" + item.Count : "—");
            string status = MobileHpMedicineShortcutStatus(shortcut, medicine);
            slot.TooltipText = "续命丹（练习映射） · 快捷2\n" + status + (diagnostic.Length == 0 ? "" : "\n" + diagnostic);
            foreach (var button in Tree(slot).OfType<Button>())
            { button.Disabled = !_mobileHpMedicineShortcutCanPress || ModalOpen; button.TooltipText = slot.TooltipText; }
            if (SourcePrefabView.ChildComponent<SourcePrefabImage>(slot, "$Icon") is { } image)
                image.Modulate = _mobileHpMedicineShortcutCanPress ? Colors.White : new Color(.45f, .45f, .45f, 1);
            FitMobileHpMedicineShortcutHud();
        }
        if (changedTip && !changedOwner && MobileMedicineTipOpen && _mobileMedicineTipItem is { } selected &&
            ReferenceEquals(selected, _mobileMedicineBagSnapshot?.HpItem)) OpenMobileMedicineTip(selected);
    }

    private static string MobileHpMedicineShortcutStatus(MobileMedicineShortcutSnapshot shortcut, MobileMedicineSnapshot medicine)
    {
        if (shortcut.UseIntentPending) return "正在查询服务器并等待单次用药；请勿重复点击。";
        if (medicine.UsePending) return "已提交使用，等待真实库存与HP结果。" + (medicine.Error.Length > 0 ? "\n" + medicine.Error : "");
        if (medicine.State == MobileMedicineLoadState.Error) return MobileMedicineFeedback.FailureText(medicine.Error);
        if (shortcut.Error.Length > 0) return "快捷操作：" + shortcut.Error;
        if (shortcut.State == MobileMedicineShortcutLoadState.Loading) return "正在等待服务器保存快捷配置。";
        if (shortcut.State != MobileMedicineShortcutLoadState.Ready) return "快捷配置尚未同步；重开背包可重新查询。";
        if (medicine.State == MobileMedicineLoadState.Loading) return "正在读取实际药品状态。";
        if (medicine.HpItem is null) return "实际药品尚未同步或已耗尽，不能使用；已确认耗尽会提交清空快捷2。";
        return "点击一次：先查询真实状态，服务器允许后才使用1个；满HP不耗药。";
    }

    private void BuildMobileHpMedicineShortcutHud(object owner, object hero, long scope)
    {
        var source = SourcePrefabView.Create(_page, "LegacyMainWindow", exclusiveTextureLifetime: true);
        _mobileHpMedicineShortcutHud = source;
        source.RetainOnlySubtree("item2");
        var root = source.Object("MainWindow") ?? throw new InvalidDataException("hp_medicine_shortcut_original_root_missing");
        var slot = source.Object("item2") ?? throw new InvalidDataException("hp_medicine_shortcut_original_slot_missing");
        if (slot.GetMeta("unity_file_id").AsString() != "1312020827339461")
            throw new InvalidDataException("hp_medicine_shortcut_original_slot_identity");
        _mobileHpMedicineShortcutSlot = slot;
        foreach (var (_, button) in source.Buttons()) button.Disabled = true;
        slot.Reparent(root, false); slot.Scale = Vector2.One; slot.Rotation = 0; slot.SetAnchorsPreset(LayoutPreset.TopLeft);
        foreach (string name in new[] { "$OnClicksfx", "$SpellCD", "BackGround" }) VisibleIn(slot, name, false);
        TextIn(slot, "$CDTime", "");
        long epoch = _mobileHpMedicineShortcutEpoch;
        foreach (var button in Tree(slot).OfType<Button>())
        {
            button.Name = "MobileHpMedicineShortcut2"; button.MouseFilter = MouseFilterEnum.Stop; button.FocusMode = FocusModeEnum.None;
            button.Pressed += () =>
            {
                if (epoch != _mobileHpMedicineShortcutEpoch || !ReferenceEquals(owner, _mobileHpMedicineShortcutOwner) ||
                    !ReferenceEquals(hero, _mobileHpMedicineShortcutHero) || scope != _mobileHpMedicineShortcutScope ||
                    !ReferenceEquals(source, _mobileHpMedicineShortcutHud) || !ReferenceEquals(slot, _mobileHpMedicineShortcutSlot) ||
                    !GodotObject.IsInstanceValid(slot) || !slot.IsVisibleInTree() || !button.IsVisibleInTree() || button.Disabled ||
                    !_mobileHpMedicineShortcutCanPress || Page != "adventure" || ModalOpen) return;
                bool queued = _mobileHpMedicineShortcutUse?.Invoke() == true;
                SetMobileBootstrapNotice(queued ? "快捷用药已提交查询，允许后使用1个；以服务器库存和HP结果为准。" :
                    "快捷用药未发出，请等待当前操作结束或重开背包查询。");
            };
        }
    }

    private void FitMobileHpMedicineShortcutHud()
    {
        if (_mobileHpMedicineShortcutHud?.Object("MainWindow") is not { } root || _mobileHpMedicineShortcutSlot is not { } slot ||
            slot.GetChildren().OfType<Button>().FirstOrDefault() is not { Size.X: > 0 } collider) return;
        var screen = GetViewport().GetScreenTransform(); var viewport = screen * GetViewport().GetVisibleRect();
        var source = screen * root.GetGlobalTransformWithCanvas(); float scale = source.X.Length();
        if (!float.IsFinite(scale) || scale <= 0) return;
        // NEW fixed HP31 manual mapping in the actual second drug control; not the original automatic HP30 default.
        // Keep both drug colliders clear of all six skill controls, with a second row on narrow windows.
        slot.Scale = Vector2.One * (64f / scale / collider.Size.X);
        var center = viewport.Size.X >= 800 ? new Vector2(viewport.GetCenter().X - 362, viewport.End.Y - 60) :
            new Vector2(viewport.GetCenter().X - 36, viewport.End.Y - 205);
        slot.Position = source.AffineInverse() * center - (collider.Position + collider.Size / 2) * slot.Scale;
    }

    private void BindMobileHpMedicineShortcutTip(SourcePrefabView tip, Control grid, Control template, Control useRow,
        MobileMedicineItem item, long revision, object owner, object hero, long epoch, long bagEpoch)
    {
        if (_mobileHpMedicineShortcutSnapshot is not { Slots.Count: 33 } shortcut ||
            !ReferenceEquals(owner, _mobileHpMedicineShortcutOwner) || !ReferenceEquals(hero, _mobileHpMedicineShortcutHero)) return;
        bool clear = shortcut.Slots[31] == 34501;
        bool validSlot = (shortcut.Slots[31] is null or 34501) && !shortcut.Slots.Where((_, index) => index != 31).Any(type => type == 34501);
        var row = tip.CloneSubtree(template, grid); TextIn(row, "$name", clear ? "取消快捷2" : "绑定快捷2（NEW）");
        // NEW two-action row uses the two original160x60 button templates within the retained tips width.
        var cell = tip.GridCell(grid); float spacing = cell.X > 0 ? cell.X : 200;
        row.Position = useRow.Position + new Vector2(spacing / 2, 0); useRow.Position -= new Vector2(spacing / 2, 0);
        string status = MobileHpMedicineShortcutStatus(shortcut, _mobileHpMedicineShortcutMedicine ?? _mobileMedicineBagSnapshot!);
        foreach (var button in Tree(row).OfType<Button>())
        {
            button.Name = clear ? "MobileHpMedicineShortcutClear" : "MobileHpMedicineShortcutBind";
            button.Disabled = !validSlot || !_mobileHpMedicineShortcutCanBind || shortcut.State != MobileMedicineShortcutLoadState.Ready || shortcut.UseIntentPending;
            button.MouseFilter = MouseFilterEnum.Stop; button.FocusMode = FocusModeEnum.None;
            button.TooltipText = validSlot ? status : "其它快捷配置占用，本有限入口不会清除其它槽。";
            button.Pressed += () =>
            {
                var currentShortcut = _mobileHpMedicineShortcutSnapshot;
                if (epoch != _mobileMedicineTipEpoch || !GodotObject.IsInstanceValid(button) || button.IsQueuedForDeletion() ||
                    button.Disabled || !MobileMedicineTipOpen || !ReferenceEquals(tip, _mobileMedicineTip) ||
                    bagEpoch != _mobileEquipmentEpoch || !ReferenceEquals(owner, _mobileHpMedicineShortcutOwner) ||
                    !ReferenceEquals(hero, _mobileHpMedicineShortcutHero) || !ReferenceEquals(item, _mobileMedicineBagSnapshot?.HpItem) ||
                    revision != _mobileMedicineBagSnapshot?.Value?.Revision || currentShortcut is null || currentShortcut.Sequence != shortcut.Sequence ||
                    !ReferenceEquals(currentShortcut.Slots, shortcut.Slots)) return;
                bool queued = _mobileHpMedicineShortcutSet?.Invoke(item, revision, clear) == true;
                SetMobileBootstrapNotice(queued ? "快捷配置请求已提交，等待服务器434确认。" : "快捷配置未发出，请重新查询后操作。");
            };
        }
    }
}

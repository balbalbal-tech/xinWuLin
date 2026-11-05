using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _mobileMedicineShortcutHud;
    private Control? _mobileMedicineShortcutSlot;
    private object? _mobileMedicineShortcutOwner, _mobileMedicineShortcutHero;
    private long _mobileMedicineShortcutScope = -1, _mobileMedicineShortcutEpoch;
    private MobileMedicineShortcutSnapshot? _mobileMedicineShortcutSnapshot;
    private MobileMedicineSnapshot? _mobileMedicineShortcutMedicine;
    private bool _mobileMedicineShortcutCanBind, _mobileMedicineShortcutCanPress;
    private Func<MobileMedicineItem, long, bool, bool>? _mobileMedicineShortcutSet;
    private Func<bool>? _mobileMedicineShortcutUse;

    internal void ResetMobileMedicineShortcut()
    {
        ResetMobileHpMedicineShortcut();
        ++_mobileMedicineShortcutEpoch;
        _mobileMedicineShortcutOwner = _mobileMedicineShortcutHero = null; _mobileMedicineShortcutScope = -1;
        _mobileMedicineShortcutSnapshot = null; _mobileMedicineShortcutMedicine = null;
        _mobileMedicineShortcutCanBind = _mobileMedicineShortcutCanPress = false;
        _mobileMedicineShortcutSet = null; _mobileMedicineShortcutUse = null; _mobileMedicineShortcutSlot = null;
        if (_mobileMedicineShortcutHud is not { } old) return;
        _mobileMedicineShortcutHud = null;
        if (!GodotObject.IsInstanceValid(old)) return;
        old.Visible = false; old.GetParent()?.RemoveChild(old); old.QueueFree();
    }

    internal void ObserveMobileMedicineShortcut(object owner, object hero, long scope, MobileMedicineShortcutSnapshot shortcut,
        MobileMedicineSnapshot medicine, bool canBind, Func<MobileMedicineItem, long, bool, bool> set, Func<bool> use)
    {
        if (WantedEnvelopeProbeOnly || Page != "adventure") { ResetMobileMedicineShortcut(); return; }
        bool changedOwner = !ReferenceEquals(owner, _mobileMedicineShortcutOwner) ||
            !ReferenceEquals(hero, _mobileMedicineShortcutHero) || scope != _mobileMedicineShortcutScope ||
            _mobileMedicineShortcutHud is { } oldHud && (!GodotObject.IsInstanceValid(oldHud) || oldHud.IsQueuedForDeletion());
        bool changedTip = changedOwner || _mobileMedicineShortcutSnapshot is not { } previous ||
            previous.Sequence != shortcut.Sequence || !ReferenceEquals(previous.Slots, shortcut.Slots) || previous.State != shortcut.State ||
            previous.UseIntentPending != shortcut.UseIntentPending || previous.Error != shortcut.Error || canBind != _mobileMedicineShortcutCanBind;
        if (changedOwner) ResetMobileMedicineShortcut();
        _mobileMedicineShortcutOwner = owner; _mobileMedicineShortcutHero = hero; _mobileMedicineShortcutScope = scope;
        _mobileMedicineShortcutSnapshot = shortcut; _mobileMedicineShortcutMedicine = medicine;
        _mobileMedicineShortcutCanBind = canBind; _mobileMedicineShortcutSet = set; _mobileMedicineShortcutUse = use;
        bool bound = shortcut.Slots.Count == 33 && shortcut.Slots[30] == 34511;
        _mobileMedicineShortcutCanPress = MobileMedicineFeedback.CanPress(shortcut, medicine, false);
        if (bound && _mobileMedicineShortcutHud is null) BuildMobileMedicineShortcutHud(owner, hero, scope);
        if (_mobileMedicineShortcutHud is { } hud && _mobileMedicineShortcutSlot is { } slot)
        {
            hud.Visible = bound && !ModalOpen;
            string diagnostic = "";
            var icon = medicine.Item is not null ? MobileMedicineIcon.Get(out diagnostic) : null;
            SpriteIn(slot, "$Icon", icon); VisibleIn(slot, "$Icon", icon is not null);
            TextIn(slot, "$level", medicine.Item is { } item ? "x" + item.Count : "—");
            string status = MobileMedicineShortcutStatus(shortcut, medicine);
            slot.TooltipText = "无常散（练习映射） · 快捷1\n" + status + (diagnostic.Length == 0 ? "" : "\n" + diagnostic);
            foreach (var button in Tree(slot).OfType<Button>())
            { button.Disabled = !_mobileMedicineShortcutCanPress || ModalOpen; button.TooltipText = slot.TooltipText; }
            if (SourcePrefabView.ChildComponent<SourcePrefabImage>(slot, "$Icon") is { } image)
                image.Modulate = _mobileMedicineShortcutCanPress ? Colors.White : new Color(.45f, .45f, .45f, 1);
            FitMobileMedicineShortcutHud();
        }
        if (changedTip && !changedOwner && MobileMedicineTipOpen && _mobileMedicineTipItem is { } selected &&
            ReferenceEquals(selected, _mobileMedicineBagSnapshot?.Item)) OpenMobileMedicineTip(selected);
    }

    private static string MobileMedicineShortcutStatus(MobileMedicineShortcutSnapshot shortcut, MobileMedicineSnapshot medicine)
    {
        if (shortcut.UseIntentPending) return "正在查询服务器并等待单次用药；请勿重复点击。";
        if (medicine.UsePending) return "已提交使用，等待真实库存与MP结果。" + (medicine.Error.Length > 0 ? "\n" + medicine.Error : "");
        if (medicine.State == MobileMedicineLoadState.Error) return MobileMedicineFeedback.FailureText(medicine.Error);
        if (shortcut.Error.Length > 0) return "快捷操作：" + shortcut.Error;
        if (shortcut.State == MobileMedicineShortcutLoadState.Loading) return "正在等待服务器保存快捷配置。";
        if (shortcut.State != MobileMedicineShortcutLoadState.Ready) return "快捷配置尚未同步；重开背包可重新查询。";
        if (medicine.State == MobileMedicineLoadState.Loading) return "正在读取实际药品状态。";
        if (medicine.Item is null) return "实际药品尚未同步或已耗尽，不能使用。";
        return "点击一次：先查询真实状态，服务器允许后才使用1个；满MP不耗药。";
    }

    private void BuildMobileMedicineShortcutHud(object owner, object hero, long scope)
    {
        var source = SourcePrefabView.Create(_page, "LegacyMainWindow", exclusiveTextureLifetime: true);
        _mobileMedicineShortcutHud = source;
        source.RetainOnlySubtree("Item1");
        var root = source.Object("MainWindow") ?? throw new InvalidDataException("medicine_shortcut_original_root_missing");
        var slot = source.Object("Item1") ?? throw new InvalidDataException("medicine_shortcut_original_slot_missing");
        if (slot.GetMeta("unity_file_id").AsString() != "1051115405333144")
            throw new InvalidDataException("medicine_shortcut_original_slot_identity");
        _mobileMedicineShortcutSlot = slot;
        foreach (var (_, button) in source.Buttons()) button.Disabled = true;
        slot.Reparent(root, false); slot.Scale = Vector2.One; slot.Rotation = 0; slot.SetAnchorsPreset(LayoutPreset.TopLeft);
        foreach (string name in new[] { "$OnClicksfx", "$SpellCD", "BackGround" }) VisibleIn(slot, name, false);
        TextIn(slot, "$CDTime", "");
        long epoch = _mobileMedicineShortcutEpoch;
        foreach (var button in Tree(slot).OfType<Button>())
        {
            button.Name = "MobileMedicineShortcut1"; button.MouseFilter = MouseFilterEnum.Stop; button.FocusMode = FocusModeEnum.None;
            button.Pressed += () =>
            {
                if (epoch != _mobileMedicineShortcutEpoch || !ReferenceEquals(owner, _mobileMedicineShortcutOwner) ||
                    !ReferenceEquals(hero, _mobileMedicineShortcutHero) || scope != _mobileMedicineShortcutScope ||
                    !ReferenceEquals(source, _mobileMedicineShortcutHud) || !ReferenceEquals(slot, _mobileMedicineShortcutSlot) ||
                    !GodotObject.IsInstanceValid(slot) || !slot.IsVisibleInTree() || !button.IsVisibleInTree() || button.Disabled ||
                    !_mobileMedicineShortcutCanPress || Page != "adventure" || ModalOpen) return;
                bool queued = _mobileMedicineShortcutUse?.Invoke() == true;
                SetMobileBootstrapNotice(queued ? "快捷用药已提交查询，允许后使用1个；以服务器库存和MP结果为准。" :
                    "快捷用药未发出，请等待当前操作结束或重开背包查询。");
            };
        }
    }

    private void FitMobileMedicineShortcutHud()
    {
        if (_mobileMedicineShortcutHud?.Object("MainWindow") is not { } root || _mobileMedicineShortcutSlot is not { } slot ||
            slot.GetChildren().OfType<Button>().FirstOrDefault() is not { Size.X: > 0 } collider) return;
        var screen = GetViewport().GetScreenTransform(); var viewport = screen * GetViewport().GetVisibleRect();
        var source = screen * root.GetGlobalTransformWithCanvas(); float scale = source.X.Length();
        if (!float.IsFinite(scale) || scale <= 0) return;
        // NEW finite placement keeps both drug colliders clear of all six actual BaseSkill subtrees.
        slot.Scale = Vector2.One * (64f / scale / collider.Size.X);
        var center = viewport.Size.X >= 800 ? new Vector2(viewport.GetCenter().X - 290, viewport.End.Y - 60) :
            new Vector2(viewport.GetCenter().X + 36, viewport.End.Y - 205);
        slot.Position = source.AffineInverse() * center - (collider.Position + collider.Size / 2) * slot.Scale;
    }

    private void BindMobileMedicineShortcutTip(SourcePrefabView tip, Control grid, Control template, Control useRow,
        MobileMedicineItem item, long revision, object owner, object hero, long epoch, long bagEpoch)
    {
        if (_mobileMedicineShortcutSnapshot is not { Slots.Count: 33 } shortcut ||
            !ReferenceEquals(owner, _mobileMedicineShortcutOwner) || !ReferenceEquals(hero, _mobileMedicineShortcutHero)) return;
        bool clear = shortcut.Slots[30] == 34511;
        bool validSlot = (shortcut.Slots[30] is null or 34511) && !shortcut.Slots.Where((_, index) => index != 30).Any(type => type == 34511);
        var row = tip.CloneSubtree(template, grid); TextIn(row, "$name", clear ? "取消快捷1" : "绑定快捷1（NEW）");
        // NEW two-action row uses the two original160x60 button templates within the retained tips width.
        var cell = tip.GridCell(grid); float spacing = cell.X > 0 ? cell.X : 200;
        row.Position = useRow.Position + new Vector2(spacing / 2, 0); useRow.Position -= new Vector2(spacing / 2, 0);
        string status = MobileMedicineShortcutStatus(shortcut, _mobileMedicineShortcutMedicine ?? _mobileMedicineBagSnapshot!);
        foreach (var button in Tree(row).OfType<Button>())
        {
            button.Name = clear ? "MobileMedicineShortcutClear" : "MobileMedicineShortcutBind";
            button.Disabled = !validSlot || !_mobileMedicineShortcutCanBind || shortcut.State != MobileMedicineShortcutLoadState.Ready || shortcut.UseIntentPending;
            button.MouseFilter = MouseFilterEnum.Stop; button.FocusMode = FocusModeEnum.None;
            button.TooltipText = validSlot ? status : "其它快捷配置占用，本有限入口不会清除其它槽。";
            button.Pressed += () =>
            {
                var currentShortcut = _mobileMedicineShortcutSnapshot;
                if (epoch != _mobileMedicineTipEpoch || !GodotObject.IsInstanceValid(button) || button.IsQueuedForDeletion() ||
                    button.Disabled || !MobileMedicineTipOpen || !ReferenceEquals(tip, _mobileMedicineTip) ||
                    bagEpoch != _mobileEquipmentEpoch || !ReferenceEquals(owner, _mobileMedicineShortcutOwner) ||
                    !ReferenceEquals(hero, _mobileMedicineShortcutHero) || !ReferenceEquals(item, _mobileMedicineBagSnapshot?.Item) ||
                    revision != _mobileMedicineBagSnapshot?.Value?.Revision || currentShortcut is null || currentShortcut.Sequence != shortcut.Sequence ||
                    !ReferenceEquals(currentShortcut.Slots, shortcut.Slots)) return;
                bool queued = _mobileMedicineShortcutSet?.Invoke(item, revision, clear) == true;
                SetMobileBootstrapNotice(queued ? "快捷配置请求已提交，等待服务器434确认。" : "快捷配置未发出，请重新查询后操作。");
            };
        }
    }
}

using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;

namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _rootMedicineQuickHud;
    private readonly List<Control> _rootMedicineQuickSlots = [];
    private Func<MobileRootMedicineItem, long, bool>? _rootMedicineQuickUse;
    private long _rootMedicineQuickEpoch;

    private void ResetMobileRootMedicineQuickUse()
    {
        ++_rootMedicineQuickEpoch; _rootMedicineQuickUse = null; _rootMedicineQuickSlots.Clear();
        if (_rootMedicineQuickHud is { } old && GodotObject.IsInstanceValid(old))
        { old.Visible = false; old.GetParent()?.RemoveChild(old); old.QueueFree(); }
        _rootMedicineQuickHud = null;
    }

    private MobileRootMedicineQuickUseView RootMedicineQuickView(bool hp) => MobileRootMedicineQuickUse.Project(
        _rootMedicine?.Value, _rootMedicine?.State == MobileMedicineLoadState.Ready, _rootMedicine?.Pending == true,
        _rootMedicine?.State == MobileMedicineLoadState.Error, hp,
        _rootMedicineHp, _rootMedicineMaxHp, _rootMedicineMp, _rootMedicineMaxMp,
        item => RootMedicineUseReady(item));

    private void RenderMobileRootMedicineQuickUse()
    {
        if (WantedEnvelopeProbeOnly || Page != "adventure" || _rootMedicineOwner is null || _rootMedicineHero is null || _rootMedicineQuickUse is null)
        { ResetMobileRootMedicineQuickUse(); return; }
        if (_rootMedicineQuickHud is not { } held || !GodotObject.IsInstanceValid(held) || held.IsQueuedForDeletion())
            BuildMobileRootMedicineQuickUse();
        if (_rootMedicineQuickHud is not { } hud) return;
        hud.Visible = !ModalOpen;
        for (int index = 0; index < _rootMedicineQuickSlots.Count; index++)
        {
            bool hp = index == 0; var slot = _rootMedicineQuickSlots[index]; var view = RootMedicineQuickView(hp);
            var icon = MobileMedicineIcon.Get(hp, out string diagnostic);
            SpriteIn(slot, "$Icon", icon); VisibleIn(slot, "$Icon", icon is not null);
            TextIn(slot, "$level", view.Quantity is { } count ? "×" + count : "?");
            TextIn(slot, "$CDTime", view.Badge);
            string resource = hp ? "HP" : "MP";
            string name = hp ? "续命丹" : "无常散";
            string status = "NEW " + resource + "快捷用药 · " + name + "\n" +
                (view.Quantity is { } total ? "已确认总数：" + total : "总数尚未同步") + "\n" + view.Reason +
                "\n当前Root规则不另设药品倒计时；不修改技能冷却。\n" + diagnostic;
            slot.TooltipText = status;
            foreach (var button in Tree(slot).OfType<Button>())
            { button.Disabled = !view.Ready || ModalOpen || TextFocused; button.TooltipText = status; }
            if (SourcePrefabView.ChildComponent<SourcePrefabImage>(slot, "$Icon") is { } image)
                image.Modulate = view.Ready ? Colors.White : new Color(.45f, .45f, .45f, 1);
        }
        FitMobileRootMedicineQuickUse();
    }

    private void BuildMobileRootMedicineQuickUse()
    {
        var owner = _rootMedicineOwner; var hero = _rootMedicineHero; long epoch = _rootMedicineQuickEpoch;
        var source = SourcePrefabView.Create(_page, "LegacyMainWindow", exclusiveTextureLifetime: true);
        _rootMedicineQuickHud = source; _rootMedicineQuickSlots.Clear();
        source.RetainOnlySubtrees("Item1", "item2");
        var root = source.Object("MainWindow") ?? throw new InvalidDataException("root_medicine_quick_root_missing");
        foreach (var (_, button) in source.Buttons()) button.Disabled = true;
        for (int index = 0; index < 2; index++)
        {
            bool hp = index == 0;
            var slot = source.Object(hp ? "item2" : "Item1") ?? throw new InvalidDataException("root_medicine_quick_slot_missing");
            string expectedId = hp ? "1312020827339461" : "1051115405333144";
            if (slot.GetMeta("unity_file_id").AsString() != expectedId) throw new InvalidDataException("root_medicine_quick_slot_identity");
            _rootMedicineQuickSlots.Add(slot); slot.Reparent(root, false); slot.Scale = Vector2.One; slot.Rotation = 0;
            slot.SetAnchorsPreset(LayoutPreset.TopLeft);
            foreach (string hidden in new[] { "$OnClicksfx", "$SpellCD", "BackGround" }) VisibleIn(slot, hidden, false);
            if (slot.GetChildren().OfType<Button>().FirstOrDefault() is { } collider)
            {
                var label = Ui.Label(hp ? "NEW HP" : "NEW MP", 18, Ui.Gold);
                label.Name = "MobileRootMedicineQuickLabel"; label.Position = collider.Position + new Vector2(0, -24);
                label.ZAsRelative = false; label.ZIndex = Math.Min(4000, Tree(slot).OfType<CanvasItem>().Select(c => c.ZIndex).DefaultIfEmpty(0).Max() + 1);
                slot.AddChild(label);
            }
            foreach (var button in Tree(slot).OfType<Button>())
            {
                button.Name = hp ? "MobileRootMedicineQuickHp" : "MobileRootMedicineQuickMp";
                button.FocusMode = FocusModeEnum.None; button.MouseFilter = MouseFilterEnum.Stop;
                button.Pressed += () =>
                {
                    if (epoch != _rootMedicineQuickEpoch || !ReferenceEquals(owner, _rootMedicineOwner) || !ReferenceEquals(hero, _rootMedicineHero) ||
                        !ReferenceEquals(source, _rootMedicineQuickHud) || !GodotObject.IsInstanceValid(slot) || slot.IsQueuedForDeletion() ||
                        !slot.IsVisibleInTree() || !button.IsVisibleInTree() || button.Disabled || Page != "adventure" || ModalOpen || TextFocused) return;
                    var view = RootMedicineQuickView(hp);
                    if (!view.Ready || view.Item is not { } item || !ReferenceEquals(item, CurrentRootMedicine(item.SourceInstanceId))) return;
                    // Disable both kinds before the callback, since one operation owns the shared medicine channel.
                    foreach (var sibling in _rootMedicineQuickSlots.SelectMany(Tree).OfType<Button>()) sibling.Disabled = true;
                    bool queued = _rootMedicineQuickUse?.Invoke(item, view.Revision) == true;
                    RenderMobileRootMedicineQuickUse();
                    SetAdventureNotice(queued ? "快捷用药请求已提交，等待库存与" + (hp ? "HP" : "MP") + "确认。" :
                        "快捷用药请求未发出，请等待当前操作结束或按 I/F4 查询。", prominent: true);
                };
            }
        }
    }

    private void FitMobileRootMedicineQuickUse()
    {
        if (_rootMedicineQuickHud?.Object("MainWindow") is not { } root) return;
        var screen = GetViewport().GetScreenTransform(); var viewport = screen * GetViewport().GetVisibleRect();
        var source = screen * root.GetGlobalTransformWithCanvas(); float scale = source.X.Length();
        if (!float.IsFinite(scale) || scale <= 0) return;
        for (int index = 0; index < _rootMedicineQuickSlots.Count; index++)
        {
            var slot = _rootMedicineQuickSlots[index];
            if (slot.GetChildren().OfType<Button>().FirstOrDefault() is not { Size.X: > 0 } collider) continue;
            slot.Scale = Vector2.One * (64f / scale / collider.Size.X);
            // NEW placement: beside six skill slots on desktop; a separate row on narrow viewports.
            var center = viewport.Size.X >= 800 ? new Vector2(viewport.GetCenter().X - 362 + index * 72, viewport.End.Y - 60) :
                new Vector2(viewport.GetCenter().X - 36 + index * 72, viewport.End.Y - 205);
            slot.Position = source.AffineInverse() * center - (collider.Position + collider.Size / 2) * slot.Scale;
        }
    }
}

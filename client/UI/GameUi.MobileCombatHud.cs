using Godot;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    internal event Action? MobileCombatCastRequested;
    private SourcePrefabView? _mobileCombatHud;
    private Control? _mobileCombatSlot;
    private object? _mobileCombatHudOwner;
    private bool _mobileCombatCanCast;
    private long _mobileCombatHudEpoch;

    internal void ResetMobileCombatHud()
    {
        ++_mobileCombatHudEpoch; _mobileCombatHudOwner = null; _mobileCombatCanCast = false;
        _mobileCombatSlot = null;
        if (_mobileCombatHud is not { } old) return;
        _mobileCombatHud = null;
        if (!GodotObject.IsInstanceValid(old)) return;
        old.Visible = false; old.GetParent()?.RemoveChild(old); old.QueueFree();
    }

    // A level is supplied only by the current server-owned learned snapshot.
    // Merely enabling the launch flag, possessing art, or submitting Learn
    // cannot create an enabled skill or a pretend cooldown in this consumer.
    internal void ObserveMobileCombatHud(object owner, int? learnedLevel, bool canCast, string reason)
    {
        if (WantedEnvelopeProbeOnly || Page != "adventure" || learnedLevel != 1)
        { ResetMobileCombatHud(); return; }
        if (!ReferenceEquals(_mobileCombatHudOwner, owner) || _mobileCombatHud is null ||
            !GodotObject.IsInstanceValid(_mobileCombatHud) || _mobileCombatHud.IsQueuedForDeletion())
        {
            ResetMobileCombatHud(); _mobileCombatHudOwner = owner;
            var source = SourcePrefabView.Create(_page, "LegacyMainWindow", exclusiveTextureLifetime: true);
            _mobileCombatHud = source;
            source.RetainOnlySubtrees("BaseSkill1");
            var slot = source.Object("BaseSkill1") ?? throw new InvalidDataException("mobile_combat_original_slot_missing");
            _mobileCombatSlot = slot;
            var root = source.Object("MainWindow") ?? throw new InvalidDataException("mobile_combat_original_root_missing");
            slot.Reparent(root, false); slot.Scale = Vector2.One; slot.Rotation = 0;
            slot.SetAnchorsPreset(LayoutPreset.TopLeft);
            foreach (var (_, button) in source.Buttons()) button.Disabled = true;
            foreach (string hidden in new[] { "SpellJoyStick", "$OnClicksfx", "$SpellCD", "BackGround" })
                VisibleIn(slot, hidden, false);
            SpriteIn(slot, "$Icon", SourceIcons.Get("UI_Skill:luo_han_quan"));
            TextIn(slot, "$level", "1"); TextIn(slot, "$CDTime", "");
            long epoch = _mobileCombatHudEpoch;
            foreach (var button in Tree(slot).OfType<Button>())
            {
                button.Name = "MobileCombatCast35";
                button.MouseFilter = MouseFilterEnum.Stop; button.FocusMode = FocusModeEnum.None;
                button.Pressed += () =>
                {
                    if (epoch != _mobileCombatHudEpoch || !ReferenceEquals(_mobileCombatHudOwner, owner) ||
                        !ReferenceEquals(_mobileCombatHud, source) || !ReferenceEquals(_mobileCombatSlot, slot) ||
                        !GodotObject.IsInstanceValid(slot) || !slot.IsVisibleInTree() || !button.IsVisibleInTree() ||
                        button.Disabled || !_mobileCombatCanCast || Page != "adventure" || ModalOpen) return;
                    MobileCombatCastRequested?.Invoke();
                };
            }
        }
        _mobileCombatCanCast = canCast && !ModalOpen;
        var current = _mobileCombatSlot!;
        current.Visible = !ModalOpen;
        current.TooltipText = "罗汉拳 · 1级\n" + reason;
        foreach (var button in Tree(current).OfType<Button>())
        { button.Disabled = !_mobileCombatCanCast; button.TooltipText = current.TooltipText; }
        if (SourcePrefabView.ChildComponent<SourcePrefabImage>(current, "$Icon") is { } icon)
            icon.Modulate = _mobileCombatCanCast ? Colors.White : new Color(.45f, .45f, .45f, 1);
        FitMobileCombatHud();
    }

    private void FitMobileCombatHud()
    {
        if (_mobileCombatHud?.Object("MainWindow") is not { } root || _mobileCombatSlot is not { } slot ||
            slot.GetChildren().OfType<Button>().FirstOrDefault() is not { } collider) return;
        // NEW one-slot desktop arrangement of the original NGUI art/collider.
        // Resolve the viewport and canvas transforms, retaining its exact hit area.
        var toScreen = GetViewport().GetScreenTransform();
        var viewport = toScreen * GetViewport().GetVisibleRect();
        var source = toScreen * root.GetGlobalTransformWithCanvas();
        float sourceScale = source.X.Length();
        if (!float.IsFinite(sourceScale) || sourceScale <= 0 || collider.Size.X <= 0) return;
        float size = 64f / sourceScale;
        slot.Scale = Vector2.One * (size / collider.Size.X);
        var center = new Vector2(viewport.Position.X + viewport.Size.X / 2, viewport.End.Y - 60);
        slot.Position = source.AffineInverse() * center - (collider.Position + collider.Size / 2) * slot.Scale;
    }
}

using Godot;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private void BindMobileCombatHudTooltips(SourcePrefabView source)
    {
        var viewport = GetViewport();
        void Resized()
        {
            if (!ReferenceEquals(_mobileCombatHud, source) || !GodotObject.IsInstanceValid(source) || source.IsQueuedForDeletion()) return;
            foreach (var slot in _mobileCombatSlots.Values)
                if (GodotObject.IsInstanceValid(slot) && !slot.IsQueuedForDeletion())
                    foreach (var button in Tree(slot).OfType<Button>())
                        RefreshMobileCombatLiveHudHint(button, slot.TooltipText, retireOpen: true);
        }
        viewport.SizeChanged += Resized;
        source.TreeExiting += () => { if (GodotObject.IsInstanceValid(viewport)) viewport.SizeChanged -= Resized; };
    }

    private void RefreshMobileCombatLiveHudHint(Button button, string raw, bool retireOpen = false, Func<bool>? presentationBlocked = null, bool showWhenDisabled = false)
    {
        var hint = button.GetNodeOrNull<MobileCombatHudHint>("MobileCombatLiveHint");
        if (hint is null)
        {
            hint = new MobileCombatHudHint { Name = "MobileCombatLiveHint", PresentationBlocked = presentationBlocked ?? (() => ModalOpen), ShowWhenDisabled = showWhenDisabled };
            button.AddChild(hint);
        }
        // The existing Stop button still owns input. Its parent slot retains the
        // original text used by rejection notices; this child only draws current text.
        button.TooltipText = "";
        hint.Present(raw, retireOpen);
    }

    private void RefreshMobileCombatSkillRowHint(SourcePrefabView panel, Button button, string raw, bool retireOpen = false)
    {
        var page = panel.Object("$jiBenPage?")!;
        var choice = SourcePrefabView.ChildNamed(page, "$SpellChoseForm?")!;
        RefreshMobileCombatLiveHudHint(button, raw, retireOpen,
            () => !MobileCombatSkillsOpen || !ReferenceEquals(_mobileCombatSkillPanel, panel) || choice.Visible);
    }

    private SourcePrefabView? _mobileCombatSkillTooltipOwner;
    private readonly Dictionary<Button, string> _mobileCombatSkillTooltipRows = [];
    private void SetMobileCombatSkillRowTooltip(SourcePrefabView panel, Button button, string raw)
    {
        if (!ReferenceEquals(_mobileCombatSkillTooltipOwner, panel))
        {
            _mobileCombatSkillTooltipOwner = panel; _mobileCombatSkillTooltipRows.Clear();
            var viewport = GetViewport();
            void Resized()
            {
                if (!ReferenceEquals(_mobileCombatSkillTooltipOwner, panel) || !MobileCombatSkillsOpen) return;
                foreach (var pair in _mobileCombatSkillTooltipRows.ToArray())
                {
                    if (!GodotObject.IsInstanceValid(pair.Key) || pair.Key.IsQueuedForDeletion() || !pair.Key.IsInsideTree())
                    { _mobileCombatSkillTooltipRows.Remove(pair.Key); continue; }
                    RefreshMobileCombatSkillRowHint(panel, pair.Key, pair.Value, retireOpen: true);
                }
            }
            viewport.SizeChanged += Resized;
            panel.TreeExiting += () =>
            {
                if (GodotObject.IsInstanceValid(viewport)) viewport.SizeChanged -= Resized;
                if (ReferenceEquals(_mobileCombatSkillTooltipOwner, panel))
                { _mobileCombatSkillTooltipOwner = null; _mobileCombatSkillTooltipRows.Clear(); }
            };
        }
        foreach (var old in _mobileCombatSkillTooltipRows.Keys.Where(b => !GodotObject.IsInstanceValid(b) || b.IsQueuedForDeletion() || !b.IsInsideTree()).ToArray())
            _mobileCombatSkillTooltipRows.Remove(old);
        _mobileCombatSkillTooltipRows[button] = raw;
        RefreshMobileCombatSkillRowHint(panel, button, raw);
    }
}

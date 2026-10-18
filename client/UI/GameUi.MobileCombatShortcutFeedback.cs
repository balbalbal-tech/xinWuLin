using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private string _mobileCombatShortcutReason = "";
    private string MobileCombatSkillsStatusText =>
        "已确认学会且本连接支持的战斗技能。点击技能后选择快捷槽。\nNEW本会话换位；同角色复活、切图保留；换角色或断线恢复默认。\n数字键1—6与鼠标图标使用同一绑定。灰色图标可点击查看当前原因，不会提交施放。生活技能仍使用F5。\n" +
        _mobileCombatShortcutReason;
    private void ResetMobileCombatShortcutFeedback() => _mobileCombatShortcutReason = "";
    private void ObserveMobileCombatShortcutFeedback(string currentReason)
    {
        if (_mobileCombatShortcutReason == currentReason) return;
        _mobileCombatShortcutReason = currentReason;
        if (MobileCombatSkillsOpen && _mobileCombatSkillPanel is { } panel && panel.Object("$jiBenPage?") is { } page)
        {
            panel.SetRichTextWithin(page, "$info", MobileCombatSkillsStatusText);
            RefreshMobileCombatSkillStatusBounds();
        }
    }
    internal bool HandleMobileCombatShortcut(int slot)
    {
        if (Page != "adventure" || ModalOpen || TextFocused || _mobileCombatHudOwner is null ||
            _mobileCombatShortcuts.Resolve(slot) is not { } skill || !_mobileCombatSlots.TryGetValue(skill, out var control) ||
            !GodotObject.IsInstanceValid(control) || control.IsQueuedForDeletion()) return false;
        var action = MobileCombatShortcutAction.Resolve(_mobileCombatShortcuts, slot, _mobileCombatCastable, control.TooltipText);
        if (!action.Handled) return false;
        if (action.RequestCast) MobileCombatCastRequested?.Invoke(action.Skill);
        else SetAdventureNotice(action.Message, prominent: true); // One foreground notice per accepted click/key; routine status cannot erase it.
        return true;
    }
}

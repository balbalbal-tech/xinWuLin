using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _mobileCombatLessonPanel;
    private object? _mobileCombatLessonViewToken;
    private Button? _mobileCombatLearnButton;
    internal bool MobileCombatLessonOpen => _section == "mobile-combat-lesson" && ModalOpen &&
        _mobileCombatLessonPanel is { } panel && GodotObject.IsInstanceValid(panel) && ReferenceEquals(panel, _sourcePanel);
    internal bool MobileCombatLessonCurrent(object token) => MobileCombatLessonOpen && ReferenceEquals(token, _mobileCombatLessonViewToken);
    internal void CloseMobileCombatLesson()
    {
        if (MobileCombatLessonOpen) CloseModal();
        _mobileCombatLessonPanel = null; _mobileCombatLessonViewToken = null; _mobileCombatLearnButton = null;
    }
    internal void ShowMobileCombatLessonError(string message)
    {
        if (!MobileCombatLessonOpen || _mobileCombatLessonPanel is not { } panel) return;
        panel.SetRichText("$connectLbl", GsText(message), "野叟");
        if (_mobileCombatLearnButton is { } button && GodotObject.IsInstanceValid(button)) button.Disabled = true;
    }
    internal void ShowMobileCombatLesson(MobileCombatPracticeSnapshot snapshot, object token, string actor, Func<bool> learn, Action close)
    {
        if (Page != "adventure" || ModalOpen && !MobileCombatLessonOpen) return;
        var panel = OpenRetainedPanel("LegacyNpcMainWindow", "mobile-combat-lesson", exclusiveTextureLifetime: true);
        _mobileCombatLessonPanel = panel; _mobileCombatLessonViewToken = token; _mobileCombatLearnButton = null;
        panel.Bind("$bgBtn", () => { });
        var grid = panel.Object("$selectGrid?") ?? throw new InvalidDataException("mobile_combat_lesson_source_grid");
        var template = panel.GridTemplate(grid) ?? throw new InvalidDataException("mobile_combat_lesson_source_template");
        template.Visible = false;
        var state = snapshot.Lesson;
        bool ready = snapshot.State == MobileCombatPracticeLoadState.Ready && state is { Enabled: true, Saved: true };
        bool learned = ready && state!.Learned.Count == 1 && state.Learned[0] is { Id: 35, BaseLevel: 1, EffectiveLevel: 1 };
        string status = snapshot.State switch
        {
            MobileCombatPracticeLoadState.Loading => "正在向服务器查询练习教学…",
            MobileCombatPracticeLoadState.Error => "练习未完成：" + snapshot.Error,
            MobileCombatPracticeLoadState.Ready when learned => "罗汉拳1级已学习并保存（服务器记录）",
            MobileCombatPracticeLoadState.Ready when state is { CanLearn: true } => "服务器允许学习罗汉拳1级。请确认。",
            MobileCombatPracticeLoadState.Ready => "当前不能学习：" + (state?.Code ?? "状态尚未取得"),
            _ => "练习教学状态尚未取得"
        };
        string text = "野叟\n" + status + "\nNEW：本地2级练习教学，不提升角色等级。\n技能、练习资源 Gas 与伤害均以服务器实际记录为准。";
        var rich = panel.SetRichText("$connectLbl", GsText(text), "野叟", actor);
        float row = panel.GridCell(grid).Y;
        Rect2? original = panel.PanelClip(grid); Rect2 bounds = original ?? default;
        if (rich is not null && original is Rect2 clip)
        {
            var owner = (Control)rich.GetParent();
            var labelRect = SourcePrefabView.BoundsIn(rich, (Control)grid.GetParent());
            float bottom = grid.Position.Y + clip.End.Y;
            float shown = Math.Min(rich.Size.Y, Math.Max(30, bottom - labelRect.Position.Y - 17 - row));
            var content = new Control { Name = "MobileCombatLessonText", Position = rich.Position, MouseFilter = MouseFilterEnum.Ignore };
            owner.AddChild(content); rich.Reparent(content, false); rich.Position = Vector2.Zero;
            var scroll = panel.MakeScroll(owner, new(content.Position, new(rich.Size.X, shown)), content, "MobileCombatLessonTextScroll");
            scroll.ZIndex = rich.ZIndex; scroll.ZAsRelative = false;
            float top = labelRect.Position.Y + shown + 17 - grid.Position.Y;
            bounds = new(clip.Position.X, top, clip.Size.X, Math.Max(0, clip.End.Y - top));
        }
        Add("确认学习罗汉拳", "MobileCombatLearn35", 0, ready && !learned && state is { CanLearn: true }, () =>
        {
            bool queued = learn();
            if (queued && _mobileCombatLearnButton is { } b && GodotObject.IsInstanceValid(b)) b.Disabled = true;
        }, true);
        Add("离开", "MobileCombatLessonClose", 1, true, close, false);
        if (original is not null)
        {
            var content = new Control { Name = "MobileCombatLessonOptions", MouseFilter = MouseFilterEnum.Ignore }; grid.AddChild(content);
            foreach (var child in grid.GetChildren().OfType<Control>().Where(c => c.HasMeta("unity_file_id")).ToArray())
            { var position = child.Position; child.Reparent(content, false); child.Position = position; }
            panel.MakeScroll(grid, bounds, content, "MobileCombatLessonOptionsScroll");
        }
        grid.GetParent().MoveChild(grid, -1);
        void Add(string text, string name, int index, bool enabled, Action action, bool learning)
        {
            var item = panel.CloneSubtree(template, grid); item.Position = template.Position + new Vector2(0, bounds.Position.Y - (original?.Position.Y ?? 0) + index * row);
            TextIn(item, "$nameLbl", text);
            var button = FirstButton(item) ?? throw new InvalidDataException("mobile_combat_lesson_source_button");
            button.Name = name; button.Disabled = !enabled;
            button.Pressed += () => { if (MobileCombatLessonCurrent(token) && !button.Disabled) action(); };
            if (learning) _mobileCombatLearnButton = button;
        }
    }
}

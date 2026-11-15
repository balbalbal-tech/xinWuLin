using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _mobileCombatLessonPanel;
    private object? _mobileCombatLessonViewToken;
    private Button? _mobileCombatLessonActionButton;
    internal bool MobileCombatLessonOpen => _section == "mobile-combat-lesson" && ModalOpen &&
        _mobileCombatLessonPanel is { } panel && GodotObject.IsInstanceValid(panel) && ReferenceEquals(panel, _sourcePanel);
    internal bool MobileCombatLessonCurrent(object token) => MobileCombatLessonOpen && ReferenceEquals(token, _mobileCombatLessonViewToken);
    internal void CloseMobileCombatLesson()
    {
        if (MobileCombatLessonOpen) CloseModal();
        _mobileCombatLessonPanel = null; _mobileCombatLessonViewToken = null; _mobileCombatLessonActionButton = null;
    }
    internal void ShowMobileCombatLessonError(string message)
    {
        if (!MobileCombatLessonOpen || _mobileCombatLessonPanel is not { } panel) return;
        panel.SetRichText("$connectLbl", GsText(message), "野叟");
        if (_mobileCombatLessonActionButton is { } button && GodotObject.IsInstanceValid(button)) button.Disabled = true;
    }
    internal void ShowMobileCombatLesson(MobileCombatPracticeSnapshot snapshot, object token, string actor, int skillId, bool contactQueued, Func<bool> learn, Func<bool> supply, Action close, bool inspectOnly = false, string inspectionText = "")
    {
        if (skillId is not (35 or 36 or 38 or 39 or 41 or 46) || Page != "adventure" || ModalOpen && !MobileCombatLessonOpen) return;
        var panel = OpenRetainedPanel("LegacyNpcMainWindow", "mobile-combat-lesson", exclusiveTextureLifetime: true);
        _mobileCombatLessonPanel = panel; _mobileCombatLessonViewToken = token; _mobileCombatLessonActionButton = null;
        panel.Bind("$bgBtn", () => { });
        var grid = panel.Object("$selectGrid?") ?? throw new InvalidDataException("mobile_combat_lesson_source_grid");
        var template = panel.GridTemplate(grid) ?? throw new InvalidDataException("mobile_combat_lesson_source_template");
        template.Visible = false;
        var state = snapshot.Lesson;
        bool ready = contactQueued && snapshot.State == MobileCombatPracticeLoadState.Ready && state is { Enabled: true, Saved: true };
        bool learned = state is { Enabled: true, Saved: true } &&
            state.Learned.Count(skill => skill.Id == skillId && skill.BaseLevel == 1 && skill.EffectiveLevel == 1) == 1;
        bool secondary = skillId != 35, fuhu = skillId == 46;
        string name = skillId switch { 36 => "迦叶腿", 38 => "韦陀拳", 41 => "大须弥掌", 39 => "文殊出云腿", 46 => "伏虎气功", _ => "罗汉拳" };
        bool offered = state?.OfferedSkillId == skillId || !secondary && state?.OfferedSkillId is null;
        bool canLearn = ready && !learned && offered && state is { CanLearn: true, LearningToken.Length: > 0 };
        bool canSupply = ready && !secondary && learned && state is { CanSupply: true, LearningToken.Length: > 0 };
        bool full = state?.Combat is { } resource && resource.Gas == resource.MaxGas;
        string status = snapshot.State switch
        {
            MobileCombatPracticeLoadState.Loading => "正在等待服务器处理练习请求…",
            MobileCombatPracticeLoadState.Error => "练习未完成：" + snapshot.Error,
            MobileCombatPracticeLoadState.Ready when learned && secondary => name + "1级已学习并保存。技能栏以服务器记录为准。",
            MobileCombatPracticeLoadState.Ready when learned && canSupply =>
                "罗汉拳1级已学习并保存。服务器允许NEW测试供给，请点击补给按钮确认。",
            MobileCombatPracticeLoadState.Ready when learned && full => "罗汉拳1级已学习并保存。练习资源 Gas 已满，无需补给。",
            MobileCombatPracticeLoadState.Ready when learned && state?.Combat is { PendingCastId.Length: > 0 } =>
                "服务器仍有待完成的施放，当前不能补给练习资源 Gas。",
            MobileCombatPracticeLoadState.Ready when learned =>
                "罗汉拳1级已学习并保存。服务器当前未允许补给；请停稳、等待施放结束后重新交谈。",
            MobileCombatPracticeLoadState.Ready when canLearn => "服务器允许学习" + name + "1级。请确认。",
            MobileCombatPracticeLoadState.Ready when !contactQueued || !offered => "尚未取得当前这招的服务器教学确认，请关闭后重新交谈。",
            MobileCombatPracticeLoadState.Ready => "当前不能学习：" + (state?.Code ?? "状态尚未取得"),
            _ => "练习教学状态尚未取得"
        };
        string text = "野叟\n" + name + "\n" + status + "\nNEW：本地2级练习教学，不提升角色等级。\n技能、练习资源 Gas 与伤害均以服务器实际记录为准。";
        if (learned)
        {
            text += state?.Combat is { } current ? $"\n练习资源 Gas：{current.Gas}/{current.MaxGas}（服务器记录）" : "\n练习资源 Gas：未同步";
            text += fuhu ? "\n伏虎气功消耗实际MP8，不消耗练习Gas。命中粒子形状尚未恢复；原动作与真实受击反馈可用。" : secondary ? "\n本招与罗汉拳共享练习资源 Gas；补给请使用罗汉拳练习页。" : "\nNEW测试供给仅补充练习资源 Gas，不改变MP/AP或角色等级。";
        }
        if(state?.PolicyId==MobileEquipmentCombatLaunchOptions.Policy)
            text += "\nNEW独立装备属性测试：五基值各10，修正0，仅罗汉拳。新枪/弓改变物攻；罗汉拳按原魔攻分支，伤害不随这两件物攻武器增加。出生默认值未恢复。";
        if (skillId == 41) text += "\nNEW有限大须弥练习：韦陀拳经服务器正常结算后4秒内可提交一次；消耗服务器Gas2。原232限制脚本尚未恢复。动作/音以195确认启动，Go形状尚未恢复。";
        if (skillId == 38) text += "\nNEW有限韦陀练习：消耗服务器Gas2；原38与Next182逐帧结算，不预设实际命中次数。";
        if (skillId == 39) text += "\nNEW有限区域练习：消耗服务器Gas2；实际命中逐条确认，不预设命中次数。";
        // Current validated reply only; loading/error never redisplays old evidence.
        // The summary does not modify learned, canLearn, canSupply or any callback.
        string availability=snapshot.State==MobileCombatPracticeLoadState.Ready
            ?MobilePracticeAvailabilityText.Read(state):"";
        if(!inspectOnly&&availability.Length>0)text+="\n服务器只读学习记录（不是操作许可）：\n"+availability;
        if (inspectOnly) text = "野叟\n查看测试属性\n" + inspectionText;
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
        string actionText = inspectOnly ? "刷新服务器测试属性" : learned ? secondary ? name + "已学习" : "补充练习资源 Gas" : "确认学习" + name;
        Add(actionText, inspectOnly ? "MobileEquipmentInspectionRefresh" : learned && !secondary ? "MobileCombatSupplyGas" : "MobileCombatLearn" + skillId, 0,
            inspectOnly ? snapshot.State != MobileCombatPracticeLoadState.Loading : canLearn || canSupply, () =>
        {
            bool queued = !inspectOnly && canSupply ? supply() : learn();
            if (queued && _mobileCombatLessonActionButton is { } b && GodotObject.IsInstanceValid(b)) b.Disabled = true;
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
            if (learning) _mobileCombatLessonActionButton = button;
        }
    }
}

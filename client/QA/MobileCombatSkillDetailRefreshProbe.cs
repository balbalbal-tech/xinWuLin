using Godot;
using System.Reflection;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.QA;

// Real source nodes and production Observe/render callbacks. Confirmed learned
// book and MP observations are synthetic inputs, not a Host integration test.
public partial class MobileCombatSkillDetailRefreshProbe : Node
{
    private int _checks;
    private static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static T Field<T>(object value, string name) => (T)value.GetType().GetField(name, Private)!.GetValue(value)!;
    private static void SetField(object value, string name, object data) => value.GetType().GetField(name, Private)!.SetValue(value, data);
    private static IEnumerable<Node> Nodes(Node root) => new[] { root }.Concat(root.GetChildren().SelectMany(Nodes));
    private void Check(bool ok, string detail) { if (!ok) throw new InvalidDataException(detail); ++_checks; GD.Print("PASS SKILL_DETAIL_REFRESH " + detail); }
    private async Task Frames() { for (int i = 0; i < 3; ++i) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    private static void Observe(GameUi ui, object owner, long? mp, bool fuhu = true) =>
        ui.ObserveMobileCombatHud(owner, 1, false, 1, false, fuhu ? 1 : null, false, 1, false,
            "请选择当前可攻击目标", default, 1, false, 1, false, mp);
    private static Button RowButton(GameUi ui, int skill) => Field<List<Control>>(ui, "_mobileCombatSkillRows")
        .SelectMany(Nodes).OfType<Button>()
        .First(button => button.Name == "MobileLearnedSkill" + skill);
    private static RichTextLabel Detail(Control page) => SourcePrefabView.ChildNamed(page, "$SpellDetail")!
        .GetChildren().OfType<RichTextLabel>().Single();
    public override async void _Ready()
    {
        try
        {
            Check(DisplayServer.GetName() == "headless", "headless actual nodes");
            GetWindow().ContentScaleSize = Vector2I.Zero; GetWindow().Size = new Vector2I(1440, 900); await Frames();
            bool baseline = OS.GetEnvironment("MOBILE_SKILL_DETAIL_EXPECT_BASELINE") == "1";
            var ui = new GameUi { WantedEnvelopeProbeOnly = true }; AddChild(ui);
            typeof(GameUi).GetProperty("WantedEnvelopeProbeOnly", Private)!.SetValue(ui, false);
            typeof(GameUi).GetProperty(nameof(GameUi.Page))!.SetValue(ui, "adventure"); ui.Theme = Ui.MakeTheme(); Ui.Fill(ui);
            var page = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
            var modal = new Control { Visible = false, MouseFilter = Control.MouseFilterEnum.Stop };
            ui.AddChild(page); Ui.Fill(page); ui.AddChild(modal); Ui.Fill(modal); SetField(ui, "_page", page); SetField(ui, "_modal", modal);
            var owner = new object(); int casts = 0; ui.MobileCombatCastRequested += _ => ++casts;
            Observe(ui, owner, 8); await Frames(); Check(ui.ToggleMobileCombatSkills(), "open K panel"); await Frames();
            var panel = Field<SourcePrefabView>(ui, "_mobileCombatSkillPanel");
            var basic = panel.Object("$jiBenPage?")!;
            RowButton(ui, 46).EmitSignal(Button.SignalName.Pressed); await Frames();
            var detail = Detail(basic); var tips = SourcePrefabView.ChildNamed(basic, "$Tips")!;
            var choice = SourcePrefabView.ChildNamed(basic, "$SpellChoseForm?")!;
            Check(detail.Text.Contains("MP条件满足（服务器记录8，需要8）"), "initial actual MP8 projection");
            var listScroll = Field<SourceScrollRegion>(ui, "_mobileCombatSkillScroll");
            var statusScroll = Field<SourceScrollRegion>(ui, "_mobileCombatSkillStatusScroll");
            listScroll.SetOffset(listScroll.Maximum / 2); statusScroll.SetOffset(statusScroll.Maximum / 2); await Frames();
            float listOffset = listScroll.Offset, statusOffset = statusScroll.Offset;
            var before = detail.Text;
            Observe(ui, owner, 7); await Frames();
            Check(baseline ? detail.Text == before : detail.Text.Contains("MP不足（服务器记录7，需要8）"),
                baseline ? "BASELINE REPRODUCED MP8 detail remains after MP7" : "same detail updates to MP7 insufficiency");
            Check(ui.MobileCombatSkillsOpen && tips.IsVisibleInTree() && ReferenceEquals(panel, Field<SourcePrefabView>(ui, "_mobileCombatSkillPanel")) && ReferenceEquals(detail, Detail(basic)), "panel and open detail instances preserved");
            Check(Math.Abs(listOffset - listScroll.Offset) < .01f && Math.Abs(statusOffset - statusScroll.Offset) < .01f, "both reading scroll offsets preserved");
            Check(!choice.Visible, "existing resource-change chooser invalidation retained");
            Observe(ui, owner, null); await Frames();
            Check(baseline ? detail.Text == before : detail.Text.Contains("MP未同步，需要8") && !detail.Text.Contains("MP条件满足"),
                baseline ? "BASELINE REPRODUCED unknown MP retains old success" : "unknown MP replaces previous resource claim");
            Observe(ui, owner, 9); await Frames();
            Check(baseline ? detail.Text == before : detail.Text.Contains("MP条件满足（服务器记录9，需要8）"),
                baseline ? "BASELINE REPRODUCED changed known MP stays stale" : "new known MP refreshes current detail");
            if (!baseline)
            {
                var text = detail.Text; var position = detail.GlobalPosition;
                Observe(ui, owner, 9); await Frames();
                Check(detail.Text == text && detail.GlobalPosition.IsEqualApprox(position), "duplicate observation does not drift detail");
                Check(Math.Abs(listOffset - listScroll.Offset) < .01f && Math.Abs(statusOffset - statusScroll.Offset) < .01f, "repeated refresh preserves scroll positions");
                RowButton(ui, 35).EmitSignal(Button.SignalName.Pressed); await Frames();
                Observe(ui, owner, 7); await Frames();
                Check(SourcePrefabView.ChildComponent<Label>(basic, "$SpellName")!.Text == "罗汉拳" && !detail.Text.Contains("伏虎气功"), "new selected skill owns resource projection");
                RowButton(ui, 46).EmitSignal(Button.SignalName.Pressed); await Frames();
                Observe(ui, owner, 7, false); await Frames();
                Check(!tips.Visible && ui.MobileCombatSkillsOpen, "unlearned selection clears only its old detail");
            }
            var oldButton = RowButton(ui, 35);
            var stale = Field<Dictionary<Button, Action>>(ui, "_mobileCombatSkillClicks")[oldButton];
            Observe(ui, new object(), 8); await Frames();
            Check(!ui.MobileCombatSkillsOpen && !ui.ModalOpen, "owner replacement closes old details");
            stale(); Check(!ui.MobileCombatSkillsOpen && casts == 0, "old-owner callback cannot reopen or cast");
            Check(ui.ToggleMobileCombatSkills(), "new owner opens its own panel"); await Frames();
            var fresh = Field<SourcePrefabView>(ui, "_mobileCombatSkillPanel");
            Check(!SourcePrefabView.ChildNamed(fresh.Object("$jiBenPage?")!, "$Tips")!.Visible, "new panel has no prior selected detail");
            ui.CloseMobileCombatSkills(); Check(!ui.ModalOpen, "close clears detail without casting");
            ui.QueueFree(); await Frames();
            GD.Print("SKILL_DETAIL_REFRESH_PASS " + _checks + " " + (baseline ? "baseline" : "fixed")); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr("SKILL_DETAIL_REFRESH_FAIL " + error); GetTree().Quit(1); }
    }
}

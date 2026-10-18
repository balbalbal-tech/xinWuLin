using Godot;
using System.Reflection;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.QA;

// Actual Godot nodes and production UI calls with a synthetic, already-confirmed
// learned book. No networking, accounts, map renderer, captures or input replay.
public partial class MobileCombatSkillPanelProbe : Node
{
    private int _checks;
    private static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static T Field<T>(object value, string name) => (T)(value.GetType().GetField(name, Private)!.GetValue(value)!);
    private static void SetField(object value, string name, object data) => value.GetType().GetField(name, Private)!.SetValue(value, data);
    private static IEnumerable<Node> Nodes(Node root) => new[] { root }.Concat(root.GetChildren().SelectMany(Nodes));
    private void Check(bool ok, string detail) { if (!ok) throw new InvalidDataException(detail); _checks++; GD.Print("PASS MOBILE_SKILL_PANEL " + detail); }
    private async Task Frames() { for (int i = 0; i < 3; ++i) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    private static Button RowButton(Control row) => Nodes(row).OfType<Button>().First(b => b.Name.ToString().StartsWith("MobileLearnedSkill", StringComparison.Ordinal));
    private static Control TextControl(Control page, string name)
    {
        var owner = SourcePrefabView.ChildNamed(page, name)!;
        return owner.GetChildren().OfType<Control>().First(c => c.Visible && c is Label or RichTextLabel);
    }
    private static bool TextureReady(Texture2D? texture) => texture is AtlasTexture { Atlas: { } atlas } && atlas.GetWidth() > 0 && atlas.GetHeight() > 0;
    private static void Observe(GameUi ui, object owner, string reason = "请选择当前可攻击目标", long? mp = 7) =>
        ui.ObserveMobileCombatHud(owner, 1, false, 1, false, 1, false, 1, false, reason, default, 1, false, 1, false, mp);

    private static void DumpDetailBounds(Control page, string phase)
    {
        var table = SourcePrefabView.ChildNamed(page, "$infoTable")!;
        foreach (var child in table.GetChildren().OfType<Control>().Where(c => c.HasMeta("unity_file_id") && c.Visible))
            GD.Print("DETAIL_LAYOUT " + phase + " " + child.Name + " owner=" + child.Position + " bounds=" + SourcePrefabView.VisibleWidgetBounds(child));
    }

    public override async void _Ready()
    {
        try
        {
            Check(DisplayServer.GetName() == "headless", "headless nodes only");
            bool small = OS.GetEnvironment("MOBILE_SKILL_PANEL_SMALL") == "1";
            GetWindow().ContentScaleSize = Vector2I.Zero;
            GetWindow().Size = small ? new Vector2I(960, 600) : new Vector2I(1440, 900);
            await Frames();
            Check(GetViewport().GetVisibleRect().Size == (small ? new Vector2(960, 600) : new Vector2(1440, 900)), "actual requested viewport size");
            // _Ready is skipped solely to avoid constructing the unrelated login
            // screen; the production HUD/panel and all its source nodes run below.
            var ui = new GameUi { WantedEnvelopeProbeOnly = true }; AddChild(ui);
            typeof(GameUi).GetProperty("WantedEnvelopeProbeOnly", Private)!.SetValue(ui, false);
            typeof(GameUi).GetProperty(nameof(GameUi.Page))!.SetValue(ui, "adventure");
            ui.Theme = Ui.MakeTheme(); Ui.Fill(ui);
            var page = new Control { Name = "ProbePage", MouseFilter = Control.MouseFilterEnum.Ignore };
            var modal = new Control { Name = "ProbeModal", Visible = false, MouseFilter = Control.MouseFilterEnum.Stop };
            ui.AddChild(page); Ui.Fill(page); ui.AddChild(modal); Ui.Fill(modal);
            SetField(ui, "_page", page); SetField(ui, "_modal", modal);
            var owner = new object(); int casts = 0; ui.MobileCombatCastRequested += _ => ++casts;
            Observe(ui, owner); await Frames();
            var hud = Field<SourcePrefabView>(ui, "_mobileCombatHud");
            Check(hud.SourceNodeCount == 1085, "exact original MainWindow 1085 source nodes");
            Check(Field<Dictionary<int, Control>>(ui, "_mobileCombatSlots").Count == 6, "all six actual HUD bindings");
            Check(ui.ToggleMobileCombatSkills(), "K panel opens through production toggle"); await Frames();
            var panel = Field<SourcePrefabView>(ui, "_mobileCombatSkillPanel");
            Check(panel.SourceNodeCount == 3903, "exact original SkillForm 3903 source nodes");
            var basic = panel.Object("$jiBenPage?")!;
            var rows = Field<List<Control>>(ui, "_mobileCombatSkillRows");
            Check(rows.Count == 6, "six server-confirmed skill rows");
            var sourceRects = new[] { new Rect2(618,702,48,48), new Rect2(710,1202,48,48), new Rect2(760,1102,48,48),
                new Rect2(460,1526,48,48), new Rect2(460,1726,48,48), new Rect2(768,752,48,48) };
            for (int i = 0; i < rows.Count; ++i)
            {
                var skill = MobileCombatShortcutBook.Skills[i]; var row = rows[i];
                Check(SourcePrefabView.ChildComponent<Label>(row, "$skillName")!.Text == skill.Name, "bound name " + skill.Id);
                Check(SourcePrefabView.ChildComponent<Label>(row, "$skillInfo")!.Text.Contains("快捷" + (i + 1)), "current destination label " + skill.Id);
                var icon = SourcePrefabView.ChildComponent<SourcePrefabImage>(row, "$skillIcon")!;
                Check(TextureReady(icon.Texture) && ((AtlasTexture)icon.Texture!).Region == sourceRects[i], "original loaded icon " + skill.Id);
                Check(!RowButton(row).Disabled, "row has live choice callback " + skill.Id);
            }
            var scroll = Field<SourceScrollRegion>(ui, "_mobileCombatSkillScroll");
            Check(scroll.Maximum > 0, "six rows use actual clipped scroll"); scroll.SetOffset(scroll.Maximum); await Frames();
            Check(scroll.AtBottom && scroll.Offset > 0, "last rows are reachable by original scroll region"); scroll.SetOffset(0);
            // Fuhu supplies the longest current detail, including real MP feedback.
            RowButton(rows[2]).EmitSignal(Button.SignalName.Pressed);
            DumpDetailBounds(basic, "immediate"); await Frames(); DumpDetailBounds(basic, "deferred");
            var choice = SourcePrefabView.ChildNamed(basic, "$SpellChoseForm?")!;
            Check(choice.IsVisibleInTree(), "row opens destination chooser");
            var destinations = SourcePrefabView.ChildNamed(choice, "$equipSkillGrid?")!;
            for (int i = 1; i <= 6; ++i)
            {
                var cell = SourcePrefabView.ChildNamed(destinations, "BaseSkill" + i)!;
                Check(cell.IsVisibleInTree() && Nodes(cell).OfType<Button>().Any(b => !b.Disabled && b.Name == "MobileCombatBindSlot" + i), "destination collider " + i);
            }
            Check(new[] {0,7,8,9}.All(i => !SourcePrefabView.ChildNamed(destinations, "BaseSkill" + i)!.Visible), "unavailable destination cells hidden");
            var desc = TextControl(basic, "$SpellDesc"); var level = TextControl(basic, "$SpellUseLevel");
            var descRect = desc.GetGlobalRect(); var levelRect = level.GetGlobalRect();
            bool overlap = descRect.Intersects(levelRect);
            GD.Print("MOBILE_SKILL_PANEL_MEASURE desc=" + descRect + " level=" + levelRect + " overlap=" + overlap);
            var info = (RichTextLabel)TextControl(basic, "$info");
            Check(info.Text.Contains("数字键1—6") && info.Text.Contains("请选择当前可攻击目标"), "full status text and current reason bound");
            GD.Print("MOBILE_SKILL_PANEL_STATUS_MEASURE info=" + info.GetGlobalRect() + " scroll=" + scroll.GetGlobalRect() + " overlap=" + info.GetGlobalRect().Intersects(scroll.GetGlobalRect()));
            var detail = (RichTextLabel)TextControl(basic, "$SpellDetail");
            Check(detail.Text.Contains("MP不足（服务器记录7，需要8）") && detail.Text.Contains("存档"), "full Fuhu resource detail bound");
            // Diagnose this exact authored-table omission before proposing a fix.
            bool baseline = OS.GetEnvironment("MOBILE_SKILL_PANEL_EXPECT_BASELINE") == "1";
            Check(baseline ? overlap : !overlap, baseline ? "BASELINE REPRODUCED detail overlaps level" : "detail no longer overlaps level");
            if (!baseline)
            {
                var statusScroll = Field<SourceScrollRegion>(ui, "_mobileCombatSkillStatusScroll");
                Check(statusScroll.ClipContents && statusScroll.GetGlobalRect().End.Y <= scroll.GetGlobalRect().Position.Y + .1f,
                    "status clip stays above original skill list");
                Check(statusScroll.Maximum > 0, "long status is scrollable without reducing source font");
                statusScroll.SetOffset(statusScroll.Maximum); await Frames();
                Check(statusScroll.AtBottom && info.GetGlobalRect().End.Y <= statusScroll.GetGlobalRect().End.Y + .5f,
                    "status tail is reachable within original area");
                var viewport = ui.GetViewport().GetVisibleRect().Grow(.5f);
                Check(viewport.Encloses(statusScroll.GetGlobalRect()) && viewport.Encloses(scroll.GetGlobalRect()), "both source text/list clips fit viewport");
                var blocks = new[] { "$SpellName", "$SpellDesc", "$SpellUseLevel", "$SpellDetail", "$UpdataNeed" }
                    .Select(name => TextControl(basic, name).GetGlobalRect()).ToArray();
                Check(blocks.Zip(blocks.Skip(1), (first, next) => first.End.Y <= next.Position.Y + .1f).All(ok => ok), "all bound detail blocks follow measured heights");
                Check(blocks.All(viewport.Encloses), "detail text blocks fit viewport");
                Check(Enumerable.Range(1, 6).All(i => viewport.Encloses(Nodes(SourcePrefabView.ChildNamed(destinations, "BaseSkill" + i)!).OfType<Button>().First(b => b.Name == "MobileCombatBindSlot" + i).GetGlobalRect())), "all six destination colliders fit viewport");
            }
            var closeChoice = Nodes(SourcePrefabView.ChildNamed(choice, "$CloseBtn")!).OfType<Button>().First();
            closeChoice.EmitSignal(Button.SignalName.Pressed); Check(!choice.Visible && ui.MobileCombatSkillsOpen, "chooser close keeps skill panel open");
            RowButton(rows[2]).EmitSignal(Button.SignalName.Pressed);
            var destination = Nodes(SourcePrefabView.ChildNamed(destinations, "BaseSkill1")!).OfType<Button>().First(b => b.Name == "MobileCombatBindSlot1");
            destination.EmitSignal(Button.SignalName.Pressed); await Frames();
            var book = Field<MobileCombatShortcutBook>(ui, "_mobileCombatShortcuts");
            Check(book.Resolve(0) == 46 && book.Resolve(2) == 35 && casts == 0, "actual binding swaps current six slots without casting");
            rows = Field<List<Control>>(ui, "_mobileCombatSkillRows");
            var staleButton = RowButton(rows[0]);
            var stale = Field<Dictionary<Button, Action>>(ui, "_mobileCombatSkillClicks")[staleButton];
            var closePanel = Nodes(panel.Object("$closeBtn")!).OfType<Button>().First();
            closePanel.EmitSignal(Button.SignalName.Pressed); Check(!ui.MobileCombatSkillsOpen && !ui.ModalOpen, "original root close closes panel");
            Check(ui.ToggleMobileCombatSkills(), "reopen after source close"); await Frames();
            Observe(ui, new object()); await Frames();
            Check(!ui.MobileCombatSkillsOpen && !ui.ModalOpen && book.Resolve(0) == 35 && book.Resolve(2) == 46, "role replacement closes panel and resets session slots");
            stale(); Check(!ui.MobileCombatSkillsOpen && book.Resolve(0) == 35 && casts == 0, "old role callback cannot reopen or bind");
            ui.ResetMobileCombatHud(); await Frames(); Check(!ui.MobileCombatSkillsOpen && !book.Ready, "owner retirement clears panel and book");
            ui.QueueFree(); await Frames();
            GD.Print("MOBILE_SKILL_PANEL_PASS " + _checks + " " + (baseline ? "baseline" : "fixed")); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr("MOBILE_SKILL_PANEL_FAIL " + error); GetTree().Quit(1); }
    }
}

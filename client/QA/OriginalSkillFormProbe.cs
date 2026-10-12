using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using System.Text.Json;
namespace Jianxia2.Client.QA;

// Actual retained Godot widgets and pointer events, synthetic Saved model input.
// This scene does not claim authentication/TCP/server acceptance or GPU pixel coverage.
public partial class OriginalSkillFormProbe : Node
{
    private SkillUiFixture _ui = null!;
    private readonly List<string> _checks = [];
    private string _output = "";
    public override async void _Ready()
    {
        try
        {
            _output = OS.GetEnvironment("ORIGINAL_SKILL_UI_OUTPUT");
            if (string.IsNullOrWhiteSpace(_output) || !Path.IsPathFullyQualified(_output) || System.IO.File.Exists(_output)) throw new InvalidOperationException("fresh_output_required");
            GetTree().Root.Size = new Vector2I(1920, 1080); GetTree().Root.ContentScaleSize = new Vector2I(1920, 1080);
            var layer = new CanvasLayer(); AddChild(layer); _ui = new SkillUiFixture(); layer.AddChild(_ui); await Frames();
            var skill = new CombatTestSkillView(24, "斩魔刀法", 1, 2, 3, 20, true, "", "刀", 11036, MaximumExecutableLevel: 3);
            var state = new CombatTestSkillBookSnapshot(7, 1, 1, "original-ui-qa", true, 0, [skill], 0, true);
            Check(_ui.ObserveCombatTestSkills(state), "synthetic_saved_model_accepted");
            _ui.ShowCombatTestSkills(); await Frames();
            var panel = _ui.SkillUiProbePanel;
            Check(panel.SourcePath == "Assets/Resources/SkillForm.prefab", "original_prefab_loaded");
            string[] tabs = ["$jiBenBtn", "$jinJieBtn", "$miJiBtn", "$fuMiJiBtn", "$shengHuoBtn"];
            string[] captions = ["基本", "进阶", "秘籍", "副秘籍", "生活"];
            for (int i = 0; i < tabs.Length; i++)
            {
                var root = panel.Object(tabs[i])!;
                Check(SourcePrefabView.Descendants(root).OfType<Label>().Any(l => l.Text == captions[i]), "original_tab_caption_" + i);
                await Click(Find("OriginalSkillPage" + i));
                Check(_ui.OriginalSkillProbePage == i, "actual_pointer_selects_original_page_" + i);
                if (i >= 2) Check(_ui.OriginalSkillProbeStatus.Contains("尚未"), "unimplemented_backend_truthful_page_" + i);
            }
            await Click(Find("OriginalSkillPage1"));
            foreach (var career in OriginalSkillUiCatalog.Careers)
            {
                _ui.OriginalSkillProbePicker.Select(career.Id - 1);
                _ui.OriginalSkillProbePicker.EmitSignal(OptionButton.SignalName.ItemSelected, career.Id - 1); await Frames();
                Check(_ui.OriginalSkillProbeCareer == career.Id, "test_career_browser_" + career.Id);
                var branch = SourcePrefabView.ChildNamed(panel.Object("$jinJiePage?")!, "$" + career.ObjectField[2..])!;
                Check(branch.IsVisibleInTree(), "original_career_branch_visible_" + career.Id);
                var grid = SourcePrefabView.ChildNamed(branch, "$" + career.GridField[2..] + "?")!;
                bool same = true;
                foreach (var row in grid.GetChildren().OfType<Control>().Where(c => c.HasMeta("unity_file_id")))
                {
                    var p = panel.SerializedNode(row).GetProperty("transform").GetProperty("m_LocalPosition");
                    same &= row.Position.IsEqualApprox(new Vector2(p.GetProperty("x").GetSingle(), -p.GetProperty("y").GetSingle()));
                }
                Check(same, "original_tree_slot_coordinates_" + career.Id);
                if (career.Id == 6)
                    foreach (var (name, start) in new[] { ("water", 5), ("timber", 8), ("gold", 11), ("wind", 14), ("soil", 17), ("fire", 20) })
                    { await Click(Find("OriginalWudang" + name)); Check(_ui.OriginalSkillProbeWudang == start, "wudang_original_switch_" + name); }
            }
            _ui.OriginalSkillProbePicker.Select(0); _ui.OriginalSkillProbePicker.EmitSignal(OptionButton.SignalName.ItemSelected, 0); await Frames();
            var studyButton = Find("OriginalStudy104"); Action stale = _ui.SkillUiProbeSavedClick(studyButton);
            Label? originalLevel = null;
            for (Node? owner = studyButton.GetParent(); owner is Control control && originalLevel is null; owner = owner.GetParent())
                originalLevel = SourcePrefabView.ChildComponent<Label>(control, "$level");
            Check(originalLevel is not null && originalLevel.Text == "3" && originalLevel.GetThemeFontSize("font_size") == 30, "original_runtime_level_font_30");
            Check(originalLevel is not null && originalLevel.GetThemeColor("font_color").IsEqualApprox(new Color(1, 1, 0, 1)), "original_runtime_level_color_yellow");
            await Click(studyButton); Check(_ui.SkillUiProbeChoice.Visible, "learned_original_study_opens_level_choice");
            await Click(Find("CombatTestSkillLevel2")); await Click(Find("CombatTestBindSlot1"));
            Check(_ui.CombatTestSkillBindings[0] == new CombatTestSkillBinding(24, 2), "original_level_then_shortcut_binding");
            await Click(Find("OriginalSkillPage0")); stale();
            Check(!_ui.SkillUiProbeChoice.Visible, "retired_tree_click_cannot_reopen_choice");
            Check(_ui.ObserveCombatTestSkills(state with { Revision = 2, Faction = 1, Route = 2 }), "normal_career_snapshot_accepted");
            Check(!_ui.OriginalSkillProbePicker.Visible, "normal_career_hides_test_browser");
            await Click(Find("OriginalSkillPage1"));
            Check(SourcePrefabView.ChildNamed(panel.Object("$jinJiePage?")!, "$shaolin_s")!.IsVisibleInTree(), "normal_career_automatically_uses_exact_original_tree");
            Action ownerStale = _ui.SkillUiProbeSavedClick(Find("OriginalStudy104"));
            Check(_ui.ObserveCombatTestSkills(state with { CharacterId = 8, Generation = 2, MovementSession = "changed-owner", Revision = 1 }), "open_form_accepts_new_owner");
            ownerStale(); Check(!_ui.SkillUiProbeChoice.Visible && _ui.CombatTestSkillBindings.All(b => b is null), "open_form_rejects_old_owner_callback");
            _ui.SuspendCombatTestSkills(); stale(); Check(!_ui.SkillUiProbeChoice.Visible, "suspended_source_callback_rejected");
            _ui.ResetCombatTestSkills(); await Frames(); Check(!_ui.CombatTestSkillsOpen, "reset_closes_original_form");
            Check(_ui.ObserveCombatTestSkills(state with { CharacterId = 8, Generation = 2, MovementSession = "reconnected-ui-qa", Revision = 1 }), "new_owner_snapshot_accepted");
            _ui.ShowCombatTestSkills(); await Frames(); stale();
            Check(!_ui.SkillUiProbeChoice.Visible && _ui.CombatTestSkillBindings.All(b => b is null), "old_owner_callback_cannot_bind_new_form");
            Check(_ui.SkillUiProbeRowCount == 3, "reopen_keeps_three_original_basic_slots");
            System.IO.File.WriteAllText(_output, JsonSerializer.Serialize(new { schema = "original-skill-ui-node-probe-v1", input = "synthetic-saved", checks = _checks, count = _checks.Count, pass = true }));
            GD.Print("ORIGINAL_SKILL_UI_SUMMARY " + _checks.Count); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr(error); GetTree().Quit(1); }
    }
    private void Check(bool value, string label) { if (!value) throw new InvalidOperationException("FAIL " + label); _checks.Add(label); GD.Print("PASS " + label); }
    private static IEnumerable<Node> Walk(Node n) { yield return n; foreach (var child in n.GetChildren()) foreach (var item in Walk(child)) yield return item; }
    private Button Find(string name) => Walk(_ui).OfType<Button>().First(b => b.Name == name && b.IsVisibleInTree());
    private async Task Frames() { await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    private async Task Click(Button button)
    {
        await Frames();
        if (!button.IsVisibleInTree() || button.Disabled) throw new InvalidOperationException("pointer_target_unavailable:" + button.Name);
        var point = button.GetGlobalTransformWithCanvas() * (button.Size / 2);
        if (!GetViewport().GetVisibleRect().HasPoint(point)) throw new InvalidOperationException("pointer_target_outside_viewport:" + button.Name);
        int presses = 0; void Pressed() => presses++; button.Pressed += Pressed;
        GetViewport().PushInput(new InputEventMouseMotion { Position = point, GlobalPosition = point }, true);
        GetViewport().PushInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true, Position = point, GlobalPosition = point }, true); await Frames();
        GetViewport().PushInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = false, Position = point, GlobalPosition = point }, true); await Frames();
        button.Pressed -= Pressed;
        if (presses != 1) throw new InvalidOperationException("pointer_pressed_count:" + button.Name + ":" + presses);
    }
}

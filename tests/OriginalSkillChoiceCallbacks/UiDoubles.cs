using Jianxia2.Client.Business;

// Only scene identity, visibility and button subscription are represented here.
// Atlas loading, layout, input hit testing and Godot's event loop are not tested.
namespace Godot
{
    public readonly record struct Vector2(float X, float Y)
    {
        public static Vector2 operator +(Vector2 a, Vector2 b) => new(a.X + b.X, a.Y + b.Y);
    }
    public class Control
    {
        public enum MouseFilterEnum { Stop }
        public enum FocusModeEnum { None }
        public string Name { get; set; } = "";
        public bool Visible { get; set; } = true;
        public Vector2 Position { get; set; }
        public Vector2 Size { get; set; }
        public Control? Parent { get; private set; }
        public readonly List<Control> Children = [];
        public readonly Dictionary<string, string> Texts = [];
        public void AddChild(Control child) { Children.Add(child); child.Parent = this; }
        public IEnumerable<Control> GetChildren() => Children;
        public bool IsVisibleInTree() => Visible && (Parent?.IsVisibleInTree() ?? true);
        public bool HasMeta(string _) => true;
    }
    public sealed class Button : Control
    {
        public bool Disabled { get; set; }
        public string TooltipText { get; set; } = "";
        public MouseFilterEnum MouseFilter { get; set; }
        public FocusModeEnum FocusMode { get; set; }
        public event Action? Pressed;
        public void Press() { if (!Disabled && IsVisibleInTree()) Pressed?.Invoke(); }
    }
    public class Label : Control { public string Text { get; set; } = ""; }
    public sealed class RichTextLabel : Control { }
}

namespace Jianxia2.Client.UI
{
    using Godot;
    public sealed class SourcePrefabView : Control
    {
        public static Control? ChildNamed(Control owner, string name) => Walk(owner).FirstOrDefault(c => c.Name == name);
        private static IEnumerable<Control> Walk(Control owner)
        { yield return owner; foreach (var child in owner.Children) foreach (var c in Walk(child)) yield return c; }
        public Control? GridTemplate(Control grid) => grid.Children.FirstOrDefault();
        public Vector2 GridCell(Control _) => new(80, 80);
        public Control CloneSubtree(Control template, Control parent)
        {
            var clone = template is Button ? new Button() : new Control();
            clone.Name = template.Name; clone.Visible = template.Visible;
            parent.AddChild(clone);
            foreach (var child in template.Children) CloneSubtree(child, clone);
            return clone;
        }
        public void SetRichTextWithin(Control page, string name, string value) => page.Texts[name] = value;
    }
    public sealed class SourceScrollRegion
    { public void RefreshBounds() { } public void SetOffset(int _) { } }

    public partial class GameUi : Control
    {
        private readonly CombatTestSkillBook _combatTestSkillBook = new();
        private long _combatTestRowsEpoch = 1, _combatTestChoiceEpoch;
        private Control? _combatTestChoice;
        private readonly List<Control> _combatTestLevelRows = [];
        private readonly Dictionary<Button, Action> _combatTestPanelClicks = [];
        private readonly SourceScrollRegion _combatTestLevelsScroll = new();
        private readonly Label _originalSkillState = new();
        private readonly SourcePrefabView _panel = new();
        private readonly Control _page = new();
        private readonly Dictionary<int, Button> _studies = [];
        public bool CombatTestSkillsAvailable { get; set; } = true;
        public bool PanelCurrent { get; set; } = true;
        public Control Choice => _combatTestChoice!;
        public Control Equip => SourcePrefabView.ChildNamed(Choice, "$equipSkillGrid?")!;
        public CombatTestSkillBook Book => _combatTestSkillBook;
        public long ChoiceEpoch => _combatTestChoiceEpoch;
        public string Detail => _page.Texts["$SpellName"];
        private static IEnumerable<Control> Tree(Control owner)
        { yield return owner; foreach (var child in owner.Children) foreach (var c in Tree(child)) yield return c; }
        private bool CombatTestPanelEpoch(SourcePrefabView panel, long epoch) =>
            PanelCurrent && CombatTestSkillsAvailable && ReferenceEquals(panel, _panel) && epoch == _combatTestSkillBook.Epoch;
        private static void VisibleIn(Control owner, string name, bool value)
        { if (SourcePrefabView.ChildNamed(owner, name) is { } child) child.Visible = value; }
        private static void TextIn(Control owner, string name, string value) => owner.Texts[name] = value;
        private static void SpriteIn(Control owner, string name, object? texture) { }
        private static object? CombatTestDisplayIcon(CombatTestSkillView skill) => null;
        private static string CombatTestIconDescription(CombatTestSkillView skill) => skill.Name;
        private static string CombatTestExecutionText(CombatTestSkillView skill) => skill.Name;
        private static void ReflowOrdinarySkillDetails(SourcePrefabView panel, Control page) { }
        private void FitCombatTestChoice(Control choice) { }
        private void RefreshCombatTestSkillsHud() { }

        public GameUi()
        {
            AddChild(_panel); _panel.AddChild(_page);
            _combatTestChoice = new Control { Name = "choice", Visible = false }; _page.AddChild(Choice);
            var levels = new Control { Name = "$canUseSkillGrid?" }; Choice.AddChild(levels);
            var template = new Control { Name = "level-template" }; template.AddChild(new Button()); levels.AddChild(template);
            var equip = new Control { Name = "$equipSkillGrid?" }; Choice.AddChild(equip);
            for (int i = 0; i < 9; i++)
            { var slot = new Control { Name = "BaseSkill" + (i + 1) }; slot.AddChild(new Button()); equip.AddChild(slot); }
            CombatTestSkillView Skill(int id, string name, bool passive = false) =>
                new(id, name, 1, 2, 2, 20, true, "", "", Passive: passive, MaximumExecutableLevel: 2);
            CombatTestSkillView a = Skill(24, "A-active"), passive = Skill(25, "B-passive", true), d = Skill(26, "D-active");
            if (!Book.Observe(new(7, 1, 1, "callback-fixture", true, 1, [a, passive, d]))) throw new Exception("fixture_book_invalid");
            AddStudy(104, a.Name, false, a); AddStudy(105, passive.Name, true, passive);
            AddStudy(106, "C-unlearned", false, null); AddStudy(107, d.Name, false, d);
        }
        private void AddStudy(int id, string name, bool passive, CombatTestSkillView? learned)
        {
            var row = new Control(); var button = new Button(); row.AddChild(button); _page.AddChild(row);
            _studies.Add(id, button);
            BindOriginalStudy(_panel, _page, row, new(id, 1, id, 0, name, "desc", "detail", "", passive), learned);
        }
        public void Study(int id) => _studies[id].Press();
        public Button Find(string name) => Tree(Choice).OfType<Button>().Single(b => b.Name == name);
        public void Press(string name) => Find(name).Press();
        public Action Saved(string name) => _combatTestPanelClicks[Find(name)];
        public void HideStudy(int id) => _studies[id].Visible = false;
        public Action SavedStudy(int id) => _combatTestPanelClicks[_studies[id]];
    }
}

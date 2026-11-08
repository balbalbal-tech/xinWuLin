using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;

public partial class NpcKeyboardHarness : Node
{
    NewConfiguredNpcReadView view = null!;
    int checks, reads;
    string lastKey = "";
    int lastPage = -1;
    static string H(char c) => new(c, 64);
    NewConfiguredNpcReadResult Result() => new(1, H('a'), 1, 1, 1, 1, 100013154, 13154, 1001, 1, H('b'), 30,
        "原NPC", H('c'), "Menu", "", "源资料", ["原资料未执行"],
        Enumerable.Range(0, 12).Select(i => new NewConfiguredNpcReadChoice($"service:{i}", $"只读选项{i}", "service")).ToArray(), 0, 2);
    static IEnumerable<Node> Nodes(Node n) { yield return n; foreach (var c in n.GetChildren()) foreach (var x in Nodes(c)) yield return x; }
    Button Button(string name) => Nodes(view).OfType<Button>().Single(x => x.Name == name);
    void Check(bool value, string label) { if (!value) throw new Exception(label); GD.Print($"PASS {++checks}: {label}"); }
    void Show(NewConfiguredNpcReadResult result) => view.Show(result, (key, page) => { reads++; lastKey = key; lastPage = page; });
    async Task Frame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
    async Task KeyPress(Key key, bool shift = false)
    {
        GetViewport().PushInput(new InputEventKey { Keycode = key, PhysicalKeycode = key, ShiftPressed = shift, Pressed = true }, true); await Frame();
        GetViewport().PushInput(new InputEventKey { Keycode = key, PhysicalKeycode = key, ShiftPressed = shift, Pressed = false }, true); await Frame();
    }
    public override async void _Ready()
    {
        try
        {
            view = new(); AddChild(view); var result = Result(); Show(result); await Frame();
            Check(view.IsOpen && Button("NewNpcReadBackdropClose").HasFocus(), "open focuses safe original close");
            await KeyPress(Key.Tab);
            Check(Button("NewNpcReadChoice_0").HasFocus() && reads == 0, "Tab reaches first read-only option without reading");
            Check(!Button("NewNpcReadChoice_0").HasThemeStyleboxOverride("focus"), "focus outline is visible instead of empty override");
            await KeyPress(Key.Enter);
            Check(reads == 1 && lastKey == "service:0" && lastPage == 0, "Enter requests exactly the focused source read");
            Check(Button("NewNpcReadChoice_0").Disabled && Button("NewNpcReadBackdropClose").HasFocus(), "pending read disables choices and focuses safe close");
            Button("NewNpcReadChoice_0").EmitSignal(Godot.Button.SignalName.Pressed);
            Check(reads == 1, "repeated pending activation cannot duplicate read");
            await KeyPress(Key.Tab); Check(Button("NewNpcReadClose").HasFocus(), "pending Tab includes original close row only");
            await KeyPress(Key.Enter); Check(!view.IsOpen, "pending view closes by Enter");
            Show(result); await Frame();
            var scroll = Nodes(view).OfType<SourceScrollRegion>().Single(x => x.Name == "NewNpcReadOptionsScroll");
            scroll.RefreshBounds(); Check(scroll.Maximum > 0, "source choice fixture really overflows original clip");
            await KeyPress(Key.Tab, true); // From backdrop close to close row at bottom.
            var last = SourcePrefabView.BoundsIn(Button("NewNpcReadClose"), scroll);
            Check(last.Position.Y >= -.5f && last.End.Y <= scroll.Size.Y + .5f, "keyboard focus reveals clipped last choice in original viewport");
            await KeyPress(Key.Tab); await KeyPress(Key.Tab);
            var first = SourcePrefabView.BoundsIn(Button("NewNpcReadChoice_0"), scroll);
            Check(Button("NewNpcReadChoice_0").HasFocus() && first.Position.Y >= -.5f, "cycling back reveals first source choice");
            Button("NewNpcReadNext").GrabFocus(); await KeyPress(Key.Enter);
            Check(reads == 2 && lastKey == "" && lastPage == 1, "next page preserves exact source paging callback");
            Show(result); Button("NewNpcReadChoice_3").GrabFocus(); Show(result);
            Check(Button("NewNpcReadChoice_3").HasFocus(), "same menu rebuild preserves current reading focus");
            var old = Button("NewNpcReadChoice_3"); Show(Result()); old.EmitSignal(Godot.Button.SignalName.Pressed);
            Check(reads == 2, "retired menu callback cannot read");
            var other = new Button { Text = "Other panel" }; AddChild(other); other.GrabFocus();
            var current = Result(); Show(current); other.GrabFocus(); Show(current);
            Check(other.HasFocus(), "same menu refresh does not steal another panel focus");
            Check(Button("NewNpcReadExecutionDisabled").Disabled, "execution placeholder remains disabled");
            int shortcutCalls = 0;
            view.Show(Result(), (_, _) => reads++, testEntries: [new("NewTestShortcut", "独立测试入口", () => true, () => shortcutCalls++)]);
            Check(Button("NewTestShortcut").FocusMode == Control.FocusModeEnum.None, "independent test shortcut is not added to keyboard access");
            Check(shortcutCalls == 0 && reads == 2, "opening keyboard menu performs no shortcut or extra read");
            var longResult = Result() with { Lines = Enumerable.Range(0, 8).Select(i => $"第{i}段" + new string('阅', 450)).ToArray() };
            Show(longResult); await Frame();
            var textScroll = Nodes(view).OfType<SourceScrollRegion>().Single(x => x.Name == "NewNpcReadTextScroll");
            textScroll.RefreshBounds();
            Check(textScroll.Maximum > textScroll.Size.Y && textScroll.Offset == 0, "long source body really overflows original text viewport");
            Check(Nodes(view).OfType<RichTextLabel>().Single(x => x.Name == "NewNpcReadBody").TooltipText.Contains("PageUp/PageDown"), "source body exposes local keyboard reading hint");
            await KeyPress(Key.Pagedown);
            Check(textScroll.Offset > 0 && textScroll.Offset < textScroll.Maximum && reads == 2, "PageDown scrolls body locally without requesting another source page");
            await KeyPress(Key.Pageup);
            Check(textScroll.Offset == 0, "PageUp returns body to top and clamps");
            await KeyPress(Key.End);
            Check(textScroll.Offset == textScroll.Maximum, "End reaches last original body line");
            await KeyPress(Key.Pagedown);
            Check(textScroll.Offset == textScroll.Maximum, "PageDown at bottom does not overscroll");
            await KeyPress(Key.Home);
            Check(textScroll.Offset == 0, "Home returns to source text start");
            await KeyPress(Key.End, true);
            Check(textScroll.Offset == 0, "modified key is not intercepted as local scroll");
            other.GrabFocus(); await KeyPress(Key.End);
            Check(textScroll.Offset == 0, "another panel focus cannot scroll NPC body");
            Button("NewNpcReadBackdropClose").GrabFocus(); view.SetPending(true); await KeyPress(Key.End);
            Check(textScroll.Offset == textScroll.Maximum && reads == 2, "pending read permits local reading without duplicate request");
            textScroll.Changed += () => view.Close(); await KeyPress(Key.Home);
            Check(!view.IsOpen && reads == 2, "retirement during scroll bounds refresh stops safely");
            view.Close(); await KeyPress(Key.Home);
            Check(!view.IsOpen && reads == 2, "closed menu ignores text-scroll keys");
            string longOption = new('长', 200);
            view.Show(Result() with { Choices = [new("service:long", longOption, "service")] }, (key, page) => { reads++; lastKey = key; lastPage = page; },
                testEntries: [new("LongTestShortcut", longOption + "入口", () => true, () => shortcutCalls++)]);
            await Frame();
            var sourceLabel = Nodes(view).OfType<Label>().Single(l => l.Text == "[只读] " + longOption);
            var sourceButton = Button("NewNpcReadChoice_0");
            GD.Print($"SOURCE_OPTION_BOUNDS label={sourceLabel.GetGlobalRect()} button={sourceButton.GetGlobalRect()}");
            Check(sourceLabel.GetGlobalRect().Position.X >= sourceButton.GetGlobalRect().Position.X - .5f && sourceLabel.GetGlobalRect().End.X <= sourceButton.GetGlobalRect().End.X + .5f, "long source option label stays within original button width");
            var testLabel = Nodes(view).OfType<Label>().Single(l => l.Text == longOption + "入口");
            var testButton = Button("LongTestShortcut");
            Check(testLabel.GetGlobalRect().Position.X >= testButton.GetGlobalRect().Position.X - .5f && testLabel.GetGlobalRect().End.X <= testButton.GetGlobalRect().End.X + .5f, "long independent shortcut label stays within its original row");
            Check(sourceButton.TooltipText.Replace("\n", "").Contains(longOption) && sourceLabel.Text == "[只读] " + longOption, "full source choice text remains in label and tooltip");
            Check(shortcutCalls == 0 && reads == 2, "text layout performs no read or shortcut action");
            foreach(var size in new[] { new Vector2I(640, 360), new Vector2I(1280, 720), new Vector2I(1920, 1080) })
            {
                GetTree().Root.Size = size; await Frame();
                Check(sourceLabel.GetGlobalRect().Position.X >= sourceButton.GetGlobalRect().Position.X - .5f && sourceLabel.GetGlobalRect().End.X <= sourceButton.GetGlobalRect().End.X + .5f,
                    $"original source label remains bounded after viewport resize {size}");
            }
            sourceButton.GrabFocus(); await KeyPress(Key.Enter);
            Check(reads == 3 && lastKey == "service:long" && lastPage == 0 && shortcutCalls == 0, "bounded long label retains exact original read callback");
            bool rejected = false;
            try { Show(Result() with { ExecutionEnabled = true }); } catch (InvalidDataException) { rejected = true; }
            Check(rejected && !view.IsOpen && reads == 3, "execution-enabled payload remains rejected without callbacks");
            view.Close(); await Frame(); GD.Print($"PASS TOTAL {checks}: original NPC widgets with synthetic read-only results, no Main/Host acceptance"); GetTree().Quit();
        }
        catch (Exception e) { GD.PrintErr(e); GetTree().Quit(1); }
    }
}

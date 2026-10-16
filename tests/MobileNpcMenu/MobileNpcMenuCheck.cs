using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using System.Reflection;

// Run inside the existing Godot project with its original retained UI assets.
public partial class MobileNpcMenuCheck : Node
{
    private int checks;
    private void Check(bool value, string label) { if (!value) throw new InvalidOperationException(label); checks++; }
    private static void Field(object value, string name, object data) => value.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(value, data);
    private static List<Button> Buttons(GameUi ui) => (List<Button>)typeof(GameUi).GetField("_mobileNpcChoices", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(ui)!;
    public override async void _Ready()
    {
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        GameUi? ui = null;
        try
        {
            ui = new GameUi { WantedEnvelopeProbeOnly = true, Size = new(1920,1080) }; AddChild(ui);
            var modal = new Control { Size = new(1920,1080), Visible = false }; ui.AddChild(modal); Field(ui, "_modal", modal);
            typeof(GameUi).GetProperty("Page")!.SetValue(ui, "adventure");
            var options = new MobileNpcMenuOption[] { new(0,"第三项",20), new(1,"第一项",10), new(2,"第二项",10) };
            var snapshot = new MobileNpcDialogueSnapshot(true,false,ObjGuid.Create(24860,10),"李丰收","原始正文",options,null,7,0,true,0);
            var chosen = new List<int>(); bool Choose(int i) { chosen.Add(i); return true; }
            Check(!ui.ShowMobileNpcMenu(snapshot with { Pending = true, CompletedSequence = null }, new(), Choose), "partial response not displayed");
            var token = new object(); Check(ui.ShowMobileNpcMenu(snapshot, token, Choose) && ui.MobileNpcMenuCurrent(token), "completed response opens source panel");
            var panel = (SourcePrefabView)typeof(GameUi).GetField("_mobileNpcPanel", BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(ui)!;
            Check(panel.SourcePath == "Assets/Resources/NpcMainWindow.prefab", "original retained prefab identity");
            Check(Buttons(ui).Select(b=>b.Name.ToString()).SequenceEqual(new[]{"MobileNpcOption_1","MobileNpcOption_2","MobileNpcOption_0"}), "stable order retains wire index");
            var oldButton=Buttons(ui)[0]; oldButton.EmitSignal(Button.SignalName.Pressed);
            Check(chosen.SequenceEqual(new[]{1}), "display first choice forwards original index one");
            Check(Buttons(ui).All(b=>b.Disabled), "pending disables all choices");
            oldButton.EmitSignal(Button.SignalName.Pressed);Check(chosen.Count==1,"repeated choice suppressed");
            ui.CloseMobileNpcMenu();oldButton.EmitSignal(Button.SignalName.Pressed);
            Check(!ui.MobileNpcMenuOpen&&chosen.Count==1,"close and stale button never send choice");
            Check(ui.ShowMobileNpcMenu(snapshot with { Options=Array.Empty<MobileNpcMenuOption>(),Text="零选项正文",CompletedSequence=8 },new(),Choose)&&Buttons(ui).Count==0,"zero option text remains displayable");
            Check(ui.ShowMobileNpcMenu(snapshot with { Error=1,Text="mobile_dialogue_out_of_range",CompletedSequence=9 },new(),Choose)&&Buttons(ui).All(b=>b.Disabled),"error response cannot choose cached options");
            panel=(SourcePrefabView)typeof(GameUi).GetField("_mobileNpcPanel",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(ui)!;
            Check(SourcePrefabView.Descendants(panel).OfType<RichTextLabel>().Any(label=>label.GetMeta("unity_source_text").AsString().Contains("mobile_dialogue_out_of_range")),"server reason preserved");
            ui.CloseMobileNpcMenu();Field(ui,"_section","mobile-reconnect");modal.Visible=true;
            var sentinel=new Control();modal.AddChild(sentinel);
            Check(!ui.ShowMobileNpcMenu(snapshot,new(),Choose)&&sentinel.GetParent()==modal,"foreign reconnect modal never replaced");
            ui.Free();ui=null;
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            // Test process owns these static font objects; production keeps them cached.
            var fonts=(Dictionary<string,FontFile>)typeof(SourceFonts).GetField("Cache",BindingFlags.NonPublic|BindingFlags.Static)!.GetValue(null)!;
            foreach(var font in fonts.Values)font.Fallbacks.Clear();foreach(var font in fonts.Values)font.Dispose();fonts.Clear();
            GD.Print($"MOBILE_NPC_MENU_PASS checks={checks}");GetTree().Quit(0);
        }
        catch(Exception error){if(ui is not null&&GodotObject.IsInstanceValid(ui))ui.Free();GD.PushError(error.ToString());GetTree().Quit(1);}
    }
}

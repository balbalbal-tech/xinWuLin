using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.QA;

/// <summary>Must run without any .godot/imported directory.</summary>
public partial class SourceFontRawProbe : Node
{
    private int _checks;
    public override async void _Ready()
    {
        try
        {
            GetTree().Root.Size=new Vector2I(1440,900);GetTree().Root.ContentScaleSize=new Vector2I(1440,900);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;
            Check(!System.IO.Directory.Exists(ProjectSettings.GlobalizePath("res://.godot/imported")),"no editor import cache exists");
            using var data=JsonDocument.Parse(Godot.FileAccess.GetFileAsString("res://assets/ui/source/manifest.json"));
            var paths=data.RootElement.GetProperty("dependencies").EnumerateObject().Select(p=>p.Name).Where(p=>p.EndsWith(".ttf")||p.EndsWith(".otf")).Append("res://assets/fonts/simhei.ttf").Distinct().ToArray();
            foreach(string path in paths)
            {
                var font=SourceFonts.Load(path);Check(font.Data.SequenceEqual(Godot.FileAccess.GetFileAsBytes(path)),"exact original font bytes "+path);Check(ReferenceEquals(font,SourceFonts.Load(path)),"source font cached "+path);Check(!font.AllowSystemFallback,"no system-font substitution "+path);
                const string chinese="登录注册账号密码任务玄慈技能物品角色创建封存恢复取消确认少林俗家戒刀经验未学习升级气血内力";
                Check(chinese.EnumerateRunes().All(r=>Supports(font,r.Value)),"original primary or explicit source CJK fallback covers common UI text "+path);
                Check(font.Fallbacks.All(f=>f.GetInstanceId()!=font.GetInstanceId()),"font fallback is not recursive "+path);
            }
            Check(SourceFonts.Load("res://assets/fonts/simhei.ttf").HasChar('中'),"original Chinese font supports source UI text");
            var canvas=new CanvasLayer();AddChild(canvas);var ui=new GameUi();canvas.AddChild(ui);await Frames();Check(ui.Page=="login","raw-font login initializes");CheckGlyphs(ui,"login");
            ui.UnityRuntimeEnabled=true;ui.ShowCharacters([],"font_fixture");await Frames();Check(Walk(ui).OfType<LineEdit>().Any(c=>c.Name=="CharacterName"&&c.GetThemeFont("font")is FontFile),"native creator uses an exact loaded FontFile");CheckGlyphs(ui,"creator");
            ui.ShowWorld();ui.UpdateWorld(new WorldSnapshot{SelfId=1,MapId=10001,Players=[new(){Id=1,MapId=10001,Name="原字体测试",Hp=10,MaxHp=10}]},0);ui.ToggleInventory();await Frames();Check(Walk(ui).OfType<SourcePrefabView>().Any(v=>v.SourcePath.EndsWith("RoleBagForm.prefab")),"retained bag initializes without font remaps");CheckGlyphs(ui,"HUD-and-bag");
            Check(!System.IO.Directory.Exists(ProjectSettings.GlobalizePath("res://.godot/imported")),"runtime did not import assets");
            GD.Print($"SOURCE_FONT_RAW_PROBE PASS checks={_checks} fonts={paths.Length} editor_import=false substitute_font=false TCP=false");GetTree().Quit();
        }
        catch(Exception e){GD.PushError("SOURCE_FONT_RAW_PROBE FAIL "+e);GetTree().Quit(1);}
    }
    private static IEnumerable<Node> Walk(Node node){yield return node;foreach(var c in node.GetChildren())foreach(var n in Walk(c))yield return n;}
    private static bool Supports(Font font,long codepoint)=>font.HasChar(codepoint)||font.Fallbacks.Any(f=>f.HasChar(codepoint));
    private void CheckGlyphs(Node root,string page)
    {
        var missing=new HashSet<string>();int glyphs=0;
        foreach(var control in Walk(root).OfType<Control>().Where(c=>c.IsVisibleInTree()))
        {
            string text=control is Label label?label.Text:control is LineEdit input?input.Text+input.PlaceholderText:"";if(text.Length==0)continue;var font=control.GetThemeFont("font");
            foreach(var rune in text.EnumerateRunes()){if(System.Text.Rune.IsWhiteSpace(rune)||System.Text.Rune.IsControl(rune))continue;glyphs++;if(!Supports(font,rune.Value))missing.Add(rune.ToString());}
        }
        Check(missing.Count==0,$"visible {page} glyph coverage count={glyphs} missing={string.Join(',',missing)}");
    }
    private void Check(bool okay,string message){if(!okay)throw new Exception(message);_checks++;GD.Print("SOURCE_FONT_RAW_CHECK "+message);}
    private async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
}

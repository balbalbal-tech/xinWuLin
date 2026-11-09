using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
using System.Text.Json;
public partial class Probe:Node
{
    private PanelContainer? basicAttackBar;
    private Button? basicAttackButton;
    private Label? basicAttackNotice;
    private void AttackSelectedBasicTarget()=>throw new Exception("layout probe must not trigger attack callback");
    public override async void _Ready()
    {
        try
        {
            var output=new List<object>();bool passed=true;
            async Task Measure(int width,string kind,string text,Theme theme)
            {
                basicAttackNotice!.Text=text;
                for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                Rect2 panel=basicAttackBar!.GetGlobalRect(),label=basicAttackNotice.GetGlobalRect();
                Vector2 viewport=GetViewport().GetVisibleRect().Size;
                bool inside=panel.Position.X>=0&&panel.End.X<=viewport.X&&panel.Position.Y>=0&&panel.End.Y<=viewport.Y;
                bool complete=panel.Encloses(label)&&basicAttackNotice.Text==text&&basicAttackNotice.GetVisibleLineCount()==basicAttackNotice.GetLineCount();
                passed&=inside&&complete;
                output.Add(new{width,kind,text,viewport=new[]{viewport.X,viewport.Y},panel=new[]{panel.Position.X,panel.Position.Y,panel.Size.X,panel.Size.Y},notice=new[]{label.Position.X,label.Position.Y,label.Size.X,label.Size.Y},insideViewport=inside,completeLabel=complete,lineCount=basicAttackNotice.GetLineCount(),visibleLineCount=basicAttackNotice.GetVisibleLineCount(),fontSha=theme.DefaultFont.GetMeta("source_font_sha256").AsString(),fontSize=theme.DefaultFontSize});
            }
            string small=NewConfiguredBasicAttackTargetText.Format(new(17,1,"a",1,65,100));
            string longest=NewConfiguredBasicAttackTargetText.Format(new(uint.MaxValue,1,"a",1,int.MaxValue,int.MaxValue));
            foreach(int width in new[]{1280,640,360})
            {
                GetTree().Root.Size=new Vector2I(width,720);
                foreach(var item in new[]{("baseline","当前目标 17"),("published_small",small),("published_long",longest),("cleared","先点击怪物选择并攻击")})
                {
                    var canvas=new CanvasLayer();AddChild(canvas);
                    var theme=Ui.MakeTheme();CreateBasicAttackBar(canvas,theme);basicAttackBar!.Visible=true;
                    await Measure(width,item.Item1,item.Item2,theme);
                    RemoveChild(canvas);canvas.QueueFree();
                    await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                }
            }
            var reusedCanvas=new CanvasLayer();AddChild(reusedCanvas);
            var reusedTheme=Ui.MakeTheme();CreateBasicAttackBar(reusedCanvas,reusedTheme);basicAttackBar!.Visible=true;
            foreach(var item in new[]{("same_control_long",longest),("same_control_short",small),("same_control_cleared","先点击怪物选择并攻击")})await Measure(360,item.Item1,item.Item2,reusedTheme);
            RemoveChild(reusedCanvas);reusedCanvas.QueueFree();
            GD.Print(JsonSerializer.Serialize(new{kind="actual_theme_and_extracted_production_method_layout_only",passed,notMainOrHost=true,attackCallbackTriggered=false,measurements=output}));
            GetTree().Quit(passed?0:2);
        }
        catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
    }
}

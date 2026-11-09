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
            var output=new List<object>();
            foreach(int width in new[]{1280,640,360})
            {
                GetTree().Root.Size=new Vector2I(width,720);
                foreach(var item in new[]{("baseline","当前目标 17"),("published_small",NewConfiguredBasicAttackTargetText.Format(new(17,1,"a",1,65,100))),("published_long",NewConfiguredBasicAttackTargetText.Format(new(uint.MaxValue,1,"a",1,int.MaxValue,int.MaxValue))),("cleared","先点击怪物选择并攻击")})
                {
                    var canvas=new CanvasLayer();AddChild(canvas);
                    var theme=Ui.MakeTheme();CreateBasicAttackBar(canvas,theme);
                    basicAttackBar!.Visible=true;basicAttackNotice!.Text=item.Item2;
                    for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                    Rect2 panel=basicAttackBar.GetGlobalRect(),label=basicAttackNotice.GetGlobalRect();
                    Vector2 viewport=GetViewport().GetVisibleRect().Size;
                    output.Add(new{width,kind=item.Item1,text=item.Item2,viewport=new[]{viewport.X,viewport.Y},panel=new[]{panel.Position.X,panel.Position.Y,panel.Size.X,panel.Size.Y},notice=new[]{label.Position.X,label.Position.Y,label.Size.X,label.Size.Y},insideViewport=panel.Position.X>=0&&panel.End.X<=viewport.X&&panel.Position.Y>=0&&panel.End.Y<=viewport.Y,fontSha=theme.DefaultFont.GetMeta("source_font_sha256").AsString(),fontSize=theme.DefaultFontSize});
                    RemoveChild(canvas);canvas.QueueFree();
                    await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                }
            }
            GD.Print(JsonSerializer.Serialize(new{kind="actual_theme_and_extracted_production_method_layout_only",notMainOrHost=true,attackCallbackTriggered=false,measurements=output}));
            GetTree().Quit(0);
        }
        catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
    }
}

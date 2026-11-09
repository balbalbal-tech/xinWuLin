using Godot;
using Jianxia2.Client.UI;
public partial class Probe : Node
{
 public override void _Ready()
 {
  try {
   int checks=0,pressed=0;void Check(bool ok){checks++;if(!ok)throw new Exception($"check {checks}");}
   var c=new WorldMapCatalog("test",new[]{new WorldMapCatalogMap(1,"here"),new WorldMapCatalogMap(2,"target")},
    new[]{new WorldMapCatalogPortal("far",1,1,"far",90,0,2),new WorldMapCatalogPortal("near",1,2,"near",10,0,2)},Array.Empty<WorldMapCatalogNpc>());
   var state=new WorldMapWindowState();state.SetCatalog(c);state.SetLocation(1,0,0,1);state.Open();
   long generation=state.ViewGeneration,rows=1,captured=rows;
   var b=WorldMapRouteButton.Create("target",()=>pressed++,new(214,40));AddChild(b);b.TooltipText="base";
   b.RouteTooltip=()=>state.IsOpen&&state.ViewGeneration==generation&&rows==captured&&ReferenceEquals(c,state.Catalog)
    ? b.TooltipText+"\n"+c.DescribePortalRoute(state.CurrentMapId,2,true,null,state.X,state.Z):b.TooltipText;
   Check(b.GetTooltip().Contains("首段入口：near"));
   state.SetLocation(1,100,0,1);Check(b.GetTooltip().Contains("首段入口：far"));
   Check(state.ViewGeneration==generation);Check(b.Text=="target"&&b.CustomMinimumSize==new Vector2(214,40));
   state.SetLocation(1,double.NaN,0,1);Check(!b.GetTooltip().Contains("直线更近"));
   rows++;Check(b.GetTooltip()=="base");rows=captured;
   state.Close();Check(b.GetTooltip()=="base");state.Open();Check(b.GetTooltip()=="base");
   Check(pressed==0);b.RouteTooltip=null;Check(b.GetTooltip()=="base");
   b.EmitSignal(BaseButton.SignalName.Pressed);Check(pressed==1);
   GD.Print($"PASS {checks} real Godot tooltip checks; no movement/network or visual acceptance");GetTree().Quit(0);
  } catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
}

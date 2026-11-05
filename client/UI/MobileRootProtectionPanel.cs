using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

// Explicit NEW plain status text. No borrowed icon claims or interactive hit
// area, cast handler, HUD authority, shield calculation or local absorption.
internal partial class MobileRootProtectionPanel:Control
{
 internal Func<bool> Current=()=>false;
 private Label title=null!,rows=null!,note=null!;
 internal MobileRootProtectionPanel()
 {
  Name="NewRootProtectionStatus";MouseFilter=MouseFilterEnum.Ignore;FocusMode=FocusModeEnum.None;ZIndex=100;
 }
 public override void _Ready()
 {
  title=Ui.Label("NEW护体 · 服务器上次确认",18,Ui.Gold);
  rows=Ui.Label("",18,Colors.White);note=Ui.Label("倒计时仅预测；到零不改变服务器结算",15,Ui.Muted);
  foreach(var label in new[]{title,rows,note})
  {label.MouseFilter=MouseFilterEnum.Ignore;label.AddThemeColorOverride("font_outline_color",Colors.Black);label.AddThemeConstantOverride("outline_size",2);AddChild(label);}
  title.Position=Vector2.Zero;rows.Position=new(0,24);note.Position=new(0,76);Hide();
 }
 internal void Present(MobileRootProtectionSnapshot state)
 {
  if(rows is null)return;
  var text=new List<string>();
  if(state.Jinzhong is{DisplaySkillId:11043,EstimatedRemainingMs:>0 and<=10000,LastConfirmedPool:null} j)
   text.Add("金钟罩 · NEW减伤20% · 约"+Seconds(j.EstimatedRemainingMs)+"秒");
  if(state.Wuxiang is{DisplaySkillId:11057,EstimatedRemainingMs:>0 and<=30000,LastConfirmedPool:>0 and<=1030} w)
   text.Add("无相 · 上次确认余量"+w.LastConfirmedPool+" · 约"+Seconds(w.EstimatedRemainingMs)+"秒");
  rows.Text=string.Join("\n",text);note.Position=new(0,24+text.Count*26);
  Refresh();
 }
 private static string Seconds(long ms)=>Math.Ceiling(ms/1000d).ToString(System.Globalization.CultureInfo.InvariantCulture);
 private void Refresh()
 {
  var viewport=GetViewportRect().Size;
  bool show=Current()&&rows is not null&&rows.Text.Length>0&&viewport.X>=500&&viewport.Y>=500;
  Visible=show;if(!show)return;
  Position=new(24,264);Size=new(Math.Min(440,viewport.X-48),102);
 }
 public override void _Process(double delta)=>Refresh();
 public override void _ExitTree(){Current=()=>false;}
}

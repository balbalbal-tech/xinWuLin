using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;
public partial class NewConfiguredSourceHudView
{
 private Control targetRoot=null!,targetPanel=null!;
 private Label targetName=null!,targetHpText=null!;
 private SourcePrefabImage targetHpFill=null!;
 private Label targetMotion=null!;
 private void ConfigureTargetHud()
 {
  const string path="$OtherPlayerHead?/$SecondHeadIcon";
  targetRoot=source.Object("$OtherPlayerHead?")??throw new InvalidDataException("source_target_hud_root_missing");
  targetPanel=SourcePrefabView.ChildNamed(targetRoot,"$SecondHeadIcon")??throw new InvalidDataException("source_target_hud_panel_missing");
  targetName=source.At<Label>(path+"/Name")??throw new InvalidDataException("source_target_name_missing");
  targetHpText=source.At<Label>(path+"/Hp/HPLabel")??throw new InvalidDataException("source_target_hp_label_missing");
  targetHpFill=source.At<SourcePrefabImage>(path+"/Hp/fg")??throw new InvalidDataException("source_target_hp_fill_missing");
  // Original target art is retained, but player portrait/level/MP are not
  // properties supplied by this NEW monster-health protocol. Never show samples.
  foreach(string name in new[]{"Mp","HeadIcon","PlayerLevel","iconBtn"})SourcePrefabView.ChildNamed(targetPanel,name)?.Hide();
  SourcePrefabView.ChildNamed(targetRoot,"$BossHeadIcon")?.Hide();
  foreach(var c in SourcePrefabView.Descendants(targetRoot)){c.MouseFilter=MouseFilterEnum.Ignore;if(c is Button button)button.Disabled=true;}
  targetMotion=new Label{Name="ConfirmedTargetMotion",MouseFilter=MouseFilterEnum.Ignore,Visible=false};
  targetMotion.AddThemeConstantOverride("outline_size",3);targetMotion.AddThemeColorOverride("font_outline_color",Colors.Black);
  targetRoot.AddChild(targetMotion);
  targetRoot.MouseFilter=MouseFilterEnum.Ignore;targetPanel.MouseFilter=MouseFilterEnum.Ignore;
  SourcePrefabView.SetSourceText(targetName,"");SourcePrefabView.SetSourceText(targetHpText,"");targetHpFill.Fill=0;targetHpFill.QueueRedraw();targetRoot.Hide();
 }
 public void PresentTarget(NewTargetHudPresentation? value)
 {
  if(!Visible||value is null){targetRoot.Hide();SourcePrefabView.SetSourceText(targetName,"");SourcePrefabView.SetSourceText(targetHpText,"");targetHpFill.Fill=0;targetHpFill.QueueRedraw();targetPanel.TooltipText="";targetMotion.Text="";targetMotion.Hide();return;}
  targetRoot.Show();targetPanel.Show();SourcePrefabView.SetSourceText(targetName,value.Name);SourcePrefabView.SetSourceText(targetHpText,$"{value.Hp}/{value.MaxHp}");
  targetHpFill.Fill=(float)value.Hp/value.MaxHp;targetHpFill.QueueRedraw();
  targetPanel.TooltipText=value.AwaitingConfirmation?"上次服务器完整确认生命值；正在等待当前战斗确认。":"当前生命的服务器完整确认生命值。";
  targetMotion.Text=value.ConfirmedMotion is{} motion?motion+"（只读）\n不判定追击、攻击目标或施放权限":"";
  targetMotion.Position=targetPanel.Position+new Vector2(0,targetPanel.Size.Y+2);
  targetMotion.Visible=value.ConfirmedMotion is not null;
 }
}

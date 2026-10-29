using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;
public partial class NewConfiguredSourceHudView
{
 private Control targetRoot=null!,targetPanel=null!;
 private Label targetName=null!,targetHpText=null!;
 private SourcePrefabImage targetHpFill=null!;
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
  targetRoot.MouseFilter=MouseFilterEnum.Ignore;targetPanel.MouseFilter=MouseFilterEnum.Ignore;
  SourcePrefabView.SetSourceText(targetName,"");SourcePrefabView.SetSourceText(targetHpText,"");targetHpFill.Fill=0;targetHpFill.QueueRedraw();targetRoot.Hide();
 }
 public void PresentTarget(NewTargetHudPresentation? value)
 {
  if(!Visible||value is null){targetRoot.Hide();SourcePrefabView.SetSourceText(targetName,"");SourcePrefabView.SetSourceText(targetHpText,"");targetHpFill.Fill=0;targetHpFill.QueueRedraw();return;}
  targetRoot.Show();targetPanel.Show();SourcePrefabView.SetSourceText(targetName,value.Name);SourcePrefabView.SetSourceText(targetHpText,$"{value.Hp}/{value.MaxHp}");
  targetHpFill.Fill=(float)value.Hp/value.MaxHp;targetHpFill.QueueRedraw();
  targetPanel.TooltipText=value.AwaitingConfirmation?"上次服务器完整确认生命值；正在等待当前战斗确认。":"当前生命的服务器完整确认生命值。";
 }
}

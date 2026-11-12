using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

// NEW bounded task modal. Source dialogue text is admitted by the strict reply
// codec; presentation never evaluates eligibility, moves, submits or awards XP.
internal sealed partial class NewDefault1267View:Control
{
 NewDefault1267ClientState state=null!;Action<string> action=null!;Action close=null!;
 PanelContainer panel=null!;Label body=null!;Button confirm=null!,dismiss=null!;string next="";
 internal void Configure(NewDefault1267ClientState state,Action<string> action,Action close)
 {this.state=state;this.action=action;this.close=close;ZIndex=4000;Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;Visible=false;
  panel=new(){Theme=Ui.MakeTheme(),MouseFilter=MouseFilterEnum.Stop};AddChild(panel);panel.SetAnchorsAndOffsetsPreset(LayoutPreset.Center);panel.Position=new(-320,-200);panel.Size=new(640,400);
  var box=new VBoxContainer();panel.AddChild(box);body=new(){AutowrapMode=TextServer.AutowrapMode.WordSmart,CustomMinimumSize=new(600,300),SizeFlagsVertical=SizeFlags.ExpandFill};box.AddChild(body);
  confirm=new(){Text="核验"};dismiss=new(){Text="关闭"};box.AddChild(confirm);box.AddChild(dismiss);
  confirm.Pressed+=()=>{if(Visible&&state.CanAct&&next.Length>0){confirm.Disabled=true;action(next);}};dismiss.Pressed+=()=>close();
 }
 internal void Refresh()
 {
  Visible=state.IsOpen;MouseFilter=Visible?MouseFilterEnum.Stop:MouseFilterEnum.Ignore;if(!Visible)return;
  var r=state.Display;next="";
  if(r is null)body.Text="1267 · 等待服务端核验。";
  else
  {
   body.Text=$"NEW 任务1267 · {r.Phase} · 累计经验 {r.TotalExperience}\n";
   if(r.Page is{} page){body.Text+=$"来源对白 {page.Index+1}/4\n四页共用10秒核验窗口，确认本页不会续期；超时请重新点击NPC核验。\nNpcName / PlayerName 保留来源占位符。\n\n{SourcePrefabView.PlainSourceText(page.Text,"NpcName","PlayerName")}";next="Acknowledge";}
   else if(r.Status=="Capability"){body.Text+="四页确认不等于接取。接取/提交需下方显式确认。\nNEW临时规则：完成后确定性650经验一次，不代表原版概率。";next=r.Phase=="Ready"?"ExecuteSubmit":"ExecuteAccept";}
   else if(r.Status=="Snapshot"){next=r.Phase=="NotAccepted"?"BeginAccept":r.Phase=="Ready"?"BeginSubmit":"";body.Text+="到访原landmark8（地图1）后，回到来源核验NPC显式提交。不会自动寻路、提交或重试。";}
   else body.Text+=r.Code;
  }
  next=state.AvailableAction;
  confirm.Text=next switch{"Acknowledge"=>"确认本页","BeginAccept"=>"阅读接取对白","BeginSubmit"=>"核验提交","ExecuteAccept"=>"确认接取","ExecuteSubmit"=>"确认提交",""=>"等待服务端",_=>"核验"};confirm.Disabled=!state.CanAct||next.Length==0;
 }
 public override void _Notification(int what){if(what==NotificationApplicationFocusOut&&Visible)close();}
}

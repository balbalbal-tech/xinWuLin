using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

// NEW bounded task modal. Source dialogue text is admitted by the strict reply
// codec; presentation never evaluates eligibility, moves, submits or awards XP.
internal sealed partial class NewDefault1267View:Control
{
 NewDefault1267ClientState state=null!;Action<string> action=null!;Action close=null!;
 PanelContainer panel=null!;ScrollContainer reading=null!;Label body=null!;
 object? shownReply;bool shownWaiting,hadPresentation;Button confirm=null!,dismiss=null!;string next="";
 internal void Configure(NewDefault1267ClientState state,Action<string> action,Action close)
 {this.state=state;this.action=action;this.close=close;ZIndex=4000;Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;Visible=false;
  panel=new(){Theme=Ui.MakeTheme(),MouseFilter=MouseFilterEnum.Stop};AddChild(panel);panel.SetAnchorsPreset(LayoutPreset.Center);
  var box=new VBoxContainer();panel.AddChild(box);
  reading=new ScrollContainer{HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled,SizeFlagsVertical=SizeFlags.ExpandFill};box.AddChild(reading);
  body=new(){AutowrapMode=TextServer.AutowrapMode.WordSmart,CustomMinimumSize=new(0,300),SizeFlagsHorizontal=SizeFlags.ExpandFill,SizeFlagsVertical=SizeFlags.ExpandFill};reading.AddChild(body);
  confirm=new(){Text="核验"};dismiss=new(){Text="关闭"};box.AddChild(confirm);box.AddChild(dismiss);
  confirm.Pressed+=()=>{if(Visible&&state.CanAct&&next.Length>0){confirm.Disabled=true;action(next);}};dismiss.Pressed+=()=>close();
  Resized+=LayoutPanel;LayoutPanel();
 }
 private void LayoutPanel()
 {
  // Offsets are relative to the center anchors, unlike Control.Position.
  // Keep the text/font and buttons intact; only the reading area scrolls on short viewports.
  float width=Mathf.Min(640,Mathf.Max(0,Size.X-12)),height=Mathf.Min(400,Mathf.Max(0,Size.Y-12));
  panel.OffsetLeft=-width/2;panel.OffsetRight=width/2;panel.OffsetTop=-height/2;panel.OffsetBottom=height/2;
 }
 internal void Refresh()
 {
  Visible=state.IsOpen;MouseFilter=Visible?MouseFilterEnum.Stop:MouseFilterEnum.Ignore;if(!Visible){hadPresentation=false;shownReply=null;return;}
  var r=state.Display;bool committed=r?.Status=="Committed"&&r.PersistenceAcknowledged&&state.Pending is null&&!state.OutcomeUnknown&&(r.Phase is "Active" or "Completed");next="";long localSeconds=(state.LocalRemainingMilliseconds+999)/1000;
  // Display is replaced only by an admitted reply; countdown refreshes retain it.
  // Never use body.Text as identity: it contains the changing local countdown.
  bool waiting=r is null||(state.IsReading&&state.Pending?.Request.Operation=="BeginAccept");
  bool resetReading=!hadPresentation||!ReferenceEquals(shownReply,r)||shownWaiting!=waiting;
  shownReply=r;shownWaiting=waiting;hadPresentation=true;
  if(r is null||waiting)body.Text=state.IsReading?$"1267 · 等待来源对白，等待也计入120秒。本地剩余上界约{localSeconds}秒。":"1267 · 等待服务端核验。";
  else
  {
   body.Text=$"NEW 任务1267 · {r.Phase} · 累计经验 {r.TotalExperience}\n";
   if(r.Page is{} page){body.Text+=$"来源对白 {page.Index+1}/4\nNEW：从发起阅读起四页共用120秒，翻页和重开不续期。\n本地阅读剩余上界约{localSeconds}秒，非服务器倒计时；旧服务器可能更早拒绝。\n第4页确认后还需单独确认接取；超时仅重新核验，不自动重发。\nNpcName / PlayerName 保留来源占位符。\n\n{SourcePrefabView.PlainSourceText(page.Text,"NpcName","PlayerName")}";next="Acknowledge";}
   else if(r.Status=="Capability"){body.Text+=$"四页确认不等于接取。接取/提交需下方显式确认。\n本地确认剩余上界约{localSeconds}秒，最长10秒，不能续期。\nNEW临时规则：完成后确定性650经验一次，不代表原版概率。";next=r.Phase=="Ready"?"ExecuteSubmit":"ExecuteAccept";}
   else if(r.Status=="Snapshot")
   {
    body.Text+=r.Phase switch
    {
     "NotAccepted"=>state.AvailableAction=="BeginAccept"?"当前状态：未接取。请先阅读四页来源对白，再显式确认接取。目标：来源landmark8（地图1）。":"当前状态：未接取。请到来源发布NPC阅读对白并显式确认接取。目标：来源landmark8（地图1）。",
     "Active"=>"当前状态：进行中。目标：前往来源landmark8（地图1）；到访记录以服务端核验为准，之后返回来源核验NPC。",
     "Ready"=>state.AvailableAction=="BeginSubmit"?"当前状态：到访已记录，尚未提交。请点击核验提交，再显式确认；到访不代表奖励已发放。":"当前状态：到访已记录，尚未提交。请返回来源核验NPC核验并显式确认提交；到访不代表奖励已发放。",
     "Completed"=>"当前状态：服务端记录已完成。无需再次提交；本次查看不会发放奖励。累计经验仅为上方服务端回复数值。",
     _=>"当前任务状态无法显示，请重新核验。"
    };
    body.Text+="\n这是本次NPC核验快照，不是完整任务历史；不会自动寻路、提交或重试。";
   }
   else if(committed)body.Text+=r.Phase=="Active"?"已接取。请前往来源landmark8（地图1），到访后返回核验NPC显式提交。":"已提交。服务器已确认任务完成；累计经验以上方回复为准。";
   else body.Text+=r.Code;
  }
  if(state.Pending is{} pending)body.Text+=pending.Mutation?"\n写入请求在途；关闭不取消、不回滚。结果未知时只读核对，不能自动重试。":"\n核验请求在途；关闭不取消该请求，待它消解后才能重新核验。";
  if(resetReading)reading.ScrollVertical=0;
  next=state.AvailableAction;
  string? snapshotLabel=r?.Status=="Snapshot"&&state.Pending is null&&!state.OutcomeUnknown&&next.Length==0?r.Phase switch{"NotAccepted"=>"前往发布NPC","Active"=>"进行中","Ready"=>"前往核验NPC","Completed"=>"已完成",_=>null}:null;
  confirm.Text=snapshotLabel??(committed?(r!.Phase=="Active"?"已接取":"已提交"):next switch{"Acknowledge"=>"确认本页","BeginAccept"=>"阅读接取对白","BeginSubmit"=>"核验提交","ExecuteAccept"=>"确认接取","ExecuteSubmit"=>"确认提交",""=>"等待服务端",_=>"核验"});confirm.Disabled=!state.CanAct||next.Length==0||(r?.Status is "Page" or "Capability")&&state.LocalRemainingMilliseconds==0;
 }
 public override void _Notification(int what){if(what==NotificationApplicationFocusOut&&Visible)close();}
}

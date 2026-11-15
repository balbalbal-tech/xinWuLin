using Godot;
namespace Jianxia2.Client.UI;

// NEW session-local text UI. No markup, gameplay notices or old world chat APIs.
public partial class GameUi
{
 public event Action<long>? OrdinaryMapChatOpenRequested, OrdinaryMapChatClosed;
 public event Action<long,string>? OrdinaryMapChatSubmitRequested;
 private long _mapChatToken,_mapChatRender,_mapChatUpdate;
 private bool _mapChatReady,_mapChatBusy;
 private Button? _mapChatEntry,_mapChatSend;
 private Control? _mapChatOverlay;
 private Label? _mapChatHistory,_mapChatStatus;
 private LineEdit? _mapChatEdit;
 private readonly List<Action> _mapChatUnbind=[];
 private string _mapChatHistoryText="",_mapChatNotice="";
 public bool OrdinaryMapChatOpen=>ChatLive(_mapChatOverlay)&&_mapChatOverlay!.IsVisibleInTree();
 private static bool ChatLive(GodotObject? value)=>value is Node n&&GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion();
 public void ResetOrdinaryMapChat()
 {
  _mapChatToken=0;++_mapChatRender;++_mapChatUpdate;_mapChatReady=_mapChatBusy=false;
  var entry=_mapChatEntry;_mapChatEntry=null;_mapChatHistoryText=_mapChatNotice="";RetireMapChatPanel();
  if(ChatLive(entry))entry!.QueueFree();
 }
 private void RetireMapChatPanel()
 {
  ++_mapChatRender;var old=_mapChatOverlay;var unbind=_mapChatUnbind.ToArray();_mapChatUnbind.Clear();
  _mapChatOverlay=null;_mapChatEdit=null;_mapChatSend=null;_mapChatHistory=null;_mapChatStatus=null;
  foreach(var action in unbind)action();if(ChatLive(old))old!.QueueFree();
 }
 public void BindOrdinaryMapChat(long token,bool ready,bool busy,string history,string notice)
 {
  if(Page!="adventure"||token<=0){ResetOrdinaryMapChat();return;}
  if(_mapChatToken!=token)
  {
   long expectedRender=_mapChatRender+2,expectedUpdate=_mapChatUpdate+1;
   ResetOrdinaryMapChat();
   if(_mapChatToken!=0||_mapChatRender!=expectedRender||_mapChatUpdate!=expectedUpdate||Page!="adventure")return;
  }
  ++_mapChatUpdate;_mapChatToken=token;_mapChatReady=ready;_mapChatBusy=busy;_mapChatHistoryText=history;_mapChatNotice=notice;
  if(!ChatLive(_mapChatEntry)&&!WantedEnvelopeProbeOnly)
  {
   var entry=new Button{Text="同图聊天 NEW",MouseFilter=MouseFilterEnum.Stop};
   Ui.Anchor(entry,LayoutPreset.BottomRight,new(-354,-156),new(130,32));
   entry.Pressed+=()=>{if(_mapChatToken==token&&ReferenceEquals(entry,_mapChatEntry)&&ChatLive(entry)&&entry.IsVisibleInTree()&&!entry.Disabled)OrdinaryMapChatOpenRequested?.Invoke(token);};
   _mapChatEntry=entry;AddChild(entry);
   if(_mapChatToken!=token||!ReferenceEquals(entry,_mapChatEntry)||!ChatLive(entry))return;
  }
  RefreshMapChatControls();
 }
 public void ShowOrdinaryMapChat(long token)
 {
  if(token!=_mapChatToken||Page!="adventure"||!_mapChatReady||OrdinaryMapChatOpen||WantedEnvelopeProbeOnly)return;
  RetireMapChatPanel();long render=_mapChatRender;
  var overlay=new Control{MouseFilter=MouseFilterEnum.Stop};Ui.Fill(overlay);
  var shade=new ColorRect{Color=new(0,0,0,.75f),MouseFilter=MouseFilterEnum.Stop};Ui.Fill(shade);overlay.AddChild(shade);
  var box=new VBoxContainer{MouseFilter=MouseFilterEnum.Stop};Ui.Anchor(box,LayoutPreset.Center,new(-280,-200),new(560,400));overlay.AddChild(box);
  box.AddChild(new Label{Text="NEW 同图文字聊天 · 不保存历史"});
  var scroll=new ScrollContainer{CustomMinimumSize=new(550,240),SizeFlagsVertical=SizeFlags.ExpandFill};box.AddChild(scroll);
  var history=new Label{Text=_mapChatReady?_mapChatHistoryText:"",AutowrapMode=TextServer.AutowrapMode.WordSmart,SizeFlagsHorizontal=SizeFlags.ExpandFill};scroll.AddChild(history);
  var status=new Label{Text=_mapChatNotice,AutowrapMode=TextServer.AutowrapMode.WordSmart};box.AddChild(status);
  var edit=new LineEdit{PlaceholderText="纯文本，最多160个字符；Enter或按钮显式发送",MaxLength=320};box.AddChild(edit);
  var row=new HBoxContainer();box.AddChild(row);var send=new Button{Text="发送",Disabled=_mapChatBusy||!_mapChatReady};var close=new Button{Text="关闭（不撤回已发送）"};row.AddChild(send);row.AddChild(close);
  bool Current()=>token==_mapChatToken&&render==_mapChatRender&&ReferenceEquals(overlay,_mapChatOverlay)&&ChatLive(overlay)&&ChatLive(edit)&&Page=="adventure";
  void Submit(){if(Current()&&_mapChatReady&&!_mapChatBusy&&!edit.HasImeText())OrdinaryMapChatSubmitRequested?.Invoke(token,edit.Text);}
  Action clicked=Submit;LineEdit.TextSubmittedEventHandler submitted=_=>Submit();Action closed=()=>{if(Current())CloseOrdinaryMapChat();};
  send.Pressed+=clicked;edit.TextSubmitted+=submitted;close.Pressed+=closed;
  if(token!=_mapChatToken||render!=_mapChatRender||Page!="adventure"){overlay.QueueFree();return;}
  _mapChatOverlay=overlay;_mapChatEdit=edit;_mapChatSend=send;_mapChatHistory=history;_mapChatStatus=status;
  _mapChatUnbind.Add(()=>{if(ChatLive(send))send.Pressed-=clicked;if(ChatLive(edit))edit.TextSubmitted-=submitted;if(ChatLive(close))close.Pressed-=closed;});
  AddChild(overlay);if(!Current())return;edit.GrabFocus();
 }
 public void CloseOrdinaryMapChat()
 {if(!OrdinaryMapChatOpen)return;long token=_mapChatToken;RetireMapChatPanel();OrdinaryMapChatClosed?.Invoke(token);}
 public void ClearOrdinaryMapChatDraft(long token)
 {if(token==_mapChatToken&&ChatLive(_mapChatEdit))_mapChatEdit!.Text="";}
 private void RefreshMapChatControls()
 {
  long token=_mapChatToken,render=_mapChatRender,update=_mapChatUpdate;var panel=_mapChatOverlay;var entry=_mapChatEntry;var edit=_mapChatEdit;var send=_mapChatSend;var history=_mapChatHistory;var status=_mapChatStatus;
  bool Current()=>update==_mapChatUpdate&&token==_mapChatToken&&render==_mapChatRender&&ReferenceEquals(panel,_mapChatOverlay)&&Page=="adventure";
  if(ChatLive(entry)){entry!.Disabled=!_mapChatReady;if(!Current())return;}
  if(!ChatLive(panel))return;
  if(ChatLive(send)){send!.Disabled=!_mapChatReady||_mapChatBusy;if(!Current())return;}
  if(ChatLive(edit)){edit!.Editable=_mapChatReady&&!_mapChatBusy;if(!Current())return;}
  if(ChatLive(history)){history!.Text=_mapChatReady?_mapChatHistoryText:"";if(!Current())return;}
  if(ChatLive(status))status!.Text=_mapChatReady?_mapChatNotice:"地图或会话待确认，暂不显示/发送聊天";
 }
}

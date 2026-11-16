using Godot;
namespace Jianxia2.Client.UI;
public sealed record EarlyGasPresentation(uint Character,int Generation,string Movement,int Map,long Revision,bool Busy,bool Unknown,bool CanRead,bool CanRecover,bool CanCheck,string Text);
public partial class GameUi
{
 public event Action<EarlyGasPresentation>? OrdinaryEarlyGasReadRequested,OrdinaryEarlyGasRecoverRequested,OrdinaryEarlyGasCheckRequested;
 public bool OrdinaryEarlyGasOpen=>_earlyGasPanel is{} p&&GodotObject.IsInstanceValid(p)&&!p.IsQueuedForDeletion()&&p.Visible;
 private EarlyGasPresentation? _earlyGasView;
 private Button? _earlyGasEntry;
 private VBoxContainer? _earlyGasPanel;
 private long _earlyGasEpoch,_earlyGasRender;
 public bool HandleOrdinaryEarlyGasInput(InputEvent input)
 {
  if(!OrdinaryEarlyGasOpen)return false;
  if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape})
  {
   var panel=_earlyGasPanel;++_earlyGasRender;_earlyGasPanel=null;
   if(panel is not null&&GodotObject.IsInstanceValid(panel)&&!panel.IsQueuedForDeletion())panel.QueueFree();
   return true;
  }
  return input is InputEventKey k&&(k.Keycode is Key.Key0 or Key.Key1 or Key.Key2 or Key.Key3 or Key.Key4 or Key.E);
 }
 public void ResetOrdinaryEarlyGas()
 {
  ClearOrdinaryDetail(OrdinaryDetailKind.EarlyGas);
  ++_earlyGasEpoch;++_earlyGasRender;_earlyGasView=null;
  var panel=_earlyGasPanel;var entry=_earlyGasEntry;_earlyGasPanel=null;_earlyGasEntry=null;
  if(panel is not null&&GodotObject.IsInstanceValid(panel)&&!panel.IsQueuedForDeletion())panel.QueueFree();
  if(entry is not null&&GodotObject.IsInstanceValid(entry)&&!entry.IsQueuedForDeletion())entry.QueueFree();
 }
 public void ShowOrdinaryEarlyGas(EarlyGasPresentation view)
 {
  if(Page!="adventure")return;
  if(_earlyGasView is{} before&&(before.Character!=view.Character||before.Generation!=view.Generation||before.Movement!=view.Movement||before.Map!=view.Map))
  {long expected=_earlyGasEpoch+1;ResetOrdinaryEarlyGas();if(_earlyGasEpoch!=expected||_earlyGasView is not null||Page!="adventure")return;}
  _earlyGasView=view;long epoch=_earlyGasEpoch;
  if(_earlyGasEntry is null)
  {
   var regions=_adventureHud?.Object("MainWindow")?.GetNodeOrNull<Control>("AdventureHudRegions");if(regions is null||!GodotObject.IsInstanceValid(regions)||regions.IsQueuedForDeletion())return;
   var entry=new Button{Name="OrdinaryEarlyGas",Text="NEW：一次早期调息",TooltipText="点击切换详情；切换面板不暂停、不结束训练会话。"};Ui.Anchor(entry,LayoutPreset.TopLeft,new Vector2(500,506),new Vector2(310,32));
   _earlyGasEntry=entry;regions.AddChild(entry);
   if(epoch!=_earlyGasEpoch||!ReferenceEquals(_earlyGasEntry,entry)||!ReferenceEquals(_earlyGasView,view))return;
   entry.Pressed+=()=>
   {
    if(epoch!=_earlyGasEpoch||!ReferenceEquals(_earlyGasEntry,entry)||!GodotObject.IsInstanceValid(entry)||entry.IsQueuedForDeletion()||!entry.IsVisibleInTree()||Page!="adventure"||_earlyGasView is not{} currentView)return;
    var chosen=SelectOrdinaryDetail(OrdinaryDetailKind.EarlyGas,currentView.Character,currentView.Generation,currentView.Movement,currentView.Map);
    if(chosen is null||epoch!=_earlyGasEpoch||!ReferenceEquals(currentView,_earlyGasView)||!ReferenceEquals(entry,_earlyGasEntry)||!OrdinaryDetailCurrent(chosen))return;
    RenderOrdinaryEarlyGas();
   };
  }
  if(_earlyGasPanel is not null)RenderOrdinaryEarlyGas();
 }
 private void RenderOrdinaryEarlyGas()
 {
  if(_earlyGasView is not{} view||_earlyGasEntry is not{} entry||!GodotObject.IsInstanceValid(entry)||entry.IsQueuedForDeletion()||Page!="adventure")return;
  if(!TryOrdinaryDetail(OrdinaryDetailKind.EarlyGas,view.Character,view.Generation,view.Movement,view.Map,out var selection))return;
  long epoch=_earlyGasEpoch,render=++_earlyGasRender;var old=_earlyGasPanel;_earlyGasPanel=null;
  if(old is not null&&GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())old.QueueFree();
  if(!OrdinaryDetailCurrent(selection)||epoch!=_earlyGasEpoch||render!=_earlyGasRender||!ReferenceEquals(view,_earlyGasView))return;
  var panel=new VBoxContainer{Name="OrdinaryEarlyGasPanel"};Ui.Anchor(panel,LayoutPreset.TopLeft,new Vector2(820,466),new Vector2(430,260));
  panel.AddChild(new Label{Text="切换面板不暂停、不结束任何会话。\nNEW一次早期调息：一生一次，气0→10。\n罗汉拳1级且尚未升级；最后完整施放后至少10服务器秒。\n不增加32次施放上限，不恢复HP/精力，不给奖励。\n调息不会暂停训练反击；需安全操作请先在训练面板暂停。\n"+view.Text,AutowrapMode=TextServer.AutowrapMode.WordSmart});
  bool Current()=>OrdinaryDetailCurrent(selection)&&epoch==_earlyGasEpoch&&render==_earlyGasRender&&ReferenceEquals(view,_earlyGasView)&&ReferenceEquals(panel,_earlyGasPanel)&&GodotObject.IsInstanceValid(panel)&&!panel.IsQueuedForDeletion()&&panel.IsInsideTree()&&panel.Visible&&Page=="adventure";
  void Add(string text,bool enabled,Action action)
  {
   var button=new Button{Text=text,Disabled=!enabled,FocusMode=Control.FocusModeEnum.All};panel.AddChild(button);
   button.Pressed+=()=>{if(!Current()||!GodotObject.IsInstanceValid(button)||button.IsQueuedForDeletion()||button.Disabled)return;action();};
  }
  Add("读取资格（不恢复）",view.CanRead,()=>OrdinaryEarlyGasReadRequested?.Invoke(view));
  Add("确认消耗唯一机会，恢复至10",view.CanRecover,()=>OrdinaryEarlyGasRecoverRequested?.Invoke(view));
  Add("核对原请求（不重发）",view.CanCheck,()=>OrdinaryEarlyGasCheckRequested?.Invoke(view));
  Add("收起（不取消已发送操作）",true,()=>{if(!Current())return;++_earlyGasRender;_earlyGasPanel=null;panel.QueueFree();});
  if(!OrdinaryDetailCurrent(selection)||epoch!=_earlyGasEpoch||render!=_earlyGasRender||!ReferenceEquals(view,_earlyGasView)){panel.QueueFree();return;}
  _earlyGasPanel=panel;entry.GetParent().AddChild(panel);
 }
}

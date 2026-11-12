using Godot;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.UI;

// Explicit NEW panel, not a restored source equipment form or a source NPC action.
public partial class NewTrainingEquipmentView:Control
{
 private Label body=null!;
 private PanelContainer panel=null!;
 private bool fitting;
 private Button read=null!,claim=null!,equip=null!,unequip=null!,confirm=null!,close=null!,returnInventory=null!;
 private long generation;
 private long focusedGeneration=long.MinValue;
 private long buttonGeneration=long.MinValue;
 private VBoxContainer box=null!,fixedBox=null!;
 private ScrollContainer contentScroll=null!;
 private const string CloseNotice="如已提交确认，关闭页面不会撤销该操作；结果未确认时请勿重复提交。";
 private Action? readAction,confirmAction,closeAction,returnInventoryAction;
 private Action<NewTrainingEquipmentAction>? prepareAction;
 public override void _Ready()
 {
  Ui.Fill(this);MouseFilter=MouseFilterEnum.Stop;ZIndex=(int)RenderingServer.CanvasItemZMax-1;ZAsRelative=false;
  var shade=new ColorRect{Color=new Color(0,0,0,.65f),MouseFilter=MouseFilterEnum.Stop};AddChild(shade);Ui.Fill(shade);
  panel=new PanelContainer{Name="NewTrainingEquipmentPanel",Theme=Ui.MakeTheme()};AddChild(panel);panel.SetAnchorsAndOffsetsPreset(LayoutPreset.TopLeft);panel.Size=new(560,460);
  fixedBox=new VBoxContainer();panel.AddChild(fixedBox);
  contentScroll=new ScrollContainer{Name="NewTrainingEquipmentScroll",FollowFocus=true,HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled,SizeFlagsVertical=SizeFlags.ExpandFill};fixedBox.AddChild(contentScroll);
  box=new VBoxContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill};contentScroll.AddChild(box);
  fixedBox.AddChild(new Label{Name="NewTrainingEquipmentCloseNotice",Text=CloseNotice,AutowrapMode=TextServer.AutowrapMode.WordSmart});
  box.AddChild(new Label{Text="NEW · 训练水火棍（单武器登记）",HorizontalAlignment=HorizontalAlignment.Center});
  body=new Label{Name="NewTrainingEquipmentBody",AutowrapMode=TextServer.AutowrapMode.WordSmart,CustomMinimumSize=new(0,260),MouseFilter=MouseFilterEnum.Ignore};box.AddChild(body);
  RebuildButtons();
  Resized+=FitPanel;panel.Resized+=FitPanel;FitPanel();Hide();
 }
 // A newer view owns new button instances. A held release and an already
 // captured callback from the retired view cannot adopt its fresh delegates.
 private void RebuildButtons()
 {
  foreach(var old in new[]{read,claim,equip,unequip,confirm,close,returnInventory})
   if(old is not null&&GodotObject.IsInstanceValid(old))
   {old.GetParent()?.RemoveChild(old);old.QueueFree();}
  long own=generation;
  Button Add(string name,string text,Action action){var b=new Button{Name=name,Text=text};(name=="NewTrainingEquipmentClose"?fixedBox:box).AddChild(b);b.Pressed+=()=>{if(own==generation&&GodotObject.IsInstanceValid(this)&&!IsQueuedForDeletion()&&IsVisibleInTree()&&GodotObject.IsInstanceValid(b)&&!b.IsQueuedForDeletion()&&!b.Disabled)action();};return b;}
  read=Add("NewTrainingEquipmentRead","重新读取（不领取）",()=>readAction?.Invoke());
  claim=Add("NewTrainingEquipmentClaim","核验一次领取水火棍",()=>prepareAction?.Invoke(NewTrainingEquipmentAction.Claim));
  equip=Add("NewTrainingEquipmentEquip","核验装备这一件（不增加物品）",()=>prepareAction?.Invoke(NewTrainingEquipmentAction.Equip));
  unequip=Add("NewTrainingEquipmentUnequip","核验卸下（总持有不变）",()=>prepareAction?.Invoke(NewTrainingEquipmentAction.Unequip));
  confirm=Add("NewTrainingEquipmentConfirm","确认本次操作",()=>confirmAction?.Invoke());
  close=Add("NewTrainingEquipmentClose","关闭",()=>closeAction?.Invoke());
  returnInventory=Add("NewTrainingEquipmentReturnInventory","返回只读背包（重新读取）",()=>returnInventoryAction?.Invoke());
  buttonGeneration=generation;contentScroll.ScrollVertical=0;
 }
 // Keep authored fonts and hit targets unscaled. Overflow is reachable by
 // scrolling; the close warning and Close action remain outside that scroll.
 private void FitPanel()
 {
  if(fitting||panel is null||!GodotObject.IsInstanceValid(panel)||!IsInsideTree()||Size.X<=0||Size.Y<=0)return;
  fitting=true;
  try
  {
   panel.Scale=Vector2.One;
   panel.Size=new(Mathf.Min(640,Mathf.Max(0,Size.X-12)),Mathf.Min(500,Mathf.Max(0,Size.Y-12)));
   panel.Position=(Size-panel.Size)*.5f;
  }
  finally{fitting=false;}
 }
 public void Present(bool visible,long viewGeneration,string status,NewTrainingEquipmentSnapshot? snapshot,bool canRead,bool canClaim,bool canEquip,bool canUnequip,bool canConfirm,NewTrainingEquipmentAction pendingAction,Action refresh,Action<NewTrainingEquipmentAction> prepare,Action confirmCallback,Action closeCallback,bool canReturnToInventory=false,Action? returnToInventory=null)
 {
  bool newGeneration=generation!=viewGeneration;
  generation=viewGeneration;Visible=visible;if(!visible){readAction=null;prepareAction=null;confirmAction=null;closeAction=null;returnInventoryAction=null;return;}
  if(buttonGeneration!=generation)RebuildButtons();
  long own=generation;
  readAction=()=>{if(own==generation)refresh();};prepareAction=a=>{if(own==generation)prepare(a);};confirmAction=()=>{if(own==generation)confirmCallback();};closeAction=()=>{if(own==generation)closeCallback();};returnInventoryAction=()=>{if(own==generation)returnToInventory?.Invoke();};
  body.Text=NewTrainingEquipmentProtocol.Notice+"\n总持有包括已装备的同一件物品；卸下不会新增物品。\n"+
   (snapshot is null?"状态未确认，不允许领取或装备。":$"水火棍（1009） · 总持有 {snapshot.OwnedQuantity}\n武器登记：{(snapshot.Equipped?"已装备（同一件，占用1）":"未装备")}\n一次训练领取：{(snapshot.Claimed?"已领取，不可重复":"未领取")}\n服务端确认攻击输入：{(snapshot.SourceWeaponMinimum==snapshot.SourceWeaponMaximum?$"固定输入 {snapshot.SourceWeaponMinimum}":$"{snapshot.SourceWeaponMinimum} 至 {snapshot.SourceWeaponMaximum}（上端不含）")}\n攻击输入不等于最终伤害，命中与伤害由服务端计算。\n服务端确认存档版本 {snapshot.StoreRevision}")+"\n\n"+status;
  // NEW keyboard policy: only a currently focused, enabled action that this
  // update disables may transfer focus. Never adopt an unrelated null focus.
  var actions=new[]{read,claim,equip,unequip,confirm,returnInventory};
  Button? disablingFocus=IsInsideTree()?GetViewport().GuiGetFocusOwner() as Button:null;
  if(disablingFocus is null||!Array.Exists(actions,b=>ReferenceEquals(b,disablingFocus))||
   !GodotObject.IsInstanceValid(disablingFocus)||disablingFocus.IsQueuedForDeletion()||
   !IsAncestorOf(disablingFocus)||disablingFocus.Disabled)disablingFocus=null;
  read.Disabled=!canRead;claim.Disabled=!canClaim;equip.Disabled=!canEquip;unequip.Disabled=!canUnequip;confirm.Disabled=!canConfirm;returnInventory.Disabled=!canReturnToInventory||returnToInventory is null;
  foreach(var action in actions)action.FocusMode=action.Disabled?FocusModeEnum.None:FocusModeEnum.All;
  close.FocusMode=FocusModeEnum.All;
  // Setters/signals may synchronously change focus. Re-read, do not steal it.
  if(disablingFocus is not null&&GodotObject.IsInstanceValid(disablingFocus)&&!disablingFocus.IsQueuedForDeletion()&&
   disablingFocus.Disabled&&IsAncestorOf(disablingFocus)&&generation==own&&buttonGeneration==own&&
   GodotObject.IsInstanceValid(this)&&!IsQueuedForDeletion()&&IsInsideTree()&&IsVisibleInTree())
  {
   if(ReferenceEquals(GetViewport().GuiGetFocusOwner(),disablingFocus))disablingFocus.ReleaseFocus();
   if(generation==own&&buttonGeneration==own&&GodotObject.IsInstanceValid(this)&&!IsQueuedForDeletion()&&IsInsideTree()&&IsVisibleInTree()&&
    GetViewport().GuiGetFocusOwner() is null&&GodotObject.IsInstanceValid(close)&&!close.IsQueuedForDeletion()&&
    IsAncestorOf(close)&&close.IsInsideTree()&&close.IsVisibleInTree()&&!close.Disabled&&close.GetFocusModeWithOverride()==FocusModeEnum.All)
    close.GrabFocus();
  }
  confirm.Text="确认"+(pendingAction switch{NewTrainingEquipmentAction.Claim=>"领取一件水火棍",NewTrainingEquipmentAction.Equip=>"装备这一件",NewTrainingEquipmentAction.Unequip=>"卸下这一件",_=>"本次操作"});
  FitPanel();
  // Explicit NEW keyboard default: safe Close only, synchronously, once per
  // successfully focused generation. No deferred work can steal a later page.
  if(focusedGeneration!=generation&&GodotObject.IsInstanceValid(this)&&!IsQueuedForDeletion()&&IsInsideTree()&&IsVisibleInTree()&&
   GodotObject.IsInstanceValid(close)&&!close.IsQueuedForDeletion()&&IsAncestorOf(close)&&close.IsInsideTree()&&close.IsVisibleInTree()&&!close.Disabled&&
   close.GetFocusModeWithOverride()==FocusModeEnum.All&&buttonGeneration==generation&&
   (newGeneration||GetViewport().GuiGetFocusOwner() is null))
  {
   close.GrabFocus();
   if(ReferenceEquals(GetViewport().GuiGetFocusOwner(),close))focusedGeneration=generation;
  }
 }
 public void Retire(){generation=checked(generation+1);readAction=null;prepareAction=null;confirmAction=null;closeAction=null;returnInventoryAction=null;Hide();}
 public override void _Notification(int what){if(what==NotificationApplicationFocusOut&&Visible)closeAction?.Invoke();}
 public override void _ExitTree(){generation=checked(generation+1);readAction=null;prepareAction=null;confirmAction=null;closeAction=null;returnInventoryAction=null;}
}

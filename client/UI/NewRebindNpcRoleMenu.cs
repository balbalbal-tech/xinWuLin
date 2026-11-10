using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.UI;
// Explicit role choice on one negotiated entity. No default Main registration.
internal sealed partial class NewRebindNpcRoleMenu:PanelContainer
{
 NewRebindNpcRoleActions? actions;NewRebindNpcRoleActions.EntityGroup? group;NewRebindTaskSessionLifetime? session;
 Func<NewRebindNpcRoleActions.Selection,Func<bool>,Task<bool>>? publisher;
 Func<NewRebindNpcRoleActions.Selection,Func<bool>,Func<bool>,Task<bool>>? publisherSource;
 Func<bool>? ownerCurrent;NewRebindTaskSessionLifetime.CompletionConfirmation? confirmation;
 VBoxContainer? content;Label? status;Button? submit;readonly List<Button> choices=[];
 long generation,intentGeneration;bool busy;
 internal bool IsBusy=>busy;
 internal void Bind(NewRebindNpcRoleActions source,NewRebindNpcRoleActions.EntityGroup entity,NewRebindTaskSessionLifetime lifetime,Func<bool> current,Func<NewRebindNpcRoleActions.Selection,Func<bool>,Task<bool>>? openPublisher=null)
  =>Bind(source,entity,lifetime,current,openPublisher,null);
 internal void Bind(NewRebindNpcRoleActions source,NewRebindNpcRoleActions.EntityGroup entity,NewRebindTaskSessionLifetime lifetime,Func<bool> current,Func<NewRebindNpcRoleActions.Selection,Func<bool>,Task<bool>>? openPublisher,Func<NewRebindNpcRoleActions.Selection,Func<bool>,Func<bool>,Task<bool>>? openPublisherSource)
 {
  ArgumentNullException.ThrowIfNull(current);
  if(!source.Groups.Any(value=>ReferenceEquals(value,entity)))throw new InvalidOperationException("role_menu_foreign_group");
  Retire();actions=source;group=entity;session=lifetime;ownerCurrent=current;publisher=openPublisher;publisherSource=openPublisherSource;
  if(IsInsideTree())Build();
 }
 public override void _Ready(){if(actions is not null)Build();else Hide();}
 bool Current(long own)
 {
  if(own!=generation||actions is null||session is null||!IsInsideTree()||IsQueuedForDeletion())return false;
  try{return ownerCurrent?.Invoke()==true;}catch{return false;}
 }
 void Build()
 {
  ClearChildren();MouseFilter=MouseFilterEnum.Stop;CustomMinimumSize=new(420,200);
  Theme=new Theme{DefaultFont=SourceFonts.Load("res://assets/fonts/simhei.ttf"),DefaultFontSize=22};
  content=new(){Name="RoleMenuRows"};AddChild(content);
  content.AddChild(new Label{Text=group!.Rows[0].Entity.Name,Name="RoleMenuNpc"});
  var own=generation;
  foreach(var row in group.Rows)
  {
   bool supported=row.Role==NewRebindNpcRole.Publisher?(publisher is not null||publisherSource is not null):row.Quest==1267;
   var button=new Button{Name=$"Role{row.Quest}{row.Role}",Text=row.Role==NewRebindNpcRole.Publisher?$"任务 {row.Quest} · 查看接取对白":$"任务 {row.Quest} · 交付",Disabled=!supported};
   if(!supported){button.Text+="（入口尚未接通）";button.TooltipText="此操作尚未接入；不会发送请求。";}
   content.AddChild(button);if(supported)choices.Add(button);button.Pressed+=()=>Choose(own,row,button,supported);
  }
  status=new(){Name="RoleMenuStatus",Text="请选择任务与操作。交付前还需要单独确认。",AutowrapMode=TextServer.AutowrapMode.WordSmart,CustomMinimumSize=new(420,48)};content.AddChild(status);
  submit=new(){Name="RoleMenuConfirm",Text="确认交付任务 1267",Visible=false};content.AddChild(submit);submit.Pressed+=()=>Confirm(own);
  var close=new Button{Name="RoleMenuClose",Text="关闭"};content.AddChild(close);close.Pressed+=()=>{if(own==generation)Retire();};Show();
 }
 async void Choose(long own,NewRebindNpcRoleCandidate row,Button button,bool supported)
 {
  if(!supported||busy||!Current(own)||!actions!.TrySelect(group,row,out var selection))return;
  long intent=++intentGeneration;var source=actions!;
  var lifetime=session!;var previous=confirmation;if(previous is not null)lifetime.DismissCompletion(previous);confirmation=null;submit?.Hide();busy=true;SetWaiting(true);
  bool Presentation()=>Current(own)&&intentGeneration==intent&&ReferenceEquals(actions,source)&&source.IsSelectionSourceAlive(selection);
  bool Valid()=>Presentation()&&source.IsCurrent(selection);
  try
  {
   bool ok=row.Role==NewRebindNpcRole.Publisher?await (publisherSource is{} bridge?bridge(selection!,Valid,Presentation):publisher!(selection!,Valid)):await lifetime.BeginCompletion1267Async(actions,selection!,CancellationToken.None,Valid);
   if(!Current(own)||!ReferenceEquals(lifetime,session))return;
   if(row.Role==NewRebindNpcRole.Verifier&&ok&&(confirmation=lifetime.Completion) is not null){submit!.Show();status!.Text="服务端已确认可交付。请核对后单独确认；确认会提交任务奖励。";}
   else status!.Text=ok?"服务端已返回接取对白，尚未自动接取。":"服务端未允许该操作，或当前选择已失效。";
  }
  catch{if(Current(own)&&ReferenceEquals(lifetime,session))status!.Text="操作结果未确认。请重新检查任务状态；不要重复提交。";}
  finally{if(own==generation&&ReferenceEquals(lifetime,session)){busy=false;SetWaiting(false);}}
 }
 async void Confirm(long own)
 {
  var expected=confirmation;var lifetime=session;
  if(busy||expected is null||lifetime is null||!Current(own)||!lifetime.IsCurrent(expected))return;
  busy=true;SetWaiting(true);
  try
  {
   bool applied=await lifetime.ConfirmCompletion1267Async(expected,CancellationToken.None,()=>Current(own));
   if(!Current(own)||!ReferenceEquals(lifetime,session))return;
   confirmation=null;submit!.Hide();status!.Text=applied?"任务已交付，奖励已由服务端确认。":"展示已取消或结果未确认；请检查任务状态，不要重复提交。";
  }
  catch{if(Current(own)&&ReferenceEquals(lifetime,session)){confirmation=null;submit!.Hide();status!.Text="提交结果未知，奖励可能已到账。请检查任务状态，不要重复提交。";}}
  finally{if(own==generation&&ReferenceEquals(lifetime,session)){busy=false;SetWaiting(false);}}
 }
 void SetWaiting(bool waiting)
 {
  foreach(var button in choices)if(GodotObject.IsInstanceValid(button))button.Disabled=waiting;
  if(submit is not null)submit.Disabled=waiting;
  if(waiting&&status is not null)status.Text="等待服务端确认…";
 }
 public override void _Process(double delta)
 {
  if(actions is null)return;
  if(!Current(generation)){Retire();return;}
  if(!busy&&confirmation is not null&&!session!.IsCurrent(confirmation)){confirmation=null;submit?.Hide();if(status is not null)status.Text="交付确认已失效，请重新选择操作。";}
 }
 void ClearChildren(){choices.Clear();content=null;status=null;submit=null;foreach(var child in GetChildren()){RemoveChild(child);child.QueueFree();}}
 internal void Retire()
 {
  generation++;intentGeneration++;var previous=session;var expected=confirmation;confirmation=null;
  actions=null;group=null;session=null;ownerCurrent=null;publisher=null;publisherSource=null;busy=false;
  if(expected is not null)previous?.DismissCompletion(expected);
  Hide();ClearChildren();
 }
 public override void _ExitTree()=>Retire();
}

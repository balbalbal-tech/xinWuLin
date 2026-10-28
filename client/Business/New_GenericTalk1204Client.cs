using Godot;
using System.Text.Json;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

public sealed record NewGenericTalk1204ClientContext(int TransportGeneration,long ConnectionGeneration,NewConfiguredWorldPosition Position);
// NEW minimal source-task UI. Source text is verified before display; this is not
// recovered original quest UI/script execution. The server alone grants rewards.
public partial class NewGenericTalk1204Client:Control
{
 PanelContainer panel=null!;Label body=null!;Button action=null!,refresh=null!,ack=null!;
 Func<NewGenericTalk1204Request,Task>? send;Func<NewGenericTalk1204ClientContext?>? context;Func<uint,NewConfiguredEntityState?>? actor;Func<bool>? allowed;Action<string>? status;
 string identity="",expectedText="",expectedTextHash="";long sequence,issuedAt,leaseAt;int transportGeneration,remainingMilliseconds;
 NewGenericTalk1204Request? pending,last;NewGenericTalk1204Scope? scope;NewGenericTalk1204Snapshot? snapshot;NewGenericTalk1204DeliveredPage? page;
 public bool IsOpen=>pending is not null||panel?.Visible==true;
 public override void _Ready()
 {
  Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;Theme=Ui.MakeTheme();
  panel=new PanelContainer{Name="NewSource1204Panel",Visible=false,MouseFilter=MouseFilterEnum.Stop};AddChild(panel);
  var margin=new MarginContainer();panel.AddChild(margin);foreach(string side in new[]{"left","right","top","bottom"})margin.AddThemeConstantOverride("margin_"+side,16);
  var box=new VBoxContainer();margin.AddChild(box);box.AddChild(new Label{Text="NEW · 不平静的江湖（任务 1204）"});
  var scroll=new ScrollContainer{SizeFlagsVertical=SizeFlags.ExpandFill,HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled};box.AddChild(scroll);
  body=new Label{AutowrapMode=TextServer.AutowrapMode.WordSmart,SizeFlagsHorizontal=SizeFlags.ExpandFill};scroll.AddChild(body);
  var row=new HFlowContainer();box.AddChild(row);action=new Button{Text="等待服务端核验",Disabled=true};row.AddChild(action);action.Pressed+=Execute;
  ack=new Button{Text="已读完本页 · 确认",Visible=false};row.AddChild(ack);ack.Pressed+=Acknowledge;
  refresh=new Button{Text="重新核验当前NPC"};row.AddChild(refresh);refresh.Pressed+=InspectAgain;
  var close=new Button{Text="关闭（不完成对白）"};row.AddChild(close);close.Pressed+=()=>Invalidate();
 }
 public void Configure(Func<NewGenericTalk1204Request,Task> sender,Func<NewGenericTalk1204ClientContext?> current,Func<uint,NewConfiguredEntityState?> getActor,Func<bool> canInteract,Action<string> message)
 {send=sender;context=current;actor=getActor;allowed=canInteract;status=message;}
 public void Bind(NewGenericTalk1204BindingInput? binding)
 {
  Invalidate(false);identity=binding?.Identity??"";expectedText=expectedTextHash="";if(binding is null)return;
  using var doc=JsonDocument.Parse(binding.DialogueJson);var root=doc.RootElement;var lines=root.GetProperty("lines");
  if(root.GetProperty("questId").GetUInt32()!=1204||root.GetProperty("conditionGroupId").GetUInt32()!=1204200||root.GetProperty("completeGroupCount").GetInt32()!=1||lines.GetArrayLength()!=1)throw Bad("local_condition_group");
  var line=lines[0];var d=line.GetProperty("dialogue");expectedText=line.GetProperty("text").GetString()??"";expectedTextHash=line.GetProperty("textSource").GetProperty("textSha256").GetString()??"";
  if(d.GetProperty("dialogueId").GetUInt32()!=1204200||d.GetProperty("groupId").GetUInt32()!=1204200||expectedText.Length is <1 or >4096||!NewGenericTalk1204Protocol.Hex(expectedTextHash)||Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(expectedText))).ToLowerInvariant()!=expectedTextHash)throw Bad("local_condition_text");
 }
 public void Activate(NewConfiguredEntityState target)
 {
  Invalidate();var c=context?.Invoke();if(c is null||identity.Length!=64||allowed?.Invoke()!=true||!target.Alive||!target.Entity.IsNpc)return;
  var e=target.Entity;if(e.ClientMapId!=1||e.EntityId is not(100013154 or 100013421)||e.SourceId is not(13154 or 13421))return;
  transportGeneration=c.TransportGeneration;var p=c.Position;
  Issue(new(1,NewGenericTalk1204Protocol.Mode,identity,Next(),NewGenericTalk1204Operation.Inspect,c.ConnectionGeneration,p.ClientMapId,p.MapEpoch,p.Revision,e.EntityId,e.SourceId,e.PrototypeId,target.Generation,e.SourceRecordSha256));
  panel.Visible=true;body.Text="核验实际NPC、当前位置与任务条件中；尚未接取或发奖。\n职业2及位掩码解释为显式NEW新建测试规则。";RenderButtons();
 }
 public void Receive(NewGenericTalk1204Reply value)
 {
  if(pending is not{} issued||value.RequestId!=issued.RequestId)return;
  if(!Current(issued)||Elapsed(issuedAt)>=10000){Invalidate();return;}
  if(value.Version!=1||value.Mode!=NewGenericTalk1204Protocol.Mode||value.BindingIdentity!=identity||value.QuestId!=1204)throw Bad("reply_binding");pending=null;
  if(value.Status is not("Snapshot" or "Committed" or "PageIssued"))
  {Invalidate(false);status?.Invoke(value.Status=="OutcomeUnknown"?"1204结果未确认，可能已落盘；请重连核对，不自动重试。":"1204未获准："+value.Code);return;}
  if(issued.Operation==NewGenericTalk1204Operation.Inspect&&value.Status!="Snapshot"||issued.Operation==NewGenericTalk1204Operation.Execute&&issued.Action=="Talk"&&value.Status!="PageIssued"||issued.Operation==NewGenericTalk1204Operation.Execute&&issued.Action!="Talk"&&value.Status!="Committed"||issued.Operation==NewGenericTalk1204Operation.Acknowledge&&value.Status!="Committed")throw Bad("reply_operation");
  var s=value.Scope??throw Bad("missing_scope");
  if(s.CharacterId.Length!=32||s.ConnectionGeneration!=issued.ConnectionGeneration||s.MapId!=issued.MapId||s.MapEpoch!=issued.MapEpoch||s.WorldRevision!=issued.WorldRevision||s.EntityId!=issued.EntityId||s.SpawnId!=issued.SpawnId||s.PrototypeId!=issued.PrototypeId||s.Generation!=issued.Generation||s.SourceSha256!=issued.SourceSha256||s.RootRevision<0||!NewGenericTalk1204Protocol.Hex(s.RootSha256)||scope is{} old&&old.CharacterId!=s.CharacterId)throw Bad("reply_scope");
  if(value.Status=="PageIssued")
  {
   var p=value.Page??throw Bad("missing_page");
   if(scope!=s||value.PersistenceAcknowledged||value.Snapshot is not null||p.GroupId!=1204200||p.DialogueId!=1204200||p.Index!=0||p.Count!=1||p.Text!=expectedText||p.TextSha256!=expectedTextHash||!NewGenericTalk1204Protocol.Hex(p.DeliveryId)||!NewGenericTalk1204Protocol.Hex(p.CompletionNonce)||p.RemainingMilliseconds is <1 or >10000)throw Bad("page_source_or_scope");
   page=p;snapshot=null;remainingMilliseconds=p.RemainingMilliseconds;leaseAt=System.Environment.TickCount64;
   body.Text="源条件对白 1204200 · 第1/1页\n\n"+p.Text.Replace("[00fc00]","").Replace("[-]","").Replace("PlayerName","新侠客")+"\n\n只有主动点击“已读完本页”才发送最后页确认；关闭不完成任务，也不发奖。";RenderButtons();return;
  }
  var snap=value.Snapshot??throw Bad("missing_snapshot");
  if(value.Page is not null||snap.Phase is not("NotAccepted" or "Active" or "Ready" or "Completed")||snap.Progress is <0 or >1||snap.GenericExperience is not(0 or 70)||snap.RootExperience<snap.GenericExperience||snap.Career!=2||snap.Level<1)throw Bad("snapshot_shape");
  if(value.Status=="Committed"&&(!value.PersistenceAcknowledged||s.RootRevision!=issued.ExpectedRootRevision+1||snap.Capability is not null))throw Bad("unacknowledged_root_commit");
  if(value.Status=="Snapshot"&&value.PersistenceAcknowledged)throw Bad("read_is_not_commit");
  if(snap.Phase=="Completed"&&(snap.GenericExperience!=70||!NewGenericTalk1204Protocol.Hex(snap.RewardReceiptId!)))throw Bad("reward_receipt");
  if(snap.Capability is{} cap&&(cap.Action is not("Accept" or "Talk" or "Submit")||!NewGenericTalk1204Protocol.Hex(cap.Token)||cap.RemainingMilliseconds is <1 or >10000))throw Bad("capability_shape");
  scope=s;snapshot=snap;page=null;remainingMilliseconds=snap.Capability?.RemainingMilliseconds??10000;leaseAt=System.Environment.TickCount64;
  body.Text=$"服务端状态：{snap.Phase}\n任务1204已入账经验：{snap.GenericExperience}；同根总经验：{snap.RootExperience}\n实际角色：职业{snap.Career} / 等级{snap.Level}\n\n源NPC：玄慈发布 → 玄晦条件对白及提交。\n"+(value.Status=="Committed"?"此操作已持久化确认；继续操作需重新核验。":"能力只限当前NPC、当前位置、当前根版本，有效10秒。")+"\n\nNEW测试规则，不是原版职业/脚本恢复。";RenderButtons();status?.Invoke($"1204 {snap.Phase} · 同一根任务经验 {snap.GenericExperience}");
 }
 void Execute()
 {
  if(!CanAct()||scope is null||snapshot?.Capability is not{} cap||Elapsed(leaseAt)>=remainingMilliseconds)return;
  var r=FromScope(NewGenericTalk1204Operation.Execute) with{Action=cap.Action,Token=cap.Token};snapshot=snapshot with{Capability=null};Issue(r);RenderButtons();
 }
 void Acknowledge()
 {
  if(!CanAct()||scope is null||page is not{} p||Elapsed(leaseAt)>=remainingMilliseconds)return;
  page=null;Issue(FromScope(NewGenericTalk1204Operation.Acknowledge) with{DeliveryId=p.DeliveryId,PageIndex=p.Index,CompletionNonce=p.CompletionNonce});RenderButtons();
 }
 void InspectAgain(){if(pending is not null||last is not{} r||!Current(r)||allowed?.Invoke()!=true)return;var target=actor?.Invoke(r.EntityId);if(target is not null)Activate(target);}
 bool CanAct()=>pending is null&&last is{} r&&Current(r)&&allowed?.Invoke()==true;
 bool Current(NewGenericTalk1204Request r)
 {var c=context?.Invoke();var e=actor?.Invoke(r.EntityId);return c is not null&&c.TransportGeneration==transportGeneration&&c.ConnectionGeneration==r.ConnectionGeneration&&c.Position.ClientMapId==r.MapId&&c.Position.MapEpoch==r.MapEpoch&&c.Position.Revision==r.WorldRevision&&e is{Alive:true}&&e.Generation==r.Generation&&e.Entity.SourceId==r.SpawnId&&e.Entity.PrototypeId==r.PrototypeId&&e.Entity.SourceRecordSha256==r.SourceSha256;}
 NewGenericTalk1204Request FromScope(NewGenericTalk1204Operation operation)
 {var s=scope??throw Bad("scope_required");return new(1,NewGenericTalk1204Protocol.Mode,identity,Next(),operation,s.ConnectionGeneration,s.MapId,s.MapEpoch,s.WorldRevision,s.EntityId,s.SpawnId,s.PrototypeId,s.Generation,s.SourceSha256,s.RootRevision,s.RootSha256);}
 void Issue(NewGenericTalk1204Request r){pending=last=r;issuedAt=System.Environment.TickCount64;_=Send(r);}
 async Task Send(NewGenericTalk1204Request r){try{if(send is not null)await send(r);}catch(Exception e)when(NewConfiguredWorldClientInputs.IsRecoverable(e)){if(pending?.RequestId==r.RequestId){Invalidate(false);status?.Invoke("1204发送结果未知，请重新读取服务端："+e.Message);}}}
 public void Invalidate(bool notifyServer=true)
 {var previous=last;pending=last=null;scope=null;snapshot=null;page=null;if(panel is not null)panel.Visible=false;if(notifyServer&&previous is not null&&send is not null&&context?.Invoke() is{} c&&c.TransportGeneration==transportGeneration&&c.ConnectionGeneration==previous.ConnectionGeneration)_=Send(previous with{RequestId=Next(),Operation=NewGenericTalk1204Operation.Cancel,ExpectedRootRevision=-1,ExpectedRootSha256="",Action="",Token="",DeliveryId="",PageIndex=0,CompletionNonce="",CancelThroughRequestId=previous.RequestId});}
 void RenderButtons(){bool waiting=pending is not null;action.Visible=page is null;action.Disabled=waiting||snapshot?.Capability is null;action.Text=snapshot?.Capability?.Action switch{"Accept"=>"接取1204","Talk"=>"阅读源条件对白","Submit"=>"提交1204（70经验一次）",_=>"无当前执行能力"};ack.Visible=page is not null;ack.Disabled=waiting;refresh.Disabled=waiting;}
 public override void _Process(double delta)
 {if(!IsOpen)return;var size=GetViewportRect().Size;panel.Position=new Vector2(Math.Max(12,(size.X-Math.Min(640,size.X-24))/2),Math.Max(12,(size.Y-Math.Min(420,size.Y-24))/2));panel.Size=new Vector2(Math.Max(240,Math.Min(640,size.X-24)),Math.Max(160,Math.Min(420,size.Y-24)));if(last is{} r&&(!Current(r)||pending is not null&&Elapsed(issuedAt)>=10000||pending is null&&Elapsed(leaseAt)>=remainingMilliseconds)){Invalidate();status?.Invoke("1204范围变化或能力过期，请重新点击源NPC核验。 ");}}
 public override void _Notification(int what){if(what==NotificationApplicationFocusOut)Invalidate();}
 public override void _UnhandledKeyInput(InputEvent e){if(IsOpen&&e is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}){Invalidate();GetViewport().SetInputAsHandled();}}
 public override void _ExitTree()=>Invalidate(false);
 static long Elapsed(long at)=>Math.Max(0,System.Environment.TickCount64-at);long Next()=>checked(++sequence);
 static InvalidDataException Bad(string code)=>new("generic1204_client_"+code);
}

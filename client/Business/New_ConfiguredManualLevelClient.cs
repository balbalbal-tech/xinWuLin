using Godot;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredManualLevelClient:Control
{
 private NewKillExperienceAgreement? killExperience;private bool trainingEquipment;private NewDefault1267Agreement? default1267;
 private readonly NewConfiguredManualLevelClientState state=new();private NewManualLevelView view=null!;private Button entry=null!;private Label hud=null!,domain=null!;
 private Func<NewManualClientContext?>? context;private Func<NewManualLevelRequest,Task>? send;private Func<bool>? enabled,allowed;private Action? closeOther;private Action<string>? status,fatal;
 private bool sourceHudEntry;
 private bool genericTalk1204,talkFamily;private Func<bool>? issueAllowed;
 private bool authenticated,refresh,suppress,focused=true;private NewManualClientContext? shown;
 // Actual tracked write/fault risk, independent of whether the panel is visible.
 public bool HasUnsettledMutation=>state.ConfirmPending||state.Faulted;
 public bool CanEnterWorld=>!state.ForegroundPending;
 public void SuspendWorldEntryReads(){state.Cancel(null);state.RetireBackgroundReads();refresh=false;CloseVisual();if(entry is not null)entry.Disabled=true;}
 public bool IsOpen=>view?.IsOpen==true||state.ForegroundPending;
 public override void _Ready()
 {
  Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;view=new();AddChild(view);view.Closed+=()=>{if(!suppress)Cancel(true);};
  entry=new Button{Name="NewManualLevelOpen",Text="手动升级（NEW）",Position=new Vector2(16,138),Theme=Ui.MakeTheme(),ZIndex=900};AddChild(entry);entry.Pressed+=Open;
  hud=new Label{Name="NewManualLevelHud",Text="当前等级/经验：等待服务端存档",Position=new Vector2(190,145),Theme=Ui.MakeTheme(),ZIndex=900,MouseFilter=MouseFilterEnum.Ignore};AddChild(hud);entry.Hide();hud.Hide();
  domain=new Label{Name="NewManualLevelStorageNotice",Text=NewConfiguredManualLevelProtocol.Notice,Theme=Ui.MakeTheme(),ZIndex=1250,MouseFilter=MouseFilterEnum.Ignore,AutowrapMode=TextServer.AutowrapMode.WordSmart};AddChild(domain);domain.SetAnchorsAndOffsetsPreset(LayoutPreset.TopWide);domain.OffsetLeft=14;domain.OffsetRight=-14;domain.OffsetTop=290;domain.OffsetBottom=365;domain.AddThemeFontSizeOverride("font_size",16);domain.Hide();
 }
 public void Configure(Func<NewManualClientContext?> current,Func<NewManualLevelRequest,Task> sender,Func<bool> isEnabled,Func<bool> canOpen,Action closePanels,Action<string> message,Action<string> failure,Func<bool>? canIssue=null)
 {context=current;issueAllowed=canIssue;send=sender;enabled=isEnabled;allowed=canOpen;closeOther=closePanels;status=message;fatal=failure;}
 public void Authenticate(NewManualClientContext c,bool genericTalk1204=false){Invalidate();talkFamily=false;this.genericTalk1204=genericTalk1204;domain.Text=genericTalk1204?NewGenericTalk1204Protocol.ManualLevelNotice:NewConfiguredManualLevelProtocol.Notice;state.Authenticate(c,genericTalk1204);view.ResetAuthenticatedSession(c.LocalConnection);authenticated=true;refresh=false;}
 public void AuthenticateTrainingEquipment(NewManualClientContext c,NewDefault1267Agreement? agreement=null,string? selectedCharacter=null,NewKillExperienceAgreement? xp=null){if(!NewTrainingEquipmentProtocol.AgreementShape(agreement,xp)||(agreement is not null||xp is not null)&&(string.IsNullOrWhiteSpace(selectedCharacter)||selectedCharacter.Length>128)||agreement is null&&xp is null&&selectedCharacter is not null)throw new InvalidDataException("manual_default1267_selected_identity");Invalidate();killExperience=xp;default1267=agreement;trainingEquipment=true;genericTalk1204=false;talkFamily=false;domain.Text=xp is not null?NewKillExperienceLaunch.Notice:agreement is null?NewTrainingEquipmentProtocol.TrainingLedgerNotice:NewDefault1267Ledger.Notice;state.AuthenticateTrainingEquipment(c,agreement,selectedCharacter,xp);view.ResetAuthenticatedSession(c.LocalConnection,trainingEquipment:true,default1267:agreement is not null,killExperience:xp is not null);authenticated=true;refresh=false;}
 public void AuthenticateNormalGeneric(NewManualClientContext c){Invalidate();genericTalk1204=false;talkFamily=false;domain.Text=NewConfiguredManualLevelProtocol.Notice;state.AuthenticateNormalGeneric(c);view.ResetAuthenticatedSession(c.LocalConnection,normalGeneric:true);authenticated=true;refresh=false;}
 public void AuthenticateTalkFamily(NewManualClientContext c){Invalidate();genericTalk1204=false;talkFamily=true;domain.Text=NewConfiguredTalkFamily.ManualLevelNotice;state.AuthenticateTalkFamily(c);view.ResetAuthenticatedSession(c.LocalConnection);authenticated=true;refresh=false;}
 public void AuthenticateKillTask(NewManualClientContext c){Invalidate();genericTalk1204=false;talkFamily=true;domain.Text=NewConfiguredKillTaskTransport.ManualLevelNotice;state.AuthenticateKillTask(c);view.ResetAuthenticatedSession(c.LocalConnection);authenticated=true;refresh=false;}
 public NewManualLevelState? DisplayState=>authenticated&&context?.Invoke() is{} c?state.DisplayState(c):null;
 public void UseSourceHudEntry(){sourceHudEntry=true;entry?.Hide();hud?.Hide();}
 public void OpenFromSourceHud()=>Open();
 public string? AuthenticatedCharacterId=>authenticated&&context?.Invoke() is{} c?state.AuthenticatedCharacterId(c):null;
 public void ReadAfterRoster(){if(authenticated){refresh=true;TryRead();}}
 public void RequestRefresh(){if(authenticated)refresh=true;}
 public void Invalidate(){killExperience=null;default1267=null;trainingEquipment=false;authenticated=false;refresh=false;state.Invalidate();CloseVisual();if(entry is not null)entry.Disabled=true;if(hud is not null){hud.Text="当前等级/经验：等待服务端存档";foreach(string key in new[]{"manual_derived_level","manual_creation_seed_level","manual_available","manual_store_revision","manual_aggregate_sha256"})if(hud.HasMeta(key))hud.RemoveMeta(key);}}
 private void CloseVisual(){shown=null;suppress=true;try{view?.Close();domain?.Hide();}finally{suppress=false;}}
 public void Cancel(bool notify){var packet=state.Cancel(issueAllowed?.Invoke()==false?null:context?.Invoke());CloseVisual();if(notify&&packet is not null)Send(packet);}
 private void Open()
 {
  if(!authenticated||!focused||issueAllowed?.Invoke()==false||allowed?.Invoke()!=true||context?.Invoke() is not{} c)return;
  closeOther?.Invoke();Cancel(true);var q=state.Open(c);if(q is null)return;refresh=false;Send(q);status?.Invoke("NEW手动升级：只请求服务器核验余额与10秒能力；尚未升级。");
 }
 private void Confirm(NewManualLevelIntent intent)
 {
  if(!authenticated||issueAllowed?.Invoke()==false||context?.Invoke() is not{} c)return;var q=state.Confirm(c,intent);
  if(q is null){Cancel(true);status?.Invoke("NEW升级能力过期/范围变化；没有发送升级。");return;}
  Send(q);status?.Invoke("NEW手动升级：等待同一真实存档的持久化确认；本地不加级/扣经验。");
 }
 private async void Send(NewManualLevelRequest q){try{if(send is null)throw new InvalidOperationException("manual_sender_missing");await send(q);}catch(Exception e){Invalidate();fatal?.Invoke("手动升级连接失败；不重试未知提交："+e.GetType().Name);}}
 private void TryRead(){if(!authenticated||!focused||issueAllowed?.Invoke()==false||!refresh||view.IsOpen||state.ForegroundPending||context?.Invoke() is not{} c)return;var q=state.Read(c);if(q is not null){refresh=false;Send(q);}}
 public void Receive(ushort opcode,NewManualLevelReply reply)
 {
  if(!authenticated||context?.Invoke() is not{} c)return;var d=state.Receive(opcode,reply,c);
  if(d.Kind=="Fatal"){CloseVisual();authenticated=false;hud.Text="等级/经验结果未知：请重新连接读取，不自动重试";fatal?.Invoke("手动升级服务端结果未知："+d.Code);return;}
  if(d.Kind=="Ignored")return;
  if(state.Last is{} s){hud.Text=$"当前等级 {s.DerivedLevel} · 累计获得{s.Earned} / 已花费{s.Spent} / 可用{s.Available}";hud.SetMeta("manual_derived_level",s.DerivedLevel);hud.SetMeta("manual_creation_seed_level",s.CreationSeedLevel);hud.SetMeta("manual_available",s.Available);hud.SetMeta("manual_store_revision",s.Scope.StoreRevision);hud.SetMeta("manual_aggregate_sha256",s.Scope.AggregateSha256);}
  if(d.Kind is "Rejected" or "ReadRejected")
  {if(view.IsOpen)view.Rejected();refresh=true;status?.Invoke("NEW手动升级未获准："+Reason(d.Code)+"；本地未升级。");return;}
  if(d.Snapshot is{} snapshot){shown=c;view.Show(snapshot,Confirm,d.Receipt);domain.SetMeta("manual_storage_schema",trainingEquipment?NewTrainingEquipmentProtocol.SchemaFor(default1267,killExperience):genericTalk1204||talkFamily?8:5);domain.SetMeta("manual_storage_profile",trainingEquipment?NewTrainingEquipmentProtocol.ProfileFor(default1267,killExperience):talkFamily?NewConfiguredTalkFamily.Mode:genericTalk1204?NewGenericTalk1204Protocol.Mode:NewConfiguredManualLevelProtocol.StorageProfile);domain.Show();status?.Invoke(d.Kind=="Committed"?"服务器已持久化本次手动升级；当前等级来自DerivedLevel，非创建初始等级。":"NEW升级核验页：须另行点击确认；当前尚未升级。");}
 }
 private static string Reason(string code)=>code switch{"max_level_or_insufficient_balance"=>"已达上限或可用经验不足","world_or_owner"=>"位置/连接已变化","stale_capability" or "rejected_or_stale"=>"一次性能力过期或存档已变化",_=>code};
 public override void _Process(double delta)
 {
  bool show=enabled?.Invoke()==true;entry.Visible=hud.Visible=show&&!sourceHudEntry;if(!show||!authenticated)return;
  if(state.TimedOut()){CloseVisual();authenticated=false;hud.Text="升级提交超时：结果未知，请重新连接读取";fatal?.Invoke("manual_confirm_timeout_no_retry");return;}
  var c=context?.Invoke();if(c is null)return;
  if(shown is{} old&&old!=c){Cancel(true);refresh=true;}
  entry.Disabled=!focused||issueAllowed?.Invoke()==false||state.Last is null||state.ForegroundPending||view.IsOpen||allowed?.Invoke()!=true;TryRead();
 }
 public override void _Notification(int what){if(what==NotificationApplicationFocusOut){focused=false;Cancel(true);}else if(what==NotificationApplicationFocusIn){focused=true;refresh=authenticated;}}
 public override void _ExitTree(){state.Invalidate();}
}

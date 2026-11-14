using Godot;
namespace Jianxia2.Client.UI;
// Mountable only; no Host/storage/wire dependencies or auto-level action.
public partial class NewManualLevelView:Control
{
 private readonly NewManualLevelViewModel model=new();private Button? confirm;private Label? status;public bool IsOpen=>model.IsOpen||status is not null;
 public event Action? Closed;
 public override void _Ready(){Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;}
 public void ResetAuthenticatedSession(long connection,bool normalGeneric=false,bool trainingEquipment=false,bool default1267=false,bool killExperience=false){ClearPanel();model.ResetAuthenticatedSession(connection,normalGeneric,trainingEquipment,default1267,killExperience);}
 public void Show(NewManualLevelSnapshot snapshot,Action<NewManualLevelIntent>? sink=null,NewManualLevelUiReceipt? currentReceipt=null)
 {
  ClearPanel();
  try
  {
   model.Show(snapshot,sink,currentReceipt);NewManualLevelAssets.Ensure();long generation=model.Generation;
   var panel=SourcePrefabView.Create(this,"LegacyManuallevelupForm",true);panel.Name="NewManualLevelSourcePanel";panel.ShowRoot();panel.SetLegacyLayerOffset(1000);
   panel.SetMeta("manual_level_policy",snapshot.Policy);panel.SetMeta("manual_level_table_sha256",snapshot.TableSha256);panel.SetMeta("manual_level_server_level",snapshot.Level);panel.SetMeta("manual_level_available",snapshot.Available);panel.SetMeta("manual_level_spent",snapshot.Spent);panel.SetMeta("manual_level_earned",snapshot.Earned);panel.SetMeta("manual_level_original_opcode",622);
   // Original fields remain in original layout. Current-value field explicitly means NEW available balance.
   panel.SetText("$Manuallevelupcur",snapshot.Available.ToString());panel.SetText("$ManuallevelupNeed",snapshot.NextCost?.ToString()??"已达上限");
   if(panel.Bind("$closePanleBtn",Close,"NewManualLevelClose") is null)throw new InvalidDataException("manual_level_source_close_missing");
   confirm=panel.Bind("$ManuallevelupBtn",()=>{if(model.TryConfirm(generation))Refresh();},"NewManualLevelConfirm")??throw new InvalidDataException("manual_level_source_confirm_missing");
   confirm.TooltipText="NEW：消耗服务器一次性授权，只请求升级一级；结果以服务器持久化回复为准。";
   var caption=new Label{Name="NewManualLevelConfirmCaption",Text="确认升级一级\n（NEW扣余额）",Theme=Ui.MakeTheme(),HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,MouseFilter=MouseFilterEnum.Ignore};confirm.AddChild(caption);caption.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);caption.AddThemeFontSizeOverride("font_size",14);
   var notice=new Label{Name="NewManualLevelNotice",Text=NewManualLevelUiSource.Notice+"\n原表单“当前经验”在本测试显示可用余额；获得/花费分账如下。",Theme=Ui.MakeTheme(),ZIndex=1200,MouseFilter=MouseFilterEnum.Ignore,AutowrapMode=TextServer.AutowrapMode.WordSmart,HorizontalAlignment=HorizontalAlignment.Center};AddChild(notice);notice.SetAnchorsAndOffsetsPreset(LayoutPreset.TopWide);notice.OffsetLeft=16;notice.OffsetRight=-16;notice.OffsetTop=45;notice.OffsetBottom=120;notice.AddThemeFontSizeOverride("font_size",18);
   status=new Label{Name="NewManualLevelLedger",Theme=Ui.MakeTheme(),ZIndex=1200,MouseFilter=MouseFilterEnum.Ignore,AutowrapMode=TextServer.AutowrapMode.WordSmart,HorizontalAlignment=HorizontalAlignment.Center};AddChild(status);status.SetAnchorsAndOffsetsPreset(LayoutPreset.TopWide);status.OffsetLeft=16;status.OffsetRight=-16;status.OffsetTop=125;status.OffsetBottom=280;status.AddThemeFontSizeOverride("font_size",18);Refresh();
  }catch{model.Close();ClearPanel();throw;}
 }
 public void Rejected(){model.Rejected();Refresh();}
 public void Unknown(){model.Unknown();if(confirm is not null)confirm.Disabled=true;if(status is not null)status.Text=model.ReceiptText;}
 private void Refresh(){if(confirm is not null)confirm.Disabled=model.BlockReason.Length>0;if(status is not null)status.Text=model.LedgerText+"\n"+model.ReceiptText+"\n"+model.BlockReason;}
 public override void _Process(double delta){if(IsOpen)Refresh();}
 public override void _UnhandledKeyInput(InputEvent input){if(IsOpen&&input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}){Close();GetViewport().SetInputAsHandled();}}
 public void Close(){bool wasOpen=IsOpen;model.Close();ClearPanel();if(wasOpen)Closed?.Invoke();}
 private void ClearPanel(){confirm=null;status=null;foreach(var n in GetChildren()){if(n is Control c)c.Visible=false;n.QueueFree();}}
 public override void _Notification(int what){if(what==NotificationApplicationFocusOut&&IsOpen)Close();}
 public override void _ExitTree(){model.Close();confirm=null;status=null;}
}

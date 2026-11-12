using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.Business;
internal partial class NewConfiguredManualLevelClient
{
 public void RequestRefresh(){if(authenticated)refresh=true;}
 private void TryRead(){if(!authenticated||!focused||issueAllowed?.Invoke()==false||!refresh||view.IsOpen||state.ForegroundPending||context?.Invoke() is not{} c)return;var q=state.Read(c);if(q is not null){refresh=false;Send(q);}}
 public void Receive(ushort opcode,NewManualLevelReply reply)
 {
  if(!authenticated||context?.Invoke() is not{} c)return;var d=state.Receive(opcode,reply,c);
  if(d.Kind=="Fatal"){CloseVisual();authenticated=false;hud.Text="等级/经验结果未知：请重新连接读取，不自动重试";fatal?.Invoke("手动升级服务端结果未知："+d.Code);return;}
  if(d.Kind=="Ignored")return;
  if(state.Last is{} s){hud.Text=$"当前等级 {s.DerivedLevel} · 累计获得{s.Earned} / 已花费{s.Spent} / 可用{s.Available}";hud.SetMeta("manual_derived_level",s.DerivedLevel);hud.SetMeta("manual_creation_seed_level",s.CreationSeedLevel);hud.SetMeta("manual_available",s.Available);hud.SetMeta("manual_store_revision",s.Scope.StoreRevision);hud.SetMeta("manual_aggregate_sha256",s.Scope.AggregateSha256);}
  if(d.Kind is "Rejected" or "ReadRejected")
  {if(view.IsOpen)view.Rejected();refresh=true;status?.Invoke("NEW手动升级未获准："+Reason(d.Code)+"；本地未升级。");return;}
  if(d.Snapshot is{} snapshot){shown=c;view.Show(snapshot,Confirm,d.Receipt);domain.SetMeta("manual_storage_schema",trainingEquipment?(default1267 is null?NewTrainingEquipmentProtocol.SchemaVersion:22):genericTalk1204||talkFamily?8:5);domain.SetMeta("manual_storage_profile",trainingEquipment?(default1267 is null?NewTrainingEquipmentProtocol.StorageProfile:NewDefault1267Protocol.Profile):talkFamily?NewConfiguredTalkFamily.Mode:genericTalk1204?NewGenericTalk1204Protocol.Mode:NewConfiguredManualLevelProtocol.StorageProfile);domain.Show();status?.Invoke(d.Kind=="Committed"?"服务器已持久化本次手动升级；当前等级来自DerivedLevel，非创建初始等级。":"NEW升级核验页：须另行点击确认；当前尚未升级。");}
 }
 private async void Send(NewManualLevelRequest q){try{if(send is null)throw new InvalidOperationException("manual_sender_missing");await send(q);}catch(Exception e){Invalidate();fatal?.Invoke("手动升级连接失败；不重试未知提交："+e.GetType().Name);}}
 public void Invalidate(){default1267=null;trainingEquipment=false;authenticated=false;refresh=false;state.Invalidate();CloseVisual();if(entry is not null)entry.Disabled=true;if(hud is not null){hud.Text="当前等级/经验：等待服务端存档";foreach(string key in new[]{"manual_derived_level","manual_creation_seed_level","manual_available","manual_store_revision","manual_aggregate_sha256"})if(hud.HasMeta(key))hud.RemoveMeta(key);}}
 private void CloseVisual(){shown=null;suppress=true;try{view?.Close();domain?.Hide();}finally{suppress=false;}}
 public void AuthenticateTrainingEquipment(NewManualClientContext c,NewDefault1267Agreement? agreement=null){if(agreement is not null&&!NewDefault1267Agreement.Shape(agreement))throw new InvalidDataException("manual_default1267_identity");Invalidate();default1267=agreement;trainingEquipment=true;genericTalk1204=false;talkFamily=false;domain.Text=agreement is null?NewTrainingEquipmentProtocol.TrainingLedgerNotice:NewDefault1267Ledger.Notice;state.AuthenticateTrainingEquipment(c,agreement);view.ResetAuthenticatedSession(c.LocalConnection,trainingEquipment:true,default1267:agreement is not null);authenticated=true;refresh=false;}
 private void Confirm(NewManualLevelIntent intent)
 {
  if(!authenticated||issueAllowed?.Invoke()==false||context?.Invoke() is not{} c)return;var q=state.Confirm(c,intent);
  if(q is null){Cancel(true);status?.Invoke("NEW升级能力过期/范围变化；没有发送升级。");return;}
  Send(q);status?.Invoke("NEW手动升级：等待同一真实存档的持久化确认；本地不加级/扣经验。");
 }
 public void Cancel(bool notify){var packet=state.Cancel(issueAllowed?.Invoke()==false?null:context?.Invoke());CloseVisual();if(notify&&packet is not null)Send(packet);}
 private static string Reason(string code)=>code switch{"max_level_or_insufficient_balance"=>"已达上限或可用经验不足","world_or_owner"=>"位置/连接已变化","stale_capability" or "rejected_or_stale"=>"一次性能力过期或存档已变化",_=>code};
}

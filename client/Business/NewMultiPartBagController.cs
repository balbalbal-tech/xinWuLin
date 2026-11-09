using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public sealed record NewMultiPartBagDisplay(long Version,NewMultiPartJoinState? Root,bool Open,bool Busy,string Status,bool CanEquip,bool CanUnequip,bool CanConfirm,NewMultiPartAction PendingAction);

// UI interaction fence, never ownership authority. A displayed button is bound to
// this panel generation and exact verified client root, not just an item label.
public sealed class NewMultiPartBagController
{
 const string IdleStatus="仅展示服务端已确认装备；穿脱需要再次确认。";
 readonly NewMultiPartSelectedClient client;long version;bool open,busy;string status=IdleStatus;NewMultiPartAction action;
 public NewMultiPartBagController(NewMultiPartSelectedClient client){ArgumentNullException.ThrowIfNull(client);this.client=client;}
 public void Open(){if(!open&&!busy&&action==NewMultiPartAction.None&&!client.CanConfirm)status=IdleStatus;open=true;version=checked(version+1);}
 public NewMultiPartBagDisplay Read()
 {
  var root=client.State;bool ready=open&&!busy&&!client.IsClosed&&!client.NeedsResync&&root?.Equipment is not null;
  string text=client.OutcomeUnknown?"结果未知，请重新连接核对；不要重复提交。":client.NeedsResync||client.IsClosed?"会话已失效，请重新连接同步。":ready&&action!=NewMultiPartAction.None&&!client.CanConfirm?"确认已失效，请重新核验。":status;
  return new(version,root,open,busy,text,ready&&!client.CanConfirm&&root!.Equipment!.Location=="bag:0",ready&&!client.CanConfirm&&root!.Equipment!.Location=="worn:2",ready&&client.CanConfirm,action);
 }
 bool Current(NewMultiPartBagDisplay shown)=>open&&!busy&&shown.Open&&shown.Version==version&&ReferenceEquals(shown.Root,client.State);
 public async Task<bool> PrepareAsync(NewMultiPartBagDisplay shown,NewMultiPartAction requested,CancellationToken cancellation)
 {
  if(!Current(shown))return false;var current=Read();if(requested==NewMultiPartAction.Equip?!current.CanEquip:requested!=NewMultiPartAction.Unequip||!current.CanUnequip)return false;
  busy=true;version=checked(version+1);long preparationVersion=version;
  try{bool accepted=await client.PrepareAsync(requested,cancellation);if(accepted&&(!open||version!=preparationVersion)){_=await client.CancelAsync(cancellation);accepted=false;}action=accepted?requested:NewMultiPartAction.None;status=accepted?"服务端已核验，请确认本次穿脱。":"操作未获确认，请重新同步。";return accepted;}
  catch{status="操作未完成，请核对会话状态。";return false;}
  finally{busy=false;version=checked(version+1);}
 }
 public async Task<bool> ConfirmAsync(NewMultiPartBagDisplay shown,CancellationToken cancellation)
 {
  if(!Current(shown)||!Read().CanConfirm)return false;busy=true;version=checked(version+1);
  try{bool accepted=await client.ConfirmAsync(cancellation);status=accepted?"服务端已提交，仍是同一件装备。":"未确认成功，请重新同步。";return accepted;}
  catch{status="提交未确认，请核对会话状态。";return false;}
  finally{action=NewMultiPartAction.None;busy=false;version=checked(version+1);}
 }
 public async Task CloseAsync(CancellationToken cancellation)
 {
  open=false;version=checked(version+1);action=NewMultiPartAction.None;
  if(busy||!client.CanConfirm)return;
  busy=true;
  try{_=await client.CancelAsync(cancellation);}
  catch{status="取消未确认，请核对会话状态。";}
  finally{busy=false;version=checked(version+1);}
 }
}

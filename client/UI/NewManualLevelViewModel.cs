namespace Jianxia2.Client.UI;
public static class NewManualLevelUiSource
{
 public const string Policy="NEW-explicit-single-level-deduction-v1-20261026";
 public const string Schema="NEW-manual-level-ledger-fresh-v1";
 public const string Default1267Schema="NEW-default1267-training-manual-level-ledger-v1";
 public const string TrainingSchema="NEW-ordinary-training-damage-manual-level-ledger-v1";
 public const string NormalSchema="NEW-ordinary-generic-manual-level-ledger-v1";
 public const string TableSha256="7966e93cca571e0a9601e0bf4e669813dd67a7eb2e27c0eb5bec4a2eaef415b9";
 public const string Notice="NEW测试规则：手动逐级扣除可用经验；原GS扣除规则未知。只确认服务端已持久化的等级，不增加HP/属性，不导入旧存档。";
}
public sealed record NewManualLevelScope(string CharacterId,long Connection,uint MapId,long MapEpoch,long PoseRevision,long AggregateRevision,string AggregateSha256);
public sealed record NewManualLevelSnapshot(NewManualLevelScope Scope,string Schema,string Policy,string TableSha256,int Level,long Earned,long Spent,long Available,long? NextCost,string Capability,int ExpiresAfterMilliseconds);
// Only an adapter's current authenticated committed response may supply this; never historical Read.
public sealed record NewManualLevelUiReceipt(NewManualLevelScope Scope,string SpendReceiptSha256,int FromLevel,int ToLevel,long Amount,bool PersistenceAcknowledged);
public sealed record NewManualLevelIntent(NewManualLevelScope Scope,string Capability);
public sealed class NewManualLevelViewModel
{
 private readonly TimeProvider clock;private readonly HashSet<string> retired=new(StringComparer.Ordinal);private long shownAt,connection;
 private string expectedSchema=NewManualLevelUiSource.Schema;
 private Action<NewManualLevelIntent>? sink;private NewManualLevelSnapshot? last;
 public NewManualLevelSnapshot? Snapshot{get;private set;}
 public bool IsOpen=>Snapshot is not null;
 public bool Pending{get;private set;}public bool Locked{get;private set;}public long Generation{get;private set;}
 public string ReceiptText{get;private set;}="";
 public NewManualLevelViewModel(TimeProvider? time=null){clock=time??TimeProvider.System;}
 private static bool Hex(string? s)=>s?.Length==64&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 private static bool ValidScope(NewManualLevelScope s)=>!string.IsNullOrWhiteSpace(s.CharacterId)&&s.Connection>0&&s.MapId>0&&s.MapEpoch>0&&s.PoseRevision>=0&&s.AggregateRevision>=0&&Hex(s.AggregateSha256);
 public void ResetAuthenticatedSession(long generation,bool normalGeneric=false,bool trainingEquipment=false,bool default1267=false,bool killExperience=false){if(killExperience&&(!trainingEquipment||normalGeneric||default1267))throw new InvalidDataException("manual_kill_experience_ui_identity");if(default1267&&(!trainingEquipment||normalGeneric))throw new InvalidDataException("manual_default1267_ui_identity");if(generation<=connection)throw new InvalidDataException("manual_level_new_authenticated_session_required");Close();connection=generation;expectedSchema=killExperience?Jianxia2.Shared.ConfiguredWorld.NewKillExperienceLaunch.LedgerUiContract:default1267?NewManualLevelUiSource.Default1267Schema:trainingEquipment?NewManualLevelUiSource.TrainingSchema:normalGeneric?NewManualLevelUiSource.NormalSchema:NewManualLevelUiSource.Schema;Locked=false;retired.Clear();last=null;}
 public void Show(NewManualLevelSnapshot s,Action<NewManualLevelIntent>? onConfirm=null,NewManualLevelUiReceipt? currentReceipt=null)
 {
  if(Locked)throw new InvalidDataException("manual_level_unknown_requires_reconnect");
  if(!ValidScope(s.Scope)||s.Scope.Connection!=connection||s.Schema!=expectedSchema||s.Policy!=NewManualLevelUiSource.Policy||s.TableSha256!=NewManualLevelUiSource.TableSha256||s.Level is <1 or >120||s.Earned<0||s.Spent<0||s.Available<0||s.Spent>s.Earned||s.Available!=s.Earned-s.Spent||s.Level<120&&s.NextCost is not >0||s.Level==120&&(s.NextCost is not null||s.Capability.Length>0)||s.Capability.Length>256||s.Capability.Length>0&&s.ExpiresAfterMilliseconds is <=0 or >10000)throw new InvalidDataException("manual_level_ui_snapshot_scope");
  if(last is{} seen&&(s.Scope.CharacterId!=seen.Scope.CharacterId||s.Scope.AggregateRevision<seen.Scope.AggregateRevision||s.Scope.MapEpoch<seen.Scope.MapEpoch||s.Scope.MapEpoch==seen.Scope.MapEpoch&&(s.Scope.MapId!=seen.Scope.MapId||s.Scope.PoseRevision<seen.Scope.PoseRevision)||s.Scope.AggregateRevision==seen.Scope.AggregateRevision&&(s.Scope.AggregateSha256!=seen.Scope.AggregateSha256||s.Level!=seen.Level||s.Earned!=seen.Earned||s.Spent!=seen.Spent||s.Available!=seen.Available||s.NextCost!=seen.NextCost)))throw new InvalidDataException("manual_level_late_or_equivocated_snapshot");
  if(currentReceipt is{} proof&&(proof.Scope!=s.Scope||!proof.PersistenceAcknowledged||!Hex(proof.SpendReceiptSha256)||proof.FromLevel<1||proof.ToLevel!=proof.FromLevel+1||proof.ToLevel!=s.Level||proof.Amount<=0))throw new InvalidDataException("manual_level_current_receipt_scope");
  if(Snapshot is{} old)Retire(old.Capability);
  Snapshot=s;last=s;Pending=false;shownAt=clock.GetTimestamp();sink=onConfirm;Generation++;ReceiptText="";
  if(currentReceipt is{} receipt)
  {
   ReceiptText=$"本次服务器已持久化：等级{receipt.FromLevel}→{receipt.ToLevel}，扣除{receipt.Amount}经验。";
  }
 }
 private void Retire(string token){if(token.Length>0)retired.Add(token);}
 public string BlockReason
 {
  get
  {
   if(Locked)return "结果未知：已锁定；请重新认证读取，禁止自动重试";
   if(Snapshot is not{} s)return "未打开";
   if(Pending)return "等待服务器确认；本地未加级";
   if(s.Capability.Length==0||retired.Contains(s.Capability)||sink is null)return "尚无服务器一次性授权；仅显示状态";
   double elapsed;try{elapsed=clock.GetElapsedTime(shownAt,clock.GetTimestamp()).TotalMilliseconds;}catch{Retire(s.Capability);return "计时异常，授权失效";}
   if(!double.IsFinite(elapsed)||elapsed<0||elapsed>=s.ExpiresAfterMilliseconds){Retire(s.Capability);return "10秒授权失效；请重新核验";}
   return "";
  }
 }
 public bool TryConfirm(long generation)
 {if(generation!=Generation||BlockReason.Length>0||Snapshot is not{} s)return false;Retire(s.Capability);Pending=true;var callback=sink;sink=null;callback?.Invoke(new(s.Scope,s.Capability));return true;}
 public void Rejected(){if(Snapshot is{} s)Retire(s.Capability);Pending=false;sink=null;ReceiptText="服务端拒绝：本地未加级，未推算余额。";}
 public void Unknown(){Close();Locked=true;ReceiptText="提交结果未知：未显示升级成功；已禁止自动重试，请重新认证读取。";}
 public void Close(){if(Snapshot is{} s)Retire(s.Capability);Snapshot=null;sink=null;Pending=false;ReceiptText="";Generation++;}
 public string LedgerText=>Snapshot is{} s?$"服务端等级：{s.Level}\n累计获得：{s.Earned}　已花费：{s.Spent}　可用余额：{s.Available}\n"+(s.NextCost is{} cost?$"服务器显示本级升级费用：{cost}":"服务器已达等级上限；不提供零费用升级") : "未收到已认证状态";
}

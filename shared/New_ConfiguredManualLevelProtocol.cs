namespace Jianxia2.Shared.ConfiguredWorld;
public enum NewManualLevelOperation:byte { Read,Open,Confirm,Cancel }
public static class NewConfiguredManualLevelProtocol
{
 public const ushort Action=63031,Reply=63032,State=63033;
 public const string ModeOption="--configured-world-manual-level",Mode="NEW-all31-manual-level-durable-v1";
 // Exact negotiated normal ledger identity; schema/profile describe the actual
 // ordinary+Generic root. The old schema5 wire projection remains a legacy DTO,
 // not a statement that the ordinary physical store has schema5.
 public const int NormalStorageSchemaVersion=12;
 public const string NormalStorageProfile="NEW-all31-ordinary-player-life-pose-fresh-v2";
 public const string NormalUiContractId="NEW-ordinary-generic-manual-level-ledger-v1";
 public const string StorageProfile="NEW-all31-content-addressed-manual-level-quest1201-1203-fresh-v1";
 public const string UiContractId="NEW-manual-level-ledger-fresh-v1";
 public const string Policy="NEW-explicit-single-level-deduction-v1-20261026",TableSha256="7966e93cca571e0a9601e0bf4e669813dd67a7eb2e27c0eb5bec4a2eaef415b9";
 public const string Notice="NEW测试规则：使用同一存档内真实任务回执获得的经验手动逐级扣除；原GS扣经验规则未知。派生等级不改变创建等级1、HP、属性、职业成长或技能。仅使用当前模式对应的新建存档（普通默认模式schema12），不导入旧存档。";
 public static bool Shape(NewManualLevelRequest? r)=>r is not null&&r.Version==1&&r.RequestId>0&&r.MapId>0&&r.MapEpoch>0&&r.WorldRevision>0&&Enum.IsDefined(r.Operation)&&(r.Operation==NewManualLevelOperation.Confirm?r.Capability!=Guid.Empty:r.Capability==Guid.Empty);
}
public sealed record NewManualLevelRequest(int Version,long RequestId,uint MapId,long MapEpoch,long WorldRevision,NewManualLevelOperation Operation,Guid Capability);
public sealed record NewManualLevelScope(string CharacterId,long Connection,uint MapId,long MapEpoch,long WorldRevision,long StoreRevision,string AggregateSha256);
public sealed record NewManualLevelState(NewManualLevelScope Scope,int StorageSchemaVersion,string StorageProfile,string UiContractId,string Policy,string TableSha256,int CreationSeedLevel,int DerivedLevel,long Earned,long Spent,long Available,long? NextCost);
public sealed record NewManualLevelPrompt(Guid Capability,int ExpiresAfterMilliseconds,string Notice);
public sealed record NewManualLevelReceipt(NewManualLevelScope Scope,string OperationId,string ReceiptSha256,int FromLevel,int ToLevel,long Cost);
public sealed record NewManualLevelReply(long RequestId,bool Accepted,string Code,NewManualLevelState? State,NewManualLevelPrompt? Prompt=null,NewManualLevelReceipt? Receipt=null);

namespace Jianxia2.Shared.ConfiguredWorld;

// Explicit NEW fresh Career2 task1204 transport; never a source-preview token,
// an original GS opcode, or authority to edit a character's career/position.
public static class NewGenericTalk1204Protocol
{
 public const string Mode="NEW-talk1204-career2-root-fresh-test-v1";
 public const string ModeOption="--configured-world-generic-talk",DeploymentOption="--configured-world-generic-deployment",DialogueOption="--configured-world-generic-dialogue";
 public const ushort Request=63043,Reply=63044;
 public const uint QuestId=1204;
 public const string ManualLevelNotice="NEW测试规则：使用同一schema8任务根的真实回执余额手动逐级扣除；任务1204职业2为显式新建测试规则。原GS扣经验/职业语义未知；派生等级不改变创建等级1、HP、属性或技能。";
 public const int LifetimeMilliseconds=10000;
 public const double ContactRangeXZ=1.5;
 public static bool Shape(NewGenericTalk1204Request r)=>r is not null&&r.Version==1&&r.Mode==Mode&&r.RequestId>0&&Enum.IsDefined(r.Operation)&&Hex(r.BindingIdentity)&&r.MapId>0&&r.MapEpoch>0&&r.WorldRevision>0&&r.ConnectionGeneration>0&&r.EntityId>0&&r.SpawnId>0&&r.PrototypeId>0&&r.Generation>0&&Hex(r.SourceSha256)&&r.ExpectedRootRevision>=-1&&Text(r.ExpectedRootSha256,64)&&Text(r.Action,16)&&Text(r.Token,64)&&Text(r.DeliveryId,64)&&Text(r.CompletionNonce,64)&&r.PageIndex>=0&&r.CancelThroughRequestId>=0;
 static bool Text(string s,int max)=>s is not null&&s.Length<=max;
 public static bool Hex(string s)=>s is{Length:64}&&s.All(char.IsAsciiHexDigit);
}
public enum NewGenericTalk1204Operation { Inspect,Execute,Acknowledge,Cancel }
public sealed record NewGenericTalk1204Request(int Version,string Mode,string BindingIdentity,long RequestId,NewGenericTalk1204Operation Operation,long ConnectionGeneration,uint MapId,long MapEpoch,long WorldRevision,uint EntityId,uint SpawnId,uint PrototypeId,long Generation,string SourceSha256,long ExpectedRootRevision=-1,string ExpectedRootSha256="",string Action="",string Token="",string DeliveryId="",int PageIndex=0,string CompletionNonce="",long CancelThroughRequestId=0);
public sealed record NewGenericTalk1204Scope(string CharacterId,long ConnectionGeneration,uint MapId,long MapEpoch,long WorldRevision,uint EntityId,uint SpawnId,uint PrototypeId,long Generation,string SourceSha256,long RootRevision,string RootSha256);
public sealed record NewGenericTalk1204Capability(string Action,string Token,int RemainingMilliseconds);
public sealed record NewGenericTalk1204Snapshot(string Phase,int Progress,long GenericExperience,long RootExperience,int Level,int Career,NewGenericTalk1204Capability? Capability,string? RewardReceiptId);
public sealed record NewGenericTalk1204DeliveredPage(string DeliveryId,uint GroupId,uint DialogueId,int Index,int Count,string Text,string TextSha256,string CompletionNonce,int RemainingMilliseconds);
public sealed record NewGenericTalk1204Reply(int Version,string Mode,string BindingIdentity,long RequestId,uint QuestId,string Status,string Code,NewGenericTalk1204Scope? Scope,NewGenericTalk1204Snapshot? Snapshot=null,NewGenericTalk1204DeliveredPage? Page=null,bool PersistenceAcknowledged=false);

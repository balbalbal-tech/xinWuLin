using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.Shared.ConfiguredWorld;
public static class NewConfiguredAll31CombatProtocol
{
 public const ushort Attack=63028,HealthPage=63029,Result=63030;
 public const string Mode="NEW-all31-source-gated-combat-quest1201-1203-v1";
 public const string ModeOption="--configured-world-all31-combat",RegistryOption="--configured-world-all31-registry";
 public const string RegistrySha256="a679db3057e01b1f7927ac59f4712f12bf97bcaab2a77d73c2a124ed528fb990";
 public const int RowsPerPage=32,MaximumPages=30;
 public static string Hash(NewConfiguredAll31HealthSnapshot s)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(s,new JsonSerializerOptions(JsonSerializerDefaults.Web)))).ToLowerInvariant();
}
public sealed record NewConfiguredAll31Attack(int Version,long RequestSequence,uint MapId,long MapEpoch,long WorldRevision,uint EntityId,long Generation,long TargetRevision)
{
 // Required only by an explicitly negotiated NEW field-AI target. Old ctor/deconstruct and null wire stay unchanged.
 [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
 public long? RuntimePoseRevision { get; init; }
}
public sealed record NewConfiguredAll31AttackResult(int Version,long RequestSequence,uint MapId,long MapEpoch,long WorldRevision,string Code,string CombatInstanceId,long CombatRevision,string Checkpoint)
{ [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public string? SourceDamageOutcome{get;init;}
 [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public NewFieldWindupHitFeedback? WindupFeedback{get;init;} }
public sealed record NewConfiguredAll31HealthRow(uint EntityId,long Generation,string LifeId,long TargetRevision,int Hp,int MaxHp);
// Hash is over this full ordered snapshot, never over a single page. Empty map: one page, zero rows.
public sealed record NewConfiguredAll31HealthSnapshot(int Version,uint MapId,uint RuntimeMapId,long MapEpoch,long WorldRevision,string CombatInstanceId,long CombatRevision,string RegistrySha256,string MapSubsetSha256,string Checkpoint,NewConfiguredAll31HealthRow[] Rows);
public sealed record NewConfiguredAll31HealthPage(int Version,uint MapId,uint RuntimeMapId,long MapEpoch,long WorldRevision,string CombatInstanceId,long CombatRevision,string RegistrySha256,string MapSubsetSha256,string Checkpoint,string SnapshotSha256,int Page,int Pages,int TotalRows,NewConfiguredAll31HealthRow[] Rows);

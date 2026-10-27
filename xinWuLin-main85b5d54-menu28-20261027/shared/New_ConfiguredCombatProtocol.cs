namespace Jianxia2.Shared.ConfiguredWorld;

// NEW isolated fixed-policy combat. No original GS packet identity or balance claim.
public static class NewConfiguredCombatProtocol
{
    public const string Mode="NEW-worlddb-quest1201-combat1202-v1";
    public const string ModeOption="--configured-world-combat", RegistryOption="--configured-world-combat-registry";
    public const ushort Attack=63017,HealthPage=63018,Result=63019,Quest1202Action=63020,Quest1202Result=63021;
    public const string RegistrySha256="9cce02369e903265a499a791a8ca6454b3f4058590aa92fea0a758788c1c8073";
    public const int Version=1,RowsPerPage=32,MaximumPages=7,TargetCount=210;
}
public sealed record NewConfiguredCombatAttack(int Version,long RequestSequence,long MapEpoch,long WorldRevision,uint EntityId,long Generation,long TargetRevision);
public sealed record NewConfiguredCombatHealthRow(uint EntityId,long Generation,long LifeId,long TargetRevision,int Hp,int MaxHp);
public sealed record NewConfiguredCombatHealthPage(int Version,string CombatInstanceId,long MapEpoch,long CombatRevision,string RegistrySha256,string SnapshotSha256,int Page,int Pages,NewConfiguredCombatHealthRow[] Rows);
public sealed record NewConfiguredCombatResult(int Version,long RequestSequence,long MapEpoch,long WorldRevision,string Code,long CombatRevision,string CombatCheckpoint);
// Read state or request a fresh NPC-scoped activation capability. Only explicit Accept consumes it.
public sealed record NewConfiguredQuest1202Action(int Version,long RequestId,long MapEpoch,long WorldRevision,uint EntityId,long Generation,string Action,string Capability="");
public sealed record NewConfiguredQuest1202Result(int Version,long RequestId,long MapEpoch,long WorldRevision,string Code,string Phase,int KillCount,long StoreRevision,string AggregateSha256,string Capability="",int ExpiresAfterSeconds=0,string Kind="Response",string CapabilityAction="",string Mode=NewConfiguredCombatProtocol.Mode,string RegistrySha256=NewConfiguredCombatProtocol.RegistrySha256,string SourceQuestSha256="3c348b913aeaed6515a4acb0a2e1e22351818414515c154c48ea239ad22575e6",string CombatInstanceId="",uint EntityId=0,long Generation=0,uint MapId=1,long TotalExperience=0,NewConfiguredQuest1202RewardReceipt? RewardReceipt=null,uint SourceSpawnId=0,uint PrototypeId=0,string SourceNpcRecordSha256="");
public sealed record NewConfiguredQuest1202RewardReceipt(bool PersistenceAcknowledged,long StoreRevision,string AggregateSha256,string ReceiptSha256,string Action,long ExperienceDelta,long TotalExperienceAfter);

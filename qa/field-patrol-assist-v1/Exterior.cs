// Controlled exterior substitutes, never Host/Auth/Store or the real core/nav engine.
using XinWuLin.All31Combat;using XinWuLin.All31SourceMonsters;
namespace Jianxia2.Shared.ConfiguredWorld {
 public sealed record NewConfiguredWorldPosition(uint ClientMapId,uint RuntimeMapId,long MapEpoch,long Revision,double X,double Z);
 public sealed record NewFieldWindupHitFeedback(uint EntityId,long Generation,long PlayerLife,long IntentId,string Outcome);
}
namespace XinWuLin.All31SourceMonsters {
 public sealed record MonsterRow(uint EntityId,uint PrototypeId,double X,double Z,uint MapId=93,uint RuntimeMapId=1000093,string Role="Monster",string SourceTable="creature_spawn",bool SourceJoinCombat=true,bool SourceUndead=false,bool Placeholder=false);
}
namespace XinWuLin.All31Combat {
 public sealed record TargetState(MonsterRow Identity,long Generation,long Revision,int Hp);
 public sealed record AttackIntent(uint EntityId,uint MapId,long MapEpoch,long WorldRevision);
 public sealed record AttackOutcome(string Code,int Damage=0);
 public sealed record CoreSnapshot(string PolicyId,string InstanceId,string CharacterId,uint MapId,uint RuntimeMapId,long MapEpoch,TargetState[] Targets);
 public sealed record FullRule(uint PrototypeId,uint ModelId,string MotionKind,bool StrikeEnabled,double MaximumLeash);
 public sealed class FieldRuntimeCombatPolicy {
  public const double Leash=30;public bool IsMapScopedV4=true;public string PolicyId="policy",SourcePolicyIdentity="source";public uint MapId=93;
  public MonsterRow[] SourceEntities=[],AllowedEntities=[];public FullRule[] FullRosterRules=[];
  public bool CanStrike(MonsterRow row)=>AllowedEntities.Contains(row);
 }
 public interface IServerRuntimeTargetPose{}
 public sealed record RuntimeTargetPoseQuery(WorldCombatCore Owner,string InstanceId,uint MapId,long MapEpoch,TargetState Target);
 public sealed record RuntimeTargetPoseObservation(string InstanceId,uint MapId,long MapEpoch,uint EntityId,long Generation,long Revision,long PoseRevision,double X,double Z);
 public static class NewCombatPolicy {public const int MaximumHp=100;}
 public sealed class WorldCombatCore {
  public sealed class OwnerHandle{}
  public FieldRuntimeCombatPolicy? RuntimePrototypePolicy;public bool IsFaulted;public CoreSnapshot State=null!;
  public string ResultCode="Committed";public int Damage=1,Calls;public Action? AfterAttack;
  public CoreSnapshot Snapshot()=>State;
  public bool OwnsRuntimePoseSource(IServerRuntimeTargetPose source)=>true;
  public bool UpdateOwner(OwnerHandle o,uint map,long epoch,long revision,double x,double z,bool alive)=>true;
  public bool RefreshOwnerPose(OwnerHandle o,uint map,long epoch,long revision,double x,double z,bool alive)=>true;
  public AttackOutcome AttackAtRuntimePose(OwnerHandle o,AttackIntent i,long pose)=>Attack(o,i);
  public AttackOutcome Attack(OwnerHandle o,AttackIntent i){Calls++;if(ResultCode!="Committed")return new(ResultCode);var t=State.Targets.Single(x=>x.Identity.EntityId==i.EntityId);State=State with{Targets=State.Targets.Select(x=>x.Identity.EntityId==i.EntityId?t with{Hp=t.Hp-Damage,Revision=t.Revision+1}:x).ToArray()};AfterAttack?.Invoke();return new("Committed",Damage);}
 }
}
namespace Jianxia2.BusinessHost.ConfiguredWorld {
 internal sealed record RuleAttack(double ContactRange=1.5,int CooldownMilliseconds=1500,int WindupMilliseconds=500);
 internal sealed record FieldRule(uint PrototypeId,uint SourceModelId,string MotionKind,double MovementSpeed,double LeashRange,RuleAttack? Attack);
 internal sealed record FieldSource(uint PrototypeId,uint ModelId);
 internal sealed record NewMapScopedFieldPolicySelection(MonsterRow Identity,FieldSource Source,FieldRule Rule);
 internal sealed class NewMapScopedFieldPolicySet {internal const int MaximumActors=256;internal bool Enabled=true;internal uint MapId=93;internal string Identity="source";internal Dictionary<uint,NewMapScopedFieldPolicySelection> Actors=new();}
 internal sealed record NavPoint(double X,double Z);internal sealed record NavMap(bool IsWild=true);
 internal sealed class NewConfiguredWorldCatalog {
  internal bool Available=true;internal Action? OnSegment;internal NavMap RequirePlayable(uint id)=>new();
  internal bool Contains(uint m,double x,double z)=>Available;
  internal bool ContainsSegment(uint m,double x,double z,double tx,double tz){OnSegment?.Invoke();return Available;}
  internal IReadOnlyList<NavPoint>? FindAuthoritativePath(uint m,double x,double z,double tx,double tz)=>Available?[new(tx,tz)]:null;
 }
 internal sealed class ManualTime:TimeProvider {internal long Now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Now;}
}
namespace Jianxia2.BusinessHost.ConfiguredWorld {
 internal sealed class NewMapScopedFieldPolicyBundle {internal bool Enabled=true;internal NewMapScopedFieldPolicySet Member=new();internal NewMapScopedFieldPolicySet RequireMap(uint id)=>Member.MapId==id?Member:throw new Exception("map");}
 internal sealed class NewFieldPlayerHealthConfiguration {internal bool Enabled=true,IsMapOwned=true,WindupImpactEnabled=true,HitInterruptEnabled=false;internal void RequireBundle(NewMapScopedFieldPolicyBundle b){}}
 internal static class NewConfiguredManualLevelWorldSave {internal const string Marker="NOT_USED_DO_NOT_OPEN";}
}

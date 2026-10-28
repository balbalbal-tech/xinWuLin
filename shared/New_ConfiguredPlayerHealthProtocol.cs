using System.Text.Json;
namespace Jianxia2.Shared.ConfiguredWorld;

// Explicit NEW session-only 100 HP / 10 contact damage. Not an original GS formula,
// not durable player HP, and never inferred from a monster presentation cue.
public static class NewConfiguredPlayerHealthProtocol
{
 public const string Mode="NEW-map3-session-hp100-contact10-v1",ModeOption="--configured-world-player-health",ConfigurationOption="--configured-world-player-health-config";
 public const ushort ReviveRequest=63041,StateReply=63042;
 public const int Version=1,MaximumBytes=4096,MaximumHp=100,ContactDamage=10,ReviveUnconfirmedMilliseconds=5000;
 public static bool Hex32(string? value)=>value is {Length:32}&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 public static void Validate(NewPlayerHealthScope s)
 {if(s is null||s.ConnectionGeneration<1||s.MapId!=3||s.RuntimeMapId!=1_000_003||s.MapEpoch<1||!Hex32(s.InstanceId))throw Bad("scope");}
 public static void Validate(NewPlayerHealthState s)
 {
  if(s is null)throw Bad("state_null");Validate(s.Scope);
  // This named temporary policy has no healing, growth, random damage or partial damage.
  if(s.WorldRevision<1||s.LifeSequence<1||s.HealthRevision is <1 or >11||s.MaxHp!=MaximumHp||s.Hp!=MaximumHp-ContactDamage*(s.HealthRevision-1)||s.Phase!=(s.Hp>0?"Alive":"Dead")||(s.Hp>0?s.DeathNonce!="":!Hex32(s.DeathNonce)))throw Bad("state_domain");
  if(s.Cause is{} c&&(s.HealthRevision==1||c.Damage!=ContactDamage||c.EntityId==0||c.MonsterGeneration<1||c.TargetRevision<1||c.PoseRevision<1))throw Bad("damage_cause");
 }
 public static void Validate(NewPlayerHealthReviveRequest r)
 {
  if(r is null)throw Bad("request_null");Validate(r.Scope);
  if(r.Version!=Version||r.Mode!=Mode||r.RequestId<1||r.WorldRevision<1||r.LifeSequence<1||r.HealthRevision!=11||!Hex32(r.DeathNonce))throw Bad("revive_request");
 }
 public static void Validate(NewPlayerHealthMessage m)
 {
  if(m is null||m.Version!=Version||m.Mode!=Mode||m.RequestId<0||m.Code is not {Length:>0 and <=96}||m.TransferProof is not null)throw Bad("message");Validate(m.State);
  if(m.RequestId==0){if(!m.Accepted||m.Code is not ("Snapshot" or "ContactDamage")||m.ReviveProof is not null||m.Code=="ContactDamage"&&m.State.Cause is null)throw Bad("snapshot_shape");return;}
  if(!m.Accepted){if(!m.Code.StartsWith("Rejected:",StringComparison.Ordinal)||m.ReviveProof is not null)throw Bad("rejected_shape");return;}
  if(m.Code!="Revived"||m.ReviveProof is not{} p)throw Bad("revive_proof_missing");Validate(p.PreviousScope);
  if(p.PreviousWorldRevision<1||p.PreviousLifeSequence<1||p.PreviousLifeSequence==long.MaxValue||p.PreviousHealthRevision!=11||!Hex32(p.DeathNonce)||p.PreviousScope.MapEpoch==long.MaxValue||m.State.Scope.ConnectionGeneration!=p.PreviousScope.ConnectionGeneration||m.State.Scope.MapEpoch!=p.PreviousScope.MapEpoch+1||m.State.WorldRevision<=p.PreviousWorldRevision||m.State.LifeSequence!=p.PreviousLifeSequence+1||m.State.HealthRevision!=1||m.State.Hp!=MaximumHp||m.State.Cause is not null)throw Bad("revive_transition");
 }
 public static T Decode<T>(ReadOnlyMemory<byte> bytes)
 {
  if(typeof(T)!=typeof(NewPlayerHealthReviveRequest)&&typeof(T)!=typeof(NewPlayerHealthMessage))throw Bad("packet_type");
  if(bytes.Length is <1 or >MaximumBytes)throw Bad("packet_budget");
  using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=8});RejectDuplicates(doc.RootElement);
  var value=JsonSerializer.Deserialize<T>(bytes.Span,NewConfiguredWorldContract.Json)??throw Bad("packet_null");
  if(value is NewPlayerHealthReviveRequest r)Validate(r);else if(value is NewPlayerHealthMessage m)Validate(m);return value;
 }
 private static void RejectDuplicates(JsonElement e)
 {
  if(e.ValueKind==JsonValueKind.Object){var keys=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in e.EnumerateObject()){if(!keys.Add(p.Name))throw Bad("duplicate_property");RejectDuplicates(p.Value);}}
  else if(e.ValueKind==JsonValueKind.Array)foreach(var v in e.EnumerateArray())RejectDuplicates(v);
 }
 private static InvalidDataException Bad(string code)=>new("player_health_"+code);
}
public sealed record NewPlayerHealthScope(long ConnectionGeneration,uint MapId,int RuntimeMapId,long MapEpoch,string InstanceId);
public sealed record NewPlayerHealthDamageCause(int Damage,uint EntityId,long MonsterGeneration,long TargetRevision,long PoseRevision);
public sealed record NewPlayerHealthState(NewPlayerHealthScope Scope,long WorldRevision,long LifeSequence,long HealthRevision,int Hp,int MaxHp,string Phase,string DeathNonce,NewPlayerHealthDamageCause? Cause=null);
public sealed record NewPlayerHealthReviveRequest(int Version,string Mode,long RequestId,NewPlayerHealthScope Scope,long WorldRevision,long LifeSequence,long HealthRevision,string DeathNonce);
public sealed record NewPlayerHealthReviveProof(NewPlayerHealthScope PreviousScope,long PreviousWorldRevision,long PreviousLifeSequence,long PreviousHealthRevision,string DeathNonce);
// A wire proof is only a claim until matched to the held source health and real destination entry.
public sealed record NewPlayerHealthTransferProof(long Sequence,string BundleIdentity,string SourceMemberIdentity,string TargetMemberIdentity,string PortalKey,NewPlayerHealthScope PreviousScope,long PreviousWorldRevision,long LifeSequence,long HealthRevision,int Hp,int MaxHp,NewPlayerHealthScope DestinationScope,long DestinationWorldRevision);
public sealed record NewPlayerHealthMessage(int Version,string Mode,long RequestId,bool Accepted,string Code,NewPlayerHealthState State,NewPlayerHealthReviveProof? ReviveProof=null,NewPlayerHealthTransferProof? TransferProof=null);

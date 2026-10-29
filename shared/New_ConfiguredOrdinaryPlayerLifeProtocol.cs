using System.Text.Json;
namespace Jianxia2.Shared.ConfiguredWorld;

// NEW ordinary durable character life. Not original GS balance, not a Field test profile.
public static class NewConfiguredOrdinaryPlayerLifeProtocol
{
 public const string Mode="NEW-ordinary-persisted-player-life-v1";
 public const int Version=1,MaximumBytes=8192;
 public const ushort Read=63054,Revive=63055,State=63056;
 static bool Hex(string? s,int n)=>s is not null&&s.Length==n&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 static InvalidDataException Bad(string code)=>new("ordinary_player_life_"+code);
 public static void Validate(NewOrdinaryPlayerLifeScope s)
 {
  if(s is null||string.IsNullOrWhiteSpace(s.CharacterId)||s.CharacterId.Length>128||s.CharacterId.Any(char.IsControl)||s.ConnectionGeneration<1||s.MapId==0||s.MapId>int.MaxValue-1_000_000||s.RuntimeMapId!=1_000_000+(int)s.MapId||s.MapEpoch<1||!Hex(s.InstanceId,32))throw Bad("scope");
 }
 public static void Validate(NewOrdinaryPlayerLifeState s)
 {
  if(s is null)throw Bad("state_null");Validate(s.Scope);
  if(s.WorldRevision<1||s.StoreRevision<0||!Hex(s.AggregateSha256,64)||s.LifeSequence<1||s.HealthRevision<s.LifeSequence||s.MaxHp<1||s.Hp<0||s.Hp>s.MaxHp||s.Phase!=(s.Hp>0?"Alive":"Dead")||(s.Hp>0?s.DeathNonce!="":!Hex(s.DeathNonce,64)))throw Bad("state");
 }
 public static void Validate(NewOrdinaryPlayerLifeRead r)
 {if(r is null)throw Bad("read_null");Validate(r.Scope);if(r.Version!=Version||r.Mode!=Mode||r.RequestId<1||r.WorldRevision<1)throw Bad("read");}
 public static void Validate(NewOrdinaryPlayerLifeRevive r)
 {if(r is null)throw Bad("revive_null");Validate(r.Scope);if(r.Version!=Version||r.Mode!=Mode||r.RequestId<1||r.WorldRevision<1||r.LifeSequence<1||r.HealthRevision<1||!Hex(r.DeathNonce,64))throw Bad("revive");}
 public static void Validate(NewOrdinaryPlayerDamageProof p)
 {
  if(p is null||p.EventSequence<1||p.AttackerEntityId==0||p.AttackerGeneration<1||p.AttackerRevision<1||p.Damage<1||p.DirectionX.HasValue!=p.DirectionZ.HasValue)throw Bad("damage_source");
  if(p.DirectionX is{} x&&p.DirectionZ is{} z)
  {double n=x*x+z*z;if(!double.IsFinite(x)||!double.IsFinite(z)||!double.IsFinite(n)||Math.Abs(n-1)>1e-6)throw Bad("damage_direction");}
 }
 public static void Validate(NewOrdinaryPlayerLifeMessage m)
 {
  if(m is null||m.Version!=Version||m.Mode!=Mode||m.RequestId<0||m.Code is not{Length:>0 and <=96})throw Bad("message");Validate(m.State);
  if(!m.Accepted){if(m.RequestId<1||!m.Code.StartsWith("Rejected:",StringComparison.Ordinal)||m.Previous is not null||m.Damage is not null)throw Bad("rejected");return;}
  if(m.Code=="Snapshot"){if(m.Previous is not null||m.Damage is not null)throw Bad("snapshot");return;}
  if(m.Code=="Damaged")
  {
   if(m.RequestId!=0||m.Previous is not{} before||m.Damage is not{} proof)throw Bad("damage_transition");Validate(before);Validate(proof);var after=m.State;
   if(before.Hp<=0||before.HealthRevision==long.MaxValue||after.Scope!=before.Scope||after.WorldRevision!=before.WorldRevision||after.LifeSequence!=before.LifeSequence||after.HealthRevision!=before.HealthRevision+1||after.MaxHp!=before.MaxHp||after.StoreRevision<=before.StoreRevision||proof.EventSequence<1||proof.AttackerEntityId==0||proof.AttackerGeneration<1||proof.AttackerRevision<1||proof.Damage<1||proof.Damage>before.Hp||after.Hp!=before.Hp-proof.Damage)throw Bad("damage_proof");return;
  }
  if(m.Damage is not null)throw Bad("unexpected_damage");
  if(m.Code!="Revived"||m.RequestId<1||m.Previous is not{} p)throw Bad("transition");Validate(p);var n=m.State;
  if(p.Hp!=0||p.LifeSequence==long.MaxValue||p.HealthRevision==long.MaxValue||p.Scope.MapEpoch==long.MaxValue||p.WorldRevision==long.MaxValue||n.Scope.CharacterId!=p.Scope.CharacterId||n.Scope.ConnectionGeneration!=p.Scope.ConnectionGeneration||n.Scope.MapId!=p.Scope.MapId||n.Scope.MapEpoch!=p.Scope.MapEpoch+1||n.WorldRevision!=p.WorldRevision+1||n.StoreRevision<=p.StoreRevision||n.LifeSequence!=p.LifeSequence+1||n.HealthRevision!=p.HealthRevision+1||n.MaxHp!=p.MaxHp||n.Hp!=n.MaxHp||n.DeathNonce!="")throw Bad("revived_proof");
 }
 public static T Decode<T>(ReadOnlyMemory<byte> bytes)
 {
  if(typeof(T)!=typeof(NewOrdinaryPlayerLifeRead)&&typeof(T)!=typeof(NewOrdinaryPlayerLifeRevive)&&typeof(T)!=typeof(NewOrdinaryPlayerLifeMessage))throw Bad("packet_type");
  if(bytes.Length is <1 or >MaximumBytes)throw Bad("packet_budget");using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=8});Unique(doc.RootElement);
  var value=JsonSerializer.Deserialize<T>(bytes.Span,NewConfiguredWorldContract.Json)??throw Bad("packet_null");
  if(value is NewOrdinaryPlayerLifeRead r)Validate(r);else if(value is NewOrdinaryPlayerLifeRevive v)Validate(v);else if(value is NewOrdinaryPlayerLifeMessage m)Validate(m);return value;
 }
 static void Unique(JsonElement e)
 {if(e.ValueKind==JsonValueKind.Object){var keys=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in e.EnumerateObject()){if(!keys.Add(p.Name))throw Bad("duplicate_property");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var v in e.EnumerateArray())Unique(v);}
}
public sealed record NewOrdinaryPlayerLifeScope(string CharacterId,long ConnectionGeneration,uint MapId,int RuntimeMapId,long MapEpoch,string InstanceId);
public sealed record NewOrdinaryPlayerLifeState(NewOrdinaryPlayerLifeScope Scope,long WorldRevision,long StoreRevision,string AggregateSha256,long LifeSequence,long HealthRevision,int Hp,int MaxHp,string Phase,string DeathNonce);
public sealed record NewOrdinaryPlayerLifeRead(int Version,string Mode,long RequestId,NewOrdinaryPlayerLifeScope Scope,long WorldRevision);
public sealed record NewOrdinaryPlayerLifeRevive(int Version,string Mode,long RequestId,NewOrdinaryPlayerLifeScope Scope,long WorldRevision,long LifeSequence,long HealthRevision,string DeathNonce);
public sealed record NewOrdinaryPlayerLifeMessage(int Version,string Mode,long RequestId,bool Accepted,string Code,NewOrdinaryPlayerLifeState State,NewOrdinaryPlayerLifeState? Previous=null,NewOrdinaryPlayerDamageProof? Damage=null);
public sealed record NewOrdinaryPlayerDamageProof(long EventSequence,uint AttackerEntityId,long AttackerGeneration,long AttackerRevision,int Damage,double? DirectionX=null,double? DirectionZ=null);

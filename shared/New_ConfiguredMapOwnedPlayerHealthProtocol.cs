using System.Text.Json;
namespace Jianxia2.Shared.ConfiguredWorld;

// Separate first map-owned slice is map93 only; the admitted Host owns its map/instance.
// Explicit NEW session-only 100 HP / 10 contact damage. Not an original GS formula,
// not durable player HP, and never inferred from a monster presentation cue.
public static class NewConfiguredMapOwnedPlayerHealthProtocol
{
 public const string Mode="NEW-map-owned-session-hp100-contact10-v2",ModeOption="--configured-world-player-health",ConfigurationOption="--configured-world-player-health-config";
 public const ushort ReviveRequest=63041,StateReply=63042;
 public const int Version=2,MaximumBytes=4096,MaximumHp=100,ContactDamage=10,ReviveUnconfirmedMilliseconds=5000;
 public static bool Hex32(string? value)=>value is {Length:32}&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 public static void Validate(NewPlayerHealthScope s)
 {if(s is null||s.ConnectionGeneration<1||s.MapId!=93||s.RuntimeMapId!=1_000_093||s.MapEpoch<1||!Hex32(s.InstanceId))throw Bad("scope");}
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
  if(m is null||m.Version!=Version||m.Mode!=Mode||m.RequestId<0||m.Code is not {Length:>0 and <=96})throw Bad("message");Validate(m.State);
  if(m.RequestId==0){if(!m.Accepted||m.Code is not ("Snapshot" or "ContactDamage")||m.ReviveProof is not null||m.Code=="ContactDamage"&&m.State.Cause is null)throw Bad("snapshot_shape");return;}
  if(!m.Accepted){if(!m.Code.StartsWith("Rejected:",StringComparison.Ordinal)||m.ReviveProof is not null)throw Bad("rejected_shape");return;}
  if(m.Code!="Revived"||m.ReviveProof is not{} p)throw Bad("revive_proof_missing");Validate(p.PreviousScope);
  if(p.PreviousWorldRevision<1||p.PreviousLifeSequence<1||p.PreviousLifeSequence==long.MaxValue||p.PreviousHealthRevision!=11||!Hex32(p.DeathNonce)||p.PreviousScope.MapEpoch==long.MaxValue||m.State.Scope.MapId!=p.PreviousScope.MapId||m.State.Scope.RuntimeMapId!=p.PreviousScope.RuntimeMapId||m.State.Scope.InstanceId!=p.PreviousScope.InstanceId||m.State.Scope.ConnectionGeneration!=p.PreviousScope.ConnectionGeneration||m.State.Scope.MapEpoch!=p.PreviousScope.MapEpoch+1||m.State.WorldRevision<=p.PreviousWorldRevision||m.State.LifeSequence!=p.PreviousLifeSequence+1||m.State.HealthRevision!=1||m.State.Hp!=MaximumHp||m.State.Cause is not null)throw Bad("revive_transition");
 }
 public static T Decode<T>(ReadOnlyMemory<byte> bytes)
 {
  if(typeof(T)!=typeof(NewPlayerHealthReviveRequest)&&typeof(T)!=typeof(NewPlayerHealthMessage))throw Bad("packet_type");
  if(bytes.Length is <1 or >MaximumBytes)throw Bad("packet_budget");
  using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=8});RequireShape(doc.RootElement,typeof(T)==typeof(NewPlayerHealthMessage)?"message":"request");
  var value=JsonSerializer.Deserialize<T>(bytes.Span,NewConfiguredWorldContract.Json)??throw Bad("packet_null");
  if(value is NewPlayerHealthReviveRequest r)Validate(r);else if(value is NewPlayerHealthMessage m)Validate(m);return value;
 }
 // Exact presence is distinct from semantic nullable values. Only Cause and ReviveProof
 // accept explicit null; no missing/defaulted fields, case aliases or unknown keys.
 private static void RequireShape(JsonElement e,string kind)
 {
  string[] names=kind switch {
   "scope"=>["connectionGeneration","mapId","runtimeMapId","mapEpoch","instanceId"],
   "cause"=>["damage","entityId","monsterGeneration","targetRevision","poseRevision"],
   "state"=>["scope","worldRevision","lifeSequence","healthRevision","hp","maxHp","phase","deathNonce","cause"],
   "request"=>["version","mode","requestId","scope","worldRevision","lifeSequence","healthRevision","deathNonce"],
   "proof"=>["previousScope","previousWorldRevision","previousLifeSequence","previousHealthRevision","deathNonce"],
   "message"=>["version","mode","requestId","accepted","code","state","reviveProof"],
   _=>throw Bad("shape_kind")};
  if(e.ValueKind!=JsonValueKind.Object)throw Bad("shape_object");
  var expected=new HashSet<string>(names,StringComparer.Ordinal);var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  foreach(var p in e.EnumerateObject())
  {
   if(!seen.Add(p.Name)||!expected.Remove(p.Name))throw Bad("shape_key");
   string? nested=p.Name switch {"scope" or "previousScope"=>"scope","state"=>"state","cause"=>"cause","reviveProof"=>"proof",_=>null};
   if(p.Value.ValueKind==JsonValueKind.Null){if(p.Name is not ("cause" or "reviveProof"))throw Bad("shape_null");}
   else if(nested is not null)RequireShape(p.Value,nested);
  }
  if(expected.Count!=0)throw Bad("shape_missing");
 }
 private static InvalidDataException Bad(string code)=>new("map_owned_player_health_"+code);
}

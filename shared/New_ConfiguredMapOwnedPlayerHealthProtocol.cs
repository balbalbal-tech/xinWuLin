using System.Text.Json;
namespace Jianxia2.Shared.ConfiguredWorld;

// Owned V4 bundle members only. Recognition here is not ownership: Host/Client must also bind
// the exact configured member, live session and observed entry. A Snapshot never transfers health.
// Explicit NEW session-only 100 HP / per-prototype contact damage (default 10). Not an original GS formula,
// not durable player HP, and never inferred from a monster presentation cue.
public static class NewConfiguredMapOwnedPlayerHealthProtocol
{
 // Existing capability ID names its default; damage comes only from validated server config.
 public const string Mode="NEW-map-owned-session-hp100-contact10-v2",ModeOption="--configured-world-player-health",ConfigurationOption="--configured-world-player-health-config";
 public const ushort ReviveRequest=63041,StateReply=63042;
 public const int Version=2,MaximumBytes=4096,MaximumHp=100,DefaultContactDamage=10,ReviveUnconfirmedMilliseconds=5000;
 public static bool Hex32(string? value)=>value is {Length:32}&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 public static void Validate(NewPlayerHealthScope s)
 {if(s is null||s.ConnectionGeneration<1||s.MapId is not (9 or 39 or 93)||s.RuntimeMapId!=1_000_000+s.MapId||s.MapEpoch<1||!Hex32(s.InstanceId))throw Bad("scope");}
 public static void Validate(NewPlayerHealthState s)
 {
  if(s is null)throw Bad("state_null");Validate(s.Scope);
  // No healing or growth. Each actual positive contact consumes one consecutive revision.
  // At least one HP is lost per contact, so a fresh 100HP life has at most100 contacts.
  if(s.WorldRevision<1||s.LifeSequence<1||s.HealthRevision is <1 or >101||s.MaxHp!=MaximumHp||s.Hp is <0 or >MaximumHp||s.HealthRevision==1&&s.Hp!=MaximumHp||s.HealthRevision>1&&s.Hp>MaximumHp-(s.HealthRevision-1)||s.Phase!=(s.Hp>0?"Alive":"Dead")||(s.Hp>0?s.DeathNonce!="":!Hex32(s.DeathNonce)))throw Bad("state_domain");
  if(s.Cause is{} c&&(s.HealthRevision==1||c.Damage is <1 or >MaximumHp||c.Damage>MaximumHp-s.Hp||c.EntityId==0||c.MonsterGeneration<1||c.TargetRevision<1||c.PoseRevision<1))throw Bad("damage_cause");
 }
 public static void Validate(NewPlayerHealthReviveRequest r)
 {
  if(r is null)throw Bad("request_null");Validate(r.Scope);
  if(r.Version!=Version||r.Mode!=Mode||r.RequestId<1||r.WorldRevision<1||r.LifeSequence<1||r.HealthRevision is <2 or >101||!Hex32(r.DeathNonce))throw Bad("revive_request");
 }
 public static void Validate(NewPlayerHealthMessage m)
 {
  if(m is null||m.Version!=Version||m.Mode!=Mode||m.RequestId<0||m.Code is not {Length:>0 and <=96})throw Bad("message");Validate(m.State);
  if(m.Code=="Transferred"){ValidateTransfer(m);return;}
  if(m.TransferProof is not null)throw Bad("unexpected_transfer_proof");
  if(m.RequestId==0){if(!m.Accepted||m.Code is not ("Snapshot" or "ContactDamage")||m.ReviveProof is not null||m.Code=="ContactDamage"&&m.State.Cause is null||m.Code=="Snapshot"&&m.State.Cause is not null)throw Bad("snapshot_shape");return;}
  if(!m.Accepted){if(!m.Code.StartsWith("Rejected:",StringComparison.Ordinal)||m.ReviveProof is not null)throw Bad("rejected_shape");return;}
  if(m.Code!="Revived"||m.ReviveProof is not{} p)throw Bad("revive_proof_missing");Validate(p.PreviousScope);
  if(p.PreviousWorldRevision<1||p.PreviousLifeSequence<1||p.PreviousLifeSequence==long.MaxValue||p.PreviousHealthRevision is <2 or >101||!Hex32(p.DeathNonce)||p.PreviousScope.MapEpoch==long.MaxValue||m.State.Scope.MapId!=p.PreviousScope.MapId||m.State.Scope.RuntimeMapId!=p.PreviousScope.RuntimeMapId||m.State.Scope.InstanceId!=p.PreviousScope.InstanceId||m.State.Scope.ConnectionGeneration!=p.PreviousScope.ConnectionGeneration||m.State.Scope.MapEpoch!=p.PreviousScope.MapEpoch+1||m.State.WorldRevision<=p.PreviousWorldRevision||m.State.LifeSequence!=p.PreviousLifeSequence+1||m.State.HealthRevision!=1||m.State.Hp!=MaximumHp||m.State.Cause is not null)throw Bad("revive_transition");
 }
 public static void Validate(NewPlayerHealthTransferProof p)
 {
  if(p is null)throw Bad("transfer_null");Validate(p.PreviousScope);Validate(p.DestinationScope);
  if(p.Sequence<1||!Hex64(p.BundleIdentity)||!Hex64(p.SourceMemberIdentity)||!Hex64(p.TargetMemberIdentity)||p.SourceMemberIdentity==p.TargetMemberIdentity||p.PortalKey is not {Length:>0 and <=256}||p.PortalKey.Trim()!=p.PortalKey||p.PortalKey.Any(char.IsControl)||p.PreviousWorldRevision<1||p.PreviousWorldRevision==long.MaxValue||p.PreviousScope.MapEpoch==long.MaxValue||p.LifeSequence<1||p.HealthRevision is <1 or >100||p.Hp is <1 or >MaximumHp||p.MaxHp!=MaximumHp||p.DestinationScope.ConnectionGeneration!=p.PreviousScope.ConnectionGeneration||p.DestinationScope.MapId==p.PreviousScope.MapId||p.DestinationScope.MapEpoch!=p.PreviousScope.MapEpoch+1||p.DestinationWorldRevision!=p.PreviousWorldRevision+1)throw Bad("transfer_domain");
  Validate(new NewPlayerHealthState(p.PreviousScope,p.PreviousWorldRevision,p.LifeSequence,p.HealthRevision,p.Hp,p.MaxHp,"Alive",""));
 }
 private static void ValidateTransfer(NewPlayerHealthMessage m)
 {
  if(m.RequestId!=0||!m.Accepted||m.ReviveProof is not null||m.TransferProof is not{} p)throw Bad("transfer_shape");Validate(p);
  if(m.State.Scope!=p.DestinationScope||m.State.WorldRevision!=p.DestinationWorldRevision||m.State.LifeSequence!=p.LifeSequence||m.State.HealthRevision!=p.HealthRevision||m.State.Hp!=p.Hp||m.State.MaxHp!=p.MaxHp||m.State.Phase!="Alive"||m.State.DeathNonce!=""||m.State.Cause is not null)throw Bad("transfer_health_preservation");
 }
 private static bool Hex64(string? value)=>value is {Length:64}&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 public static T Decode<T>(ReadOnlyMemory<byte> bytes)
 {
  if(typeof(T)!=typeof(NewPlayerHealthReviveRequest)&&typeof(T)!=typeof(NewPlayerHealthMessage))throw Bad("packet_type");
  if(bytes.Length is <1 or >MaximumBytes)throw Bad("packet_budget");
  using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=8});RequireShape(doc.RootElement,typeof(T)==typeof(NewPlayerHealthMessage)?"message":"request");
  var value=JsonSerializer.Deserialize<T>(bytes.Span,NewConfiguredWorldContract.Json)??throw Bad("packet_null");
  if(value is NewPlayerHealthReviveRequest r)Validate(r);else if(value is NewPlayerHealthMessage m)Validate(m);return value;
 }
 // Exact presence is distinct from semantic nullable values. Only Cause/ReviveProof/TransferProof
 // accept explicit null; no missing/defaulted fields, case aliases or unknown keys.
 private static void RequireShape(JsonElement e,string kind)
 {
  string[] names=kind switch {
   "scope"=>["connectionGeneration","mapId","runtimeMapId","mapEpoch","instanceId"],
   "cause"=>["damage","entityId","monsterGeneration","targetRevision","poseRevision"],
   "state"=>["scope","worldRevision","lifeSequence","healthRevision","hp","maxHp","phase","deathNonce","cause"],
   "request"=>["version","mode","requestId","scope","worldRevision","lifeSequence","healthRevision","deathNonce"],
   "proof"=>["previousScope","previousWorldRevision","previousLifeSequence","previousHealthRevision","deathNonce"],
   "transfer"=>["sequence","bundleIdentity","sourceMemberIdentity","targetMemberIdentity","portalKey","previousScope","previousWorldRevision","lifeSequence","healthRevision","hp","maxHp","destinationScope","destinationWorldRevision"],
   "message"=>["version","mode","requestId","accepted","code","state","reviveProof","transferProof"],
   _=>throw Bad("shape_kind")};
  if(e.ValueKind!=JsonValueKind.Object)throw Bad("shape_object");
  var expected=new HashSet<string>(names,StringComparer.Ordinal);var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  foreach(var p in e.EnumerateObject())
  {
   if(!seen.Add(p.Name)||!expected.Remove(p.Name))throw Bad("shape_key");
   string? nested=p.Name switch {"scope" or "previousScope" or "destinationScope"=>"scope","state"=>"state","cause"=>"cause","reviveProof"=>"proof","transferProof"=>"transfer",_=>null};
   if(p.Value.ValueKind==JsonValueKind.Null){if(p.Name is not ("cause" or "reviveProof" or "transferProof"))throw Bad("shape_null");}
   else if(nested is not null)RequireShape(p.Value,nested);
  }
  if(expected.Count!=0)throw Bad("shape_missing");
 }
 private static InvalidDataException Bad(string code)=>new("map_owned_player_health_"+code);
}

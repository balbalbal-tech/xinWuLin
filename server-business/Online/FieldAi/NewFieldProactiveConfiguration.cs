using System.Text.Json;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
// Independent NEW server-only rule. No GS coordinate/tick conversion or old-root migration.
internal sealed class NewFieldProactiveConfiguration
{
 internal const string Option="--configured-world-field-proactive",Profile="NEW-map93-owner-proactive-fresh-v1",InterruptProfile="NEW-map93-owner-proactive-interrupt-fresh-v1",EnrageProfile="NEW-map93-owner-proactive-interrupt-enrage25-fresh-v1";
 internal const string PatrolProfile="NEW-map93-owner-proactive-patrol-fresh-v1";
 internal const string PatrolAssistProfile="NEW-map93-owner-patrol-assist-fresh-v1";
 internal const string HitDisplacementProfile="NEW-map93-owner-hit-displacement-fresh-v1";
 readonly string selectedProfile;internal bool RequiresHitInterrupt=>selectedProfile is InterruptProfile or EnrageProfile;
 internal bool Enabled{get;}internal NewFieldProactiveOptions Options{get;}
 NewMapScopedFieldPolicyBundle? bundle;
 internal string Canonical=>selectedProfile==PatrolAssistProfile?JsonSerializer.Serialize(new{version=4,profile=selectedProfile,enabled=Enabled,mapId=93,prototypeId=2009,vision=Options.Vision,intervalMilliseconds=Options.IntervalMilliseconds,patrolRadius=1,patrolIntervalMilliseconds=250,assistRadius=6,maximumAssistants=2}):selectedProfile==HitDisplacementProfile?JsonSerializer.Serialize(new{version=3,profile=selectedProfile,enabled=Enabled,mapId=93,prototypeId=2009,vision=Options.Vision,intervalMilliseconds=Options.IntervalMilliseconds,hitDisplacementDistance=0.5}):selectedProfile==PatrolProfile?JsonSerializer.Serialize(new{version=2,profile=selectedProfile,enabled=Enabled,mapId=93,prototypeId=2009,vision=Options.Vision,intervalMilliseconds=Options.IntervalMilliseconds,patrolRadius=1,patrolIntervalMilliseconds=250}):JsonSerializer.Serialize(new{version=1,profile=selectedProfile,enabled=Enabled,mapId=93,prototypeId=2009,vision=Options.Vision,intervalMilliseconds=Options.IntervalMilliseconds});
 private NewFieldProactiveConfiguration(string profile,bool enabled,double vision,int interval){selectedProfile=profile;Options=new(enabled,vision,interval,profile==EnrageProfile,enabled&&(profile==PatrolProfile||profile==PatrolAssistProfile),enabled&&profile==HitDisplacementProfile,enabled&&profile==PatrolAssistProfile);Options.Validate();Enabled=enabled;}
 internal static NewFieldProactiveConfiguration Parse(ReadOnlyMemory<byte> bytes)
 {
  if(bytes.Length is <1 or >4096)throw new InvalidDataException("NEW_proactive_config_budget");
  if(bytes.Span.StartsWith(new byte[]{239,187,191}))bytes=bytes[3..];
  using var d=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=3});var r=d.RootElement;
  bool assist=r.ValueKind==JsonValueKind.Object&&r.TryGetProperty("profile",out var assistProfile)&&assistProfile.GetString()==PatrolAssistProfile;
  bool patrol=r.ValueKind==JsonValueKind.Object&&r.TryGetProperty("profile",out var profile)&&profile.GetString()==PatrolProfile;
  bool displacement=r.ValueKind==JsonValueKind.Object&&r.TryGetProperty("profile",out var effectProfile)&&effectProfile.GetString()==HitDisplacementProfile;
  string[] keys=["version","profile","enabled","mapId","prototypeId","vision","intervalMilliseconds"];
  if(assist)keys=[..keys,"patrolRadius","patrolIntervalMilliseconds","assistRadius","maximumAssistants"];
  if(patrol)keys=[..keys,"patrolRadius","patrolIntervalMilliseconds"];
  if(displacement)keys=[..keys,"hitDisplacementDistance"];
  if(r.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("NEW_proactive_config_object");
  var seen=new HashSet<string>(StringComparer.Ordinal);foreach(var p in r.EnumerateObject())if(!seen.Add(p.Name)||!keys.Contains(p.Name,StringComparer.Ordinal))throw new InvalidDataException("NEW_proactive_config_keys");
  if(!seen.SetEquals(keys)||r.GetProperty("version").GetInt32()!=(assist?4:displacement?3:patrol?2:1)||r.GetProperty("profile").GetString() is not (Profile or InterruptProfile or EnrageProfile or PatrolProfile or HitDisplacementProfile or PatrolAssistProfile)||r.GetProperty("mapId").GetInt32()!=93||r.GetProperty("prototypeId").GetInt32()!=2009||r.GetProperty("enabled").ValueKind is not(JsonValueKind.True or JsonValueKind.False))throw new InvalidDataException("NEW_proactive_config_scope");
  if(assist&&(r.GetProperty("patrolRadius").GetInt32()!=1||r.GetProperty("patrolIntervalMilliseconds").GetInt32()!=250||r.GetProperty("assistRadius").GetDouble()!=6||r.GetProperty("maximumAssistants").GetInt32()!=2))throw new InvalidDataException("NEW_patrol_assist_fixed_rule_identity");
  if(patrol&&(r.GetProperty("patrolRadius").GetInt32()!=1||r.GetProperty("patrolIntervalMilliseconds").GetInt32()!=250))throw new InvalidDataException("NEW_patrol_fixed_rule_identity");
  if(displacement&&r.GetProperty("hitDisplacementDistance").GetDouble()!=0.5)throw new InvalidDataException("NEW_hit_displacement_fixed_rule_identity");
  return new(r.GetProperty("profile").GetString()!,r.GetProperty("enabled").GetBoolean(),r.GetProperty("vision").GetDouble(),r.GetProperty("intervalMilliseconds").GetInt32());
 }
 internal static NewFieldProactiveConfiguration LoadFile(string path)
 {
  if(!Path.IsPathFullyQualified(path))throw new InvalidDataException("NEW_proactive_absolute_config");
  for(string? p=path;p is not null;p=Path.GetDirectoryName(p))if((File.Exists(p)||Directory.Exists(p))&&(File.GetAttributes(p)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("NEW_proactive_regular_config");
  using var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);if(f.Length is <1 or >4096)throw new InvalidDataException("NEW_proactive_config_budget");var b=new byte[(int)f.Length];f.ReadExactly(b);if(f.ReadByte()!=-1)throw new InvalidDataException("NEW_proactive_config_changed");return Parse(b);
 }
 internal void BindBundle(NewMapScopedFieldPolicyBundle owned,NewFieldPlayerHealthConfiguration health)
 {
  if(!Enabled||bundle is not null||!owned.Enabled||!health.Enabled||!health.IsMapOwned||!health.WindupImpactEnabled||health.HitInterruptEnabled!=RequiresHitInterrupt)throw new InvalidDataException("NEW_proactive_v4_owned_windup_health_required");
  health.RequireBundle(owned);var m=owned.RequireMap(93);var eligible=m.Actors.Values.Where(s=>s.Identity.PrototypeId==2009&&s.Source.ModelId==4343&&s.Rule.MotionKind=="NEW-Chase"&&s.Rule.Attack is not null).ToArray();
  if(eligible.Length==0||eligible.Any(s=>Options.Vision>s.Rule.LeashRange))throw new InvalidDataException("NEW_proactive_canonical_scope");if(Options.EnrageAtQuarterHealth&&eligible.Any(s=>s.Rule.Attack!.CooldownMilliseconds!=1500||s.Rule.Attack.WindupMilliseconds!=500))throw new InvalidDataException("NEW_enrage_exact_base_timing");bundle=owned;
 }
 internal NewFieldProactiveOptions ForMember(NewMapScopedFieldPolicySet member)
 {if(bundle is null||!ReferenceEquals(bundle.RequireMap(member.MapId),member))throw new InvalidOperationException("NEW_proactive_exact_member");return member.MapId==93?Options:new();}
 internal string WrapIdentity(string existing)=>Enabled?JsonSerializer.Serialize(new{version=1,profile=selectedProfile,configuration=Canonical,baseIdentity=existing})+"\n":existing;
 // Read-only BEFORE durability probes, leases, token or aggregate open/create. No rewrite.
 internal static void PreflightRoot(string root,NewFieldProactiveConfiguration? configured)
 {
  if(!Directory.Exists(root)||!Directory.EnumerateFileSystemEntries(root).Any())return;
  string marker=Path.Combine(root,NewConfiguredManualLevelWorldSave.Marker);
  if(!File.Exists(marker)){if(configured?.Enabled==true)throw new InvalidDataException("NEW_proactive_requires_separate_fresh_root");return;}
  using var f=new FileStream(marker,FileMode.Open,FileAccess.Read,FileShare.Read);if(f.Length is <1 or >4096)throw new InvalidDataException("NEW_proactive_marker_budget");var b=new byte[(int)f.Length];f.ReadExactly(b);using var d=JsonDocument.Parse(b);var r=d.RootElement;
  bool active=r.TryGetProperty("profile",out var p)&&p.ValueKind==JsonValueKind.String&&p.GetString() is Profile or InterruptProfile or EnrageProfile or PatrolProfile or HitDisplacementProfile or PatrolAssistProfile;
  if(configured?.Enabled==true){if(!active||p.GetString()!=configured.selectedProfile||!r.TryGetProperty("configuration",out var c)||c.ValueKind!=JsonValueKind.String||c.GetString()!=configured.Canonical)throw new InvalidDataException("NEW_proactive_requires_separate_fresh_root");}
  else if(active)throw new InvalidDataException("NEW_proactive_root_requires_exact_configuration");
 }
}

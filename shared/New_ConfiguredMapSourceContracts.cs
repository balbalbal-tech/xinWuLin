using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace Jianxia2.Shared.ConfiguredWorld;

/// <summary>Explicit opt-in source association, never map availability or original travel permission.</summary>
public sealed class NewConfiguredMapSourceContracts
{
 public const string LaunchOption="--configured-world-source-contract";
 public const string Policy="NEW-explicit-map-source-contract-v1";
 public const string OriginalTeleportPolicy="ORIGINAL-worlddb-teleport-point-v1";
 public const string SchemaRevision="10997606fbcb870f23762487239e6a5fa9f7db72";
 public const string ResourceRevision="80d85636b0cd82bd5f334a2a6a360f507f4abdb7";
 public const string Worlddb="53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7";
 private const string DecodedNavigation="54ff4a611d71b02bfb913c7ac2f0d43dce63cfc8d35de7729627201f388fc5a8";
 private const string CompressedNavigation="53f2247d6461a268f110ccba303dd4555a3c9e7fb8f22213294115535acae130";
 private const string RawNavigation="6387e13f67887ca515f8aaf0242ae15cc1caa2599fc5bda0d8c4cd4da16fde7f";
 private sealed record MapSource(uint ClientMapId,uint SceneId,string ResourceName,string Repository,string ResourceRevision,string WorlddbSha256,uint TeleportPointId,uint MapType,double EntryX,[property:System.Text.Json.Serialization.JsonRequired] double EntryY,double EntryZ,string EntryPolicy,string NavigationPayloadSha256);
 private sealed record FileContract(int Version,string Policy,string CatalogSchemaRevision,MapSource[] Maps);
 private readonly MapSource source;
 public string IdentitySha256{get;}
 private NewConfiguredMapSourceContracts(MapSource source,string identity){this.source=source;IdentitySha256=identity;}
 /// <summary>Explicit local snapshot for either process. Never discovers or creates a contract.</summary>
 public static string? LaunchSelection(IReadOnlyDictionary<string,string> options)
 {
  if(!options.TryGetValue(LaunchOption,out var path))return null;
  var allowed=new HashSet<string>(StringComparer.Ordinal){LaunchOption,"--configured-world-profile","--configured-world-config","--configured-world-assets","--configured-world-population","--configured-world-token-file","--configured-world-start-map","--data-dir","--port",NewConfiguredWorldNavigationUseParser.Option};
  if(options.Keys.Any(k=>!allowed.Contains(k))||NewConfiguredWorldNavigationUseParser.Parse(options.GetValueOrDefault(NewConfiguredWorldNavigationUseParser.Option))!=NewConfiguredWorldNavigationUse.NativeOnly)throw Bad("launch_native_only");
  if(!Path.IsPathFullyQualified(path))throw Bad("absolute_path_required");
  return Path.GetFullPath(path);
 }
 public static NewConfiguredMapSourceContracts Load(string path)
 {
  if(!Path.IsPathFullyQualified(path))throw Bad("absolute_path_required");
  using var file=File.OpenRead(path);
  if(file.Length is <1 or >16384)throw Bad("budget");
  var bytes=new byte[(int)file.Length];file.ReadExactly(bytes);
  if(file.ReadByte()!=-1)throw Bad("file_changed");
  return Compile(bytes);
 }
 public static NewConfiguredMapSourceContracts Compile(ReadOnlyMemory<byte> input)
 {
  if(input.Length is <1 or >16384)throw Bad("budget");
  byte[] bytes=NewConfiguredJsonInput.Snapshot(input);NewConfiguredJsonInput.ValidateObject(bytes,8);
  FileContract file;try{file=JsonSerializer.Deserialize<FileContract>(bytes,NewConfiguredWorldContract.Json)??throw Bad("null");}catch(JsonException e){throw new InvalidDataException("map_source_contract_json",e);}
  if(file.Version!=1||file.Policy!=Policy||file.CatalogSchemaRevision!=SchemaRevision||file.Maps is not{Length:1}||file.Maps[0] is null)throw Bad("scope");
  var s=file.Maps[0];
  if(s.ClientMapId!=518||s.SceneId!=518||s.ResourceName!="10518_tianlao"||s.Repository!="balbalbal-tech/jx2Res"||s.ResourceRevision!=ResourceRevision||s.WorlddbSha256!=Worlddb||s.TeleportPointId!=759||s.MapType!=1||s.EntryX!=26.525400161743164||s.EntryY!=0||s.EntryZ!=35.26380157470703||s.EntryPolicy!=OriginalTeleportPolicy||s.NavigationPayloadSha256!=DecodedNavigation)throw Bad("source_pin");
  return new(s,NewConfiguredJsonInput.SemanticIdentity(bytes,8));
 }
 public void ValidateConfiguration(NewConfiguredWorldConfiguration c)
 {
  if(c.Maps is null||c.Maps.Any(r=>r is null)||c.Version!=1||c.Profile!=NewConfiguredWorldContract.Profile||c.UnityRevision!=SchemaRevision||c.WorlddbSha256!=Worlddb||c.OriginalGsPairingRecovered)throw Bad("catalog_provenance");
  var rows=c.Maps.Where(r=>r.ClientMapId==source.ClientMapId).ToArray();if(rows.Length!=1)throw Bad("catalog_member");var row=rows[0];
  if(row.RuntimeMapId!=1000518||row.SceneId!=source.SceneId||row.ResourceName!=source.ResourceName||row.ExperimentalNavigation is not null)throw Bad("catalog_identity");
 }
 public bool AppliesTo(uint clientMapId)=>clientMapId==source.ClientMapId;
 // Navigation/source association is not original prison entry or release eligibility.
 // No source rule granting ordinary travel has been recovered for518.
 public static bool RequiresTravelAdmission(uint clientMapId)=>clientMapId==518;
 public const string TravelAdmissionPending="original_travel_eligibility_unverified";
 public void ValidateEntry(NewConfiguredMap row)
 {
  if(!AppliesTo(row.ClientMapId)||row.EntryPolicy!=source.EntryPolicy||row.EntryX!=source.EntryX||row.EntryZ!=source.EntryZ||row.NavigationSha256!=CompressedNavigation)throw Bad("entry_binding");
 }
 public string ResourceRevisionFor(NewConfiguredMap row,string legacyRevision)=>AppliesTo(row.ClientMapId)?source.ResourceRevision:legacyRevision;
 public void ValidateNavigation(NewConfiguredMap row,ReadOnlySpan<byte> decoded,JsonElement root)
 {
  if(!AppliesTo(row.ClientMapId))return;
  if(Convert.ToHexString(SHA256.HashData(decoded)).ToLowerInvariant()!=source.NavigationPayloadSha256)throw Bad("navigation_payload");
  var nav=root.GetProperty("navigation");var origin=nav.GetProperty("source");var spawn=nav.GetProperty("spawn");var provenance=nav.GetProperty("spawnProvenance");
  if(origin.GetProperty("repository").GetString()!=source.Repository||origin.GetProperty("commit").GetString()!=source.ResourceRevision||origin.GetProperty("sha256").GetString()!=RawNavigation||spawn.GetArrayLength()!=2||spawn[0].GetDouble()!=source.EntryX||spawn[1].GetDouble()!=source.EntryZ||provenance.GetProperty("teleportPointId").GetUInt32()!=source.TeleportPointId||provenance.GetProperty("mapId").GetUInt32()!=source.ClientMapId||provenance.GetProperty("worlddbSha256").GetString()!=source.WorlddbSha256||provenance.GetProperty("sourceY").GetDouble()!=source.EntryY)throw Bad("navigation_provenance");
 }
 /// <summary>Shared startup identity recipe, not resource validation or runtime admission.
 /// Callers supply identities of the actual loaded native navigation snapshots.</summary>
 public string CatalogIdentity(ReadOnlyMemory<byte> configuration,IReadOnlyDictionary<uint,string> navigationIdentities)
 {
  ArgumentNullException.ThrowIfNull(navigationIdentities);
  if(configuration.Length is <1 or >4*1024*1024)throw Bad("configuration_budget");
  byte[] bytes=NewConfiguredJsonInput.Snapshot(configuration);NewConfiguredJsonInput.ValidateObject(bytes,16);
  NewConfiguredWorldConfiguration c;
  try{c=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(bytes,NewConfiguredWorldContract.Json)??throw Bad("configuration_null");}
  catch(JsonException e){throw new InvalidDataException("map_source_contract_configuration_json",e);}
  ValidateConfiguration(c);
  if(c.Maps.Length>NewConfiguredWorldContract.MaximumMaps||c.Maps.Select(r=>r.ClientMapId).Distinct().Count()!=c.Maps.Length||c.Maps.Any(r=>r.ExperimentalNavigation is not null))throw Bad("identity_scope");
  var expected=new HashSet<uint>();
  foreach(var row in c.Maps)
  {
   NewConfiguredWorldNavigationPolicy.ValidateSelection(row,c.Profile,c.UnityRevision);
   if(row.Availability==NewConfiguredWorldContract.NavigationReady)
   {if(AppliesTo(row.ClientMapId))ValidateEntry(row);expected.Add(row.ClientMapId);}
   else if(row.Availability is not("NotConverted" or "SourceReferenceConversionFailed"))throw Bad("identity_availability");
  }
  var snapshot=navigationIdentities.ToDictionary(p=>p.Key,p=>p.Value);
  if(expected.Count==0||!expected.SetEquals(snapshot.Keys))throw Bad("identity_navigation_set");
  if(snapshot.Values.Any(v=>v is null||v.Length!=64||v.Any(c=>!char.IsAsciiHexDigit(c)||char.IsUpper(c))))throw Bad("identity_navigation_digest");
  return BindCatalogIdentity(NewConfiguredJsonInput.CatalogIdentity(bytes,NewConfiguredWorldNavigationUse.NativeOnly,snapshot));
 }
 // Shared client/server calculation. No current launch path opts into this domain.
 public string BindCatalogIdentity(string legacySemanticIdentity)
 {
  if(legacySemanticIdentity.Length!=64||legacySemanticIdentity.Any(c=>!char.IsAsciiHexDigit(c)))throw Bad("catalog_identity_digest");
  return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Policy+"\n"+legacySemanticIdentity+"\n"+IdentitySha256))).ToLowerInvariant();
 }
 private static InvalidDataException Bad(string reason)=>new("map_source_contract_"+reason);
}

using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.World;
namespace Jianxia2.Tools.MapRecovery;

/// <summary>Offline source-bundle preflight, never an admission override or a travel grant.</summary>
public static class Map518AdmissionCandidate
{
 public const string BundleRevision="80d85636b0cd82bd5f334a2a6a360f507f4abdb7";
 public const string SchemaRevision="10997606fbcb870f23762487239e6a5fa9f7db72";
 public const string Worlddb="53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7";
 public sealed record Result(uint ClientMapId,int RuntimeMapId,uint SceneId,uint ResourceId,uint TeleportPointId,double X,double Y,double Z,string BundleSourceRevision,string CatalogSchemaRevision,bool FormalAdmissionAllowed,bool OriginalTravelEligibilityVerified,string[] RemainingGates);
 public static Result Validate(JsonElement map,JsonElement navigation,JsonElement ground,JsonElement rendering,JsonElement originalEntry,NewConfiguredWorldConfiguration configuration)
 {
  void Require(bool b,string reason){if(!b)throw new InvalidDataException("map518_candidate_"+reason);}
  NewMapBundleIdentityContract.Validate(map,navigation,ground,rendering,"Assets/AssetUse/Scene/10518_tianlao.unity",10518);
  Require(map.GetProperty("sourceCommit").GetString()==BundleRevision,"bundle_revision");
  Require(configuration.Version==1&&configuration.Profile==NewConfiguredWorldContract.Profile&&configuration.UnityRevision==SchemaRevision&&configuration.WorlddbSha256==Worlddb&&!configuration.OriginalGsPairingRecovered,"catalog_provenance");
  var rows=configuration.Maps.Where(r=>r.ClientMapId==518).ToArray();Require(rows.Length==1,"unique_catalog_row");var row=rows[0];
  Require(row.RuntimeMapId==1000518&&row.SceneId==518&&row.ResourceName=="10518_tianlao","catalog_identity");
  Require(row.Availability=="SourceReferenceConversionFailed"&&row.NavigationSha256 is null&&row.EntryX is null&&row.EntryZ is null&&row.EntryPolicy is null&&row.ExperimentalNavigation is null,"catalog_must_remain_disabled");
  bool denied=false;try{NewConfiguredWorldNavigationPolicy.RequireRuntimeAdmission(row);}catch(InvalidDataException){denied=true;}Require(denied,"production_admission_must_reject");
  Require(originalEntry.GetProperty("clientMapId").GetUInt32()==518&&originalEntry.GetProperty("sourceWorlddbSha256").GetString()==Worlddb&&!originalEntry.GetProperty("travelEligibilityVerified").GetBoolean()&&!originalEntry.GetProperty("mapOpened").GetBoolean(),"source_entry_provenance");
  Require(originalEntry.GetProperty("sourceRevision").GetString()==BundleRevision&&originalEntry.GetProperty("schemaRevision").GetString()==SchemaRevision,"entry_revision_roles");
  var tp=originalEntry.GetProperty("teleportPoint");var mi=originalEntry.GetProperty("mapInfo");var scene=originalEntry.GetProperty("sceneInfo");
  Require(tp.GetProperty("Id").GetUInt32()==759&&tp.GetProperty("map_id").GetUInt32()==518&&tp.GetProperty("map_type").GetInt32()==1,"teleport_identity");
  Require(mi.GetProperty("Id").GetUInt32()==518&&mi.GetProperty("sceneId").GetUInt32()==518&&scene.GetProperty("sceneId").GetUInt32()==518&&scene.GetProperty("strSceneFile").GetString()=="worlds/maincity/10518_tianlao","source_scene_identity");
  double x=tp.GetProperty("x").GetDouble(),y=tp.GetProperty("y").GetDouble(),z=tp.GetProperty("z").GetDouble();
  Require(x==26.525400161743164&&y==0&&z==35.26380157470703,"original_entry_exact");
  var nav=navigation.GetProperty("navigation");var spawn=nav.GetProperty("spawn");var provenance=nav.GetProperty("spawnProvenance");
  Require(spawn.GetArrayLength()==2&&spawn[0].GetDouble()==x&&spawn[1].GetDouble()==z&&provenance.GetProperty("teleportPointId").GetInt32()==759&&provenance.GetProperty("mapId").GetInt32()==518&&provenance.GetProperty("worlddbSha256").GetString()==Worlddb&&provenance.GetProperty("sourceY").GetDouble()==y,"navigation_entry_binding");
  Require(nav.GetProperty("source").GetProperty("sha256").GetString()==originalEntry.GetProperty("sourceNavigationRawSha256").GetString(),"source_navigation_binding");
  var native=NavigationMesh.FromJson(nav);Require(native.IsNative&&native.Contains((float)x,(float)z),"native_entry_containment");
  Require(SourceGroundSampler.FromJson(ground).TrySampleActorGround(new((float)x,(float)y,(float)z),out float hit)&&hit==y,"source_entry_ground");
  Require(rendering.GetProperty("animations").EnumerateObject().Count()==5&&rendering.GetProperty("draws").EnumerateArray().Count(d=>d.TryGetProperty("animation",out _))==55,"animated_bundle_required");
  return new(518,1000518,518,10518,759,x,y,z,BundleRevision,SchemaRevision,false,false,["Real rendered-image acceptance is blocked; headless checks are not visual acceptance.","Original prison entry/release eligibility and enabling NPC/script are not established.","Production bundle installation and client/server admission require an explicit reviewed integration.","NEW runtime ID1000518 is not an original GS map association."]);
 }
}

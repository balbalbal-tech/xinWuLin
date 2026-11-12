using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.World;
if(args.Length!=2)throw new ArgumentException("pins new-report");
using var pins=JsonDocument.Parse(File.ReadAllBytes(args[0]));
byte[] Read(string key){var p=pins.RootElement.GetProperty(key);byte[] b=File.ReadAllBytes(p.GetProperty("path").GetString()!);if(b.Length!=p.GetProperty("bytes").GetInt32()||Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant()!=p.GetProperty("sha256").GetString())throw new InvalidDataException("input_pin");return b;}
var checks=new List<string>();var negatives=new List<object>();
void Pass(string n){checks.Add(n);Console.WriteLine("CHECK "+n);}
void Require(bool b,string n){if(!b)throw new InvalidDataException(n);Pass(n);}
void Reject(string n,Action a,string exact){try{a();}catch(InvalidDataException e)when(e.Message==exact){negatives.Add(new{name=n,error=exact});Pass(n);return;}throw new InvalidDataException("wrong_negative:"+n);}
var config=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(Read("configuration"),NewConfiguredWorldContract.Json)!;var row=config.Maps.Single(x=>x.ClientMapId==25);
NewConfiguredWorldNavigationPolicy.ValidateSelection(row,config.Profile,config.UnityRevision);NewConfiguredWorldNavigationPolicy.RequireRuntimeAdmission(row);Pass("real_native25_selection_not_catalog");
using var map=JsonDocument.Parse(NewConfiguredJsonInput.Snapshot(Read("map.json")));
byte[] navBytes=Read("navigation.json.gz");Require(Convert.ToHexString(SHA256.HashData(navBytes)).ToLowerInvariant()==row.NavigationSha256,"native_navigation_raw_config_pin");
using var nav=NewMapBundleIdentityContract.ParseSidecar(navBytes);using var ground=NewMapBundleIdentityContract.ParseSidecar(Read("ground.json.gz"));using var render=NewMapBundleIdentityContract.ParseSidecar(Read("rendering.json.gz"));
NewMapBundleIdentityContract.Validate(map.RootElement,nav.RootElement,ground.RootElement,render.RootElement,"Assets/AssetUse/Scene/10025_quanzhou.unity",10025);Pass("real_four_core_identity_contract");
Reject("wrong_resource_identity",()=>NewMapBundleIdentityContract.Validate(map.RootElement,nav.RootElement,ground.RootElement,render.RootElement,null,10008),"new_map_bundle_resource_id");
Reject("wrong_expected_scene",()=>NewMapBundleIdentityContract.Validate(map.RootElement,nav.RootElement,ground.RootElement,render.RootElement,"Assets/AssetUse/Scene/10008_quanzhoufuxi.unity",10025),"new_map_bundle_expected_scene");
var navigation=NavigationMesh.FromJson(nav.RootElement.GetProperty("navigation"));Require(navigation.IsNative,"production_native_navigation_parsed");
var sampler=SourceGroundSampler.FromJson(ground.RootElement);var entry=NewConfiguredWorldNavigationPolicy.ConfiguredEntry(row);var samples=new List<object>();
foreach(var d in new[]{(0d,0d),(.05,0d),(-.05,0d),(0d,.05),(0d,-.05),(.05,.05),(.05,-.05),(-.05,.05),(-.05,-.05)}){double x=entry.X+d.Item1,z=entry.Z+d.Item2;if(!navigation.Contains((float)x,(float)z)||!sampler.TrySampleActorGround(new((float)x,0,(float)z),out float y)||!float.IsFinite(y))throw new InvalidDataException("configured25_entry_ground_coverage");samples.Add(new{x,z,groundY=y});}Pass("configured_default_entry_ground9");
var declared=map.RootElement.GetProperty("textures").EnumerateObject().ToArray();Require(declared.Length==887&&declared.Select(x=>x.Value.GetProperty("sha256").GetString()).Distinct().Count()==873,"texture_declarations_only_887_873");
var spawn=nav.RootElement.GetProperty("navigation").GetProperty("spawn");Require(entry.X!=spawn[0].GetDouble()||entry.Z!=spawn[1].GetDouble(),"configured_entry_not_legacy_camp_spawn");
using(var f=new FileStream(args[1],FileMode.CreateNew))JsonSerializer.Serialize(f,new{scope="MAP25_REAL_FOUR_CORE_CONFIGURED_ENTRY_CPU_ONLY",checks,negatives,samples,sampler.ShapeCount,sampler.SurfaceCount,configuredEntry=new{x=entry.X,z=entry.Z},legacySpawn=new{x=spawn[0].GetDouble(),z=spawn[1].GetDouble()},declaredTextureTargets=887,declaredUniqueContent=873,textureBytesVerified=false,textureDecoded=false,mapLoaded=false,fullCatalog=false,playerEntry=false,storeStarted=false},new JsonSerializerOptions{WriteIndented=true});
Console.WriteLine("PASS MAP25 FOUR CORE CPU ONLY");

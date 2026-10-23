using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.SourceMapDefinitions;
using Jianxia2.MobileMetric;
internal static class SingleMapDomainChecks
{
 static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
 static byte[] Read(string path,int limit){using var s=File.OpenRead(path);if(s.Length is <1||s.Length>limit)throw new InvalidDataException("test_input_budget");using var m=new MemoryStream();byte[] b=new byte[Math.Min(limit+1,65536)];int n;while((n=s.Read(b,0,Math.Min(b.Length,limit+1-(int)m.Length)))>0){m.Write(b,0,n);if(m.Length>limit)throw new InvalidDataException("test_input_budget");}return m.ToArray();}
 internal static int Run(string[] args)
 {
  if(args.Length!=5)throw new ArgumentException("--single-map-domain definitions config navigation result");
  int checks=0;var refusals=new List<string>();void Check(bool ok,string label){checks++;if(!ok)throw new InvalidDataException(label);}
  void Reject(Action f,string label){try{f();}catch(ArgumentException){refusals.Add(label);return;}catch(InvalidDataException){refusals.Add(label);return;}throw new InvalidDataException("accepted:"+label);}
  string root=args[1];var defs=SourceMapDefinitionCompiler.Compile(new(Read(Path.Combine(root,"raw/maps__map_list.ini"),16000000),Read(Path.Combine(root,"raw/servercfg.ini"),16000000),Read(Path.Combine(root,"raw/maps__worldset_1.ini"),16000000),Read(Path.Combine(root,"effective-map-catalog.json"),16000000)));
  byte[] config=Read(args[2],32768),nav=Read(args[3],64000000);SourceSingleMapDisplayPlan Compile(byte[] b)=>SourceRuntimeMapBindingCompiler.CompileSingleMapPlan(b,Sha(b),defs,nav);
  var plan=Compile(config);
  Check(plan.Identity.Domain==SourceSingleMapDisplayProfile.PlanDomain&&!plan.RuntimeActivationSupported&&!plan.RuntimeReady,"phase_a_never_runtime_ready");
  Check(!plan.EnablesTravel&&!plan.EnablesCombat&&!plan.EnablesTasks&&plan.PlayerCapacity==1&&plan.RetainedFixtureCount==0,"strict_declared_domain");
  Check(plan.SourcePopulationReadiness=="RequiresSourceInventoryAndVisualPlan","no_invented_visual_source_closure");
  Check(plan.Definition.MobileMapId==9&&plan.Definition.SourceGsMapId==108&&plan.Definition.ResourceMapId==10009&&plan.Definition.SceneIdentity=="Assets/AssetUse/Scene/10009_quanzhoufubei.unity","real_config_map_context");
  Check(!plan.Definition.AllowsPortalTravel&&!plan.Definition.AllowsOrdinaryCreature,"no_implicit_admission");
  Check(plan.Definition.SpawnX==16.059999465942383&&plan.Definition.SpawnZ==10.289999961853027,"real_arrival119_not_camp");
  Check(plan.Projection.IdentitySha256=="694ad8828406aaed7e912aa55d6907b924af16d01ff0584eaf1682ea83bae0ee","same_verified_projection");
  var metric=MetricNavigation.LoadSnapshot(nav,true,plan.Definition);Check(metric.Contains(new(plan.Definition.SpawnX,plan.Definition.SpawnZ)),"real_runtime_nav_entry_contains");
  Reject(()=>MobileMapDefinition.Resolve(9),"default_map9_closed");Reject(()=>MobileMapDefinition.Resolve(9,true),"default_portal9_closed");Reject(()=>SourceRuntimeMapBindingCompiler.Compile(config,defs),"legacy_compiler_rejects_domain");
  Reject(()=>SourceRuntimeMapBindingLoader.Load(2,new(Path.GetFullPath(args[2]),Sha(config),Path.GetFullPath(root))),"legacy_loader_rejects_domain");
  Reject(()=>SourceWorldWire.ValidateIdentity(new(3,SourceSingleMapDisplayProfile.Profile,plan.SourceDefinitionIdentitySha256,plan.Identity.PlanSha256,plan.Identity.ConfigurationSha256,plan.Identity.NavigationSha256,plan.Projection.IdentitySha256)),"old_wire_cannot_accept_single_map_domain");
  Reject(()=>SourceRuntimeMapBindingCompiler.CompileSingleMapPlan(config,new string('0',64),defs,nav),"external_configuration_pin");
  byte[] badNav=nav.ToArray();badNav[^1]^=1;Reject(()=>SourceRuntimeMapBindingCompiler.CompileSingleMapPlan(config,Sha(config),defs,badNav),"nav_snapshot_changed");
  byte[] mutableConfig=config.ToArray(),mutableNav=nav.ToArray();var retained=SourceRuntimeMapBindingCompiler.CompileSingleMapPlan(mutableConfig,Sha(config),defs,mutableNav);Array.Fill(mutableConfig,(byte)0);Array.Fill(mutableNav,(byte)0);Check(retained.Identity==plan.Identity,"snapshot_not_caller_alias");
  Check(Compile(config).Identity==plan.Identity,"deterministic_plan");
  var initial=JsonNode.Parse(config)!.AsObject();
  var paths=new List<string[]>();void Gather(JsonObject obj,string[] prefix){foreach(var item in obj){string[] path=[..prefix,item.Key];paths.Add(path);if(item.Value is JsonObject child)Gather(child,path);}}Gather(initial,[]);
  JsonObject Parent(JsonObject obj,string[] path){foreach(string key in path[..^1])obj=obj[key]!.AsObject();return obj;}
  foreach(var path in paths)foreach(bool omit in new[]{true,false})
  {var n=JsonNode.Parse(config)!.AsObject();var p=Parent(n,path);if(omit)p.Remove(path[^1]);else p[path[^1]]=null;byte[] b=Encoding.UTF8.GetBytes(n.ToJsonString());Reject(()=>Compile(b),(omit?"missing:":"null:")+string.Join('.',path));}
  foreach(var path in new[]{Array.Empty<string>(),new[]{"source"},new[]{"client"},new[]{"navigation"},new[]{"projection"},new[]{"entry"},new[]{"capabilities"},new[]{"budget"}})
  {var n=JsonNode.Parse(config)!.AsObject();JsonObject obj=n;foreach(string k in path)obj=obj[k]!.AsObject();obj["unknown"]=true;Reject(()=>Compile(Encoding.UTF8.GetBytes(n.ToJsonString())),"unknown:"+string.Join('.',path));}
  foreach(var mutation in new Action<JsonObject>[] {
    n=>n["stage"]="runtime-ready",n=>n["source"]!["gsMapId"]=105,n=>n["source"]!["revisionSha1"]=new string('0',40),n=>n["source"]!["definitionIdentitySha256"]=new string('0',64),n=>n["source"]!["definitionPlanIdentitySha256"]=new string('0',64),
    n=>n["client"]!["mapId"]=65536,n=>n["client"]!["resourceName"]="../quanzhou",n=>n["client"]!["scene"]="Assets/AssetUse/Scene/10008_quanzhoufuxi.unity",n=>n["client"]!["revisionSha1"]=new string('0',40),
    n=>n["navigation"]!["nativeAsset"]="Assets/NavMeshData/../../secret.asset",n=>n["navigation"]!["nativeGuid"]=new string('0',32),n=>n["navigation"]!["nativeSha256"]=new string('0',64),
    n=>n["projection"]!["units"]="native-is-metres",n=>n["projection"]!["metricUnitsPerScriptX"]=0,n=>n["projection"]!["metricUnitsPerScriptY"]=101,n=>n["entry"]!["metricX"]=100000,n=>n["entry"]!["nativeX"]=44673,n=>n["entry"]!["originalArrivalId"]=0,
    n=>n["budget"]!["players"]=2,n=>n["budget"]!["retainedFixtures"]=4,n=>n["populationState"]="Ready",n=>n["savePolicy"]="reuse-old-save"})
  {var n=JsonNode.Parse(config)!.AsObject();mutation(n);Reject(()=>Compile(Encoding.UTF8.GetBytes(n.ToJsonString())),"invalid_domain_value");}
  foreach(var mutation in new Action<JsonObject>[] {
    n=>n["projection"]!["metricAnchorX"]=99999,n=>n["projection"]!["metricAnchorZ"]=99999,
    n=>n["projection"]!["nativeAnchorX"]=44672+32,n=>n["projection"]!["nativeAnchorY"]=102464+32,
    n=>n["entry"]!["nativeX"]=44672+32,n=>n["entry"]!["nativeY"]=102464+32,
    n=>n["entry"]!["metricX"]=16.0601,n=>n["entry"]!["metricZ"]=10.2901})
  {var n=JsonNode.Parse(config)!.AsObject();mutation(n);Reject(()=>Compile(Encoding.UTF8.GetBytes(n.ToJsonString())),"entry_projection_mismatch");}
  var nonAnchor=JsonNode.Parse(config)!.AsObject();nonAnchor["entry"]!["nativeX"]=44672+32;nonAnchor["entry"]!["nativeY"]=102464-32;
  nonAnchor["entry"]!["metricX"]=(double)(float)(16.059999465942383+.32);nonAnchor["entry"]!["metricZ"]=(double)(float)(10.289999961853027+.16);
  var offsetEntry=Compile(Encoding.UTF8.GetBytes(nonAnchor.ToJsonString()));
  Check(offsetEntry.Definition.SpawnX==(float)(16.059999465942383+.32)&&offsetEntry.Definition.SpawnZ==(float)(10.289999961853027+.16),"consistent_non_anchor_entry_allowed");
  foreach(string capability in initial["capabilities"]!.AsObject().Select(x=>x.Key)){var n=JsonNode.Parse(config)!.AsObject();n["capabilities"]![capability]=true;Reject(()=>Compile(Encoding.UTF8.GetBytes(n.ToJsonString())),"forbidden_capability:"+capability);}
  Reject(()=>Compile(Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(config).Replace("\"version\": 1,","\"version\":1,\"Version\":1,"))),"duplicate_case_variant");
  byte[] over=new byte[32769];Reject(()=>Compile(over),"configuration_budget");
  byte[] navOver=new byte[SourceSingleMapDisplayProfile.MaximumNavigationBytes+1];Reject(()=>SourceRuntimeMapBindingCompiler.CompileSingleMapPlan(config,Sha(config),defs,navOver),"navigation_input_budget");
  using(var zipped=new MemoryStream())
  {
   using(var gzip=new System.IO.Compression.GZipStream(zipped,System.IO.Compression.CompressionLevel.Fastest,true))
   {byte[] chunk=new byte[65536];for(int i=0;i<1024;i++)gzip.Write(chunk);gzip.WriteByte(0);}
   byte[] bomb=zipped.ToArray();var n=JsonNode.Parse(config)!.AsObject();n["navigation"]!["exportSha256"]=Sha(bomb);byte[] b=Encoding.UTF8.GetBytes(n.ToJsonString());
   Reject(()=>SourceRuntimeMapBindingCompiler.CompileSingleMapPlan(b,Sha(b),defs,bomb),"navigation_expansion_budget");
  }
  var ws=config.Concat(new byte[]{32}).ToArray();Check(Compile(ws).Identity.PlanSha256!=plan.Identity.PlanSha256,"configuration_byte_identity");
  // Generic context: no map9/client-id constant in the domain compiler. This modified tuple is synthetic,
  // not a second real map binding. Its explicit caller pin is different, and legacy Resolve remains closed.
  var alternate=JsonNode.Parse(config)!.AsObject();alternate["client"]!["mapId"]=25;var synthetic=Compile(Encoding.UTF8.GetBytes(alternate.ToJsonString()));
  Check(synthetic.Definition.SpawnX==plan.Definition.SpawnX&&synthetic.Definition.SpawnZ==plan.Definition.SpawnZ&&synthetic.Identity!=plan.Identity,"generic_no_map25_legacy_spawn_offset");
  Check(MobileMapDefinition.Default.SpawnX!=synthetic.Definition.SpawnX,"default_unchanged_for_same_id");
  var output=new{status="passed",checks,rejections=refusals.Count,refusals,plan.Identity,configSha256=Sha(config),RuntimeActivationSupported=false,sourceInventoryVerified=false,visualPlanVerified=false,hostInitialized=false,clientActivated=false,listenerOpened=false,gameRun=false};
  File.WriteAllText(args[4],JsonSerializer.Serialize(output,new JsonSerializerOptions{WriteIndented=true})+"\n");Console.WriteLine(JsonSerializer.Serialize(output));return 0;
 }
}

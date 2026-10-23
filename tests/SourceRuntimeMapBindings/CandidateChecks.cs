using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
using Jianxia2.SourceMapDefinitions;
using Jianxia2.MobileMetric;
internal static class CandidateChecks
{
 static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
 static byte[] Read(string path,int limit){using var s=File.OpenRead(path);if(s.Length<1||s.Length>limit)throw new InvalidDataException("test_input_budget");using var m=new MemoryStream();byte[] b=new byte[Math.Min(limit+1,65536)];int n;while((n=s.Read(b,0,Math.Min(b.Length,limit+1-(int)m.Length)))>0){m.Write(b,0,n);if(m.Length>limit)throw new InvalidDataException("test_input_budget");}return m.ToArray();}
 internal static int Run(string[] args)
 {
  if(args.Length!=6)throw new ArgumentException("--candidate definitions config navigation gs108Row result");
  int checks=0;var refusals=new List<string>();void Check(bool ok,string label){checks++;if(!ok)throw new InvalidDataException(label);}
  void Reject(Action f,string label){try{f();}catch(ArgumentException){refusals.Add(label);return;}catch(InvalidDataException){refusals.Add(label);return;}throw new InvalidDataException("accepted:"+label);}
  string root=args[1];var defs=SourceMapDefinitionCompiler.Compile(new(Read(Path.Combine(root,"raw/maps__map_list.ini"),16000000),Read(Path.Combine(root,"raw/servercfg.ini"),16000000),Read(Path.Combine(root,"raw/maps__worldset_1.ini"),16000000),Read(Path.Combine(root,"effective-map-catalog.json"),16000000)));
  byte[] config=Read(args[2],32768),navBytes=Read(args[3],64000000),rowBytes=Read(args[4],16000000);
  // This private input was independently byte-checked against maps_s.pak DAT and fixed-region records.
  Check(Sha(rowBytes)=="56ef680f37280327ab9ef1e1a89326fc38f10f93cb4aa87375c55bca0deeeb10","gs108_raw_record_fixture_pin");
  var result=SourceRuntimeMapBindingCompiler.CompileCandidateDiagnostic(config,Sha(config),defs,navBytes);
  Check(!result.ActivatesMaps&&!result.RuntimeReady&&!result.MobileMap.AllowsPortalTravel&&!result.MobileMap.AllowsOrdinaryCreature,"never_runtime_ready");
  Check(result.MobileMap.SceneIdentity=="Assets/AssetUse/Scene/10009_quanzhoufubei.unity","north_not_west");
  Reject(()=>MobileMapDefinition.Resolve(9),"default_resolver_closed");Reject(()=>MobileMapDefinition.Resolve(9,true),"portal_resolver_closed");Reject(()=>MobileWalkPortal.ForMap(9),"portal_route_closed");
  Reject(()=>MobileMapDefinition.ResolveOfflineCandidate(8),"candidate_not_existing_map_alias");
  Reject(()=>SourceRuntimeMapBindingCompiler.Compile(config,defs),"legacy_compiler_rejects_v3");
  Reject(()=>SourceRuntimeMapBindingLoader.Load(2,new(Path.GetFullPath(args[2]),Sha(config),Path.GetFullPath(root))),"legacy_startup_loader_rejects_v3");
  Reject(()=>SourceRuntimeMapBindingCompiler.CompileCandidateDiagnostic(config,new string('0',64),defs,navBytes),"external_pin_mismatch");
  byte[] badNav=navBytes.ToArray();badNav[^1]^=1;Reject(()=>SourceRuntimeMapBindingCompiler.CompileCandidateDiagnostic(config,Sha(config),defs,badNav),"real_nav_byte_tamper");
  foreach(string key in JsonNode.Parse(config)!.AsObject().Select(x=>x.Key).ToArray())foreach(bool omit in new[]{true,false})
  {var n=JsonNode.Parse(config)!.AsObject();if(omit)n.Remove(key);else n[key]=null;byte[] b=Encoding.UTF8.GetBytes(n.ToJsonString());Reject(()=>SourceRuntimeMapBindingCompiler.CompileCandidateDiagnostic(b,Sha(b),defs,navBytes),(omit?"missing:":"null:")+key);}
  foreach(var mutation in new Action<JsonObject>[] {n=>n["extra"]=1,n=>n["offlineOnly"]=false,n=>n["historicalForeignKeyStatus"]="PROVEN",n=>n["binding"]!["sourceGsMapId"]=105,n=>n["binding"]!["admission"]="ValidatedDisplayPlan",n=>n["binding"]!["affine"]!["metricUnitsPerScriptX"]=.2785494501911433,n=>n["binding"]!["affine"]!["metricUnitsPerScriptY"]=-.15180974278226714,n=>n["teleportPointId"]=116})
  {var n=JsonNode.Parse(config)!.AsObject();mutation(n);byte[] b=Encoding.UTF8.GetBytes(n.ToJsonString());Reject(()=>SourceRuntimeMapBindingCompiler.CompileCandidateDiagnostic(b,Sha(b),defs,navBytes),"mutated_policy");}
  foreach(string section in new[]{"binding","affine"})
  {
   var initial=JsonNode.Parse(config)!.AsObject();var target=section=="binding"?initial["binding"]!.AsObject():initial["binding"]!["affine"]!.AsObject();
   foreach(string key in target.Select(x=>x.Key).ToArray())foreach(bool omit in new[]{true,false})
   {var n=JsonNode.Parse(config)!.AsObject();var t=section=="binding"?n["binding"]!.AsObject():n["binding"]!["affine"]!.AsObject();if(omit)t.Remove(key);else t[key]=null;byte[] b=Encoding.UTF8.GetBytes(n.ToJsonString());Reject(()=>SourceRuntimeMapBindingCompiler.CompileCandidateDiagnostic(b,Sha(b),defs,navBytes),(omit?"missing:":"null:")+section+":"+key);}
  }
  byte[] aliasedConfig=config.ToArray(),aliasedNav=navBytes.ToArray();var retained=SourceRuntimeMapBindingCompiler.CompileCandidateDiagnostic(aliasedConfig,Sha(config),defs,aliasedNav);Array.Fill(aliasedConfig,(byte)0);Array.Fill(aliasedNav,(byte)0);Check(retained.ConfigurationSha256==Sha(config)&&retained.Projection.IdentitySha256==result.Projection.IdentitySha256,"caller_mutation_does_not_change_result");
  byte[] dup=Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(config).Replace("\"version\": 3,","\"version\": 3,\"version\":3,"));Reject(()=>SourceRuntimeMapBindingCompiler.CompileCandidateDiagnostic(dup,Sha(dup),defs,navBytes),"duplicate_version");
  byte[] over=new byte[32769];Reject(()=>SourceRuntimeMapBindingCompiler.CompileCandidateDiagnostic(over,Sha(over),defs,navBytes),"configuration_budget");
  var nav=MetricNavigation.LoadSnapshot(navBytes,true,result.MobileMap);
  Check(nav.Contains(new(result.Projection.MetricAnchorX,result.Projection.MetricAnchorZ)),"portal119_on_native_nav");
  using var rows=JsonDocument.Parse(rowBytes);int attempts=rows.RootElement.GetProperty("dynamicDeclarations").EnumerateArray().Sum(x=>int.Parse(x.GetProperty("numberRaw").GetString()!,System.Globalization.CultureInfo.InvariantCulture));
  var source=new SourceSpawnMapIdentity(result.SourceDefinition.SourceRevisionSha1,108,result.SourceDefinition.SourceStem,[SourceSpawnFileDigest.Capture("diagnostic/raw-record-view.json",rowBytes)]);var file=source.Files[0];
  bool Inside(int x,int y){var point=new SourceNativePoint(x,y);var d=new SourceNativeSpawnDescriptor(source,"offline-source-point-diagnostic",1,file,1,file.Sha256,file,0,0,0,file.Sha256,0,0,point,SourceSpawnPointKind.CandidateAnchor,null,point);var p=result.Projection.Project(d);Check(d.Native==point&&!p.Activatable,"source_record_unchanged");return p.Display is{} v&&nav.Contains(new(v.X,v.Z));}
  int anchors=0,inside=0,fixedInside=0;foreach(var rec in rows.RootElement.GetProperty("dynamicRecords").EnumerateArray())foreach(var p in rec.GetProperty("points").EnumerateArray()){anchors++;if(Inside(p.GetProperty("x").GetInt32(),p.GetProperty("y").GetInt32()))inside++;}
  foreach(var rec in rows.RootElement.GetProperty("fixedRecords").EnumerateArray()){var p=rec.GetProperty("record");if(Inside(p.GetProperty("x").GetInt32(),p.GetProperty("y").GetInt32()))fixedInside++;}
  Check(attempts==255&&anchors==129&&inside==109&&fixedInside==2,"source_attempts_anchors_geometry_separate");
  Check(!Inside(1597*32,2879*32),"portal117_independent_projection_rejected_no_snap");
  Check(nav.Contains(new(72.01000213623047,58.45000076293945)),"portal117_original_client_arrival_inside");
  var output=new{status="passed",checks,rejections=refusals.Count,refusals,configurationSha256=Sha(config),navigationSha256=Sha(navBytes),sourceRowSha256=Sha(rowBytes),sourceAttemptCount=attempts,sourceAnchorCount=anchors,geometryInside=inside,geometryRejected=anchors-inside,fixedGeometryInside=fixedInside,runtimeReady=false,gameRun=false,originalTransformRecovered=false};
  File.WriteAllText(args[5],JsonSerializer.Serialize(output,new JsonSerializerOptions{WriteIndented=true})+"\n");Console.WriteLine(JsonSerializer.Serialize(output));return 0;
 }
}

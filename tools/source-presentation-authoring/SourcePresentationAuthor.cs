using Jianxia2.GS;
using Jianxia2.Shared;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;
using Jianxia2.Server.GS.WalkStep;
namespace Jianxia2.SourcePresentationAuthoring;
public static class SourcePresentationAuthor
{
 public static void Run(string requestPath,string requestSha256,string output)
 {
  Input.Hex(requestSha256,64);
  var requestBytes=Input.Read(requestPath,65536,requestSha256);var r=Input.Parse<AuthoringRequest>(requestBytes);
  foreach(string pin in new[]{r.EnvelopeSha256,r.DynamicCatalogSha256,r.DescriptorCatalogSha256,r.DescriptorEvidenceSha256,r.HostProjectionSha256,r.AdventureNavigationSha256,r.HostMobileNavigationSha256})Input.Hex(pin,64);
  Input.Require(r.Version==1&&r.Mode is "fixed-placeholder" or "dynamic-placeholder"&&r.SourceGsMapId>0&&r.MobileMapId is 8 or 25&&r.Port is >0 and <=65535,"request_policy");
  output=Input.PathCheck(output,false).TrimEnd(Path.DirectorySeparatorChar);Input.Require(!Directory.Exists(output)&&!File.Exists(output)&&Directory.Exists(Path.GetDirectoryName(output)),"new_output_required");
  r=r with{SaveDirectory=Input.PathCheck(r.SaveDirectory,false).TrimEnd(Path.DirectorySeparatorChar)};Input.Require(!Directory.Exists(r.SaveDirectory)&&!File.Exists(r.SaveDirectory)&&!r.SaveDirectory.StartsWith(output+Path.DirectorySeparatorChar,StringComparison.Ordinal),"separate_fresh_save_required");
  Input.PathCheck(r.BusinessDataPath,true,true);Input.PathCheck(r.AssetRoot,true,true);
  var envelope=Input.Parse<SourceWorldPreparationEnvelope>(Input.Read(r.EnvelopePath,65536,r.EnvelopeSha256));var c=envelope.Inputs;
  Input.Require(envelope.Version==1&&envelope.Kind==SourceWorldContractPreparation.Kind&&c is not null,"envelope_kind");
  Input.Require(c!.Version==(c.DynamicCatalogMode=="source-presentation-v2"?2:1)&&c.Profile==(c.Version==1?SourceWorldWire.Profile:SourceWorldWire.PresentationProfile)&&c.DynamicCatalogMode is "fixed-world-v2" or "source-presentation-v2","base_profile");
  Input.Require(c.ExpectedPlanSha256 is null&&c.FixedPopulation?.ExpectedPlanSha256 is null,"derived_pins_forbidden");
  Input.Require(c.PlanVersion==2&&c.InputPinMode=="explicit-source-v2"&&c.LaunchSchemaVersion==2&&c.RuntimeMapBinding is not null,"explicit_inputs_required");
  Input.Require(c.MapSourceOverlays is null&&c.JoinExclusions is null&&c.ShopPreview is null&&c.PopulationCatalog is null&&c.ReaderCompatibilityMode is null,"unsupported_optional_policy");
  Input.Require(c.LooseFiles is {Length:4}&&c.LooseFiles.All(x=>x is not null&&!x.Gzip),"four_uncompressed_source_files_required");
  Input.Require(r.Mode!="fixed-placeholder"||c.FixedPopulation is not null,"fixed_initialization_required");
  // Refuse an existing association, rather than silently erasing it while authoring placeholders.
  ValidateEmpty(Input.Read(c.VisualCatalogPath,SourceVisualCatalog.MaximumJsonBytes,r.DynamicCatalogSha256),Input.Read(c.VisualEvidencePath,SourceVisualCatalog.MaximumJsonBytes,c.VisualEvidenceSha256??throw new InvalidDataException("source_evidence_pin_required")),c.VisualEvidenceSha256);
  if(c.FixedPopulation is {} originalFixed){Input.Require(r.FixedCatalogSha256 is not null,"fixed_catalog_pin_required");ValidateEmpty(Input.Read(originalFixed.VisualCatalogPath,SourceVisualCatalog.MaximumJsonBytes,r.FixedCatalogSha256),Input.Read(originalFixed.VisualEvidencePath,SourceVisualCatalog.MaximumJsonBytes,originalFixed.VisualEvidenceSha256),originalFixed.VisualEvidenceSha256);}
  else Input.Require(r.FixedCatalogSha256 is null,"unexpected_fixed_pin");
  var descriptorConfig=Input.Read(r.DescriptorCatalogPath,SourceVisualCatalog.MaximumJsonBytes,r.DescriptorCatalogSha256);
  var descriptorEvidence=Input.Read(r.DescriptorEvidencePath,SourceVisualCatalog.MaximumJsonBytes,r.DescriptorEvidenceSha256);
  EmptyMappings(descriptorConfig);
  var descriptorJson=Input.Parse<JsonElement>(descriptorEvidence);
  var schema=descriptorJson.GetProperty("schemaVersion").GetInt32();
  var vetted=schema==3?SourceVisualCatalog.LoadForFixedPopulation(descriptorConfig,descriptorEvidence,r.DescriptorEvidenceSha256):
   schema==4?SourceVisualCatalog.LoadForDynamicPresentation(descriptorConfig,descriptorEvidence,r.DescriptorEvidenceSha256):throw new InvalidDataException("authoring_descriptor_schema");
  var descriptor=(schema==3?vetted.FixedPlaceholderPolicy:vetted.DynamicPlaceholderPolicy)?.Descriptor;
  Input.Require(descriptor is not null&&descriptor.DescriptorId==r.DescriptorId&&descriptor.MobileMapId==r.MobileMapId,"descriptor_selection_or_map");
  PresentationBundlePreflight.Resources(r.AssetRoot,descriptor!,vetted.Pins.AssetManifestGitBlob);
  var pak=Input.Read(r.MapsPath,128*1024*1024,c.MapsPackageSha256);var nav=Input.Read(r.NavigationPath,16*1024*1024,c.NavigationSha256);
  var projection=Input.Read(r.HostProjectionPath,65536,r.HostProjectionSha256);var adventureNav=Input.Read(r.AdventureNavigationPath,16*1024*1024,r.AdventureNavigationSha256);
  var hostMobileNav=Input.Read(r.HostMobileNavigationPath,16*1024*1024,r.HostMobileNavigationSha256);
  // Validate the same pinned snapshots that are copied below, not a second path read.
  // Host cross-map initialization always consumes map8 through mobile and map25 through adventure.
  _=Jianxia2.MobileMetric.MetricNavigation.LoadSnapshot(hostMobileNav,true,MobileMapDefinition.Resolve(8,true));
  _=Jianxia2.MobileMetric.MetricNavigation.LoadSnapshot(adventureNav,true,MobileMapDefinition.Resolve(25,true));
  Input.Require(nav.AsSpan().SequenceEqual(r.MobileMapId==8?hostMobileNav:adventureNav),"source_and_host_navigation_mismatch");
  var bindingBytes=Input.Read(c.RuntimeMapBinding!.ConfigurationPath,65536,c.RuntimeMapBinding.ConfigurationSha256);
  string[] definitionNames=["raw/maps__map_list.ini","raw/servercfg.ini","raw/maps__worldset_1.ini","effective-map-catalog.json"];
  var definitionBytes=definitionNames.Select(n=>Input.Read(Path.Combine(c.RuntimeMapBinding.DefinitionInputsRoot,n),16*1024*1024)).ToArray();
  Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
  var loose=c.LooseFiles.Select(x=>(Input:x,Bytes:Input.Read(x.Path,16*1024*1024,x.Sha256))).ToArray();
  string[] required=["\\maps\\map_list.ini","\\settings\\npcs.txt","\\settings\\npc\\npc_replace_name_old.txt","\\settings\\npc\\npc_replace_name_new.txt"];
  Input.Require(loose.Select(x=>x.Input.VirtualPath).Order(StringComparer.Ordinal).SequenceEqual(required.Order(StringComparer.Ordinal)),"source_paths");
  var source=new Recovered_GsFileSource([new Recovered_PakMount(3,"maps_s.pak",new Recovered_KapkArchive(pak))],loose.Select(x=>new Recovered_LooseMemoryFile(gbk.GetBytes(x.Input.VirtualPath),x.Bytes,"verified/"+x.Input.Sha256)).ToArray());
  var catalog=New_GsSpawnCatalogReader.Read(source,r.SourceGsMapId,c.SourceRevisionSha1);
  var proofs=catalog.Sources.Select(s=>{Input.Require(source.TryRead(gbk.GetBytes(s.VirtualPath),out var f),"source_read");return SourceSpawnFileDigest.Capture(s.VirtualPath,f!.Bytes,s.ContentSha256);}).Append(SourceSpawnFileDigest.Capture("data/maps_s.pak",pak,c.MapsPackageSha256)).ToArray();
  var map=new SourceSpawnMapIdentity(c.SourceRevisionSha1,r.SourceGsMapId,catalog.MapStem,proofs);
  Input.Require(map.IdentitySha256==c.SourceInventorySha256,"source_inventory_mismatch");
  var table=loose.Single(x=>x.Input.VirtualPath=="\\settings\\npcs.txt").Bytes;
  var rows=new List<byte[]>();int start=0;for(int i=0;i<table.Length;i++)if(table[i]==10){rows.Add(table[start..(i+1)]);start=i+1;}if(start<table.Length)rows.Add(table[start..]);
  var supplied=JsonNode.Parse(descriptorEvidence)!.AsObject();var descriptorNode=supplied["clientDescriptors"]!.AsArray().Single(x=>x!["descriptorId"]!.GetValue<string>()==r.DescriptorId)!.DeepClone();
  JsonNode SourceRow(New_GsTemplateRow row)
  {
   Input.Require(row.PhysicalLine>0&&row.PhysicalLine<=rows.Count&&row.Cells.Count>10,"source_row_shape");
   return new JsonObject{["sourceGsMapId"]=r.SourceGsMapId,["sourceTemplateKey"]=row.TemplateKey,["sourceTemplateLookupHash"]=row.NativeLookupHash,["sourceRevisionSha1"]=map.RevisionSha1,["templateTableSha256"]=Input.Hash(table),["templateRowSha256"]=row.RawRowSha256,["templatePhysicalLine"]=row.PhysicalLine,["rawRowIncludingNewlineSha256"]=Input.Hash(rows[row.PhysicalLine-1]),["npcResType"]=row.Cells[10]};
  }
  JsonObject Evidence(int version,IEnumerable<New_GsTemplateRow> sourceRows)
  {
   var selected=sourceRows.GroupBy(x=>x.PhysicalLine).Select(g=>g.First()).ToArray();
   Input.Require(selected.Select(x=>x.TemplateKey).Distinct().Count()==selected.Length&&selected.Select(x=>x.NativeLookupHash).Distinct().Count()==selected.Length,"ambiguous_template");
   var e=new JsonObject{["schemaVersion"]=version,["historicalForeignKeyStatus"]="UNKNOWN",["pins"]=supplied["pins"]!.DeepClone(),["sourceTemplates"]=new JsonArray(selected.Select(SourceRow).ToArray()),["clientDescriptors"]=new JsonArray(descriptorNode.DeepClone())};if(version==3)e["fixedOrigins"]=new JsonArray();return e;
  }
  JsonObject Config(int version,string evidencePin)=>new(){["schemaVersion"]=version,["adapterPolicy"]="NEW",["adapterId"]="NEW-offline-empty-mapping-presentation-v1",["historicalForeignKeyStatus"]="UNKNOWN",["ordinaryWorldActivation"]=false,["matchingPolicy"]=version==3?"explicit-fixed-origin-identity-only":"explicit-source-identity-only",["missingMappingPolicy"]="client-placeholder-only",["evidenceSha256"]=evidencePin,["pins"]=supplied["pins"]!.DeepClone(),["mappings"]=new JsonArray(),["clientPlaceholder"]=new JsonObject{["profile"]=SourceFixedPlaceholderPolicy.Profile,["sourceInventorySha256"]=map.IdentitySha256,["sourceGsMapId"]=r.SourceGsMapId,["descriptorId"]=r.DescriptorId,["mobileMapId"]=r.MobileMapId,["reason"]="Explicit unknown mapping; display only, no historical association or gameplay grant."}};
  // All input files above were read once into bounded byte snapshots. Never modify the caller's files.
  string reservation=Path.Combine(Path.GetDirectoryName(output)!,".presentation-authoring-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(reservation);Directory.Move(reservation,output);Directory.CreateDirectory(Path.Combine(output,"inputs"));
  string Save(string name,byte[] b){string path=Path.Combine(output,"inputs",name);Directory.CreateDirectory(Path.GetDirectoryName(path)!);Input.Write(path,b);return path;}
  string maps=Save("maps_s.pak",pak),navigation=Save("navigation.json.gz",nav),projectionPath=Save("projection.json",projection),adventurePath=Save("adventure-navigation.json.gz",adventureNav),hostMobilePath=Save("host-mobile-navigation.json.gz",hostMobileNav);
  var copiedLoose=loose.Select((x,i)=>x.Input with {Path=Save("source-"+i+".dat",x.Bytes)}).ToArray();
  for(int i=0;i<definitionNames.Length;i++)Save("definitions/"+definitionNames[i],definitionBytes[i]);
  var binding=c.RuntimeMapBinding with{ConfigurationPath=Save("runtime-binding.json",bindingBytes),DefinitionInputsRoot=Path.Combine(output,"inputs/definitions")};
  var bindings=SourceRuntimeMapBindingLoader.Load(2,binding);Input.Require(bindings.ActiveSourceDisplayBinding.SourceGsMapId==r.SourceGsMapId&&bindings.ActiveSourceDisplayBinding.MobileMapId==r.MobileMapId,"runtime_map_mismatch");bindings.ActiveSourceDisplayBinding.RequireSourceInventory(map);
  (string Catalog,string Evidence,string Pin) Make(int version,IEnumerable<New_GsTemplateRow> selected,string name)
  {byte[] e=JsonSerializer.SerializeToUtf8Bytes(Evidence(version,selected),Input.Json);string pin=Input.Hash(e);byte[] config=JsonSerializer.SerializeToUtf8Bytes(Config(version,pin),Input.Json);
   _=version==3?SourceVisualCatalog.LoadForFixedPopulation(config,e,pin):SourceVisualCatalog.LoadForDynamicPresentation(config,e,pin);
   return(Save(name+"-catalog.json",config),Save(name+"-evidence.json",e),pin);}
  SourceFixedPopulationConfiguration? fixedInput=c.FixedPopulation;
  if(fixedInput is not null){var f=Make(3,catalog.Regions.SelectMany(x=>x.FixedNpcs).Select(x=>x.Template.UniqueRow??throw new InvalidDataException("ambiguous_fixed_template")),"fixed");fixedInput=fixedInput with{VisualCatalogPath=f.Catalog,VisualEvidencePath=f.Evidence,VisualEvidenceSha256=f.Pin};}
  string dynamicCatalog,dynamicEvidence,dynamicPin;
  if(r.Mode=="dynamic-placeholder")
  {var d=Make(4,catalog.DynamicRecords.Select(x=>x.Template.UniqueRow??throw new InvalidDataException("ambiguous_dynamic_template")),"dynamic");dynamicCatalog=d.Catalog;dynamicEvidence=d.Evidence;dynamicPin=d.Pin;}
  else
  {Input.Require(catalog.DynamicRecords.Count==0,"fixed_only_has_dynamic_records");var e=Evidence(2,[]);e["clientDescriptors"]=new JsonArray();byte[] eb=JsonSerializer.SerializeToUtf8Bytes(e,Input.Json);dynamicPin=Input.Hash(eb);var dc=Config(2,dynamicPin);dc.Remove("clientPlaceholder");dc["missingMappingPolicy"]="fail-closed";byte[] cb=JsonSerializer.SerializeToUtf8Bytes(dc,Input.Json);_=SourceVisualCatalog.LoadForFixedWorldV2(cb,eb,dynamicPin);dynamicCatalog=Save("dynamic-catalog.json",cb);dynamicEvidence=Save("dynamic-evidence.json",eb);}
  c=c with{Version=r.Mode=="dynamic-placeholder"?2:1,Profile=r.Mode=="dynamic-placeholder"?SourceWorldWire.PresentationProfile:SourceWorldWire.Profile,DynamicCatalogMode=r.Mode=="dynamic-placeholder"?"source-presentation-v2":"fixed-world-v2",VisualCatalogPath=dynamicCatalog,VisualEvidencePath=dynamicEvidence,VisualEvidenceSha256=dynamicPin,LooseFiles=copiedLoose,RuntimeMapBinding=binding,FixedPopulation=fixedInput};
  string envelopeOut=Path.Combine(output,"prepare-envelope.json");Input.WriteJson(envelopeOut,envelope with{Inputs=c});string prepared=Path.Combine(output,"prepared");
  SourceWorldContractPreparation.PrepareBundle(envelopeOut,maps,navigation,prepared,fixedInput is not null);
  var startup=SourceWorldStartup.Load(Path.Combine(prepared,"launch.json"),maps,navigation);Input.Require(startup.Revalidate(maps,navigation).Identity==startup.Identity,"revalidate_identity");
  PresentationBundlePreflight.Finish(r,output,prepared,maps,hostMobilePath,projectionPath,adventurePath,c,startup,requestSha256);
 }
 private static void ValidateEmpty(byte[] config,byte[] evidence,string pin)
 {
  EmptyMappings(config);var e=Input.Parse<JsonElement>(config);
  _=e.GetProperty("schemaVersion").GetInt32() switch {2=>SourceVisualCatalog.LoadForFixedWorldV2(config,evidence,pin),3=>SourceVisualCatalog.LoadForFixedPopulation(config,evidence,pin),4=>SourceVisualCatalog.LoadForDynamicPresentation(config,evidence,pin),_=>throw new InvalidDataException("authoring_base_catalog_schema")};
 }
 private static void EmptyMappings(byte[] bytes){var e=Input.Parse<JsonElement>(bytes);Input.Require(e.GetProperty("mappings").ValueKind==JsonValueKind.Array&&e.GetProperty("mappings").GetArrayLength()==0,"existing_mapping_refused");}
}

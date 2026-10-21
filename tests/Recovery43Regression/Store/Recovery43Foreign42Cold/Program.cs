using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("43 checkout, readonly exited42 save, fresh output");
string root=Path.GetFullPath(args[0]),source=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh_output_required");
int checks=0;void Check(bool b,string label){if(!b)throw new InvalidDataException(label);checks++;Console.WriteLine("PASS "+label);}
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
var original=Directory.GetFiles(source,"*.json",SearchOption.TopDirectoryOnly).ToDictionary(p=>Path.GetFileName(p)??throw new InvalidDataException("source_filename_missing"),File.ReadAllBytes);
Check(original.Count==2&&original.ContainsKey("business-world.json")&&original.ContainsKey("mobile-bootstrap-save.json"),"only_two_original42_json_inputs");
Check(Hash(original["business-world.json"])=="1b5948d0c571cb27189beac1d0ec887813e9da596bc02e5468a525f45f35ad75","actual_exited42_owner156_world_pin");
Check(Hash(original["mobile-bootstrap-save.json"])=="210c0b3a4db80e2bd2541248f62490e7b56c85dffb15d55bef9b8bc9976cbd2f","actual42_profile_pin");
Check(MobileBladeRootCombatContract.ActionCatalogVersion==43&&BladeRootCombatDefinitions.All.Count==25,"current43_not_foreign42_equal_count");
foreach(string mode in new[]{"standard","field","endurance"})
{
 var path=Path.Combine(AppContext.BaseDirectory,"public42",mode+"-definitions.json");byte[] bytes=File.ReadAllBytes(path);
 Check(Hash(bytes)==(mode=="endurance"?"c24abe532f256660c5704564daf554fe66051e31139ed105e48047f1749de342":"4e091a85b7d135b7051f7e9ba7c7c75ad34996a0e047dda423317d51242dc4ff"),"actual42_public_definitions_pin_"+mode);
 var d=JsonSerializer.Deserialize<MobileBladeActionDefinition[]>(bytes,WireJson.Options)??throw new InvalidDataException("foreign42_definitions_missing");
 Check(d.Length==25&&d[^1].SourceSkillId==110&&!d.Any(x=>x.SourceSkillId==2367),"actual42_count25_tail110_not43_tail2367_"+mode);
 Check(!MobileBladeRootCombatContract.IsCatalogShapeValid(d),"same_count_foreign42_full_catalog_rejected_"+mode);
 Check(!MobileBladeObserverContract.IsDefinitionValid(d[^1]),"actual110_not_observer_authorized_"+mode);
 Check(!MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,42),"foreign42_handshake_rejected_"+mode);
}
using var raw=JsonDocument.Parse(original["business-world.json"]);
var castOwner=raw.RootElement.GetProperty("MobileTumoCasts").EnumerateObject().Single();
Check(castOwner.Value.TryGetProperty("LiuhePolicyId",out _)&&castOwner.Value.GetProperty("Casts").EnumerateArray().All(x=>x.GetProperty("SourceSkillId").GetInt32()==110),"untouched_actual42_Liuhe_owner_and_casts_present");
string expectedPath="$.MobileTumoCasts."+castOwner.Name+".LiuhePolicyId";
Directory.CreateDirectory(output);string clone=Path.Combine(output,"private-clone");Directory.CreateDirectory(clone);
foreach(var x in original)File.WriteAllBytes(Path.Combine(clone,x.Key!),x.Value);
var navs=new Dictionary<uint,MetricNavigation>();foreach(uint map in new uint[]{25,8}){var d=MobileMapDefinition.Resolve(map,true);navs[map]=MetricNavigation.Load(Path.Combine(root,d.NavigationRelativePath),d);}
string? actualPath=null,actualMessage=null;
try
{
 try
 {
  using var unexpected=new BusinessStore(clone,WantedLifecycleWorlds.Default.Append(105).ToHashSet(),portalNavigations:navs,bladeRootEnduranceEnabled:true);
  throw new InvalidOperationException("foreign42_was_incorrectly_loaded");
 }
 catch(JsonException error)
 {
  actualPath=error.Path;actualMessage=error.Message;
  Check(error.Path==expectedPath&&error.Message.Contains("LiuhePolicyId",StringComparison.Ordinal)&&error.Message.Contains("StoredMobileTumoCasts",StringComparison.Ordinal),"actual_constructor_rejects_exact_unknown42_property_and_type");
 }
 Check(original.All(x=>File.ReadAllBytes(Path.Combine(clone,x.Key!)).SequenceEqual(x.Value)),"rejected42_clone_all_json_bytes_unchanged");
 using(var lease=new FileStream(Path.Combine(clone,"business-world.lock"),FileMode.Open,FileAccess.ReadWrite,FileShare.None))
  Check(lease.Length==0,"failed_constructor_releases_real_store_lease");
 Check(!Directory.EnumerateFiles(clone,"*.tmp").Any(),"rejected42_no_temporary_whole_transition");
}
finally
{
 if(!original.All(x=>File.ReadAllBytes(Path.Combine(source,x.Key!)).SequenceEqual(x.Value)))throw new InvalidDataException("readonly42_original_changed");
}
Check(original.All(x=>File.ReadAllBytes(Path.Combine(source,x.Key!)).SequenceEqual(x.Value)),"original42_pair_bytes_unchanged");
File.WriteAllText(Path.Combine(output,"public-summary.json"),JsonSerializer.Serialize(new{status="EXPECTED_FOREIGN42_REJECTION",checks,expectedPath,actualPath,actualMessage,wholeStateDeserialized=false,constructorSucceeded=false,compatible=false,loginAttempted=false,fieldsRemoved=false,sourceWorldSha256=Hash(original["business-world.json"])},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine("RECOVERY43_FOREIGN42_EXPECTED_REJECTION_PASS "+checks+"; not a compatibility pass");

using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
// Full BusinessServer constructors over untouched real exited43/42 clones.
// No StartAsync/Login/network transaction or migration is performed.
if(args.Length!=4)throw new ArgumentException("44 source root, exact maps, real input pins JSON, fresh private output");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),outDir=Path.GetFullPath(args[3]);
if(Directory.Exists(outDir))throw new InvalidDataException("fresh_private_output_required");Directory.CreateDirectory(outDir);
int checks=0;
void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);checks++;Console.WriteLine("PASS44_COLD "+label);}
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
string Json(object o)=>JsonSerializer.Serialize(o,BusinessStore.Json);
Dictionary<string,byte[]> Files(string dir)=>Directory.GetFiles(dir,"*.json",SearchOption.AllDirectories).ToDictionary(p=>Path.GetRelativePath(dir,p),File.ReadAllBytes,StringComparer.Ordinal);
void Same(string dir,Dictionary<string,byte[]> expected,string tag){var actual=Files(dir);Check(actual.Keys.Order(StringComparer.Ordinal).SequenceEqual(expected.Keys.Order(StringComparer.Ordinal)),tag+"_JSONset");Check(expected.All(e=>e.Value.AsSpan().SequenceEqual(actual[e.Key])),tag+"_everyJSONbyte");}
void Lease(string dir,string tag){using var f=new FileStream(Path.Combine(dir,"business-world.lock"),FileMode.Open,FileAccess.ReadWrite,FileShare.None);Check(f.Length==0,tag+"_exclusive_lease_released");}
string business=Path.Combine(root,"server-business/ModernLua/data/npc-learning"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),projection=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json");
BusinessServer NewHost(string dir,int mode)
{
 if(mode is not (49 or 50))throw new InvalidDataException("fixed_real_input_mode_required");
 string flag=mode==49?"--mobile-blade-root-field":"--mobile-blade-root-endurance";
 var options=MobileBootstrapLaunch.Parse(["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projection,"--business-data",business,"--maps",maps,"--data-dir",dir,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true",flag,"true"])??throw new InvalidDataException("launch_options_missing");
 return new BusinessServer(new(business,dir,maps,0,AdventureNavigationPath:east,MobileBootstrap:options));
}
object? Private(BusinessServer host,string name)=>(typeof(BusinessServer).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)??throw new MissingFieldException(name)).GetValue(host);
Check(MobileBladeRootCombatContract.ActionCatalogVersion==44,"actual44_reference");
Check(Hash(File.ReadAllBytes(maps))=="97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585","original_maps_pin");
using var manifest=JsonDocument.Parse(File.ReadAllBytes(args[2]));var inputs=manifest.RootElement.GetProperty("inputs").EnumerateArray().ToArray();Check(inputs.Length==2,"two_independent_real_inputs_not_merged");
var summaries=new List<object>();
foreach(var input in inputs)
{
 string label=input.GetProperty("label").GetString()!,original=input.GetProperty("path").GetString()!;int mode=input.GetProperty("mode").GetInt32();
 var bytes=Files(original);Check(bytes.Count==2,"two_original_JSONfiles_"+label);
 foreach(var pin in input.GetProperty("files").EnumerateArray()){string name=pin.GetProperty("name").GetString()!;Check(bytes[name].Length==pin.GetProperty("bytes").GetInt64()&&Hash(bytes[name])==pin.GetProperty("sha256").GetString(),"original_pin_"+label+"_"+name);}
 var parsed=JsonSerializer.Deserialize<OnlineState>(bytes["business-world.json"],BusinessStore.Json)??throw new InvalidDataException("old_state_missing");string expected=Json(parsed);
 BusinessStore.Validate(parsed);Check(Json(parsed)==expected,"original_full_Validate_no_reinterpretation_"+label);
 Check(parsed.MobileTumoWorld!.Version==mode,"exact_original_world_"+label);
 if(mode==49){Check(parsed.MobileAggregatedQiRecovery is{Count:>0}&&parsed.MobileTumoCasts!.Values.All(l=>l.LiuhePolicyId is null&&l.Casts.All(c=>c.LiuheSnapshot is null)),"real43_v5_present_and110_absent");}
 else{Check(parsed.MobileTumoCasts!.Values.Any(l=>l.LiuhePolicyId==MobileLiuheRootContract.PolicyId&&l.Casts.Any(c=>c.SourceSkillId==110&&c.LiuheSnapshot is not null))&&parsed.MobileAggregatedQiRecovery is null,"real42_110_present_no_v5_backfill");}
 string clone=Path.Combine(outDir,label);Directory.CreateDirectory(clone);foreach(var p in bytes)File.WriteAllBytes(Path.Combine(clone,p.Key),p.Value);
 try
 {
  for(int attempt=1;attempt<=2;attempt++)
  {
   var host=NewHost(clone,mode);
   try
   {
    Check(Json(host.Store.State)==expected,"full_constructor_whole_state_"+label+"_"+attempt);BusinessStore.Validate(host.Store.State);
    Check(Json(host.Store.State)==expected,"post_Validate_whole_state_"+label+"_"+attempt);
    Check(Private(host,"_accept") is null&&Private(host,"_lifecycleTick") is null&&Private(host,"_mobileLoop") is null,"no_started_loops_"+label+"_"+attempt);
    Same(clone,bytes,"held_constructor_"+label+"_"+attempt);
   }
   finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
   Same(clone,bytes,"disposed_constructor_"+label+"_"+attempt);Lease(clone,label+"_"+attempt);Same(original,bytes,"original_"+label+"_"+attempt);
  }
 }
 finally{Same(original,bytes,"final_original_"+label);Same(clone,bytes,"final_clone_"+label);}
 summaries.Add(new{label,mode,worldSha256=Hash(bytes["business-world.json"]),fullConstructors=2,allStateEqual=true,allJsonBytesEqual=true,noStartLogin=true});
}
File.WriteAllText(Path.Combine(outDir,"summary.json"),JsonSerializer.Serialize(new{status="ACTUAL44_FULL_CONSTRUCTOR_COMPATIBILITY",checks,inputs=summaries,ordinaryTcp=false,crossVersionStartLogin=false},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine("LIUHE44_OLD43_42_FULL_COLD_PASS "+checks);

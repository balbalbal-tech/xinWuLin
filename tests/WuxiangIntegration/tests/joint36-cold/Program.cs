using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
if(args.Length!=7)throw new ArgumentException("joint-source-root original-maps exited-owner53-save-dir exited-fault53-save-dir exited-private32-save-dir exited-private33-save-dir fresh-output");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[6]);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);int checks=0;
void Check(bool yes,string name){if(!yes)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
string J<T>(T x)=>JsonSerializer.Serialize(x,BusinessStore.Json);
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
string projection=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
foreach(var item in new[]{(Name:"owner53",Source:Path.GetFullPath(args[2]),Kind:53,Counter:true),(Name:"fault53",Source:Path.GetFullPath(args[3]),Kind:53,Counter:false),(Name:"private32",Source:Path.GetFullPath(args[4]),Kind:2337,Counter:false),(Name:"private33",Source:Path.GetFullPath(args[5]),Kind:107,Counter:false)})
{
 string clone=Path.Combine(output,item.Name);Directory.CreateDirectory(clone);
 var originals=Directory.GetFiles(item.Source,"*.json",SearchOption.TopDirectoryOnly).ToDictionary(p=>Path.GetFileName(p),File.ReadAllBytes);
 Check(originals.ContainsKey("business-world.json")&&originals.ContainsKey("mobile-bootstrap-save.json"),item.Name+"_actual_exited_save_and_profile_present");
 foreach(var file in originals)File.WriteAllBytes(Path.Combine(clone,file.Key),file.Value);
 var expected=JsonSerializer.Deserialize<OnlineState>(originals["business-world.json"],BusinessStore.Json)!;
 uint id=expected.MobileMetricRecords.Single(p=>item.Kind==53?p.Value.Wuxiang is{Casts.Count:>0} w&&(!item.Counter||w.Casts.Any(c=>c.Counters.Count>0)):expected.MobileTumoCasts![p.Key].Casts.Any(c=>c.SourceSkillId==item.Kind)).Key;var before=expected.MobileMetricRecords[id];
 Check(item.Kind==53?before.Wuxiang!.Casts.Count>0&&(!item.Counter||before.Wuxiang.Casts.Sum(c=>c.Counters.Count)>0):expected.MobileTumoCasts![id].Casts.Any(c=>c.SourceSkillId==item.Kind),item.Name+"_expected_real_source_receipt_exists");
 Check(expected.MobileTumoWorld!.Policy==MobileBladeRootEnduranceContract.RuntimeMode,item.Name+"_actual_source_world_matches_endurance_not_reinterpreted");
 var options=MobileBootstrapLaunch.Parse(["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projection,"--business-data",business,"--maps",maps,"--data-dir",clone,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"])??throw new Exception("CLI");
 for(int pass=1;pass<=2;pass++)
 {
  var host=new BusinessServer(new(business,clone,maps,0,AdventureNavigationPath:east,MobileBootstrap:options));
  try
  {
   var actual=host.Store.State;var after=actual.MobileMetricRecords[id];BusinessStore.Validate(actual);
   Check(J(actual)==J(expected),item.Name+"_constructor"+pass+"_whole_state_semantics_preserved");
   Check(after.Resources==before.Resources&&after.Revision==before.Revision&&after.GlobalR==before.GlobalR,item.Name+"_constructor"+pass+"_resources_revision_rng_unchanged");
   Check(J(after.Wuxiang)==J(before.Wuxiang)&&J(after.RootEnemyCombat)==J(before.RootEnemyCombat),item.Name+"_constructor"+pass+"_exact53_pool_receipts_counter_creation_history_preserved");
   Check(item.Kind==2337?J(actual.MobileTumoCasts)==J(expected.MobileTumoCasts):actual.MobileTumoCasts!.Values.All(o=>o.GunsaoPolicyId is null&&o.GunsaoPolicySha256 is null&&o.GunsaoPolicyFirstSequence is null&&o.Casts.All(c=>c.GunsaoSnapshot is null)),item.Name+"_constructor"+pass+"_2337_exact_existing_or_no_backfill");
   Check(item.Kind==107?J(actual.MobileTumoCasts)==J(expected.MobileTumoCasts):actual.MobileTumoCasts!.Values.All(o=>o.BawangPolicyId is null&&o.BawangPolicySha256 is null&&o.BawangPolicyFirstSequence is null&&o.BawangValuePolicyId is null&&o.BawangValuePolicySha256 is null&&o.BawangValuePolicyFirstSequence is null&&o.Casts.All(c=>c.BawangSnapshot is null)),item.Name+"_constructor"+pass+"_107_exact_existing_or_no_backfill");
   Check(J(actual.MobileAggregatedQi)==J(expected.MobileAggregatedQi)&&J(actual.MobileAggregatedQiExtensions)==J(expected.MobileAggregatedQiExtensions),item.Name+"_constructor"+pass+"_original_Qi_owners_preserved_no_backfill");
   var sessions=(System.Collections.IDictionary)typeof(BusinessServer).GetField("_mobileWuxiangSessions",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
   Check(sessions.Count==0,item.Name+"_constructor"+pass+"_no_transient53_owner_rebound");
  }
  finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
  Check(originals.All(f=>File.ReadAllBytes(Path.Combine(clone,f.Key)).SequenceEqual(f.Value)),item.Name+"_constructor"+pass+"_clone_json_bytes_unchanged_after_dispose");
  Check(originals.All(f=>File.ReadAllBytes(Path.Combine(item.Source,f.Key)).SequenceEqual(f.Value)),item.Name+"_constructor"+pass+"_original_json_bytes_unchanged");
 }
 File.WriteAllText(Path.Combine(output,item.Name+"-public-result.json"),JsonSerializer.Serialize(new{item.Name,boundary="new joint36 actual BusinessServer constructor/cold validation on exact separate prior-candidate clone; no live TCP or Host StartAsync",sourceSaveSha256=Hash(originals["business-world.json"]),before.Resources.Hp,before.Resources.Mp,before.Revision,sourceSkill=item.Kind,wuxiangCasts=before.Wuxiang?.Casts.Count??0,counterWitnesses=before.Wuxiang?.Casts.Sum(c=>c.Counters.Count)??0,originalAndCloneJsonBytesUnchanged=true},new JsonSerializerOptions{WriteIndented=true}));
}
Console.WriteLine("JOINT36_ACTUAL_PRIOR_CANDIDATES_HOST_CONSTRUCTOR_COLD_FINALPASS "+checks);

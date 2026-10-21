using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
if(args.Length!=5)throw new ArgumentException("source-root original-maps exited-extended-save-dir exited-death-save-dir fresh-output");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[4]);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
int checks=0;
void Check(bool yes,string name){if(!yes)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
string J<T>(T x)=>JsonSerializer.Serialize(x,BusinessStore.Json);
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
string projection=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
foreach(var item in new[]{(Name:"extended",Source:Path.GetFullPath(args[2]),Dead:false),(Name:"death",Source:Path.GetFullPath(args[3]),Dead:true)})
{
 string clone=Path.Combine(output,item.Name);Directory.CreateDirectory(clone);
 var originals=Directory.GetFiles(item.Source,"*.json",SearchOption.TopDirectoryOnly).ToDictionary(p=>Path.GetFileName(p),File.ReadAllBytes);
 Check(originals.ContainsKey("business-world.json")&&originals.ContainsKey("mobile-bootstrap-save.json"),item.Name+"_actual_exited_save_and_profile_present");
 foreach(var file in originals)File.WriteAllBytes(Path.Combine(clone,file.Key),file.Value);
 var expected=JsonSerializer.Deserialize<OnlineState>(originals["business-world.json"],BusinessStore.Json)!;
 var id=expected.MobileMetricRecords.Single(p=>p.Value.Chanyuan is not null).Key;var before=expected.MobileMetricRecords[id];
 Check(before.Chanyuan!.Ticks.Count>0&&before.Chanyuan.Grant.TeacherSourceUid==24849,item.Name+"_real_grant_and_ticks_exist");
 Check(item.Dead?before.Resources.Hp==0&&before.RootEnemyCombat!.Deaths.Count>0:before.Resources.Hp>0,item.Name+"_expected_actual_life_state");
 var options=MobileBootstrapLaunch.Parse(["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projection,"--business-data",business,"--maps",maps,"--data-dir",clone,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"])??throw new Exception("CLI");
 // No source save writes, no prepared data normalization and no StartAsync, authentication or selection.
 for(int pass=1;pass<=2;pass++)
 {
  var host=new BusinessServer(new(business,clone,maps,0,AdventureNavigationPath:east,MobileBootstrap:options));
  try
  {
   var actual=host.Store.State;var after=actual.MobileMetricRecords[id];BusinessStore.Validate(actual);
   Check(J(actual)==J(expected),item.Name+"_constructor"+pass+"_whole_state_semantics_preserved");
   Check(after.Resources==before.Resources&&after.Revision==before.Revision&&after.GlobalR==before.GlobalR,item.Name+"_constructor"+pass+"_resources_revision_rng_unchanged");
   Check(J(after.Chanyuan)==J(before.Chanyuan),item.Name+"_constructor"+pass+"_exact_grant_receipts_samples_preserved_no_elapsed_replay");
   Check(J(after.Wuxiang)==J(before.Wuxiang)&&J(after.RootEnemyCombat)==J(before.RootEnemyCombat),item.Name+"_constructor"+pass+"_shield_counter_death_history_preserved");
   Check(J(actual.MobileTumoCasts)==J(expected.MobileTumoCasts)&&J(actual.MobileAggregatedQi)==J(expected.MobileAggregatedQi)&&J(actual.MobileAggregatedQiExtensions)==J(expected.MobileAggregatedQiExtensions),item.Name+"_constructor"+pass+"_all_casts_and_both_Qi_owners_preserved");
   Check(actual.MobileTumoCasts!.Values.All(c=>c.GunsaoPolicyId is null&&c.GunsaoPolicySha256 is null&&c.GunsaoPolicyFirstSequence is null&&c.BawangPolicyId is null&&c.BawangPolicySha256 is null&&c.BawangPolicyFirstSequence is null&&c.BawangValuePolicyId is null&&c.BawangValuePolicySha256 is null&&c.BawangValuePolicyFirstSequence is null&&c.Casts.All(r=>r.GunsaoSnapshot is null&&r.BawangSnapshot is null)),item.Name+"_constructor"+pass+"_old45_does_not_backfill2337_107_markers_or_snapshots");
   var sessions=(System.Collections.IDictionary)typeof(BusinessServer).GetField("_mobileChanyuanSessions",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
   Check(sessions.Count==0,item.Name+"_constructor"+pass+"_no_transient_window_rehydrated");
   Check(item.Dead?after.Resources.Hp==0:after.Resources.Mp==before.Resources.Mp,item.Name+"_constructor"+pass+"_no_resurrection_or_mana_replay");
  }
  finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
  Check(originals.All(f=>File.ReadAllBytes(Path.Combine(clone,f.Key)).SequenceEqual(f.Value)),item.Name+"_constructor"+pass+"_clone_json_bytes_unchanged_after_dispose");
  Check(originals.All(f=>File.ReadAllBytes(Path.Combine(item.Source,f.Key)).SequenceEqual(f.Value)),item.Name+"_constructor"+pass+"_original_json_bytes_unchanged");
 }
 File.WriteAllText(Path.Combine(output,item.Name+"-public-result.json"),JsonSerializer.Serialize(new{item.Name,boundary="actual BusinessServer constructor/cold validation on exact clone; no live TCP or Host StartAsync",sourceSaveSha256=Hash(originals["business-world.json"]),before.Resources.Hp,before.Resources.Mp,before.Resources.MaxMp,before.Revision,ticks=before.Chanyuan.Ticks.Count,deathCount=before.RootEnemyCombat?.Deaths.Count??0,originalAndCloneJsonBytesUnchanged=true},new JsonSerializerOptions{WriteIndented=true}));
}
Console.WriteLine("CHANYUAN_ACTUAL_HOST_CONSTRUCTOR_COLD_FINALPASS "+checks);

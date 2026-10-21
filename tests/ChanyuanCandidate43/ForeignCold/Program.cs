using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
string phase="public_inputs";
try
{
 if(args.Length!=4)throw new ArgumentException("current43_checkout original_maps readonly_actual145_save fresh_output");
 UpgradeProcess.Tests.RuntimePins.Require();
 string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),source=Path.GetFullPath(args[2]),output=Path.GetFullPath(args[3]);
 if(Directory.Exists(output))throw new IOException("fresh_output_required");
 int checks=0;void Check(bool yes,string label){phase=label;if(!yes)throw new InvalidDataException(label);checks++;Console.WriteLine("PASS "+label);}
 string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
 string J<T>(T value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
 Dictionary<string,byte[]> ReadJson(string dir)=>Directory.GetFiles(dir,"*.json",SearchOption.AllDirectories).ToDictionary(p=>Path.GetRelativePath(dir,p),File.ReadAllBytes);
 bool SameJson(string dir,Dictionary<string,byte[]> expected){var got=ReadJson(dir);return got.Keys.Order().SequenceEqual(expected.Keys.Order())&&expected.All(p=>got[p.Key].SequenceEqual(p.Value));}
 var original=ReadJson(source);
 Check(original.Keys.Order().SequenceEqual(new[]{"business-world.json","mobile-bootstrap-save.json"}),"exact_original_two_JSON_set");
 Check(original["business-world.json"].Length==218485&&Hash(original["business-world.json"])=="e6a14ee1880db44038080663a91285d9593145d2d7f75ea8fd99ef9607bd9c12","actual145_exited_world_pin");
 Check(original["mobile-bootstrap-save.json"].Length==180&&Hash(original["mobile-bootstrap-save.json"])=="210c0b3a4db80e2bd2541248f62490e7b56c85dffb15d55bef9b8bc9976cbd2f","actual145_profile_pin");
 Check(Hash(File.ReadAllBytes(maps))=="97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585","original_maps_pin");
 Check(MobileBladeRootCombatContract.ActionCatalogVersion==43,"exact_current43_catalog");
 var expected=JsonSerializer.Deserialize<OnlineState>(original["business-world.json"],BusinessStore.Json)??throw new InvalidDataException("actual145_world_absent");
 BusinessStore.Validate(expected);
 uint id=expected.MobileMetricRecords.Single(x=>x.Value.Chanyuan is not null).Key;
 var casts=expected.MobileTumoCasts![id].Casts;var qi=expected.MobileAggregatedQiRecovery![id];var metric=expected.MobileMetricRecords[id];
 Check(expected.MobileTumoWorld is{Version:50}&&casts.Select(c=>c.SourceSkillId).SequenceEqual(new int?[]{2374,2376,2367})&&casts.All(c=>c.Status=="resolved"),"untouched_actual145_world50_three_resolved_roots");
 Check(qi.OpeningCurrent==1&&qi.OpeningRevision==0&&qi.Current==0&&qi.Revision==2&&qi.Receipts.Length==2,"actual145_two_v5_receipts_complete_owner");
 Check(metric.Chanyuan is{Ticks.Count:2}&&metric.Wuxiang is{Casts.Count:1}&&expected.MobileAggregatedQi is null&&expected.MobileAggregatedQiExtensions is null,"actual145_two45_sole53_no_legacy_owner");
 string business=Path.Combine(root,"server-business/ModernLua/data/npc-learning"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),projection=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json");
 BusinessServer NewHost(string clone)
 {
  var options=MobileBootstrapLaunch.Parse(["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projection,"--business-data",business,"--maps",maps,"--data-dir",clone,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"])??throw new InvalidDataException("launch_options");
  return new BusinessServer(new(business,clone,maps,0,AdventureNavigationPath:east,MobileBootstrap:options));
 }
 var publicRows=new List<object>();Directory.CreateDirectory(output);
 JsonNode rootJson=JsonNode.Parse(original["business-world.json"])??throw new InvalidDataException("root_json");
 JsonObject Cast(JsonNode node,int sourceSkill)=>node["MobileTumoCasts"]![id.ToString()]!["Casts"]!.AsArray().Single(x=>x!["SourceSkillId"]!.GetValue<int>()==sourceSkill)!.AsObject();
 void RunCase(string label,int? from,int? to,string? field,string? expectedCode)
 {
  phase=label;string clone=Path.Combine(output,label);Directory.CreateDirectory(clone);
  foreach(var pair in original)File.WriteAllBytes(Path.Combine(clone,pair.Key),pair.Value);
  byte[] altered=original["business-world.json"];
  if(field is not null)
  {
   var changed=rootJson.DeepClone();var donor=Cast(changed,from!.Value);var target=Cast(changed,to!.Value);
   Check(!target.ContainsKey(field)&&donor[field]is not null,label+"_one_previously_absent_typed_field");
   target[field]=donor[field]!.DeepClone();
   Check(JsonNode.DeepEquals(target[field],Cast(rootJson,from.Value)[field]),label+"_exact_real_donor_value");
   var rest=changed.DeepClone();Cast(rest,to.Value).Remove(field);
   Check(JsonNode.DeepEquals(rest,rootJson),label+"_only_one_added_field_entire_remaining_JSON_exact");
   altered=JsonSerializer.SerializeToUtf8Bytes(changed,BusinessStore.Json);File.WriteAllBytes(Path.Combine(clone,"business-world.json"),altered);
  }
  var baseline=ReadJson(clone);bool accepted=false,exactRejected=false;
  try
  {
   if(expectedCode is null)
   {
    var host=NewHost(clone);
    try
    {
     BusinessStore.Validate(host.Store.State);accepted=true;
     Check(J(host.Store.State)==J(expected),label+"_complete_constructor_state_equal");
     var actual=host.Store.State.MobileMetricRecords[id];
     Check(J(actual.Chanyuan)==J(metric.Chanyuan)&&J(actual.Wuxiang)==J(metric.Wuxiang)&&J(actual.RootEnemyCombat)==J(metric.RootEnemyCombat),label+"_45_53_counter_history_exact");
     Check(J(host.Store.State.MobileTumoCasts)==J(expected.MobileTumoCasts)&&J(host.Store.State.MobileAggregatedQiRecovery)==J(expected.MobileAggregatedQiRecovery),label+"_all_roots_snapshots_markers_v5_anchor_exact");
     Check(actual.Resources==metric.Resources&&actual.Revision==metric.Revision&&actual.GlobalR==metric.GlobalR,label+"_resource_revision_rng_exact");
     foreach(string name in new[]{"_mobileChanyuanSessions","_mobileTumoSessions"})
      Check(((System.Collections.IDictionary)typeof(BusinessServer).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(host)!).Count==0,label+"_no_transient_"+name);
     Check(SameJson(clone,baseline),label+"_held_Host_all_JSON_set_and_bytes_unchanged");
    }
    finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
   }
   else
   {
    try
    {
     var unexpected=NewHost(clone);
     // Unexpected success must fail without invoking BusinessServer.DisposeAsync's Save.
     unexpected.Store.Dispose();
     throw new InvalidOperationException("foreign_typed_field_incorrectly_accepted");
    }
    catch(InvalidDataException error)when(error.GetType()==typeof(InvalidDataException)&&error.Message==expectedCode)
    {exactRejected=true;Check(true,label+"_exact_InvalidDataException_"+expectedCode);}
    Check(exactRejected,label+"_specific_rejection_not_any_error");
   }
  }
  finally
  {
   Check(SameJson(source,original),label+"_original_JSON_set_bytes_unchanged_even_on_failure");
   Check(SameJson(clone,baseline),label+"_clone_all_JSON_set_bytes_unchanged_after_exit");
  }
  using(var lease=new FileStream(Path.Combine(clone,"business-world.lock"),FileMode.Open,FileAccess.ReadWrite,FileShare.None))Check(lease.Length==0,label+"_real_lease_released");
  Check(!Directory.EnumerateFiles(clone,"*.tmp",SearchOption.AllDirectories).Any(),label+"_no_transition_tmp");
  publicRows.Add(new{label,sourceSkill=from,targetSkill=to,field,expectedCode,accepted,exactRejected,cloneWorldSha256=Hash(altered),originalAndCloneJsonSetBytesUnchanged=true});
 }
 try
 {
  RunCase("untouched-control",null,null,null,null);
  RunCase("v5-stamp-on-2367",2374,2367,"AggregatedQiRecovery","aggregated_qi_recovery_stamp_forbidden");
  RunCase("2367-snapshot-on-2374",2367,2374,"MingjingSnapshot","mingjing_snapshot_for_other_root");
 }
 finally{Check(SameJson(source,original),"all_cases_original_exact");}
 File.WriteAllText(Path.Combine(output,"PUBLIC_RESULT.json"),JsonSerializer.Serialize(new{status="PASS",checks,sourceWorldSha256=Hash(original["business-world.json"]),boundary="one untouched complete BusinessServer constructor/Validate/Dispose and two exact named constructor rejection clones; no Start/Login/Save on foreign cases",cases=publicRows,fullJsonSetsAndBytesChecked=true,newGameplay=false},new JsonSerializerOptions{WriteIndented=true}));
 Console.WriteLine("CURRENT43_TYPED_FOREIGN_COLD_PASS "+checks);
}
catch(Exception error){Console.Error.WriteLine("CURRENT43_TYPED_COLD_FAILURE "+JsonSerializer.Serialize(new{phase,exceptionType=error.GetType().FullName,code="stop_no_retry"}));Environment.ExitCode=1;}

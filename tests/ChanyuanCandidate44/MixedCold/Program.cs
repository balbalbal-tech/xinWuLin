using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;

string phase="public_inputs";
try
{
 if(args.Length!=5)throw new ArgumentException("current44_checkout maps readonly43_mixed145 readonly42_mixed210 fresh_output");
 UpgradeProcess.Tests.RuntimePins.Require();
 string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),source43=Path.GetFullPath(args[2]),source42=Path.GetFullPath(args[3]),output=Path.GetFullPath(args[4]);
 bool Within(string child,string parent)=>child==parent||child.StartsWith(parent.TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar,StringComparison.Ordinal);
 if(Directory.Exists(output)||File.Exists(output)||Within(output,root)||Within(output,source43)||Within(output,source42)||Within(source43,output)||Within(source42,output)||source43==source42)throw new IOException("fresh_disjoint_output_required");
 int checks=0;
 void Check(bool yes,string label){phase=label;if(!yes)throw new InvalidDataException(label);checks++;Console.WriteLine("PASS "+label);}
 string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
 string J<T>(T value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
 Dictionary<string,byte[]> ReadJson(string dir)
 {
  var files=Directory.GetFiles(dir,"*.json",SearchOption.AllDirectories);
  if(files.Length>16||files.Any(p=>(File.GetAttributes(p)&FileAttributes.ReparsePoint)!=0)||files.Sum(p=>new FileInfo(p).Length)>32*1024*1024)throw new InvalidDataException("bounded_plain_JSON_input_required");
  return files.ToDictionary(p=>Path.GetRelativePath(dir,p),File.ReadAllBytes);
 }
 bool SameJson(string dir,Dictionary<string,byte[]> expected)
 {var got=ReadJson(dir);return got.Keys.Order().SequenceEqual(expected.Keys.Order())&&expected.All(p=>got[p.Key].SequenceEqual(p.Value));}
 string[] FileSet(string dir)=>Directory.GetFiles(dir,"*",SearchOption.AllDirectories).Select(p=>Path.GetRelativePath(dir,p)).Order().ToArray();
 void RequireFreeLease(string dir,string label)
 {using var lease=new FileStream(Path.Combine(dir,"business-world.lock"),FileMode.Open,FileAccess.ReadWrite,FileShare.None);Check(lease.Length==0,label);}
 var original43=ReadJson(source43);var original42=ReadJson(source42);
 var files43=FileSet(source43);var files42=FileSet(source42);
 Check(files43.SequenceEqual(new[]{"business-world.json","business-world.lock","mobile-bootstrap-save.json"})&&files42.SequenceEqual(files43),"two_exact_exited_three_file_sets");
 Check(original43.Keys.Order().SequenceEqual(new[]{"business-world.json","mobile-bootstrap-save.json"})&&original42.Keys.Order().SequenceEqual(original43.Keys.Order()),"two_exact_recursive_JSON_sets");
 Check(original43["business-world.json"].Length==218485&&Hash(original43["business-world.json"])=="e6a14ee1880db44038080663a91285d9593145d2d7f75ea8fd99ef9607bd9c12","actual43_mixed145_world_pin");
 Check(original42["business-world.json"].Length==241784&&Hash(original42["business-world.json"])=="22766dfd13c3fbd8cf9185bf95196b46e9835a7cd21fbb036195eb0803dd058d","actual42_mixed210_world_pin");
 foreach(var pair in new[]{("old43",original43),("old42",original42)})
  Check(pair.Item2["mobile-bootstrap-save.json"].Length==180&&Hash(pair.Item2["mobile-bootstrap-save.json"])=="210c0b3a4db80e2bd2541248f62490e7b56c85dffb15d55bef9b8bc9976cbd2f",pair.Item1+"_profile_pin");
 RequireFreeLease(source43,"old43_original_lease_free");RequireFreeLease(source42,"old42_original_lease_free");
 Check(Hash(File.ReadAllBytes(maps))=="97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585","original_maps_pin");
 Check(MobileBladeRootCombatContract.ActionCatalogVersion==44,"exact_current44_catalog");
 Check(MobileChanyuanLearningContract.CapabilitySha256=="b40938079f50dacdd98531d1e212f5abce8d941c1fb2e44acdfd552678143eb2","unchanged_exact45_capability");
 string business=Path.Combine(root,"server-business/ModernLua/data/npc-learning"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),projection=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json");
 BusinessServer NewHost(string clone)
 {
  var options=MobileBootstrapLaunch.Parse(["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projection,"--business-data",business,"--maps",maps,"--data-dir",clone,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"])??throw new InvalidDataException("launch_options");
  return new BusinessServer(new(business,clone,maps,0,AdventureNavigationPath:east,MobileBootstrap:options));
 }
 Directory.CreateDirectory(output);var rows=new List<object>();
 void Cold(string label,string source,Dictionary<string,byte[]> original,bool old43)
 {
  phase=label;
  var expected=JsonSerializer.Deserialize<OnlineState>(original["business-world.json"],BusinessStore.Json)??throw new InvalidDataException("world_absent");
  BusinessStore.Validate(expected);string entireBefore=J(expected);
  uint id=expected.MobileMetricRecords.Single(x=>x.Value.Chanyuan is not null).Key;
  var metric=expected.MobileMetricRecords[id];var ledger=expected.MobileTumoCasts![id];
  int?[] sequence=old43?[2374,2376,2367]:[2374,2376,107,2337,110];
  Check(expected.MobileTumoWorld is{Version:50}&&ledger.Casts.Select(c=>c.SourceSkillId).SequenceEqual(sequence)&&ledger.Casts.All(c=>c.Status=="resolved"),label+"_exact_world50_actual_resolved_sequence");
  Check(metric.Chanyuan is{Ticks.Count:2}&&metric.Wuxiang is{Casts.Count:1},label+"_actual_learned45_two_ticks_sole53");
  if(old43)
  {
   var qi=expected.MobileAggregatedQiRecovery![id];
   Check(qi.OpeningCurrent==1&&qi.OpeningRevision==0&&qi.Current==0&&qi.Revision==2&&qi.Receipts.Length==2,label+"_actual_v5_two_receipts");
   Check(expected.MobileAggregatedQi is null&&expected.MobileAggregatedQiExtensions is null&&ledger.Casts.All(c=>c.LiuheSnapshot is null)&&ledger.LiuhePolicyId is null&&ledger.LiuheValuePolicyId is null,label+"_no_110_or_legacy_backfill_input");
   Check(ledger.Casts[0].AggregatedQiRecovery is not null&&ledger.Casts[1].AggregatedQiRecovery is not null&&ledger.Casts[2].MingjingSnapshot is not null&&ledger.MingjingPolicyFirstSequence==3,label+"_actual_v5_cast_stamps_and_2367_marker_snapshot");
  }
  else
  {
   var qi=expected.MobileAggregatedQiExtensions![id];
   Check(qi.OpeningCurrent==1&&qi.OpeningRevision==0&&qi.Current==0&&qi.Revision==2&&qi.Receipts.Length==2,label+"_actual_v4_two_receipts");
   Check(expected.MobileAggregatedQi is null&&expected.MobileAggregatedQiRecovery is null&&ledger.Casts.All(c=>c.AggregatedQiRecovery is null&&c.MingjingSnapshot is null)&&ledger.MingjingPolicyId is null,label+"_no_v5_or_2367_backfill_input");
   Check(ledger.Casts[0].AggregatedQiExtension is not null&&ledger.Casts[1].AggregatedQiExtension is not null&&ledger.Casts[4].LiuheSnapshot is not null&&ledger.LiuhePolicyFirstSequence==5&&ledger.LiuheValuePolicyFirstSequence==5&&ledger.BawangPolicyFirstSequence==3&&ledger.GunsaoPolicyFirstSequence==4,label+"_actual_v4_cast_stamps_110_107_2337_markers");
  }
  string clone=Path.Combine(output,label);Directory.CreateDirectory(clone);
  foreach(var pair in original)File.WriteAllBytes(Path.Combine(clone,pair.Key),pair.Value);
  var baseline=ReadJson(clone);
  try
  {
   var host=NewHost(clone);
   try
   {
    BusinessStore.Validate(host.Store.State);var actual=host.Store.State;var actualMetric=actual.MobileMetricRecords[id];
    Check(J(actual)==entireBefore,label+"_complete_constructor_state_equal");
    Check(J(actual.MobileTumoWorld)==J(expected.MobileTumoWorld),label+"_world50_policy_hash_not_reinterpreted");
    Check(J(actualMetric.Chanyuan)==J(metric.Chanyuan)&&J(actualMetric.Wuxiang)==J(metric.Wuxiang)&&J(actualMetric.RootEnemyCombat)==J(metric.RootEnemyCombat),label+"_45_53_counter_full_history_exact");
    Check(J(actual.MobileTumoCasts)==J(expected.MobileTumoCasts),label+"_all_casts_snapshots_markers_exact");
    Check(J(actual.MobileAggregatedQi)==J(expected.MobileAggregatedQi)&&J(actual.MobileAggregatedQiExtensions)==J(expected.MobileAggregatedQiExtensions)&&J(actual.MobileAggregatedQiRecovery)==J(expected.MobileAggregatedQiRecovery),label+"_all_v3_v4_v5_owners_anchors_receipts_exact");
    Check(actualMetric.Resources==metric.Resources&&actualMetric.Revision==metric.Revision&&actualMetric.GlobalR==metric.GlobalR,label+"_resources_revision_rng_exact");
    foreach(string name in new[]{"_mobileChanyuanSessions","_mobileTumoSessions"})
     Check(((System.Collections.IDictionary)typeof(BusinessServer).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(host)!).Count==0,label+"_no_transient_"+name);
    Check(SameJson(clone,baseline),label+"_held_Host_recursive_JSON_set_bytes_exact");
    Check(FileSet(clone).SequenceEqual(new[]{"business-world.json","business-world.lock","mobile-bootstrap-save.json"})&&new FileInfo(Path.Combine(clone,"business-world.lock")).Length==0,label+"_held_Host_exact_file_set_lock_metadata_only");
   }
   finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
   RequireFreeLease(clone,label+"_lease_released_after_Dispose");
   Check(FileSet(clone).SequenceEqual(new[]{"business-world.json","business-world.lock","mobile-bootstrap-save.json"})&&File.ReadAllBytes(Path.Combine(clone,"business-world.lock")).Length==0,label+"_stopped_exact_file_set_empty_lock_bytes");
   var stopped=JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(clone,"business-world.json")),BusinessStore.Json)??throw new InvalidDataException("stopped_world_absent");
   BusinessStore.Validate(stopped);Check(J(stopped)==entireBefore,label+"_stopped_full_semantics_equal");
   rows.Add(new{label,inputWorldSha256=Hash(original["business-world.json"]),wholeStateExact=true,allHistoricalOwnersExact=true,originalAndCloneJsonSetBytesExact=true,leaseReleased=true,startAsync=false,login=false});
  }
  finally
  {
   Check(SameJson(source,original),label+"_original_recursive_JSON_set_bytes_unchanged_even_failure");
   Check(SameJson(clone,baseline),label+"_clone_recursive_JSON_set_bytes_unchanged_after_exit");
   Check(FileSet(clone).SequenceEqual(new[]{"business-world.json","business-world.lock","mobile-bootstrap-save.json"}),label+"_clone_finally_exact_full_file_set");
   RequireFreeLease(clone,label+"_clone_finally_lease_free");
  }
 }
 try
 {
  Cold("old43-mixed145",source43,original43,true);
  Cold("old42-mixed210",source42,original42,false);
 }
 finally
 {
  Check(SameJson(source43,original43)&&FileSet(source43).SequenceEqual(files43),"old43_original_postcheck_whole_JSON_and_file_set");
  Check(SameJson(source42,original42)&&FileSet(source42).SequenceEqual(files42),"old42_original_postcheck_whole_JSON_and_file_set");
  RequireFreeLease(source43,"old43_original_postcheck_lease_free");RequireFreeLease(source42,"old42_original_postcheck_lease_free");
 }
 File.WriteAllText(Path.Combine(output,"PUBLIC_RESULT.json"),JsonSerializer.Serialize(new{status="PASS",checks,boundary="two independent unchanged old mixed inputs; complete current44 constructor/Validate/Dispose; no Start/Login/gameplay or save migration",cases=rows},new JsonSerializerOptions{WriteIndented=true}));
 Console.WriteLine("PRIVATE44_MIXED_COLD_PASS "+checks);
}
catch(Exception error){Console.Error.WriteLine("PRIVATE44_MIXED_COLD_FAILURE "+JsonSerializer.Serialize(new{phase,exceptionType=error.GetType().FullName,code="stop_no_retry"}));Environment.ExitCode=1;}

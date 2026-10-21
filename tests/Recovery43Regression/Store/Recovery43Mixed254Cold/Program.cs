using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
if(args.Length!=4)throw new ArgumentException("private43 checkout, exact original maps, readonly exited formal254 interop save, fresh output");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),source=Path.GetFullPath(args[2]),output=Path.GetFullPath(args[3]);
if(Directory.Exists(output))throw new IOException("fresh_output_required");
int checks=0;void Check(bool value,string name){if(!value)throw new InvalidDataException(name);checks++;Console.WriteLine("PASS43 "+name);}
string J<T>(T value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
var original=Directory.GetFiles(source,"*.json",SearchOption.TopDirectoryOnly).ToDictionary(p=>Path.GetFileName(p)??throw new InvalidDataException("input_filename_missing"),p=>File.ReadAllBytes(p));
Check(original.Count==2&&original.ContainsKey("business-world.json")&&original.ContainsKey("mobile-bootstrap-save.json"),"exact_two_exited_JSON_files_only_never_read_live_lock");
Check(Hash(original["business-world.json"])=="c3567e68bd5a9f7320ae1385ac41c946a73196367d6d36c1b7085480f9daf452","actual_formal254_mixed211_world_pin");
Check(Hash(original["mobile-bootstrap-save.json"])=="210c0b3a4db80e2bd2541248f62490e7b56c85dffb15d55bef9b8bc9976cbd2f","actual_formal254_profile_pin");
Check(Hash(File.ReadAllBytes(maps))=="97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585","original_map_data_only_pin");
var expected=JsonSerializer.Deserialize<OnlineState>(original["business-world.json"],BusinessStore.Json)??throw new InvalidDataException("source_world_missing");
Check(MobileBladeRootCombatContract.ActionCatalogVersion==43,"new43_host_not_old253_or_private34");
Check(expected.MobileTumoWorld is{Version:50},"real_endurance_world_marker_not_rewritten");
var id=expected.MobileMetricRecords.Single(x=>x.Value.Chanyuan is not null).Key;
var metric=expected.MobileMetricRecords[id];var ledger=expected.MobileTumoCasts?[id]??throw new InvalidDataException("source_cast_ledger_missing");
var owner=expected.MobileAggregatedQiExtensions?[id]??throw new InvalidDataException("source_v4_owner_missing");
Check(ledger.Casts.Count==6&&ledger.Casts.Select(c=>c.SourceSkillId??throw new InvalidDataException("source_skill_id_missing")).SequenceEqual(new[]{2367,2374,2376,107,2337,2367}),"actual_six_source_cast_prefix");
Check(ledger.Casts.All(c=>c.Status!="pending"),"source_casts_not_pending_no_resume_scheduling_claim");
Check(ledger.Casts.Single(c=>c.SourceSkillId==107).BawangSnapshot is not null&&ledger.Casts.Single(c=>c.SourceSkillId==2337).GunsaoSnapshot is not null,"real107_2337_snapshots_present");
Check(ledger.BawangPolicyId is not null&&ledger.BawangValuePolicyId is not null&&ledger.GunsaoPolicyId is not null,"real107_2337_exact_policy_markers_present");
Check(owner.Current==0&&owner.Revision==2&&owner.Receipts.Length==2,"real_highest_v4_zero_rev2_two_receipts");
Check(ledger.Casts.Where(c=>c.SourceSkillId==2367).Count()==2&&ledger.Casts.Where(c=>c.SourceSkillId==2367).All(c=>c.MingjingSnapshot is not null&&c.ManaCost==10&&c.Requirement!.WeaponType==1010),"actual2367_two_namedMP10_casts_and_typed_snapshots");
Check(ledger.MingjingPolicyId==MobileMingjingRootContract.PolicyId&&ledger.MingjingPolicySha256==MobileMingjingRootContract.Sha256&&ledger.MingjingPolicyFirstSequence==ledger.Casts.First(c=>c.SourceSkillId==2367).Sequence,"actual2367_all_three_policy_markers");
Check(metric.Chanyuan is{Ticks.Count:2}&&metric.Chanyuan.Grant.TeacherSourceUid==24849,"real45_grant_and_two_original_ticks");
Check(metric.Wuxiang is not null,"real53_owner_preserved_with45");
Check(expected.MobileAggregatedQiRecovery is null,"formal254_contains_no_private_recovery_owner");
Directory.CreateDirectory(output);string clone=Path.Combine(output,"private-clone");Directory.CreateDirectory(clone);
foreach(var x in original)File.WriteAllBytes(Path.Combine(clone,x.Key!),x.Value);
string business=Path.Combine(root,"server-business/ModernLua/data/npc-learning"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),projection=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json");
var options=MobileBootstrapLaunch.Parse(["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projection,"--business-data",business,"--maps",maps,"--data-dir",clone,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"])??throw new InvalidDataException("launch_options");
object? Private(BusinessServer host,string name)=>(typeof(BusinessServer).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)??throw new MissingFieldException(name)).GetValue(host);
try
{
 for(int pass=1;pass<=2;pass++)
 {
  var host=new BusinessServer(new(business,clone,maps,0,AdventureNavigationPath:east,MobileBootstrap:options));
  try
  {
   var actual=host.Store.State;BusinessStore.Validate(actual);var after=actual.MobileMetricRecords[id];
   Check(J(actual)==J(expected),"constructor"+pass+"_entire_state_exact_no_loss_or_backfill");
   Check(after.Resources==metric.Resources&&after.Revision==metric.Revision&&after.GlobalR==metric.GlobalR,"constructor"+pass+"_all_resources_revision_rng_exact");
   Check(J(after.Chanyuan)==J(metric.Chanyuan)&&J(after.Wuxiang)==J(metric.Wuxiang),"constructor"+pass+"_45_and53_all_receipts_exact");
   Check(J(after.RootEnemyCombat)==J(metric.RootEnemyCombat),"constructor"+pass+"_counter_death_history_exact");
   Check(J(actual.MobileTumoCasts)==J(expected.MobileTumoCasts),"constructor"+pass+"_107_2337_and_all_cast_markers_snapshots_exact");
   Check(J(actual.MobileAggregatedQi)==J(expected.MobileAggregatedQi)&&J(actual.MobileAggregatedQiExtensions)==J(expected.MobileAggregatedQiExtensions),"constructor"+pass+"_v3_and_v4_complete_canonical_owners_exact");
   Check(actual.MobileAggregatedQiRecovery is null&&actual.MobileTumoCasts![id].Casts.All(c=>c.AggregatedQiRecovery is null&&c.LieyangSlowPlan is null&&c.LieyangSlowAudit is null),"constructor"+pass+"_no_v5_owner_stamp_plan_or_audit_backfill");
   foreach(var c in actual.MobileTumoCasts![id].Casts)
   {
    var d=MobileTumoDemoPolicy.DefinitionFor(actual,c);
    Check(d is not null&&d.DefinitionId==c.DefinitionId&&d.ConfigurationDigest==c.ConfigurationDigest,"constructor"+pass+"_exact_historic_provider_source"+c.SourceSkillId);
   }
   var view=MobileAggregatedQiRecoveryStorePolicy.View(actual,id);
   Check(view.Activated&&view.Current==owner.Current&&view.Revision==owner.Revision,"constructor"+pass+"_new_view_reads_highest0_rev2_never_initial1");
   Check(J(actual)==J(expected),"constructor"+pass+"_highest_view_does_not_allocate_or_mutate");
   Check(((System.Collections.IDictionary)(Private(host,"_mobileChanyuanSessions")??throw new InvalidDataException("chanyuan_sessions_missing"))).Count==0,"constructor"+pass+"_no45_transient_window_rehydrated");
   Check(((System.Collections.IDictionary)(Private(host,"_mobileTumoSessions")??throw new InvalidDataException("tumo_sessions_missing"))).Count==0,"constructor"+pass+"_no_old_cast_runtime_rehydrated");
   Check(Private(host,"_lieyangSlowActivator") is null&&Private(host,"_lieyangSlowBoundEntry") is null,"constructor"+pass+"_no_slow_lease_or_target_rehydrated");
  }
  finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
  Check(original.All(f=>File.ReadAllBytes(Path.Combine(clone,f.Key!)).SequenceEqual(f.Value)),"constructor"+pass+"_clone_JSON_bytes_exact_after_dispose");
  Check(original.All(f=>File.ReadAllBytes(Path.Combine(source,f.Key!)).SequenceEqual(f.Value)),"constructor"+pass+"_readonly_original_JSON_bytes_exact");
 }
}
finally
{
 // Verify input preservation even on a failing constructor; never read lock or token files.
 if(!original.All(f=>File.ReadAllBytes(Path.Combine(source,f.Key!)).SequenceEqual(f.Value)))throw new InvalidDataException("readonly_original_bytes_changed");
}
File.WriteAllText(Path.Combine(output,"public-summary.json"),JsonSerializer.Serialize(new{status="PASS",checks,boundary="two actual BusinessServer constructors on clone; no StartAsync, Auth, login, ordinary187 or84",sourceWorldSha256=Hash(original["business-world.json"]),sourceProfileSha256=Hash(original["mobile-bootstrap-save.json"]),castSources=new[]{2367,2374,2376,107,2337,2367},highestQiCurrent=owner.Current,highestQiRevision=owner.Revision,chanyuanTicks=metric.Chanyuan!.Ticks.Count,originalAndCloneJsonBytesUnchanged=true,newRecoveryOwnerAllocated=false},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine("RECOVERY43_MIXED_FORMAL254_COLD_PASS "+checks);

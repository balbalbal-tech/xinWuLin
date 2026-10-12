using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Shared;
#if !LEGACY_SEED
using Jianxia2.Client.Business;
#endif

if(args.Length!=3)throw new ArgumentException("production-tree, private-output-directory, seed-input-directory-or-dash");
string tree=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[1]);
if(Directory.Exists(output))throw new InvalidOperationException("new_output_required");
Directory.CreateDirectory(output);QaEnvironment.Initialize(tree);
var checks=new List<string>();bool passed=false;string? failure=null;
void Check(bool ok,string label){if(!ok)throw new InvalidOperationException("assertion:"+label);checks.Add(label);Console.WriteLine("PASS "+label);}
string Sha(byte[] data)=>Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant();
try
{
#if LEGACY_SEED
    if(args[2]!="-")throw new ArgumentException("legacy_seed_no_input");
    using(var f=new Fixture(Path.Combine(output,"save"),true))
    {
        foreach(var action in new[]{"level-60","learn-all-skills","grant-equipment","grant-potions"})f.Act(action);
        f.Act("travel-out");f.Cast(105004);f.Act("reset-monsters");f.Act("travel-return");var last=f.Act("travel-out");
        System.IO.File.WriteAllBytes(Path.Combine(output,"legacy-departure-request.json"),WireJson.Encode(last));
        Check(f.Combat.Monsters.Count==5,"legacy_original_host_five_instances");
        Check(f.Combat.Resolutions.Count==5,"legacy_actual_spawn_cast_return_history");
        byte[] raw=System.IO.File.ReadAllBytes(f.File);
        Check(!System.Text.Encoding.UTF8.GetString(raw).Contains("DeploymentId",StringComparison.OrdinalIgnoreCase),"legacy_original_serialization_has_no_deployment_field");
        System.IO.File.WriteAllBytes(Path.Combine(output,"legacy-view.json"),WireJson.Encode(f.View()));
        System.IO.File.WriteAllText(Path.Combine(output,"SEED_IDENTITY.json"),JsonSerializer.Serialize(new{schemaVersion=1,scope="actual unchanged-base Host fixture save; fixture auth/contact/position, not TCP",sha256=Sha(raw),bytes=raw.Length,requestSha256=Sha(System.IO.File.ReadAllBytes(Path.Combine(output,"legacy-departure-request.json"))),viewSha256=Sha(System.IO.File.ReadAllBytes(Path.Combine(output,"legacy-view.json"))),checks}));
    }
    using(var cold=QaEnvironment.OpenStore(Path.Combine(output,"save"),true,Fixture.Rules))
        Check(cold.State.CombatTestWorld!.Players[1].Combat!.Monsters.Count==5,"legacy_original_host_cold_replay");
#else
    string input=Path.GetFullPath(args[2]);byte[] legacy=System.IO.File.ReadAllBytes(Path.Combine(input,"save/business-world.json"));
    using(var id=JsonDocument.Parse(System.IO.File.ReadAllBytes(Path.Combine(input,"SEED_IDENTITY.json"))))
        Check(id.RootElement.GetProperty("sha256").GetString()==Sha(legacy)&&id.RootElement.GetProperty("bytes").GetInt32()==legacy.Length&&id.RootElement.GetProperty("requestSha256").GetString()==Sha(System.IO.File.ReadAllBytes(Path.Combine(input,"legacy-departure-request.json")))&&id.RootElement.GetProperty("viewSha256").GetString()==Sha(System.IO.File.ReadAllBytes(Path.Combine(input,"legacy-view.json"))),"legacy_input_actual_sha_bound");
    Check(!System.Text.Encoding.UTF8.GetString(legacy).Contains("DeploymentId",StringComparison.OrdinalIgnoreCase),"legacy_input_has_no_added_field");
    string save=Path.Combine(output,"save");Directory.CreateDirectory(save);System.IO.File.WriteAllBytes(Path.Combine(save,"business-world.json"),legacy);
    void RejectCold(string name,byte[] good,Action<OnlineState> mutate)
    {
        var altered=JsonSerializer.Deserialize<OnlineState>(good,BusinessStore.Json)!;mutate(altered);
        var bytes=JsonSerializer.SerializeToUtf8Bytes(altered,BusinessStore.Json);string dir=Path.Combine(output,"negative-"+name);Directory.CreateDirectory(dir);
        string path=Path.Combine(dir,"business-world.json");System.IO.File.WriteAllBytes(path,bytes);bool rejected=false;
        try{using var unexpected=QaEnvironment.OpenStore(dir,true,Fixture.Rules);}catch(InvalidDataException){rejected=true;}
        Check(rejected&&System.IO.File.ReadAllBytes(path).SequenceEqual(bytes),name);
    }
    byte[] upgraded;CombatTestState oldView,newView;
    using(var f=new Fixture(save,false))
    {
        oldView=f.View();var original=f.Combat.Monsters.ToDictionary(x=>x.Key,x=>JsonSerializer.Serialize(x.Value,BusinessStore.Json));
        Check(f.Combat.DeploymentId is null&&f.Combat.Monsters.Count==5,"new_host_reads_legacy_five_without_upgrading");
        Check(f.Live().SequenceEqual(legacy)&&System.IO.File.ReadAllBytes(f.File).SequenceEqual(legacy),"legacy_roundtrip_and_queries_byte_unchanged");
        var oldRequest=JsonSerializer.Deserialize<CombatTestActionRequest>(System.IO.File.ReadAllBytes(Path.Combine(input,"legacy-departure-request.json")),WireJson.Options)!;
        Check(f.Service.Command(f.Caller,oldRequest) is{Accepted:true,Saved:true,WasReplay:true}&&f.Combat.Monsters.Count==5&&f.Live().SequenceEqual(legacy)&&System.IO.File.ReadAllBytes(f.File).SequenceEqual(legacy),"legacy_saved_departure_replay_does_not_upgrade");
        var reset=f.Request("reset-monsters");int generation=f.Combat.SpawnGeneration;
        f.Store.BeforeReplace=()=>throw new IOException("controlled deployment pre-replace");var failed=f.Service.Command(f.Caller,reset);
        Check(!failed.Accepted&&!failed.Saved&&!f.Store.WholeTransitionUnpublished&&f.Live().SequenceEqual(legacy)&&System.IO.File.ReadAllBytes(f.File).SequenceEqual(legacy),"explicit_upgrade_pre_replace_is_atomic");
        f.Store.BeforeReplace=null;var result=f.Service.Command(f.Caller,reset);
        Check(result is{Accepted:true,Saved:true,WasReplay:false},"explicit_reset_upgrade_saved_once");
        Check(f.Combat.DeploymentId==CombatTestDeployment.HumanoidSeven&&f.Combat.Monsters.Count==7&&f.Combat.SpawnGeneration==generation+1,"explicit_reset_new_seven_deployment");
        Check(f.Combat.Resolutions.Take(f.Combat.Resolutions.Count-1).All(r=>r.DeploymentId is null)&&f.Combat.Resolutions[^1].DeploymentId==CombatTestDeployment.HumanoidSeven,"historical_spawn_versions_not_rewritten");
        foreach(var pair in original.OrderBy(p=>p.Key))
        {
            var before=JsonSerializer.Deserialize<StoredCombatTestMonster>(pair.Value,BusinessStore.Json)!;var now=f.Combat.Monsters[pair.Key];
            Check(before.TemplateKey==now.TemplateKey&&before.ModelResource==now.ModelResource&&before.Position==now.Position&&before.MaxHp==now.MaxHp&&before.PhysicalMin==now.PhysicalMin&&before.OuterDefense==now.OuterDefense,"original_monster_source_retained_"+pair.Key);
        }
        foreach(long id in new long[]{105006,105007})
        {
            var m=f.Combat.Monsters[id];var source=f.Combat.Monsters[105004];
            Check(m.TemplateKey=="无赖"&&m.ModelResource==source.ModelResource&&m.Level==9&&m.MaxHp==144&&m.PhysicalMin==6&&m.PhysicalMax==10&&m.OuterDefense==4,"extra_wulai_exact_original_fields_"+id);
            var point=Jianxia2.BusinessHost.CombatTestMap.CombatTestMapProfile.Project(m.Position);
            Check(QaEnvironment.Catalog.Navigation.Contains(m.Position)&&QaEnvironment.Catalog.Navigation.TryPlan(Jianxia2.BusinessHost.CombatTestMap.CombatTestMapProfile.Arrival,point.X,point.Z,out var plan,out _)&&plan is not null,"extra_wulai_actual_navigation_path_"+id);
        }
        byte[] after=f.Live(),disk=System.IO.File.ReadAllBytes(f.File);
        Check(f.Service.Command(f.Caller,reset) is{Accepted:true,Saved:true,WasReplay:true}&&f.Live().SequenceEqual(after)&&System.IO.File.ReadAllBytes(f.File).SequenceEqual(disk),"saved_reset_nonce_replay_zero_mutation");
        newView=f.View();upgraded=f.Live();System.IO.File.WriteAllBytes(Path.Combine(output,"upgraded-before-cast.json"),upgraded);
        f.Cast(105006);Check(f.Combat.Monsters[105006].Hp<144&&f.Combat.Monsters[105007].Hp==144,"new_target_original_executor_damage_is_per_instance");
        int sevenGeneration=f.Combat.SpawnGeneration;f.Act("reset-monsters");
        Check(f.Combat.DeploymentId==CombatTestDeployment.HumanoidSeven&&f.Combat.Monsters.Count==7&&f.Combat.SpawnGeneration==sevenGeneration+1,"fresh_reset_keeps_exact_seven_new_generation");
        f.Act("travel-return");Check(f.View().Combat is{GsMap:100,Monsters.Count:0},"seven_deployment_return_preserves_safe_return");
        f.Act("travel-out");Check(f.Combat.DeploymentId==CombatTestDeployment.HumanoidSeven&&f.Combat.Monsters.Count==7,"next_explicit_departure_uses_seven");
    }
    using(var cold=QaEnvironment.OpenStore(save,true,Fixture.Rules))
        Check(cold.State.CombatTestWorld!.Players[1].Combat is{DeploymentId:CombatTestDeployment.HumanoidSeven,Monsters.Count:7},"mixed_legacy_and_new_history_complete_cold_replay");
    string returnOnly=Path.Combine(output,"legacy-return");Directory.CreateDirectory(returnOnly);System.IO.File.WriteAllBytes(Path.Combine(returnOnly,"business-world.json"),legacy);
    using(var f=new Fixture(returnOnly,false))
    {
        f.Act("travel-return");Check(f.Combat.DeploymentId is null&&f.Combat.Monsters.Count==5,"legacy_return_does_not_redeploy");
        f.Act("travel-out");Check(f.Combat.DeploymentId==CombatTestDeployment.HumanoidSeven&&f.Combat.Monsters.Count==7,"legacy_next_departure_explicitly_deploys_seven");
    }
    using(var cold=QaEnvironment.OpenStore(returnOnly,true,Fixture.Rules))
        Check(cold.State.CombatTestWorld!.Players[1].Combat!.Monsters.Count==7,"legacy_return_departure_cold_replay");
    string unknown=Path.Combine(output,"after-replace");Directory.CreateDirectory(unknown);System.IO.File.WriteAllBytes(Path.Combine(unknown,"business-world.json"),legacy);
    using(var f=new Fixture(unknown,false))
    {
        var q=f.Request("reset-monsters");f.Store.AfterWholeTransitionReplace=()=>throw new IOException("controlled deployment post-replace");
        var rejected=f.Service.Command(f.Caller,q);
        Check(!rejected.Accepted&&!rejected.Saved&&f.Service.Faulted&&f.Store.WholeTransitionUnpublished&&f.Live().SequenceEqual(legacy)&&!System.IO.File.ReadAllBytes(f.File).SequenceEqual(legacy),"upgrade_unknown_preserves_old_live_and_new_disk_without_retry");
    }
    using(var cold=QaEnvironment.OpenStore(unknown,true,Fixture.Rules))
        Check(cold.State.CombatTestWorld!.Players[1].Combat is{DeploymentId:CombatTestDeployment.HumanoidSeven,Monsters.Count:7},"upgrade_unknown_cold_reads_actual_durable_seven");
    RejectCold("unknown_deployment_rejected",upgraded,s=>s.CombatTestWorld!.Players[1].Combat!.DeploymentId="unknown");
    RejectCold("missing_extra_instance_rejected",upgraded,s=>s.CombatTestWorld!.Players[1].Combat!.Monsters.Remove(105006));
    RejectCold("extra_instance_attribute_tamper_rejected",upgraded,s=>s.CombatTestWorld!.Players[1].Combat!.Monsters[105006].MaxHp++);
    RejectCold("extra_instance_source_key_tamper_rejected",upgraded,s=>s.CombatTestWorld!.Players[1].Combat!.Monsters[105006].SourceKey="sort3");
    RejectCold("history_current_version_mismatch_rejected",upgraded,s=>s.CombatTestWorld!.Players[1].Combat!.Resolutions[^1].DeploymentId=null);
    RejectCold("nonspawn_deployment_metadata_rejected",upgraded,s=>s.CombatTestWorld!.Players[1].Combat!.Resolutions.Single(r=>r.Intent.Action=="cast-skill").DeploymentId=CombatTestDeployment.HumanoidSeven);
    RejectCold("new_target_in_legacy_generation_rejected",upgraded,s=>s.CombatTestWorld!.Players[1].Combat!.Resolutions.Single(r=>r.Intent.Action=="cast-skill").Intent=s.CombatTestWorld.Players[1].Combat!.Resolutions.Single(r=>r.Intent.Action=="cast-skill").Intent with{TargetId=105006});
    RejectCold("new_history_cannot_downgrade_to_legacy",upgraded,s=>s.CombatTestWorld!.Players[1].Combat!.Resolutions[0].DeploymentId=CombatTestDeployment.HumanoidSeven);
    var binding=new CombatTestViewBinding(1,1,1,1,"fixture-session","fixture-map",105,10008);var projection=new CombatTestMonsterProjection();
    Check(projection.Bind(binding)&&projection.TryApply(binding,oldView),"client_legacy_five_projection");
    var premature=newView with{Combat=newView.Combat! with{Monsters=newView.Combat!.Monsters.Select(m=>m with{Generation=oldView.Combat!.Monsters[0].Generation}).ToArray()}};
    Check(!projection.TryApply(binding,premature),"client_upgrade_requires_real_new_generation");
    Check(projection.TryApply(binding,newView)&&projection.Frame!.Monsters.Count==7,"client_explicit_new_generation_seven_projection");
    Check(projection.Frame!.Monsters.Where(m=>m.ModelResource=="monster_10019").Select(m=>m.EntityId).Distinct().Count()==3,"three_entities_share_one_original_model_binding");
    Check(!projection.TryApply(binding,oldView),"client_deployment_downgrade_rejected");
    var wrong=newView with{Combat=newView.Combat! with{Monsters=newView.Combat!.Monsters.Select(m=>m.EntityId==105006?m with{SourceKey="sort3"}:m).ToArray()}};
    Check(!projection.TryApply(binding,wrong),"client_duplicate_source_key_rejected");
    var envelope=new CombatTestReply{RequestId=new string('1',32),RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,State=newView};
    Check(CombatTestEnvelope.TryReply(new(CombatTestOp.Reply,WireJson.Encode(envelope with{State=oldView})),out _),"legacy_wire_without_deployment_still_admitted");
    byte[] wire=WireJson.Encode(envelope);Check(CombatTestEnvelope.TryReply(new(CombatTestOp.Reply,wire),out _),"new_wire_deployment_exact_shape");
    var node=JsonNode.Parse(wire)!;node["state"]!["combat"]!["deploymentId"]=null;
    Check(!CombatTestEnvelope.TryReply(new(CombatTestOp.Reply,System.Text.Encoding.UTF8.GetBytes(node.ToJsonString())),out _),"wire_explicit_null_deployment_rejected");
    Check(System.IO.File.ReadAllBytes(Path.Combine(input,"save/business-world.json")).SequenceEqual(legacy),"original_seed_input_preserved");
#endif
    passed=true;
}
catch(Exception e){failure=e.ToString();Console.Error.WriteLine(e);}
finally
{
#if LEGACY_SEED
    string mode="legacy-seed";
#else
    string mode="upgrade";
#endif
    System.IO.File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{passed,mode,checks=checks.Count,labels=checks,failure,scope="real in-process Store/service/cold plus pure Client admission; synthetic auth/contact/canonical position; no TCP/Godot/pixel claim"},new JsonSerializerOptions{WriteIndented=true}));
}
if(!passed)Environment.Exit(1);

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterStory;
if(args.Length!=2)throw new ArgumentException("Usage: OrdinaryTaskItemGate <source-root> <private-fixture-parent>");
string source=Path.GetFullPath(args[0]),resources=Path.Combine(source,"server-business/Online/StarterStory/Resources"),work=Path.Combine(Path.GetFullPath(args[1]),"ordinary-item-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(work);
using(var manifest=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(resources,"manifest.json"))))foreach(var f in manifest.RootElement.GetProperty("files").EnumerateArray()){string rel="original/"+f.GetProperty("path").GetString();string target=Path.Combine(work,rel);Directory.CreateDirectory(Path.GetDirectoryName(target)!);File.Copy(Path.Combine(resources,rel),target);}
foreach(string n in new[]{"manifest.json","first-slice-source-contract.json","task-runtime-bindings.json","source-kill-trigger.v1.json"})File.Copy(Path.Combine(resources,n),Path.Combine(work,n));
var original=StarterStoryCatalog.Load(work);var originalAction=original.Definitions[262].Actions!.Finish.Single(a=>a.Kind==StarterStoryActionKind.SourceItem);
var oldType=typeof(StarterStoryCatalog).Assembly.GetType("Jianxia2.BusinessHost.StarterStory.StarterStoryService",true)!;
object FixtureService(Type t,StarterStoryCatalog catalog){object value=RuntimeHelpers.GetUninitializedObject(t);t.GetField("catalog",BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(value,catalog);return value;}
string Precheck(Type t,StarterStoryCatalog c,StoredAdventurePlayer p,IReadOnlyList<StarterStoryAction>? actions)=>(string)t.GetMethod("OrdinarySourceGrantCapacityCode",BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(FixtureService(t,c),new object?[]{p,actions})!;
StoredAdventurePlayer Player(int cells=8,int weight=100)=>new(){Inventory=new(){Width=cells,Height=1,MaximumWeight=weight,BagSlots=Enumerable.Repeat(0L,cells).ToList()}};
var defaults=new List<object>();foreach(var v in new[]{(8,100),(0,100),(8,34),(8,35)}){var p=Player(v.Item1,v.Item2);string old=Precheck(oldType,original,p,[originalAction]),current=Precheck(typeof(StarterStoryService),original,p,[originalAction]);Check(old==current,"default_capacity_parity");defaults.Add(new{cells=v.Item1,weight=v.Item2,code=current});}
using var contract=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(resources,"first-slice-source-contract.json")));
var prize=contract.RootElement.GetProperty("actionsAndRewards").EnumerateArray().Single(r=>r.GetProperty("cells")[0].GetString()=="244").GetProperty("cells").EnumerateArray().Select(c=>c.GetString()!).ToArray();prize[2]="2,96,1,1";prize[3]="新手上衣包";
File.WriteAllText(Path.Combine(work,"task-content-overrides.json"),JsonSerializer.Serialize(new{schemaVersion=1,classification="NEW-reconstruction-content-not-original-GS",tables=new{prize=new[]{prize}}}));
var changed=StarterStoryCatalog.Load(work);var phase=changed.Definitions[262].Actions!.Finish;var alternative=phase.Single(a=>a.Kind==StarterStoryActionKind.SourceItem);
Check(alternative.Text=="2,96,1,1"&&alternative.SourceName=="新手上衣包","source_admitted_alternative");
var player=Player();string before=JsonSerializer.Serialize(player);string oldCode=Precheck(oldType,changed,player,phase),newCode=Precheck(typeof(StarterStoryService),changed,player,phase);
Check(oldCode==""&&newCode=="starter_item_capability_unsupported","ordinary_mismatch_fixed_before_phase");Check(JsonSerializer.Serialize(player)==before,"precheck_no_mutation");
Check(phase.First().Kind==StarterStoryActionKind.Experience,"preceding_reward_action_exists");
var mobile=StarterStoryMobileV2Catalog.Load(work);Check(mobile.Capability(262)=="","mobile_v2_alternative_capability_unchanged");
var resolved=mobile.SourceItems.ResolveGrantArguments(alternative.Text,alternative.SourceName);Check(mobile.ItemBindings.Any(x=>x.TaskId==262&&x.DefinitionIdentity==resolved.Identity),"mobile_v2_alternative_binding_retained");
string serviceSource=File.ReadAllText(Path.Combine(source,"server-business/Online/StarterStory/StarterStoryService.cs"));Check(serviceSource.Contains("return OrdinarySourceGrantCapacityCode(player, task.Actions?.Accept);")&&serviceSource.Contains("return OrdinarySourceGrantCapacityCode(player, task.Actions?.Finish);"),"both_phase_prechecks_use_gate");Check(serviceSource.IndexOf("code = canApply(heldPlayer, heldActor);")<serviceSource.IndexOf("stage(next, player, actor, effects);"),"whole_phase_check_precedes_all_mutation");
Check(serviceSource.Contains("string capacity = OrdinarySourceGrantCapacityCode(player, [action]);"),"grant_weapon_defense_uses_same_gate");
Console.WriteLine(JsonSerializer.Serialize(new{status="ORDINARY_TASK_ITEM_GATE_COMPONENT_PASS",baselineHostSha256=Hash(File.ReadAllBytes(typeof(StarterStoryCatalog).Assembly.Location)),defaults,sourceAdmittedAlternative=new{alternative.Text,alternative.SourceName},oldOrdinaryPrecheck=oldCode,newOrdinaryPrecheck=newCode,precedingExperienceActionBlockedBeforeStage=true,precheckPlayerUnchanged=true,mobileV2AlternativeCapabilityAndBindingRetained=true,originalDescriptor=new{original.OriginalReward.Name,original.OriginalReward.Genre,original.OriginalReward.Detail,original.OriginalReward.Particular,original.OriginalReward.Weight},actualGrantExecuted=false,executeTransactionOrSaveCalled=false,actualIntegratedHostBuildPending=true}));
static void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);}static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();

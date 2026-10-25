using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.BusinessHost.StarterStory;
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
if(args.Length!=4)throw new ArgumentException("resources temporary-fixtures baseline|candidate output-json");
string resources=Path.GetFullPath(args[0]),fixtures=Path.GetFullPath(args[1]);
if(Directory.Exists(fixtures))throw new ArgumentException("fixture directory must not exist");
Directory.CreateDirectory(fixtures);
bool candidate=args[2]=="candidate";
var checks=new List<string>();
void Check(bool value,string name){if(!value)throw new Exception(name);checks.Add(name);}
void Reject(Action action,string name){try{action();}catch(InvalidDataException){checks.Add(name);return;}throw new Exception(name);}
void Copy(string source,string target){Directory.CreateDirectory(target);foreach(string file in Directory.GetFiles(source))File.Copy(file,Path.Combine(target,Path.GetFileName(file)));foreach(string sub in Directory.GetDirectories(source))Copy(sub,Path.Combine(target,Path.GetFileName(sub)));}
var off=StarterStoryMobileV2Catalog.Load(resources);var items=off.SourceItems;
string Variant(string name,bool enabled,bool expressions=false,string? accept=null,string? finish=null,Action<string[]>? itemEdit=null){
 string target=Path.Combine(fixtures,name);Copy(resources,target);
 var binding=JsonNode.Parse(File.ReadAllText(Path.Combine(target,"task-runtime-bindings.json")))!.AsObject();binding["acceptItemAvailabilityEnabled"]=enabled;binding["conditionExpressionsEnabled"]=expressions;
 File.WriteAllText(Path.Combine(target,"task-runtime-bindings.json"),binding.ToJsonString());
 if(accept is not null||finish is not null){
  var main=off.Story.SourceAdmission!.EffectiveTables["main"].Single(x=>x.Id==261).Cells.ToArray();main[5]=accept??"";main[6]=finish??"";
  string[] item=["9001","Item","0","0","10015","1","synthetic display only","","",""];itemEdit?.Invoke(item);
  string[] level=["9002","Lv","1","","","","","","",""];
  File.WriteAllText(Path.Combine(target,"task-content-overrides.json"),JsonSerializer.Serialize(new{schemaVersion=1,classification="NEW-reconstruction-content-not-original-GS",tables=new{main=new[]{main},condition=new[]{item,level}}}));
 }
 return target;
}
// Entire catalog loaders, not just direct condition compilation. All original bytes remain pinned and unchanged.
var on=StarterStoryMobileV2Catalog.Load(Variant("raw-on",true));
Check(!off.AcceptItemAvailabilityEnabled&&on.AcceptItemAvailabilityEnabled,"shipping-default-false");
Check(off.Identity!=on.Identity&&off.SourceIdentity!=on.SourceIdentity,"enabled-catalog-identities-distinct");
Check(off.Story.Definitions.Keys.Order().SequenceEqual(new[]{261,262,263}),"shipping-three-definitions");
Check(off.Story.Definitions.Keys.Order().SequenceEqual(on.Story.Definitions.Keys.Order()),"raw-optin-admission-unchanged");
var original=off.Story.SourceAdmission!;
var conditionRows=original.Tables["condition"].GroupBy(r=>r.Id).ToDictionary(g=>g.Key,g=>g.ToArray());
int rawAcceptItemReferences=original.Tables["main"].Sum(r=>Regex.Matches(r.Cells[5],"[0-9]+").Cast<Match>().Count(m=>int.TryParse(m.Value,out int id)&&conditionRows.TryGetValue(id,out var rows)&&rows.Any(c=>c.Cells[1]=="Item")));
Check(rawAcceptItemReferences==0,"original-accept-has-zero-item-references");
var disabled=StarterStoryMobileV2Catalog.Load(Variant("synthetic-off",false,accept:"9001"));
Check(!disabled.Story.Definitions.ContainsKey(261),"synthetic-default-denied");
string freshRoot=Variant("synthetic-on",true,accept:"9001");var fresh=StarterStoryMobileV2Catalog.Load(freshRoot);
var freshAdmission=fresh.Story.SourceAdmission!.Admissions.Single(x=>x.Id==261);
Check(fresh.Story.Definitions.ContainsKey(261)==candidate,candidate?"synthetic-optin-admitted":"baseline-defect-reproduced");
if(candidate){
 Check(fresh.Capability(261)=="","synthetic-mobile-capability-admitted");
 Check(fresh.Story.Definitions[261].Conditions!.Accept.Single().Kind==StarterStoryConditionKind.SourceItemAvailability,"synthetic-item-leaf-preserved");
 Check(fresh.Story.Definitions[261].SourceRuleIdentity==fresh.SourceIdentity,"synthetic-fresh-definition-identity");
 var compile=typeof(StarterStoryMobileV2Catalog).GetMethod("Compile",BindingFlags.Instance|BindingFlags.NonPublic)!;
 Check((string)compile.Invoke(fresh,new object[]{fresh.Story.Definitions[261],off.SourceIdentity,fresh.ExperienceRulesVersion})! == "mobile_task_v2_source_identity","stale-source-identity-denied");
 Reject(()=>new StarterStoryMobileV2Catalog(fresh.Story,off.SourceIdentity,fresh.Storage,fresh.ActiveSlots,fresh.ExperienceRulesVersion),"stale-whole-catalog-rejected");
}
Check(fresh.Identity!=off.Identity&&fresh.SourceIdentity!=off.SourceIdentity,"synthetic-requires-distinct-catalog-identity");
foreach(var (name,expr,accept,finish) in new[]{("finish",false,"","9001"),("both-phases",false,"9001","9001"),("hidden-finish-or",true,"","9002|9001"),("finish-group",true,"","(9002|9001)")}){
 var c=StarterStoryMobileV2Catalog.Load(Variant(name,true,expr,accept,finish));Check(!c.Story.Definitions.ContainsKey(261),name+"-denied");
}
foreach(var (name,expr,accept) in new[]{("accept-and",false,"9002&9001"),("accept-or",true,"9002|9001"),("accept-group",true,"(9002|9001)")}){
 var c=StarterStoryMobileV2Catalog.Load(Variant(name,true,expr,accept,""));Check(c.Story.Definitions.ContainsKey(261)==candidate,name+(candidate?"-admitted":"-baseline-denied"));
 if(candidate)Check(c.Story.Definitions[261].Conditions!.Accept.Any(x=>x.Kind==StarterStoryConditionKind.SourceItemAvailability),name+"-item-retained");
}
foreach(var (name,edit) in new (string,Action<string[]> )[]{("unknown-tuple",c=>c[4]="65535"),("zero-quantity",c=>c[5]="0"),("large-quantity",c=>c[5]="32768"),("extra-executable-field",c=>c[7]="1")}){
 var c=StarterStoryMobileV2Catalog.Load(Variant(name,true,accept:"9001",itemEdit:edit));Check(!c.Story.Definitions.ContainsKey(261),name+"-denied");
}
var ordinaryOff=StarterStoryCatalog.LoadOrdinaryMobileProfile(resources);var ordinaryOn=StarterStoryCatalog.LoadOrdinaryMobileProfile(Variant("ordinary-on",true));
Check(ordinaryOn.SourceAdmission is null&&ordinaryOn.Definitions.Values.All(d=>d.Conditions!.Accept.Concat(d.Conditions.Finish).All(c=>c.Kind!=StarterStoryConditionKind.SourceItemAvailability)),"ordinary-profile-no-item-optin");
Check(JsonSerializer.Serialize(ordinaryOff.Definitions)==JsonSerializer.Serialize(ordinaryOn.Definitions),"ordinary-profile-byte-equivalent");
Reject(()=>StarterStoryCatalog.LoadOrdinaryMobileProfile(freshRoot),"ordinary-overlay-denied");
// Pure read adapter fixture only: no store, listener, world validation, task execution or replay.
StoredAdventurePlayer Empty()=>new(){CharacterId=1,CharacterGeneration=1,Revision=1,Inventory=new(){Width=8,Height=8,MaximumWeight=1000000,NextInstanceId=10,BagSlots=Enumerable.Repeat(0L,64).ToList()}};
var query=new SourceItemKey(0,0,10015);var player=Empty();
Check(GsTaskItemRoomAdapter.CountVerifiedTaskOnly(items,player,[],[],query).Count==0,"empty-task-only-count-zero");
player.Inventory.Items[1]=new(){InstanceId=1,Generation=1,Genre=0,Detail=0,Particular=10015,Quantity=1,Name="legacy",SourceCatalogSha256=StarterStoryCatalog.SourceSha256};player.Inventory.BagSlots[0]=1;
Check(GsTaskItemRoomAdapter.CountVerifiedTaskOnly(items,player,[],[],query).Count is null,"ordinary-item-not-treated-as-zero");
player=Empty();var d=items.RequireGrant(query);string raw=string.Join(',',new[]{d.Key.Genre,d.Key.Detail,d.Key.Particular,d.Quantity}.Concat(d.NativeArgumentTail));string hash=new('a',64);
var authority=AuthorizedTaskItemGrant.FromCompiledFinish(items,new(1,263,1,hash,hash,hash,1,1,1,2,1),raw,d.Name);
var proposal=SourceItemInventoryHostAdapter.StageTaskGrant(items,player,authority,[],0,0);player.Inventory=proposal.Inventory;player.Revision=proposal.PlayerRevision;
Check(GsTaskItemRoomAdapter.CountVerifiedTaskOnly(items,player,[proposal.Receipt],[],query).Count==1,"pure-task-item-count-one");
player.Inventory.Items[2]=new(){InstanceId=2,Generation=1,Genre=0,Detail=0,Particular=10015,Quantity=1,Name="legacy",SourceCatalogSha256=StarterStoryCatalog.SourceSha256};player.Inventory.BagSlots[1]=2;
Check(GsTaskItemRoomAdapter.CountVerifiedTaskOnly(items,player,[proposal.Receipt],[],query).Count is null,"mixed-item-inventory-denied");
var oldReceipt=new StoredMobileTaskReceipt(1,261,false,2,1,2968,0,0,1,[],0,0,0,[]);string oldJson=JsonSerializer.Serialize(oldReceipt,BusinessStore.Json);
Check(!oldJson.Contains("ItemAvailabilityProofs",StringComparison.OrdinalIgnoreCase),"old-json-proof-property-omitted");
Check(JsonSerializer.Serialize(oldReceipt with{ItemAvailabilityProofs=null},BusinessStore.Json)==oldJson,"old-json-null-byte-equivalent");
Check(JsonSerializer.Deserialize<StoredMobileTaskReceipt>(oldJson,BusinessStore.Json)!.ItemAvailabilityProofs is null,"old-json-remains-no-authority");
object Snapshot(StarterStoryMobileV2Catalog c)=>new{c.Identity,c.SourceIdentity,Definitions=c.Story.Definitions.Keys.Order().ToArray(),Denied=c.Denied.OrderBy(x=>x.Key).ToArray(),Admissions=c.Story.SourceAdmission!.Admissions.Select(x=>new{x.Id,x.Diagnostics,Admitted=x.Definition is not null}).ToArray()};
string parity=JsonSerializer.Serialize(new{Off=Snapshot(off),On=Snapshot(on),OldJson=oldJson});
var result=new{mode=args[2],checks=checks.Count,passed=checks,rawAcceptItemReferences,originalItemRows=original.Tables["condition"].Count(r=>r.Cells[1]=="Item"),baselineDefectDiagnostics=freshAdmission.Diagnostics,syntheticAdmitted=freshAdmission.Definition is not null,shippingIdentity=off.Identity,optInIdentity=on.Identity,freshSyntheticIdentity=fresh.Identity,paritySha256=SourceItemCatalog.Digest(parity),gameplayExecuted=false,storeExecuted=false,originalGsOrLuaExecuted=false,fullTaskReplayExecuted=false};
File.WriteAllText(args[3],JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");File.WriteAllText(args[3]+".parity",parity+"\n");Console.WriteLine(JsonSerializer.Serialize(result));

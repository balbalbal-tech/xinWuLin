using System.Reflection;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Shared;
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
void Reject(Action a){try{a();throw new Exception("unexpected admission");}catch(InvalidDataException){checks++;}}
var off=StarterStoryMobileV2Catalog.Load(args[0]);var on=StarterStoryMobileV2Catalog.Load(args[1]);
string catalogJson=JsonSerializer.Serialize(new{off.Identity,off.SourceIdentity,Definitions=off.Story.Definitions.Keys.OrderBy(x=>x).ToArray(),Denied=off.Denied.OrderBy(x=>x.Key).Select(x=>new{x.Key,x.Value}).ToArray()});
var oldReceipt=new StoredMobileTaskReceipt(1,261,false,2,1,2968,0,0,1,[],0,0,0,[]);
string oldJson=JsonSerializer.Serialize(oldReceipt,BusinessStore.Json);var baseline=File.ReadAllLines(args[2]);Check(catalogJson==baseline[0]);Check(oldJson==string.Join("\n",baseline.Skip(1)));Check(!oldJson.Contains("ItemAvailabilityProofs",StringComparison.OrdinalIgnoreCase));
Check(!off.AcceptItemAvailabilityEnabled&&on.AcceptItemAvailabilityEnabled);Check(off.Identity!=on.Identity&&off.SourceIdentity!=on.SourceIdentity);
Check(off.Story.Definitions.Keys.OrderBy(x=>x).SequenceEqual(on.Story.Definitions.Keys.OrderBy(x=>x)));
var items=on.SourceItems;
using var rows=JsonDocument.Parse(JsonSerializer.Serialize(new[]{new{cells=new[]{"9001","Item","0","0","10015","1","name","","",""}},new{cells=new[]{"9002","Lv","1","","","","","","",""}}}));
foreach(bool expr in new[]{false,true})foreach(bool finish in new[]{false,true})Reject(()=>StarterStoryConditionRules.Compile(finish?"":"9001",finish?"9001":"",rows.RootElement,expr,false,items));
foreach(string finish in new[]{"9001","9002|9001","9002&(9001|9002)"})Reject(()=>StarterStoryConditionRules.Compile("",finish,rows.RootElement,true,true,items));
var accept=StarterStoryConditionRules.Compile("9001","",rows.RootElement,false,true,items);Check(accept.Accept[0].Kind==StarterStoryConditionKind.SourceItemAvailability);
var or=StarterStoryConditionRules.Compile("9002|9001","",rows.RootElement,true,true,items);int visits=0;Check(or.Evaluate(false,x=>{visits++;return x.Kind==StarterStoryConditionKind.MinimumLevel;}));Check(visits==1);
var reverse=StarterStoryConditionRules.Compile("9001|9002","",rows.RootElement,true,true,items);visits=0;Check(reverse.Evaluate(false,x=>{visits++;return x.Kind==StarterStoryConditionKind.MinimumLevel;}));Check(visits==2);
// Pure compiler/catalog fixture only: private construction avoids altering pinned
// source tables or shipping bindings. No server/game/task execution is invoked.
var defs=on.Story.Definitions.ToDictionary(x=>x.Key,x=>x.Value);defs[261]=defs[261] with{Conditions=accept};
var ctor=typeof(StarterStoryCatalog).GetConstructors(BindingFlags.Instance|BindingFlags.NonPublic).Single();
var story=(StarterStoryCatalog)ctor.Invoke(new object?[]{defs,null,null,null});
foreach(string property in new[]{"SourceAdmission","SourceItems"})typeof(StarterStoryCatalog).GetProperty(property,BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(story,typeof(StarterStoryCatalog).GetProperty(property,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(on.Story));
var fixture=new StarterStoryMobileV2Catalog(story,on.SourceIdentity,on.Storage,on.ActiveSlots,on.ExperienceRulesVersion);Check(fixture.Capability(261)=="");
var condition=accept.Accept[0];
Check(MobileTaskItemAvailabilityPolicy.FromValidatedPrefix(fixture,[],[],1,1,1,261,condition) is null);
Reject(()=>MobileTaskItemAvailabilityPolicy.FromValidatedPrefix(off,[],[],1,1,1,261,condition));
var player=new StoredAdventurePlayer{CharacterId=1,CharacterGeneration=1,Revision=1,Inventory=new(){Width=8,Height=8,MaximumWeight=1000000,NextInstanceId=10,BagSlots=Enumerable.Repeat(0L,64).ToList()}};
// Synthetic grant fixture tests prefix/proof serialization, not task/action eligibility.
var grantDefinition=items.RequireGrant(new(0,0,10015));
string raw=string.Join(',',new[]{grantDefinition.Key.Genre,grantDefinition.Key.Detail,grantDefinition.Key.Particular,grantDefinition.Quantity}.Concat(grantDefinition.NativeArgumentTail));
var context=new SourceItemGrantContext(1,263,1,fixture.Story.Definitions[263].SourceRuleIdentity!,new string('a',64),new string('b',64),1,1,1,2,1);
var authority=AuthorizedTaskItemGrant.FromCompiledFinish(items,context,raw,grantDefinition.Name);
var staged=SourceItemInventoryHostAdapter.StageTaskGrant(items,player,authority,[],0,0);SourceItemGrantReceipt[] grants=[staged.Receipt];
var proof=MobileTaskItemAvailabilityPolicy.FromValidatedPrefix(fixture,grants,[],1,1,2,261,condition)!;
Check(proof.Available==1&&proof.Required==1&&proof.Version==1&&proof.PlayerRevision==2&&proof.CatalogIdentity==fixture.Identity);
Check(proof==MobileTaskItemAvailabilityPolicy.FromValidatedPrefix(fixture,grants,[],1,1,2,261,condition));
Check(proof!=proof with{Available=2});Check(proof!=proof with{OwnerId=2});Check(proof!=proof with{ConditionSourceId=9002});
Reject(()=>MobileTaskItemAvailabilityPolicy.FromValidatedPrefix(fixture,grants,[],1,1,1,261,condition));
Reject(()=>MobileTaskItemAvailabilityPolicy.FromValidatedPrefix(fixture,grants,[],2,1,2,261,condition));
var later=MobileTaskItemAvailabilityPolicy.FromValidatedPrefix(fixture,grants,[],1,1,3,261,condition)!;Check(later.PrefixIdentity!=proof.PrefixIdentity);
var definition=authority.Definition;var move=new SourceItemLocationReceipt(1,1,1,fixture.Identity,definition.PolicyIdentity,new string('b',64),new string('a',64),2,3,2,99,true,staged.Receipt.InstanceId,1,definition.Identity,0,definition.Equipment!.InventorySlot,0,0,"");move=move with{ReceiptIdentity=SourceItemLocationContract.ReceiptIdentity(move)};
Reject(()=>MobileTaskItemAvailabilityPolicy.FromValidatedPrefix(fixture,grants,[move],1,1,2,261,condition));
Check(MobileTaskItemAvailabilityPolicy.FromValidatedPrefix(fixture,grants,[move],1,1,3,261,condition) is null);
Check(MobileTaskItemAvailabilityPolicy.FromValidatedPrefix(fixture,grants,[],1,1,2,261,condition)==proof);
var receipt=oldReceipt with{PlayerRevision=3,ItemAvailabilityProofs=Array.AsReadOnly(new[]{proof})};string encoded=JsonSerializer.Serialize(receipt,BusinessStore.Json);Check(encoded.Contains("ItemAvailabilityProofs",StringComparison.OrdinalIgnoreCase));
var roundtrip=JsonSerializer.Deserialize<StoredMobileTaskReceipt>(encoded,BusinessStore.Json)!;Check(roundtrip.ItemAvailabilityProofs!.Single()==proof);
Check(JsonSerializer.Serialize(oldReceipt with{ItemAvailabilityProofs=null},BusinessStore.Json)==oldJson);
File.WriteAllText(args[3],catalogJson+"\n"+oldJson+"\n");
Console.WriteLine(JsonSerializer.Serialize(new{checks,defaultIdentity=off.Identity,optInIdentity=on.Identity,defaultDefinitions=off.Story.Definitions.Keys.OrderBy(x=>x),optInDefinitions=on.Story.Definitions.Keys.OrderBy(x=>x),taskAdmissionDelta=on.Story.Definitions.Keys.Except(off.Story.Definitions.Keys).ToArray(),gameplayExecuted=false,fullTaskReplayExecuted=false}));

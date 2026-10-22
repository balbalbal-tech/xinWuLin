using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
using Reply=Jianxia2.Shared.StarterStoryReply;
if(args.Length!=3)throw new ArgumentException("root maps fresh-output");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh_output_required");Directory.CreateDirectory(output);
int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
var original=StarterStoryCatalog.LoadOrdinaryMobileProfile(Path.Combine(root,"server-business/Online/StarterStory/Resources"));
var source=original.Definitions[261];
string Capability(StarterStoryDefinition d)=>StarterStoryMobileCapability.Compile(d,out _);
Check(Capability(source)=="","original source task compiles");
Check(Capability(source with{SourceRuleIdentity=null})=="mobile_starter_source_identity","action shape without verified origin rejected");
Check(Capability(source with{Id=262})=="mobile_starter_legacy_task_domain","compatible shape262 rejected by explicit legacy wire/save domain before mutation");
Check(Capability(original.Definitions[262])=="mobile_starter_legacy_task_domain","original262 outside legacy Mobile domain");
Check(Capability(source with{ToKey="weapons"})=="mobile_starter_npc_capability","unverified Mobile NPC endpoint rejected");
Check(Capability(source with{Actions=null})=="mobile_starter_action_missing","missing actions rejected");
Check(Capability(source with{Conditions=null})=="mobile_starter_condition_missing","missing conditions rejected");
Check(Capability(source with{Conditions=original.Definitions[262].Conditions})=="mobile_starter_condition_capability","unadmitted predecessor condition rejected by Mobile");
Check(Capability(source with{Actions=original.Definitions[262].Actions})=="mobile_starter_finish_action_capability","unadmitted equipment reward rejected by Mobile");
Check(Capability(source with{Actions=original.Definitions[263].Actions})=="mobile_starter_accept_action_capability","unadmitted variable reset rejected by Mobile");
var json=JsonNode.Parse(File.ReadAllText(Path.Combine(root,"server-business/Online/StarterStory/Resources/first-slice-source-contract.json")))!;
var actions=json["actionsAndRewards"]!;
actions.AsArray().Single(n=>n!["cells"]![0]!.GetValue<string>()=="243")!["cells"]![2]="20";
Check(Capability(source with{Actions=StarterStoryActionRules.Compile("241","243&964",JsonSerializer.SerializeToElement(actions))})=="mobile_starter_reward_capability","source20 stays ordinary-valid but Mobile10-only");
actions.AsArray().Single(n=>n!["cells"]![0]!.GetValue<string>()=="243")!["cells"]![1]="UnverifiedLua";
try{StarterStoryActionRules.Compile("241","243&964",JsonSerializer.SerializeToElement(actions));throw new Exception("unsupported action admitted");}catch(InvalidDataException e){Check(e.Message=="starter_action_kind_unsupported","unknown source script action explicit unsupported");}
var credentials=StarterHostFixture.Credentials();uint actor=0;string save=Path.Combine(output,"private-runtime");
async Task<Reply> Call(StarterHostWire c,ushort op,Versioned request)=>(await c.Call(op,request)).Json<Reply>();
async Task<Reply> Open(StarterHostWire c){var s=await Call(c,StarterStoryOp.StateRequest,new EmptyRequest());return await Call(c,StarterStoryOp.Open,new StarterStoryOpenRequest{NpcKey="yesou",ExpectedRevision=s.State!.Revision});}
StarterStoryTaskRequest Intent(Reply r,int id)=>new(){TaskId=id,Session=r.Menu!.Session,ExpectedRevision=r.State!.Revision};
try{
 await using(var f=new StarterHostFixture(root,maps,save)){
  await f.Host.StartAsync();await using var c=await f.Register(credentials);
  actor=(await StarterHostFixture.Create(c,StarterHostFixture.Intent())).CharacterId;await StarterHostFixture.Select(c,actor);
  var movement=(await c.Call(AdventureMovementOp.Move,StarterHostFixture.Move(await StarterHostFixture.State(c),StarterHostFixture.Target("yesou")))).Json<AdventureMovementReply>();
  Check(movement.Accepted,"ordinary actual movement accepted");var moving=movement.State!;
  for(int i=0;moving.Moving&&i<1000;i++)moving=await f.Step(c,moving);
  Check(!moving.Moving&&f.Navigation.CanContact(new(moving.GsMap,moving.XQ16,moving.YQ16),"yesou"),"ordinary actual scheduler reaches source NPC");
  // Isolated test-only configuration changes an EXISTING persisted task ID.
  // No new persisted task domain, source override, or production switch is added.
  var definitions=original.Definitions.ToDictionary(x=>x.Key,x=>x.Value);
  using var configuration=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"tests/StarterStoryMobileCapabilities/fixtures/ordinary-same-mechanism.json")));
  var config=configuration.RootElement;int configuredId=config.GetProperty("taskId").GetInt32();
  string Text(string key)=>config.GetProperty(key).GetString()!;
  var sourceJson=JsonNode.Parse(File.ReadAllText(Path.Combine(root,"server-business/Online/StarterStory/Resources/first-slice-source-contract.json")))!;
  definitions[configuredId]=original.Definitions[configuredId] with{Name=Text("name"),FromNpc=Text("fromNpc"),ToNpc=Text("toNpc"),FromKey=Text("fromKey"),ToKey=Text("toKey"),
   Actions=StarterStoryActionRules.Compile(Text("acceptActions"),Text("finishActions"),JsonSerializer.SerializeToElement(sourceJson["actionsAndRewards"])),
   Conditions=StarterStoryConditionRules.Compile(Text("acceptConditions"),Text("finishConditions"),JsonSerializer.SerializeToElement(sourceJson["conditions"]))};
  var fixture=(StarterStoryCatalog)typeof(StarterStoryCatalog).GetConstructors(BindingFlags.NonPublic|BindingFlags.Instance).Single().Invoke(new object?[]{definitions,null,null,null});
  var service=(StarterStoryService)typeof(BusinessServer).GetField("_starterStory",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(f.Host)!;
  var gate=typeof(BusinessServer).GetField("_gate",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(f.Host)!;
  lock(gate)typeof(StarterStoryService).GetField("catalog",BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(service,fixture);
  var menu=await Open(c);Check(menu.Menu!.Tasks.Any(t=>t.TaskId==262&&!t.CanAccept&&t.AcceptCode=="starter_prerequisite"),"new fixture task menu consumes original predecessor condition");
  var denied=await Call(c,StarterStoryOp.Accept,Intent(menu,262));Check(!denied.Accepted&&denied.Code=="starter_prerequisite","actual request rejects before predecessor");
  menu=await Open(c);var accepted=await Call(c,StarterStoryOp.Accept,Intent(menu,261));Check(accepted.Accepted,"original261 accepted");var done=await Call(c,StarterStoryOp.Finish,Intent(accepted,261));Check(done.Accepted&&done.State!.Experience==10,"original261 reward");
  menu=await Open(c);Check(menu.Menu!.Tasks.Single(t=>t.TaskId==262).CanAccept,"fixture262 becomes eligible via original ExTask");
  accepted=await Call(c,StarterStoryOp.Accept,Intent(menu,262));Check(accepted.Accepted&&accepted.State!.Task3359==2,"same generic accept handles fixture262");
  string live=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);await f.Fault(c,true);
  var failed=await Call(c,StarterStoryOp.Finish,Intent(accepted,262));Check(!failed.Accepted&&!failed.Saved&&failed.Code=="starter_save_failed","fixture reward pre-replace fault rejected");
  Check(live==f.StateJson()&&disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"all live/disk task and reward state unchanged after fault");await f.Fault(c,false);
  done=await Call(c,StarterStoryOp.Finish,Intent(accepted,262));Check(done.Accepted&&done.State!.Experience==20&&done.State.Items.Count==0,"fixture262 source action mechanism grants10 without new ID branch");
  menu=await Open(c);var duplicate=await Call(c,StarterStoryOp.Finish,Intent(menu,262));Check(!duplicate.Accepted&&duplicate.Code=="starter_task_completed"&&duplicate.State!.Experience==20,"duplicate fixture reward rejected");
 }
 await using(var cold=new StarterHostFixture(root,maps,save)){
  await cold.Host.StartAsync();await using var c=await cold.Login(credentials);await StarterHostFixture.Select(c,actor);
  var state=await Call(c,StarterStoryOp.StateRequest,new EmptyRequest());Check(state.State!.Tasks.Single(t=>t.TaskId==262).Completed&&state.State.Experience==20&&state.State.Task3359==2,"cold production Host loads fixture history without changed persistence schema");
 }
 Console.WriteLine($"FINALPASS {checks}");File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{passed=true,assertions=checks,ordinaryFixtureOnly=true}));
}finally{if(Directory.Exists(save))Directory.Delete(save,true);}

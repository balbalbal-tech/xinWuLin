using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.Shared;
int checks=0;void Check(bool b,string n){if(!b)throw new Exception(n);checks++;}
var client=Assembly.LoadFrom(Path.GetFullPath(args[3]));var envelope=client.GetType("Jianxia2.Client.Business.CombatTestEnvelope",true)!;var decode=envelope.GetMethod("TryReply",BindingFlags.Static|BindingFlags.NonPublic)!;
bool Consume(byte[] bytes){object?[] a=[new Packet(CombatTestOp.Reply,bytes),null];try{return (bool)decode.Invoke(null,a)!;}catch(TargetInvocationException e){throw e.InnerException!;}}
var view=client.GetType("Jianxia2.Client.Business.CombatTestEquipmentDirectoryView",true)!;var accept=view.GetMethod("Accept",BindingFlags.Static|BindingFlags.NonPublic)!;
bool Accept(CombatTestState s,CombatTestEquipmentDirectoryRequest q,CombatTestEquipmentDirectoryPage p,long now)=>(bool)accept.Invoke(null,[s,q,p,now])!;
QaEnvironment.Initialize(Path.GetFullPath(args[0]),Path.GetFullPath(args[1]));
using var f=new Fixture(Path.Combine(Path.GetFullPath(args[2]),"pages-"+Guid.NewGuid().ToString("N")),true);
Check(!Encoding.UTF8.GetString(WireJson.Encode(new CombatTestStateRequest())).Contains("equipmentDirectory"),"old request omits optional field");
var initial=f.Service.View(f.Caller)!;Check(!Encoding.UTF8.GetString(WireJson.Encode(initial)).Contains("equipmentDirectory"),"old state omits optional field");
Check(f.Service.ViewEquipmentDirectory(f.Caller,0,false,new(0,"",new string('0',32))) is null,"no valid lease");Check(f.Service.Open(f.Caller).Accepted,"real service open");var state=f.Service.View(f.Caller)!;var query=new CombatTestEquipmentDirectoryRequest(0,"",state.MenuToken);
string Before()=>JsonSerializer.Serialize(f.Store.State,BusinessStore.Json);var before=Before();var disk=File.ReadAllBytes(f.File);var all=new List<CombatTestEquipmentDirectoryEntry>();string identity="";CombatTestReply? first=null;
for(int page=0;page<8;page++)
{
 var q=query with{Page=page,DirectorySha256=page==0?"":identity};var result=f.Service.ViewEquipmentDirectory(f.Caller,0,false,q)!;var p=result.EquipmentDirectory!;identity=p.DirectorySha256;all.AddRange(p.Entries);Check(CombatTestEquipmentDirectoryContract.Matches(q,p),"server query/page match");Check(Accept(result,q,p,f.Clock.GetUtcNow().ToUnixTimeMilliseconds()),"actual client page correlation");
 var reply=new CombatTestReply{RequestId=new string('a',32),RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,State=result};first??=reply;
 var encoded=WireJson.Encode(BusinessServer.PrepareCombatTestWorldReply(reply,null,false));Check(encoded.Length<=65531,"full actual frame budget");Check(Consume(encoded),"actual compiled client envelope accepts real service page");Check(Before()==before&&File.ReadAllBytes(f.File).SequenceEqual(disk),"readonly memory and durable store");
}
Check(all.Count==87&&all.Select(x=>(x.Genre,x.Detail,x.Particular)).Distinct().Count()==87,"all pages no omissions/duplicates");Check(all.Count(x=>x.InDefaultGrantPlan)==28&&all.Count(x=>x.Presentation=="unproven")==59,"28 advisory members59 readonly");
foreach(var q in new[]{query with{Page=-1},query with{Page=8,DirectorySha256=identity},query with{Page=1},query with{DirectorySha256=new string('0',64)},query with{MenuToken=new string('0',32)}})Check(f.Service.ViewEquipmentDirectory(f.Caller,0,false,q) is null,"invalid page/hash/lease refused");
f.Contact=false;Check(f.Service.ViewEquipmentDirectory(f.Caller,0,false,query) is null,"out of range");f.Contact=true;f.Authenticated=false;Check(f.Service.ViewEquipmentDirectory(f.Caller,0,false,query) is null,"revoked auth");f.Authenticated=true;f.RoleAllowed=false;Check(f.Service.ViewEquipmentDirectory(f.Caller,0,false,query) is null,"NPC mutation role cannot be bypassed by directory");f.RoleAllowed=true;
var good=first!;var goodPage=good.State!.EquipmentDirectory!;
Check(!Accept(good.State,query with{Page=1},goodPage,f.Clock.GetUtcNow().ToUnixTimeMilliseconds()),"client wrong page correlation");Check(!Accept(good.State,query with{DirectorySha256=new string('0',64)},goodPage,f.Clock.GetUtcNow().ToUnixTimeMilliseconds()),"client stale directory hash");Check(!Accept(good.State,query with{MenuToken=new string('0',32)},goodPage,f.Clock.GetUtcNow().ToUnixTimeMilliseconds()),"client token mismatch");
void Bad(Action<JsonObject> edit,string name){var n=JsonNode.Parse(WireJson.Encode(good))!.AsObject();edit(n);Check(!Consume(Encoding.UTF8.GetBytes(n.ToJsonString())),name);}
Bad(n=>n["state"]!["equipmentDirectory"]!["pageSize"]=33,"oversize page");Bad(n=>n["state"]!["equipmentDirectory"]!["page"]=-1,"negative page");Bad(n=>n["state"]!["equipmentDirectory"]!["unknown"]=1,"unknown page field");Bad(n=>n["state"]!["equipmentDirectory"]!["entries"]![0]!["name"]=new string('x',257),"row name bound");Bad(n=>n["state"]!["equipmentDirectory"]!["entries"]![0]!["inDefaultGrantPlan"]=true,"unproven row cannot advertise plan");Bad(n=>n["state"]!["equipmentDirectory"]!["entries"]!.AsArray().RemoveAt(0),"missing row");Bad(n=>n["state"]!["equipmentDirectory"]!["entries"]![0]!["unknown"]=1,"unknown entry field");Bad(n=>n["state"]!["equipmentDirectory"]!["entries"]![0]!["physicalMin"]=-1,"negative stat");
Bad(n=>n["state"]!["equipmentDirectory"]=null,"explicit null page rejected");Bad(n=>n["state"]!["map"]=105,"directory not field scope");
var raw=Encoding.UTF8.GetString(WireJson.Encode(good));Check(!Consume(Encoding.UTF8.GetBytes(raw.Replace("\"pageSize\":12","\"pageSize\":12,\"pageSize\":12"))),"duplicate page fields rejected");
Check(!Consume(new byte[65532]),"frame bound unchanged");
var tooLarge=good with{Code=new string('x',65532)};bool refused=false;try{_=BusinessServer.PrepareCombatTestWorldReply(tooLarge,null,false);}catch(InvalidDataException){refused=true;}Check(refused,"Host full frame limit unchanged");
f.Clock.Advance(31000);Check(f.Service.ViewEquipmentDirectory(f.Caller,0,false,query) is null,"expired lease");Check(!Accept(good.State,query,goodPage,f.Clock.GetUtcNow().ToUnixTimeMilliseconds()),"client expired lease");Check(Before()==before&&File.ReadAllBytes(f.File).SequenceEqual(disk),"all refusals readonly");
Check(f.Service.ViewEquipmentDirectory(f.Caller with{Generation=2},0,false,query) is null,"wrong generation");
bool missing=false;try{_=JsonSerializer.Deserialize<CombatTestStateRequest>("{\"equipmentDirectory\":{\"directorySha256\":\"\",\"menuToken\":\""+new string('a',32)+"\"}}",WireJson.Options);}catch(JsonException){missing=true;}Check(missing,"explicit page request requires all fields");
using(var full=new Fixture(Path.Combine(Path.GetFullPath(args[2]),"full-page-"+Guid.NewGuid().ToString("N")),true))
{
 int nonce=100;void Command(string action){Check(full.Service.Open(full.Caller).Accepted,"full-budget lease");var result=full.Service.Command(full.Caller,full.Request(action,++nonce));Check(result.Accepted&&result.Saved,"full-budget command "+action+":"+result.Code);}
 Command("grant-equipment");Command("grant-potions");Command("grant-appearance-weapons");
 foreach(var item in ConfiguredCombatTestItemCatalog.Registry.Definitions){if(full.Store.State.AdventurePlayers[1].Inventory.FreeCells==0)break;Command(CombatTestItemPolicy.ConfiguredSingleAction(item.Key));}
 Check(full.Store.State.AdventurePlayers[1].Inventory.FreeCells==0,"actual full64 bag");Command("level-60");Command("learn-all-skills");
 foreach(var item in ConfiguredCombatTestItemCatalog.Registry.Definitions){var inventory=full.Store.State.AdventurePlayers[1].Inventory;if(inventory.FreeCells==0)break;if(inventory.Items.Values.Any(i=>i.Genre==item.Genre&&i.Detail==item.Detail&&i.Particular==item.Particular))continue;Command(CombatTestItemPolicy.ConfiguredSingleAction(item.Key));}
 Check(full.Store.State.AdventurePlayers[1].Inventory.FreeCells==0,"full64 bag remains full after level60 autoequip");Check(full.Service.Open(full.Caller).Accepted,"full final lease");var token=full.Service.View(full.Caller)!.MenuToken;
 var fullState=full.Service.ViewEquipmentDirectory(full.Caller,0,false,new(0,"",token))!;Check(fullState.Skills.Count==48,"real full legacy skill page");
 var reply=new CombatTestReply{RequestId=new string('b',32),RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,State=fullState};var bytes=WireJson.Encode(BusinessServer.PrepareCombatTestWorldReply(reply,null,false));Check(bytes.Length<=65531,"full bag48 skills plus page frame");Check(Consume(bytes),"actual client consumes full-budget page");Console.WriteLine($"full-frame-bytes={bytes.Length}");
 for(int index=1;index<8;index++){var next=full.Service.ViewEquipmentDirectory(full.Caller,0,false,new(index,fullState.EquipmentDirectory!.DirectorySha256,token))!;var encoded=WireJson.Encode(BusinessServer.PrepareCombatTestWorldReply(reply with{State=next},null,false));Check(encoded.Length<=65531&&Consume(encoded),"every full-budget page survives actual writer/client");}

}
Console.WriteLine($"PASS {checks}: actual Service8 pages87/28/59 + actual compiled client envelope; no GUI execution");

// Independent real Host dispatch regression, still no sockets or GUI.
HostDirectoryChecks.Run([args[0],args[2],args[3]]);

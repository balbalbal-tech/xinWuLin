using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Client.Business;
using Jianxia2.Shared;

var cases=new List<string>();
void Check(bool value,string name){if(!value)throw new InvalidOperationException(name);cases.Add(name);}
bool Catalog(AdventureCreationCatalog c)=>AdventureEnvelope.TryCatalog(new(AdventureOp.CreationCatalog,WireJson.Encode(c)),out _);
var male=new AdventureCreationChoice(1011,"male","男侠");
var female=new AdventureCreationChoice(10212,"female","女侠",AdventureEnvelope.FemaleCreationPolicy,2,new string('f',64));
var catalog=new AdventureCreationCatalog{RequestId="catalog",Enabled=true,CanCreate=true,MaximumCharacters=4,OwnedCharacters=0,
    PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1,PolicySha256=new string('a',64),Choices=[male,female]};
Check(Catalog(catalog),"ordinary male and exact source female choices");
Check(Catalog(catalog with {Choices=[male]}),"legacy male remains accepted");
var legacy=JsonNode.Parse(WireJson.Encode(catalog with {Choices=[male]}))!;
foreach(string field in new[]{"policyId","policyVersion","policySha256"})legacy["choices"]![0]!.AsObject().Remove(field);
Check(AdventureEnvelope.TryCatalog(new(AdventureOp.CreationCatalog,Encoding.UTF8.GetBytes(legacy.ToJsonString())),out _),"original three-field choice remains accepted");
Check(AdventureEnvelope.ChoicePolicy(catalog,male)==(AdventureEnvelope.CreationPolicy,1),"male request retains root policy");
Check(AdventureEnvelope.ChoicePolicy(catalog,female)==(AdventureEnvelope.FemaleCreationPolicy,2),"female request selects explicit policy");
foreach(var altered in new[]{female with {AppearanceId=1012},female with {AppearanceId=2011},female with {Gender="male"},female with {PolicyId=AdventureEnvelope.CreationPolicy},female with {PolicyVersion=1},female with {PolicySha256=""},female with {Name=""}})
    Check(!Catalog(catalog with {Choices=[male,altered]}),"reject guessed female choice "+cases.Count);
Check(!Catalog(catalog with {Choices=[female]}),"male legacy entry cannot be displaced");
Check(!Catalog(catalog with {Choices=[male,male]}),"duplicate choice rejected");
foreach(string field in new[]{"appearanceId","gender","name","policyId","policyVersion","policySha256"})
{
    var changed=JsonNode.Parse(WireJson.Encode(catalog))!;changed["choices"]![1]!.AsObject().Remove(field);
    Check(!AdventureEnvelope.TryCatalog(new(AdventureOp.CreationCatalog,Encoding.UTF8.GetBytes(changed.ToJsonString())),out _),"female requires "+field);
}
var player=new AdventurePlayerSummary{CharacterId=7,CharacterGeneration=1,Revision=1,AppearanceId=10212,Gender="female",Hp=100,MaxHp=100,PolicyId=AdventureEnvelope.FemaleCreationPolicy,PolicyVersion=2,PolicySha256=new string('b',64)};
Check(AdventureEnvelope.PlayerValid(player),"fresh female authentic summary");
Check(AdventureEnvelope.SamePlayerIdentity(player with {Revision=2,Experience=10},player),"world can refresh gameplay without changing cosmetic owner");
Check(!AdventureEnvelope.SamePlayerIdentity(player with {AppearanceId=1011,Gender="male",PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1},player),"matching hash cannot change world cosmetic identity");
Check(!AdventureEnvelope.SamePlayerIdentity(player with {CharacterGeneration=2},player),"world identity cannot cross generation");
Check(!AdventureEnvelope.PlayerValid(player with {Gender="male"}),"summary sex and source appearance bound");
Check(!AdventureEnvelope.PlayerValid(player with {AppearanceId=1012}),"summary guesses refused");
Check(!AdventureEnvelope.PlayerValid(player with {PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1}),"female cannot inherit old policy");
Check(AdventureEnvelope.PlayerValid(player with {Gender="male",AppearanceId=1011,PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1}),"old male summary unchanged");
var routes=new (int Id,string From,string To)[]{(261,"yesou","yesou"),(262,"yesou","weapons"),(263,"weapons","weapons"),
    (265,"weapons","womens-clothing"),(267,"womens-clothing","accessories"),(268,"accessories","medicine"),(269,"medicine","general-store"),
    (270,"general-store","yesou"),(271,"yesou","city-guard"),(272,"city-guard","martial-teacher")};
var tasks=routes.Select(t=>new StarterStoryTaskState(t.Id,"源任务"+t.Id,t.From,t.To,false,false,true,false,false,"not_now","not_now",[],[])).ToArray();
var state=new StarterStoryState(7,1,1,1,0,0,64,0,1000,0,0,tasks,[],0,StarterStoryEnvelope.FemaleCityCatalog,"new-original-female-citytour265-272-unopened-rewards-v2");
var menu=new StarterStoryMenu(new string('c',64),7,1,1,"womens-clothing","女装店老板",24878,1442,long.MaxValue,tasks);
var reply=new StarterStoryReply{RequestId="female-story",RequestOpcode=StarterStoryOp.Open,Enabled=true,Accepted=true,Saved=true,SwitchPolicy="new-explicit-starter261-272-enable-v1",State=state,Menu=menu};
bool Story(StarterStoryReply r)=>StarterStoryEnvelope.TryReply(new(StarterStoryOp.Reply,WireJson.Encode(r)),out _);
Check(Story(reply),"female exact original task branch before adoption");
Check(!Story(reply with {Menu=menu with {NpcKey="mens-clothing",NpcName="男装店老板",SourceSpawnId=24831,SourceEntryId=1441}}),"female branch cannot open male shop");
foreach(var changed in new[]{menu with {CharacterId=8},menu with {Generation=2},menu with {Revision=2},menu with {Session="short"},menu with {SourceSpawnId=24831},menu with {SourceEntryId=1441}})
    Check(!Story(reply with {Menu=changed}),"female contact owner session generation and identity "+cases.Count);
var maleTasks=tasks.Select(t=>t.TaskId switch {265=>t with {TaskId=264,ToNpcKey="mens-clothing"},267=>t with {TaskId=266,FromNpcKey="mens-clothing"},_=>t}).ToArray();
Check(!Story(reply with {State=state with {Tasks=maleTasks},Menu=menu with {Tasks=maleTasks}}),"female hash cannot admit male task set");
Check(!Story(reply with {State=state with {SourceCatalogSha256=StarterStoryEnvelope.CityCatalog,PolicyId="new-original-citytour264-272-unopened-rewards-v1"}}),"male hash cannot admit female task set");
var completed=tasks.Select(t=>t with {Completed=true}).ToArray();
var items=new StarterStoryItemState[]{new(1,1,0,0,10015,"侠少护腕",1,-1,2,35,1,StarterStoryEnvelope.Catalog),
    new(2,1,2,96,1,"新手上衣包",1,0,0,0,1,StarterStoryEnvelope.FemaleCityCatalog),new(3,1,0,102,45,"新手玉佩",1,1,0,2,1,StarterStoryEnvelope.FemaleCityCatalog),
    new(4,1,1,0,2,"金创散",20,2,0,0,1,StarterStoryEnvelope.FemaleCityCatalog)};
var final=reply with {State=state with {Tasks=completed,Items=items,InventoryVersion=2,MainTaskNew6B=1,MainTaskNew1B=1,Task3359=10,Experience=310,Cash=200},Menu=menu with {Tasks=completed}};
Check(Story(final),"female completed branch preserves real original rewards");
Check(!Story(final with {State=final.State! with {Items=[items[1] with {SourceCatalogSha256=StarterStoryEnvelope.CityCatalog}]}}),"cross-branch item catalog rejected");
Check(!Story(final with {State=final.State! with {Items=[items[1] with {EquipmentSlot=4,BagCell=-1}]}}),"unopened package cannot masquerade as equipped armor");
Check(!Story(final with {State=final.State! with {InventoryVersion=1}}),"adopted female inventory cannot revert");
Check(!Story(final with {State=final.State! with {MainTaskNew6B=0}}),"source268 state cannot be skipped");
var npc=new AdventureVisibleNpc("womens-clothing","女装店老板","npc_10073",new(82.06739807128906f,0,52.75979995727539f),180,true,true);
Check(AdventureNpcAssets.NpcValid(npc),"exact female shop original visual identity");
foreach(var changed in new[]{npc with {Key="mens-clothing"},npc with {ModelResource="npc_10072"},npc with {HeadingDegrees=0},npc with {Position=new(1,0,1)}})
    Check(!AdventureNpcAssets.NpcValid(changed),"reject substitute female NPC "+cases.Count);
Check(CityTourNpcAssets.SourceSpawnId("npc_10073")==24878,"female NPC source spawn bound");
string report=JsonSerializer.Serialize(new{success=true,count=cases.Count,cases,scope="Production pure client envelopes; UI and live server tested separately"},new JsonSerializerOptions{WriteIndented=true});
if(args.Length==1)File.WriteAllText(args[0],report+"\n");Console.WriteLine(report);

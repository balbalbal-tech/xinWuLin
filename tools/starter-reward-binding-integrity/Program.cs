using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost.StarterStory;
string root=Path.GetFullPath(args.Single());
string resources=Path.Combine(root,"server-business/Online/StarterStory/Resources");
var catalog=StarterStoryCatalog.LoadOrdinaryMobileProfile(resources);
// Compare static definitions against the stable pre-change Host; no service or grant calls.
var oldType=typeof(StarterStoryDefinition).Assembly.GetType("Jianxia2.BusinessHost.StarterStory.StarterStoryCatalog",true)!;
var oldCatalog=oldType.GetMethod("LoadOrdinaryMobileProfile",BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,new object[]{resources})!;
var oldDefinitions=(IReadOnlyDictionary<int,StarterStoryDefinition>)oldType.GetProperty("Definitions",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(oldCatalog)!;
Check(JsonSerializer.Serialize(catalog.Definitions)==JsonSerializer.Serialize(oldDefinitions),"baseline_static_definition_parity");
var reward=catalog.OriginalReward;
Check(reward.Name=="侠少护腕"&&reward.Genre==0&&reward.Detail==0&&reward.Particular==10015&&reward.Weight==35&&reward.RequiredLevel==1,"frozen_values");
var type=reward.GetType();
Check(type.GetConstructors(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).All(c=>c.IsPrivate),"private_construction");
Check(type.GetProperties(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).All(p=>p.SetMethod is null),"immutable_properties");
using var doc=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(resources,"first-slice-source-contract.json")));
var cells=doc.RootElement.GetProperty("weapon").GetProperty("rows")[0].GetProperty("cells");
Check(reward.Name==cells[0].GetString()&&reward.Genre==int.Parse(cells[1].GetString()!)&&reward.Detail==int.Parse(cells[2].GetString()!)&&reward.Particular==int.Parse(cells[3].GetString()!)&&reward.Weight==int.Parse(cells[4].GetString()!)&&reward.RequiredLevel==int.Parse(cells[14].GetString()!),"source_field_parity");
Check(catalog.Definitions.Keys.Order().SequenceEqual(new[]{261,262,263}),"three_task_admission");
var city=catalog.WithCityTour(Path.Combine(root,"server-business/Online/CityTour/Resources"));
var training=city.WithStarterTraining(Path.Combine(root,"server-business/Online/StarterTraining/Resources"));
var town=training.WithStarterTown(Path.Combine(root,"server-business/Online/StarterTown/Resources"));
var novice=town.WithNovice(Path.Combine(root,"server-business/Online/NoviceHunting/Resources"));
Check(new[]{city,training,town,novice}.All(c=>ReferenceEquals(c.OriginalReward,reward)),"four_clones_same_descriptor");
foreach(var copy in new[]{city,training,town,novice})foreach(var id in new[]{261,262,263})Check(ReferenceEquals(catalog.Definitions[id],copy.Definitions[id]),"unchanged_definitions");
Console.WriteLine(JsonSerializer.Serialize(new{status="STARTER_REWARD_DESCRIPTOR_COMPONENT_PASS",componentOnly=true,actualUpdatedHostBuildPending=true,sourceLine=988,fields=new{reward.Name,reward.Genre,reward.Detail,reward.Particular,reward.Weight,reward.RequiredLevel},fourClonesSameImmutableDescriptor=true,baselineStaticDefinitionParity=true,staticAdmission=new[]{261,262,263},grantsExecuted=false,gameplayExecuted=false,luaOrOriginalGsExecuted=false}));
static void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);}

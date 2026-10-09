using Jianxia2.BusinessHost;
using System.Text.Json;
if(args.Length!=4)throw new ArgumentException("root maps output port required");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);int port=int.Parse(args[3]);Directory.CreateDirectory(output);
string R(string name)=>Path.Combine(root,"server-business/Online",name,"Resources");
await using var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),Path.Combine(output,"private-save"),maps,port,
 AdventureNavigationPath:Path.Combine(R("Adventure"),"quanzhou-navigation.json.gz"),StarterStoryRoot:R("StarterStory"),StarterStoryEnabled:true,CityTourRoot:R("CityTour"),
 StarterTrainingRoot:R("StarterTraining"),StarterTownRoot:R("StarterTown"),StarterTownTeacherGuardPolicy:"new-local-teacher-anti-enthrallment0-v1",NoviceHuntingRoot:R("NoviceHunting"),OrdinaryCraftingRoot:R("OrdinaryCrafting"),
 OrdinaryGrowthRoot:Path.Combine(root,"server-business/ModernLua/data/player-growth"),OrdinaryGrowthExperienceRoot:Path.Combine(root,"server-business/Online/WantedCombat/ExperienceSources"),ActiveSkillQaEnabled:true,OrdinaryCombatEnabled:true,OrdinaryStorageEnabled:true,
 FactionTravelEnabled:true,ShaolinNavigationPath:Path.Combine(R("FactionTravel"),"shaolin-navigation.json.gz")));
await host.StartAsync();File.WriteAllText(Path.Combine(output,"host-ready.json"),JsonSerializer.Serialize(new{port=host.Port}));
while(!File.Exists(Path.Combine(output,"stop.request")))await Task.Delay(100);

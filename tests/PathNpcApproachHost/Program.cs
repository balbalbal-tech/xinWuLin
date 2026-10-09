using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
if(args.Length!=4)throw new ArgumentException("root maps output port required");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);int port=int.Parse(args[3]);
Directory.CreateDirectory(output);string Resource(string feature)=>Path.Combine(root,"server-business/Online",feature,"Resources");
var events=new List<object>();
await using var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),Path.Combine(output,"private-save"),maps,port,
 AdventureNavigationPath:Path.Combine(Resource("Adventure"),"quanzhou-navigation.json.gz"),AdventurePathEnabled:true,
 StarterStoryRoot:Resource("StarterStory"),StarterStoryEnabled:true,CityTourRoot:Resource("CityTour"),StarterTrainingRoot:Resource("StarterTraining"),
 StarterTownRoot:Resource("StarterTown"),StarterTownTeacherGuardPolicy:"new-local-teacher-anti-enthrallment0-v1",NoviceHuntingRoot:Resource("NoviceHunting"),
 OrdinaryCraftingRoot:Resource("OrdinaryCrafting"),OrdinaryGrowthRoot:Path.Combine(root,"server-business/ModernLua/data/player-growth"),
 OrdinaryGrowthExperienceRoot:Path.Combine(root,"server-business/Online/WantedCombat/ExperienceSources"),OrdinaryStorageEnabled:true));
host.BeforeHandle=p=>
{
 if(p.Opcode is Op.AuthLogin or Op.AuthRegister)return;
 events.Add(new{opcode=p.Opcode,id=p.Json<Versioned>().RequestId});string f=Path.Combine(output,"trace.json");
 File.WriteAllText(f+".tmp",JsonSerializer.Serialize(new{events}));File.Move(f+".tmp",f,true);
};
await host.StartAsync();File.WriteAllText(Path.Combine(output,"ready"),"ready");
while(!File.Exists(Path.Combine(output,"stop")))await Task.Delay(25);

using Old=XinWuLin.NewWorldCombat.Persistence;
using New=XinWuLin.NewWorldGuide1203.Aggregate;
using XinWuLin.NewGuide1203.Authority;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.NewWorldCombat;
using System.Text.Json;
var p=PinnedPolicy.Load(File.ReadAllBytes(args[0]));var r=VerifiedMonsterRegistry.Load(File.ReadAllBytes(args[1]));var root=Path.GetFullPath(args[2]);Directory.CreateDirectory(root);int checks=0;
void Check(bool v){if(!v)throw new Exception("coexist");checks++;}
Check(typeof(Old.FreshCombatQuestStore).Assembly.GetName().Name=="CombatQuestAggregate");Check(typeof(New.FreshCombatQuestStore).Assembly.GetName().Name=="CombatQuestAggregate1203");Check(typeof(GuideSession).Assembly.GetName().Name=="GuideAuthority1203");Check(typeof(Old.FreshCombatQuestStore).FullName!=typeof(New.FreshCombatQuestStore).FullName);
var pos=new QuestWorldPosition(1,1,1,p.Publisher.Position.X,p.Publisher.Position.Y,p.Publisher.Position.Z);var oldPath=Path.Combine(root,"old-"+Guid.NewGuid().ToString("N"));var newPath=Path.Combine(root,"new-"+Guid.NewGuid().ToString("N"));
using(var a=Old.FreshCombatQuestStore.Create(oldPath,p,pos,r))using(var b=New.FreshCombatQuestStore.Create(newPath,p,pos,r)) {Check(a.Read().TotalExperience==0&&b.Read().TotalExperience==0);Check(b.Read().GuideQuest.Phase==New.GuideQuestPhase.NotAccepted);Check(a.Read().GetType().GetProperty("GuideQuest")==null);}
bool rejected=false;try{using var wrong=New.FreshCombatQuestStore.Open(oldPath,p,r);}catch(Exception e)when(e is InvalidDataException or JsonException){rejected=true;}Check(rejected);rejected=false;try{using var wrong=Old.FreshCombatQuestStore.Open(newPath,p,r);}catch(Exception e)when(e is InvalidDataException or JsonException){rejected=true;}Check(rejected);
using(var a=Old.FreshCombatQuestStore.Open(oldPath,p,r))using(var b=New.FreshCombatQuestStore.Open(newPath,p,r)){Check(a.Read().TotalExperience==0&&b.Read().TotalExperience==0);}
Console.WriteLine(JsonSerializer.Serialize(new{passed=checks,failed=0,oldAndNewAssembliesLoadedTogether=true,saveProfilesRemainSeparate=true}));

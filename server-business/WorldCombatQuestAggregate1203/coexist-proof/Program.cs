using Old = XinWuLin.NewWorldCombat.Persistence;
using New = XinWuLin.NewWorldGuide1203.Aggregate;
if(typeof(Old.FreshCombatQuestStore).Assembly.GetName().Name!="CombatQuestAggregate"||typeof(New.FreshCombatQuestStore).Assembly.GetName().Name!="CombatQuestAggregate1203"||typeof(Old.FreshCombatQuestStore)==typeof(New.FreshCombatQuestStore)||Old.FreshCombatQuestStore.Profile==New.FreshCombatQuestStore.Profile)throw new Exception("collision");
Console.WriteLine("PASS old1202 and new1203 distinct types/assemblies/profiles in one executable");

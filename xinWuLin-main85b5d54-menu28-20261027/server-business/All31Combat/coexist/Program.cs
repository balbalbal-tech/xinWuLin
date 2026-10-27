using System.Text.Json;
var old=typeof(XinWuLin.NewWorldCombat.WorldCombatCore);var current=typeof(XinWuLin.All31Combat.WorldCombatCore);
if(old.Assembly==current.Assembly||old.Namespace==current.Namespace||XinWuLin.NewWorldCombat.NewCombatPolicy.Id==XinWuLin.All31Combat.NewCombatPolicy.Id)throw new Exception("compatibility collision");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",assertions=3,oldAssembly=old.Assembly.GetName().Name,newAssembly=current.Assembly.GetName().Name}));

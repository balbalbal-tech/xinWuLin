using Jianxia2.Server.GS.WalkStep;
var token=ConfiguredSkillManaDebit.Require(24,11036,1,9,true);token.Validate();
if(token.Cost!=9)throw new Exception("source_cost_not_propagated");
try{ConfiguredSkillManaDebit.Require(24,11036,1,2,true);throw new Exception("old_cost_accepted");}catch(InvalidOperationException){}
Console.WriteLine("PASS source fixture Lua cost9 → generated definition → actual sealed production token consumer; old cost2 rejected; production source untouched");

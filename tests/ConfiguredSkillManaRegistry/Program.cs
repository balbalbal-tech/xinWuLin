using Jianxia2.Server.GS.WalkStep;
using System.Runtime.CompilerServices;
int checks=0;
void Check(bool v){checks++;if(!v)throw new Exception("check "+checks);}
void Reject(Action a){checks++;try{a();}catch(InvalidOperationException){return;}throw new Exception("not rejected "+checks);}
var cases=new[]{(2367,11049,10),(2337,11803,1),(110,11798,5),(107,11793,4),(2336,11802,1),(2374,11063,1),(116,11806,3),(722,11026,3),(2458,11926,1),(51,11058,65),(46,11046,8),(31,11038,14),(28,11041,6),(25,11040,3),(27,11037,5),(24,11036,2),(2359,1038,1),(2360,11027,1)};
foreach(var(source,display,cost) in cases)
{
 var d=ConfiguredSkillManaDebit.Require(source,display,1,cost,true);d.Validate();
 Check(d.Cost==cost&&d.SourceSkillId==source&&d.DisplaySkillId==display&&d.Level==1);
 Check(ReferenceEquals(d,ConfiguredSkillManaDebit.Require(source,display,1,cost,true)));
 Reject(()=>ConfiguredSkillManaDebit.Require(source,display,1,cost+1,true));
 Reject(()=>ConfiguredSkillManaDebit.Require(source,display,2,cost,true));
 Reject(()=>ConfiguredSkillManaDebit.Require(source,display+100000,1,cost,true));
 if(source is not(2359 or 2360))Reject(()=>ConfiguredSkillManaDebit.Require(source,display,1,cost,false));
 else Check(ReferenceEquals(d,ConfiguredSkillManaDebit.Require(source,display,1,cost,false)));
}
Reject(()=>ConfiguredSkillManaDebit.Require(999999,999999,1,1,true));
Reject(()=>ConfiguredSkillManaDebit.Require(110,11798,1,0,true));
var forged=(ConfiguredSkillManaDebit)RuntimeHelpers.GetUninitializedObject(typeof(ConfiguredSkillManaDebit));Reject(forged.Validate);
Check(typeof(ConfiguredSkillManaDebit).GetConstructors().Length==0);
Check(typeof(ConfiguredSkillManaDebit).GetProperties().All(p=>p.SetMethod is null));
Console.WriteLine($"PASS {checks} sealed generated mana registry checks; no runtime-world claim");

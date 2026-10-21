using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using System.Reflection;
int checks=0;
void Check(bool ok,string name){checks++;if(!ok)throw new Exception(name);}
void Reject(Action action,string name){checks++;try{action();}catch(InvalidOperationException){return;}throw new Exception(name);}
var paid=BladeRootCombatDefinitions.All.Where(d=>d.ManaCost>0).ToArray();
Check(paid.Length>0,"current_paid_roots");
foreach(var d in paid)
{
 var debit=ConfiguredSkillManaDebit.Require(d.SourceSkillId,d.DisplaySkillId,d.Level,d.ManaCost,true);
 Check(debit.Cost==d.ManaCost,"source_cost_equal");Check(MobileBladeRootCombatContract.IsDefinitionShapeValid(d),"root_shape");
 Check(ReferenceEquals(debit,ConfiguredSkillManaDebit.Require(d.SourceSkillId,d.DisplaySkillId,d.Level,d.ManaCost,true)),"sealed_identity");
 Reject(()=>ConfiguredSkillManaDebit.Require(d.SourceSkillId,d.DisplaySkillId,d.Level,d.ManaCost+1,true),"mismatched_definition_cost");
 Reject(()=>ConfiguredSkillManaDebit.Require(d.SourceSkillId,d.DisplaySkillId,d.Level+1,d.ManaCost,true),"unknown_level");
 Reject(()=>ConfiguredSkillManaDebit.Require(d.SourceSkillId,d.DisplaySkillId+100000,d.Level,d.ManaCost,true),"foreign_display");
 if(d.SourceSkillId is not(2359 or 2360))Reject(()=>ConfiguredSkillManaDebit.Require(d.SourceSkillId,d.DisplaySkillId,d.Level,d.ManaCost,false),"wrong_profile");
}
foreach(var d in new[]{BladeActionDefinitions.Tumo,BladeActionDefinitions.Wubu})
 Check(ConfiguredSkillManaDebit.Require(d.SourceSkillId,d.DisplaySkillId,d.Level,d.ManaCost,false).Cost==d.ManaCost,"demo_startup_projection");
foreach(var d in BladeRootEnduranceDefinitions.All.Where(d=>d.ManaCost>0))
{
 Check(MobileBladeRootCombatContract.IsDefinitionShapeValid(d),"endurance_shape");
 Check(ConfiguredSkillManaDebit.Require(d.SourceSkillId,d.DisplaySkillId,d.Level,d.ManaCost,true).Cost==d.ManaCost,"endurance_cost");
}
Reject(()=>ConfiguredSkillManaDebit.Require(999999,999999,1,1,true),"unknown_skill");
Reject(()=>ConfiguredSkillManaDebit.Require(110,11798,1,0,true),"zero_cost");
Check(typeof(ConfiguredSkillManaDebit).GetConstructors(BindingFlags.Public|BindingFlags.Instance).Length==0,"no_public_constructor");
Check(typeof(ConfiguredSkillManaDebit).GetProperties().All(p=>p.SetMethod is null),"no_mutable_properties");
if(args.Contains("--sources"))
{
 var resources=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
 BladeRootCombatDefinitions.ValidateOriginalSources(resources);Check(true,"standard_original_source_and_cost_guard");
 BladeRootEnduranceDefinitions.ValidateOriginalSources(resources);Check(true,"endurance_original_source_guard");
}
Console.WriteLine($"PASS configured skill mana: {checks} checks, {paid.Length} current paid roots; no runtime/world test implied.");

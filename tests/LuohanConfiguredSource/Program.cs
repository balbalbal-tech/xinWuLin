using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;

int checks=0;
void Check(bool value,string name){if(!value)throw new Exception(name);checks++;}
void Reject(Action action,string name){try{action();}catch(NotSupportedException){checks++;return;}throw new Exception(name);}
var rows=RuntimeSkillCostSource.ReadConfiguredLevel(35,1);
var damage=rows.Where(r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB").ToArray();
Check(damage.Length==1&&damage[0].Index==1,"single original damage record");
Check(damage[0].Value=="damage_life,0,0,0,0,0,0,0,95,0,0,0,20,0,100,100","exact original GS35 L1 vector");
var parameters=SourceDamageLifeParameters.Parse(new(damage[0].Category,damage[0].Index,damage[0].Value));
Check(parameters.Coefficients.X==95&&parameters.Maximum==0&&parameters.PA==0&&parameters.PB==20&&parameters.PC==0&&parameters.PD==100&&parameters.PX==100,"source numeric projection");
Check(rows.Any(r=>r.Category=="SKILL_MAGIC_STATE_ATTRIB"&&r.Value=="state_fetter,0,0,0,0,0,0,0,0,0,1,0,0,0,100,25"),"state read is not state execution");
LuohanRootCombatArithmetic.ValidateSource();LuohanRootCombatArithmetic.ValidateSource();checks++;
Reject(()=>RuntimeSkillCostSource.ReadConfiguredLevel(35,2),"unconfigured level cannot bypass capability table");
Reject(()=>RuntimeSkillCostSource.ReadConfiguredLevel(177,1),"unconfigured child cannot become root");
Console.WriteLine($"PASS {checks} configured source checks; no world, actor or cast created.");

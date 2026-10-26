using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestMap;
int count=0;
void Check(bool b,string name){if(!b)throw new Exception(name);Console.WriteLine("PASS "+name);count++;}
void Reject(CombatTestApproachRules r,string name){try{r.Validate();throw new Exception(name);}catch(InvalidDataException){Check(true,name);}}
var p=new CombatTestApproachRules();p.Validate();
Check(JsonSerializer.Deserialize<CombatTestApproachRules>(JsonSerializer.Serialize(p,BusinessStore.Json),BusinessStore.Json)==p,"policy_roundtrip");
Reject(p with{PolicyId="original-ai"},"identity");Reject(p with{IntervalMs=1999},"rate_lower");Reject(p with{IntervalMs=60001},"rate_upper");
Reject(p with{MaximumMovesPerEpoch=0},"budget_zero");Reject(p with{MaximumMovesPerEpoch=33},"budget_upper");
Reject(p with{MaximumStep=double.NaN},"step_nan");Reject(p with{TriggerDistance=double.PositiveInfinity},"trigger_inf");
Reject(p with{StopDistance=8},"stop_order");Reject(p with{BirthTether=12.01},"tether_upper");
Check(!p.AllowsStep(0,0,1999,0)&&p.AllowsStep(0,0,2000,0),"persisted_rate_edge");
Check(p.AllowsStep(15,15,4000,2000)&&!p.AllowsStep(16,16,4000,2000),"epoch_budget_edge");
Check(p.AllowsStep(63,0,4000,2000)&&!p.AllowsStep(64,0,4000,2000),"history_budget_edge");
Check(!p.AllowsStep(0,0,1000,2000)&&!p.AllowsStep(-1,0,4000,2000),"negative_or_backward");
if(args.Length>1)File.WriteAllText(args[1],JsonSerializer.Serialize(new{Rules=new CombatTestCombatRules(),World=new StoredCombatTestWorld(),Combat=new StoredCombatTestCombat()},BusinessStore.Json));
var nav=CombatTestMapProfile.Load(args[0]);var birth=CombatTestMapProfile.Arrival;
Check(!p.TryStep(nav,birth,birth,birth,out _),"owner_at_birth_no_step");
Check(!p.TryStep(nav,birth,birth,new AdventurePosition(100,1,1),out _),"foreign_map");
int accepted=0,blocked=0;
// A finite configuration/nav fixture grid, not a gameplay loop or live actor.
for(int dx=-8;dx<=8;dx++)for(int dz=-8;dz<=8;dz++)
{
 var b=CombatTestMapProfile.Project(birth);
 if(!CombatTestMapProfile.TryQuantize(b.X+dx*.5,b.Z+dz*.5,out var owner))continue;
 if(!p.TryStep(nav,birth,birth,owner,out var to)){blocked++;continue;}
 accepted++;var t=CombatTestMapProfile.Project(to);var o=CombatTestMapProfile.Project(owner);
 if(!nav.Contains(to)||!nav.ContainsSegment(birth,to)||AdventureNavigation.Distance(b,t)>.5||
 AdventureNavigation.Distance(t,o)<.5||AdventureNavigation.Distance(t,o)>=AdventureNavigation.Distance(b,o))throw new Exception("step invariant");
 if(!p.TryStep(nav,birth,birth,owner,out var repeated)||to!=repeated)throw new Exception("nondeterministic step");
}
Check(accepted>0&&blocked>0,"finite_nav_grid_bounds_and_determinism");
Console.WriteLine($"checks={count}; accepted={accepted}; blocked={blocked}; no runtime integration");

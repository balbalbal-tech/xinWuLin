using Jianxia2.Client.SkillVisual;
using Jianxia2.Shared;

int assertions = 0;
void Check(bool condition,string name)
{
    assertions++;
    if(!condition)throw new InvalidOperationException("assertion failed: "+name);
}

string whole="new-gs35-seven-whole-cast-v1";
string ordinary=OrdinaryCombatContract.Policy;
Check(OrdinaryChildImpactRule.ReuseRootImpact(true,whole,35,177,177),"GS35 child 177 after dispatch");
Check(OrdinaryChildImpactRule.ReuseRootImpact(true,whole,35,178,178),"GS35 child 178 after dispatch");
Check(OrdinaryChildImpactRule.ReuseRootImpact(true,ordinary,36,179,179),"GS36 child 179 after dispatch");
Check(OrdinaryChildImpactRule.ReuseRootImpact(true,ordinary,36,180,180),"GS36 child 180 after dispatch");
Check(!OrdinaryChildImpactRule.ReuseRootImpact(false,whole,35,177,177),"presentation fallback can be disabled");
Check(!OrdinaryChildImpactRule.ReuseRootImpact(true,"new-gs35-l1-primary-type1-fetter-host-v1",35,177,177),"primary-only contract cannot show child effect");
Check(!OrdinaryChildImpactRule.ReuseRootImpact(true,whole,35,177,0),"undispatched child cannot show effect");
Check(!OrdinaryChildImpactRule.ReuseRootImpact(true,whole,35,179,179),"child skill cannot cross root families");
Check(!OrdinaryChildImpactRule.ReuseRootImpact(true,ordinary,36,177,177),"wrong family child cannot show effect");

Console.WriteLine($"PASS confirmed child-impact fallback rule ({assertions} assertions)");

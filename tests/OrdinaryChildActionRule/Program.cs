using Jianxia2.Client.SkillVisual;
using Jianxia2.Shared;

int assertions=0;
void Check(bool condition,string name)
{
    assertions++;
    if(!condition)throw new InvalidOperationException("assertion failed: "+name);
}

string whole="new-gs35-seven-whole-cast-v1";
string ordinary=OrdinaryCombatContract.Policy;
Check(OrdinaryChildActionRule.ReplayRootAction(true,whole,35,177,177),"GS35 child 177 dispatch replays root action");
Check(OrdinaryChildActionRule.ReplayRootAction(true,whole,35,178,178),"GS35 child 178 dispatch replays root action");
Check(OrdinaryChildActionRule.ReplayRootAction(true,ordinary,36,179,179),"GS36 child 179 dispatch replays root action");
Check(OrdinaryChildActionRule.ReplayRootAction(true,ordinary,36,180,180),"GS36 child 180 dispatch replays root action");
Check(!OrdinaryChildActionRule.ReplayRootAction(false,whole,35,177,177),"temporary replay is configurable off");
Check(!OrdinaryChildActionRule.ReplayRootAction(true,"new-gs35-l1-primary-type1-fetter-host-v1",35,177,177),"primary-only contract cannot replay child action");
Check(!OrdinaryChildActionRule.ReplayRootAction(true,whole,35,177,0),"undispatched stage cannot replay action");
Check(!OrdinaryChildActionRule.ReplayRootAction(true,whole,35,179,179),"GS35 cannot replay GS36 child action");
Check(!OrdinaryChildActionRule.ReplayRootAction(true,ordinary,36,177,177),"GS36 cannot replay GS35 child action");
Check(!OrdinaryChildActionRule.ReplayRootAction(true,"unknown",35,177,177),"unknown contract cannot replay action");

Console.WriteLine($"PASS temporary child-action replay rule ({assertions} assertions)");

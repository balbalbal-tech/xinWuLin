using Jianxia2.Client.Business;

long now=1000;var clock=new ActiveSkillTargetStatusClock(()=>now);
void Check(bool okay,string label){if(!okay)throw new Exception("FAIL "+label);Console.WriteLine("PASS "+label);}
Check(clock.Observe(7,1,10001,1,1,3000,1000)==2000,"initial server deadline");
now=1500;Check(clock.Observe(7,1,10001,1,1,3000,1000)==1500,"repeated snapshot cannot restart countdown");
now=1600;Check(clock.Observe(7,1,10001,1,1,3000,1600)==1400,"newer server time refreshes projection");
now=1700;Check(clock.Observe(7,1,10001,1,1,5000,1500)==1300,"regressed server sample cannot extend countdown");
Check(clock.Observe(7,1,10001,1,0,0,1700)==0,"server removal clears status");
now=1800;Check(clock.Observe(7,1,10002,1,1,3800,1800)==2000,"new target receives only its own status");
Check(clock.Observe(8,1,10002,1,1,3800,1800)==2000,"new character receives separate status identity");
now=4000;Check(clock.Observe(8,1,10002,1,1,3800,1800)==0,"elapsed local clock only expires display projection");
Console.WriteLine("PASS_ACTIVE_SKILL_TARGET_STATUS_CLOCK 8");

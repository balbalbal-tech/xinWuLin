using Jianxia2.SourceComponents;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check {n}");}
int Pack(int key,int value)=>unchecked(key<<16|value&65535);
DamageModifierMaps New()=>new(_=>0,(_,_,_)=>throw new Exception());
foreach(int key in new[]{0,695,696,65535})foreach(int mode in new[]{0,1,-1,int.MinValue})foreach(int delta in new[]{0,1,100,65535})
{
 var m=New();int seen=-1;m.Apply7292ce(Pack(key,delta),mode,k=>{seen=k;return 0;});C(seen==key&&!m.Contains4f3858(0x990,key));
 m.Apply7292ce(Pack(key,delta),mode,_=>-1);C(m.Contains4f3858(0x990,key)&&m.Read4f3770(0x990,key)==(mode==0?delta:-delta));
 C(!m.Contains4f3858(0x9c0,key));
}
var owner=New();for(int i=0;i<32769;i++)owner.Apply7292ce(Pack(65535,65535),0,_=>1);C(owner.Read4f3770(0x990,65535)==unchecked(32769*65535));
// Same owned990 map is read by duration processing: no copied read-only snapshot.
foreach(int add in new[]{0,50,100,65535})
{
 var m=New();m.Apply7292ce(Pack(696,add),0,_=>1);var c=new Calls(m);var d=new DamageStateDuration();
 d.RunReached5c58cf(1,1,695,100,1,9,new byte[8],c);
 C(d.Duration==(add>65534?int.MaxValue-10:100+add));C(c.Last!.Value.Duration==d.Duration);C(c.Last.Value.Argument9==1);
 m.Apply7292ce(Pack(696,add),1,_=>1);var next=new DamageStateDuration();next.RunReached5c58cf(1,1,695,100,1,9,new byte[8],new Calls(m));C(next.Duration==100&&m.Contains4f3858(0x990,696));
}
var negative=New();negative.Apply7292ce(Pack(696,50),1,_=>1);var reduced=new DamageStateDuration();reduced.RunReached5c58cf(1,1,695,100,1,9,new byte[8],new Calls(negative));C(reduced.Duration==50);
var empty=New();C(!empty.Contains4f3858(0x990,696));new DamageStateDuration().RunReached5c58cf(1,1,695,100,1,9,new byte[8],new Calls(empty));C(empty.Contains4f3858(0x990,696)&&empty.Read4f3770(0x990,696)==0);
Console.WriteLine($"PASS {n}; original990 packed producer -> same held map -> duration -> registration arguments; manager mapping/NPC/Host explicit");
sealed class Calls(DamageModifierMaps maps):IDamageStateDurationCalls
{
 public StateRegistrationCall? Last;
 public int Family5d739c(int skill)=>skill==695?696:throw new Exception("Explicit synthetic family observation only");
 public int Source990Get4f3770(int key)=>maps.Read4f3770(0x990,key);
 public int ReadFrame1c()=>10;
 public int SkillSelector10(int s)=>s switch{0=>695,0x18=>2,0x22=>1000,_=>0};
 public int SourceAttribute(int id)=>0;public int TargetAttribute(int id)=>0;public int TargetIndex0c()=>7;
 public void Register70f3a4(StateRegistrationCall c)=>Last=c;
}

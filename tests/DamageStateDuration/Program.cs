using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check {n}");}
var gate=DamageModifierAdmission.FromFixedRuleSource(File.ReadAllBytes(args[0]));
byte[] initial=new byte[8];BinaryPrimitives.WriteInt16LittleEndian(initial,369);
var accepted=gate.PrepareAcceptedItem(369,154665060,100,0,()=>0,_=>0,true,initial)!;
foreach(int type in new[]{3,25,1,10})foreach(int start in new[]{-1,0,1,100,int.MaxValue})
{
 var calls=new Calls();var owner=new DamageStateDuration();
 var stop=owner.RunReached5c58cf(1,type,695,start,2,31,accepted,calls);
 int expected=type==3||type==25?-1:Math.Max(0,unchecked(start*100)/100);if(expected>0)expected=Math.Min(expected,180);
 C(owner.Duration==expected);C(stop==(expected==0?StateDurationStop.ZeroDuration:StateDurationStop.RegistrationCalled));
 if(type==3||type==25)C(!calls.Log.Any(x=>x.StartsWith("family")||x.StartsWith("map")));
 if(expected!=0){var c=calls.Last!.Value;C(c.Items.Span.SequenceEqual(accepted)&&c.Duration==expected&&c.TargetIndex==7&&c.SkillId==695&&c.Level==2&&c.SourceIndex==31);C(c.Argument8==1&&c.Argument9==1&&c.Argument10==0&&c.Argument12==1&&c.Argument13==0);}
 else C(calls.Log.Last()=="selector:7");
}
foreach(int selector18 in new[]{0,1,2})foreach(int selector6 in new[]{8,9,10,15,16,19,20})foreach(int type in new[]{1,10})
{
 var c=new Calls{S18=selector18,S6=selector6,Attributes=true};var d=new DamageStateDuration();d.RunReached5c58cf(1,type,695,100,1,31,accepted,c);
 int percent=(selector18==0?3:selector18==1?4-5:0)+6-7-8+(selector6==8?9:selector6==10?10:selector6>=16&&selector6<=19?11:0)+(type==10?12:0);
 C(d.Duration==Math.Min(180,100+percent));C(c.Log.Contains("target:277")== (selector18==1));
 C(c.Log.Contains("source:220")== (selector6==8));C(c.Log.Contains("source:221")== (selector6==10));
}
var absent=new Calls();C(new DamageStateDuration().RunReached5c58cf(0,1,695,1,1,1,Array.Empty<byte>(),absent)==StateDurationStop.NoAcceptedItems&&absent.Log.Count==0);
foreach(int frame in new[]{-1,0,1,int.MaxValue})
{var c=new Calls{FirstMap=65535,Frame=frame};var d=new DamageStateDuration();d.RunReached5c58cf(1,1,695,100,1,31,accepted,c);C(d.Duration==unchecked(int.MaxValue-frame));C(!c.Log.Contains("selector:24")&&c.MapReads==1);}
var dynamicCalls=new Calls{FirstMap=0,SecondMap=100};var changed=new DamageStateDuration();changed.RunReached5c58cf(1,1,695,50,1,31,accepted,dynamicCalls);C(changed.Duration==100&&dynamicCalls.MapReads==2);C(dynamicCalls.Log.Count(x=>x=="family:695")==2);
var fail=new Calls{FailRegistration=true};var fault=new DamageStateDuration();try{fault.RunReached5c58cf(1,3,695,100,1,31,accepted,fail);}catch(ApplicationException){}C(fault.Faulted&&fault.Duration==-1);
Console.WriteLine($"PASS {n}; accepted fixed-source effect bytes -> native duration branches -> exact70f3a4 call, external registration/Host not presumed");
sealed class Calls:IDamageStateDurationCalls
{
 public List<string> Log=new(); public int MapReads,FirstMap,SecondMap,Frame;public bool FailRegistration,Attributes; public int S18=2,S6;public StateRegistrationCall? Last;
 public int Family5d739c(int id){Log.Add($"family:{id}");return 696;}
 public int Source990Get4f3770(int key){Log.Add($"map:{key}");return ++MapReads==1?FirstMap:SecondMap;}
 public int ReadFrame1c(){Log.Add("frame");return Frame;}
 public int SkillSelector10(int s){Log.Add($"selector:{s}");return s switch{0=>695,0x18=>S18,6=>S6,0x22=>1000,0x23=>10,_=>0};}
 public int SourceAttribute(int id){Log.Add($"source:{id}");return Attributes?(id switch{0x10c=>6,0x10d=>7,0xdc=>9,0xdd=>10,0x170=>11,0x7d=>12,_=>0}):0;}
 public int TargetAttribute(int id){Log.Add($"target:{id}");return Attributes?(id switch{0x3f=>3,0x3e=>4,0x115=>5,0x11a=>8,_=>0}):0;}
 public int TargetIndex0c(){Log.Add("target-index");return 7;}
 public void Register70f3a4(StateRegistrationCall c){Log.Add("register");Last=c;if(FailRegistration)throw new ApplicationException();}
}

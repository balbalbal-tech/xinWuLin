using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
int checks=0;void Check(bool value,string name){checks++;if(!value)throw new Exception(name);}
NewNearestAttackCandidate C(uint id,double x,double z=0,int hp=100,long generation=1,long revision=1)=>new(id,generation,revision,hp,x,z);
void Expect(string name,NewNearestAttackCandidate[] rows,uint expected,bool admitted=true,double x=0,double z=0)
{
 var calls=new List<uint>();bool result=NewConfiguredNearestAttack.Dispatch(admitted,x,z,rows,calls.Add);
 Check(result==(expected!=0),name+" return");Check(calls.Count==(expected==0?0:1),name+" single dispatch");if(expected!=0)Check(calls[0]==expected,name+" target");
}
Expect("no target",[],0);Expect("closed admission",[C(1,0)],0,false);
Expect("inclusive range",[C(1,1.5)],1);Expect("outside",[C(1,1.500001)],0);
Expect("squared diagonal",[C(1,1.1,1.1)],0);Expect("nearest",[C(1,1.4),C(2,.1)],2);
Expect("tie reverse",[C(9,1),C(3,-1)],3);Expect("tie forward",[C(3,-1),C(9,1)],3);
Expect("dead",[C(1,0,hp:0),C(2,1)],2);Expect("negative hp",[C(1,0,hp:-1)],0);
Expect("zero id",[C(0,0)],0);Expect("unknown life",[C(1,0,generation:0)],0);Expect("unknown revision",[C(1,0,revision:0)],0);
foreach(double invalid in new[]{double.NaN,double.PositiveInfinity,double.NegativeInfinity})
{Expect("invalid target x",[C(1,invalid)],0);Expect("invalid target z",[C(1,0,invalid)],0);Expect("invalid owner",[C(1,0)],0,x:invalid);}
Expect("overflow range",[C(1,double.MaxValue)],0);Expect("translated",[C(7,101.5,-23)],7,x:100,z:-23);
// There is no remembered target: subsequent explicit input receives only the caller's current candidates.
Expect("rebind empty",[],0);Expect("new life explicit",[C(7,0,generation:2)],7);
var untouched=true;IEnumerable<NewNearestAttackCandidate> Poison(){untouched=false;if(!untouched)throw new Exception("enumerated rejected scope");yield return C(1,0);}
Check(!NewConfiguredNearestAttack.Dispatch(false,0,0,Poison(),_=>throw new Exception("sent"))&&untouched,"reject before candidate enumeration");
var owner=new NewConfiguredMotionOwner(1,36,1);
var motion=new NewAuthoritativeMotionState(owner,1,0,0);
Check(!motion.HasArrivedAt(owner,1,0,0),"initial entry is unknown, not stationary");
NewConfiguredMotionLifecycle Frame(long sequence,NewConfiguredMotionPhase phase,double x=0)=>new(owner,1,sequence,1,phase,x,0);
Check(motion.Receive(Frame(1,NewConfiguredMotionPhase.Active))==NewMotionAdmission.Accepted,"active admitted");
Check(!motion.HasArrivedAt(owner,1,0,0),"ACK-cleared active route still refuses Q");
Check(motion.Receive(Frame(2,NewConfiguredMotionPhase.Arrived))==NewMotionAdmission.Accepted,"arrived admitted");
Check(motion.HasArrivedAt(owner,1,0,0),"current exact arrival allows stationary gate");
Check(!motion.HasArrivedAt(owner with{ConnectionGeneration=2},1,0,0),"rebound owner rejects old arrival");
Check(!motion.HasArrivedAt(owner,2,0,0),"new revision rejects old arrival");
Check(!motion.HasArrivedAt(owner,1,1,0),"changed coordinates reject arrival");
foreach(var phase in new[]{NewConfiguredMotionPhase.Blocked,NewConfiguredMotionPhase.Cancelled,NewConfiguredMotionPhase.Died})
{
 var stopped=new NewAuthoritativeMotionState(owner,1,0,0);stopped.Receive(Frame(1,NewConfiguredMotionPhase.Active));stopped.Receive(Frame(2,phase));
 Check(!stopped.HasArrivedAt(owner,1,0,0),"non-arrival stop/death rejects Q");
}
motion.Invalidate();Check(!motion.HasArrivedAt(owner,1,0,0),"retirement rejects Q");
Console.WriteLine($"PASS {checks} assertions: source-linked selector/single dispatch, not full Client or Host");

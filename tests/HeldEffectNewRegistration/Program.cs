using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
ActivationRecord Record(int index,int uid,byte count=1)=>new(new byte[160]){Skill18=695,SourceIndex28=index,Identity24=uid,Count34=count};
foreach(int index in new[]{-1,0,7})foreach(bool found in new[]{false,true})foreach(bool match in new[]{false,true})foreach(bool enabled in new[]{false,true})foreach(int activate in new[]{0,1,-1})foreach(int type in new[]{1,25})foreach(bool targetFound in new[]{false,true})
{
 var owner=new HeldEffectActivation();if(enabled)owner.EnableReached60dbae(_=>null,_=>0,_=>throw new Exception());
 object src=new(),target=new();var record=Record(index,42,255);var log=new List<string>();int applications=0;
 var stop=owner.RegisterNewReached60b7d0(HeldEffectList.A98,record,activate,0,
  i=>{log.Add("lookup");return found?src:null;},o=>{log.Add("uid");return match?42:43;},
  (id,n)=>{log.Add($"mutex:{n}");return n==0?80:n==1?81:-1;},
  id=>{log.Add($"type:{id}");return id==80?25:id==81?10:type;},
  (list,id)=>log.Add($"remove:{list}:{id}"),()=>{log.Add("target");return targetFound?target:null;},
  call=>{applications++;log.Add("apply");Check(ReferenceEquals(call.Record,record)&&record.Active36==1&&call.SignedCount==-1&&call.FinalFlag==1);Check(ReferenceEquals(call.Source,index>0&&found&&match?src:null));Check(!owner.HasRegistrationMarkBB8(695));});
 Check(applications==(enabled&&activate!=0?1:0));Check(owner.HasRegistrationMarkBB8(695));
 Check(stop==(type==25&&targetFound?NewRegistrationStop.NeedsType25Notification60c523:NewRegistrationStop.Returned60c601));
 var expected=new List<string>();if(index>0){expected.Add("lookup");if(found)expected.Add("uid");}
 expected.AddRange(new[]{"mutex:0","type:80","remove:B58:80","mutex:1","type:81","remove:A98:81","mutex:2","target"});if(enabled&&activate!=0)expected.Add("apply");expected.Add("type:695");Check(log.SequenceEqual(expected));
 // Record is actually in the owned list: enabling sees it, rather than a success-only callback.
 int visited=0;owner.EnableReached60dbae(_=>src,_=>42,_=>visited++);Check(visited==(enabled&&activate!=0?0:1));
}
// Unsupported replacement is rejected BEFORE source lookup or any mutation.
var unsupported=new HeldEffectActivation();try{unsupported.RegisterNewReached60b7d0(HeldEffectList.A98,Record(1,1),1,1,_=>throw new Exception(),_=>0,(_,_)=>0,_=>1,(_,_)=>{},()=>null,_=>{});throw new Exception();}catch(NotSupportedException){checks++;}Check(!unsupported.Faulted);
// Failure after append retains membership and active byte, but does NOT set BB8 mark.
var fault=new HeldEffectActivation();fault.EnableReached60dbae(_=>null,_=>0,_=>{});var pending=Record(0,0);
try{fault.RegisterNewReached60b7d0(HeldEffectList.A98,pending,1,0,_=>null,_=>0,(_,_)=>0,_=>1,(_,_)=>{},()=>null,_=>throw new ApplicationException());throw new Exception();}catch(ApplicationException){}
Check(fault.Faulted&&pending.Active36==1&&!fault.HasRegistrationMarkBB8(695));
// End-to-end finite construction -> timed gate -> actual held owner, using fixed original comparison rules.
var rules=new BuffLevelRules();rules.AppendPinnedOriginal(File.ReadAllBytes(args[0]),_=>1);
var actual=new HeldEffectActivation();var constructed=ActivationRecord.CreateReached70f453(new byte[160],0,695);constructed.CaptureSourceReached70f49c(0,0,_=>null,_=>0);constructed.PopulateReached70f511(10,1,0,0,new Metadata());
constructed.RouteReached70f662(0,0,new byte[160],new Router(actual,rules));Check(actual.HasRegistrationMarkBB8(695)&&constructed.Deadline2C==15);
Console.WriteLine($"PASS {checks} checks; actual finite held append/activation/mark, original695 STATE not fabricated.");
sealed class Metadata:IEffectConstructionCalls
{public byte ReadSourceD2(object s)=>0;public int QueryFamily6166da(int s)=>s;public int QueryFamilyRule6c3cc8(int s)=>0;public object? ResolveSkill6c0140(int s,int l,int a,int b)=>null;public int QueryVirtual10(object s,int q)=>throw new Exception();}
sealed class Router(HeldEffectActivation owner,BuffLevelRules rules):IEffectConstructionRouting
{
 public int ReadFrame4d4a8a()=>5;
 public void Register(EffectConstructionRoute route,ActivationRecord r,int a,int b)
 {
  if(route!=EffectConstructionRoute.RegisterA98)throw new Exception();
  new TimedEffectRegistration().Run(owner,r,rules,a,b,s=>s,_=>throw new Exception(),_=>throw new Exception(),(record,x,y)=>owner.RegisterNewReached60b7d0(HeldEffectList.A98,record,x,y,_=>null,_=>0,(_,_)=>0,_=>1,(_,_)=>throw new Exception(),()=>null,_=>throw new Exception()));
 }
 public void Apply70f8ae(ImmediateEffectCall c)=>throw new Exception();public void ReleaseVirtual8(ActivationRecord r)=>throw new Exception();
}

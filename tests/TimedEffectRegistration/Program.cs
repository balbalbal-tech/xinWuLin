using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
var rules=new BuffLevelRules();rules.AppendPinnedOriginal(File.ReadAllBytes(args[0]),_=>1);
ActivationRecord Record(int id,int value,bool dc=false)
{
 var bytes=new byte[160];BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(4),value);
 var r=ActivationRecord.CreateReached70f453(bytes,1,id);r.CaptureSourceReached70f49c(1,0,_=>new object(),_=>4);
 r.PopulateReached70f511(100,1,0,0,new Metadata(dc));return r;
}
foreach(int skill in new[]{80,81,83,85,86,87,695})foreach(int family in new[]{0,80,695})foreach(int heldValue in new[]{0,10,20})
{
 var owner=new HeldEffectActivation();owner.AppendObserved(HeldEffectList.A98,Record(skill,heldValue));
 var query=new List<int>();int releases=0,registers=0;
 var attempt=new TimedEffectRegistration();var candidate=Record(skill,10);
 var result=attempt.Run(owner,candidate,rules,17,-5,s=>{query.Add(s);return family;},_=>throw new Exception(),r=>{Check(ReferenceEquals(r,candidate));releases++;},(r,a,b)=>{Check(ReferenceEquals(r,candidate)&&a==17&&b==-5);registers++;});
 bool reject=rules.Contains(family==0?skill:family)&&heldValue>10;
 Check(releases==(reject?1:0)&&registers==(reject?0:1));Check(result==(reject?TimedRegistrationOutcome.ReleasedByComparison:TimedRegistrationOutcome.ForwardedToRegistration));Check(attempt.Completed);
 Check(query.Count==(rules.Contains(family==0?skill:family)?2:1));
 try{attempt.Run(owner,candidate,rules,0,0,_=>0,_=>{},_=>{},(_,_,_)=>{});throw new Exception();}catch(InvalidOperationException){checks++;}
}
// Candidate family is captured before comparison; DC gate receives that original value.
var dcOwner=new HeldEffectActivation();for(int i=1;i<=4;i++)dcOwner.AppendObserved(HeldEffectList.A98,Record(i,1,true));
var events=new List<string>();int reads=0;
new TimedEffectRegistration().Run(dcOwner,Record(900,10,true),rules,1,2,id=>{reads++;return id==900?0:9;},id=>events.Add($"remove:{id}"),_=>throw new Exception(),(_,a,b)=>events.Add($"register:{a}:{b}"));
Check(events.SequenceEqual(new[]{"remove:1","register:1:2"})&&reads==5);
// Explicit registration dependency failure is retained; no success is fabricated.
var failed=new TimedEffectRegistration();try{failed.Run(dcOwner,Record(900,10,true),rules,0,0,_=>9,_=>throw new Exception(),_=>{},(_,_,_)=>throw new Exception());}catch(Exception){}
Check(failed.Started&&!failed.Completed);
// Actual construction route supplies the already frame-adjusted deadline to this gate.
var routeOwner=new HeldEffectActivation();var routed=Record(80,10);var router=new Router(routeOwner,rules);
routed.RouteReached70f662(31,32,new byte[160],router);
Check(router.Forwarded&&routed.Deadline2C==105); // downstream hook is observed, not a native append claim
Console.WriteLine($"PASS {checks} checks; original fixed rules + reached registration gates, no full60b7d0/Host.");
sealed class Metadata(bool dc):IEffectConstructionCalls
{
 public byte ReadSourceD2(object s)=>(byte)(dc?12:0);public int QueryFamily6166da(int id)=>id;public int QueryFamilyRule6c3cc8(int id)=>1;
 public object? ResolveSkill6c0140(int s,int l,int a,int b)=>null;public int QueryVirtual10(object o,int s)=>throw new Exception();
}

sealed class Router(HeldEffectActivation owner,BuffLevelRules rules):IEffectConstructionRouting
{
 public bool Forwarded;public int ReadFrame4d4a8a()=>5;
 public void Register(EffectConstructionRoute route,ActivationRecord record,int a,int b)
 {
  if(route!=EffectConstructionRoute.RegisterA98)throw new Exception();
  new TimedEffectRegistration().Run(owner,record,rules,a,b,id=>id,_=>throw new Exception(),_=>throw new Exception(),(r,x,y)=>{if(r.Deadline2C!=105||x!=31||y!=32)throw new Exception();Forwarded=true;});
 }
 public void Apply70f8ae(ImmediateEffectCall c)=>throw new Exception();public void ReleaseVirtual8(ActivationRecord r)=>throw new Exception();
}

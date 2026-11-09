using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check{checks}");}
ActivationRecord Record(int level=1)=>new(new byte[160]){Skill18=370,Count34=1,Level1C=level,Deadline2C=-1,SourceIndex28=7,Identity24=42};
foreach(bool enabled in new[]{false,true})foreach(int activate in new[]{0,1,-1})foreach(bool matching in new[]{false,true}){
 var owner=new HeldEffectActivation();if(enabled)owner.EnableReached60dbae(_=>null,_=>0,_=>{});
 var record=Record();var source=new object();var log=new List<string>();int applied=0;
 var stop=owner.RegisterEmptyB58Reached60b7d0(record,activate,_=>{log.Add("source");return source;},_=>{log.Add("uid");return matching?42:43;},
  (_,ordinal)=>{log.Add("mutex"+ordinal);return ordinal==0?80:0;},id=>{log.Add("type"+id);return id==80?25:3;},
  (list,id)=>{Check(list==HeldEffectList.B58&&id==80);log.Add("remove");},()=>{log.Add("target");return new object();},
  call=>{applied++;log.Add("apply");Check(ReferenceEquals(record,call.Record)&&record.Active36==1&&call.FinalFlag==1&&call.SignedCount==1);Check(ReferenceEquals(call.Source,matching?source:null));Check(!owner.HasRegistrationMarkBB8(370));});
 Check(stop==NewRegistrationStop.Returned60c601);Check(owner.HasRegistrationMarkBB8(370));Check(record.Deadline2C==-1);
 Check(applied==(enabled&&activate!=0?1:0));
 Check(log.Take(7).SequenceEqual(new[]{"source","uid","mutex0","type80","remove","mutex1","target"}));
 int later=0;owner.EnableReached60dbae(_=>source,_=>42,_=>later++);Check(later==(applied==0?1:0));
 // Second registration must not append a duplicate or pretend replacement succeeded.
 var second=Record(2);bool rejected=false;try{owner.RegisterEmptyB58Reached60b7d0(second,1,_=>source,_=>42,(_,_)=>0,_=>3,(_,_)=>{},()=>null,_=>throw new Exception());}catch(NotSupportedException){rejected=true;}
 Check(rejected&&owner.Faulted&&second.Active36==0);
}
// Scan emptiness is checked after the target callback, not captured before it.
var mutate=new HeldEffectActivation();var existing=Record();var incoming=Record();bool blocked=false;
try{mutate.RegisterEmptyB58Reached60b7d0(incoming,1,_=>null,_=>0,(_,_)=>0,_=>3,(_,_)=>{},()=>{mutate.AppendObserved(HeldEffectList.B58,existing);return null;},_=>throw new Exception());}catch(NotSupportedException){blocked=true;}
Check(blocked&&mutate.Faulted&&!mutate.HasRegistrationMarkBB8(370));
// Actual append and active byte survive a failed required dispatcher; mark does not.
var partial=new HeldEffectActivation();partial.EnableReached60dbae(_=>null,_=>0,_=>{});var failed=Record();
try{partial.RegisterEmptyB58Reached60b7d0(failed,1,_=>null,_=>0,(_,_)=>0,_=>3,(_,_)=>{},()=>null,_=>throw new ApplicationException());}catch(ApplicationException){}
Check(partial.Faulted&&failed.Active36==1&&!partial.HasRegistrationMarkBB8(370));
Console.WriteLine($"PASS {checks} checks; actual empty B58 append; nonempty replacement explicitly unsupported; no Host");

using Jianxia2.SourceComponents;
int n=0;void Check(bool b){n++;if(!b)throw new Exception($"check {n}");}
foreach(int index in new[]{int.MinValue,-1,0,1,int.MaxValue})foreach(int uid in new[]{int.MinValue,-1,0,1,int.MaxValue})foreach(bool found in new[]{false,true})
{
 var r=new ActivationRecord([]){SourceIndex28=42,Identity24=43};object source=new();int lookups=0,reads=0;
 var returned=r.CaptureSourceReached70f49c(index,123,_=>{lookups++;Check(r.SourceIndex28==0&&r.Identity24==0&&r.Argument38==123);return found?source:null;},o=>{reads++;Check(ReferenceEquals(o,source)&&r.SourceIndex28==index&&r.Identity24==0);return uid;});
 bool valid=index>0&&found;Check(ReferenceEquals(returned,valid?source:null));Check(r.SourceIndex28==(valid?index:0)&&r.Identity24==(valid?uid:0));Check(lookups==(index>0?1:0)&&reads==(valid?1:0));
}
var failing=new ActivationRecord([]);try{failing.CaptureSourceReached70f49c(7,123,_=>new object(),_=>throw new ApplicationException());}catch(ApplicationException){Check(failing.SourceIndex28==7&&failing.Identity24==0&&failing.SourceCaptureFaulted);}
try{new HeldEffectActivation().AppendObserved(HeldEffectList.A98,failing);throw new Exception();}catch(InvalidOperationException){Check(true);}
try{failing.CaptureSourceReached70f49c(7,123,_=>null,_=>0);throw new Exception();}catch(InvalidOperationException){Check(true);}
// Actual producer -> held activation anti-reuse comparison, explicitly observed pool slots.
foreach(bool replaced in new[]{false,true})foreach(bool missing in new[]{false,true})
{
 var original=new Npc(100);Npc? slot=original;var r=new ActivationRecord([]){Skill18=695};var source=r.CaptureSourceReached70f49c(7,123,_=>slot,o=>((Npc)o).Uid);
 Check(ReferenceEquals(source,original)); // remaining source+D2 initialization is outside this slice
 if(replaced)slot=new Npc(101);if(missing)slot=null;
 var owner=new HeldEffectActivation();owner.AppendObserved(HeldEffectList.A98,r);int applied=0;
 owner.EnableReached60dbae(_=>slot,o=>((Npc)o).Uid,c=>{applied++;Check(ReferenceEquals(c.Source,!replaced&&!missing?original:null));});Check(applied==1); // null source still applies
 try{r.CaptureSourceReached70f49c(8,123,_=>slot,o=>0);throw new Exception();}catch(InvalidOperationException){Check(true);}
}
Console.WriteLine($"PASS {n} checks; original source-capture order and later UID comparison; no live NPC pool.");
sealed record Npc(int Uid);

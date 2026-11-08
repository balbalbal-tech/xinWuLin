using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check{checks}");}
foreach(bool enabled in new[]{false,true})foreach(int activate in new[]{0,1})foreach(byte count in new byte[]{0,1,20}){
 var owner=new HeldEffectActivation();if(enabled)owner.EnableReached60dbae(_=>null,_=>0,_=>{});
 var held=new ActivationRecord(Enumerable.Repeat((byte)0xa5,160).ToArray()){Skill18=370,Count34=20,Level1C=1};owner.AppendObserved(HeldEffectList.B58,held);
 var incoming=new ActivationRecord(Enumerable.Repeat((byte)0x3b,160).ToArray()){Skill18=370,Count34=count,Level1C=8,Deadline2C=-1,Identity24=77,SourceIndex28=9,Argument38=42,Field37=6};
 object source=new();var log=new List<string>();
 var stop=owner.ContinueB58ReplacementReached60c1b9(held,incoming,activate,source,null,
 c=>{log.Add("apply");Check(ReferenceEquals(c.Record,held)&&ReferenceEquals(c.Source,source)&&held.Active36==1&&c.FinalFlag==1);},
 v=>{Check(v==0);log.Add("flag");},r=>{Check(ReferenceEquals(r,incoming));log.Add("release");},id=>{Check(id==370);log.Add("type");return 3;});
 Check(stop==NewRegistrationStop.Returned60c601);Check(incoming.TemporaryReleased);Check(!owner.HasRegistrationMarkBB8(370));
 Check(held.Level1C==8&&held.Deadline2C==-1&&held.Identity24==77&&held.SourceIndex28==9&&held.Argument38==42&&held.Field37==6&&held.Count34==count);
 Check(log.SequenceEqual(enabled&&activate!=0?new[]{"apply","flag","release","type"}:new[]{"flag","release","type"}));
 for(int i=0;i<160;i++)Check(held.Items3C.Span[i]==(i<count*8?0x3b:0xa5));
 int visits=0;owner.EnableReached60dbae(_=>source,_=>77,c=>{Check(ReferenceEquals(c.Record,held));visits++;});Check(visits==(enabled&&activate!=0?0:1));
}
var fault=new HeldEffectActivation();fault.EnableReached60dbae(_=>null,_=>0,_=>{});var old=new ActivationRecord(new byte[160]){Skill18=370};fault.AppendObserved(HeldEffectList.B58,old);var fresh=new ActivationRecord(new byte[160]){Skill18=370,Level1C=8};int after=0;
try{fault.ContinueB58ReplacementReached60c1b9(old,fresh,1,null,null,_=>throw new ApplicationException(),_=>after++,_=>after++,_=>3);}catch(ApplicationException){}
Check(fault.Faulted&&old.Level1C==8&&old.Active36==1&&after==0&&!fresh.TemporaryReleased);
foreach(byte badCount in new byte[]{21,128,255}){
 var p=new HeldEffectActivation();var a=new ActivationRecord(new byte[160]){Skill18=370,Level1C=1};p.AppendObserved(HeldEffectList.B58,a);
 var b=new ActivationRecord(new byte[160]){Skill18=370,Level1C=9,Count34=badCount};bool denied=false;
 try{p.ContinueB58ReplacementReached60c1b9(a,b,0,null,null,_=>throw new Exception(),_=>throw new Exception(),_=>throw new Exception(),_=>3);}catch(NotSupportedException){denied=true;}
 Check(denied&&a.Level1C==1&&!b.TemporaryReleased&&p.Faulted);
}
foreach(bool oldActive in new[]{false,true})foreach(bool incomingActive in new[]{false,true})foreach(bool enable in new[]{false,true})foreach(bool sameId in new[]{false,true}){
 var p=new HeldEffectActivation();if(enable)p.EnableReached60dbae(_=>null,_=>0,_=>{});
 var h=new ActivationRecord(new byte[160],oldActive?(byte)1:(byte)0){Skill18=370,Count34=2,Level1C=1};p.AppendObserved(HeldEffectList.B58,h);
 var n=new ActivationRecord(new byte[160],incomingActive?(byte)1:(byte)0){Skill18=sameId?370:371,Count34=1,Level1C=8};
 var trace=new List<string>();object source=new();
 p.ReplaceNullTargetReached60bea7(h,n,1,source,null,c=>{trace.Add("revoke");Check(c.Record==h&&h.Active36==0&&h.Level1C==1&&c.SignedCount==2&&c.Stack10==(sameId?0:1)&&c.Stack18 is null&&c.Stack20==0);},
 c=>{trace.Add("apply");Check(c.Record==h&&h.Active36==1&&h.Level1C==8&&c.Source==source);},v=>trace.Add("flag"+v),r=>{Check(r==n);trace.Add("release");},id=>{trace.Add("type"+id);return 3;});
 var expected=new List<string>{"flag1"};if(oldActive)expected.Add("revoke");expected.Add("type370");if(enable)expected.Add("apply");expected.AddRange(new[]{"flag0","release","type"+(sameId?370:371)});
 Check(trace.SequenceEqual(expected));Check(h.Active36==(enable||incomingActive?1:0));Check(n.TemporaryReleased);
}
var rejectOwner=new HeldEffectActivation();var keep=new ActivationRecord(new byte[160]);rejectOwner.AppendObserved(HeldEffectList.B58,keep);bool refused=false;
try{rejectOwner.ReplaceNullTargetReached60bea7(keep,new(new byte[160]),1,null,new(),_=>throw new Exception(),_=>throw new Exception(),_=>throw new Exception(),_=>throw new Exception(),_=>3);}catch(NotSupportedException){refused=true;}
Check(refused&&!rejectOwner.Faulted);
Console.WriteLine($"PASS {checks} checks; in-place reached replacement tail only; predecessors/Host not claimed");

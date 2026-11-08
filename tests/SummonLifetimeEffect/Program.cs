using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
foreach(int basis in new[]{0,1,-1,17,-17,int.MinValue,int.MaxValue})foreach(int value in new[]{0,10,25,-25,int.MinValue,int.MaxValue})foreach(int mode in new[]{0,1,-1,7})foreach(int initial in new[]{-1,0,int.MinValue,int.MaxValue}){
 var f=new Fixture();f.Target.Deadline1840=initial;f.Basis=basis;
 SummonLifetimeEffect.Apply728214(f.Target,value,mode,f);
 int delta=unchecked(unchecked(basis*18)*value)/100;
 Check(f.Target.Deadline1840==(mode==0?unchecked(initial+delta):unchecked(initial-delta)));
 Check(f.Selected==20&&f.LookupId==695&&f.LookupLevel==3&&f.SelectedLevel==3);
}
for(int gate=0;gate<6;gate++){
 var f=new Fixture();if(gate==0)f.Target.Kind15C=0;if(gate==1)f.MissingOwner=true;if(gate==2)f.Target.OwnerIdentityEC=99;if(gate==3)f.MissingPlayer=true;if(gate==4)f.Record.Identity04=99;if(gate==5)f.MissingSkill=true;
 SummonLifetimeEffect.Apply728214(f.Target,25,0,f);Check(f.Target.Deadline1840==100&&f.Selected==0);
}
// Owner index zero still reaches lookup. Lookup mutates the live record; selector mutates TTL.
{
 var f=new Fixture();f.Target.OwnerIndexE8=0;f.OnLookup=()=>{f.Record.Level0E=7;f.Record.Identity04=999;f.Target.OwnerIdentityEC=999;};f.OnSelect=()=>f.Target.Deadline1840=500;
 SummonLifetimeEffect.Apply728214(f.Target,25,0,f);
 Check(f.SeenIndex==0&&f.LookupId==695&&f.LookupLevel==3&&f.SelectedLevel==7&&f.Target.Deadline1840==545);
 Check(f.Trace.SequenceEqual(new[]{"lookupNpc","ownerGuid","player","count","at","recordGuid","targetGuid","count","at","level","at","skill","lookupSkill","capture","at","level","select"}));
}
// Negative signed level is forwarded, but a real manager would reject it: do not synthesize a skill.
{
 var f=new Fixture();f.Record.Level0E=-2;f.MissingSkill=true;
 SummonLifetimeEffect.Apply728214(f.Target,25,0,f);Check(f.LookupLevel==-2&&f.Selected==0&&f.Target.Deadline1840==100);
}
// Recheck count after first match. Removed live record must not be read for skill data.
{
 var f=new Fixture();int reads=0;f.OnCount=()=>++reads==1?1:0;
 SummonLifetimeEffect.Apply728214(f.Target,25,0,f);Check(f.Selected==0&&f.LookupId==0&&reads==2);
}
// Exceptions preserve callback writes; no hidden retry or synthesized TTL update.
{
 var f=new Fixture();f.OnSelect=()=>{f.Target.Deadline1840=731;throw new ApplicationException();};bool raised=false;
 try{SummonLifetimeEffect.Apply728214(f.Target,25,0,f);}catch(ApplicationException){raised=true;}
 Check(raised&&f.Target.Deadline1840==731&&f.Trace.Count(x=>x=="select")==1);
}
// Real B58 in-place replacement calls the actual 347 handler both ways, with independent fresh reads.
{
 var f=new Fixture();var owner=new HeldEffectActivation();owner.EnableReached60dbae(_=>null,_=>0,_=>{});
 byte[] Payload(int value){var b=new byte[160];BitConverter.GetBytes(347).CopyTo(b,0);BitConverter.GetBytes(value).CopyTo(b,4);return b;}
 var held=new ActivationRecord(Payload(10),1){Skill18=370,Level1C=1,Count34=1};owner.AppendObserved(HeldEffectList.B58,held);
 var incoming=new ActivationRecord(Payload(25)){Skill18=370,Level1C=8,Count34=1};
 owner.ReplaceNullTargetReached60bea7(held,incoming,1,null,null,
 c=>{SummonLifetimeEffect.Apply728214(f.Target,BitConverter.ToInt32(c.Record.Items3C.Span[4..8]),1,f);f.Basis=20;},
 c=>SummonLifetimeEffect.Apply728214(f.Target,BitConverter.ToInt32(c.Record.Items3C.Span[4..8]),0,f),_=>{},_=>{},_=>3);
 Check(f.Target.Deadline1840==172&&held.Active36==1&&incoming.TemporaryReleased); // 100-18+90
 Check(f.LookupId==695&&f.SelectedLevel==3); // source370 level8 is NOT association duration skill695 level3
}
Console.WriteLine($"PASS {checks} checks; actual 728214 plus reached B58 replacement; no Host binding");
sealed class Npc:ISummonLifetimeNpc{
 public int Kind15C{get;set;}=13;public int OwnerIndexE8{get;set;}=5;public int OwnerIdentityEC{get;set;}=77;public int Identity=88;public Action? OnIdentity;public int ReadIdentity4b9eca(){OnIdentity?.Invoke();return Identity;}public int Deadline1840{get;set;}=100;
}
sealed class Record:ISummonLifetimeRecord{
 public List<string> Trace=new();public int Id=88;public int Identity04{get{Trace.Add("recordGuid");return Id;}set=>Id=value;}public ushort Skill0C{get{Trace.Add("skill");return 695;}}public sbyte Level=3;public sbyte Level0E{get{Trace.Add("level");return Level;}set=>Level=value;}
}
sealed class Fixture:ISummonLifetimeCalls,ISummonLifetimePlayer,ISummonLifetimeSkill{
 public Npc Target=new(),Owner=new(){Identity=77};public Record Record=new();public List<string> Trace=new();public bool MissingOwner,MissingPlayer,MissingSkill;public int Basis=10,Selected,SelectedLevel,LookupId,LookupLevel,SeenIndex;public Action? OnLookup,OnSelect;public Func<int>? OnCount;
 public Fixture(){Record.Trace=Trace;Target.OnIdentity=()=>Trace.Add("targetGuid");Owner.OnIdentity=()=>Trace.Add("ownerGuid");}
 public ISummonLifetimeNpc? LookupNpc4bb42e(int i){Trace.Add("lookupNpc");SeenIndex=i;return MissingOwner?null:Owner;}
 public ISummonLifetimePlayer? ResolvePlayer5ffb94(ISummonLifetimeNpc o){Trace.Add("player");if(!ReferenceEquals(o,Owner))throw new Exception();return MissingPlayer?null:this;}
 public int Count52cf82(){Trace.Add("count");return OnCount?.Invoke()??1;}
 public ISummonLifetimeRecord At52cfbc(int i){Trace.Add("at");if(i!=0)throw new Exception();return Record;}
 public ISummonLifetimeSkill? LookupSkill6c0140(ushort id,int level,int zero,int minus){Trace.Add("lookupSkill");if(zero!=0||minus!=-1)throw new Exception();LookupId=id;LookupLevel=level;OnLookup?.Invoke();return MissingSkill?null:this;}
 public Func<int,int,ISummonLifetimeNpc,int> CaptureVirtual20(){Trace.Add("capture");return (s,l,o)=>{Trace.Add("select");if(!ReferenceEquals(o,Owner))throw new Exception();Selected=s;SelectedLevel=l;OnSelect?.Invoke();return Basis;};}
}

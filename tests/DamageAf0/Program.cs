using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
for(int id=390;id<=394;id++){
 var f=new F();var key=new DamageAf0Key(77,695,id-390);
 DamageAf0State.Execute390To394(id,3,0,f,f);Check(f.Af0.Inspect(key)==new DamageAf0Entry(key,3,1));
 Check(f.Af0.ReadReached5c63ca(()=>77,695,id-390,10)==13);
 DamageAf0State.Execute390To394(id,5,0,f,f);Check(f.Af0.Inspect(key)==new DamageAf0Entry(key,5,2));
 Check(f.Af0.ReadReached5c63ca(()=>77,695,id-390,10)==20&&f.Af0.Inspect(key)!.Value.Count==3);
 f.B80=1;DamageAf0State.Execute390To394(id,9,1,f,f);Check(f.Af0.Inspect(key) is not null);
 f.B80=0;DamageAf0State.Execute390To394(id,0,1,f,f);Check(f.Af0.Inspect(key) is not null); // zero incoming prevents removal
 DamageAf0State.Execute390To394(id,999,-1,f,f);Check(f.Af0.Inspect(key) is null);
 Check(f.Af0.ReadReached5c63ca(()=>throw new Exception(),695,id-390,12)==12);
}
foreach(int value in new[]{int.MinValue,-1,1,int.MaxValue})foreach(int count in new[]{int.MinValue,-1,0,1,int.MaxValue})foreach(int raw in new[]{int.MinValue,-1,0,int.MaxValue}){
 var key=new DamageAf0Key(-1,int.MinValue,4);var map=new DamageAf0Map([new(key,value,count)]);
 Check(map.ReadReached5c63ca(()=>-1,int.MinValue,4,raw)==unchecked(raw+unchecked(value*count)));Check(map.Inspect(key)!.Value.Count==unchecked(count+1));
}
{
 var f=new F();f.AfterSkill=()=>f.Guid=88;DamageAf0State.Execute390To394(390,7,0,f,f);
 Check(f.Af0.Inspect(new(88,695,0)) is not null&&f.Af0.Inspect(new(77,695,0)) is null);
 Check(f.Trace.SequenceEqual(new[]{"a298","pool5","a295","a296","skill","guid"}));
}
foreach(int gate in new[]{0,1,2}){
 var f=new F();f.MissingSource=gate==0;f.MissingSkill=gate==1;
 DamageAf0State.Execute390To394(390,gate==2?0:7,0,f,f);Check(!f.Trace.Contains("guid")&&f.Af0.Inspect(new(77,695,0)) is null);
}
// Actual independent stages, with receiver/write prerequisites explicitly reached, not fabricated.
{
 var f=new F();DamageAf0State.Execute390To394(390,5,0,f,f);
 var adjustment=new DamageEnmityAdjustment();Check(adjustment.Value2EC==0);
 int processed=f.Af0.ReadReached5c63ca(()=>77,695,0,10);adjustment.AssignReached5cc5a5(processed);Check(adjustment.Value2EC==15);
 var targets=new BlueTargetPriority([new(5,10,0,0),new(9,12,0,0),new(0,0,0,0)]);
 targets.ApplyDamageTail5e15ca(5,1,adjustment.Value2EC,()=>1);Check(targets.Select5e1f5c()==5); // 11*115/100=12: strict tie retains first slot5
 processed=f.Af0.ReadReached5c63ca(()=>77,695,0,10);adjustment.AssignReached5cc5a5(processed);Check(adjustment.Value2EC==20); // overwrite, not15+20
 targets.ApplyDamageTail5e15ca(5,1,adjustment.Value2EC,()=>2);Check(targets.Select5e1f5c()==5&&targets.Inspect(0).Adjustment9C==20);
}
{
 var f=new F();bool stopped=false;try{DamageAf0State.Execute390To394(30,3,0,f,f);}catch(NotSupportedException){stopped=true;}Check(stopped&&f.Trace.Count==0);
}
Console.WriteLine($"PASS {checks} checks; distinct STATE AF0 producer, receiver adjustment and reached target selection; no Host");
sealed class F:IDamageAf0Target,IDamageAf0Calls,IDamageAf0Source{
 public DamageAf0Map Af0{get;}=new([]);public int Guid=77,B80;public bool MissingSource,MissingSkill;public Action? AfterSkill;public List<string> Trace=new();
 public int ReadAttribute(int id){Trace.Add("a"+id);return id switch{0x12a=>5,0x127=>695,0x128=>3,_=>throw new Exception()};}
 public int ReadNpcB80(){Trace.Add("b80");return B80;}
 public IDamageAf0Source? LookupNpc4bb42e(int index){Trace.Add("pool"+index);return MissingSource?null:this;}
 public bool HasSkill6c0140(int skill,int level,int zero,int minus){Trace.Add("skill");if(skill!=695||level!=3||zero!=0||minus!=-1)throw new Exception();AfterSkill?.Invoke();return !MissingSkill;}
 public int ReadIdentity4b9eca(){Trace.Add("guid");return Guid;}
}

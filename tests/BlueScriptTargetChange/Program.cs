using Jianxia2.SourceComponents;
int checks=0;void Check(bool result){checks++;if(!result)throw new Exception($"check {checks}");}
foreach(var (number,expected) in new (double,int)[]{(double.NaN,int.MinValue),(double.PositiveInfinity,int.MinValue),(double.NegativeInfinity,int.MinValue),(2147483648d,int.MinValue),(2147483647.9,int.MaxValue),(-2147483648.9,int.MinValue),(-1.9,-1),(0.9,0),(7.9,7)})
 Check(BlueScriptTargetChange.TruncateNativeIndex(number)==expected);
foreach(int count in new[]{-1,0,1,2,3,4})foreach(int index in new[]{-1,0,1,10})foreach(int bound in new[]{-2,0,2}){
 var f=new F{Count=count,Args=[index,7,100],Bound=bound};
 bool lookup=count>0&&(index>0||bound>index);bool changed=lookup&&(count==1||count==3);
 Check(BlueScriptTargetChange.Run9de76a(f)==(changed?1:0));
 Check(f.Log.Contains("pool"+index)==lookup);
 Check(f.Log.Contains("bound")== (count>0&&index<=0));
 Check(f.Pushed.Count==(changed?1:0));
 if(count==1&&changed)Check(f.Owner.Targets1240.Inspect(0)==new BlueTargetSlot(0,0,0,50));
}
{
 var f=new F{Count=1};Check(BlueScriptTargetChange.Run9de76a(f)==1);
 Check(f.Owner.Targets1240.Select5e1f5c()==0);
 f.Count=3;f.Args=[5,9,100];Check(BlueScriptTargetChange.Run9de76a(f)==1);
 Check(f.Owner.Targets1240.Inspect(0)==new BlueTargetSlot(9,100,180,50));
 Check(f.Owner.Targets1240.Select5e1f5c()==9);
 Check(f.Owner.Targets1240.Inspect(2)==new BlueTargetSlot(0,0,0,-10));
 f.Owner.Targets1240.ApplyDamageTail5e15ca(8,160,0,()=>181);
 Check(f.Owner.Targets1240.Select5e1f5c()==9); // script slot0 150 beats damage slot2 144
}
foreach(int amount in new[]{int.MinValue,-1,0,1,int.MaxValue}){
 var f=new F{Count=3,Args=[5,7,amount]};var before=f.Owner.Targets1240.Inspect(0);
 Check(BlueScriptTargetChange.Run9de76a(f)==1&&f.Pushed.SequenceEqual(new[]{1d}));
 Check(f.Log.SequenceEqual(amount>0?new[]{"top","arg1","pool5","arg2","arg3","pool7","pool7","frame","push"}:new[]{"top","arg1","pool5","arg2","arg3","pool7","pool7","push"}));
 Check(f.Owner.Targets1240.Inspect(0)==(amount>0?new BlueTargetSlot(7,amount,180,50):before));
}
{
 var f=new F{Count=3};int targetLookups=0;f.Find=i=>i==7&&++targetLookups==2?null:f.Owner;
 var before=f.Owner.Targets1240.Inspect(0);Check(BlueScriptTargetChange.Run9de76a(f)==1);
 Check(f.Owner.Targets1240.Inspect(0)==before&&f.Pushed.Single()==1); // wrapper success is not mutation success
}
{
 var f=new F{Count=1,ThrowPush=true};bool failed=false;
 try{BlueScriptTargetChange.Run9de76a(f);}catch(ApplicationException){failed=true;}
 Check(failed&&f.Owner.Targets1240.Inspect(0)==new BlueTargetSlot(0,0,0,50));
}
{
 var f=new F();f.Owner=new N(new BlueTargetPriority([new(7,int.MaxValue,10,50),new(7,100,20,0),new(0,0,0,0)]));
 Check(f.Owner.Targets1240.ApplyScript5e2136(7,1,f)==1);
 Check(f.Owner.Targets1240.Inspect(0)==new BlueTargetSlot(7,int.MinValue,180,50));
 Check(f.Owner.Targets1240.Inspect(1)==new BlueTargetSlot(7,100,20,0));
}
// NEW test adapter checks: null pool results, second-argument bounds and partial writes.
foreach(int missing in new[]{5,7}){
 var f=new F();f.Find=i=>i==missing?null:f.Owner;
 var before=f.Owner.Targets1240.Inspect(0);
 Check(BlueScriptTargetChange.Run9de76a(f)==0);
 Check(f.Pushed.Count==0&&f.Owner.Targets1240.Inspect(0)==before);
}
foreach(int target in new[]{-1,0,7})foreach(int bound in new[]{-2,0,10}){
 var f=new F{Args=[5,target,1],Bound=bound};
 bool accepted=target>0||bound>target;
 Check(BlueScriptTargetChange.Run9de76a(f)==(accepted?1:0));
 Check(f.Log.Contains("bound")== (target<=0));
 Check(f.Log.Count(x=>x=="pool"+target)==(accepted?2:0));
}
foreach(int slot in new[]{0,1,2}){
 var slots=new[]{new BlueTargetSlot(11,1,10,5),new BlueTargetSlot(12,2,20,-5),new BlueTargetSlot(13,3,30,7)};
 var f=new F{Owner=new N(new BlueTargetPriority(slots))};
 Check(f.Owner.Targets1240.ApplyScript5e2136(11+slot,4,f)==1);
 for(int i=0;i<3;i++)Check(f.Owner.Targets1240.Inspect(i)==(i==slot?slots[i] with{Score84=slots[i].Score84+4,Frame90=180}:slots[i]));
}
{
 var f=new F{ThrowFrame=true};bool failed=false;
 try{f.Owner.Targets1240.ApplyScript5e2136(7,42,f);}catch(ApplicationException){failed=true;}
 Check(failed&&f.Owner.Targets1240.Inspect(0)==new BlueTargetSlot(7,42,20,50));
 Check(f.Pushed.Count==0); // adapter exception is not native execution evidence
}
// NEW composed fixture: the script and maintenance adapters share one target owner.
{
 var f=new F{Count=1};var p=f.Owner.Targets1240;var m=new M();
 Check(BlueScriptTargetChange.Run9de76a(f)==1&&p.Select5e1f5c()==0);
 f.Count=3;f.Args=[5,7,100];Check(BlueScriptTargetChange.Run9de76a(f)==1);
 Check(p.Inspect(0)==new BlueTargetSlot(7,100,180,50));
 m.Frame=359;Check(p.RunGateReached5b0f9b(m)==BlueMaintenanceBoundary.SkippedTo5b1bb5);
 Check(m.Lookups==0&&p.Select5e1f5c()==7);
 m.Frame=360;Check(p.RunGateReached5b0f9b(m)==BlueMaintenanceBoundary.Reached5b0ff6);
 Check(p.Select5e1f5c()==7);
 m.Frame=540;p.RunGateReached5b0f9b(m);
 Check(p.Select5e1f5c()==0&&p.Inspect(0)==new BlueTargetSlot(0,0,180,50));
 f.Frame=541;f.Args=[5,8,40];Check(BlueScriptTargetChange.Run9de76a(f)==1);
 Check(p.Select5e1f5c()==8&&p.Inspect(0)==new BlueTargetSlot(8,40,541,50));
 m.Frame=720;m.Missing=true;p.RunGateReached5b0f9b(m);
 Check(p.Select5e1f5c()==0&&p.Inspect(0)==new BlueTargetSlot(0,0,541,50));
 f.Count=1;Check(BlueScriptTargetChange.Run9de76a(f)==1);
 Check(p.Inspect(0)==new BlueTargetSlot(0,0,0,50));
 Check(ReferenceEquals(p,f.Owner.Targets1240));
}
Console.WriteLine($"PASS {checks} checks; ChangeHitNpcList wrapper -> same target owner -> reset/script writer -> priority; no live Lua/Host claim");
sealed class N(BlueTargetPriority targets):IBlueScriptTargetNpc{public BlueTargetPriority Targets1240=>targets;}
sealed class F:IBlueScriptTargetCalls{
 public int Count=3,Bound=10,Frame=180;public double[] Args=[5,7,100];public bool ThrowPush,ThrowFrame;
 public N Owner=new(new BlueTargetPriority([new(5,100,20,50),new(6,90,30,0),new(0,0,0,-10)]));
 public List<string> Log=new();public List<double> Pushed=new();public Func<int,IBlueScriptTargetNpc?>? Find;
 public int GetTopF84cf7(){Log.Add("top");return Count;}
 public double NumberF8569a(int n){Log.Add("arg"+n);return Args[n-1];}
 public int ReadIndexBound08(){Log.Add("bound");return Bound;}
 public IBlueScriptTargetNpc? LookupNpc4bb42e(int i){Log.Add("pool"+i);return Find is null?Owner:Find(i);}
 public int ReadGlobalFrame(){Log.Add("frame");if(ThrowFrame)throw new ApplicationException();return Frame;}
 public void PushNumberF85a04(double value){Log.Add("push");if(ThrowPush)throw new ApplicationException();Pushed.Add(value);}
}

sealed class M:IBlueTargetMaintenanceCalls,IBlueMaintenanceNpc{
 public int Frame,Lookups;public bool Missing;
 public int World74=>1;public int StateEquals4d4906(int state)=>0;public int Index4d48bc()=>5;
 public IBlueMaintenanceNpc? LookupNpc4bb42e(int i){Lookups++;return Missing?null:this;}
 public IBlueMaintenanceNpc ReadOwnerA8()=>this;
 public int ReadGlobalFrame()=>Frame;public int Distance4ca0a4(int candidate,int owner)=>800;
}

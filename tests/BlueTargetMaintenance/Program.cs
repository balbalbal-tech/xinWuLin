using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
foreach(int frame in new[]{int.MinValue,-360,-180,-1,0,1,179,180,360,int.MaxValue}){
 var p=new BlueTargetPriority([new(5,100,0,11),new(0,20,7,12),new(-1,30,8,13)]);var f=new F{Frame=frame};
 var result=p.RunGateReached5b0f9b(f);
 Check(result==(frame%180==0?BlueMaintenanceBoundary.Reached5b0ff6:BlueMaintenanceBoundary.SkippedTo5b1bb5));
 Check(f.Log.Contains("pool5")== (frame%180==0));Check(p.Inspect(1)==new BlueTargetSlot(0,20,7,12)&&p.Inspect(2)==new BlueTargetSlot(-1,30,8,13));
}
foreach(int age in new[]{-1,0,270,271,int.MaxValue})foreach(int dist in new[]{-1,0,800,801})foreach(int state in new[]{0,5,6,7})foreach(int world in new[]{1,2}){
 var p=new BlueTargetPriority([new(5,100,90,17),new(0,0,0,0),new(0,0,0,0)]);var f=new F{Frame=unchecked(90+age),Distance=dist};f.Candidate.State=state;f.Candidate.World74=world;
 p.Maintain5e1db8(f);bool clear=world!=1||state==5||state==6||age>270||dist<0||dist>800;
 Check(p.Inspect(0)==new BlueTargetSlot(clear?0:5,clear?0:100,90,17));
 Check(f.Log.Contains("distance5,9")== (world==1&&state!=5&&state!=6&&age<=270));
}
{
 var p=new BlueTargetPriority([new(5,100,0,50),new(6,40,100,0),new(0,0,0,0)]);var f=new F{Frame=180,Missing=true};
 Check(p.Select5e1f5c()==5); // AI may see old slots before later same-tick maintenance
 p.RunGateReached5b0f9b(f);Check(p.Inspect(0)==new BlueTargetSlot(0,0,0,50)&&p.Select5e1f5c()==0);Check(!f.Log.Contains("owner"));
 // Original last-empty insertion can re-use the stale percentage after maintenance.
 p.ApplyDamageTail5e15ca(9,10,0,()=>180);p.ApplyDamageTail5e15ca(8,10,0,()=>180);p.ApplyDamageTail5e15ca(7,10,0,()=>180);
 Check(p.Inspect(0).Adjustment9C==50&&p.Select5e1f5c()==7);
}
{
 var p=new BlueTargetPriority([new(5,100,0,0),new(0,0,0,0),new(0,0,0,0)]);var f=new F{Frame=360};
 f.AfterLookup=()=>p.ApplyDamageTail5e15ca(5,2,0,()=>359);p.RunGateReached5b0f9b(f);
 Check(p.Inspect(0)==new BlueTargetSlot(5,102,359,0)); // no stale timestamp snapshot before callback
 Check(f.Log.SequenceEqual(new[]{"frame","pool5","owner","state5","state6","frame","owner","index9","distance5,9"}));
}
{
 var p=new BlueTargetPriority([new(5,100,0,0),new(6,100,0,0),new(0,0,0,0)]);var f=new F{Frame=180,Missing=true};int calls=0;
 f.AfterLookup=()=>{if(++calls==2)throw new ApplicationException();};bool fault=false;try{p.Maintain5e1db8(f);}catch(ApplicationException){fault=true;}
 Check(fault&&p.Inspect(0).Index78==0&&p.Inspect(1).Index78==6);
}
// Full signed wrapping age boundaries, including crossing the frame counter sign bit.
foreach(var pair in new[]{(int.MinValue,int.MaxValue),(int.MinValue,int.MaxValue-270),(int.MaxValue,int.MinValue)}){
 var p=new BlueTargetPriority([new(5,100,pair.Item2,17),new(0,0,0,0),new(0,0,0,0)]);var f=new F{Frame=pair.Item1};
 p.Maintain5e1db8(f);bool clear=unchecked(pair.Item1-pair.Item2)>270;
 Check(p.Inspect(0)==new BlueTargetSlot(clear?0:5,clear?0:100,pair.Item2,17));
}
// A frame dependency may mutate a live timestamp. Native reads that timestamp afterward.
{
 var p=new BlueTargetPriority([new(5,100,0,17),new(0,0,0,0),new(0,0,0,0)]);var f=new F{Frame=500};
 f.AfterFrame=()=>p.ApplyDamageTail5e15ca(5,1,0,()=>499);
 p.Maintain5e1db8(f);Check(p.Inspect(0)==new BlueTargetSlot(5,101,499,17));
}
// Re-reading the owner is required after the candidate state calls.
{
 var p=new BlueTargetPriority([new(5,100,0,17),new(0,0,0,0),new(0,0,0,0)]);var f=new F{Frame=180};
 f.Candidate.AfterState=()=>f.Owner=new N{Log=f.Log,Index=23};
 p.Maintain5e1db8(f);Check(f.Log.Contains("distance5,23"));
}
// Same owner lifecycle: retained modifier survives both cleanup and full target reset.
{
 var p=new BlueTargetPriority([new(5,100,0,50),new(6,30,170,-10),new(7,20,170,25)]);var f=new F{Frame=360};
 p.RunGateReached5b0f9b(f);
 Check(p.Inspect(0)==new BlueTargetSlot(0,0,0,50)&&p.Select5e1f5c()==6);
 p.ClearTargets5e20d2();Check(p.Select5e1f5c()==0);
 p.ApplyDamageTail5e15ca(8,100,0,()=>361);p.ApplyDamageTail5e15ca(9,100,0,()=>361);p.ApplyDamageTail5e15ca(10,100,0,()=>361);
 Check(p.Select5e1f5c()==10); // 150 beats 125 and 90 after all three are refilled.
 f.Frame=540;p.RunGateReached5b0f9b(f);Check(p.Select5e1f5c()==10);
 f.Frame=720;p.RunGateReached5b0f9b(f);Check(p.Select5e1f5c()==0);
 Check(p.Inspect(0)==new BlueTargetSlot(0,0,361,50));
 p.ClearTargets5e20d2();Check(p.Inspect(0)==new BlueTargetSlot(0,0,0,50));
}
// Reset/repopulate from a lookup dependency: native retains the looked-up object,
// but rereads this slot's index/timestamp before its later distance call.
{
 var p=new BlueTargetPriority([new(5,100,100,17),new(0,0,0,0),new(0,0,0,0)]);var f=new F{Frame=180};
 f.AfterLookup=()=>{f.AfterLookup=null;p.ClearTargets5e20d2();p.ApplyDamageTail5e15ca(8,100,0,()=>179);p.ApplyDamageTail5e15ca(9,100,0,()=>179);p.ApplyDamageTail5e15ca(10,100,0,()=>179);};
 p.Maintain5e1db8(f);Check(f.Log.Contains("distance10,9")&&!f.Log.Contains("distance5,9"));
 Check(p.Inspect(0)==new BlueTargetSlot(10,100,179,17)&&p.Select5e1f5c()==10);
}
// Reset during distance does not roll back or resurrect the old slot.
{
 var p=new BlueTargetPriority([new(5,100,100,17),new(0,0,0,0),new(0,0,0,0)]);var f=new F{Frame=180,Distance=-1};
 f.AfterDistance=()=>p.ClearTargets5e20d2();p.Maintain5e1db8(f);
 Check(p.Inspect(0)==new BlueTargetSlot(0,0,0,17)&&p.Select5e1f5c()==0);
}
Console.WriteLine($"PASS {checks} checks; original180-frame reached maintenance gate and same priority owner; no Host tick claim");
sealed class N:IBlueMaintenanceNpc{
 public int World74{get;set;}=1;public int State;public int Index=9;public Action? AfterState;public List<string> Log=new();public int StateEquals4d4906(int state){Log.Add("state"+state);AfterState?.Invoke();return State==state?1:0;}public int Index4d48bc(){Log.Add("index"+Index);return Index;}
}
sealed class F:IBlueTargetMaintenanceCalls{
 public int Frame,Distance=800;public bool Missing;public N Candidate=new(),Owner=new();public List<string> Log=new();public Action? AfterLookup,AfterFrame,AfterDistance;
 public F(){Candidate.Log=Log;Owner.Log=Log;}
 public IBlueMaintenanceNpc? LookupNpc4bb42e(int i){Log.Add("pool"+i);AfterLookup?.Invoke();return Missing?null:Candidate;}
 public IBlueMaintenanceNpc ReadOwnerA8(){Log.Add("owner");return Owner;}
 public int ReadGlobalFrame(){Log.Add("frame");AfterFrame?.Invoke();return Frame;}
 public int Distance4ca0a4(int c,int o){Log.Add($"distance{c},{o}");AfterDistance?.Invoke();return Distance;}
}

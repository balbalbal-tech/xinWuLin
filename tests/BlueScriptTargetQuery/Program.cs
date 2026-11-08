using Jianxia2.SourceComponents;
int checks=0;void C(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
foreach(int count in new[]{-1,0,1,2,3,8})foreach(int index in new[]{-1,0,5})foreach(int bound in new[]{-2,0,10})foreach(bool missing in new[]{false,true}){
 var f=new F{Count=count,Args=[index],Bound=bound,Missing=missing};
 bool lookup=count>0&&(index>0||bound>index),success=lookup&&!missing;
 var before=Enumerable.Range(0,3).Select(f.Owner.Targets1240.Inspect).ToArray();
 C(BlueScriptTargetQuery.Run9de8f2(f)==(success?1:0));
 C(f.Log.Count(x=>x=="lookup")== (lookup?1:0));
 C(f.Log.Contains("bound")== (count>0&&index<=0));
 C(f.Numbers.Count==(success?1:0)&&f.Empty==0);
 C(before.SequenceEqual(Enumerable.Range(0,3).Select(f.Owner.Targets1240.Inspect)));
}
{
 var f=new F();C(BlueScriptTargetQuery.Run9de8f2(f)==1&&f.Numbers.Single()==7);
 C(f.Log.SequenceEqual(new[]{"top","arg1","lookup","number"}));
 f.Count=1;C(BlueScriptTargetChange.Run9de76a(f)==1);f.Numbers.Clear();
 C(BlueScriptTargetQuery.Run9de8f2(f)==1&&f.Empty==1&&f.Numbers.Count==0);
 f.Count=3;f.Args=[5,9,20];C(BlueScriptTargetChange.Run9de76a(f)==1);f.Numbers.Clear();
 C(BlueScriptTargetQuery.Run9de8f2(f)==1&&f.Numbers.Single()==9);
}
foreach(bool empty in new[]{false,true}){
 var f=new F{ThrowPush=true};if(empty)f.Owner.Targets1240.ClearTargets5e20d2();
 var before=Enumerable.Range(0,3).Select(f.Owner.Targets1240.Inspect).ToArray();bool failed=false;
 try{BlueScriptTargetQuery.Run9de8f2(f);}catch(ApplicationException){failed=true;}
 C(failed);C(before.SequenceEqual(Enumerable.Range(0,3).Select(f.Owner.Targets1240.Inspect)));
}
Console.WriteLine($"PASS {checks} checks; original query wrapper with distinct zero-selection stack call; no live VM/Host claim");
sealed class N:IBlueScriptTargetNpc{public BlueTargetPriority Targets1240{get;}=new([new(7,100,10,0),new(8,100,20,0),new(0,0,0,0)]);}
sealed class F:IBlueScriptTargetQueryCalls{
 public int Count=1,Bound=10,Empty;public double[] Args=[5];public bool Missing,ThrowPush;public N Owner=new();
 public List<string> Log=new();public List<double> Numbers=new();
 public int GetTopF84cf7(){Log.Add("top");return Count;}
 public double NumberF8569a(int n){Log.Add("arg"+n);return Args[n-1];}
 public int ReadIndexBound08(){Log.Add("bound");return Bound;}
 public IBlueScriptTargetNpc? LookupNpc4bb42e(int i){Log.Add("lookup");return Missing?null:Owner;}
 public int ReadGlobalFrame()=>180;
 public void PushNumberF85a04(double value){Log.Add("number");if(ThrowPush)throw new ApplicationException();Numbers.Add(value);}
 public void PushEmptyF859b2(){Log.Add("empty");if(ThrowPush)throw new ApplicationException();Empty++;}
}

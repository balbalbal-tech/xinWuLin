using Jianxia2.SourceComponents;
int checks=0;void C(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
foreach(int relation in new[]{int.MinValue,-1,0,1,8,9,16,0x2000,0x20000,0x40000,0x62001})
foreach(int second in new[]{0,8,9})foreach(bool missingProxy in new[]{false,true})foreach(bool missingResolved in new[]{false,true}){
 var f=new F{Relation=relation,Second=second,MissingProxy=missingProxy,MissingResolved=missingResolved};
 bool remap=(relation&0x62001)!=0,notify=remap?!missingProxy&&!missingResolved&&second==8:relation==8;
 BlueHitNotification.Run58ba7e(f,f.Source,f);
 C(f.Notifications==(notify?1:0));C(f.Value2C==(notify?0:99));
 C(f.Relations==(remap&&!missingProxy&&!missingResolved?2:1));
 C(f.Log.Contains("proxy")==remap);
 C(f.Queries[0]==(5,7));if(f.Relations==2)C(f.Queries[1]==(5,9));
 if(notify){C(ReferenceEquals(f.NotifiedSource,f.Source));C(f.Out4==14&&f.Out8==18);}
}
foreach(int v10 in new[]{0,1})foreach(int v8 in new[]{0,1})foreach(bool missing in new[]{false,true}){
 var f=new F{MissingLookup=missing};f.Source.V10=v10;f.Source.V8=v8;
 BlueHitNotification.Run58ba7e(f,f.Source,f);
 C(f.Log.Contains("v8")== (v10==0));C(f.Log.Contains("lookup")== (v10==0&&v8!=0));
 C(f.Notifications==(v10!=0||v8!=0&&!missing?1:0));
}
foreach(int state in new[]{0,5,6})foreach(bool noAi in new[]{false,true}){
 var f=new F{NoAi=noAi};f.Context.State=state;BlueHitNotification.Run58ba7e(f,f.Source,f);
 C(f.Notifications==(!noAi&&state==0?1:0));C(f.Log.Contains("state6")==(!noAi&&state!=5));
}
{
 var f=new F();BlueHitNotification.Run58ba7e(f,null,f);C(f.Log.Count==0);
 f=new F();BlueHitNotification.Run58ba7e(f,f.Source,f);
 C(f.Log.SequenceEqual(new[]{"v10","ai","context","state5","context","state6","index7","context","index5","relation","write2c","ai","method","output8","output4","context","ai","notify"}));
 // Method captured from one object can be invoked with a reread replacement receiver.
 f=new F();var replacement=new A(f);f.AfterMethod=()=>f.Current=replacement;
 BlueHitNotification.Run58ba7e(f,f.Source,f);C(ReferenceEquals(f.NotifiedAi,replacement));
 f=new F{ThrowNotify=true};bool failed=false;try{BlueHitNotification.Run58ba7e(f,f.Source,f);}catch(ApplicationException){failed=true;}
 C(failed&&f.Value2C==0&&f.Out4==14&&f.Out8==18);
}
Console.WriteLine($"PASS {checks} checks; 58ba7e representative relation gate and live current-AI notification; no HP/Host claim");
sealed class N(F f,int index):IBlueHitObject{
 public int V10=1,V8=1,State;public int Virtual10(){f.Log.Add("v10");return V10;}public int Virtual08(){f.Log.Add("v8");return V8;}
 public int ReadIndex178(){f.Log.Add("index178");return 17;}public int Index4d48bc(){f.Log.Add("index"+index);return index;}
 public int StateEquals4d4906(int state){f.Log.Add("state"+state);return State==state?1:0;}
}
sealed class A(F f):IBlueHitAi{
 public BlueHitMethod ReadVirtual08(){f.Log.Add("method");f.AfterMethod?.Invoke();return Notify;}
 void Notify(IBlueHitAi ai,int eventId,IBlueHitObject source,IBlueHitObject context,ref int a,ref int b){
  f.Log.Add("notify");if(eventId!=0||!ReferenceEquals(context,f.Context))throw new Exception();
  f.Notifications++;f.NotifiedSource=source;f.NotifiedAi=ai;a=14;b=18;if(f.ThrowNotify)throw new ApplicationException();
 }
}
sealed class F:IBlueHitHolder,IBlueHitCalls,IBlueHitRepresentative{
 public List<(int,int)> Queries=new();public List<string>Log=new();public N Source,Context,Resolved;public IBlueHitAi Current;public IBlueHitAi? NotifiedAi;public IBlueHitObject? NotifiedSource;
 public bool MissingLookup,MissingProxy,MissingResolved,NoAi,ThrowNotify;public int Relation=8,Second=8,Relations,Value2C=99,Out4=4,Out8=8,Notifications;public Action? AfterMethod;
 public F(){Source=new(this,7);Context=new(this,5);Resolved=new(this,9);Current=new A(this);}
 public IBlueHitAi? ReadCurrentA8(){Log.Add("ai");return NoAi?null:Current;}public IBlueHitObject ReadContextB8(){Log.Add("context");return Context;}
 public void Write2C(int value){Log.Add("write2c");Value2C=value;}public ref int Output4{get{Log.Add("output4");return ref Out4;}}public ref int Output8{get{Log.Add("output8");return ref Out8;}}
 public IBlueHitObject? Lookup4bb42e(int index){Log.Add("lookup");if(index!=17)throw new Exception();return MissingLookup?null:Resolved;}
 public int Relation4c8f0a(int context,int candidate,int zero){Log.Add("relation");Queries.Add((context,candidate));if(context!=5||zero!=0)throw new Exception();return ++Relations==1?Relation:Second;}
 public IBlueHitRepresentative? Representative5ce6fc(IBlueHitObject candidate){Log.Add("proxy");return MissingProxy?null:this;}
 public IBlueHitObject? Resolve4e3452(){Log.Add("resolve");return MissingResolved?null:Resolved;}
}

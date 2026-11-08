using Jianxia2.SourceComponents;
int checks=0;void C(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
foreach(int evt in new[]{-1,0,1,2,3,int.MaxValue})foreach(long token in new long[]{0,2,0x49,-1,long.MinValue})foreach(long adjustment in new long[]{-16,0,24}){
 var f=new F{Token=token,Adjustment=adjustment};int result=BlueAiEvent.RunE08d96(f,evt,f.Source,f.Owner,f);
 bool dispatched=evt is >=0 and <=2&&token!=0;
 C(result==(dispatched?17:0));C(f.Owner.ReadDword(0xf20)==100);
 C(f.Calls==(dispatched?1:0));C(f.MemberOffsets.All(x=>x==(0x20+evt*16)||x==(0x28+evt*16)));
 C(f.Adjustments.Count==(dispatched?((token&1)!=0?2:1):0));
 if(dispatched){C(f.Adjustments.All(x=>x==adjustment));C(ReferenceEquals(f.SeenSource,f.Source)&&ReferenceEquals(f.SeenOwner,f.Owner));C(f.VirtualOffset==((token&1)!=0?unchecked(token-1):null));}
}
foreach(int v8 in new[]{0,1})foreach(int v10 in new[]{0,1})foreach(bool missing in new[]{false,true}){
 var f=new F{Missing=missing};f.Source.V8=v8;f.Source.V10=v10;
 int result=BlueAiEvent.RunE08d96(f,0,f.Source,f.Owner,f);
 C(result==(v8!=0?(missing?0:17):(v10!=0?17:0)));
 C(!f.Source.Trace.Contains("v10")||v8==0);C(f.Owner.Trace.Contains("v8"));
}
{
 var f=new F{Adjustment=-16};f.AfterVtable=()=>f.Adjustment=24;
 C(BlueAiEvent.RunE08d96(f,0,f.Source,f.Owner,f)==17);
 C(f.Adjustments.SequenceEqual(new long[]{-16,24}));
 f=new F{ThrowMember=true};bool failed=false;try{BlueAiEvent.RunE08d96(f,0,f.Source,f.Owner,f);}catch(ApplicationException){failed=true;}
 C(failed&&f.Owner.ReadDword(0xf20)==100);
}
// NEW managed bridge for an observed class3 event0 member {0x49,0}.
// Uses the same real component owner and does not skip e08d96 or e09c58.
{
 var f=new F{Compose=true};var owner=f.Owner;var targets=owner.Targets1240;
 targets.ApplyDamageTail5e15ca(9,100,0,()=>99);
 BlueHitNotification.Run58ba7e(f,f.Source,f);
 C(f.Calls==1&&owner.ReadDword(0xf00)==9&&owner.ReadDword(0xefc)==90);
 C(owner.ReadDword(0xf20)==100&&f.Value2C==0&&f.Output4Value==44&&f.Output8Value==88);
 targets.ClearTargets5e20d2();f.Frame=101;BlueHitNotification.Run58ba7e(f,f.Source,f);
 C(f.Calls==2&&owner.ReadDword(0xf00)==7&&owner.ReadDword(0xefc)==70);
 C(ReferenceEquals(targets,owner.Targets1240)&&f.Output4Value==44&&f.Output8Value==88);
}
// The notification resolver and the event resolver intentionally have opposite priorities.
{
 var f=new F{Compose=true,MapSourceToWinner=true};f.Source.V8=1;
 BlueHitNotification.Run58ba7e(f,f.Source,f);
 C(f.Source.Trace.SequenceEqual(new[]{"v10","v8"}));
 C(ReferenceEquals(f.SeenSource,f.Winner)&&f.Owner.ReadDword(0xf00)==9);
}
Console.WriteLine($"PASS {checks} checks; event resolution/member dispatch and notification -> same-owner target selection; no Host/VM/native pointer claim");
sealed class Actor(int index):IBlueEventActor,IBluePriorityOwner,IBlueAttackNpc{
 public int V8,V10=1;public List<string>Trace=new();readonly Dictionary<int,int> fields=new();
 public BlueTargetPriority Targets1240{get;}=new([new(0,0,0,0),new(0,0,0,0),new(0,0,0,0)]);
 public int Virtual08(){Trace.Add("v8");return V8;}public int Virtual10(){Trace.Add("v10");return V10;}public int ReadIndex178()=>index;
 public int Index4d48bc()=>index;public int StateEquals4d4906(int state)=>0;public void WriteF20(int frame)=>fields[0xf20]=frame;
 public int ReadDword(int offset)=>fields.GetValueOrDefault(offset);public void WriteDword(int offset,int value)=>fields[offset]=value;
 public int Identity4b9eca()=>index*10;
 public int CurrentSkill56d63c()=>throw new NotSupportedException();public int CurrentLevel56d652()=>throw new NotSupportedException();public void Synchronize5c115e(int a,int b)=>throw new NotSupportedException();
 public int Range56d66a()=>throw new NotSupportedException();public int Flag4d4906(int selector)=>throw new NotSupportedException();
 public int Request5aca52(int a,int b,int c,int d,int e,int f,int g,int h)=>throw new NotSupportedException();
}
sealed class F:IBlueEventAi,IBlueEventReceiver,IBlueEventVtable,IBlueEventCalls,IBlueHitHolder,IBlueHitCalls,IBlueHitAi{
 public Actor Source=new(7),Owner=new(5),Winner=new(9);public long Token=0x49,Adjustment;public int Frame=100,Calls,Value2C=99,Output4Value=44,Output8Value=88;
 public bool Missing,ThrowMember,Compose,MapSourceToWinner;public Action? AfterVtable;public List<int>MemberOffsets=new();public List<long>Adjustments=new();public long? VirtualOffset;public IBlueEventActor? SeenSource,SeenOwner;
 public long ReadQword(int offset){MemberOffsets.Add(offset);return offset%16==0?Token:Adjustment;}
 public IBlueEventReceiver AdjustObservedThis(long adjustment){Adjustments.Add(adjustment);return this;}
 public IBlueEventVtable ReadVtable(){AfterVtable?.Invoke();return this;}
 public BlueEventMember ReadMember(long offset){VirtualOffset=offset;return Invoke;}
 public BlueEventMember ResolveDirect(long token)=>Invoke;
 int Invoke(IBlueEventReceiver receiver,IBlueEventActor source,IBlueEventActor owner){Calls++;SeenSource=source;SeenOwner=owner;if(ThrowMember)throw new ApplicationException();return Compose?BlueTargetSelection.RunE09c58((IBluePriorityOwner)owner,(IBlueAttackNpc)source,i=>i==9?Winner:null,()=>Frame):17;}
 public IBlueEventActor? Lookup4bb42e(int index)=>Missing?null:index==7?(MapSourceToWinner?Winner:Source):index==5?Owner:Winner;
 public int ReadGlobalFrame()=>Frame;
 public IBlueHitAi ReadCurrentA8()=>this;public IBlueHitObject ReadContextB8()=>Owner;public void Write2C(int value)=>Value2C=value;
 public ref int Output4=>ref Output4Value;public ref int Output8=>ref Output8Value;
 IBlueHitObject? IBlueHitCalls.Lookup4bb42e(int index)=>Lookup4bb42e(index);
 public int Relation4c8f0a(int a,int b,int zero)=>8;
 public IBlueHitRepresentative? Representative5ce6fc(IBlueHitObject candidate)=>throw new NotSupportedException();
 public BlueHitMethod ReadVirtual08()=>Notify;
 static void Notify(IBlueHitAi receiver,int evt,IBlueHitObject source,IBlueHitObject context,ref int output4,ref int output8){var f=(F)receiver;_=BlueAiEvent.RunE08d96(f,evt,(IBlueEventActor)source,(IBlueEventActor)context,f);}
}

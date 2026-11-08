using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int n=0;void Check(bool v){n++;if(!v)throw new Exception($"check {n}");}
foreach(int row in new[]{int.MinValue,-1,0,1,163,32768,int.MaxValue})foreach(int mode in new[]{int.MinValue,-1,0,1,2,int.MaxValue})foreach(int time in new[]{int.MinValue,-1,0,1,46656000,46656001,int.MaxValue})
{
 byte[] b=EffectViewNotification.BuildReached64c4f2(row,mode,time);
 Check(b.Length==7&&b[0]==0x4d);Check(BinaryPrimitives.ReadUInt16LittleEndian(b.AsSpan(1))==(ushort)(((long)mode*32768+row)&65535));Check(BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(3))==time);
}
foreach(int kind in new[]{-1,0,14,15,16,17})foreach(int time in new[]{int.MinValue,-1,0,46656000,46656001,int.MaxValue})
{
 var table=new ushort[984];table[0]=695;table[1]=695;table[983]=695;var owner=new EffectViewNotification(table);int q=0,s=0;
 owner.NotifyReached70f7a0(695,1,time,_=>{q++;return kind;},()=>-7,(recipient,b)=>{s++;Check(recipient==-7);Check(BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(3))==((kind==15||kind==16||time>46656000)?-1:time));});Check(q==2&&s==2);
}
var observed=new ushort[984];observed[0]=695;var live=new EffectViewNotification(observed);observed[6]=695;int count=0;int recipient=10;
live.NotifyReached70f7a0(695,1,4,_=>0,()=>recipient,(id,b)=>{count++;Check(id==9+count);if(count==1){live[1,0]=695;recipient=11;}});Check(count==2); // callback changes future row, no snapshot
var adapter=new Adapter(live);new EffectPostLoop().ExecuteReached(695,3,20,adapter);Check(adapter.Sends==2&&adapter.Command&&adapter.Rules);
int calls=0;try{live.NotifyReached70f7a0(695,1,3,_=>0,()=>1,(_,_)=>{calls++;throw new ApplicationException();});}catch(ApplicationException){Check(calls==1);}
int none=0;live.NotifyReached70f7a0(-1,0,0,_=>throw new Exception(),()=>throw new Exception(),(_,_)=>none++);Check(none==0);
Console.WriteLine($"PASS {n} checks; real packet construction, observed table and callback only.");
sealed class Adapter(EffectViewNotification owner):IEffectPostLoopCalls
{
 public int Sends;public bool Command,Rules;
 public int QuerySkillFamily5d740e(int skill)=>1;public int ReadGlobalFrame1C()=>10;public object ResolveTarget5ffb94()=>this;
 public void Notify70f7a0(int skill,object target,int mode,int remaining)=>owner.NotifyReached70f7a0(skill,mode,remaining,_=>0,()=>23,(_,b)=>{if(b[0]!=0x4d)throw new Exception();Sends++;});
 public void Dispatch5ab1b0(int a,long b,int c,int d,int e,int f)=>Command=true;
 public void ApplyRules6c278a(int skill,int level)=>Rules=true;
}

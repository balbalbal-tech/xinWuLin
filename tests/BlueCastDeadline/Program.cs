using Jianxia2.SourceComponents;
using System.Numerics;
int checks=0;
void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
int Wrap(BigInteger b)=>unchecked((int)(uint)(b&uint.MaxValue));
int[] values=[int.MinValue,-1234567,-1,0,1,18,int.MaxValue];
foreach(int frame in values)foreach(int duration in values)foreach(int modifier in values)foreach(int rate in values)
foreach(byte adj in new byte[]{0,127,128,255})
{
 var o=new Owner{Skill=0x8001,Level=255,Modifier=modifier};int seen=0;
 BlueCastDeadline.RunReached5beb8d(o,s=>{Check(s==-32767);seen++;return adj;},()=>frame,
  (s,l)=>{Check(s==19&&l==-1);return duration;},()=>rate);
 Check(o.Copied==0x8001&&seen==1);
 Check(o.Deadline==Wrap((BigInteger)frame+((BigInteger)duration+modifier+unchecked((sbyte)adj))*rate));
}
{
 var o=new Owner{Skill=9,Level=1,Modifier=3};
 BlueCastDeadline.RunReached5beb8d(o,null,()=>100,(s,l)=>4,()=>18);
 Check(o.Deadline==226);Check(string.Join(",",o.Trace)=="word1388,write13a2,byte138a,attr110,write13a4");
}
{
 var o=new Owner{Skill=7,Level=1,Modifier=0};o.OnWrite=()=>o.Skill=0xffff;int frame=11,rate=18;
 BlueCastDeadline.RunReached5beb8d(o,s=>{Check(s==-1);o.Level=128;frame=12;return 255;},
 ()=>{o.Trace.Add("frame");return frame;},(s,l)=>{o.Trace.Add("virtual");Check(l==-128);frame=900;o.Modifier=5;return 2;},
 ()=>{o.Trace.Add("rate");return rate=0;});
 Check(o.Copied==7&&o.Deadline==12&&rate==0);
 Check(string.Join(",",o.Trace)=="word1388,write13a2,word1388,frame,byte138a,virtual,attr110,rate,write13a4");
}
{
 var o=new Owner{Skill=22,Deadline=123};
 try{BlueCastDeadline.RunReached5beb8d(o,s=>throw new InvalidOperationException(),()=>0,(s,l)=>0,()=>18);throw new Exception("missing throw");}
 catch(InvalidOperationException){}
 Check(o.Copied==22&&o.Deadline==123);Check(o.Trace.Count==3);
}
Console.WriteLine($"BlueCastDeadline: {checks} checks passed");
sealed class Owner:IBlueCastDeadlineOwner
{
 public ushort Skill,Copied; public byte Level;public int Modifier,Deadline;public Action? OnWrite;public List<string> Trace=new();
 public ushort ReadWord(int p){if(p!=0x1388)throw new Exception();Trace.Add("word1388");return Skill;}
 public byte ReadByte(int p){if(p!=0x138a)throw new Exception();Trace.Add("byte138a");return Level;}
 public int ReadAttribute(int p){if(p!=0x110)throw new Exception();Trace.Add("attr110");return Modifier;}
 public void WriteWord(int p,ushort v){if(p!=0x13a2)throw new Exception();Trace.Add("write13a2");Copied=v;OnWrite?.Invoke();}
 public void WriteDword(int p,int v){if(p!=0x13a4)throw new Exception();Trace.Add("write13a4");Deadline=v;}
}

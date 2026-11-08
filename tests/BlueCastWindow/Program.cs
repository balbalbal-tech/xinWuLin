using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check{checks}");}
int[] limits=[int.MinValue,-1,0,1,int.MaxValue];
foreach(int f in limits)foreach(int d in limits)foreach(int previous in new[]{0,1,511,1023,1024,32767,32768,65535})
foreach(int mode in new[]{0,1,2,3,4})
{
 var o=new Owner{Previous=(ushort)previous,Deadline=d};
 int packed=mode switch{1=>previous&1023,2=>(previous&1023)<<10,3=>(previous&1023)<<20,_=>1};
 bool actual=BlueCastWindow.ContinuesReached6a1ba6(p=>p==0x4c?packed:mode==0?previous:-7,o,()=>f);
 int signed=unchecked((short)previous);
 bool match=mode==0||signed==(packed&1023)||signed==((packed>>10)&1023)||signed==((packed>>20)&1023);
 Check(actual==(packed<=0||(signed>0&&match&&f<=d)));
}
{
 var o=new Owner();int reads=0;
 Check(BlueCastWindow.ContinuesReached6a1ba6(p=>{reads++;return -1;},o,()=>throw new Exception()));Check(reads==1&&o.Trace.Count==0);
}
{
 var o=new Owner{Previous=5,Deadline=10};int count=0;
 bool pass=BlueCastWindow.ContinuesReached6a1ba6(p=>{o.Trace.Add($"def{p:x}");if(p==0x4c)return ++count==1?1:5;return 7;},o,()=>{o.Trace.Add("frame");o.Deadline=11;return 11;});
 Check(pass);Check(string.Join(",",o.Trace)=="def4c,def4c,previous,def8,frame,deadline");
}
foreach(int frame in new[]{100,int.MaxValue-5})
{
 var o=new Owner{Skill=35,Level=1};
 BlueCastDeadline.RunReached5beb8d(o,null,()=>frame,(s,l)=>2,()=>18);
 Check(o.Previous==35&&o.Deadline==unchecked(frame+36));
 foreach(int now in new[]{unchecked(o.Deadline-1),o.Deadline,unchecked(o.Deadline+1)})
 Check(BlueCastWindow.ContinuesReached6a1ba6(p=>p==0x4c?35:99,o,()=>now)==(now<=o.Deadline));
}
Console.WriteLine($"BlueCastWindow: {checks} checks passed");
sealed class Owner:IBlueCastWindowOwner,IBlueCastDeadlineOwner
{
 public ushort Previous,Skill;public byte Level;public int Deadline;public List<string> Trace=new();
 public ushort ReadWord13a2(){Trace.Add("previous");return Previous;}
 public int ReadDword13a4(){Trace.Add("deadline");return Deadline;}
 public ushort ReadWord(int p)=>p==0x1388?Skill:throw new Exception();
 public byte ReadByte(int p)=>p==0x138a?Level:throw new Exception();
 public int ReadAttribute(int p)=>p==0x110?0:throw new Exception();
 public void WriteWord(int p,ushort v){if(p!=0x13a2)throw new Exception();Previous=v;}
 public void WriteDword(int p,int v){if(p!=0x13a4)throw new Exception();Deadline=v;}
}

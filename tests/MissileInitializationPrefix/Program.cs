using Jianxia2.SourceComponents;
using System.Buffers.Binary;
class I:IMissileInitializationInputs {
 public List<string> Log=new();public byte Flags;public object Caster=new();public int FailAt=-1;
 public byte ReadSkillByte(int o){Log.Add("f"+o);if(o==FailAt)throw new InvalidOperationException();return Flags;}
 public int ReadTemplateDword(int o){Log.Add("t"+o);return 256+o;}
 public int Virtual20(int s,int l,object? c){if(l!=7||!ReferenceEquals(c,Caster))throw new Exception();Log.Add("v"+s);return -s;}
}
class Program {
 static int n;static void Check(bool b){n++;if(!b)throw new Exception("check "+n);}
 static MissileCreationSlice Pool(){var b=Enumerable.Range(0,2).Select(_=>new byte[0x120]).ToArray();foreach(var x in b)BinaryPrimitives.WriteInt32LittleEndian(x.AsSpan(0x2c),-1);var p=new MissileCreationSlice(7,new[]{0,1},b);p.BindRegionObservation(0,true);p.CreateFromCoordinateObservation(new(0,2,3,0,0));return p;}
 static int Read(byte[] b,int o)=>BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(o));
 static void Main(){var p=Pool();var i=new I();var before=p.CopyBody(1);p.InitializeReached6a4bb7(1,7,i.Caster,i);var b=p.CopyBody(1);
 for(int j=0;j<3;j++)Check(Read(b,8+4*j)==256+0x24+4*j);for(int j=0;j<3;j++)Check(b[0x14+j]==0x30+4*j);
 Check(i.Log.Count==12);for(int j=0;j<6;j++)Check(i.Log[2*j]=="f"+(0x1d78+j)&&i.Log[2*j+1]=="t"+(0x24+4*j));
 for(int j=0;j<b.Length;j++)if(j<8||j>=0x17)Check(b[j]==before[j]);Check(p.ActiveCount==1&&p.Members(0).SequenceEqual(new[]{1}));
 i=new I{Flags=255};p.InitializeReached6a4bb7(1,7,i.Caster,i);b=p.CopyBody(1);Check(Read(b,8)==-76&&b[0x16]==unchecked((byte)-81));Check(i.Log.All(x=>!x.StartsWith("t")));
 var q=Pool();i=new I{FailAt=0x1d7a};bool fault=false;try{q.InitializeReached6a4bb7(1,7,i.Caster,i);}catch(InvalidOperationException){fault=true;}Check(fault);bool poisoned=false;try{q.CopyBody(1);}catch(InvalidOperationException){poisoned=true;}Check(poisoned);
 Console.WriteLine($"PASS {n} checks; held allocation body prefix, remaining initialization and activation unresolved");}
}

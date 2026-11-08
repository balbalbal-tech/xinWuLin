using Jianxia2.SourceComponents;
using System.Buffers.Binary;
class C:IMissileAllocationCalls {
 public int Value,Reads,Key,Result;public Action? After;public Func<int,int,int,int,int>? Allocate;
 public int ReadManager70(){Reads++;return Value;}public void WriteManager70(int v)=>Value=v;
 public int Allocate6954a6(int w,int x,int y,int k){Key=k;After?.Invoke();return Allocate is null?Result:Allocate(w,x,y,k);}
}
class Program {
 static int n;static void Check(bool b){n++;if(!b)throw new Exception("check "+n);}
 static void Main(){var c=new C{Value=-1,Result=0};int Run(byte f=1)=>MissileAllocationWrapper.Run6b1606(c,7,2,3,f);
 Check(Run()==0&&c.Key==-1&&c.Value==1&&c.Reads==2);
 c=new C{Value=int.MaxValue,Result=-1};Check(Run()==-1&&c.Value==int.MinValue&&c.Reads==3);
 c=new C{Value=7,Result=3};c.After=()=>c.Value=10;Check(Run()==3&&c.Key==7&&c.Value==11);
 c=new C{Value=7};Check(Run(0)==0&&c.Key==0&&c.Value==7&&c.Reads==0);
 var bodies=Enumerable.Range(0,3).Select(_=>new byte[0x120]).ToArray();foreach(var b in bodies){BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(0x2c),-1);BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(0x8c),99);}
 var pool=new MissileCreationSlice(7,new[]{0,1,2},bodies);pool.BindRegionObservation(0,true);int conversions=0;
 c=new C{Value=0,Allocate=(w,x,y,k)=>pool.Allocate6954a6KeyZero(w,x,y,k,(a,b)=>{conversions++;return new(0,a,b,0,0);})};
 Check(Run()==1&&c.Value==1&&pool.ActiveCount==1);Check(pool.Members(0).SequenceEqual(new[]{1}));
 var before=pool.CopyBody(1);pool.ResetReachedE23b26(1);var after=pool.CopyBody(1);Check(BinaryPrimitives.ReadInt32LittleEndian(after.AsSpan(0x8c))==0);
 for(int i=0;i<before.Length;i++)if(i<0x8c||i>=0x90)Check(before[i]==after[i]);
 Check(Run(0)==2&&pool.ActiveCount==2);Check(Run(0)==-1&&conversions==2);
 bool unsupported=false;try{Run();}catch(NotSupportedException){unsupported=true;}Check(unsupported&&c.Value==1);
 Console.WriteLine($"PASS {n} checks; actual finite held pool, explicit coordinate/region observations, no Host");}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using GsAiStaticRecovery.Heading;

static class Program
{
 const ulong Got=0x1e8a8b0, Obj=0x1000, Table=0x2000, Other=0x3000;
 static int cases,checks;
 static void Check(bool x){checks++;if(!x)throw new Exception("check_"+checks);}
 static void Case(Action a){a();cases++;}
 static F Fresh(){var f=new F();var a=JsonSerializer.Deserialize<int[]>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"sin-table.json")))!;for(int i=0;i<a.Length;i++)f.Ints[Table+(ulong)(i*4)]=a[i];return f;}
 static int Run(F f,int x,int y)=>HeadingIntegerControl.Direction516D81(f,0,0,x,y);
 static void Main()
 {
  Case(()=>{var f=Fresh();Check(Run(f,0,0)==-1);Check(f.DistanceCalls==0&&f.Reads.Count==0);});
  Case(()=>{var f=Fresh();f.Distance=0;Check(Run(f,0,10)==-1);Check(f.DistanceCalls==1&&f.Reads.Count==0);});
  Case(()=>{var f=Fresh();f.ThrowDistance=true;try{Run(f,1,1);throw new Exception("missing failure");}catch(InvalidOperationException e)when(e.Message=="required_original_fp"){}Check(f.DistanceCalls==1&&f.Reads.Count==0);});
  foreach(var row in new[]{(0,10,0),(-10,0,16),(0,-10,32),(10,0,48)})
   Case(()=>{var f=Fresh();Check(Run(f,row.Item1,row.Item2)==row.Item3);Check(f.DistanceCalls==1&&f.Args==(0,0,row.Item1,row.Item2));});
  Case(()=>{var f=Fresh();f.Distance=1024;f.Ints[Table]=1010;f.Ints[Table+4]=990;Check(Run(f,-1,1000)==0);Check(f.Reads.Count(a=>a==Got)==5);});
  Case(()=>{var f=Fresh();f.Distance=1024;f.Ints[Table]=1010;f.Ints[Table+4]=990;Check(Run(f,-1,999)==1);Check(Run(f,1,999)==63);});
  Case(()=>{var f=Fresh();int objects=0;f.PointerHook=a=>a==Got?Obj:a==Obj?(++objects==19?Other:Table):throw new Exception("unknown pointer");f.Ints[Other+16*4]=0;Check(Run(f,10,0)==48);Check(objects==19);});
  Case(()=>{var f=Fresh();f.Distance=1;try{Run(f,1,2);throw new Exception("missing failure");}catch(KeyNotFoundException){}Check(f.Reads.Last()==Table-4);Check(f.DistanceCalls==1);});
  Case(()=>{var f=Fresh();f.Distance=-1;try{Run(f,1,2097152);throw new Exception("missing failure");}catch(OverflowException){}Check(f.DistanceCalls==1&&f.Reads.Count==0);});
  Case(()=>{var f=Fresh();Check(Run(f,10,4194304)==48);Check(f.DistanceCalls==1);});
  Case(()=>{Check(HeadingIntegerControl.Scale516EDB(-1,1)==-1);Check(HeadingIntegerControl.Scale516EDB(-1,64)==-1);Check(HeadingIntegerControl.Scale516EDB(int.MaxValue,64)==-1);Check(HeadingIntegerControl.Scale516EDB(48,64)==48);Check(HeadingIntegerControl.Scale516EDB(99,0)==-1);Check(HeadingIntegerControl.Scale516EDB(99,-1)==-1);});
  Check(cases==14&&checks==30);
  Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",cases,checks,scope="ORIGINAL_HEADING_INTEGER_CONTROL_REQUIRED_DISTANCE_NO_HOST"}));
 }
 sealed class F:IHeadingNative
 {
  public readonly Dictionary<ulong,int>Ints=new();public readonly List<ulong>Reads=new();
  public int Distance=10,DistanceCalls=0;public bool ThrowDistance=false;public (int,int,int,int) Args;
  public Func<ulong,ulong>?PointerHook=null;
  public ulong ReadPointer(ulong a){Reads.Add(a);return PointerHook!=null?PointerHook(a):a==Got?Obj:a==Obj?Table:throw new KeyNotFoundException();}
  public int ReadInt32(ulong a){Reads.Add(a);return Ints[a];}
  public int Distance506118(int x,int y,int tx,int ty){DistanceCalls++;Args=(x,y,tx,ty);if(ThrowDistance)throw new InvalidOperationException("required_original_fp");return Distance;}
 }
}

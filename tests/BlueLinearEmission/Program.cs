using Jianxia2.SourceComponents;
class C:IBlueLinearEmissionCalls {
 public int Count=3,Spacing=10,Axis=1,Dx=1024,Dy=0,Result=1,LastDirection;public List<string> Log=new();public List<(int,int,int)> Points=new();public int DirectionReads;public object Token=new();public bool Missing,Fail;
 public object? LookupNpc4bb42e(int i){Log.Add("lookup");return Missing?null:Token;}
 public int Virtual20(int s,int l,object? n){if(s!=63||l!=7||!ReferenceEquals(n,Missing?null:Token))throw new Exception();Log.Add("count");return Count;}
 public int ReadLevelField(int l,int o){Log.Add("field"+o);return o==0x1a0?Spacing:Axis;}
 public int Direction5d787e(int d,int s){LastDirection=d;DirectionReads++;return Dx;}
 public int Direction5d7854(int d,int s){DirectionReads++;return Dy;}
 public int Emit6a4a92(int x,int y,int d,int l,int n,int a,int b,int i){if(a!=8||b!=9)throw new Exception();Points.Add((x,y,i));if(Fail)throw new InvalidOperationException();return Result;}
 public int Emit6a5590(int x,int y,int d,int l,int n){Log.Add("special");Points.Add((x,y,-1));return Result;}
}
class Program {
 static int n;static void Check(bool x){n++;if(!x)throw new Exception("check "+n);}
 static void Main(){var c=new C();void Run(int x=100,int d=0,byte special=0)=>BlueLinearEmission.Run6a3ef4(x,100,d,7,11,8,9,special,c);
 Run();Check(c.Points.SequenceEqual(new[]{(90,100,0),(100,100,1),(110,100,2)}));Check(string.Join(",",c.Log)=="lookup,count,field416,field420");
 c=new C();Run(0);Check(c.Points.Count==0&&c.DirectionReads==6); // negative first point never advances offset
 c=new C{Result=0};Run();Check(c.Points.Count==1&&c.DirectionReads==2);
 c=new C{Result=-1};Run();Check(c.Points.Count==1);
 c=new C{Axis=0};Run(d:60);Check(c.LastDirection==12);c=new C{Axis=0};Run(d:200);Check(c.LastDirection==152); // subtract64 once, not modulo
 c=new C();Run(special:255);Check(c.Points.SequenceEqual(new[]{(68,100,-1),(100,100,-1),(132,100,-1)}));Check(!c.Log.Contains("field416"));
 c=new C{Count=-3,Missing=true};Run();Check(c.DirectionReads==0&&c.Log.Count==4);
 c=new C{Count=1,Dx=int.MaxValue,Spacing=int.MaxValue};Run();Check(c.Points[0].Item1==100);
 c=new C{Fail=true};bool fault=false;try{Run();}catch(InvalidOperationException){fault=true;}Check(fault&&c.Points.Count==1);
 Console.WriteLine($"PASS {n} checks; emission leaf dependencies are explicit fixtures, no live missile claim");}
}

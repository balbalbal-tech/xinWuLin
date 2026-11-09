using Jianxia2.SourceComponents;
class O:IBlueCastOwner {
 public Dictionary<int,int> F=new();public List<string> Log=new();public Queue<int> Denominators=new();
 public int ReadDword(int o){Log.Add($"r{o:x}");return o==0x1398&&Denominators.Count>0?Denominators.Dequeue():F.GetValueOrDefault(o);}
 public byte ReadByte(int o){Log.Add($"b{o:x}");return (byte)F.GetValueOrDefault(o);}
 public void WriteDword(int o,int v){Log.Add($"w{o:x}");F[o]=v;}
 public int ReadAttribute(int a){Log.Add($"a{a:x}");return F.GetValueOrDefault(a);}
}
class C:IBlueCastContinuationCalls {
 public O O;public int Threshold=5,Triggers,Executes;public Action? AfterExecute,AfterRefresh;public int Level;
 public C(O o){O=o;}
 public void Execute69c818(int i,int l,int x,int y,int c,IBlueCastOwner o){if(i!=11||x!=23||y!=24)throw new Exception();Level=l;Executes++;O.Log.Add("execute");AfterExecute?.Invoke();}
 public void Process5bce04(IBlueCastOwner o){O.Log.Add("process");}
 public void Refresh609b7e(IBlueCastOwner o){O.Log.Add("refresh");AfterRefresh?.Invoke();}
 public int Virtual20(int s,int l,IBlueCastOwner o){if(s!=16)throw new Exception();Level=l;O.Log.Add("selector");return Threshold;}
 public void Trigger5b9fb8(IBlueCastOwner o){O.Log.Add("trigger");Triggers++;}
}
class Program {
 static int n;static void Check(bool b){n++;if(!b)throw new Exception("check "+n);}
 static void Main(){var o=new O();var c=new C(o);o.F[12]=11;o.F[0x12f4]=23;o.F[0x12f8]=24;o.F[0x138a]=255;o.F[0x1398]=100;o.F[0x18b0]=5;
 void Run(int t=1)=>BlueCastContinuation.RunReached5beeef(o,t,c);
 Run();Check(c.Level==-1&&c.Triggers==1);Check(string.Join(",",o.Log)=="r18b0,r12f8,r12f4,b138a,rc,execute,r140,a12d,r18b0,b138a,selector,r1398,r1398,r18b0,trigger");
 o.F[0x18b0]=6;Run();Check(c.Triggers==1); // strict equality, not >=
 o.F[0x140]=7;o.F[0x18b0]=0;o.F[0x12d]=1;o.F[0x18c8]=99;c.Threshold=0;o.Log.Clear();Run(17);
 Check(o.F[0x18c8]==0);Check(o.Log.IndexOf("execute")<o.Log.IndexOf("process")&&o.Log.IndexOf("process")<o.Log.IndexOf("refresh"));Check(c.Triggers==2);
 c.AfterExecute=()=>{o.F[0x140]=8;o.F[0x18b0]=4;};o.Log.Clear();Run(17);Check(!o.Log.Contains("process")&&!o.Log.Contains("refresh"));
 c.AfterExecute=null;o.F[0x18b0]=0;c.AfterRefresh=()=>o.F[0x138a]=128;Run();Check(c.Level==-128);
 c.AfterRefresh=null;o.F[0x1398]=0;Run();Check(c.Triggers==4);
 o.F[0x18b0]=7;c.Threshold=7;o.Denominators.Enqueue(1);o.Denominators.Enqueue(100);Run();Check(c.Triggers==5);
 c.Threshold=int.MaxValue;o.F[0x1398]=100;o.F[0x18b0]=-1;Run();Check(c.Triggers==6); // wrap multiply -100 /100
 o.Denominators.Enqueue(1);o.Denominators.Enqueue(0);bool fault=false;try{Run();}catch(DivideByZeroException){fault=true;}Check(fault&&c.Triggers==6);
 Console.WriteLine($"PASS {n} checks; required effect callbacks are fixtures, not live damage execution");}
}

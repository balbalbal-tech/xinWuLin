using Jianxia2.SourceComponents;
class O:IBlueCastSuccessorOwner {
 public Dictionary<int,int> F=new();public List<string> Log=new();
 public int ReadDword(int o){Log.Add($"r{o:x}");return F.GetValueOrDefault(o);}public byte ReadByte(int o){Log.Add($"b{o:x}");return (byte)F.GetValueOrDefault(o);}
 public int ReadAttribute(int a)=>throw new Exception();
 public void WriteDword(int o,int v){Log.Add($"d{o:x}");F[o]=v;}public void WriteWord(int o,ushort v){Log.Add($"w{o:x}");F[o]=v;}public void WriteByte(int o,byte v){Log.Add($"z{o:x}");F[o]=v;}
}
class C:IBlueCastSuccessorCalls {
 public O O;public int Next=696,Mode,PositionMode,Consumed;public bool Fail;public C(O o){O=o;}
 public int Virtual10(int s){O.Log.Add("v"+s);return s switch{19=>Next,20=>Mode,21=>PositionMode,_=>throw new Exception()};}
 public (int,int) Position5ffc8a(IBlueCastSuccessorOwner o){O.Log.Add("position");return(10,20);}
 public void Consume5b880c(IBlueCastSuccessorOwner o){O.Log.Add("consume");Consumed++;O.F[0x18b0]=int.MinValue;if(Fail)throw new InvalidOperationException();}
}
class Program {
 static int n;static void Check(bool x){n++;if(!x)throw new Exception("check "+n);}
 static void Main(){var o=new O();var c=new C(o);o.F[0x138a]=255;o.F[0x1440]=128;o.F[0x1441]=255;
 void Run()=>BlueCastSuccessor.RunReached5bedae(o,c);
 Run();Check(o.F[0x12fc]==unchecked((-1<<16)+696));Check(o.F[0x1300]==65408);Check(o.F[0x18b0]==int.MaxValue);
 Check(string.Join(",",o.Log)=="v19,v20,v21,position,d12f4,d12f8,b138a,d12fc,b1440,b1441,d1300,consume,r18b0,d18b0");
 c.PositionMode=1;c.Mode=1;o.Log.Clear();Run();Check(!o.Log.Contains("position")&&c.Consumed==2);
 foreach(int mode in new[]{-1,2,int.MaxValue}){c.Mode=mode;o.Log.Clear();Run();Check(string.Join(",",o.Log)=="v19,v20,w1388,z138a");}
 foreach(int next in new[]{0,-1}){c.Next=next;o.Log.Clear();Run();Check(string.Join(",",o.Log)=="v19,w1388,z138a");}
 c.Next=65536;c.Mode=0;c.Fail=true;o.F[0x138a]=128;o.Log.Clear();bool fault=false;try{Run();}catch(InvalidOperationException){fault=true;}Check(fault&&!o.Log.Contains("r18b0"));Check(o.F[0x12fc]==unchecked((-128<<16)+65536));
 Console.WriteLine($"PASS {n} checks; reached successor tail, required consumer is an explicit fixture");}
}

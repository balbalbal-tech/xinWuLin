using Jianxia2.SourceComponents;
class O:IDamageRawSource {
 public int Hp=100,Modifier,Maximum;public List<string> Log=new();public int Reads;
 public int ReadAttribute(int i){Log.Add("r"+i);if(i==1){Reads++;return Maximum;}return i==2?Hp:Modifier;}
 public void Write60abe0(int i,int v,int m){if(i!=2)throw new Exception();Log.Add($"w{i}:{v}:{m}");Hp=m==0?v:unchecked(Hp+v);}
 public bool Contains4f3858(int a,int b)=>throw new Exception();public int Read4f3770(int a,int b)=>throw new Exception();
}
class Program {
 static int n;static void Check(bool b){n++;if(!b)throw new Exception("check "+n);}
 static void Main(){var o=new O();int cost=20;
 int Selector(int s,int l,IDamageRawSource owner){Check(s==0x23&&l==7&&ReferenceEquals(owner,o));o.Log.Add("selector");return cost;}
 int Run(int prior=1)=>BluePeriodicHpCost.ProduceAndConsumeWithoutAssociatedObject(o,7,Selector,prior);
 o.Modifier=50;Check(Run()==1&&o.Hp==70);Check(string.Join(",",o.Log)=="selector,r1,r1,r53,r2,w2:-30:1");
 o.Log.Clear();cost=0;Check(Run()==1&&o.Log.Count==3);cost=-5;o.Log.Clear();Check(Run(0)==0&&o.Log.Count==3);
 cost=20;o.Modifier=-100;o.Log.Clear();Check(Run()==1&&!o.Log.Contains("r2"));
 o.Modifier=-200;Check(Run()==1&&o.Hp==70);o.Modifier=0;o.Hp=1;Check(Run()==0&&o.Hp==1);
 o.Maximum=int.MaxValue;o.Hp=100;o.Modifier=int.MaxValue;cost=2; // wrap modifier*2=-2; /100 truncates0
 Check(Run()==1&&o.Hp==98);Check(o.Reads==14);
 Console.WriteLine($"PASS {n} checks; explicit captured-null association domain, no live-object claim");}
}

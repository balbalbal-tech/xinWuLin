using Jianxia2.SourceComponents;
class O:IDamageRawSource {
 public int Hp,Mana;public List<string> Log=new();public Action<int>? AfterWrite;
 public int ReadAttribute(int id){Log.Add($"r{id}");return id==2?Hp:Mana;}
 public void Write60abe0(int id,int v,int mode){Log.Add($"w{id}:{v}:{mode}");if(id==2)Hp=mode==0?v:unchecked(Hp+v);else Mana=mode==0?v:unchecked(Mana+v);AfterWrite?.Invoke(id);}
 public bool Contains4f3858(int o,int k)=>throw new Exception();public int Read4f3770(int o,int k)=>throw new Exception();
}
class Program {
 static int n;static void Check(bool b){n++;if(!b)throw new Exception("check "+n);}
 static void Main(){var o=new O{Hp=10,Mana=20};
 int Run(int h=10,bool associated=true,int m=20,int result=1)=>BluePeriodicResources.ConsumeAtCostGateWithoutConversion(o,h,associated,m,result);
 Check(Run()==1&&o.Hp==0&&o.Mana==0);Check(string.Join(",",o.Log)=="r2,w2:-10:1,r15,w15:-20:1");
 o.Log.Clear();o.Hp=2;o.Mana=3;Check(Run()==0&&o.Hp==1&&o.Mana==0);Check(string.Join(",",o.Log)=="r2,w2:1:0,r15,w15:0:0");
 o.Hp=2;o.Mana=30;Check(Run()==0&&o.Mana==10); // HP failure does not skip mana
 o.Hp=30;o.Mana=2;Check(Run()==0&&o.Hp==20);
 o.Log.Clear();Check(Run(0,true,-1,0)==0&&o.Log.Count==0);
 o.Log.Clear();Check(Run(-1,false,20,7)==7&&o.Log.Count==0);
 o.Hp=20;o.Mana=0;o.AfterWrite=id=>{if(id==2)o.Mana=99;};Check(Run()==1&&o.Mana==79); // read after HP writer
 o.AfterWrite=id=>{if(id==2)throw new InvalidOperationException();};o.Hp=20;o.Mana=20;o.Log.Clear();bool fault=false;try{Run();}catch(InvalidOperationException){fault=true;}Check(fault&&o.Hp==10&&o.Mana==20&&!o.Log.Contains("r15"));
 o.AfterWrite=null;o.Hp=int.MaxValue;o.Mana=int.MaxValue;Check(Run(int.MaxValue,true,int.MaxValue)==1&&o.Hp==0&&o.Mana==0);
 o.Hp=10;o.Mana=20;o.Log.Clear();Check(BluePeriodicResources.ConsumeReached69f1db(o,-5,true,2,1)==1&&o.Hp==15&&o.Mana==18);
 Check(string.Join(",",o.Log)=="r2,w2:5:1,r15,w15:-2:1");
 o.Log.Clear();Check(BluePeriodicResources.ConsumeReached69f1db(o,0,false,0,1)==1&&o.Log.SequenceEqual(new[]{"r2","w2:0:1"}));
 Console.WriteLine($"PASS {n} checks; reached processed-cost mutation only, no full skill-cost or Host claim");}
}

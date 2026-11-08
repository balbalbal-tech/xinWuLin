using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
int Run(O o,int h=100,int m=5,int prior=1,bool associated=true)=>BlueAssociatedPeriodicCost.ConvertConsumeAndFinishReached69f059(o,h,associated,m,prior);
{
 var o=new O();Check(Run(o)==1&&o.Hp==909&&o.Mana==0);Check(o.Log.SequenceEqual(new[]{"r15","r180","r179","r485","r2","w2:-91:1","r15","w15:-100:1"}));
}
// Upper cap uses captured current mana; later mana read sees HP writer's callback mutation.
{
 var o=new O{AfterWrite=id=>{}};o.AfterWrite=id=>{if(id==2)o.Mana=200;};Check(Run(o)==1&&o.Mana==100);
}
{
 var o=new O{Mana=5};Check(Run(o)==1&&o.Hp==900&&o.Mana==0);Check(!o.Log.Contains("r180"));
 o=new O{Hp=3,Mana=5};Check(Run(o)==0&&o.Hp==1&&o.Mana==0);
 o=new O();Check(Run(o,0)==1&&o.Hp==1000&&o.Mana==95&&o.Log.SequenceEqual(new[]{"r15","w15:-5:1"}));
 o=new O();Check(Run(o,-1,5,0,false)==0&&o.Log.Count==0);
 o=new O();Check(Run(o,100,5,0,false)==0&&o.Hp==900&&o.Mana==100&&!o.Log.Contains("r15"));
}
foreach(int b3 in new[]{-1,0,1,10,100,214748364,214748365,1073741824,int.MaxValue})foreach(int b4 in new[]{-1,0,1,100,16777217,int.MaxValue})foreach(int reduction in new[]{-100,int.MinValue,0,33,99,100,101,int.MaxValue})foreach(int hp in new[]{1,100,int.MaxValue}){
 var o=new O{B3=b3,B4=b4,Reduction=reduction,Hp=int.MaxValue,Mana=int.MaxValue};
 int hc=hp,mc=5;
 if(b3>0&&b4>0){
  double d=reduction/-100.0+1.0;float factor=(float)d;if(factor<0)factor=0;
  float product=(float)b4*factor;long scaled=product>=2147483648.0||product< -2147483648.0?int.MinValue:(long)Math.Truncate(product);
  int den=unchecked(b3*10);Check(den!=0&&(den&1)==0);
  int transfer=unchecked(hc*(int)scaled)/den;int available=int.MaxValue-5;if(transfer>available)transfer=available;
  mc=unchecked(mc+transfer);hc=unchecked(hc-unchecked(transfer*b3)/10);
 }
 int expectedHp=unchecked(int.MaxValue-hc);int expectedMana=mc>0?unchecked(int.MaxValue-mc):int.MaxValue;
 Check(Run(o,hp)==1&&o.Hp==expectedHp&&o.Mana==expectedMana);
 Check(o.Log.Contains("r485")== (b3>0&&b4>0));
}
// Faults retain partial HP writes and never retry or roll back.
{
 var o=new O();o.AfterWrite=id=>{if(id==2)throw new ApplicationException();};bool raised=false;
 try{Run(o);}catch(ApplicationException){raised=true;}Check(raised&&o.Hp==909&&o.Mana==100&&o.Log.Count(x=>x=="r15")==1);
}
Console.WriteLine($"PASS {checks} checks; reached periodic conversion+resource tail, no entry/Host claim");
sealed class O:IDamageRawSource{
 public int Hp=1000,Mana=100,B3=1,B4=100,Reduction=0;public List<string> Log=new();public Action<int>? AfterWrite;
 public int ReadAttribute(int id){Log.Add("r"+id);return id switch{2=>Hp,15=>Mana,0xb3=>B3,0xb4=>B4,0x1e5=>Reduction,_=>throw new Exception()};}
 public void Write60abe0(int id,int v,int mode){Log.Add($"w{id}:{v}:{mode}");if(id==2)Hp=mode==0?v:unchecked(Hp+v);else if(id==15)Mana=mode==0?v:unchecked(Mana+v);else throw new Exception();AfterWrite?.Invoke(id);}
 public bool Contains4f3858(int o,int k)=>throw new Exception();public int Read4f3770(int o,int k)=>throw new Exception();
}

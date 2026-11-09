using Jianxia2.SourceComponents;
using System.Numerics;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
int W(BigInteger x){var u=(x%((BigInteger)1<<32)+((BigInteger)1<<32))%((BigInteger)1<<32);return u>int.MaxValue?(int)(u-((BigInteger)1<<32)):(int)u;}
foreach(int basis in new[]{int.MinValue,int.MaxValue,-100,0,1,2000,40000})
foreach(int pct in new[]{1,50,100,200,int.MaxValue})
foreach(int defense in new[]{int.MinValue,-1,0,20,int.MaxValue})
foreach(int kind in new[]{0,5})foreach(int sel in new[]{0,1})
{
 var s=new Actor(new(){[0x13a]=pct});var t=new Actor(new(){[0x1b]=defense,[0x1a]=defense});s.Kind=t.Kind=kind;
 var r=DamageSplitDefense.RunReached5c8e24(basis,sel,s,t)!;
 int p=W((BigInteger)pct*basis)/100,a=sel==0?W((BigInteger)basis-p):p,b=sel==0?p:W((BigInteger)basis-p);
 int d=W((BigInteger)defense*100)/100;
 int da=kind==5?Math.Max(0,Math.Min(d,W((BigInteger)a*85)/100)):Math.Min(Math.Max(0,d),a);
 int db=kind==5?Math.Max(0,Math.Min(d,W((BigInteger)b*85)/100)):Math.Min(Math.Max(0,d),b);
 Check(r==new DamageSplitResult(a,b,da,db,W((BigInteger)a-da+b-db)));
 Check(s.Trace.SequenceEqual(new[]{"a13a","a13a","q","q","ad1","ad1"}.Concat(kind==5?new[]{"kind"}:Array.Empty<string>())));
}
var src=new Actor(new(){[0x13a]=50,[0x1d6]=5,[0x1d7]=7,[0xd1]=10}){Query=1,Level=85};
var dst=new Actor(new(){[0x1b]=100,[0x1a]=200,[0x9e]=10,[0x9d]=20}){Query=1,Level=80};
var got=DamageSplitDefense.RunReached5c8e24(2000,0,src,dst)!;
Check(got==new DamageSplitResult(1000,1000,136,264,1600));
Check(src.Trace.Count(x=>x=="q")==2&&src.Trace.Count(x=>x=="level")==3);
Check(DamageSplitDefense.RunReached5c8e24(2000,2,src,dst)==null);
var zero=new Actor(new(){[0x13a]=0});Check(DamageSplitDefense.RunReached5c8e24(2000,0,zero,dst)==null&&zero.Trace.Count==1);
var changing=new Actor(new(){[0x13a]=1}) { Override=id=>id==0x13a?200:0 };
changing.First13A=1;
var changed=DamageSplitDefense.RunReached5c8e24(100,0,changing,new Actor(new()))!;
Check(changed.Part24C==-100&&changed.Part248==200&&changed.Defense244==-100&&changed.Local270==200);
Console.WriteLine($"PASS {checks}; finite split subtotal only, no terminal/HP bypass");
sealed class Actor(Dictionary<int,int> values):IDamageSplitActor
{
 public Func<int,int>? Override; public int? First13A; public int Kind,Query;public short Level;public List<string>Trace=new();
 public int Attribute(int id){Trace.Add($"a{id:x}");if(id==0x13a&&First13A is int v){First13A=null;return v;}return Override is null?values.GetValueOrDefault(id):Override(id);}
 public int Query4b9eee(){Trace.Add("q");return Query;}
 public short LevelD6(){Trace.Add("level");return Level;}
 public int Kind15C(){Trace.Add("kind");return Kind;}
}

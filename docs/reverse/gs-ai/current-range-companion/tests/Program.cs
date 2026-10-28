using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using GsAiStaticRecovery;
using GsAiStaticRecovery.CurrentRange;
int checks=0,ops=0;var rows=new List<object>();var getterRows=new List<object>();
void Eq<T>(T actual,T expected,string why){checks++;if(!EqualityComparer<T>.Default.Equals(actual,expected))throw new Exception($"{why}: {actual}!={expected}");}
string Hash(List<string> trace)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join('\n',trace)))).ToLowerInvariant();
var specs=new[]{
 new Spec("lookup-null-no-guards",0){SkillNull=true},
 new Spec("f00-zero-no-efc-read",0){F00=0},
 new Spec("f00-negative-no-efc-read",0){F00=-1},
 new Spec("efc-zero-no-attribute",0){Efc=0},
 new Spec("efc-negative-is-nonzero",5){Efc=-1},
 new Spec("zero-attribute-raw-negative-unclamped",-1){Raw=-1},
 new Spec("zero-attribute-intmin-unclamped",int.MinValue){Raw=int.MinValue},
 new Spec("zero-attribute-intmax-unclamped",int.MaxValue){Raw=int.MaxValue},
 new Spec("nonzero-attribute-same-negative-clamped",0){AttrFirst=1,Raw=-1},
 new Spec("nonzero-attribute-no-modifier-negative-clamped",0){AttrFirst=1,Raw=int.MinValue},
 new Spec("normal-percent50",150){AttrFirst=1,AttrLow=50,Raw=100},
 new Spec("signed-div100-truncates",102){AttrFirst=1,AttrLow=1,Raw=101},
 new Spec("small-truncation-not-rounding",99){AttrFirst=1,AttrLow=1,Raw=99},
 new Spec("negative-product-final-clamp",0){AttrFirst=1,AttrLow=1,Raw=-99},
 new Spec("negative-raw-wraps-to-positive-before-clamp",2){AttrFirst=1,AttrLow=100,Raw=int.MinValue+1},
 new Spec("positive-raw-wraps-negative-before-clamp",0){AttrFirst=1,AttrLow=100,Raw=int.MaxValue},
 new Spec("intmax-factor101-wrap-stays-positive",21474835){AttrFirst=1,AttrLow=1,Raw=int.MaxValue},
 new Spec("low65535-not-signed-short",656){AttrFirst=1,AttrLow=-1,Raw=1},
 new Spec("low65535-negative-result-clamp",0){AttrFirst=1,AttrLow=-1,Raw=-1},
 new Spec("zero-raw-stays-zero",0){AttrFirst=1,AttrLow=-1,Raw=0},
 new Spec("lowzero-no-scaling",int.MaxValue){AttrFirst=1,Raw=int.MaxValue},
 new Spec("high-id-match-applies",150){AttrFirst=1,AttrHigh=2<<16,AttrLow=50,FreshId=2,Raw=100},
 new Spec("high-id-mismatch-skips",100){AttrFirst=1,AttrHigh=2<<16,AttrLow=50,FreshId=3,Raw=100},
 new Spec("fresh-id-not-initial-lookup-id",150){InitialId=3,AttrFirst=1,AttrHigh=2<<16,AttrLow=50,FreshId=2,Raw=100},
 new Spec("initial-id-match-but-fresh-id-changed",100){InitialId=2,AttrFirst=1,AttrHigh=2<<16,AttrLow=50,FreshId=3,Raw=100},
 new Spec("high65535-not-signed-minus1",100){AttrFirst=1,AttrHigh=-1,AttrLow=50,FreshId=-1,Raw=100},
 new Spec("high32768-does-not-match-signed-id",100){AttrFirst=1,AttrHigh=int.MinValue,AttrLow=50,FreshId=short.MinValue,Raw=100},
 new Spec("high32767-matches-signed-id",150){AttrFirst=1,AttrHigh=0x7fff0000,AttrLow=50,FreshId=short.MaxValue,Raw=100},
 new Spec("high-nonzero-read-id-even-lowzero",100){AttrFirst=1,AttrHigh=2<<16,FreshId=2,Raw=100},
 new Spec("high-mismatch-lowzero-still-id-read",100){AttrFirst=1,AttrHigh=2<<16,FreshId=3,Raw=100},
 new Spec("initial-negative-attribute-is-nonzero",150){AttrFirst=int.MinValue,AttrLow=50,Raw=100},
 new Spec("high-and-low-from-different-observations",150){AttrFirst=-1,AttrHigh=2<<16,AttrLow=unchecked((int)0xabcd0032),FreshId=2,Raw=100},
 new Spec("first-attribute-nonzero-later-both-zero",5){AttrFirst=1},
 new Spec("level-captured-before-id-and-fresh-after-slot",5){InitialId=short.MinValue,InitialLevel=sbyte.MinValue,FreshLevel=sbyte.MaxValue},
 new Spec("modified-path-fresh-negative-level",150){InitialId=7,InitialLevel=127,FreshLevel=-128,AttrFirst=1,AttrLow=50,Raw=100},
};
foreach(var c in specs)
{
 var s=new Script();var actor=new Actor(s);s.Bind("actor",actor);Build(s,c);
 int result=new CurrentRangeCore(new Roots(s),new Memory(s)).Range56D66A(actor);
 Eq(result,c.Expected,c.Name+" result");Eq(s.Remaining,0,c.Name+" exact steps consumed");ops+=s.Trace.Count;
 rows.Add(new{name=c.Name,expected=result,operations=s.Trace.Count,traceSha256=Hash(s.Trace),trace=s.Trace,domain="valid-storage-with-scripted-native-lookup-and-virtual-results"});
}
foreach(short id in new short[]{short.MinValue,-1,0,1,short.MaxValue})foreach(sbyte level in new sbyte[]{sbyte.MinValue,-1,0,1,sbyte.MaxValue})
{
 var s=new Script();var actor=new Actor(s);s.E("A.R16+1390",id);s.E("A.R8+1392",level);
 Eq(CurrentRangeCore.Id56D63C(actor),(int)id,"signed current ID getter");Eq(CurrentRangeCore.Level56D652(actor),(int)level,"signed current level getter");Eq(s.Remaining,0,"standalone getter reads only chosen fields");ops+=s.Trace.Count;
 getterRows.Add(new{id,level,operations=s.Trace.Count,traceSha256=Hash(s.Trace),trace=s.Trace});
}
// Exact original magic divide100 vs /100, separate from the compiled core.
int MagicDiv100(int value){long product=(long)value*0x51eb851f;int high=(int)(product>>32);return (high>>5)-(value>>31);}
int divisionChecks=0,modifierChecks=0;
int[] edges={int.MinValue,int.MinValue+1,-10001,-10000,-9999,-101,-100,-99,-1,0,1,99,100,101,9999,10000,10001,int.MaxValue-1,int.MaxValue};
foreach(int x in edges){Eq(MagicDiv100(x),x/100,"source signed divide100 edge");divisionChecks++;}
int WrappedProductOracle(int x,int low)
{BigInteger b=((BigInteger)x*(low+100))&uint.MaxValue;uint u=(uint)b;int signed=unchecked((int)u);return signed/100;}
foreach(int x in edges)foreach(int low in new[]{0,1,50,100,32767,32768,65535})
{Eq(RecoveredEffectDispatchLeaves.ApplyMatchedModifier(x,0,low),WrappedProductOracle(x,low),"exact reused scalar wrap32 before /100");modifierChecks++;}
uint state=0x8c49f012;
for(int i=0;i<256;i++)
{
 state=unchecked(state*1664525+1013904223);int x=unchecked((int)state);
 Eq(MagicDiv100(x),x/100,"bounded sample divide100; not original RNG");divisionChecks++;
 int low=(int)(state&65535);Eq(RecoveredEffectDispatchLeaves.ApplyMatchedModifier(x,0,low),WrappedProductOracle(x,low),"bounded sample reused modifier");modifierChecks++;
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",rangeScenarios=rows.Count,getterScenarios=getterRows.Count,checks,strictBoundaryOperations=ops,pureArithmetic=new{divisionChecks,modifierChecks,generator="self-written bounded test LCG seed8c49f012, not GS RNG"},cases=rows,getterCases=getterRows,originalExecuted=false,originalEmulated=false,unknownNativeCalleesScripted=true,actualRangeUnitsOrSkillExecutionAsserted=false,productionAdapterProvided=false},new JsonSerializerOptions{WriteIndented=true}));
void Build(Script s,Spec c)
{
 s.E("A.R8+1392",c.InitialLevel);s.E("A.R16+1390",c.InitialId);s.E("Root.Skill",new Manager(s));
 var skill=new Skill(s);s.Bind("skill",skill);s.E($"Lookup({c.InitialId},{c.InitialLevel},0,-1)",c.SkillNull?null:skill);
 if(c.SkillNull)return;
 s.E("A.R32+f00",c.F00);if(c.F00<=0)return;
 s.E("A.R32+efc",c.Efc);if(c.Efc==0)return;
 s.E("A.R32+778",c.AttrFirst);
 var table=new VTable();s.Bind("table",table);s.E("Skill.VTable",table);s.E("VTable.Slot20",new Virtual(s));
 s.E("A.R8+1392",c.FreshLevel);s.E($"Virtual(3,{c.FreshLevel},actor)",c.Raw);
 if(c.AttrFirst==0)return;
 s.E("A.R32+778",c.AttrHigh);s.E("A.R32+778",c.AttrLow);
 if((unchecked((uint)c.AttrHigh)>>16)!=0)s.E("A.R16+1390",c.FreshId);
}
sealed record Spec(string Name,int Expected)
{
 public bool SkillNull;public int F00=1,Efc=1,AttrFirst,AttrHigh,AttrLow,Raw=5;
 public short InitialId=-2,FreshId=2;public sbyte InitialLevel=-3,FreshLevel=-4;
}

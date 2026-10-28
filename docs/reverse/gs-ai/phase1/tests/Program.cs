using System.Text.Json;
using GsAiStaticRecovery;
int checks=0;
void Eq<T>(T a,T b,string label) {checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{label}: {a} != {b}");}
int Wrap(long n)=>unchecked((int)n);
int AbsOracle(int n)=>n<0?Wrap(-(long)n):n;
int Div3InstructionOracle(int n) {long p=(long)n*0x55555556;int edx=unchecked((int)(p>>32));return unchecked(edx-(n>>31));}
Eq(RecoveredAiScalarLeaves.IsScheduleDue(11,10,1),false,"strict schedule equality");
Eq(RecoveredAiScalarLeaves.IsScheduleDue(12,10,1),true,"strict schedule next");
Eq(RecoveredAiScalarLeaves.IsScheduleDue(0,uint.MaxValue,0),true,"unsigned clock wrap");
Eq(RecoveredAiScalarLeaves.AbsWrap(int.MinValue),int.MinValue,"abs int min");
Eq(RecoveredAiScalarLeaves.StandOff(100),66,"range100");
Eq(RecoveredAiScalarLeaves.StandOff(int.MaxValue),40,"multiply before divide");
Eq(RecoveredAiScalarLeaves.ReachesApproachPointBoundary(0,0,82,82,100),false,"rectangle equality");
Eq(RecoveredAiScalarLeaves.ReachesApproachPointBoundary(0,0,83,0,100),true,"rectangle next");
Eq(RecoveredAiScalarLeaves.EscapeAxis(10,10),-190,"equal uses negative200");
Eq(RecoveredAiScalarLeaves.EscapeAxis(10,9),211,"away positive");
Eq(RecoveredAiScalarLeaves.EscapeAxis(10,11),-191,"away negative");
Eq(RecoveredAiScalarLeaves.RestoresBaseline(100,280,10),false,"restore equality");
Eq(RecoveredAiScalarLeaves.RestoresBaseline(100,281,10),true,"restore next");
Eq(RecoveredAiScalarLeaves.RestoresBaseline(0,1000,10),false,"nonpositive timer");
Eq(RecoveredAiScalarLeaves.ReplacesCandidate(0,0,3,4,8,7),false,"candidate equality tie");
Eq(RecoveredAiScalarLeaves.ReplacesCandidate(0,0,3,4,7,8),false,"vision equality");
Eq(RecoveredAiScalarLeaves.ReplacesCandidate(0,0,3,4,8,8),true,"candidate lower");
Eq(RecoveredAiScalarLeaves.SameRegionAxisDelta(0,0,0,1),-1,"same-region fractional floor");
Eq(RecoveredAiScalarLeaves.WorldAxis(0,0,0)-RecoveredAiScalarLeaves.WorldAxis(0,0,1),0,"position-first differs");
uint s=0x31415926;int Next(){s=unchecked(s*1664525+1013904223);return unchecked((int)s);}
for(int i=0;i<12000;i++) {
 int a=Next(),b=Next(),x=Next(),y=Next(),r=Next(),c=Next();
 int doubled=Wrap((long)r*2),q=Div3InstructionOracle(doubled),st=q<=39?40:q;
 Eq(RecoveredAiScalarLeaves.StandOff(r),st,"native imul high division");
 Eq(RecoveredAiScalarLeaves.AbsWrap(a),AbsOracle(a),"abs wrap oracle");
 int v=Wrap((long)a*2-b),expected=Wrap((long)v+(v>a?200:-200));
 Eq(RecoveredAiScalarLeaves.EscapeAxis(a,b),expected,"escape modulo oracle");
 int dx=AbsOracle(Wrap((long)a-x)),dy=AbsOracle(Wrap((long)b-y)),limit=Wrap((long)st+16);
 Eq(RecoveredAiScalarLeaves.ReachesApproachPointBoundary(a,b,x,y,r),dx>limit||dy>limit,"approach oracle");
 Eq(RecoveredAiScalarLeaves.RestoresBaseline(a,b,c),a>0 && Wrap((long)b-a)>Wrap((long)c*18),"restore wrap oracle");
 uint first=unchecked((uint)a),stamp=unchecked((uint)b),interval=unchecked((uint)c);
 Eq(RecoveredAiScalarLeaves.IsScheduleDue(first,stamp,interval),((ulong)first+0x100000000UL-stamp)%0x100000000UL>interval,"unsigned schedule oracle");
 Eq(RecoveredAiScalarLeaves.WorldAxis(a,b,c),Wrap((long)a+Wrap((long)b*32)+(c>>10)),"world-axis oracle");
 Eq(RecoveredAiScalarLeaves.SameRegionAxisDelta(a,b,x,y),Wrap((long)Wrap((long)Wrap((long)a-b)*32)+(Wrap((long)x-y)>>10)),"difference-first oracle");
 Eq(RecoveredAiScalarLeaves.SquaredDistanceBits(a,b),Wrap((long)Wrap((long)a*a)+Wrap((long)b*b)),"squares wrap oracle");
 int d=Wrap((long)dx+dy);
 Eq(RecoveredAiScalarLeaves.ReplacesCandidate(a,b,x,y,r,c),d<r&&d<c,"candidate oracle");
}
Console.WriteLine(JsonSerializer.Serialize(new {status="PASS",checks,generatedVectors=12000,originalBinaryExecuted=false,hostOrEngineRun=false,productionBound=false,scope="pure recovered arithmetic leaves only"}));

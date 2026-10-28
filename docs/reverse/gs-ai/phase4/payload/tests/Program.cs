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
// Phase2: exhaustive signed-byte leaves, not native execution or emulation.
for(int ci=-128;ci<=127;ci++) for(int hi=-128;hi<=127;hi++) {
 sbyte c=(sbyte)ci,h=(sbyte)hi;
 int? offset=RecoveredCommandLeaves.AppendByteOffset(c,h,out var next);
 int? want=ci>4?null: (ci+hi - ((ci+hi)/5)*5)*24;
 Eq(offset,want,"append signed remainder");
 Eq(next,ci>4?c:unchecked((sbyte)(ci+1)),"append count");
 Eq(RecoveredCommandLeaves.PeekByteOffset(c,h),ci>0?(int?)(hi*24):null,"peek signed count");
}
for(int hi=-128;hi<=127;hi++) {
 int wrapped=hi==127?-128:hi+1;
 Eq(RecoveredCommandLeaves.AdvanceHead((sbyte)hi),(sbyte)(wrapped-(wrapped/5)*5),"head wrap before mod");
}
Eq(RecoveredCommandLeaves.EncodeActualSkill(701,2,0),0x202bdu,"native701/2 encoding");
Eq(RecoveredCommandLeaves.EncodeActualSkill(-1,-1,255),uint.MaxValue,"storage-width truncation");
uint[] from={701u,701u,0u,0u},to={0u,(11971u<<16)|2u,0u,0u};
Eq(RecoveredCommandLeaves.FirstAttributeConversion(701,from,to),((int,int)?)(11971,2),"runtime attribute conversion hypothetical only");
to[0]=(42u<<16)|3u;
Eq(RecoveredCommandLeaves.FirstAttributeConversion(701,from,to),((int,int)?)(42,3),"first conversion wins");
from[0]=701u<<16;
Eq(RecoveredCommandLeaves.FirstAttributeConversion(701,from,to),((int,int)?)(42,3),"either half source matches");
Eq(RecoveredCommandLeaves.FirstAttributeConversion(702,from,to),((int,int)?)null,"no inferred bridge");
for(int cmd=0;cmd<256;cmd++) {
 byte[] packet=Enumerable.Repeat((byte)0xa5,40).ToArray();
 int len=RecoveredCommandLeaves.FillCommandPacketKnownBytes(packet,0x78563412,(byte)cmd,-1,314,0x202bd,123,456);
 Eq(len,cmd is 3 or 25?31:23,"packet length");Eq(packet[0],(byte)0x26,"packet opcode");
 Eq(packet[22],(byte)0xa5,"unspecified byte preserved");Eq(packet[len],(byte)0xa5,"no write outside sent packet");
 Eq(System.Buffers.Binary.BinaryPrimitives.ReadInt32LittleEndian(packet.AsSpan(18)),0x202bd,"no skill ID remap in encoder");
}
// Runtime continuation: generated scalar vectors, not native execution.
Eq(RecoveredSkillScalarLeaves.FinalizeDelay(1),1,"delay one unchanged");
Eq(RecoveredSkillScalarLeaves.FinalizeDelay(2),1,"delay two decremented");
Eq(RecoveredSkillScalarLeaves.FinalizeDelay(int.MinValue),int.MinValue,"negative delay not clamped");
for(int i=0;i<12000;i++) {
 int origin=Next(),spacing=Next(),index=Next(),trig=Next();
 int mult=Wrap((long)Wrap((long)spacing*index)*trig);
 int shifted=(int)Math.Floor(mult/1024.0);
 Eq(RecoveredSkillScalarLeaves.FormationAxis(origin,spacing,index,trig),Wrap((long)origin+shifted),"formation arithmetic shift oracle");
 int d=Next();Eq(RecoveredSkillScalarLeaves.FinalizeDelay(d),d>1?d-1:d,"strict delay adjustment");
}
byte[] missilePacket=Enumerable.Repeat((byte)0xa5,22).ToArray();
RecoveredSkillScalarLeaves.FillMisslePacketFields(missilePacket,1,2,701,-1,315,123,456);
Eq(missilePacket[0],(byte)0x2b,"missle opcode");
Eq(System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(missilePacket.AsSpan(3)),(ushort)701,"no missle skill remap");
Eq(System.Buffers.Binary.BinaryPrimitives.ReadInt32LittleEndian(missilePacket.AsSpan(5)),-1,"missle signed coordinate");
Eq(missilePacket[21],(byte)0xa5,"missle packet boundary");
// Template-name hash vectors are source arithmetic tests, not observed IDs.
Eq(RecoveredTemplateKey.HashNameBytes(Array.Empty<byte>()),0u,"empty native hash");
Eq(RecoveredTemplateKey.HashNameBytes(new byte[]{0,65}),0u,"leading null hash");
Eq(RecoveredTemplateKey.HashNameBytes(Convert.FromHexString("c1c9b9faccbdd7d3")),0x0caf9eb1u,"conditional probe name bytes");
Eq(RecoveredTemplateKey.HashNameBytes(Convert.FromHexString("baa3b6abc7e0")),0x89274685u,"conditional eagle name bytes");
Eq(RecoveredTemplateKey.HashNameBytes(Convert.FromHexString("b0cdcdbcc2b3")),0x97d2b6adu,"conditional batulu name bytes");
Eq(RecoveredTemplateKey.HashNameBytes(Convert.FromHexString("c1c9b9fab2b6d3a5cab9d5df")),0x68898235u,"conditional captor name bytes");
for(int i=0;i<12000;i++) {
 int n=(int)(unchecked((uint)Next())%63)+1;byte[] bytes=new byte[n];
 for(int j=0;j<n;j++)bytes[j]=unchecked((byte)Next());
 bool fold=(i&1)==0;long h=0;int pos=0;
 foreach(var raw in bytes) {
  if(raw==0)break;
  int b=fold&&raw>=65&&raw<=90?raw+32:raw;
  int signed=b<128?b:b-256;
  long sum=((h+(long)signed*++pos)%4294967296L+4294967296L)%4294967296L;
  h=((-(sum%2147483659L)*17)%4294967296L+4294967296L)%4294967296L;
 }
 uint want=bytes[0]==0?0u:(uint)h^0x12345678u;
 Eq(RecoveredTemplateKey.HashNameBytes(bytes,fold),want,"signed-byte hash modulo oracle");
}
// Phase3: independent signed IMUL-high division oracle; original GS never run.
int Div100InstructionOracle(int n) {
 long product=(long)n*0x51eb851f;int high=unchecked((int)(product>>32));
 return unchecked((high>>5)-(n>>31));
}
Eq(RecoveredHitFeedbackLeaves.ChooseIndex(new[]{7,8,9},new[]{0,-1,0},new short[]{0,0,0}),0,"nonpositive scores have no winner");
Eq(RecoveredHitFeedbackLeaves.ChooseIndex(new[]{7,8,9},new[]{3,3,2},new short[]{0,0,0}),7,"strict earliest tie");
Eq(RecoveredHitFeedbackLeaves.ChooseIndex(new[]{0,-1,9},new[]{1000,1000,2},new short[]{0,0,0}),9,"nonpositive index ignored");
Eq(RecoveredHitFeedbackLeaves.CandidateScore(100,short.MinValue),-32668,"signed modifier");
Eq(RecoveredHitFeedbackLeaves.CandidateScore(int.MaxValue,0),-1,"wrapped product before division");
Eq(RecoveredHitFeedbackLeaves.UpdateCounter(42,42,7),7,"equal frame no increment");
Eq(RecoveredHitFeedbackLeaves.UpdateCounter(43,42,int.MaxValue),int.MinValue,"counter wraps");
for(int i=0;i<12000;i++) {
 int[] indexes={Next(),Next(),Next()},values={Next(),Next(),Next()};
 short[] mods={unchecked((short)Next()),unchecked((short)Next()),unchecked((short)Next())};
 int winner=0,best=0;
 for(int j=0;j<3;j++) {
  int product=Wrap((long)values[j]*(mods[j]+100));
  int score=Div100InstructionOracle(product);
  Eq(RecoveredHitFeedbackLeaves.CandidateScore(values[j],mods[j]),score,"three-slot IMUL-high oracle");
  if(indexes[j]>0&&score>best){winner=indexes[j];best=score;}
 }
 Eq(RecoveredHitFeedbackLeaves.ChooseIndex(indexes,values,mods),winner,"three-slot selection oracle");
 int stamp=Next(),threshold=Next(),old=Next();
 Eq(RecoveredHitFeedbackLeaves.UpdateCounter(stamp,threshold,old),stamp>threshold?Wrap((long)old+1):old,"feedback counter oracle");
}
int[] ledgerIds={0,0,0},ledgerValues={0,0,0},ledgerStamps={0,0,0};short[] ledgerMods={11,22,33};
Eq(RecoveredHitFeedbackLeaves.RecordTail(ledgerIds,ledgerValues,ledgerStamps,ledgerMods,10,100,999,50),true,"new slot accepted");
Eq(ledgerIds[2],10,"last empty slot");Eq(ledgerMods[2],(short)33,"new slot preserves stale modifier");
Eq(RecoveredHitFeedbackLeaves.RecordTail(ledgerIds,ledgerValues,ledgerStamps,ledgerMods,10,200,50000,51),true,"existing slot accepted");
Eq(ledgerValues[2],300,"existing amount accumulates");Eq(ledgerMods[2],unchecked((short)50000),"modifier compared before WORD narrowing");
Eq(ledgerStamps[2],51,"existing stamp refreshed");
RecoveredHitFeedbackLeaves.RecordTail(ledgerIds,ledgerValues,ledgerStamps,ledgerMods,11,10,0,52);
RecoveredHitFeedbackLeaves.RecordTail(ledgerIds,ledgerValues,ledgerStamps,ledgerMods,12,10,0,52);
Eq(RecoveredHitFeedbackLeaves.RecordTail(ledgerIds,ledgerValues,ledgerStamps,ledgerMods,13,int.MaxValue,0,53),false,"full table refuses replacement");
Eq(ledgerIds[0],12,"full table untouched");
Eq(RecoveredHitFeedbackLeaves.Expired(300,30),false,"expiry strict270");
Eq(RecoveredHitFeedbackLeaves.Expired(301,30),true,"expiry271");
Eq(RecoveredHitFeedbackLeaves.Expired(int.MinValue,int.MaxValue),false,"expiry signed wrapped subtraction");
Eq(RecoveredAttributeLeaves.PrefixWrite(int.MaxValue,1,true),int.MaxValue,"positive saturation");
Eq(RecoveredAttributeLeaves.PrefixWrite(int.MinValue,-1,true),int.MinValue,"negative saturation");
Eq(RecoveredAttributeLeaves.PrefixWrite(10,-10,true),0,"prefix reaches zero before native callbacks");
Eq(RecoveredAttributeLeaves.WhenDoSkillRawRequest(10001,100,0),1000,"large life divide first");
Eq(RecoveredAttributeLeaves.WhenDoSkillRawRequest(10000,100,0),1000,"boundary multiply first");
for(int i=0;i<12000;i++) {
 int old=Next(),delta=Next(),raw=Next();bool add=(i&1)!=0;
 long sum=(long)old+delta;
 int saturating=sum>int.MaxValue?int.MaxValue:sum<int.MinValue?int.MinValue:(int)sum;
 Eq(RecoveredAttributeLeaves.PrefixWrite(old,delta,add),add?saturating:delta,"wide saturation oracle");
 int part=old>10000?Wrap((long)(old/1000)*delta):Wrap((long)old*delta)/1000;
 Eq(RecoveredAttributeLeaves.WhenDoSkillRawRequest(old,delta,raw),Wrap((long)part+raw),"ordered divide/multiply oracle");
}
Eq(RecoveredHitFeedbackLeaves.CleanupClockPhase(180),true,"cleanup180");
Eq(RecoveredHitFeedbackLeaves.CleanupClockPhase(270),false,"expiration threshold is not cleanup cadence");
Eq(RecoveredHitFeedbackLeaves.CleanupClockPhase(-180),true,"signed negative multiple");
for(int i=0;i<12000;i++) {
 int frame=Next();long product=(long)frame*unchecked((int)0xb60b60b7);
 int high=unchecked((int)(product>>32));
 int quotient=unchecked((unchecked(high+frame)>>7)-(frame>>31));
 int remainder=unchecked(frame-quotient*180);
 Eq(RecoveredHitFeedbackLeaves.CleanupClockPhase(frame),remainder==0,"signed divide180 instruction oracle");
}
// Phase6: test our scalar translations only; no native RNG or binary execution.
uint zeroBoundState=123;
Eq(RecoveredEffectDispatchLeaves.StepLcg(ref zeroBoundState,0),0u,"zero bound result");
Eq(zeroBoundState,123u,"zero bound does not advance LCG");
Eq(RecoveredEffectDispatchLeaves.RejectBeforeEffects(1,701,9),true,"style gate hypothetical inputs");
Eq(RecoveredEffectDispatchLeaves.RejectBeforeEffects(1,366,9),false,"skill366 exception");
Eq(RecoveredEffectDispatchLeaves.RejectBeforeEffects(1,701,0),false,"associated row style0 does not trigger this gate");
Eq(RecoveredEffectDispatchLeaves.SampleRange(10,5,4),9,"range upper excluded");
Eq(RecoveredEffectDispatchLeaves.SampleRange(5,10,4),14,"reversed endpoints not reordered");
Eq(RecoveredEffectDispatchLeaves.Midpoint(int.MaxValue,int.MaxValue),-1,"midpoint wraps before divide");
for(int style=-2;style<35;style++) {
 bool expected=new[]{0,1,2,3,4,5,6,7,9,11,16,18}.Contains(style);
 Eq(RecoveredEffectDispatchLeaves.StampBothActors(style),expected,"style bitmask explicit set");
}
for(int i=0;i<12000;i++) {
 uint seed=unchecked((uint)Next()),state=seed,bound=unchecked((uint)Next());
 ulong oracle=((ulong)seed*3877UL+29573UL)%4294967296UL;
 uint want=bound==0?0u:(uint)(oracle%bound);
 Eq(RecoveredEffectDispatchLeaves.StepLcg(ref state,bound),want,"unsigned LCG modulo oracle");
 Eq(state,bound==0?seed:(uint)oracle,"LCG state wrap oracle");
 int hi=Next(),lo=Next(),rv=Next()&int.MaxValue;
 long div=Wrap((long)hi-lo);
 int sampled=hi==lo?lo:Wrap(rv%div+(long)lo);
 Eq(RecoveredEffectDispatchLeaves.SampleRange(hi,lo,rv),sampled,"signed remainder no endpoint sorting");
 int sum=Wrap((long)hi+lo);
 Eq(RecoveredEffectDispatchLeaves.Midpoint(hi,lo),sum/2,"midpoint wrap oracle");
 Eq(RecoveredEffectDispatchLeaves.PackedUpper(hi),hi/65536-(hi<0&&(hi&65535)!=0?1:0),"packed signed high half");
 Eq(RecoveredEffectDispatchLeaves.PackedLower(hi),unchecked((ushort)hi),"packed unsigned low half");
 int threshold=Next();state=seed;
 Eq(RecoveredEffectDispatchLeaves.PercentCheck(ref state,threshold),(int)(oracle%100)<threshold,"signed percentage compare");
}
// Phase7: native X-prefix ONLY, not the unknown adjustment or final damage.
Eq(RecoveredEffectDispatchLeaves.PreModifierXContribution(100,int.MaxValue),-1,"factor100 is not an overflow-safe identity");
Eq(RecoveredEffectDispatchLeaves.PreModifierXContribution(100,42),42,"hypothetical normal-range X prefix");
for(int i=0;i<12000;i++) {
 int factor=Next(),sample=Next();
 Eq(RecoveredEffectDispatchLeaves.PreModifierXContribution(factor,sample),
    Div100InstructionOracle(Wrap((long)factor*sample)),"X prefix IMUL-high oracle");
}
Eq(RecoveredEffectDispatchLeaves.ApplyMatchedModifier(100,3,25),128,"matched modifier ordered arithmetic");
Eq(RecoveredEffectDispatchLeaves.ApplyMatchedModifier(int.MaxValue,0,0),-1,"modifier zero percent still wraps product");
for(int i=0;i<12000;i++) {
 int value=Next(),flat=Next(),percent=Next();
 int product=Wrap((long)value*Wrap((long)percent+100));
 Eq(RecoveredEffectDispatchLeaves.ApplyMatchedModifier(value,flat,percent),
    Wrap((long)flat+Div100InstructionOracle(product)),"matched modifier IMUL-high oracle");
}
// Phase8: constructor/configuration scalar projections, never native AI execution.
int[] tableSlots={-1,1,5,6,4,3,7,10,22};
for(int ai=short.MinValue;ai<=short.MaxValue;ai++) {
 int expected=ai>=0&&ai<9?tableSlots[ai]:-1;
 Eq(RecoveredAiCategoryLeaves.TemplateRegistry(-1,0,(short)ai),expected,"template signed WORD switch");
}
for(int kind=-5;kind<=30;kind++) for(int ai=-2;ai<=10;ai++) {
 Eq(RecoveredAiCategoryLeaves.TemplateRegistry(0,kind,(short)ai),-2,"1840 bypass leaves assignment untouched");
 int expected=kind>=0&&kind<=4?(ai>=0&&ai<9?tableSlots[ai]:-1):kind==6?0:-1;
 Eq(RecoveredAiCategoryLeaves.TemplateRegistry(-1,kind,(short)ai),expected,"kind switch excludes null from registry0");
}
Eq(RecoveredAiCategoryLeaves.FirstTargetPolicyExemption(0x41,0),true,"Active1 image exception");
Eq(RecoveredAiCategoryLeaves.FirstTargetPolicyExemption(0x49,0),false,"Active2 and Passive not exception");
Eq(RecoveredAiCategoryLeaves.FirstTargetPolicyExemption(0x41,1),false,"nonzero member adjustor");
Eq(RecoveredAiCategoryLeaves.WanderPoint(100,200,512,0,511),(-156,455),"square lower and upperexclusive axes");
Eq(RecoveredAiCategoryLeaves.WanderPoint(100,200,0,uint.MaxValue,42),(100,200),"zero width consumes no required draw");
Eq(RecoveredAiCategoryLeaves.WanderPoint(0,0,-3,0,0),(2,2),"signed SAR differs from divide2");
Eq(RecoveredAiCategoryLeaves.AreaRequestsAnchor(96,96),false,"area equality does not request anchor");
Eq(RecoveredAiCategoryLeaves.AreaRequestsAnchor(97,96),true,"area greater requests anchor but native returns0");
Eq(RecoveredAiCategoryLeaves.DisengageCounterMatures(9,5),true,"counter exact equality");
Eq(RecoveredAiCategoryLeaves.DisengageCounterMatures(10,5),false,"counter past equality does not mature");
for(int i=0;i<12000;i++) {
 int x=Next(),y=Next(),width=Next(),draw=Next(),counter=Next(),config=Next();
 uint dx=unchecked((uint)Next()),dy=unchecked((uint)Next());
 var want=width==0?(x,y):(Wrap((long)x-(width>>1)+dx),Wrap((long)y-(width>>1)+dy));
 Eq(RecoveredAiCategoryLeaves.WanderPoint(x,y,width,dx,dy),want,"square offset wrap oracle");
 Eq(RecoveredAiCategoryLeaves.WanderGate(draw),(unchecked((uint)draw)%16)==0,"libc sample low bits");
 Eq(RecoveredAiCategoryLeaves.AnchorWanderGate(draw,width),(unchecked((uint)draw)%16)==0&&width>0,"anchor width gate");
 Eq(RecoveredAiCategoryLeaves.DisengageCounterMatures(counter,config),Wrap((long)counter+1)==Wrap((long)config*2),"counter wrap equality oracle");
 int divInput=x>200000?x:Wrap((long)x*config);
 int div=unchecked((int)(((long)divInput*0x68db8bad)>>32));div=unchecked((div>>12)-(divInput>>31));
 int recovery=x>200000?Wrap((long)div*config):div;
 Eq(RecoveredAiCategoryLeaves.DisengageRecoveryIncrement(x,config),recovery,"recovery IMUL-high divisor10000 oracle");
}
// Phase9: isolated scalar projections, not original Lua/GS execution.
uint ScriptHashOracle(byte[] bytes) {
    uint h=0;
    for(int i=0;i<bytes.Length && bytes[i]!=0;i++) {
        int c=bytes[i]<128?bytes[i]:bytes[i]-256;
        if(c>=65&&c<=90)c+=32; else if(c==47)c=92;
        uint sum=unchecked((uint)((long)h+(long)c*(i+1)));
        ulong reduced=(ulong)sum%0x8000000bUL;
        h=unchecked((uint)(-(long)(17UL*reduced)));
    }
    return h^0x12345678U;
}
Eq(RecoveredScriptAiLeaves.ScriptPathHash(Array.Empty<byte>()),0x12345678U,"empty path hash is XOR constant");
Eq(RecoveredScriptAiLeaves.ScriptPathHash(System.Text.Encoding.ASCII.GetBytes("/SCRIPT/AI/A.LUA")),RecoveredScriptAiLeaves.ScriptPathHash(System.Text.Encoding.ASCII.GetBytes("\\script\\ai\\a.lua")),"ASCII/slash normalization only");
Eq(RecoveredScriptAiLeaves.PushWrapperReachesLookup(-1,10),true,"preserve negative index odd AND");
Eq(RecoveredScriptAiLeaves.PushWrapperReachesLookup(100,10),true,"preserve high positive index odd AND");
Eq(RecoveredScriptAiLeaves.QueueCanPush(9),true,"tenth queue entry allowed");
Eq(RecoveredScriptAiLeaves.QueueCanPush(10),false,"eleventh queue entry dropped");
Eq(RecoveredScriptAiLeaves.SmaiNearPoint(0,0,int.MinValue,0),true,"wrapped abs MIN remains negative");
for(int n=-2;n<=5;n++)for(int registry=-2;registry<=26;registry++)for(int kind=-2;kind<=18;kind++) {
    var got=RecoveredScriptAiLeaves.ChangeNpcArguments(n,17,registry,kind);
    if(n<1||n>3) Eq(got.HasValue,false,"argument count rejects");
    else Eq(got!.Value,(17,n>=2&&registry>=0&&registry<=23?registry:1,n==3&&kind>=0&&kind<=15?kind:1),"script registry/kind defaults");
}
for(int i=0;i<12000;i++) {
    byte[] sample=new byte[(i%67)+1]; for(int j=0;j<sample.Length;j++)sample[j]=unchecked((byte)Next());
    Eq(RecoveredScriptAiLeaves.ScriptPathHash(sample),ScriptHashOracle(sample),"signed-byte path hash modulo oracle");
    int x=Next(),y=Next(),a=Next(),b=Next();
    Eq(RecoveredScriptAiLeaves.SmaiNearPoint(x,y,a,b),Wrap((long)AbsOracle(Wrap((long)x-a))+AbsOracle(Wrap((long)y-b)))<=96,"SMAI wrap proximity");
}
// Patrol rotates BEFORE pop. Model consequences only, with queue operation success assumed.
for(int count=1;count<=10;count++) {
    var queue=new List<int>(Enumerable.Range(0,count));
    if(RecoveredScriptAiLeaves.QueueCanPush((ulong)queue.Count))queue.Add(queue[0]);
    queue.RemoveAt(0);
    Eq(queue.Count,count==10?9:count,"patrol full-queue requeue drop occurs before pop");
    Eq(queue[0],count==1?0:1,"patrol next head");
}
Console.WriteLine(JsonSerializer.Serialize(new {status="PASS",checks,generatedArithmeticVectors=12000,signedByteQueueVectors=65536,packetCommands=256,originalBinaryExecuted=false,hostOrEngineRun=false,productionBound=false,scope="pure recovered arithmetic/queue/packet/form/delay/hash/three-candidate feedback/attribute-prefix/effect-dispatch/injected-RNG/category/wander/script-hash/SMAI scalar leaves only; hypothetical conversion is NOT data proof"}));

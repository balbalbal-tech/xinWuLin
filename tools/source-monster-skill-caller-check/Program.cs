using Jianxia2.BusinessHost;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using P=Jianxia2.BusinessHost.SourceMonsterSkillCallerPolicy;
using K=Jianxia2.BusinessHost.SourceMonsterCallerDecisionKind;
int checks=0;void C(bool ok,string label){checks++;if(!ok)throw new Exception(label);}
byte[] raw=File.ReadAllBytes(args[0]);C(Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant()=="500bf4019dc2dc8783d72b8ea2cbe0d3cf8c72684e020284eda6ebdd942353be","catalog byte pin");
using var document=JsonDocument.Parse(raw);var root=document.RootElement;var source=root.GetProperty("source");
C(source.GetProperty("sha256").GetString()=="6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5","original source declared pin");
int rows=0,normalizedChanges=0,minusOne=0,rangeBlank=0,validBlank=0,maxBlank=0;var normalizedExamples=new List<object>();var digest=new StringBuilder();
foreach(var row in root.GetProperty("skills").EnumerateArray())
{
 int id=row.GetProperty("sourceSkillId").GetInt32();var cells=row.GetProperty("cells");var view=SourceMonsterSkillCallerConfiguration.Read(id)!;
 C(view is not null&&!view.RuntimeEnabled&&!view.EffectiveRangeAvailable,"read-only view");
 C(view!.SourceLine==row.GetProperty("sourceLine").GetInt32()&&view.RawRowSha256==row.GetProperty("rawRowSha256").GetString()&&view.Name==row.GetProperty("name").GetString(),"master row identity");
 C(view.MasterSource.GetProperty("sha256").GetString()==source.GetProperty("sha256").GetString()&&view.RawLevelScript==cells[46].GetString(),"master source/script retained");
 foreach(var field in view.Fields)
 {
  string text=cells[field.ColumnIndex].GetString()!;int? expected=text.Length==0?(field.ColumnIndex==2?null:0):int.Parse(text,CultureInfo.InvariantCulture);
  C(field.RawValue==text&&field.Header==root.GetProperty("columns")[field.ColumnIndex].GetString()&&field.CanonicalInteger==expected,"exact source fields/seeds");
 }
 int parsed=int.Parse(cells[7].GetString()!,CultureInfo.InvariantCulture);int adjusted=parsed==-1?0:parsed;int expectedType=adjusted-Div100(adjusted)*100;
 C(view.NativeBaseTypeSelector4==expectedType&&view.NativeBaseTypeQuotient==Div100(adjusted),"native type normalization");
 if(parsed!=expectedType){normalizedChanges++;normalizedExamples.Add(new{id,line=view.SourceLine,rawType=parsed,selector4=expectedType,quotient=view.NativeBaseTypeQuotient});}
 if(parsed==-1)minusOne++;if(cells[39].GetString()=="")rangeBlank++;if(cells[38].GetString()=="")validBlank++;if(cells[2].GetString()=="")maxBlank++;
 digest.Append(FormattableString.Invariant($"{id}:{view.SourceLine}:{parsed}:{expectedType}:{view.ValidObjectSeed.CanonicalInteger}:{view.UseRangeSeed.CanonicalInteger}\n"));
 bool immutable=false;try{((IList<SourceMonsterCallerTableField>)view.Fields)[0]=view.Fields[1];}catch(NotSupportedException){immutable=true;}C(immutable,"fields snapshot immutable");rows++;
}
C(rows==2895&&normalizedChanges==20&&minusOne==18&&rangeBlank==265&&validBlank==77&&maxBlank==5,"pinned catalog counts");
C(SourceMonsterSkillCallerConfiguration.Read(0)is null&&SourceMonsterSkillCallerConfiguration.Read(-1)is null&&SourceMonsterSkillCallerConfiguration.Read(3034)is null,"missing master not invented");
foreach(var (s,v) in new (string,int?)[]{("",0),("0",0),("1",1),("-1",-1),("2147483647",int.MaxValue),("-2147483648",int.MinValue),("2147483648",null),("-2147483649",null),("01",null),("+1",null),("-0",null),(" 1",null),("1junk",null),("１",null),("1\0",null)})C(SourceMonsterSkillCallerConfiguration.ReadCanonicalSeed(s)==v,"bounded seed domain");
int Div100(int x){long p=(long)x*0x51eb851f;int high=unchecked((int)(p>>32));return (high>>5)-(x>>31);}
int Wrap(long n)=>unchecked((int)n);
int[] edges=[int.MinValue,int.MinValue+1,-10001,-10000,-101,-100,-99,-1,0,1,99,100,101,10000,10001,int.MaxValue];
foreach(int a in edges)foreach(int b in edges)foreach(int m in edges)
{
 int clock=Wrap((long)a*31+17),prior=Wrap((long)b*7-13);int elapsed=Wrap((long)clock-prior);int product=Wrap((long)b*m);int threshold=Wrap((long)a+Div100(product));
 var d=P.EvaluateLocalInterval(true,true,clock,prior,a,b,m);C(d.Value==elapsed&&d.SecondaryValue==threshold,"interval exact wrapped arithmetic");C(d.Kind==(elapsed>threshold?K.MemberResolutionBoundary:K.LocalGateFalse),"interval strict signed gate");C(!d.RuntimeEnabled&&!d.InvocationOrAdmissionEstablished,"no live capability");
}
C(P.EvaluateLocalInterval(true,true,100,0,100,100,0).Kind==K.LocalGateFalse,"interval equality fails");
C(P.EvaluateLocalInterval(true,true,101,0,100,100,0).Kind==K.MemberResolutionBoundary,"interval strict success");
C(P.EvaluateLocalInterval(true,true,2,0,0,100,100).SecondaryValue==100,"separate f18 reads retained");
C(P.EvaluateLocalInterval(null,null,null,null,null,null,null).Kind==K.Unavailable&&P.EvaluateLocalInterval(false,null,null,null,null,null,null).Kind==K.NotEntered,"upstream unknown or not entered");
C(P.EvaluateLocalInterval(true,false,null,null,null,null,null).Kind==K.LocalGateFalse,"zero member short circuit");
for(int missing=0;missing<5;missing++){int?[] x=[1,0,1,1,0];x[missing]=null;C(P.EvaluateLocalInterval(true,true,x[0],x[1],x[2],x[3],x[4]).Kind==K.Unavailable,"interval missing input");}
C(P.InspectPostSelector(null,1).Kind==K.Unavailable&&P.InspectPostSelector(0x4000,null).Kind==K.BossOverrideBoundary,"boss branch before ID gate");
C(P.InspectPostSelector(0,0).NativeReturn==0&&P.InspectPostSelector(0,-1).NativeReturn==0&&P.InspectPostSelector(0,1).Kind==K.CurrentSkillComparisonBoundary,"positive output gate only");
C(P.InspectCurrentSkillComparison(701,2,702,null).Kind==K.CurrentSkillSetterBoundary,"ID mismatch does not need current level");
C(P.InspectCurrentSkillComparison(701,2,701,null).Kind==K.Unavailable&&P.InspectCurrentSkillComparison(701,2,701,2).Kind==K.RangeObservationBoundary,"current signed pair");
C(P.InspectCurrentSkillComparison(701,255,701,-1).Kind==K.CurrentSkillSetterBoundary,"BYTE signed level not selected integer");
C(P.InspectCurrentSkillComparison(0,1,null,null).NativeReturn==0,"zero ID no state repair");
int rangeVectors=0;
foreach(int basis in edges)foreach(int hi in new[]{0,1,32767,32768,65535})foreach(int lo in new[]{0,1,99,100,65535})foreach(short id in new short[]{-32768,-1,0,1,32767})
{
 int highRead=Wrap((long)hi*65536+5),lowRead=Wrap(123L*65536+lo);int value=basis;
 if((hi==0||hi==id)&&lo>0)value=Div100(Wrap((long)basis*(lo+100)));if(value<0)value=0;
 var d=P.EvaluateRangeReturn(false,1,1,1,basis,highRead,lowRead,id);
 C(d.Kind==K.ComputedValue&&d.Value==value,"range exact split-read scaling");rangeVectors++;
}
C(P.EvaluateRangeReturn(false,1,1,0,-5,null,null,null).Value==-5,"zero modifier branch does not clamp negative");
C(P.EvaluateRangeReturn(false,1,1,1,-5,0,0,null).Value==0,"nonzero modifier branch clamps even without scaling");
C(P.EvaluateRangeReturn(false,1,1,1,100,0,50,null).Value==150,"separate attribute words plus highzero short circuit");
C(P.EvaluateRangeReturn(false,1,1,1,100,unchecked((int)0xffff0000),50,-1).Value==100,"unsigned high word not signed ID");
C(P.EvaluateRangeReturn(true,null,null,null,null,null,null,null).Value==0,"null current lookup short circuit");
C(P.EvaluateRangeReturn(false,0,null,null,null,null,null,null).Value==0&&P.EvaluateRangeReturn(false,1,0,null,null,null,null,null).Value==0,"range target gates");
C(P.EvaluateRangeReturn(false,1,1,0,null,null,null,null).Kind==K.Unavailable,"master UseRange not substituted for actor ledger");
C(P.EvaluateRangeReturn(false,1,1,1,100,65536,1,null).Kind==K.Unavailable,"required current ID unknown");
C(P.EvaluateRangeReturn(false,1,1,1,100,65536,0,null).Kind==K.Unavailable,"current ID read required before low-zero check");
C(P.InspectDistance(100,100).NativeReturn==0&&P.InspectDistance(99,100).Kind==K.SkillLookupBoundary&&P.InspectDistance(-1,0).Kind==K.SkillLookupBoundary,"signed strict distance gate");
C(P.InspectDistance(1,null).Kind==K.Unavailable,"missing range stays unknown");
C(P.InspectSelectedSkill(null,null,null,null).Kind==K.Unavailable,"selected lookup unknown");
C(P.InspectSelectedSkill(true,null,null,null).NativeReturn==1,"null selected skill still returns1");
foreach(int type in new[]{3,25})C(P.InspectSelectedSkill(false,type,null,null).NativeReturn==1,"type rejection returns1 not command");
C(P.InspectSelectedSkill(false,0,7,null).NativeReturn==1&&P.InspectSelectedSkill(false,0,null,null).Kind==K.Unavailable,"type0 action gate");
foreach(int type in new[]{-1,0,1,2,4,100})foreach(int flags in edges)
{
 var d=P.InspectSelectedSkill(false,type,type==0?6:null,flags);C(d.Kind==((flags&2)!=0?K.SelfCommandBoundary:K.OtherCommandBoundary)&&d.NativeReturn is null,"ValidObject bit2 only boundary, no command result");
}
foreach(int numerator in edges)foreach(int denominator in edges)
{
 var d=P.ComputeBossAttributeRatio(numerator,denominator);
 if(denominator<=0)C(d.NativeReturn==0,"boss nonpositive denom returns0");
 else{int expected=denominator>10000?numerator/Div100(denominator):Wrap((long)numerator*100)/denominator;C(d.Value==expected,"boss branch arithmetic");}
}
C(P.ComputeBossAttributeRatio(10000,10000).Value==100&&P.ComputeBossAttributeRatio(10000,10001).Value==100,"10000 denominator branch boundary");
C(P.ComputeBossAttributeRatio(null,0).Kind==K.Unavailable,"getter2 observation precedes nonpositive denominator");
C(P.PinnedConstructorMemberToken==0x59&&P.PinnedVtableSlotOffset==0x58&&P.LocalMemberCall==0xe09503,"pinned descriptor not invocation");
string projectionSha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(digest.ToString()))).ToLowerInvariant();
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,masterRows=rows,normalizedChanges,minusOne,rangeBlank,validBlank,maxBlank,rangeVectors,intervalVectors=edges.Length*edges.Length*edges.Length,projectionSha256,normalizedExamples,scope="immutable master seeds plus independent address-local scalar predicates; no source executable, actors, clocks, RNG, state machine, callbacks or commands"}));

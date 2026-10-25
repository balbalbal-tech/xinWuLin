using Jianxia2.BusinessHost;
using System.Collections;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

int checks=0;void Check(bool ok,string name){checks++;if(!ok)throw new Exception(name);}
byte[] bytes=File.ReadAllBytes(args[0]);
Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()=="914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47","source pin");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
string[] rows=Encoding.GetEncoding(936).GetString(bytes).Split("\r\n");string[] headers=rows[0].Split('\t');
SourceMonsterBehaviorConfiguration Make(string[] cells,string rowId)
{
 var fields=cells.Select((raw,i)=>new SourceMonsterFieldConfiguration(rowId+":cell:"+i,i,headers[i],raw,SourceMonsterValueState.Opaque,null)).ToArray();
 SourceMonsterReferenceConfiguration Ref(int i)=>new(fields[i].SourceKey,cells[i],null,SourceMonsterReferenceState.UnresolvedSourceReference,"unsupported");
 return new("5988037fa7f800370581c30c23d3b12a37655a9c",rowId,Array.AsReadOnly(fields),fields[9],fields[23],fields[24],fields[38],Ref(37),Ref(46),Ref(52));
}
const SourceMonsterSkillSelectionState assumed=SourceMonsterSkillSelectionState.AssumeInitialTemplateAssignmentsUnchanged;
SourceMonsterSkillSelectionResult Eval(SourceMonsterSkillSelectionProjection p,params int?[] draws)=>SourceMonsterSkillSelectionPolicy.Evaluate(p,assumed,draws);
int corpusRows=0,corpusSlots=0,cleared=0,copied=0,negative=0,positiveTotals=0,nonPositiveTotals=0,zeroIdOrLevelWithChance=0;
var positiveReferenceClearedExamples=new List<object>();var negativeExamples=new List<object>();var digest=new StringBuilder();var matchCounts=new Dictionary<string,int>();
foreach((string row,int line) in rows.Select((r,i)=>(r,i+1)).Skip(1))
{
 if(row.Length==0)continue;string[] cells=row.Split('\t');Check(cells.Length==54,"width");
 var behavior=Make(cells,"line:"+line);var before=behavior.ReadSkillReferences();string beforeJson=JsonSerializer.Serialize(before);
 var p=SourceMonsterSkillSelectionProjection.ReadLexical(behavior);Check(!p.RuntimeEnabled&&!p.ImportedRowOwnershipChecked&&p.Slots.Count==4,"metadata");
 Check(SourceMonsterSkillSelectionPolicy.Evaluate(p).Disposition==SourceMonsterSkillSelectionDisposition.ActorStateUnavailable,"missing actor state");
 int expectedTotal=0;
 for(int i=0;i<4;i++)
 {
  int n=25+3*i;
  int Parse(string s)=>string.IsNullOrWhiteSpace(s)?0:int.Parse(s,NumberStyles.Integer,CultureInfo.InvariantCulture);
  int id=Parse(cells[n])&65535,level=Parse(cells[n+1])&65535,weight=Parse(cells[n+2])&255;
  bool clear=id==0||level==0;int ai=clear?0:id<32768?id:id-65536,al=clear?0:level<32768?level:level-65536,aw=clear?0:weight<128?weight:weight-256;
  var slot=p.Slots[i];Check(slot.Slot==i+1&&slot.Id.StoredValue==id&&slot.Level.StoredValue==level&&slot.RawChance.StoredValue==weight,"stored values");
  Check(slot.InitialActorId==ai&&slot.InitialActorLevel==al&&slot.InitialActorWeight==aw,"signed actor projection");
  Check(slot.Id.Field.RawValue==cells[n]&&slot.Level.Field.RawValue==cells[n+1]&&slot.RawChance.Field.RawValue==cells[n+2],"raw retained");
  Check(slot.Status==(clear?SourceMonsterSkillSlotCopyStatus.ClearedByZeroIdOrLevel:SourceMonsterSkillSlotCopyStatus.SignedTemplateCopy),"copy status");
  Check(before.Slots[i].Id.IntegerValue==id,"pinned corpus has no ID narrowing changes");
  if(clear){cleared++;if(weight!=0)zeroIdOrLevelWithChance++;}else copied++;
  if(clear&&Parse(cells[n])>0)
  {
   Check(level==0&&id>0&&cells[n+1]==""&&cells[n+2]==""&&before.Slots[i].DeclaredIntegerMatch.Status==SourceMonsterSkillMatchStatus.UniqueMasterId,"positive reference zero-level cause");
   positiveReferenceClearedExamples.Add(new{line,name=cells[0],slot=i+1,rawId=cells[n],rawLevel=cells[n+1],rawChance=cells[n+2],storedId=id,storedLevel=level,storedChance=weight});
  }
  if(aw<0){negative++;negativeExamples.Add(new{line,name=cells[0],slot=i+1,rawChance=cells[n+2],storedByte=weight,actorWeight=aw});}
  expectedTotal+=aw;corpusSlots++;
  digest.Append(FormattableString.Invariant($"{line}:{i}:{id}:{level}:{weight}:{ai}:{al}:{aw}\n"));
  string key=before.Slots[i].DeclaredIntegerMatch.Status.ToString();matchCounts[key]=matchCounts.GetValueOrDefault(key)+1;
 }
 Check(p.InitialSignedWeightTotal==expectedTotal,"signed total");
 if(expectedTotal>0){positiveTotals++;Check(Eval(p).Disposition==SourceMonsterSkillSelectionDisposition.RandReturnUnavailable,"missing draw");}
 else{nonPositiveTotals++;var r=Eval(p);Check(r.NativeIndex==-1&&r.OutputId==0&&r.OutputLevel==0&&r.Attempts.Count==0,"nonpositive no draws");}
 foreach(int eax in new[]{int.MinValue,-1,0,int.MaxValue})CheckOracle(p,new[]{eax,eax,eax,eax});
 Check(beforeJson==JsonSerializer.Serialize(behavior.ReadSkillReferences()),"existing field/reference/candidate content and order unchanged");
 corpusRows++;
}
Check(corpusRows==4952&&corpusSlots==19808&&cleared==13708&&copied==6100&&negative==3&&positiveTotals==3126&&nonPositiveTotals==1826,"pinned counts");
Check(positiveReferenceClearedExamples.Count==4,"exact four positive-reference clearing cases");
Check(matchCounts["NoPositiveMasterKey"]==13704&&matchCounts["UniqueMasterId"]==6085&&matchCounts["MissingMasterId"]==19,"legacy counts");

SourceMonsterSkillSelectionProjection Synthetic(string[] ids,string[] levels,string[] weights)
{
 string[] cells=Enumerable.Repeat("",54).ToArray();
 for(int i=0;i<4;i++){cells[25+3*i]=ids[i];cells[26+3*i]=levels[i];cells[27+3*i]=weights[i];}
 return SourceMonsterSkillSelectionProjection.ReadLexical(Make(cells,"synthetic"));
}
SourceMonsterSkillSelectionProjection Weights(params int[] values)=>Synthetic(["701","702","703","704"],["1","1","1","1"],values.Select(x=>x.ToString(CultureInfo.InvariantCulture)).ToArray());
void CheckOracle(SourceMonsterSkillSelectionProjection p,int[] draws)
{
 int[] weights=p.Slots.Select(s=>s.InitialActorWeight!.Value).ToArray();int total=weights.Sum();int index=-1,consumed=0;bool fallback=false;
 if(total>0)
 {
  int? first=Enumerable.Range(0,4).Cast<int?>().FirstOrDefault(i=>weights[i!.Value]>(long)draws[i.Value]-((long)draws[i.Value]/total)*total);
  if(first.HasValue){index=first.Value;consumed=index+1;}
  else{index=Array.IndexOf(weights,weights.Max());consumed=4;fallback=true;}
 }
 var r=Eval(p,draws.Select(x=>(int?)x).ToArray());
 Check(r.NativeIndex==index&&r.Attempts.Count==consumed,"independent oracle index/draws");
 Check(r.OutputId==(index<0?0:p.Slots[index].InitialActorId)&&r.OutputLevel==(index<0?0:p.Slots[index].InitialActorLevel),"oracle outputs");
 Check(r.Disposition==(total<=0?SourceMonsterSkillSelectionDisposition.NonPositiveTotal:fallback?SourceMonsterSkillSelectionDisposition.EarliestLargestFallback:SourceMonsterSkillSelectionDisposition.FirstStrictSuccess),"oracle disposition");
 for(int i=0;i<consumed;i++)Check(r.Attempts[i].NativeIndex==i&&r.Attempts[i].RandEax==draws[i]&&r.Attempts[i].SignedRemainder==(long)draws[i]-((long)draws[i]/total)*total,"oracle trace");
}
int generatedVectors=0;
int[] domain=[-128,-1,0,1,2,127];
foreach(int a in domain)foreach(int b in domain)foreach(int c in domain)foreach(int d in domain)
{
 var p=Weights(a,b,c,d);
 foreach(int draw in new[]{int.MinValue,-3,-1,0,1,2,3,int.MaxValue}){CheckOracle(p,[draw,draw,draw,draw]);generatedVectors++;}
 foreach(int start in new[]{-5,0,1,99}){CheckOracle(p,[start,start+1,start+2,start+3]);generatedVectors++;}
}
var tie=Eval(Weights(1,1,1,1),1,1,1,1);Check(tie.Disposition==SourceMonsterSkillSelectionDisposition.EarliestLargestFallback&&tie.NativeIndex==0&&tie.Attempts.Count==4,"strict equality first fallback tie");
var lateTie=Eval(Weights(0,3,3,0),3,3,3,3);Check(lateTie.NativeIndex==1&&lateTie.Disposition==SourceMonsterSkillSelectionDisposition.EarliestLargestFallback,"later earliest largest tie");
var zero=Eval(Weights(0,1,1,0),0,1,0);Check(zero.NativeIndex==2&&zero.Attempts.Count==3,"zero slot consumes draw");
var neg=Eval(Weights(-1,2,2,0),0,2,0);Check(neg.NativeIndex==2&&neg.Attempts.Count==3,"negative slot consumes draw");
var negativeEax=Eval(Weights(-1,2,2,0),-2);Check(negativeEax.NativeIndex==0&&negativeEax.Attempts[0].SignedRemainder==-2,"signed remainder not unsigned modulo");
var pMissing=Weights(1,1,1,1);Check(Eval(pMissing,1,null,0).NextRequiredDrawNativeIndex==1&&Eval(pMissing,1,null,0).Attempts.Count==1,"partial draw remains unavailable");
Check(Eval(pMissing,0,null,null,null).NativeIndex==0,"unused unknown draws do not block success");
var signed= Synthetic(["32768","65535","65536","9999"],["65535","32768","1","0"],["128","255","256","127"]);
Check(signed.Slots[0].InitialActorId==-32768&&signed.Slots[0].InitialActorLevel==-1&&signed.Slots[0].InitialActorWeight==-128,"signed high words/byte128");
Check(signed.Slots[1].InitialActorId==-1&&signed.Slots[1].InitialActorLevel==-32768&&signed.Slots[1].InitialActorWeight==-1,"signed byte255");
Check(signed.Slots[2].InitialActorId==0&&signed.Slots[2].InitialActorLevel==0&&signed.Slots[2].InitialActorWeight==0&&signed.Slots[3].InitialActorWeight==0,"word zero clears chance");
var negativeId=Synthetic(["65535","1","1","1"],["32768","1","1","1"],["1","0","0","0"]);var negSelected=Eval(negativeId,0);
Check(negSelected.NativeIndex==0&&negSelected.OutputId==-1&&negSelected.OutputLevel==-32768,"no selection admission repair");
var unknown=Synthetic(["2147483648","1","1","1"],["1","1","1","1"],["1","1","1","1"]);Check(Eval(unknown).Disposition==SourceMonsterSkillSelectionDisposition.UnsupportedSourceProjection&&unknown.InitialSignedWeightTotal is null,"unsupported is not zero");
var knownZero=Synthetic(["0","2147483648","1","1"],["2147483648","0","1","1"],["2147483648","2147483648","0","0"]);Check(knownZero.Slots[0].InitialActorWeight==0&&knownZero.Slots[1].InitialActorWeight==0,"known zero short circuit even unknown other operands");
Check(Weights(256,0,0,0).Slots[0].InitialActorWeight==0,"byte narrowing before sign extension");
var zeroId=Synthetic(["0","1","1","1"],["1","1","1","1"],["127","2","0","0"]);var selectedZero=Eval(zeroId,-1);
Check(selectedZero.NativeIndex==0&&selectedZero.OutputId==0&&selectedZero.OutputLevel==0,"counterfactual negative EAX can select cleared zero-ID slot; no repair");

var poison=new Observations(throwOnAccess:true);
Check(SourceMonsterSkillSelectionPolicy.Evaluate(pMissing,randEaxObservations:poison).Disposition==SourceMonsterSkillSelectionDisposition.ActorStateUnavailable,"unknown actor does not inspect draws");
Check(SourceMonsterSkillSelectionPolicy.Evaluate(Weights(-1,0,0,0),assumed,poison).NativeIndex==-1,"nonpositive does not inspect draws");
var observed=new Observations(throwOnAccess:false);var once=SourceMonsterSkillSelectionPolicy.Evaluate(pMissing,assumed,observed);
Check(once.NativeIndex==0&&observed.IndexReads==1,"bounded lazy access and no enumeration");
bool rejected=false;try{Eval(pMissing,0,0,0,0,0);}catch(ArgumentOutOfRangeException){rejected=true;}Check(rejected,"more than four draw observations rejected");
var mutableCells=Enumerable.Repeat("",54).ToArray();mutableCells[25]="701";mutableCells[26]="1";mutableCells[27]="1";
var mutableFields=Make(mutableCells,"mutable").Fields.ToArray();var mutableBehavior=Make(mutableCells,"mutable") with { Fields=mutableFields };
var snapshot=SourceMonsterSkillSelectionProjection.ReadLexical(mutableBehavior);mutableFields[27]=mutableFields[27] with { RawValue="127" };
Check(snapshot.Slots[0].RawChance.Field.RawValue=="1"&&snapshot.Slots[0].InitialActorWeight==1,"projection source list detached");
var drawList=new List<int?>{0};var trace=SourceMonsterSkillSelectionPolicy.Evaluate(snapshot,assumed,drawList);drawList[0]=99;Check(trace.Attempts[0].RandEax==0,"trace detached");
rejected=false;try{((IList<SourceMonsterSkillSelectionSlot>)snapshot.Slots)[0]=snapshot.Slots[1];}catch(NotSupportedException){rejected=true;}Check(rejected,"projection slots read only");
rejected=false;try{((IList<SourceMonsterSkillSelectionAttempt>)trace.Attempts)[0]=new(0,99,99,99,false);}catch(NotSupportedException){rejected=true;}Check(rejected,"trace read only");
string projectionSha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(digest.ToString()))).ToLowerInvariant();
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,corpusRows,corpusSlots,cleared,copied,negative,positiveTotals,nonPositiveTotals,zeroIdOrLevelWithChance,matchCounts,positiveReferenceClearedExamples,negativeExamples,projectionSha256,generatedVectors,scope="source cells, immutable signed-slot projection and explicit-EAX pure selector; no original, bundle Load, RNG, AI or gameplay execution"}));

sealed class Observations(bool throwOnAccess):IReadOnlyList<int?>
{
 public int IndexReads { get; private set; }
 public int Count=>throwOnAccess?throw new Exception("draw count unexpectedly inspected"):4;
 public int? this[int index]{get{IndexReads++;if(throwOnAccess||index!=0)throw new Exception("unused draw inspected");return 0;}}
 public IEnumerator<int?> GetEnumerator()=>throw new Exception("observations must not be enumerated");
 IEnumerator IEnumerable.GetEnumerator()=>GetEnumerator();
}

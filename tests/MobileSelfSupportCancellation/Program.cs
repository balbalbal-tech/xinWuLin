using Jianxia2.Shared;
using Jianxia2.BusinessHost;
int count=0;void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS "+s);count++;}
void Reject(Action a,string s){try{a();throw new Exception("accepted "+s);}catch(InvalidDataException){Check(true,s);}}
string session=new('A',32);var c=new MobileSelfSupportCast(1,7,new string('A',64),new string('B',64),session,8,100000,0,100,99,110,2,2,2,"pending",null,"");
var owner=new StoredMobileSelfSupport(MobileSelfSupportContract.PolicyId,MobileSelfSupportContract.SourceRowSha256,42,1,[c]);
var w=MobileSelfSupportLedger.Mitigate(owner,100100,session,8,0,19)!;
Check(w.AppliedDamage==16,"pre_cancel_mitigation");
Check(MobileSelfSupportLedger.CancellationEndedMs(c,100100,[])==100100,"no_witness_does_not_advance");
Check(MobileSelfSupportLedger.CancellationEndedMs(c,100100,[null,w with{CastSequence=2,AppliedMs=101000}])==100100,"other_cast_and_null_ignored");
long end=MobileSelfSupportLedger.CancellationEndedMs(c,100100,[w]);Check(end==100101,"same_ms_single_witness_end_plus_one");
var cancel=c with{Status="cancelled",EndedMs=end,Reason="movement"};var cancelled=owner with{Casts=[cancel]};MobileSelfSupportLedger.Validate(cancelled,42,1);
MobileSelfSupportLedger.ValidateMitigation(cancelled,w,100100,19,16);Check(true,"earlier_committed_same_ms_witness_remains_valid");
Check(MobileSelfSupportLedger.Mitigate(cancelled,100100,session,8,0,19)==null,"cancelled_no_new_benefit_same_ms");
Check(MobileSelfSupportLedger.Mitigate(cancelled,100101,session,8,0,19)==null,"cancelled_no_new_benefit_next_ms");
var older=w with{AppliedMs=100099};var later=w with{AppliedMs=100104};end=MobileSelfSupportLedger.CancellationEndedMs(c,100100,[w,older,later]);Check(end==100105,"multiple_witnesses_max_plus_one");
cancelled=owner with{Casts=[cancel with{EndedMs=end}]};foreach(var x in new[]{w,older,later})MobileSelfSupportLedger.ValidateMitigation(cancelled,x,x.AppliedMs,19,16);Check(true,"all_preexisting_witnesses_remain_valid");
Check(MobileSelfSupportLedger.CancellationEndedMs(c,100200,[w,older,later])==100200,"later_actual_cancel_time_unchanged");
Reject(()=>MobileSelfSupportLedger.ValidateMitigation(cancelled,w with{Session=new('B',32)},100100,19,16),"forged_session_rejected");
Reject(()=>MobileSelfSupportLedger.ValidateMitigation(cancelled,w with{AppliedMs=end},end,19,16),"historical_cancel_boundary_stays_strict");
Reject(()=>MobileSelfSupportLedger.ValidateMitigation(cancelled,w with{AppliedDamage=1},100100,19,1),"forged_damage_rejected");
var completed=owner with{Casts=[c with{Status="completed",EndedMs=101900,Reason="completed"}]};Check(MobileSelfSupportLedger.Mitigate(completed,102000,session,8,0,19)!=null,"normal_completion_buff_unchanged");
Console.WriteLine("CANCEL_TIME_REGRESSION_FINALPASS "+count);

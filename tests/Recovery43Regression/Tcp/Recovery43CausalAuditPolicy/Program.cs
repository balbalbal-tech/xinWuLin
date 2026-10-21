// Synthetic boundary vectors only. Actual heartbeat callbacks are exercised
// exclusively by the separate real TCP fixtures, never claimed by these checks.
using A=SourceIdleMpAudit;
int n=0;
void Pass(bool value,string text){if(!value)throw new Exception(text);n++;Console.WriteLine("PASS "+text);}
void Reject(Action f,string reason){try{f();throw new Exception("expected rejection "+reason);}catch(InvalidDataException e){Pass(e.Message==reason,"strict "+reason);}}
A.Mark M(long index,long credits,int mp)=>new(1,"actual-test-runtime",2,index,credits,mp,110,10,20);
A.Sample S(long index,int before,int after)=>new(index,1,"actual-test-runtime",2,10,11,182,20,23,before,after,110,after-before,[],[]);
var b=M(0,0,100);var a=M(0,0,100);
A.RequireZeroAdditionalManaDebit(b,a,[]);Pass(true,"zero heartbeat no debit");
A.RequireZeroAdditionalManaDebit(b,M(1,1,101),[S(1,100,101)]);Pass(true,"actual credit exact net");
A.RequireZeroAdditionalManaDebit(M(0,0,110),M(1,0,110),[S(1,110,110)]);Pass(true,"saturated max actual net zero");
Reject(()=>A.RequireZeroAdditionalManaDebit(b,M(1,1,100),[S(1,100,101)]),"source_idle_audit_zero_additional_debit_failed");
Reject(()=>A.RequireZeroAdditionalManaDebit(b,M(1,1,101),[S(1,99,100)]),"source_idle_audit_interval_write_chain");
Reject(()=>A.RequireZeroAdditionalManaDebit(b,M(1,2,102),[S(1,100,101)]),"source_idle_audit_zero_additional_debit_failed");
Reject(()=>A.RequireZeroAdditionalManaDebit(b,a with{Runtime="other"},[]),"source_idle_audit_zero_additional_debit_failed");
Reject(()=>A.RequireZeroAdditionalManaDebit(b,a with{SelectionEpoch=3},[]),"source_idle_audit_zero_additional_debit_failed");
A.RequireExactlyOneAcceptedDebit(b,M(0,0,99),[],100,99,1);Pass(true,"real receipt only once");
A.RequireExactlyOneAcceptedDebit(b,M(1,1,100),[S(1,100,101)],101,100,1);Pass(true,"one actual credit before exact debit");
A.RequireExactlyOneAcceptedDebit(b,M(1,1,100),[S(1,99,100)],100,99,1);Pass(true,"one actual credit after exact debit");
A.RequireExactlyOneAcceptedDebit(b,M(2,2,101),[S(1,100,101),S(2,100,101)],101,100,1);Pass(true,"debit exact middle of two writes");
A.RequireExactlyOneAcceptedDebit(b,M(1,1,101),[S(1,100,101)],100,100,0);Pass(true,"zero MP named Qi cost before actual credit");
A.RequireExactlyOneAcceptedDebit(b,M(1,1,101),[S(1,100,101)],101,101,0);Pass(true,"zero MP named Qi cost after actual credit");
Reject(()=>A.RequireExactlyOneAcceptedDebit(b,M(0,0,98),[],100,99,1),"source_idle_audit_debit_net");
Reject(()=>A.RequireExactlyOneAcceptedDebit(b,M(0,0,99),[],101,100,1),"source_idle_audit_debit_not_placeable_in_actual_write_chain");
Reject(()=>A.RequireExactlyOneAcceptedDebit(b,M(0,0,99),[],100,98,1),"source_idle_audit_debit_identity_or_cost");
Reject(()=>A.RequireExactlyOneAcceptedDebit(b,M(1,1,100),[S(1,99,100) with{Character=2}],100,99,1),"source_idle_audit_debit_identity_or_cost");
A.MpWrite W(uint pc,string mode,int arg,int before,int after)=>new(pc,mode,arg,before,after);
Pass(A.ValidateRecordedMpWrites(100,110,[],[])==100,"empty source chain");
Pass(A.ValidateRecordedMpWrites(100,110,[W(0x5bca4f,"SaturatingAdd",1,100,101)],[])==101,"single original idle add");
Pass(A.ValidateRecordedMpWrites(110,110,[W(0x5bca4f,"SaturatingAdd",1,110,111),W(0x5bcabe,"Assign",110,111,110)],[])==110,"original overmax add then required cap");
Pass(A.ValidateRecordedMpWrites(100,110,[],[W(0x5b06a1,"SaturatingAdd",0,100,100),W(0x5b1288,"SaturatingAdd",0,100,100)])==100,"source ordered maintenance exact add0");
Reject(()=>A.ValidateRecordedMpWrites(100,110,[W(0x5bcabe,"Assign",110,100,110)],[]),"source_idle_audit_mp_source_add");
Reject(()=>A.ValidateRecordedMpWrites(100,110,[W(0x5bca4f,"SaturatingAdd",1,100,101),W(0x5bca4f,"SaturatingAdd",1,101,102)],[]),"source_idle_audit_mp_extra_source_write");
Reject(()=>A.ValidateRecordedMpWrites(100,110,[W(0x5bca4f,"SaturatingAdd",1,100,101),W(0x5bcabe,"Assign",110,101,110)],[]),"source_idle_audit_mp_extra_source_write");
Reject(()=>A.ValidateRecordedMpWrites(110,110,[W(0x5bca4f,"SaturatingAdd",1,110,111)],[]),"source_idle_audit_mp_required_source_cap");
Reject(()=>A.ValidateRecordedMpWrites(100,110,[],[W(0x5b06a1,"Assign",100,100,100)]),"source_idle_audit_non_idle_maintenance_mp_change");
Reject(()=>A.ValidateRecordedMpWrites(100,110,[],[W(0x5b06a1,"SaturatingAdd",1,100,100)]),"source_idle_audit_non_idle_maintenance_mp_change");
Reject(()=>A.ValidateRecordedMpWrites(100,110,[],[W(0x1234,"SaturatingAdd",0,100,100)]),"source_idle_audit_non_idle_maintenance_mp_change");
Reject(()=>A.ValidateRecordedMpWrites(100,110,[],[W(0x5b1bb5,"Assign",100,100,100)]),"source_idle_audit_non_idle_maintenance_mp_change");
Console.WriteLine("PRIVATE43_CAUSAL_MP_POLICY_PASS "+n);

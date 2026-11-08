using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
void W(byte[] b,int a,int n)=>BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(a,4),n);
int R(byte[] b,int a)=>BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(a,4));
MissileCreationSlice Pool(byte mode=2,int cursor=0){var b=Enumerable.Range(0,2).Select(_=>new byte[0x120]).ToArray();foreach(var v in b){W(v,0x2c,-1);W(v,0xc8,-1);W(v,0xe8,99);W(v,0xec,-5);W(v,0xe4,cursor);v[0x6c]=mode;}var p=MissileCreationSlice.FromFreshIndexInitialization(0,b);p.BindRegionObservation(0,true);p.CreateFromCoordinateObservation(new(0,2,3,0,0));return p;}
foreach(int result in new[]{int.MinValue,-1,0,1,int.MaxValue})foreach(byte mode in new byte[]{1,2,255}){
 var p=Pool(mode);int calls=0,reads=0,id=3;
 var r=p.ExecuteReachedSequentialReceiver(1,8,x=>{calls++;Check(x==new ReachedReceiverParameters(99,0,8));id=91;return result;},()=>{reads++;Check(calls==1);return id;});
 Check(r.ReceiverReturn==result&&r.AdvancedE8==107&&r.History==new ReceiverHistoryWrite(0,91,1));Check(calls==1&&reads==1);
 Check(p.InspectReachedReceiverHistory(1,91)==ReceiverHistoryGate.CandidateAlreadyRecorded);
 p.ExecuteReachedSequentialReceiver(1,8,x=>{Check(x.ParameterE8==100);return 0;},()=>92);
 Check(R(p.CopyBody(1),0xe8)==108&&R(p.CopyBody(1),0xe4)==2);
}
foreach(bool identityThrows in new[]{false,true}){
 var p=Pool();int calls=0,reads=0;bool thrown=false;
 try{p.ExecuteReachedSequentialReceiver(1,8,x=>{calls++;if(!identityThrows)throw new Exception("receiver side effect then failure");return 0;},()=>{reads++;throw new Exception("identity failure");});}catch(Exception){thrown=true;}
 Check(thrown&&calls==1&&reads==(identityThrows?1:0));bool readsBlocked=false;try{p.CopyBody(1);}catch(InvalidOperationException){readsBlocked=true;}Check(readsBlocked);
 bool blocked=false;try{p.ExecuteReachedSequentialReceiver(1,8,_=>{calls++;return 1;},()=>1);}catch(InvalidOperationException){blocked=true;}Check(blocked&&calls==1);
}
var reentry=Pool();bool rejected=false;
reentry.ExecuteReachedSequentialReceiver(1,8,_=>{try{reentry.ReleaseOwned(1,new(0,0));}catch(InvalidOperationException){rejected=true;}return 0;},()=>7);
Check(rejected&&reentry.ActiveCount==1);
foreach(var invalid in new[]{Pool(0),Pool(2,5)}){var before=invalid.CopyBody(1);int calls=0;bool rejectedInvalid=false;try{invalid.ExecuteReachedSequentialReceiver(1,8,_=>{calls++;return 0;},()=>9);}catch(InvalidOperationException){rejectedInvalid=true;}Check(rejectedInvalid&&calls==0&&before.SequenceEqual(invalid.CopyBody(1)));}
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,testAdaptersInvoked=true,nativeReceiverImplemented=false,hostIntegrated=false}));

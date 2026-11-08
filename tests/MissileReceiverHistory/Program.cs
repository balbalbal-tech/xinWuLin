using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
void W(byte[] b,int at,int n)=>BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(at,4),n);
int R(byte[] b,int at)=>BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(at,4));
MissileCreationSlice Pool(int interval,int cursor=0){var bodies=Enumerable.Range(0,2).Select(_=>new byte[0x120]).ToArray();foreach(var b in bodies){W(b,0x2c,-1);W(b,0xc8,interval);W(b,0xe4,cursor);}var p=MissileCreationSlice.FromFreshIndexInitialization(0,bodies);p.BindRegionObservation(0,true);p.CreateFromCoordinateObservation(new(0,2,3,0,0));return p;}
var owner=Pool(-1);Check(owner.InspectReachedReceiverHistory(1,0)==ReceiverHistoryGate.CandidateAlreadyRecorded); // initial zero slots are not silently ignored
var model=new int[5];int at=0;
for(int id=1;id<=1000;id++)
{
 var before=owner.CopyBody(1);Check(owner.InspectReachedReceiverHistory(1,id)==ReceiverHistoryGate.CandidateNotRecorded&&owner.CopyBody(1).SequenceEqual(before));
 var write=owner.RecordReachedReceiverTail(1,id);model[at]=id;Check(write==new ReceiverHistoryWrite(at,id,(at+1)%5));at=(at+1)%5;
 var body=owner.CopyBody(1);for(int i=0;i<5;i++)Check(R(body,0xd0+4*i)==model[i]);Check(R(body,0xe4)==at);
 Check(owner.InspectReachedReceiverHistory(1,id)==ReceiverHistoryGate.CandidateAlreadyRecorded);
 if(id>5)Check(owner.InspectReachedReceiverHistory(1,id-5)==ReceiverHistoryGate.CandidateNotRecorded);
 for(int i=0;i<body.Length;i++)if(i<0xd0||i>=0xe8)Check(body[i]==before[i]);
}
Check(owner.ActiveCount==1&&owner.Members(0).SequenceEqual(new[]{1}));
// Tail identity is reread after receiver, not the earlier filtered candidate sample.
Check(owner.InspectReachedReceiverHistory(1,12345)==ReceiverHistoryGate.CandidateNotRecorded);owner.RecordReachedReceiverTail(1,54321);Check(owner.InspectReachedReceiverHistory(1,54321)==ReceiverHistoryGate.CandidateAlreadyRecorded);Check(owner.InspectReachedReceiverHistory(1,12345)==ReceiverHistoryGate.CandidateNotRecorded);
foreach(int interval in new[]{int.MinValue,-2,0,1,int.MaxValue}){var p=Pool(interval);Check(p.InspectReachedReceiverHistory(1,0)==ReceiverHistoryGate.FilterDisabled);p.RecordReachedReceiverTail(1,-7);Check(R(p.CopyBody(1),0xd0)==-7);}
foreach(int cursor in new[]{-1,5,int.MaxValue}){var p=Pool(-1,cursor);var before=p.CopyBody(1);bool blocked=false;try{p.RecordReachedReceiverTail(1,1);}catch(InvalidOperationException){blocked=true;}Check(blocked&&p.CopyBody(1).SequenceEqual(before));}
Check(owner.ReleaseOwned(1,new(0,0))==ReleaseBoundary.ReleasedFiniteObject);Check(owner.InspectReachedReceiverHistory(1,54321)==ReceiverHistoryGate.IdentityUnavailable);
owner.CreateFromCoordinateObservation(new(0,2,3,0,0));Check(R(owner.CopyBody(1),0xe4)==0&&Enumerable.Range(0,5).All(i=>R(owner.CopyBody(1),0xd0+4*i)==0));
Check(owner.InspectReachedReceiverHistory(1,0)==ReceiverHistoryGate.FilterDisabled);
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,receiverInvoked=false,damageClaimed=false,hostIntegrated=false}));

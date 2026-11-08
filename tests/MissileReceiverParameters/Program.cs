using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;void Check(bool value){checks++;if(!value)throw new Exception("check "+checks);}
void W(byte[] b,int at,int n)=>BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(at,4),n);
int R(byte[] b,int at)=>BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(at,4));
MissileCreationSlice Pool(int e8,int ec,byte mode){var bodies=Enumerable.Range(0,2).Select(_=>new byte[0x120]).ToArray();foreach(var b in bodies){W(b,0x2c,-1);W(b,0xc8,-1);W(b,0xe8,e8);W(b,0xec,ec);b[0x6c]=mode;}var p=MissileCreationSlice.FromFreshIndexInitialization(0,bodies);p.BindRegionObservation(0,true);p.CreateFromCoordinateObservation(new(0,2,3,0,0));return p;}
int[] edges=[int.MinValue,-1,0,1,99,100,101,int.MaxValue];
foreach(int e8 in edges)foreach(int ec in edges)foreach(int step in edges)foreach(byte mode in new byte[]{1,2,255}){
 var p=Pool(e8,ec,mode);var before=p.CopyBody(1);var v=p.PrepareReachedReceiverParameters(1,step);
 Check(v==new ReachedReceiverParameters(Math.Clamp(e8,0,100),Math.Max(ec,0),Math.Clamp(step,0,100)));
 var after=p.CopyBody(1);for(int i=0;i<after.Length;i++)if(i<0xe8||i>=0xf0)Check(before[i]==after[i]);
 Check(p.AdvanceReachedSequentialReceiverParameter(1,v.ClampedLocalStep)==v.ParameterE8+v.ClampedLocalStep);
 p.RecordReachedReceiverTail(1,37);Check(p.InspectReachedReceiverHistory(1,37)==ReceiverHistoryGate.CandidateAlreadyRecorded);
 Check(p.PrepareReachedReceiverParameters(1,step).ParameterE8==Math.Min(100,v.ParameterE8+v.ClampedLocalStep));
}
// Reached tail rereads actual E8, including original int32 wrapping. No hidden re-clamp.
var wrap=Pool(int.MaxValue,0,2);Check(wrap.AdvanceReachedSequentialReceiverParameter(1,1)==int.MinValue);
Check(wrap.PrepareReachedReceiverParameters(1,0).ParameterE8==0);
var no=Pool(101,-7,0);no.PrepareReachedReceiverParameters(1,0);var saved=no.CopyBody(1);bool blocked=false;
try{no.AdvanceReachedSequentialReceiverParameter(1,1);}catch(InvalidOperationException){blocked=true;}Check(blocked&&saved.SequenceEqual(no.CopyBody(1)));
foreach(int bad in new[]{-1,101}){blocked=false;try{wrap.AdvanceReachedSequentialReceiverParameter(1,bad);}catch(ArgumentOutOfRangeException){blocked=true;}Check(blocked);}
Check(wrap.ReleaseOwned(1,new(0,0))==ReleaseBoundary.ReleasedFiniteObject);blocked=false;try{wrap.PrepareReachedReceiverParameters(1,1);}catch(InvalidOperationException){blocked=true;}Check(blocked);
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,receiverInvoked=false,hostIntegrated=false}));

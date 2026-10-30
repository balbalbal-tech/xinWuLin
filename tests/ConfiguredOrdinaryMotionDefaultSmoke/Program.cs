using System.Text;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
int checks=0;void Check(string name,bool value){if(!value)throw new Exception(name);Console.WriteLine($"PASS {++checks} {name}");}
void Reject(string name,Action action){try{action();}catch(Exception e)when(e is InvalidDataException or JsonException or ArgumentException or InvalidOperationException){Check(name,true);return;}throw new Exception("accepted:"+name);}
var client=new NewOrdinaryMotionWireClient();var transport=new object();var lease=new NewMotionReceiveLease(transport,3,4);
Check("default old mode omits request",client.Begin(false,lease) is null);client.AdmitJoin(lease,null,0);Check("old mode not enabled",!client.Negotiated);
Reject("old mode rejects unsolicited echo",()=>{var c=new NewOrdinaryMotionWireClient();c.Begin(false,lease);c.AdmitJoin(lease,NewConfiguredOrdinaryMotionTransport.Mode,7);});
Reject("unsupported old server cannot silently enable",()=>{var c=new NewOrdinaryMotionWireClient();c.Begin(true,lease);c.AdmitJoin(lease,null,7);});
Check("explicit new mode request",client.Begin(true,lease)==NewConfiguredOrdinaryMotionTransport.Mode);
Reject("wrong echo",()=>client.AdmitJoin(lease,"wrong",7));Reject("wrong join transport",()=>client.AdmitJoin(lease with{Transport=new object()},NewConfiguredOrdinaryMotionTransport.Mode,7));
client.AdmitJoin(lease,NewConfiguredOrdinaryMotionTransport.Mode,7);Check("exact echo admits connection",client.Negotiated);
Reject("duplicate join rejected",()=>client.AdmitJoin(lease,NewConfiguredOrdinaryMotionTransport.Mode,7));
var actor=new object();Check("full entry ACK required",client.BindEntry(lease,25,8,10,actor,false,true) is null&&client.Owner is null);
Check("alive required",client.BindEntry(lease,25,8,10,actor,true,false) is null&&client.Owner is null);
Check("pre-entry has no authority",client.Decode(lease,Encoding.UTF8.GetBytes("{"),out _)==NewMotionDispatch.EntryUnavailable);
var owner=client.BindEntry(lease,25,8,10,actor,true,true)!;Check("owned entry installed",owner==new NewConfiguredMotionOwner(7,25,8));
Check("duplicate same Actor entry no reconfigure",client.BindEntry(lease,25,8,10,actor,true,true) is null);
Reject("same owner cannot remount new Actor",()=>client.BindEntry(lease,25,8,10,new object(),true,true));
var frame=new NewConfiguredMotionLifecycle(owner,10,1,1,NewConfiguredMotionPhase.Active,0,0);var json=JsonSerializer.SerializeToUtf8Bytes(frame,new JsonSerializerOptions(JsonSerializerDefaults.Web));
Check("valid exact DTO decoded",client.Decode(lease,json,out var decoded)==NewMotionDispatch.Frame&&decoded==frame);
var state=new NewAuthoritativeMotionState(owner,10,0,0);Check("one lifecycle consumer",state.Receive(decoded!)==NewMotionAdmission.Accepted);
Check("old transport dropped before malformed body",client.Decode(lease with{Transport=new object()},Encoding.UTF8.GetBytes("{"),out _)==NewMotionDispatch.StaleReceive);
Check("old receive generation dropped",client.Decode(lease with{ReceiveGeneration=3},json,out _)==NewMotionDispatch.StaleReceive);
Check("old local generation dropped",client.Decode(lease with{LocalGeneration=2},json,out _)==NewMotionDispatch.StaleReceive);
foreach(var wrong in new[]{frame with{Owner=owner with{MapEpoch=7}},frame with{Owner=owner with{ConnectionGeneration=6}},frame with{Owner=owner with{MapId=8}},frame with{WorldRevision=9}})
 Check("old wire scope dropped",client.Decode(lease,JsonSerializer.SerializeToUtf8Bytes(wrong,new JsonSerializerOptions(JsonSerializerDefaults.Web)),out _)==NewMotionDispatch.StaleScope);
string text=Encoding.UTF8.GetString(json);
foreach(var bad in new[]{"{}",text.Replace("\"worldRevision\":10","\"worldRevision\":10,\"worldRevision\":10"),text.Replace("\"worldRevision\":10","\"WorldRevision\":10"),text.Replace("\"phase\":1","\"phase\":99"),text.Replace("\"motionSequence\":1","\"motionSequence\":0"),text.Replace("\"x\":0","\"x\":1e309"),text.TrimEnd('}')+",\"unknown\":1}",text.Replace("\"mapEpoch\":8","\"mapEpoch\":8,\"mapEpoch\":8")})
 Reject("malformed/duplicate/unknown frame rejected",()=>NewConfiguredOrdinaryMotionTransport.Decode(Encoding.UTF8.GetBytes(bad)));
Reject("oversized frame rejected",()=>NewConfiguredOrdinaryMotionTransport.Decode(new byte[4097]));
state.Advance(.51);Check("active silence bound unchanged",!state.HoldRun);
client.RetireEntry();Check("death/travel retires dispatch",client.Decode(lease,json,out _)==NewMotionDispatch.EntryUnavailable);Reject("retired owner cannot rebind",()=>client.BindEntry(lease,25,8,10,actor,true,true));
var next=client.BindEntry(lease,8,9,11,new object(),true,true);Check("fresh epoch entry allowed",next?.MapEpoch==9);Check("old epoch cannot affect fresh map",client.Decode(lease,json,out _)==NewMotionDispatch.StaleScope);
client.RetireSession();Check("old connection invalid before decode",client.Decode(lease,Encoding.UTF8.GetBytes("{"),out _)==NewMotionDispatch.StaleReceive);
// All 32 flag combinations, plus exact serialized existing Join envelope.
for(int bits=0;bits<32;bits++)
{
 bool enabled=(bits&1)!=0,manual=(bits&2)!=0,all31=(bits&4)!=0,field=(bits&8)!=0,health=(bits&16)!=0;
 var expected=bits==7;var request=NewOrdinaryMotionWireClient.ShouldRequest(enabled,manual,all31,field,health);
 Check($"request eligibility {bits}",request==expected);
 var c=new NewOrdinaryMotionWireClient();var mode=c.Begin(request,lease);
 var join=new NewConfiguredWorldJoinRequest(1,"profile","local","name","catalog","token"){OrdinaryMotionMode=mode};
 var body=JsonSerializer.Serialize(join,new JsonSerializerOptions(JsonSerializerDefaults.Web));
 using var doc=JsonDocument.Parse(body);
 Check($"actual Join null omitted {bits}",doc.RootElement.TryGetProperty("ordinaryMotionMode",out var value)==expected && (!expected||value.GetString()==NewConfiguredOrdinaryMotionTransport.Mode));
 c.AdmitJoin(lease,expected?NewConfiguredOrdinaryMotionTransport.Mode:null,expected?7:0);
 Check($"negotiated iff eligible {bits}",c.Negotiated==expected);
}
Console.WriteLine($"PASS TOTAL {checks}; default eligibility and actual Join serialization; not actual Main default");

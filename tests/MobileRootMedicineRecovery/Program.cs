using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
const BindingFlags fields=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);Console.WriteLine("PASS "+label);checks++;}
var sessionType=typeof(BusinessServer).GetNestedType("RootMedicineSession",BindingFlags.NonPublic)!;
object Session(string token){var value=Activator.CreateInstance(sessionType,true)!;sessionType.GetField("Token",fields)!.SetValue(value,token);return value;}
long Sequence(object value)=>(long)sessionType.GetField("StateSequence",fields)!.GetValue(value)!;
void SequenceTo(object value,long seq)=>sessionType.GetField("StateSequence",fields)!.SetValue(value,seq);
string token=new('a',32);
var session=Session(token);
SequenceTo(session,41);
// Isolate real host lifecycle methods without starting a listener or loading maps.
var host=RuntimeHelpers.GetUninitializedObject(typeof(BusinessServer));
var peerType=typeof(BusinessServer).GetNestedType("Peer",BindingFlags.NonPublic)!;
var peer=RuntimeHelpers.GetUninitializedObject(peerType);peerType.GetField("Id",fields)!.SetValue(peer,7L);
var sessionsField=typeof(BusinessServer).GetField("_mobileRootMedicineSessions",fields)!;
var sessions=(IDictionary)Activator.CreateInstance(sessionsField.FieldType)!;
sessions.Add(7L,session);var other=Session(new string('c',32));SequenceTo(other,9);sessions.Add(8L,other);
sessionsField.SetValue(host,sessions);
void Death()=>typeof(BusinessServer).GetMethod("CancelRootMedicineForDeath",fields)!.Invoke(host,[peer]);
var permitField=sessionType.GetField("Permit",fields)!;
permitField.SetValue(session,RuntimeHelpers.GetUninitializedObject(permitField.FieldType));
var requests=(IDictionary)sessionType.GetField("Requests",fields)!.GetValue(session)!;
requests.Add("old-authorization",("hash",new MobileRootMedicineReply{Stage="authorized",Accepted=true}));
MobileRootMedicineState State(long seq,int hp)=>new(){CharacterId=42,Generation=1,MovementSession=token,MapId=8,StateSequence=seq,Revision=0,PlayerRevision=1,PositionRevision=1,Saved=true,Hp=hp,MaxHp=105,Mp=10,MaxMp=110};
var previous=State(41,40);
// Policy assertion only: this does not start a client/socket integration fixture.
Check(State(1,53).StateSequence<=previous.StateSequence,"baseline recreation violates retained client sequence invariant");
Death();
Check(permitField.GetValue(session) is null&&requests.Count==0,"death retires permit and cached authorization");
Check(Sequence(session)==41&&(string)sessionType.GetField("Token",fields)!.GetValue(session)! == token,"death retains session token and publication high-water mark");
var dead=State(checked(Sequence(session)+1),0);SequenceTo(session,dead.StateSequence);
Check(MobileRootMedicineContract.IsStateValid(dead)&&!dead.CanSupply,"dead state remains valid and disallows supply");
var revived=State(checked(Sequence(session)+1),53);SequenceTo(session,revived.StateSequence);
Check(MobileRootMedicineContract.IsStateValid(revived)&&revived.MovementSession==previous.MovementSession&&revived.StateSequence>dead.StateSequence&&dead.StateSequence>previous.StateSequence,"policy: same-token dead and revived publications remain monotonic");
Death();
Check(Sequence(session)==43,"repeated death cleanup is idempotent and does not regress");
Check(ReferenceEquals(sessions[7L],session)&&ReferenceEquals(sessions[8L],other)&&Sequence(other)==9,"death keeps exact current owner and leaves other owner untouched");
// Actual scope exit is a different lifecycle: client and host both retire sessions.
typeof(BusinessServer).GetMethod("RetireRootMedicine",fields)!.Invoke(host,[peer]);
Check(!sessions.Contains(7L)&&ReferenceEquals(sessions[8L],other),"actual server scope retirement removes only departing owner");
Death();Check(sessions.Count==1,"death cleanup for retired owner never recreates authority");
string reconnectToken=new('b',32);var fresh=Session(reconnectToken);
var reconnect=revived with{MovementSession=reconnectToken,StateSequence=1};
Check(Sequence(fresh)==0&&MobileRootMedicineContract.IsStateValid(reconnect)&&reconnect.MovementSession!=previous.MovementSession,"policy: new selection starts counter in distinct valid token scope");
Console.WriteLine("ROOT_MEDICINE_RECOVERY_FINALPASS "+checks);

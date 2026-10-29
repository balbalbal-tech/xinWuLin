using Jianxia2.Shared.ConfiguredWorld;
using System.Text.Json;
int checks=0;void Check(bool ok){if(!ok)throw new Exception("life_protocol_check_"+checks);checks++;}
void Reject(Action a){try{a();}catch(InvalidDataException){checks++;return;}throw new Exception("life_protocol_expected_reject_"+checks);}
var scope=new NewOrdinaryPlayerLifeScope(new string('a',32),7,93,1000093,11,new string('b',32));
var alive=new NewOrdinaryPlayerLifeState(scope,20,50,new string('c',64),4,18,35,100,"Alive","");
NewConfiguredOrdinaryPlayerLifeProtocol.Validate(alive);Check(alive.Hp==35); // reconnect may be injured, never implicit full heal
var dead=alive with{Hp=0,Phase="Dead",DeathNonce=new string('d',64),HealthRevision=19};
NewConfiguredOrdinaryPlayerLifeProtocol.Validate(dead);Check(dead.LifeSequence==4);
var next=dead with{Scope=scope with{MapEpoch=12,InstanceId=new string('e',32)},WorldRevision=21,StoreRevision=52,AggregateSha256=new string('f',64),LifeSequence=5,HealthRevision=20,Hp=100,Phase="Alive",DeathNonce=""};
var message=new NewOrdinaryPlayerLifeMessage(1,NewConfiguredOrdinaryPlayerLifeProtocol.Mode,1,true,"Revived",next,dead);
NewConfiguredOrdinaryPlayerLifeProtocol.Validate(message);Check(next.HealthRevision==20);
Reject(()=>NewConfiguredOrdinaryPlayerLifeProtocol.Validate(message with{State=next with{LifeSequence=4}}));
Reject(()=>NewConfiguredOrdinaryPlayerLifeProtocol.Validate(message with{State=next with{HealthRevision=1}}));
Reject(()=>NewConfiguredOrdinaryPlayerLifeProtocol.Validate(message with{State=next with{Scope=next.Scope with{CharacterId=new string('e',32)}}}));
Reject(()=>NewConfiguredOrdinaryPlayerLifeProtocol.Validate(message with{State=next with{Scope=next.Scope with{MapEpoch=11}}}));
Reject(()=>NewConfiguredOrdinaryPlayerLifeProtocol.Validate(message with{State=next with{StoreRevision=50}}));
Reject(()=>NewConfiguredOrdinaryPlayerLifeProtocol.Validate(dead with{DeathNonce=""}));
Reject(()=>NewConfiguredOrdinaryPlayerLifeProtocol.Validate(alive with{Hp=101}));
Reject(()=>NewConfiguredOrdinaryPlayerLifeProtocol.Validate(alive with{Scope=scope with{RuntimeMapId=1000003}}));
var snap=new NewOrdinaryPlayerLifeMessage(1,NewConfiguredOrdinaryPlayerLifeProtocol.Mode,0,true,"Snapshot",dead);
var raw=JsonSerializer.SerializeToUtf8Bytes(snap,NewConfiguredWorldContract.Json);Check(NewConfiguredOrdinaryPlayerLifeProtocol.Decode<NewOrdinaryPlayerLifeMessage>(raw)==snap);
Reject(()=>NewConfiguredOrdinaryPlayerLifeProtocol.Validate(snap with{Previous=alive}));
Reject(()=>NewConfiguredOrdinaryPlayerLifeProtocol.Decode<NewOrdinaryPlayerLifeMessage>(System.Text.Encoding.UTF8.GetBytes("{\"version\":1,\"Version\":1}")));
Check(NewConfiguredOrdinaryPlayerLifeProtocol.Read!=NewConfiguredOrdinaryPlayerLifeProtocol.Revive&&NewConfiguredOrdinaryPlayerLifeProtocol.State!=NewConfiguredOrdinaryReactionProtocol.Facing);
if(checks!=15)throw new Exception("count");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,scope="ordinary_persisted_life_protocol_only_not_store_or_host"}));

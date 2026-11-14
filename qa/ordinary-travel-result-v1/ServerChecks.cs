using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
int n=0;void Check(bool ok){if(!ok)throw new Exception("check_"+n);n++;}
void Reject(Action action){try{action();}catch(InvalidDataException){n++;return;}catch(JsonException){n++;return;}throw new Exception("expected_rejection_"+n);}
var agreement=new NewTravelAgreement(1,NewConfiguredTravelResultProtocol.Mode,new string('a',32),"character",1,new string('a',64),new string('b',64),new string('c',64));
var owner=new NewOrdinaryPlayerLifeScope("character",1,1,1000001,1,new string('d',32));
var q=new NewTravelCorrelatedRequest(agreement,1,owner,1,1,new("portal",10,20,2,1000002,0));
var bytes=JsonSerializer.SerializeToUtf8Bytes(q,NewConfiguredWorldContract.Json);
Check(NewConfiguredTravelResultProtocol.Decode<NewTravelCorrelatedRequest>(bytes)==q);
string json=System.Text.Encoding.UTF8.GetString(bytes);
Reject(()=>NewConfiguredTravelResultProtocol.Decode<NewTravelCorrelatedRequest>(System.Text.Encoding.UTF8.GetBytes(json.Replace(",\"teleportPointId\":0",""))));
Reject(()=>NewConfiguredTravelResultProtocol.Decode<NewTravelCorrelatedRequest>(System.Text.Encoding.UTF8.GetBytes(json.Replace("\"requestId\":1","\"requestId\":1,\"requestId\":2"))));
Reject(()=>NewConfiguredTravelResultProtocol.Validate(q with{RequestId=0}));
var ledger=new NewConfiguredTravelLedger(agreement);
var a=ledger.Reserve(q);Check(!ledger.TryReplay(q with{RequestId=2},out _));
Reject(()=>ledger.Reserve(q with{RequestId=2}));
var no=a.Finish();Check(no.Outcome==NewTravelOutcome.NotCommitted);
Check(ledger.TryReplay(q,out var repeated)&&ReferenceEquals(a,repeated)&&repeated!.Observe()==no);
Reject(()=>ledger.TryReplay(q with{Target=q.Target with{SpawnId=99}},out _));
var q2=q with{RequestId=2};var unknown=ledger.Reserve(q2);unknown.BeforeMutation(new(2,1000002,2,2,1,2));Check(unknown.Finish().Outcome==NewTravelOutcome.OutcomeUnknown);Check(unknown.Finish().Outcome==NewTravelOutcome.OutcomeUnknown);
// Host closes transport on unknown before another read; ledger by itself does not enforce that policy.
var other=new NewConfiguredTravelLedger(agreement);for(int i=1;i<=34;i++)other.Reserve(q with{RequestId=i}).Finish();
Reject(()=>other.TryReplay(q,out _));Reject(()=>other.TryReplay(q with{Target=q.Target with{SpawnId=99}},out _));
Reject(()=>other.TryReplay(q with{RequestId=35,Agreement=agreement with{ScopeId=new string('f',32)}},out _));
var committed=new NewTravelCorrelatedResult(q,NewTravelOutcome.Committed,"confirmed",new(2,1000002,2,2,1,2));NewConfiguredTravelResultProtocol.Validate(committed);Check(true);
Reject(()=>NewConfiguredTravelResultProtocol.Validate(committed with{Destination=committed.Destination! with{MapEpoch=1}}));
Reject(()=>NewConfiguredTravelResultProtocol.Validate(committed with{Outcome=NewTravelOutcome.NotCommitted}));
string legacy=JsonSerializer.Serialize(new NewConfiguredWorldJoinResult(false,"x",new string('a',64),null),NewConfiguredWorldContract.Json);Check(!legacy.Contains("travelResultAgreement",StringComparison.Ordinal));
Console.WriteLine($"{n} targeted pure codec/ledger assertions; no journal instantiated, Store/Host not run");

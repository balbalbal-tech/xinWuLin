using Jianxia2.BusinessHost.Quest293Transactions;
using Jianxia2.Client.Business;
using Jianxia2.Shared;

static void Check(bool value,string name){if(!value)throw new Exception(name);}
static void Denies(Action action,string name){try{action();}catch(InvalidDataException){return;}throw new Exception(name);}
var tasks=Enumerable.Range(2968,40).ToDictionary(i=>i,_=>0L);tasks[3017]=8;tasks[3359]=21;
var accept=Quest293SourceDelta.Accept(tasks,500,3,50);
Check(accept.Tasks[3360]==1&&accept.Tasks[3359]==21&&accept.Tasks[2968]==293&&accept.ExperienceAfter==500,"source acceptance +1, independent statistic, no XP");
Check(!tasks.ContainsKey(3360)&&tasks[2968]==0,"input remains untouched");
var finish=Quest293SourceDelta.Finish(accept.Tasks,500,accept.ActiveSlot,accept.CounterAfter,3,50);
Check(finish.ExperienceAfter==520&&finish.Tasks[2968]==0&&(finish.Tasks[3017]&8192)!=0&&finish.Tasks[3360]==1&&finish.Tasks[3359]==21,"source finish20 preserves statistics");
Denies(()=>Quest293SourceDelta.Accept(tasks,500,2,50),"accept cells");
Denies(()=>Quest293SourceDelta.Finish(accept.Tasks,500,2968,1,3,49),"finish weight");
Denies(()=>Quest293SourceDelta.Accept(finish.Tasks,520,3,50),"no second acceptance");

// Acceptance observation must match the real replay balance without adding an XP event.
var checkpoint=new Quest293BalanceCheckpoint((12L,500L,500L),10,20);checkpoint.Before(15,500);checkpoint.Complete(520);
Denies(()=>{var changed=new Quest293BalanceCheckpoint((12L,700L,700L),10,20);changed.Before(15,500);},"rehash alone cannot falsify acceptance balance");
Denies(()=>new Quest293BalanceCheckpoint((12L,500L,500L),10,20).Before(12,500),"observation/event revision collision");

var identity=new OrdinaryQuest293Identity("NEW-ordinary-quest293-fresh-v1",1,"aa351240ca6bd6f9cc00736fd1c07a4e6e93533869933512bb44046a5d794ea0");
var request=new OrdinaryQuest293CreateRequest{CreationId=new('a',32),RequestId=new('b',32),Name="侠客",Gender="male",AppearanceId=1011,PolicyId="new-quanzhou-player-onboarding-v1",PolicyVersion=1,Identity=identity};
var attempt=new OrdinaryQuest293CreationAttempt();
Check(attempt.Prepare("owner",request)&&!attempt.Blocked,"prepare is not a send");
Check(attempt.Track("owner",request,1,1,1)&&attempt.Blocked,"track creates barrier");
attempt.Retire();Check(attempt.Unknown&&!attempt.CanRetry("other"),"retirement preserves exact-account unknown");
var retry=attempt.Retry("owner",new('c',32))!;Check(retry.CreationId==request.CreationId&&retry.Name==request.Name,"same immutable intent");
Check(attempt.Track("owner",retry,2,2,2),"exact semantic replay new transport");
var reply=new OrdinaryQuest293CreateResult{RequestId=retry.RequestId,CreationId=retry.CreationId,Accepted=true,Saved=true,CharacterId=1,CreatedIdentity=identity,Characters=[new(){Id=1,Name="侠客"}]};
Check(attempt.Settle(reply with{Code="adventure_creation_nonce_conflict"},"owner",2,2,2)==0&&attempt.Blocked,"contradictory reply stays unknown");
Check(attempt.Settle(reply,"owner",1,1,1)==0&&attempt.Blocked,"old transport cannot settle");
Check(attempt.Settle(reply,"owner",2,2,2)==1&&!attempt.Blocked,"exact persisted success settles");
Console.WriteLine("PASS source delta and immutable creation lifecycle. No Store, Host, Main, engine or transaction execution.");

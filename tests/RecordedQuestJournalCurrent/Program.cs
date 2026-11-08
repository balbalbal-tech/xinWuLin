using System.Text;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
var labels=new List<string>();void Check(bool yes,string label){if(!yes)throw new Exception(label);labels.Add(label);}void Reject(Action action,string label){try{action();}catch(Exception e)when(e is InvalidDataException or JsonException){labels.Add(label);return;}throw new Exception("accepted invalid "+label);}
string H(char c)=>new(c,64);var transport=new object();var owner=new NewRecordedQuestLogOwner("synthetic-character",7,1,9,100,2);var context=new NewRecordedQuestJournalContext(transport,3,4,owner);var ingress=new NewRecordedQuestJournalIngress(transport,3,4);var definitions=Enumerable.Range(1204,6).Select(i=>new NewRecordedQuestJournalDefinition((uint)i,"来源任务"+i,H('a'))).ToArray();
NewRecordedQuestJournalClientState Open(Clock? clock=null){var s=new NewRecordedQuestJournalClientState(clock);s.Activate(context,NewRecordedQuestLogProtocol.Mode,H('b'),definitions);return s;}
NewRecordedQuestLogReply Reply(NewRecordedQuestLogRequest request,NewRecordedQuestLogRow[]? rows=null,long revision=8,string? hash=null,NewRecordedQuestLogOwner? scopeOwner=null)=>new(1,NewRecordedQuestLogProtocol.Mode,request.RequestId,request.ViewGeneration,true,"observed-recorded-quests",new(scopeOwner??request.Owner,revision,hash??H('c'),H('b')),rows??[]);
bool Receive(NewRecordedQuestJournalClientState s,NewRecordedQuestLogReply reply,NewRecordedQuestJournalContext? c=null)=>s.Receive(ingress,c??context,true,NewRecordedQuestLogProtocol.EncodeReply(reply));
NewRecordedQuestLogRow Row(uint id,string category="Accepted",int progress=0)=>new(id,id is 1205 or 1208?"Kill":id is 1206 or 1209?"Guide":"Talk",category,progress,id is 1205 or 1208?3:1,H('a'),category=="Completed","NEW合成存档事实，仅测试无实际角色历史");
{
 var s=Open();var q=s.Read(context)!;Check(q.RequestId>0&&q.ViewGeneration>0&&s.IsOpen&&s.Pending,"explicit current view issues one readonly flight");Check(s.Read(context) is null,"duplicate pending read refused");Check(Receive(s,Reply(q)),"actual codec valid empty accepted");Check(s.Display(context) is{Rows.Length:0}&&s.Status=="Confirmed","confirmed initialized empty distinct from unknown");Check(!NewRecordedQuestLogProtocol.ReplyShape(Reply(q) with{Scope=null}),"accepted missing partition scope cannot fake empty");
}
foreach(uint id in Enumerable.Range(1204,6).Select(x=>(uint)x))foreach(string phase in new[]{"Accepted","AwaitingSubmit","Completed"})
{
 var s=Open();var q=s.Read(context)!;int count=id is 1205 or 1208?3:1;var row=Row(id,phase,phase=="Accepted"?0:count);Check(Receive(s,Reply(q,[row])),"real codec/state synthetic phase "+id+phase);Check(s.Display(context)!.Rows.Single()==row,"exact stored fact preserved "+id+phase);Check(s.Title(id)=="来源任务"+id,"static title separate from server phase "+id+phase);
}
foreach(int progress in new[]{1,2}){var s=Open();var q=s.Read(context)!;Check(Receive(s,Reply(q,[Row(1205,progress:progress)])),"stored kill progress not recomputed "+progress);}
{
 var s=Open();var q=s.Read(context)!;var c=context with{Owner=owner with{WorldRevision=101}};Check(Receive(s,Reply(q,[Row(1204)]),c),"same-entry movement permits as-of reply");Check(s.Display(c) is not null,"walking keeps as-of facts without capability");
}
foreach(var badOwner in new[]{owner with{CharacterId="different"},owner with{ConnectionGeneration=8},owner with{MapId=3},owner with{MapEpoch=10},owner with{LifeSequence=3},owner with{WorldRevision=101}})
{
 var s=Open();var q=s.Read(context)!;Reject(()=>Receive(s,Reply(q,scopeOwner:badOwner)),"reply wrong owner/future scope rejects "+badOwner);Check(!s.IsOpen&&s.Status=="Faulted","bad matching reply retires page");
}
foreach(var changed in new[]{context with{Transport=new object()},context with{LocalGeneration=4},context with{ReceiveGeneration=5},context with{Owner=owner with{CharacterId="different"}},context with{Owner=owner with{MapEpoch=10}},context with{Owner=owner with{LifeSequence=3}}})
{
 var s=Open();var q=s.Read(context)!;Check(!Receive(s,Reply(q),changed)&&!s.IsOpen&&s.Display(changed) is null,"changed lifecycle retires pending and display");
}
{
 var s=Open();var q=s.Read(context)!;Check(!s.Receive(ingress,context,false,Encoding.UTF8.GetBytes("bad"))&&s.Pending,"retired receive lease drops before malformed decode");Check(!s.Receive(ingress with{Transport=new object()},context,true,Encoding.UTF8.GetBytes("bad"))&&s.Pending,"foreign transport drops before decode");s.Close();Check(!s.Receive(ingress,context,true,Encoding.UTF8.GetBytes("bad"))&&!s.IsOpen,"closed page ignores malformed late packet without reopen");
 s.Activate(context,NewRecordedQuestLogProtocol.Mode,H('b'),definitions);var q2=s.Read(context)!;Check(q2.RequestId>q.RequestId&&q2.ViewGeneration>q.ViewGeneration,"reopen has new view and request");Check(!Receive(s,Reply(q))&&s.Pending,"late old reply cannot cover new flight");Check(!Receive(s,Reply(q2) with{ViewGeneration=q.ViewGeneration})&&s.Pending,"wrong view reply cannot cover new flight");Check(Receive(s,Reply(q2)),"new matching flight succeeds after old ignored");
}
foreach(string bad in new[]{"deployment","definition","code"})
{
 var s=Open();var q=s.Read(context)!;var r=Reply(q,[Row(1204)]);r=bad switch{"deployment"=>r with{Scope=r.Scope! with{DeploymentSha256=H('d')}},"definition"=>r with{Rows=[Row(1204) with{DefinitionSourceSha256=H('d')}]},_=>r with{Code="another"}};Reject(()=>Receive(s,r),"wrong "+bad+" rejected");
}
foreach(string bad in new[]{"lower","same-hash-conflict","same-row-conflict","new-reuses-hash"})
{
 var s=Open();var q=s.Read(context)!;Receive(s,Reply(q,[Row(1204)]));s.Close();s.Activate(context,NewRecordedQuestLogProtocol.Mode,H('b'),definitions);var next=s.Read(context)!;
 var r=bad switch{"lower"=>Reply(next,[Row(1204)],7,H('d')),"same-hash-conflict"=>Reply(next,[Row(1204)],8,H('d')),"same-row-conflict"=>Reply(next,[],8),_=>Reply(next,[Row(1204)],9)};Reject(()=>Receive(s,r),"root floor across close "+bad);Reject(()=>s.Activate(context,NewRecordedQuestLogProtocol.Mode,H('b'),definitions),"same-entry fault cannot be reset by reopen");
}
{
 var s=Open();var q=s.Read(context)!;Receive(s,Reply(q,[Row(1204)]));var q2=s.Read(context)!;Check(Receive(s,Reply(q2,[Row(1204,"Completed",1)],9,H('d'))),"higher committed root can update recorded phase");Check(s.Display(context)!.Rows[0].RewardReceiptVerified,"completed requires verified receipt flag no XP inference");
 var q3=s.Read(context)!;Check(Receive(s,new(1,NewRecordedQuestLogProtocol.Mode,q3.RequestId,q3.ViewGeneration,false,"unsupported_or_unknown",null,[]))&&s.Display(context) is null&&s.Status=="Unavailable","missing or contradicted partition is unavailable not empty");
}
{
 var clock=new Clock();var s=Open(clock);var q=s.Read(context)!;clock.Now=10000;Check(!Receive(s,Reply(q))&&s.Status=="TimedOut"&&!s.Pending,"10s boundary rejects late reply");Check(s.Display(context) is null,"timeout has no confirmed empty row");var next=s.Read(context)!;s.Failed(next.RequestId);Check(s.Status=="Unavailable"&&!s.Pending,"read transport failure explicit unavailable no retry");
}
foreach(var row in new[]{Row(1204) with{ExecutionEnabled=true},Row(1204) with{QuestId=1210},Row(1205,progress:3),Row(1204,"Completed",0),Row(1204,"Completed",1) with{RewardReceiptVerified=false},Row(1206) with{Primitive="Talk"}})Check(!NewRecordedQuestLogProtocol.RowShape(row),"malformed row shape refused "+row.QuestId+row.Category+row.Progress);
{
 var s=Open();var q=s.Read(context)!;Check(!NewRecordedQuestLogProtocol.ReplyShape(Reply(q,[Row(1204),Row(1204)])),"duplicate quest rows rejected");Check(!NewRecordedQuestLogProtocol.ReplyShape(Reply(q,[Row(1207),Row(1204)])),"unsorted rows rejected");Check(!NewRecordedQuestLogProtocol.ReplyShape(Reply(q) with{ExecutionEnabled=true}),"reply cannot grant execution");var bytes=NewRecordedQuestLogProtocol.EncodeReply(Reply(q));string text=Encoding.UTF8.GetString(bytes);Reject(()=>NewRecordedQuestLogProtocol.DecodeReply(Encoding.UTF8.GetBytes(text.Replace("\"version\":1","\"version\":1,\"version\":1"))),"duplicate JSON fields rejected");Reject(()=>NewRecordedQuestLogProtocol.DecodeReply(Encoding.UTF8.GetBytes(text[..^1]+",\"capability\":\"x\"}")),"unmapped capability field rejected");
}
// Current v2 contract: six exact definitions, never silently accept legacy five.
foreach(var bad in new[]{definitions.Take(5).ToArray(),definitions.Append(definitions[0]).ToArray(),definitions.Take(5).Append(definitions[0]).ToArray(),definitions.Take(5).Append(definitions[5] with{QuestId=1210}).ToArray()})
 Reject(()=>new NewRecordedQuestJournalClientState().Activate(context,NewRecordedQuestLogProtocol.Mode,H('b'),bad),"current activation rejects incomplete duplicate or out-of-range definitions");
{
 var s=Open();var q=s.Read(context)!;var rows=Enumerable.Range(1204,6).Select(i=>Row((uint)i)).ToArray();
 Check(Receive(s,Reply(q,rows)),"full six-row current reply accepted");Check(s.Display(context)!.Rows.Select(r=>r.QuestId).SequenceEqual(Enumerable.Range(1204,6).Select(i=>(uint)i)),"all six current task identities preserved");
 Check(!NewRecordedQuestLogProtocol.RowShape(Row(1209) with{Primitive="Talk"}),"1209 requires Guide primitive");
 Check(!NewRecordedQuestLogProtocol.ReplyShape(Reply(q,rows.Append(Row(1210)).ToArray())),"seventh task cannot extend current protocol");
 var unknown=Row(1209,"UnsupportedOrUnknown",-1);var next=s.Read(context)!;
 Check(Receive(s,Reply(next,[unknown],9,H('d'))),"1209 unsupported record stays explicitly unknown");Check(s.Display(context)!.Rows.Single().Category=="UnsupportedOrUnknown"&&!s.Display(context)!.ExecutionEnabled,"unknown 1209 grants no execution");
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks=labels.Count,scope="actual new readonly state and Shared codec; all records and identities synthetic, no Host/Store/Main, no task authority",labels}));
sealed class Clock:TimeProvider{public long Now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Now;}

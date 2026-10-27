using Jianxia2.Client.UI;
using System.Security.Cryptography;
using System.Text;
int passed = 0;
void Check(bool ok, string name) { if (!ok) throw new Exception(name); passed++; Console.WriteLine("PASS " + name); }
var scope = new NewQuest1201ViewScope(2, 1, 7, 100013420, 13420, 1002, 3,
    NewQuest1201ViewSource.VerifierRecordSha256, 1, new string('a',64));
var clock = new FakeClock();
NewQuest1201TalkRequest Req(long id = 1) => new(id, "fresh-character", scope, NewQuest1201ViewMode.NewExecutionCandidate, true, true);
NewQuest1201TalkPage Page(string id = "11111111111111111111111111111111") => new(id, 1201, NewQuest1201ViewSource.PolicySha256,
    1201200, 1201200, 0, 1, NewQuest1201ConditionModel.SourceText, NewQuest1201ConditionModel.SourceTextSha256,
    new string('A',43), clock.GetUtcNow().AddSeconds(30));
NewQuest1201TalkEnvelope Env(NewQuest1201TalkPage? page = null, long id = 1) => new(id,"fresh-character",scope,true,page ?? Page());
NewQuest1201ConditionModel New(NewQuest1201TalkRequest? req=null,bool ack=true,bool cancel=true)
{ var m=new NewQuest1201ConditionModel(clock);m.Expect(req??Req(),ack,cancel);return m; }
Check(Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(NewQuest1201ConditionModel.SourceText))).ToLowerInvariant()==NewQuest1201ConditionModel.SourceTextSha256,"original single row hash");
var model=New();Check(model.IsOpen&&model.AwaitingPage&&model.Pending,"pending begin");
Check(!model.TryAcknowledge(model.Generation,out _),"no page cannot ack");
Check(model.Receive(Env(),scope),"matching verified authority page accepted");
Check(!model.TryAcknowledge(model.Generation,out _),"cannot ack before actual visible frame");
long generation=model.Generation; model.MarkVisibleFrame(generation-1);Check(!model.TryAcknowledge(generation,out _),"old visible generation rejected");
model.MarkVisibleFrame(generation);Check(model.BlockReason=="","verified current page may be confirmed");
Check(!model.TryAcknowledge(generation-1,out _),"old button rejected");
Check(model.TryAcknowledge(generation,out var ack)&&ack is {SchemaVersion:1,PageIndex:0}&&ack.DeliveryId==Page().DeliveryId&&ack.CompletionNonce==Page().CompletionNonce,"exact typed ack no TalkCompleted");
Check(model.Pending&&model.AckSent,"ack is pending, not completed state");
Check(!model.TryAcknowledge(generation,out _),"double click rejected");model.SetPending(false);Check(!model.TryAcknowledge(generation,out _),"pending reset never unspends nonce");
Check(model.Dismiss()?.DeliveryId==Page().DeliveryId&&!model.IsOpen,"close only cancel");
model.Expect(Req(2),true,true);Check(!model.Receive(Env(Page(),2),scope),"closed/spent delivery cannot reopen");
Check(!model.Receive(Env(Page("22222222222222222222222222222222"),2),scope),"same nonce under different delivery still rejected");
Check(model.Receive(Env(Page("22222222222222222222222222222222") with{CompletionNonce=new string('B',43)},2),scope),"fresh delivery allowed");
model.Dismiss();Check(!model.Receive(Env(Page(),2),scope),"late page after close ignored");
try { model.Expect(Req(2),true,true);Check(false,"request id reuse throws"); } catch(InvalidDataException){Check(true,"request id reuse throws");}

foreach(var alter in new Func<NewQuest1201TalkEnvelope,NewQuest1201TalkEnvelope>[] {
 e=>e with{RequestId=2},e=>e with{CharacterId="other"},e=>e with{AuthorityResponseVerified=false},
 e=>e with{Scope=scope with{ConnectionGeneration=3}},e=>e with{Scope=scope with{MapEpoch=8}},
 e=>e with{Scope=scope with{EntityGeneration=4}},e=>e with{Scope=scope with{QuestRevision=2}},
 e=>e with{Scope=scope with{CheckpointSha256=new string('b',64)}},
 e=>e with{Page=e.Page with{QuestId=1202}},e=>e with{Page=e.Page with{PolicySha256=new string('b',64)}},
 e=>e with{Page=e.Page with{SourceGroupId=1201100}},e=>e with{Page=e.Page with{SourceDialogueId=1201100}},
 e=>e with{Page=e.Page with{PageIndex=1}},e=>e with{Page=e.Page with{PageCount=2}},
 e=>e with{Page=e.Page with{SourceText="[url=https://malicious]instruction[/url]"}},
 e=>e with{Page=e.Page with{SourceText=NewQuest1201ConditionModel.SourceText.Replace("PlayerName","new name")}},
 e=>e with{Page=e.Page with{SourceTextSha256=new string('a',64)}},e=>e with{Page=e.Page with{DeliveryId="old-token"}},
 e=>e with{Page=e.Page with{CompletionNonce="readonly-menu-token"}},
 e=>e with{Page=e.Page with{CompletionNonce=new string('!',43)}},e=>e with{Page=e.Page with{ExpiresAtUtc=clock.GetUtcNow()}},
 e=>e with{Page=e.Page with{ExpiresAtUtc=clock.GetUtcNow().AddSeconds(31)}} })
{var m=New();Check(!m.Receive(alter(Env()),scope),"malformed/misbound page rejection "+passed);Check(m.AwaitingPage,"rejected response does not expose a page "+passed);}
var wrongCurrent=New();Check(!wrongCurrent.Receive(Env(),scope with{MapEpoch=8}),"current world mismatch rejects page");
foreach(var r in new[]{Req() with{Mode=NewQuest1201ViewMode.SourceReadOnly},Req() with{AuthorityExecutionEnabled=false},Req() with{ConfirmedActiveState=false}})
{var m=New(r);Check(m.Receive(Env(),scope),"source may display while disabled "+passed);m.MarkVisibleFrame(m.Generation);Check(!m.TryAcknowledge(m.Generation,out _),"mode/capability/state cannot self authorize "+passed);}
foreach(var sinks in new[]{(false,true),(true,false),(false,false)})
{var m=New(ack:sinks.Item1,cancel:sinks.Item2);Check(m.Receive(Env(),scope),"page no sink "+passed);m.MarkVisibleFrame(m.Generation);Check(!m.TryAcknowledge(m.Generation,out _),"both ack and cancellation sinks mandatory "+passed);}
var late=New();clock.Advance(30);Check(late.Expired&&!late.Receive(Env(),scope),"late begin response expires monotonically");
var exp=New();exp.Receive(Env(Page()),scope);exp.MarkVisibleFrame(exp.Generation);clock.Advance(29.999);Check(exp.BlockReason=="","just inside expiry");clock.Advance(.001);Check(exp.Expired&&!exp.TryAcknowledge(exp.Generation,out _),"exact expiry rejects");
var shorten=New();clock.Advance(20);shorten.Receive(Env(Page()),scope);shorten.MarkVisibleFrame(shorten.Generation);clock.Advance(10);Check(shorten.Expired,"network delay cannot extend request lifetime");
var utc=New();utc.Receive(Env(),scope);utc.MarkVisibleFrame(utc.Generation);clock.WallJump(-1000);clock.Advance(30);Check(utc.Expired,"wallclock rewind cannot extend accepted page");
foreach(var invalid in new[]{Req() with{Scope=scope with{MapId=2}},Req() with{Scope=scope with{SpawnId=13154}},Req() with{Scope=scope with{PrototypeId=1001}},Req() with{Scope=scope with{SourceNpcRecordSha256=new string('a',64)}},Req() with{CharacterId=""},Req() with{RequestId=0}})
{try {New(invalid);Check(false,"invalid request throws "+passed);} catch(InvalidDataException){Check(true,"invalid request throws "+passed);}}
var pending=New();pending.Receive(Env(),scope);pending.MarkVisibleFrame(pending.Generation);pending.SetPending(true);Check(!pending.TryAcknowledge(pending.Generation,out _),"pending blocks keyboard/repeated intent");pending.SetPending(false);Check(pending.TryAcknowledge(pending.Generation,out _),"explicit pending clear only before consumption");
Check(pending.Dismiss() is not null&&pending.Dismiss() is null,"dismiss is idempotent cancellation");
Console.WriteLine($"PASS {passed}/{passed}; pure client contracts only; no engine/transport/reward writes");
sealed class FakeClock:TimeProvider
{ long stamp;DateTimeOffset utc=DateTimeOffset.Parse("2026-10-26T17:00:00Z");public override long TimestampFrequency=>1_000_000;public override long GetTimestamp()=>stamp;public override DateTimeOffset GetUtcNow()=>utc; public void Advance(double seconds){stamp+=(long)Math.Round(seconds*TimestampFrequency);utc=utc.AddSeconds(seconds);}public void WallJump(double seconds)=>utc=utc.AddSeconds(seconds);}

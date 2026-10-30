using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
int checks=0;void Check(bool ok,string text){if(!ok)throw new Exception($"FAIL {checks+1} {text}");Console.WriteLine($"PASS {++checks} {text}");}
bool Bad(Action action){try{action();return false;}catch(InvalidDataException){return true;}}
string Id()=>Guid.NewGuid().ToString("N");
var directory=Id();var session=Id();var row=new NewCharacterDirectoryRow(Id(),"actual-character-one","原有角色",1,NewNamedCharacterNamePolicy.Id);
var listing=new NewCharacterDirectoryListing(directory,1,[row]);
byte[] Bytes(NewCharacterLobbyResult result)=>JsonSerializer.SerializeToUtf8Bytes(result,NewConfiguredWorldContract.Json);
NewCharacterLobbyResult Reply(NewCharacterLobbyRequest r,bool accepted,string code,NewCharacterDirectoryListing? list=null,NewCharacterCreationOutcome? creation=null,NewCharacterLobbySelectionResult? select=null)=>new(1,NewOrdinaryCharacterLobbyProtocol.Mode,r.RequestId,r.Operation,accepted,code,session,list,creation,select);
(List<NewCharacterLobbyRequest> sent,NewNamedLobbyWireClient client,object lease) Setup(){var sent=new List<NewCharacterLobbyRequest>();var client=new NewNamedLobbyWireClient((_,r)=>sent.Add(r));object lease=new();client.Authenticate(lease,new string('a',64));Check(sent.Single().RequestId==1,"authentication begins exact stream sequence1");Check(client.Admit(lease,Bytes(Reply(sent[0],true,"authenticated",listing)))&&client.IsAuthenticated,"strict authenticated directory admitted");return(sent,client,lease);}
void Create(NewNamedLobbyWireClient client,string name="真名字",int career=2){client.State.ShowCreator();client.State.Creator.RequestCreate(client.State.Creator.Current!,career,name);}
var (sent,c,l)=Setup();Create(c);var create=sent.Last();
Check(create.Operation==NewCharacterLobbyOperation.ConfirmCreate&&create.Name=="真名字"&&create.Career==2&&create.Credential is null&&create.DirectoryRevision==1,"exact raw create packet omits management credential after auth");
Check(c.Admit(l,Bytes(Reply(create,false,"create_rejected")))&&c.State.PendingMutation is null,"exact authoritative preConfirm rejection settles only current fresh mutation");
Create(c,"第二名字");var second=sent.Last();Check(second.RequestId>create.RequestId&&second.OperationId!=create.OperationId,"corrected creation receives independent monotonic request");
Check(!c.Admit(l,Bytes(Reply(create,false,"create_rejected")))&&c.State.PendingMutation!.Name=="第二名字","late first rejection cannot settle later create");
Check(c.Admit(l,Bytes(Reply(second,false,"outcome_unknown")))&&!c.IsAuthenticated&&c.State.PendingMutation is not null,"uncertain Confirm keeps mutation and retires stream");
object next=new();c.Authenticate(next,new string('a',64));var auth=sent.Last();Check(c.Admit(next,Bytes(Reply(auth,true,"authenticated",listing))),"fresh authenticated stream resumes same directory");
Check(c.State.Selector.Current!.Phase==NewRoleSelectionPhase.OutcomeUnknown&&!c.State.Selector.CanSelect(c.State.Selector.Current,row.SlotId),"new transport/list does not unlock old create");
Check(!c.Admit(l,Bytes(Reply(second,true,"created",creation:new("Committed",directory,2,second.OperationId!.Value,row with{Name="第二名字",Career=2})))),"old transport commit not admitted into new owner");
c.State.RequestOutcome();var query=sent.Last();Check(query.Operation==NewCharacterLobbyOperation.Outcome&&query.OperationId==second.OperationId,"unknown create only queries exact original operation");
Check(c.Admit(next,Bytes(Reply(query,true,"observed",creation:new("NotFound",directory,1,query.OperationId!.Value,null))))&&c.State.PendingMutation is not null,"NotFound is not never-sent proof");
c.State.RequestOutcome();query=sent.Last();Check(c.Admit(next,Bytes(Reply(query,true,"observed",creation:new("Pending",directory,1,query.OperationId!.Value,null))))&&c.State.PendingMutation is not null,"Pending does not unlock create");
var made=new NewCharacterDirectoryRow(Id(),"actual-character-two","第二名字",2,NewNamedCharacterNamePolicy.Id);c.State.RequestOutcome();query=sent.Last();Check(c.Admit(next,Bytes(Reply(query,true,"observed",creation:new("Committed",directory,2,query.OperationId!.Value,made))))&&c.State.PendingMutation is null&&c.State.NeedsListing,"exact committed receipt reconciles once and demands actual refreshed listing");
Check(!c.Admit(next,Bytes(Reply(query,true,"observed",creation:new("Committed",directory,2,query.OperationId!.Value,made)))),"duplicate receipt cannot execute twice");
c.State.RequestList();var list=sent.Last();Check(c.Admit(next,Bytes(Reply(list,true,"listed",listing with{Revision=2,Rows=[row,made]}))),"read fresh append-only directory after commit");
c.State.ShowSelector();c.State.Selector.RequestSelect(c.State.Selector.Current!,made.SlotId);var select=sent.Last();Check(select.Name is null&&select.SlotId==made.SlotId&&select.DirectoryRevision==2,"selection submits exact opaque slot not name/path");
var selected=new NewCharacterLobbySelectionResult(Id(),directory,2,made);Check(c.Admit(next,Bytes(Reply(select,true,"selected_awaiting_gameplay_join",select:selected)))&&!c.EnteredWorld&&c.State.PendingMutation is not null,"selected reply is awaiting gameplay not entered or unlocked");
Check(c.State.RequestList() is null&&c.State.RequestOutcome() is null,"prepared handoff prevents sending further lobby commands on gameplay stream");
var handoff=c.AwaitingGameplay!;var normal=new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"account","display",new string('b',64),"");
Check(c.ConsumeGameplayJoin(new(),handoff,normal) is null,"different transport cannot consume selected handoff");
Check(Bad(()=>c.ConsumeGameplayJoin(next,handoff,normal with{AccessToken=new string('a',64)})),"management credential cannot become gameplay token");
var join=c.ConsumeGameplayJoin(next,handoff,normal)!;Check(join.DirectorySelectionId==selected.SelectionId&&join.AccessToken=="","one-use same-stream join uses selection id and empty access token");
Check(c.ConsumeGameplayJoin(next,handoff,normal) is null,"handoff cannot emit second join");
var position=new NewConfiguredWorldPosition(25,1000025,1,1,1,2);var joined=new NewConfiguredWorldJoinResult(true,"ok",new string('b',64),position){OrdinaryPlayerLifeCharacterId=made.CharacterId};
Check(!c.ObserveAdmittedGameplayJoin(new(),handoff,joined)&&!c.EnteredWorld,"old transport cannot report entry");
Check(Bad(()=>c.ObserveAdmittedGameplayJoin(next,handoff,joined with{OrdinaryPlayerLifeCharacterId=row.CharacterId}))&&!c.EnteredWorld,"wrong actual character cannot complete selection");
Check(c.ObserveAdmittedGameplayJoin(next,handoff,joined)&&c.EnteredWorld&&!c.IsAuthenticated&&c.State.Selector.Current is null,"already gameplay-admitted exact character retires lobby once");
Check(!c.ObserveAdmittedGameplayJoin(next,handoff,joined),"duplicate gameplay admission cannot reenter");
c.Disconnect(next);Check(!c.EnteredWorld&&!c.ObserveAdmittedGameplayJoin(next,handoff,joined),"disconnect clears entered flag and stale join cannot restore it");
object afterEntry=new();c.Authenticate(afterEntry,new string('a',64));Check(!c.EnteredWorld,"new authenticated transport never inherits previous entered state");
var (s2,c2,l2)=Setup();Create(c2);var r2=s2.Last();Check(Bad(()=>c2.Admit(l2,Bytes(Reply(r2,false,"selection_rejected"))))&&c2.State.PendingMutation is not null&&!c2.IsAuthenticated,"wrong rejection code/action faults transport not mutation success");
var (s3,c3,l3)=Setup();Create(c3);var r3=s3.Last();Check(Bad(()=>c3.Admit(l3,Bytes(Reply(r3,false,"create_rejected") with{SessionId=Id()})))&&c3.State.PendingMutation is not null,"wrong session rejection cannot settle create");
var (s4,c4,l4)=Setup();c4.State.Selector.RequestSelect(c4.State.Selector.Current!,row.SlotId);var r4=s4.Last();Check(c4.Admit(l4,Bytes(Reply(r4,false,"selection_rejected")))&&c4.State.PendingMutation is null,"exact preJoin selection rejection permits new lobby choice");
c4.State.ShowSelector();c4.State.Selector.RequestSelect(c4.State.Selector.Current!,row.SlotId);r4=s4.Last();Check(Bad(()=>c4.Admit(l4,Bytes(Reply(r4,true,"selected_awaiting_gameplay_join",select:new(Id(),directory,1,row with{Name="假的名字"})))))&&!c4.EnteredWorld&&c4.State.PendingMutation is not null,"selected payload cannot replace actual listed character");
var (s5,c5,l5)=Setup();var localRead=c5.State.RequestList()!;var oldList=s5.Last();c5.State.AmbiguousFailure(localRead);Create(c5);Check(!c5.Admit(l5,Bytes(Reply(oldList,true,"listed",listing)))&&c5.State.PendingMutation is not null,"late readonly listing cannot settle following mutation");
var (s6,c6,l6)=Setup();Create(c6);var r6=s6.Last();c6.State.AmbiguousFailure(c6.State.PendingMutation!);Check(c6.Admit(l6,Bytes(Reply(r6,false,"create_rejected")))&&c6.State.PendingMutation is not null,"conservative unknown mutation not reset by preConfirm reply classification");

var (rs,rc,rl)=Setup();Create(rc);var rcreate=rs.Last();rc.State.RequestOutcome();var oldOutcome=rs.Last();var rmade=new NewCharacterDirectoryRow(Id(),"retired-made","真名字",2,NewNamedCharacterNamePolicy.Id);
Check(rc.Admit(rl,Bytes(Reply(rcreate,true,"created",creation:new("Committed",directory,2,rcreate.OperationId!.Value,rmade)))),"actual matched Create receipt explicitly retires its prior read");
Check(rc.TakeRetiredReadonlyTimeouts(new()).Length==0,"different transport cannot drain exact local retirement bookkeeping");
Check(rc.TakeRetiredReadonlyTimeouts(rl).SequenceEqual(new[]{oldOutcome.RequestId})&&rc.TakeRetiredReadonlyTimeouts(rl).Length==0,"exact retired Outcome timeout notified once before any late reply");
rc.State.RequestList();var requiredList=rs.Last();rc.Admit(rl,Bytes(Reply(requiredList,true,"listed",listing with{Revision=2,Rows=[row,rmade]})));rc.State.ShowSelector();rc.State.Selector.RequestSelect(rc.State.Selector.Current!,rmade.SlotId);var newSelect=rc.State.PendingMutation;
Check(rc.AdmitWithDisposition(rl,Bytes(Reply(oldOutcome,true,"observed",creation:new("Committed",directory,2,rcreate.OperationId.Value,rmade))))==NewNamedLobbyReplyDisposition.RetiredReadonly&&ReferenceEquals(rc.State.PendingMutation,newSelect),"late exact Outcome has explicit readonly disposition and leaves new Select unresolved");
Check(rc.TakeRetiredReadonlyTimeouts(rl).Length==0&&rc.AdmitWithDisposition(rl,Bytes(Reply(oldOutcome,true,"observed",creation:new("Committed",directory,2,rcreate.OperationId.Value,rmade))))==NewNamedLobbyReplyDisposition.Ignored,"duplicate retired read is ignored, not repeated timeout proof");
var (ps,pc,pl)=Setup();Create(pc);var pre=ps.Last();pc.State.RequestOutcome();var preRead=ps.Last();pc.Admit(pl,Bytes(Reply(pre,false,"create_rejected")));Check(pc.TakeRetiredReadonlyTimeouts(pl).SequenceEqual(new[]{preRead.RequestId}),"exact preConfirm rejection also explicitly retires its own read timer");Create(pc,"另一名字");var freshMutation=pc.State.PendingMutation;Check(pc.AdmitWithDisposition(pl,Bytes(Reply(preRead,true,"observed",creation:new("NotFound",directory,1,pre.OperationId!.Value,null))))==NewNamedLobbyReplyDisposition.RetiredReadonly&&ReferenceEquals(freshMutation,pc.State.PendingMutation),"late NotFound for definitively rejected old creation cannot clear next creation");
var (fs,fc,fl)=Setup();var manuallyRetired=fc.State.RequestList()!;var ignoredRead=fs.Last();fc.State.AmbiguousFailure(manuallyRetired);Create(fc);var keep=fc.State.PendingMutation;Check(fc.AdmitWithDisposition(fl,Bytes(Reply(ignoredRead,true,"listed",listing)))==NewNamedLobbyReplyDisposition.Ignored&&fc.TakeRetiredReadonlyTimeouts(fl).Length==0&&ReferenceEquals(keep,fc.State.PendingMutation),"arbitrary state Admit false is NOT transport retirement proof");
foreach(string mismatch in new[]{"session","operation","directory"})
{
 var (bs,bc,bl)=Setup();Create(bc);var bcreate=bs.Last();bc.State.RequestOutcome();var bread=bs.Last();var bmade=rmade with{SlotId=Id(),CharacterId="bad-scope-"+mismatch};bc.Admit(bl,Bytes(Reply(bcreate,true,"created",creation:new("Committed",directory,2,bcreate.OperationId!.Value,bmade))));bc.TakeRetiredReadonlyTimeouts(bl);bc.State.RequestList();bc.Admit(bl,Bytes(Reply(bs.Last(),true,"listed",listing with{Revision=2,Rows=[row,bmade]})));bc.State.ShowSelector();bc.State.Selector.RequestSelect(bc.State.Selector.Current!,bmade.SlotId);var held=bc.State.PendingMutation;
 var wrong=Reply(bread,true,"observed",creation:new("Committed",directory,2,bcreate.OperationId.Value,bmade));
 wrong=mismatch switch{"session"=>wrong with{SessionId=Id()},"operation"=>wrong with{Operation=NewCharacterLobbyOperation.List,Code="listed",Creation=null,Listing=listing},_=>wrong with{Creation=wrong.Creation! with{DirectoryId=Id()}}};
 Check(Bad(()=>bc.AdmitWithDisposition(bl,Bytes(wrong)))&&!bc.IsAuthenticated&&ReferenceEquals(held,bc.State.PendingMutation),"retired-read "+mismatch+" mismatch faults without settling new Select");
 Check(bc.TakeRetiredReadonlyTimeouts(bl).Length==0,"disconnect clears retired bookkeeping without a new owner proof");
}
Console.WriteLine($"LOBBY_WIRE_CLIENT {checks} PASS; actual shared codec, synthetic transport, not Main/TCP/root selection");

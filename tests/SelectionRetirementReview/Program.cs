using System.Text.Json;using Jianxia2.Shared.ConfiguredWorld;using Jianxia2.Client.Business;using Jianxia2.Client.UI;
int checks=0;void Check(bool x,string t){if(!x)throw new Exception($"FAIL {checks+1} {t}");Console.WriteLine($"PASS {++checks} {t}");}
string Id()=>Guid.NewGuid().ToString("N");byte[] Bytes(NewCharacterLobbyResult r)=>JsonSerializer.SerializeToUtf8Bytes(r,NewConfiguredWorldContract.Json);
bool Bad(Action action){try{action();return false;}catch(InvalidDataException){return true;}}
var directory=Id();var row=new NewCharacterDirectoryRow(Id(),"real-root-character","合法角色",2,NewNamedCharacterNamePolicy.Id);var listing=new NewCharacterDirectoryListing(directory,1,[row]);
NewCharacterLobbyResult Auth(NewCharacterLobbyRequest r,string session,NewCharacterSelectionRetirementProof? proof=null)=>new(1,NewOrdinaryCharacterLobbyProtocol.Mode,r.RequestId,r.Operation,true,"authenticated",session,listing){RetiredSelection=proof};
(List<NewCharacterLobbyRequest> sent,NewNamedLobbyWireClient client,object oldLease,string oldSession,NewNamedLobbyRequest request) UnknownSelect(bool selected=false)
{
 var sent=new List<NewCharacterLobbyRequest>();var c=new NewNamedLobbyWireClient((_,p)=>sent.Add(p));var l=new object();var session=Id();c.Authenticate(l,new string('a',64));c.Admit(l,Bytes(Auth(sent.Last(),session)));c.State.ShowSelector();c.State.Selector.RequestSelect(c.State.Selector.Current!,row.SlotId);var local=c.State.PendingMutation!;var packet=sent.Last();
 if(selected)c.Admit(l,Bytes(new(1,NewOrdinaryCharacterLobbyProtocol.Mode,packet.RequestId,packet.Operation,true,"selected_awaiting_gameplay_join",session,Selection:new(Id(),directory,1,row))));
 c.Disconnect(l);return(sent,c,l,session,local);
}
NewCharacterSelectionRetirementProof Proof(NewCharacterSelectionRetirementRequest h,string session)=>new(h.Version,h.Mode,h.DirectoryId,h.DirectoryRevision,h.SessionId,h.SelectRequestId,h.SlotId,session);
foreach(bool selected in new[]{false,true})
{
 var (sent,c,old,oldSession,pending)=UnknownSelect(selected);var oldPacket=sent.Last();var next=new object();var nextSession=Id();c.Authenticate(next,new string('a',64));var auth=sent.Last();var hint=auth.RetireSelection!;
 Check(hint is not null&&hint.SessionId==oldSession&&hint.SelectRequestId==oldPacket.RequestId&&hint.DirectoryRevision==1&&hint.SlotId==row.SlotId,"new Auth carries exact old wire scope, not local Sequence");
 Check(c.Admit(next,Bytes(Auth(auth,nextSession,Proof(hint!,nextSession))))&&c.State.PendingMutation is null&&!c.EnteredWorld,"retirement unlocks exact old Select without pretending current world entry");
 c.State.ShowSelector();var snap=c.State.Selector.Current!;Check(c.State.Selector.CanSelect(snap,row.SlotId),"fresh authenticated selector is usable only after exact proof");c.State.Selector.RequestSelect(snap,row.SlotId);var fresh=c.State.PendingMutation;
 Check(!c.Admit(old,Bytes(new(1,NewOrdinaryCharacterLobbyProtocol.Mode,oldPacket.RequestId,oldPacket.Operation,true,"selected_awaiting_gameplay_join",oldSession,Selection:new(Id(),directory,1,row))))&&ReferenceEquals(c.State.PendingMutation,fresh),"late retired transport success cannot settle fresh Select");
 Check(!c.Admit(next,Bytes(Auth(auth,nextSession,Proof(hint!,nextSession))))&&ReferenceEquals(c.State.PendingMutation,fresh),"duplicate Auth proof cannot settle new Select");
}
{
 var (sent,c,_,_,pending)=UnknownSelect();var next=new object();c.Authenticate(next,new string('a',64));c.Admit(next,Bytes(Auth(sent.Last(),Id())));Check(ReferenceEquals(c.State.PendingMutation,pending)&&c.State.Selector.Current!.Phase==NewRoleSelectionPhase.OutcomeUnknown,"Auth without proof preserves unknown selection");c.State.RequestList();var list=sent.Last();c.Admit(next,Bytes(new(1,NewOrdinaryCharacterLobbyProtocol.Mode,list.RequestId,list.Operation,true,"listed",GetSession(c),listing)));Check(ReferenceEquals(c.State.PendingMutation,pending),"ordinary listing cannot replace retirement proof");
}
string GetSession(NewNamedLobbyWireClient c)=>(string)typeof(NewNamedLobbyWireClient).GetField("session",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(c)!;
foreach(string field in new[]{"version","mode","directory","revision","oldsession","request","slot","newsession"})
{
 var (sent,c,_,_,pending)=UnknownSelect();var next=new object();var session=Id();c.Authenticate(next,new string('a',64));var auth=sent.Last();var p=Proof(auth.RetireSelection!,session);p=field switch{"version"=>p with{Version=2},"mode"=>p with{Mode="wrong"},"directory"=>p with{DirectoryId=Id()},"revision"=>p with{DirectoryRevision=0},"oldsession"=>p with{RetiredSessionId=Id()},"request"=>p with{SelectRequestId=99},"slot"=>p with{SlotId=Id()},_=>p with{AuthenticatedSessionId=Id()}};
 Check(Bad(()=>c.Admit(next,Bytes(Auth(auth,session,p))))&&ReferenceEquals(c.State.PendingMutation,pending)&&!c.IsAuthenticated,"mismatched proof "+field+" rejected without settling unknown");
}
{
 var sent=new List<NewCharacterLobbyRequest>();var c=new NewNamedLobbyWireClient((_,p)=>sent.Add(p));var old=new object();c.Authenticate(old,new string('a',64));c.Admit(old,Bytes(Auth(sent.Last(),Id())));c.State.ShowCreator();c.State.Creator.RequestCreate(c.State.Creator.Current!,2,"新角色");var pending=c.State.PendingMutation;c.Disconnect(old);var next=new object();c.Authenticate(next,new string('a',64));var a=sent.Last();Check(a.RetireSelection is null,"CreateUnknown never supplies Select retirement hint");var session=Id();var bogus=Proof(new(1,NewOrdinaryCharacterLobbyProtocol.SelectionRetirementMode,directory,1,Id(),2,row.SlotId),session);Check(Bad(()=>c.Admit(next,Bytes(Auth(a,session,bogus))))&&ReferenceEquals(c.State.PendingMutation,pending),"unexpected proof cannot unlock unrelated CreateUnknown");
}
{
 var sent=new List<NewCharacterLobbyRequest>();var c=new NewNamedLobbyWireClient((_,p)=>sent.Add(p));var old=new object();var session=Id();c.Authenticate(old,new string('a',64));c.Admit(old,Bytes(Auth(sent.Last(),session)));c.State.ShowSelector();c.State.Selector.RequestSelect(c.State.Selector.Current!,row.SlotId);var select=sent.Last();c.Admit(old,Bytes(new(1,NewOrdinaryCharacterLobbyProtocol.Mode,select.RequestId,select.Operation,false,"selection_rejected",session)));c.Disconnect(old);c.Authenticate(new object(),new string('a',64));Check(sent.Last().RetireSelection is null,"known preexecution rejected Select leaves no recovery hint");
}
{
 var sent=new List<NewCharacterLobbyRequest>();bool throwSelect=true;var c=new NewNamedLobbyWireClient((_,p)=>{sent.Add(p);if(throwSelect&&p.Operation==NewCharacterLobbyOperation.Select)throw new IOException("ambiguous_partial_write");});var old=new object();var session=Id();c.Authenticate(old,new string('a',64));c.Admit(old,Bytes(Auth(sent.Last(),session)));c.State.ShowSelector();try{c.State.Selector.RequestSelect(c.State.Selector.Current!,row.SlotId);}catch(IOException){}
 var pending=c.State.PendingMutation;Check(pending is not null&&!c.IsAuthenticated,"throwing Select send preserves uncertain mutation, not a no-send proof");throwSelect=false;var next=new object();var nextSession=Id();c.Authenticate(next,new string('a',64));var auth=sent.Last();Check(auth.RetireSelection is not null&&auth.RetireSelection.SessionId==session,"recovery scope was registered before ambiguous transport call");c.Admit(next,Bytes(Auth(auth,nextSession,Proof(auth.RetireSelection!,nextSession))));Check(c.State.PendingMutation is null&&!c.EnteredWorld,"only later exact server retirement proof can settle send uncertainty");
}
{
 var (sent,c,_,_,pending)=UnknownSelect();var next=new object();var session=Id();c.Authenticate(next,new string('a',64));var auth=sent.Last();var validProof=Proof(auth.RetireSelection!,session);var altered=Auth(auth,session,validProof) with{Listing=listing with{Rows=[row with{Name="不同名字"}]}};
 Check(Bad(()=>c.Admit(next,Bytes(altered)))&&ReferenceEquals(c.State.PendingMutation,pending)&&!c.IsAuthenticated,"exact valid retirement proof cannot bypass same-revision listing continuity");
}
{
 var (sent,c,_,_,pending)=UnknownSelect();NewCharacterSelectionRetirementRequest? first=null;
 for(int i=0;i<3;i++){var next=new object();c.Authenticate(next,new string('a',64));var auth=sent.Last();first??=auth.RetireSelection;Check(auth.RetireSelection==first&&c.Admit(next,Bytes(Auth(auth,Id())))&&ReferenceEquals(c.State.PendingMutation,pending),"repeated Auth without proof preserves exact original hint and unknown #"+i);c.Disconnect(next);}
}
Console.WriteLine($"PASS selection retirement client {checks}");

using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
int checks=0;void Check(bool b,string n){if(!b)throw new Exception(n);checks++;Console.WriteLine("PASS "+n);}
bool Bad(Action a){try{a();return false;}catch(InvalidDataException){return true;}catch(JsonException){return true;}}
string Id()=>Guid.NewGuid().ToString("N");string identity=new('a',64);
var row=new NewCharacterDirectoryRow(Id(),"selected-owner","实选角色",1,NewNamedCharacterNamePolicy.Id);
var listing=new NewCharacterDirectoryListing(Id(),1,[row]);
(NewNamedLobbyWireClient client,object lease,NewNamedLobbyHandoff handoff) Selected()
{
 var sent=new List<NewCharacterLobbyRequest>();var c=new NewNamedLobbyWireClient((_,r)=>sent.Add(r));object lease=new();string session=Id();
 byte[] Reply(NewCharacterLobbyRequest r,NewCharacterDirectoryListing? list=null,NewCharacterLobbySelectionResult? selection=null)=>JsonSerializer.SerializeToUtf8Bytes(new NewCharacterLobbyResult(1,NewOrdinaryCharacterLobbyProtocol.Mode,r.RequestId,r.Operation,true,selection is null?"authenticated":"selected_awaiting_gameplay_join",session,list,Selection:selection),NewConfiguredWorldContract.Json);
 c.Authenticate(lease,new string('b',64));Check(c.Admit(lease,Reply(sent.Single(),listing)),"actual_lobby_auth_codec");
 c.State.Selector.RequestSelect(c.State.Selector.Current!,row.SlotId);Check(c.Admit(lease,Reply(sent.Last(),selection:new(Id(),listing.DirectoryId,listing.Revision,row))),"actual_lobby_selected_codec");
 return(c,lease,c.AwaitingGameplay!);
}
NewMultiPartSelectionJoinReply Accepted()=>new(1,NewMultiPartEquipmentProtocol.Mode,NewMultiPartJoinCode.Accepted,identity,new(row.CharacterId,1,25,1,1,1,new string('c',64),null));
byte[] Bytes(NewMultiPartSelectionJoinReply r)=>NewMultiPartEquipmentProtocol.EncodeJoinReply(r);
NewConfiguredWorldJoinRequest Normal()=>new(1,NewConfiguredWorldContract.Profile,"local","新侠客",new string('d',64),"");
var(c,l,h)=Selected();Check(c.ConsumeMultiPartJoin(new object(),h,identity)is null,"wrong_transport_does_not_consume");
Check(Bad(()=>c.ConsumeMultiPartJoin(l,h,"bad")),"invalid_identity_not_consumed");
var request=c.ConsumeMultiPartJoin(l,h,identity)!;Check(NewMultiPartEquipmentProtocol.DecodeJoin(NewMultiPartEquipmentProtocol.EncodeJoin(request))==request&&request.SelectionId==h.SelectionId,"strict_request_exact_selection");
Check(c.ConsumeMultiPartJoin(l,h,identity)is null&&c.ConsumeGameplayJoin(l,h,Normal())is null,"one_shot_no_normal_fallback");
Check(!c.ObserveAdmittedGameplayJoin(l,h,null!),"multipart_cannot_admit_normal_gameplay");
Check(!c.ObserveMultiPartJoin(new object(),h,Bytes(Accepted()))&&!c.EnteredMultiPart,"wrong_reader_cannot_admit");
Check(c.ObserveMultiPartJoin(l,h,Bytes(Accepted()))&&c.EnteredMultiPart&&!c.EnteredWorld&&!c.IsAuthenticated&&c.AwaitingGameplay is null,"separate_multipart_capability_not_normal_world");
Check(!c.ObserveMultiPartJoin(l,h,Bytes(Accepted())),"accepted_replay_ignored");c.Disconnect(l);Check(!c.EnteredMultiPart&&!c.EnteredWorld,"disconnect_retires_mode");
var(n,nl,nh)=Selected();Check(n.ConsumeGameplayJoin(nl,nh,Normal())is not null,"normal_join_still_available");Check(n.ConsumeMultiPartJoin(nl,nh,identity)is null&&!n.ObserveMultiPartJoin(nl,nh,Bytes(Accepted())),"normal_handoff_cannot_admit_multipart");
foreach(var code in new[]{NewMultiPartJoinCode.Rejected,NewMultiPartJoinCode.OutcomeUnknown})
{
 var(x,xl,xh)=Selected();_=x.ConsumeMultiPartJoin(xl,xh,identity);Check(!x.ObserveMultiPartJoin(xl,xh,Bytes(new(1,NewMultiPartEquipmentProtocol.Mode,code,identity,null)))&&!x.EnteredMultiPart&&!x.IsAuthenticated&&x.State.PendingMutation is not null,"negative_or_unknown_retires_without_settling_selection");
}
foreach(string kind in new[]{"identity","character","malformed"})
{
 var(x,xl,xh)=Selected();_=x.ConsumeMultiPartJoin(xl,xh,identity);var r=Accepted();byte[] bytes=kind=="malformed"?"{}"u8.ToArray():Bytes(kind=="identity"?r with{SessionIdentity=new string('e',64)}:r with{State=r.State! with{CharacterId="another-owner"}});
 Check(Bad(()=>x.ObserveMultiPartJoin(xl,xh,bytes))&&!x.IsAuthenticated&&!x.EnteredMultiPart,"bad_"+kind+"_retires_transport");
}
var(old,ol,oh)=Selected();_=old.ConsumeMultiPartJoin(ol,oh,identity);old.Disconnect(ol);Check(!old.ObserveMultiPartJoin(ol,oh,Bytes(Accepted())),"late_after_disconnect_not_admitted");
Console.WriteLine($"MULTIPART_LOBBY_HANDOFF {checks} PASS; actual state and codecs, synthetic transport, no Host or Main activation");

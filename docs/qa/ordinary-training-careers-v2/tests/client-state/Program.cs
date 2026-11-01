using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
int count=0;void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine($"PASS {++count}: {label}");}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(InvalidDataException){rejected=true;}Check(rejected,label);}
string dir=Guid.NewGuid().ToString("N"),session=Guid.NewGuid().ToString("N");
NewCharacterDirectoryRow Row(int career)=>new(Guid.NewGuid().ToString("N"),"character-"+career,"训练侠客",career,NewOrdinaryCharacterDirectoryContract.NamePolicyId);
NewCharacterDirectoryListing Empty()=>new(dir,0,[]);
byte[] Encode(NewCharacterLobbyResult r)=>JsonSerializer.SerializeToUtf8Bytes(r,NewConfiguredWorldContract.Json);
Check(NewOrdinaryCharacterLobbyProtocol.Mode=="NEW-ordinary-training-careers-lobby-v2","exact new mode");
foreach(int career in new[]{1,2,3}){
 var sent=new List<NewNamedLobbyRequest>();var state=new NewNamedLobbyClientState(sent.Add);var owner=new object();state.BindAuthenticatedDirectory(owner,Empty());state.ShowCreator();var view=state.Creator.Current!;
 Check(state.Creator.CanCreate(view,career,"训练侠客"),"fresh career allowed "+career);state.Creator.RequestCreate(view,career,"训练侠客");var request=sent.Single();
 Check(request.Career==career&&request.OperationId!=Guid.Empty&&request.DirectoryRevision==0,"exact creation request "+career);
 state.Creator.RequestCreate(view,career,"训练侠客");Check(sent.Count==1,"retired callback no duplicate "+career);
 var row=Row(career);Check(state.AdmitCreationOutcome(request,new("Committed",dir,2,request.OperationId,row)),"receipt can follow intent plus commit revision2 "+career);
 Check(state.LastCreated==row&&state.NeedsListing,"committed row exact "+career);
 var list=state.RequestList()!;Check(state.AdmitListing(list,new(dir,2,[row])),"fresh list admitted "+career);state.ShowSelector();var select=state.Selector.Current!;
 Check(state.Selector.CanSelect(select,row.SlotId),"normal selector supports career "+career);state.Selector.RequestSelect(select,row.SlotId);var choice=state.PendingMutation!;
 Check(choice.Action==NewNamedLobbyAction.Select&&choice.Selection!.SlotId==row.SlotId,"selection not a world join "+career);
 Check(state.AwaitSelectedGameplay(choice)&&!state.Selector.CanSelect(state.Selector.Current!,row.SlotId),"selected waits original Join "+career);
 Check(state.AdmitSelectedGameplay(choice)&&state.Selector.Current is null,"only admitted gameplay settles selection "+career);
}
foreach(int bad in new[]{-1,0,4,22}){
 var state=new NewNamedLobbyClientState(_=>throw new Exception("unexpected send"));state.BindAuthenticatedDirectory(new(),Empty());state.ShowCreator();Check(!state.Creator.CanCreate(state.Creator.Current!,bad,"训练侠客"),"no unsupported career "+bad);
 Reject(()=>state.BindAuthenticatedDirectory(new(),new(dir,1,[Row(bad)])),"bad directory career "+bad);
}
{
 var sent=new List<NewNamedLobbyRequest>();var state=new NewNamedLobbyClientState(sent.Add);var first=new object();state.BindAuthenticatedDirectory(first,Empty());state.ShowCreator();var view=state.Creator.Current!;state.Creator.RequestCreate(view,3,"训练侠客");var request=sent.Single();state.ObserveSendAccepted(request);state.AmbiguousFailure(request);state.Close();state.ShowCreator();
 Check(state.Creator.Current!.Phase==NewCareerCreationPhase.OutcomeUnknown&&!state.Creator.CanCreate(state.Creator.Current,3,"训练侠客"),"close/open cannot wash unknown");
 Check(!state.ProveDefinitelyNotSent(request)&&!state.AdmitPreExecutionRejection(request),"sent unknown not definitely unsent or later rejection");
 state.Disconnect();state.BindAuthenticatedDirectory(new(),Empty());state.ShowCreator();Check(state.Creator.Current!.Phase==NewCareerCreationPhase.OutcomeUnknown,"new owner retains unresolved create");
 Check(!state.AdmitCreationOutcome(request,new("Committed",dir,2,request.OperationId,Row(3))),"old owner direct reply ignored");
 foreach(string status in new[]{"NotFound","Pending"}){var read=state.RequestOutcome()!;Check(state.AdmitCreationOutcome(read,new(status,dir,0,request.OperationId,null)),"exact outcome "+status);Check(state.PendingMutation==request&&!state.Creator.CanCreate(state.Creator.Current!,3,"训练侠客"),status+" cannot unlock or resend");}
 var outcome=state.RequestOutcome()!;var row=Row(3);Check(state.AdmitCreationOutcome(outcome,new("Committed",dir,2,request.OperationId,row)),"explicit exact committed recovery");Check(sent.Count(x=>x.Action==NewNamedLobbyAction.Create)==1,"only one ConfirmCreate throughout unknown");
}
foreach(int wrong in new[]{1,2,4}){
 var state=new NewNamedLobbyClientState(_=>{});state.BindAuthenticatedDirectory(new(),Empty());state.ShowCreator();state.Creator.RequestCreate(state.Creator.Current!,3,"训练侠客");var request=state.PendingMutation!;
 Reject(()=>state.AdmitCreationOutcome(request,new("Committed",dir,2,request.OperationId,Row(wrong))),"committed career mismatch "+wrong);
}
{
 var packets=new List<NewCharacterLobbyRequest>();var wire=new NewNamedLobbyWireClient((_,p)=>packets.Add(p));var lease=new object();wire.Authenticate(lease,new string('a',64));
 Check(packets.Single().Mode==NewOrdinaryCharacterLobbyProtocol.Mode,"actual wire sends new mode");var auth=new NewCharacterLobbyResult(1,NewOrdinaryCharacterLobbyProtocol.Mode,1,NewCharacterLobbyOperation.Authenticate,true,"authenticated",session,Empty());
 Check(!wire.Admit(new(),Encode(auth))&&!wire.IsAuthenticated,"wrong transport ignored before auth");Check(wire.Admit(lease,Encode(auth)),"actual strict codec auth");wire.State.ShowCreator();wire.State.Creator.RequestCreate(wire.State.Creator.Current!,3,"训练侠客");var create=packets.Last();
 Check(create.Operation==NewCharacterLobbyOperation.ConfirmCreate&&create.Career==3,"actual wire ConfirmCreate career3");var row=Row(3);var result=new NewCharacterLobbyResult(1,NewOrdinaryCharacterLobbyProtocol.Mode,create.RequestId,create.Operation,true,"created",session,Creation:new("Committed",dir,2,create.OperationId!.Value,row));
 Check(wire.Admit(lease,Encode(result))&&wire.State.LastCreated==row&&!wire.EnteredWorld,"creation receipt alone not Join proof");
 Reject(()=>NewOrdinaryCharacterLobbyProtocol.DecodeResult(Encode(auth with{Mode="NEW-ordinary-character-lobby-v1"})),"old mode rejected even valid old shape");
}
var identity=new NewCharacterReadOwner(new(),1,1,"same-character",1,1,1);
foreach(int? career in new int?[]{null,1,2,3,0,4}){var snapshot=new NewConfiguredCharacterReadSnapshot(identity,1,0,0,0,100,100,TrainingCareer:career);Check(snapshot.Valid==(career is null or 1 or 2 or 3),"readonly career fact bounded "+career);}
Check(NewConfiguredCharacterReadSnapshot.TrainingCareerExplanation.Contains("固定1011")&&NewConfiguredCharacterReadSnapshot.TrainingCareerExplanation.Contains("非原建角"),"NEW fixed model and original-restoration disclaimer");
Console.WriteLine($"FINALPASS {count}; synthetic real State/Wire/codec and readonly model only; Main owner projection and actual UI require separate validation");

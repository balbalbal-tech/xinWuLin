using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
int checks=0;
void Check(bool b,string n){if(!b)throw new Exception(n);checks++;}
void Reject(Action a,string n){bool bad=false;try{a();}catch(InvalidDataException){bad=true;}Check(bad,n);}
byte[] Bytes<T>(T x)=>JsonSerializer.SerializeToUtf8Bytes(x,NewConfiguredWorldContract.Json);
string directory=new Guid(1,0,0,new byte[8]).ToString("N"),session=new Guid(2,0,0,new byte[8]).ToString("N"),slot=new Guid(3,0,0,new byte[8]).ToString("N");
var op=new Guid(4,0,0,new byte[8]);
Check(NewOrdinaryCharacterLobbyProtocol.Mode=="NEW-ordinary-training-careers-lobby-v2","mode");
Check(NewOrdinaryCharacterDirectoryContract.CareersV2CreationPolicyId=="NEW-ordinary-fresh-careers-1-2-3-v2","policy");
Check(NewOrdinaryCharacterLobbyProtocol.Version==1&&NewOrdinaryCharacterLobbyProtocol.Request==63059&&NewOrdinaryCharacterLobbyProtocol.Result==63060,"same wire/opcodes");
var req=new NewCharacterLobbyRequest(1,NewOrdinaryCharacterLobbyProtocol.Mode,2,NewCharacterLobbyOperation.ConfirmCreate,SessionId:session,DirectoryId:directory,DirectoryRevision:0,OperationId:op,Name:"训练甲",Career:3);
for(int career=1;career<=3;career++){
 var r=req with{Career=career};Check(NewOrdinaryCharacterLobbyProtocol.Decode(Bytes(r))==r,"request roundtrip");
 var row=new NewCharacterDirectoryRow(slot,"synthetic-character","训练甲",career,NewOrdinaryCharacterDirectoryContract.NamePolicyId);
 var creation=new NewCharacterCreationOutcome("Committed",directory,2,op,row);
 var reply=new NewCharacterLobbyResult(1,NewOrdinaryCharacterLobbyProtocol.Mode,2,NewCharacterLobbyOperation.ConfirmCreate,true,"created",session,Creation:creation);
 Check(NewOrdinaryCharacterLobbyProtocol.DecodeResult(Bytes(reply))==reply,"creation reply");
 var listing=reply with{Operation=NewCharacterLobbyOperation.List,Code="listed",Creation=null,Listing=new(directory,2,[row])};
 Check(NewOrdinaryCharacterLobbyProtocol.DecodeResult(Bytes(listing)).Listing!.Rows.Single()==row,"listing row");
 var select=reply with{Operation=NewCharacterLobbyOperation.Select,Code="selected_awaiting_gameplay_join",Creation=null,Selection=new(slot,directory,2,row)};
 Check(NewOrdinaryCharacterLobbyProtocol.DecodeResult(Bytes(select))==select,"selection reply");
 foreach(int invalid in new[]{0,4,-1})Reject(()=>NewOrdinaryCharacterLobbyProtocol.DecodeResult(Bytes(reply with{Creation=creation with{Character=row with{Career=invalid}}})),"invalid result career");
 Reject(()=>NewOrdinaryCharacterLobbyProtocol.DecodeResult(Bytes(reply with{Mode="NEW-ordinary-character-lobby-v1"})),"old result mode");
 Reject(()=>NewOrdinaryCharacterLobbyProtocol.DecodeResult(Bytes(reply with{Creation=creation with{Character=row with{NamePolicyId="foreign"}}})),"name policy unchanged");
}
Reject(()=>NewOrdinaryCharacterLobbyProtocol.Decode(Bytes(req with{Mode="NEW-ordinary-character-lobby-v1"})),"old request mode");
Reject(()=>NewOrdinaryCharacterLobbyProtocol.Decode(Bytes(req with{Version=2})),"wire version");
Reject(()=>NewOrdinaryCharacterLobbyProtocol.Decode(Bytes(req with{OperationId=Guid.Empty})),"empty operation");
Reject(()=>NewOrdinaryCharacterLobbyProtocol.Decode(Bytes(req with{DirectoryRevision=-1})),"negative revision");
Reject(()=>NewOrdinaryCharacterLobbyProtocol.Decode(Bytes(req with{SlotId=slot})),"create no selection");
Reject(()=>NewOrdinaryCharacterLobbyProtocol.Decode(Bytes(req with{RetireSelection=new(1,NewOrdinaryCharacterLobbyProtocol.SelectionRetirementMode,directory,0,session,2,slot)})),"create cannot retire selection");
foreach(var code in new[]{"create_rejected","outcome_unknown","career_not_supported"}){
 var reply=new NewCharacterLobbyResult(1,NewOrdinaryCharacterLobbyProtocol.Mode,2,NewCharacterLobbyOperation.ConfirmCreate,false,code,session);
 Check(NewOrdinaryCharacterLobbyProtocol.DecodeResult(Bytes(reply))==reply,"closed reject code");
 Reject(()=>NewOrdinaryCharacterLobbyProtocol.DecodeResult(Bytes(reply with{Operation=NewCharacterLobbyOperation.List})),"reject scoped create only");
}
foreach(var state in new[]{"Pending","NotFound"}){
 var reply=new NewCharacterLobbyResult(1,NewOrdinaryCharacterLobbyProtocol.Mode,3,NewCharacterLobbyOperation.Outcome,true,"observed",session,Creation:new(state,directory,0,op,null));
 Check(NewOrdinaryCharacterLobbyProtocol.DecodeResult(Bytes(reply))==reply,"outcome shape only not unlock");
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,classification="synthetic actual Shared decoder tests only; no Host, directory writes, gameplay or career eligibility history"}));

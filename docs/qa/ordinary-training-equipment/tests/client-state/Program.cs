using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
using UI=Jianxia2.Client.UI;
int checks=0;void Check(bool b,string n){if(!b)throw new Exception(n);checks++;Console.WriteLine("PASS "+n);}
void Throws(Action f,string n){try{f();}catch(InvalidDataException){Check(true,n);return;}throw new Exception("missing rejection "+n);}
string H(char c)=>new(c,64);
var c=new NewTrainingEquipmentClientContext(new object(),1,1,new("unit-character",3,25,4,5,1));
NewTrainingEquipmentSnapshot Snapshot(NewTrainingEquipmentOwner owner,int owned=0,bool equip=false,long revision=0)=>new(owner,13,NewTrainingEquipmentProtocol.StorageProfile,NewTrainingEquipmentProtocol.PolicySha256,revision,H((char)('a'+revision)),H(owned==0?'b':'d'),NewTrainingEquipmentProtocol.RawKey,1009,owned,owned==1,equip,owned==0?"":H('e'),revision==0?"":Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes("receipt"+revision))).ToLowerInvariant());
NewTrainingEquipmentReply Reply(NewTrainingEquipmentRequest q,string code,NewTrainingEquipmentSnapshot s,NewTrainingEquipmentPrompt? p=null)=>NewTrainingEquipmentProtocol.DecodeReply(NewTrainingEquipmentProtocol.EncodeReply(new(1,NewTrainingEquipmentProtocol.Mode,q.RequestId,true,code,s,p)));
(NewTrainingEquipmentClientState,Clock) Setup(){var clock=new Clock();var state=new NewTrainingEquipmentClientState(clock);state.Authenticate(c,NewTrainingEquipmentProtocol.PolicySha256);return(state,clock);}
void Read(NewTrainingEquipmentClientState s,NewTrainingEquipmentSnapshot? snap=null){var q=s.Open(c)!;Check(q.Operation==NewTrainingEquipmentOperation.Read,"open reads not grants");Check(s.Receive(Reply(q,"state",snap??Snapshot(c.Owner)),c),"complete read admitted");}
NewTrainingEquipmentRequest Prepared(NewTrainingEquipmentClientState s,NewTrainingEquipmentAction action){var q=s.Prepare(c,action,true,100024849)!;Check(q is not null&&q.Operation==NewTrainingEquipmentOperation.Prepare,"prepare only");var p=new NewTrainingEquipmentPrompt(Guid.NewGuid(),action,10000,NewTrainingEquipmentProtocol.Notice);Check(s.Receive(Reply(q!,"prepared",s.Last!,p),c),"prompt admitted");Check(s.CanConfirm(c),"confirm enabled separately");return q!;}
{
 var(s,t)=Setup();Read(s);Check(!s.CanPrepare(c,NewTrainingEquipmentAction.Equip,false),"no owned no equip");Check(!s.CanPrepare(c,NewTrainingEquipmentAction.Claim,false),"no contact no claim");Prepared(s,NewTrainingEquipmentAction.Claim);var q=s.Confirm(c,s.ViewGeneration)!;Check(!s.CanConfirm(c)&&s.ConfirmPending,"single consume cap");Check(s.Confirm(c,s.ViewGeneration) is null,"no repeat confirm");Check(s.Receive(Reply(q,"committed",Snapshot(c.Owner,1,false,1)),c),"claim receipt confirmed");Check(!s.CanPrepare(c,NewTrainingEquipmentAction.Claim,true),"no duplicate claim");Check(s.Last!.OwnedQuantity==1&&!s.Last.Equipped,"one totalowned");
 Prepared(s,NewTrainingEquipmentAction.Equip);q=s.Confirm(c,s.ViewGeneration)!;Check(s.Receive(Reply(q,"committed",Snapshot(c.Owner,1,true,2)),c),"equip confirmed");Check(s.Last!.OwnedQuantity==1&&s.Last.Equipped,"sameitem reservation1");Check(!s.CanPrepare(c,NewTrainingEquipmentAction.Equip,false),"no duplicate equip");
 Prepared(s,NewTrainingEquipmentAction.Unequip);q=s.Confirm(c,s.ViewGeneration)!;Check(s.Receive(Reply(q,"committed",Snapshot(c.Owner,1,false,3)),c),"unequip confirmed");Check(s.Last!.OwnedQuantity==1&&!s.Last.Equipped,"unequip never addsitem");Check(!s.Receive(Reply(q,"committed",Snapshot(c.Owner,1,false,3)),c),"duplicate reply ignored");
}
{
 var(s,t)=Setup();Read(s);var q=s.Prepare(c,NewTrainingEquipmentAction.Claim,true,100024849)!;s.Close(c);Check(!s.Receive(Reply(q,"prepared",Snapshot(c.Owner),new(Guid.NewGuid(),q.Action,10000,NewTrainingEquipmentProtocol.Notice)),c)&&!s.IsOpen,"late Prepare cannot reopen");Read(s);Prepared(s,NewTrainingEquipmentAction.Claim);long old=s.ViewGeneration;s.Close(c);Read(s);Check(s.Confirm(c,old) is null,"old buttongeneration cannot confirm");
}
foreach(int ms in new[]{9999,10000,10001}){var(s,t)=Setup();Read(s);Prepared(s,NewTrainingEquipmentAction.Claim);t.Advance(ms);Check(s.CanConfirm(c)==(ms<10000),"cap boundary "+ms);s.Tick(c);if(ms>=10000)Check(s.PromptAction==NewTrainingEquipmentAction.None,"expired prompt retired");}
{
 var(s,t)=Setup();Read(s);Prepared(s,NewTrainingEquipmentAction.Claim);var q=s.Confirm(c,s.ViewGeneration)!;Check(s.Close(c) is null&&s.ConfirmPending,"close preserves written Confirm");t.Advance(30000);s.Tick(c);Check(s.OutcomeUnknown&&s.Open(c) is null,"unknown locks no implicit resend");Check(!s.Receive(Reply(q,"committed",Snapshot(c.Owner,1,false,1)),c)&&!s.IsOpen&&s.OutcomeUnknown,"late committed records but keeps session locked without reopen");Check(s.Open(c) is null,"late receipt still requires reconnect read");
}
{
 var(s,t)=Setup();Read(s);Prepared(s,NewTrainingEquipmentAction.Claim);var q=s.Confirm(c,s.ViewGeneration)!;s.TransportFailed(q.RequestId);Check(s.OutcomeUnknown&&!s.IsOpen&&s.Open(c) is null,"transport ambiguous Confirm locked");Throws(()=>s.Authenticate(c,NewTrainingEquipmentProtocol.PolicySha256),"same session cannot erase unknown");s.Invalidate();Check(s.OutcomeUnknown,"disconnect retains unknown until new auth");Throws(()=>s.Authenticate(c,NewTrainingEquipmentProtocol.PolicySha256),"invalidated same session cannot reauthenticate");var next=c with{LocalGeneration=2,ReceiveGeneration=2,Owner=c.Owner with{Connection=4}};s.Authenticate(next,NewTrainingEquipmentProtocol.PolicySha256);Check(!s.OutcomeUnknown&&s.Open(next) is{Operation:NewTrainingEquipmentOperation.Read},"new authenticated session first read only");
}
foreach(var wrong in new[]{c with{Transport=new object()},c with{LocalGeneration=2},c with{ReceiveGeneration=2},c with{Owner=c.Owner with{CharacterId="other"}},c with{Owner=c.Owner with{Connection=9}}}){var(s,t)=Setup();var q=s.Open(c)!;Check(!s.Receive(Reply(q,"state",Snapshot(c.Owner)),wrong),"wrong session read ignored");}
foreach(var changed in new[]{c with{Owner=c.Owner with{Map=1}},c with{Owner=c.Owner with{Epoch=6}},c with{Owner=c.Owner with{WorldRevision=8}},c with{Owner=c.Owner with{LifeSequence=2}}}){var(s,t)=Setup();Read(s);Prepared(s,NewTrainingEquipmentAction.Claim);s.Tick(changed);Check(!s.IsOpen&&s.Confirm(changed,s.ViewGeneration) is null,"changed world/life retires old prompt");}
foreach(var bad in new[]{Snapshot(c.Owner with{CharacterId="other"}),Snapshot(c.Owner) with{PolicySha256=H('f')},Snapshot(c.Owner) with{OwnedQuantity=2},Snapshot(c.Owner) with{Equipped=true},Snapshot(c.Owner) with{StorageSchemaVersion=12}}){var(s,t)=Setup();var q=s.Open(c)!;Throws(()=>s.Receive(new(1,NewTrainingEquipmentProtocol.Mode,q.RequestId,true,"state",bad),c),"invalid state rejected");}
{
 var(s,t)=Setup();Read(s,Snapshot(c.Owner,1,false,1));Prepared(s,NewTrainingEquipmentAction.Equip);var q=s.Confirm(c,s.ViewGeneration)!;Throws(()=>s.Receive(Reply(q,"committed",Snapshot(c.Owner,1,true,2) with{InventorySha256=H('f')}),c),"equip must preserve inventoryhash");Check(s.OutcomeUnknown,"bad commit stays unknown");
}
foreach(string code in new[]{"Rejected:outcome_unknown","Rejected:closed_or_unknown","Rejected:stale_capability"}){
 var(s,t)=Setup();Read(s);Prepared(s,NewTrainingEquipmentAction.Claim);var q=s.Confirm(c,s.ViewGeneration)!;
 var r=NewTrainingEquipmentProtocol.DecodeReply(NewTrainingEquipmentProtocol.EncodeReply(new(1,NewTrainingEquipmentProtocol.Mode,q.RequestId,false,code)));
 Check(s.Receive(r,c),"actual codec Confirm rejection consumed "+code);bool unknown=code!="Rejected:stale_capability";
 Check(s.OutcomeUnknown==unknown&&!s.ConfirmPending,"unknown classified separately "+code);
 if(unknown){Check(s.Open(c) is null&&s.Prepare(c,NewTrainingEquipmentAction.Claim,true,100024849) is null&&s.Confirm(c,s.ViewGeneration) is null,"unknown refuses read-open/prepare/confirm");Throws(()=>s.Authenticate(c,NewTrainingEquipmentProtocol.PolicySha256),"same session cannot erase explicitunknown");}
 else Check(s.Open(c) is{Operation:NewTrainingEquipmentOperation.Read},"known noncommit allows explicit freshread only");
}
// Prepare may synchronize exactly one real position commit, but never inventory or equipment.
{
 var(s,t)=Setup();Read(s);var q=s.Prepare(c,NewTrainingEquipmentAction.Claim,true,100024849)!;var synced=Snapshot(c.Owner) with{StoreRevision=1,AggregateSha256=H('c')};var prompt=new NewTrainingEquipmentPrompt(Guid.NewGuid(),q.Action,10000,NewTrainingEquipmentProtocol.Notice);
 Check(s.Receive(Reply(q,"prepared",synced,prompt),c)&&s.CanConfirm(c),"prepare admits bounded pose-only newroot");var confirm=s.Confirm(c,s.ViewGeneration)!;Check(confirm.ExpectedStoreRevision==1&&confirm.ExpectedAggregateSha==H('c'),"Confirm binds returned pose-synced root not oldread");Check(s.Receive(Reply(confirm,"committed",Snapshot(c.Owner,1,false,2) with{AggregateSha256=H('f')}),c),"Claim singleCAS afterpose sync");
}
foreach(string fault in new[]{"two-revisions","samehash","inventory","owned","equipped","receipt"}){
 var(s,t)=Setup();Read(s);var q=s.Prepare(c,NewTrainingEquipmentAction.Claim,true,100024849)!;var v=Snapshot(c.Owner) with{StoreRevision=1,AggregateSha256=H('c')};
 v=fault switch{"two-revisions"=>v with{StoreRevision=2},"samehash"=>v with{AggregateSha256=H('a')},"inventory"=>v with{InventorySha256=H('f')},"owned"=>Snapshot(c.Owner,1,false,1),"equipped"=>Snapshot(c.Owner,1,true,1),_=>v with{LastOperationReceiptSha256=H('f')}};
 Throws(()=>s.Receive(Reply(q,"prepared",v,new(Guid.NewGuid(),q.Action,10000,NewTrainingEquipmentProtocol.Notice)),c),"Prepare mustnot mutate equipment/ownership or unboundedroot "+fault);
}
// Prepare can persist authoritative pose; ambiguous publication must not reuse an old root.
foreach(string cause in new[]{"Rejected:outcome_unknown","Rejected:closed_or_unknown","transport","timeout","invalidate"}){
 var(s,t)=Setup();Read(s);var q=s.Prepare(c,NewTrainingEquipmentAction.Claim,true,100024849)!;
 if(cause.StartsWith("Rejected:"))s.Receive(NewTrainingEquipmentProtocol.DecodeReply(NewTrainingEquipmentProtocol.EncodeReply(new(1,NewTrainingEquipmentProtocol.Mode,q.RequestId,false,cause))),c);
 else if(cause=="transport")s.TransportFailed(q.RequestId);
 else if(cause=="timeout"){t.Advance(30000);s.Tick(c);}
 else s.Invalidate();
 Check(s.OutcomeUnknown,"Prepare ambiguous pose publication locks "+cause);
 Check(s.Open(c) is null&&s.Prepare(c,NewTrainingEquipmentAction.Claim,true,100024849) is null,"Prepare unknown cannot reopen/reprepare "+cause);
 Throws(()=>s.Authenticate(c,NewTrainingEquipmentProtocol.PolicySha256),"Prepare unknown same-session authentication refused "+cause);
}
// Closing a possibly published Prepare retires UI, not the outstanding write outcome.
foreach(bool unknown in new[]{false,true}){
 var(s,t)=Setup();Read(s);var q=s.Prepare(c,NewTrainingEquipmentAction.Claim,true,100024849)!;
 Check(s.Close(c) is null&&!s.IsOpen&&s.MutationPending,"close keeps Prepare outcome without sending replacement Cancel");
 Check(s.Open(c) is null,"reopen cannot erase pending Prepare");
 var reply=unknown?NewTrainingEquipmentProtocol.DecodeReply(NewTrainingEquipmentProtocol.EncodeReply(new(1,NewTrainingEquipmentProtocol.Mode,q.RequestId,false,"Rejected:outcome_unknown"))):Reply(q,"prepared",Snapshot(c.Owner),new(Guid.NewGuid(),q.Action,10000,NewTrainingEquipmentProtocol.Notice));
 Check(!s.Receive(reply,c)&&!s.IsOpen&&!s.MutationPending,"late Prepare reply settles without reopening");
 Check(s.PromptAction==NewTrainingEquipmentAction.None&&!s.CanConfirm(c),"late Prepare does not grant a visible cap");
 Check(s.OutcomeUnknown==unknown,"closed Prepare unknown classification");
 Check((s.Open(c) is null)==unknown,"only known closed Prepare permits explicit fresh Read");
}
// New training ledger schema is explicitly authenticated, not accepted by old normal sessions.
var mc=new NewManualClientContext(1,3,25,4,5);
NewManualLevelState Ledger(int schema,string profile,string ui)=>new(new("unit-character",3,25,4,5,0,H('a')),schema,profile,ui,NewConfiguredManualLevelProtocol.Policy,NewConfiguredManualLevelProtocol.TableSha256,1,1,0,0,0,10);
{
 var s=new NewConfiguredManualLevelClientState();s.AuthenticateNormalGeneric(mc);var q=s.Read(mc)!;Throws(()=>s.Receive(NewConfiguredManualLevelProtocol.State,new(q.RequestId,true,"state",Ledger(13,NewTrainingEquipmentProtocol.StorageProfile,NewTrainingEquipmentProtocol.LedgerUiContract)),mc),"old normal refuses training13");
}
{
 var s=new NewConfiguredManualLevelClientState();s.AuthenticateTrainingEquipment(mc);var q=s.Read(mc)!;Check(s.Receive(NewConfiguredManualLevelProtocol.State,new(q.RequestId,true,"state",Ledger(13,NewTrainingEquipmentProtocol.StorageProfile,NewTrainingEquipmentProtocol.LedgerUiContract)),mc).Kind=="State","training13 ledger admitted only explicit auth");
 var old=new NewConfiguredManualLevelClientState();old.AuthenticateTrainingEquipment(mc);var oq=old.Read(mc)!;Throws(()=>old.Receive(NewConfiguredManualLevelProtocol.State,new(oq.RequestId,true,"state",Ledger(12,NewConfiguredManualLevelProtocol.NormalStorageProfile,NewConfiguredManualLevelProtocol.NormalUiContractId)),mc),"training refuses old12 projection");
}
Console.WriteLine("FINALPASS "+checks);
sealed class Clock:TimeProvider{private long t;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>t;public void Advance(long ms)=>t+=ms;}

using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
using UI=Jianxia2.Client.UI;
int checks=0;void Check(bool b,string n){if(!b)throw new Exception(n);checks++;Console.WriteLine("PASS "+n);}
void Throws(Action f,string n){try{f();}catch(InvalidDataException){Check(true,n);return;}throw new Exception("missing rejection "+n);}
string H(char c)=>new(c,64);
var c=new NewTrainingEquipmentClientContext(new object(),1,1,new("unit-character",3,25,4,5,1));
NewTrainingEquipmentSnapshot Snapshot(NewTrainingEquipmentOwner owner,int owned=0,bool equip=false,long revision=0)=>new(owner,NewTrainingEquipmentProtocol.SchemaVersion,NewTrainingEquipmentProtocol.StorageProfile,NewTrainingEquipmentProtocol.PolicySha256,revision,H((char)('a'+revision)),H(owned==0?'b':'d'),NewTrainingEquipmentProtocol.RawKey,1009,owned,owned==1,equip,owned==0?"":H('e'),revision==0?"":Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes("receipt"+revision))).ToLowerInvariant(),NewTrainingEquipmentProtocol.DamagePolicySha256,equip?27:25,18,36);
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
 var s=new NewConfiguredManualLevelClientState();s.AuthenticateNormalGeneric(mc);var q=s.Read(mc)!;Throws(()=>s.Receive(NewConfiguredManualLevelProtocol.State,new(q.RequestId,true,"state",Ledger(NewTrainingEquipmentProtocol.SchemaVersion,NewTrainingEquipmentProtocol.StorageProfile,NewTrainingEquipmentProtocol.LedgerUiContract)),mc),"old normal refuses training14");
}
{
 var s=new NewConfiguredManualLevelClientState();s.AuthenticateTrainingEquipment(mc);var q=s.Read(mc)!;Check(s.Receive(NewConfiguredManualLevelProtocol.State,new(q.RequestId,true,"state",Ledger(NewTrainingEquipmentProtocol.SchemaVersion,NewTrainingEquipmentProtocol.StorageProfile,NewTrainingEquipmentProtocol.LedgerUiContract)),mc).Kind=="State","training14 ledger admitted only explicit auth");
 var old=new NewConfiguredManualLevelClientState();old.AuthenticateTrainingEquipment(mc);var oq=old.Read(mc)!;Throws(()=>old.Receive(NewConfiguredManualLevelProtocol.State,new(oq.RequestId,true,"state",Ledger(12,NewConfiguredManualLevelProtocol.NormalStorageProfile,NewConfiguredManualLevelProtocol.NormalUiContractId)),mc),"training refuses old12 projection");
}
// Visual evidence uses actual codec + original flight validation, never raw reply visibility.
{
 var(s,t)=Setup();var request=s.ReadBackground(c)!;var moved=c with{Owner=c.Owner with{WorldRevision=6}};
 Check(!s.Receive(Reply(request,"state",Snapshot(c.Owner,1,true,2)),moved),"background/late-pose Receive is not a visible UI result");
 Check(s.Last is null&&s.VerifiedSnapshot is not null,"late-pose read projects verified visual evidence without relaxing exact UI Last");
 var visual=new NewTrainingEquipmentAppearanceState();var hero=new object();visual.Bind(moved,hero,false,false,0);
 Check(visual.Observe(s.VerifiedSnapshot!)&&visual.Equipped,"same entry older worldrevision accepted for visual only");long generation=visual.Generation;
 visual.Bind(moved with{Owner=moved.Owner with{WorldRevision=9}},hero,false,false,s.VerifiedSnapshot!.Sequence);
 Check(visual.Equipped&&visual.Generation==generation&&!visual.NeedsRead,"ordinary movement preserves mesh binding and sends no new Read");
 Check(s.Prepare(moved,NewTrainingEquipmentAction.Unequip,false,0) is null,"visual proof never supplies UI mutation capability");
 visual.Bind(moved,new object(),false,false,s.VerifiedSnapshot.Sequence);
 Check(!visual.Equipped&&visual.NeedsRead&&!visual.Observe(s.VerifiedSnapshot),"hero replacement retires old evidence and requires new Read");
 Check(visual.MarkReadStarted()&&!visual.MarkReadStarted()&&!visual.NeedsRead,"entry automatic Read attempts exactly once");
}
{
 var(s,t)=Setup();var request=s.ReadBackground(c)!;
 Throws(()=>s.Receive(Reply(request,"state",Snapshot(c.Owner with{WorldRevision=6},1,true,2)),c),"reply owner must still exactly match its actual flight");
 Check(s.VerifiedSnapshot is null&&s.Faulted,"invalid reply cannot seed cosmetic evidence");
}
{
 var(s,t)=Setup();var request=s.ReadBackground(c)!;var older=c with{Owner=c.Owner with{WorldRevision=4}};
 Check(!s.Receive(Reply(request,"state",Snapshot(c.Owner,1,true,2)),older)&&s.VerifiedSnapshot is null,"future relative pose never projects visual evidence");
}
NewTrainingEquipmentVerifiedSnapshot Proof(long seq,NewTrainingEquipmentSnapshot snapshot,NewTrainingEquipmentClientContext? context=null)=>new(seq,context??c,NewTrainingEquipmentOperation.Read,snapshot);
{
 var visual=new NewTrainingEquipmentAppearanceState();var hero=new object();visual.Bind(c,hero,false,false,0);var newest=Snapshot(c.Owner,1,true,3);
 Check(visual.Observe(Proof(1,newest))&&visual.Equipped,"initial cosmetic floor accepted");long stable=visual.Generation;
 Check(!visual.Observe(Proof(2,Snapshot(c.Owner,1,false,2)))&&visual.Equipped&&visual.Snapshot==newest&&visual.Generation==stable,"older Store read ignored without erasing newer equipped model");
 Check(visual.Observe(Proof(3,newest))&&visual.Generation==stable,"same confirmed reservation does not rebuild attachment");
 Check(!visual.Observe(Proof(4,newest with{InventorySha256=H('f')}))&&visual.Locked&&!visual.Equipped,"same-root conflicting inventory locks cosmetic projection");
 Check(!visual.Observe(Proof(5,newest))&&!visual.NeedsRead,"later reply cannot recover equivocated same session");
 var next=c with{Transport=new object(),LocalGeneration=2,ReceiveGeneration=2,Owner=c.Owner with{Connection=4}};visual.Bind(next,hero,false,false,0);
 Check(!visual.Locked&&visual.NeedsRead&&!visual.Equipped,"new verified session may recover only through fresh observation");
 Check(visual.Observe(Proof(6,Snapshot(next.Owner,1,true,3),next))&&visual.Equipped,"new session fresh proof recovers appearance");
}
foreach(var changed in new[]{c with{Owner=c.Owner with{Map=1,Epoch=5}},c with{Owner=c.Owner with{LifeSequence=2}},c with{Owner=c.Owner with{CharacterId="other"}},c with{Owner=c.Owner with{Connection=4}},c with{Transport=new object()},c with{LocalGeneration=2},c with{ReceiveGeneration=2}}){
 var visual=new NewTrainingEquipmentAppearanceState();var hero=new object();visual.Bind(c,hero,false,false,0);Check(visual.Observe(Proof(1,Snapshot(c.Owner,1,true,2))),"baseline visual admitted");visual.Bind(changed,hero,false,false,1);
 Check(!visual.Equipped&&visual.NeedsRead,"new owner epoch life or transport retires visual");Check(!visual.Observe(Proof(2,Snapshot(c.Owner,1,true,2))),"old owner proof cannot reattach");
}
{
 var visual=new NewTrainingEquipmentAppearanceState();var hero=new object();visual.Bind(c,hero,false,false,0);visual.Observe(Proof(1,Snapshot(c.Owner,1,true,2)));
 visual.Bind(c,hero,false,true,1);Check(!visual.Equipped&&visual.Suspended,"Confirm pending appearance explicitly unconfirmed");Check(!visual.Observe(Proof(2,Snapshot(c.Owner,1,true,2))),"pending Confirm cannot seed a new visual proof");
 visual.Bind(c,hero,true,false,2);Check(visual.Locked&&!visual.Equipped&&!visual.Observe(Proof(3,Snapshot(c.Owner,1,true,3))),"unknown retires mesh and rejects late committed evidence");
 visual.Bind(c,hero,false,false,3);Check(visual.Locked&&!visual.NeedsRead,"same-session normal tick cannot clear unknown lock");
}
{
 var(s,t)=Setup();var q=s.ReadBackground(c)!;s.RetireBackgroundReads();Check(!s.Pending&&!s.Receive(Reply(q,"state",Snapshot(c.Owner)),c),"entry can retire only stale background Read");
 Read(s);var prepare=s.Prepare(c,NewTrainingEquipmentAction.Claim,true,100024849)!;s.Close(c);s.RetireBackgroundReads();Check(s.MutationPending&&s.Open(c) is null,"readonly retirement cannot erase closed pending Prepare");
 s.Receive(Reply(prepare,"prepared",Snapshot(c.Owner),new(Guid.NewGuid(),prepare.Action,10000,NewTrainingEquipmentProtocol.Notice)),c);
 Check(!s.IsOpen&&s.VerifiedSnapshot is not null&&s.PromptAction==NewTrainingEquipmentAction.None,"known late Prepare may observe confirmed visual state without UI cap");
 Read(s);Prepared(s,NewTrainingEquipmentAction.Claim);q=s.Confirm(c,s.ViewGeneration)!;s.Close(c);s.RetireBackgroundReads();Check(s.ConfirmPending,"readonly retirement cannot erase pending Confirm");s.TransportFailed(q.RequestId);s.Receive(Reply(q,"committed",Snapshot(c.Owner,1,false,1)),c);Check(s.OutcomeUnknown&&s.VerifiedSnapshot is null,"late committed unknown cannot create visual evidence");
}

// Prepare only publishes pose: keep prior confirmed equipment; uncertainty still retires it.
foreach(string outcome in new[]{"known","unknown","timeout"}){
 var(s,t)=Setup();Read(s,Snapshot(c.Owner,1,true,2));var visual=new NewTrainingEquipmentAppearanceState();var hero=new object();visual.Bind(c,hero,false,false,0);Check(visual.Observe(s.VerifiedSnapshot!)&&visual.Equipped,"confirmed equipped before Prepare "+outcome);
 var q=s.Prepare(c,NewTrainingEquipmentAction.Unequip,false,0)!;s.Close(c);visual.Bind(c,hero,s.OutcomeUnknown,s.ConfirmPending,0);
 Check(s.MutationPending&&!visual.Suspended&&visual.Equipped&&s.ReadBackground(c) is null,"closed pending Prepare preserves prior confirmed visual but cannot be replaced by Read "+outcome);
 if(outcome=="timeout"){t.Advance(30000);s.Tick(c);}
 else if(outcome=="unknown")s.Receive(NewTrainingEquipmentProtocol.DecodeReply(NewTrainingEquipmentProtocol.EncodeReply(new(1,NewTrainingEquipmentProtocol.Mode,q.RequestId,false,"Rejected:outcome_unknown"))),c);
 else s.Receive(Reply(q,"prepared",Snapshot(c.Owner,1,true,2),new(Guid.NewGuid(),q.Action,10000,NewTrainingEquipmentProtocol.Notice)),c);
 visual.Bind(c,hero,s.OutcomeUnknown,s.ConfirmPending,s.VerifiedSnapshot?.Sequence??0);
 if(s.VerifiedSnapshot is{} proof)visual.Observe(proof);
 Check(visual.Equipped==(outcome=="known")&&visual.Locked==(outcome!="known"),"only known validated Prepare settlement restores prior visual "+outcome);
 Check(!s.IsOpen&&!s.CanConfirm(c),"settlement never reopens closed panel or grants old cap "+outcome);
}


// Exact new damage14 wire and same-root presentation, all synthetic state/codec cases.
foreach(bool equipped in new[]{false,true})
{
 var snap=Snapshot(c.Owner,equipped?1:0,equipped,0);Check(NewTrainingEquipmentProtocol.SnapshotShape(snap),"new exact policy snapshot "+equipped);
 foreach(var bad in new[]{snap with{BaseDamage=0},snap with{BaseDamage=equipped?25:27},snap with{DamagePolicySha256=H('f')},snap with{SourceWeaponMinimum=17},snap with{SourceWeaponMaximum=37},snap with{StorageSchemaVersion=13},snap with{StorageProfile="NEW-all31-ordinary-training-equipment-fresh-v1"}})
  Throws(()=>NewTrainingEquipmentProtocol.EncodeReply(new(1,NewTrainingEquipmentProtocol.Mode,1,true,"state",bad)),"reject incomplete/mixed damage policy");
 var(s,t)=Setup();Read(s,snap);var visual=new NewTrainingEquipmentAppearanceState();var actor=new object();visual.Bind(c,actor,false,false,0);Check(visual.Observe(s.VerifiedSnapshot!),"actual validated proof seeds damage presentation");
 Check(visual.ConfirmedFor(c)?.BaseDamage==(equipped?27:25),"server confirmed exact base, not additive "+equipped);
 var moved=c with{Owner=c.Owner with{WorldRevision=6}};visual.Bind(moved,actor,false,false,0);Check(visual.ConfirmedFor(moved)?.BaseDamage==snap.BaseDamage,"ordinary movement retains last confirmed damage display");
 foreach(var other in new[]{moved with{Owner=moved.Owner with{Epoch=5}},moved with{Owner=moved.Owner with{LifeSequence=2}},moved with{Owner=moved.Owner with{CharacterId="other"}},moved with{ReceiveGeneration=2},moved with{Owner=moved.Owner with{WorldRevision=4}}})Check(visual.ConfirmedFor(other) is null,"incomplete or wrong current damage scope unavailable");
 visual.Bind(moved,actor,false,true,0);Check(visual.ConfirmedFor(moved) is null,"Confirm pending hides damage projection");visual.Bind(moved,actor,true,false,0);Check(visual.ConfirmedFor(moved) is null,"unknown never guesses empty base25");
 var value=new UI.NewCharacterTrainingDamageRead(snap.OwnedQuantity,snap.Equipped,snap.BaseDamage,18,36,snap.DamagePolicySha256);Check(value.Valid,"character server damage shape");Check(!(value with{BaseDamage=snap.BaseDamage+27}).Valid,"character refuses additive27");
}
{
 var request=new NewTrainingEquipmentRequest(1,"NEW-ordinary-training-equipment-v1",1,c.Owner,NewTrainingEquipmentOperation.Read,NewTrainingEquipmentAction.None,-1,"",Guid.Empty,0);
 Throws(()=>NewTrainingEquipmentProtocol.EncodeRequest(request),"old13 wire explicitly rejected, not migrated");
 var owner=new UI.NewCharacterReadOwner(c.Transport,1,1,"unit-character",3,25,4);
 var empty=new UI.NewConfiguredCharacterReadSnapshot(owner,1,0,0,0,100,100,null,true);Check(empty.Valid&&empty.TrainingDamage is null,"negotiated but unconfirmed character displays unknown not25");
 Check(!(empty with{TrainingDamage=new(1,true,27,18,36,NewTrainingEquipmentProtocol.DamagePolicySha256),TrainingDamageNegotiated=false}).Valid,"unnegotiated damage fields rejected");
}

Console.WriteLine("FINALPASS "+checks);
sealed class Clock:TimeProvider{private long t;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>t;public void Advance(long ms)=>t+=ms;}

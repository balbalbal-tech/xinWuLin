using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 internal static int RunManualOwnerCases()
 {
  int checks=0;void Check(bool yes,string name){checks++;if(!yes)throw new Exception(name);Console.WriteLine("CHECK manual/"+name);}
  void Reject(Action action,string name){bool rejected=false;try{action();}catch(InvalidDataException){rejected=true;}Check(rejected,name);}
  var a=new NewDefault1267Agreement(1,NewDefault1267Protocol.Mode,22,NewDefault1267Protocol.Profile,new string('a',64),new string('b',64));
  var c=new NewManualClientContext(1,2,1,1,1);
  NewConfiguredManualLevelClientState Fresh(){var state=new NewConfiguredManualLevelClientState();state.AuthenticateTrainingEquipment(c,a,"A");return state;}
  NewManualLevelState Ledger(string character,int schema=22)=>new(new(character,2,1,1,1,0,new string('c',64)),schema,schema==22?NewDefault1267Protocol.Profile:NewTrainingEquipmentProtocol.StorageProfile,schema==22?NewDefault1267Ledger.UiContract:NewTrainingEquipmentProtocol.LedgerUiContract,NewConfiguredManualLevelProtocol.Policy,NewConfiguredManualLevelProtocol.TableSha256,1,1,100,0,100,10);
  NewManualLevelReply Reply(NewManualLevelRequest q,NewManualLevelState value)=>new(q.RequestId,true,"state",value);
  var bad=Fresh();var q=bad.Read(c)!;
  Reject(()=>bad.Receive(NewConfiguredManualLevelProtocol.State,Reply(q,Ledger("B")),c),"selectedA_firstB_rejected");
  Check(bad.Faulted&&bad.Last is null&&bad.DisplayState(c) is null&&bad.AuthenticatedCharacterId(c) is null,"wrong_owner_no_presentation");
  var good=Fresh();q=good.Read(c)!;good.Receive(NewConfiguredManualLevelProtocol.State,Reply(q,Ledger("A")),c);
  Check(good.DisplayState(c)?.Scope.CharacterId=="A"&&good.AuthenticatedCharacterId(c)=="A","selectedA_firstA_accepted");
  var old=Fresh();q=old.Read(c)!;
  Check(old.Receive(NewConfiguredManualLevelProtocol.State,Reply(q,Ledger("A")),c with{LocalConnection=9}).Kind=="Ignored"&&old.Last is null,"wrong_local_lease_ignored");
  var epoch=Fresh();q=epoch.Read(c)!;
  Reject(()=>epoch.Receive(NewConfiguredManualLevelProtocol.State,Reply(q,Ledger("A") with{Scope=Ledger("A").Scope with{MapEpoch=2}}),c),"wrong_reply_epoch_rejected");
  Check(good.DisplayState(c with{MapEpoch=2}) is null,"old_epoch_not_displayed");
  var legacy=new NewConfiguredManualLevelClientState();legacy.AuthenticateTrainingEquipment(c);q=legacy.Read(c)!;legacy.Receive(NewConfiguredManualLevelProtocol.State,Reply(q,Ledger("B",14)),c);
  Check(legacy.AuthenticatedCharacterId(c)=="B","null_intent_legacy_first_owner_unchanged");
  Reject(()=>new NewConfiguredManualLevelClientState().AuthenticateTrainingEquipment(c,a),"schema22_requires_selected_character");
  var sut=new NewConfiguredWorldMain{options=new("/c","/p","",9007){Default1267=a,InventoryReadEnabled=true},position=new(1,1,1,1,0,0),lobbyAdmittedCharacter=new("slot","A","name",1,"policy")};
  sut.manualLevel.DisplayState=bad.DisplayState(c);Check(sut.InventoryOwner is null,"bad_manual_no_inventory_owner");
  sut.manualLevel.DisplayState=Ledger("B");Check(sut.InventoryOwner is null,"inventory_independent_selected_owner_fence");
  sut.manualLevel.DisplayState=good.DisplayState(c);Check(sut.InventoryOwner?.Source.CharacterId=="A","selectedA_inventory_owner");
  sut.lobbyWire!.EnteredWorld=false;Check(sut.InventoryOwner is null,"inventory_requires_completed_directory");
  good.Invalidate();Check(good.Last is null&&good.DisplayState(c) is null,"invalidate_clears_display");
  var afterInvalidate=good.Read(c);if(afterInvalidate is not null)Reject(()=>good.Receive(NewConfiguredManualLevelProtocol.State,Reply(afterInvalidate,Ledger("B")),c),"invalidated22_cannot_relearn_owner");
  return checks;
 }
}

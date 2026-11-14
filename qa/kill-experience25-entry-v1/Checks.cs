using System.Text;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business;
static class Checks
{
 static int groups;
 static void Require(bool value,string label){if(!value)throw new Exception(label);}
 static void Reject(Action work,string label){try{work();}catch(InvalidDataException){return;}throw new Exception(label);}
 static NewTrainingEquipmentRequest Read(NewDefault1267Agreement? a=null,NewKillExperienceAgreement? xp=null)=>new(1,NewTrainingEquipmentProtocol.ModeFor(a,xp),1,new("char",1,1,1,1,1),NewTrainingEquipmentOperation.Read,NewTrainingEquipmentAction.None,-1,"",Guid.Empty,0){Default1267=a,KillExperience=xp};
 static NewManualLevelState Ledger(string character="char",int schema=24,string? profile=null)=>new(new(character,1,1,1,1,1,new string('a',64)),schema,profile??NewKillExperienceAgreement.Current.Profile,NewKillExperienceLaunch.LedgerUiContract,NewConfiguredManualLevelProtocol.Policy,NewConfiguredManualLevelProtocol.TableSha256,1,1,25,0,25,10);
 static void Main()
 {
  var old=Read();var bytes=NewTrainingEquipmentProtocol.EncodeRequest(old);Require(NewTrainingEquipmentProtocol.DecodeRequest(bytes)==old,"old14 roundtrip");Require(!Encoding.UTF8.GetString(bytes).Contains("killExperience")&&!Encoding.UTF8.GetString(bytes).Contains("default1267"),"old14 optional wire unchanged");groups++;
  var xp=NewKillExperienceAgreement.Current;var r=Read(xp:xp);var b=NewTrainingEquipmentProtocol.EncodeRequest(r,null,xp);Require(NewTrainingEquipmentProtocol.DecodeRequest(b,null,xp)==r,"24 roundtrip");Reject(()=>NewTrainingEquipmentProtocol.DecodeRequest(b),"24 cannot enter14");Require(!NewTrainingEquipmentProtocol.Shape(r with{KillExperience=null},null,xp),"omitted24 agreement");Require(!NewTrainingEquipmentProtocol.AgreementShape(null,xp with{Schema=14}),"wrong schema");groups++;
  var a=new NewDefault1267Agreement(1,NewDefault1267Protocol.Mode,22,NewDefault1267Protocol.Profile,new string('a',64),new string('b',64));var r22=Read(a);Require(NewTrainingEquipmentProtocol.DecodeRequest(NewTrainingEquipmentProtocol.EncodeRequest(r22,a),a)==r22,"22 preserved");Require(!NewTrainingEquipmentProtocol.AgreementShape(a,xp),"mutual exclusion");Reject(()=>NewTrainingEquipmentProtocol.DecodeRequest(b,a),"24 cannot enter22");groups++;
  var context=new NewManualClientContext(1,1,1,1,1);var state=new NewConfiguredManualLevelClientState();state.AuthenticateTrainingEquipment(context,null,"char",xp);var read=state.Read(context)!;var delivery=state.Receive(NewConfiguredManualLevelProtocol.State,new(read.RequestId,true,"state",Ledger()),context);Require(delivery.Kind=="State"||delivery.Kind=="Read","actual accepted ledger result");Require(state.Last?.Earned==25&&state.Last.Available==25,"actual24 balance");groups++;
  foreach(var bad in new[]{Ledger("other"),Ledger(schema:14),Ledger(profile:NewTrainingEquipmentProtocol.StorageProfile)}){var c=new NewConfiguredManualLevelClientState();c.AuthenticateTrainingEquipment(context,null,"char",xp);var q=c.Read(context)!;Reject(()=>c.Receive(NewConfiguredManualLevelProtocol.State,new(q.RequestId,true,"state",bad),context),"wrong owner/schema/profile must fault");Require(c.Faulted,"invalid ledger fault");}groups++;
  Reject(()=>new NewConfiguredManualLevelClientState().AuthenticateTrainingEquipment(context,a,"char",xp),"mixed auth");Reject(()=>new NewConfiguredManualLevelClientState().AuthenticateTrainingEquipment(context,null,null,xp),"missing selected identity");groups++;
  var join=new NewConfiguredWorldJoinResult(true,"",new string('a',64),new(1,1000001,1,1,0,0)){KillExperience=xp};var wire=System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(join,NewConfiguredWorldContract.Json);Require(System.Text.Json.JsonSerializer.Deserialize<NewConfiguredWorldJoinResult>(wire,NewConfiguredWorldContract.Json)?.KillExperience==xp,"join ack contract roundtrip");groups++;
  Console.WriteLine($"PASS {groups} focused contract/ledger groups; no Store/Host/Client app loaded");
 }
}

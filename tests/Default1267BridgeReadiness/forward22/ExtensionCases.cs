using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public static class ManualForwardingExtensionCases
{
 public static int Run()
 {
  int n=0;void Check(bool v,string name){n++;if(!v)throw new Exception(name);Console.WriteLine("CHECK extension/"+name);}
  void Reject(Action a,string name){bool hit=false;try{a();}catch(InvalidDataException){hit=true;}Check(hit,name);}
  var agreement=new NewDefault1267Agreement(1,NewDefault1267Protocol.Mode,22,NewDefault1267Protocol.Profile,new string('a',64),new string('b',64));
  var c=new NewManualClientContext(1,2,1,1,1);
  NewConfiguredWorldMain New(string? selected,NewDefault1267Agreement? a)=>new(){ManualContext=c,admittedDefault1267=a,manualLevel=new(c),lobbyJoining=selected is null?null:new(new(selected))};
  NewManualLevelState Ledger(string who,NewManualClientContext ctx,bool mode22)=>new(new(who,ctx.ServerConnection,ctx.MapId,ctx.MapEpoch,ctx.WorldRevision,0,new string('c',64)),mode22?22:14,mode22?NewDefault1267Protocol.Profile:NewTrainingEquipmentProtocol.StorageProfile,mode22?NewDefault1267Ledger.UiContract:NewTrainingEquipmentProtocol.LedgerUiContract,NewConfiguredManualLevelProtocol.Policy,NewConfiguredManualLevelProtocol.TableSha256,1,1,100,0,100,10);
  void Deliver(NewConfiguredManualLevelClient client,NewManualClientContext ctx,string who,bool mode22=true)
  {var q=client.ActualState.Read(ctx)??throw new Exception("expected_actual_read");client.ActualState.Receive(NewConfiguredManualLevelProtocol.State,new(q.RequestId,true,"state",Ledger(who,ctx,mode22)),ctx);}
  foreach(string who in new[]{"A","B"})
  {
   var s=New("A",agreement);s.ExerciseActualManualAuthenticationCallSite();Check(s.manualLevel.WrapperAuthenticated&&s.manualLevel.ViewMarked22,"actual_wrapper_initialized");
   if(who=="B"){Reject(()=>Deliver(s.manualLevel,c,who),"main_selectedA_firstB_reject");Check(s.manualLevel.DisplayState is null,"bad_no_wrapper_display");}
   else{Deliver(s.manualLevel,c,who);Check(s.manualLevel.DisplayState?.Scope.CharacterId=="A","actual_main_wrapper_state_A");}
  }
  var missing=New(null,agreement);Reject(missing.ExerciseActualManualAuthenticationCallSite,"actual_main_missing_handoff_reject");Check(!missing.manualLevel.WrapperAuthenticated,"missing_not_authenticated");
  foreach(string reply in new[]{"A","B"})
  {
   var s=New("A",agreement);s.ExerciseActualManualAuthenticationCallSite();Deliver(s.manualLevel,c,"A");s.manualLevel.Invalidate();
   Check(!s.manualLevel.WrapperAuthenticated&&s.manualLevel.DisplayState is null,"actual_wrapper_invalidate");
   // Bypass only UI issuance for a direct regression check of the REAL invalidated State.
   Reject(()=>Deliver(s.manualLevel,c,reply),"invalidated22_reject_"+reply);Check(s.manualLevel.ActualState.Last is null,"invalidated_no_relearn");
  }
  foreach(string reply in new[]{"A","B"})
  {
   var s=New("A",agreement);s.ExerciseActualManualAuthenticationCallSite();Deliver(s.manualLevel,c,"A");
   var next=c with{LocalConnection=2,ServerConnection=3};s.ManualContext=next;s.manualLevel.SetTestContext(next);s.lobbyJoining=new(new("B"));s.ExerciseActualManualAuthenticationCallSite();
   if(reply=="A")Reject(()=>Deliver(s.manualLevel,next,reply),"new_selectedB_reject_oldA");
   else{Deliver(s.manualLevel,next,reply);Check(s.manualLevel.DisplayState?.Scope.CharacterId=="B","new_selectedB_acceptB");}
  }
  var legacy=New(null,null);legacy.ExerciseActualManualAuthenticationCallSite();Deliver(legacy.manualLevel,c,"legacy",false);Check(legacy.manualLevel.DisplayState?.Scope.CharacterId=="legacy"&&!legacy.manualLevel.ViewMarked22,"legacy_actual_call_unchanged");
  var c2=c with{LocalConnection=2,ServerConnection=3};legacy.ManualContext=c2;legacy.manualLevel.SetTestContext(c2);legacy.admittedDefault1267=agreement;legacy.lobbyJoining=new(new("A"));legacy.ExerciseActualManualAuthenticationCallSite();Deliver(legacy.manualLevel,c2,"A");Check(legacy.manualLevel.ViewMarked22&&legacy.manualLevel.DisplayState?.StorageSchemaVersion==22,"legacy_to22");
  var c3=c2 with{LocalConnection=3,ServerConnection=4};legacy.ManualContext=c3;legacy.manualLevel.SetTestContext(c3);legacy.admittedDefault1267=null;legacy.lobbyJoining=null;legacy.ExerciseActualManualAuthenticationCallSite();Deliver(legacy.manualLevel,c3,"otherLegacy",false);Check(!legacy.manualLevel.ViewMarked22&&legacy.manualLevel.DisplayState?.Scope.CharacterId=="otherLegacy","22_to_legacy_clears_expectation");
  foreach(string selected in new[]{""," ",new string('x',129)}){var s=New(selected,agreement);Reject(s.ExerciseActualManualAuthenticationCallSite,"bad_selected_shape");}
  var wrapper=new NewConfiguredManualLevelClient(c);Reject(()=>wrapper.AuthenticateTrainingEquipment(c,null,"A"),"null_agreement_selected_disallowed");
  return n;
 }
}
public static class ExtensionProgram {public static void Main(){int n=ManualForwardingExtensionCases.Run();Console.WriteLine("PASS extension="+n);}}

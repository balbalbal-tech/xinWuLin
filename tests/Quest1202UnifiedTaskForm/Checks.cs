using Jianxia2.Client.UI;
sealed class Clock:TimeProvider {public long Now;public override long GetTimestamp()=>Now;public override long TimestampFrequency=>1000;}
static class Checks {
 static void Need(bool value,string why){if(!value)throw new Exception(why);}
 static NewQuest1202ViewSnapshot Snapshot(string token="aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa",NewQuest1202ViewPhase phase=NewQuest1202ViewPhase.NotAccepted){
 var scope=new NewQuest1202ViewScope(1,1,1,1,100013420,13420,1002,1,NewQuest1202ViewSource.NpcRecordSha256,1,new string('b',64));
 var cap=new NewQuest1202ViewCapability(NewQuest1202ViewAction.Accept,token,scope,10);
 return new(NewQuest1202ViewMode.NewExecutionCandidate,NewQuest1202ViewSource.ModeId,NewQuest1202ViewSource.RegistrySha256,NewQuest1202ViewSource.QuestRowSha256,scope,true,phase,0,100,phase==NewQuest1202ViewPhase.NotAccepted,false,"blocked","blocked",phase==NewQuest1202ViewPhase.NotAccepted?cap:null);
 }
 static void Main(){
 var clock=new Clock();var adapter=new NewQuest1202TaskFormAdapter(clock);var source=Snapshot();NewQuest1202ViewIntent? sent=null;int count=0;
 adapter.Show(source,i=>{sent=i;count++;});var display=adapter.Current!;Need(display.CanExecute&&display.Title==NewQuest1202ViewSource.Name&&display.ConditionText.Contains("prototype1087"),"projection");
 adapter.Request(display,NewSourceTaskFormAction.Submit);Need(count==0,"wrong action");adapter.Request(display,NewSourceTaskFormAction.Accept);adapter.Request(display,NewSourceTaskFormAction.Accept);Need(count==1&&sent?.OpaqueCapabilityToken==source.AcceptCapability!.OpaqueToken&&sent.Scope==source.Scope&&adapter.Current!.Waiting,"delegate once exact");
 adapter.Close();Need(!adapter.HasDefinitiveOutcome(display),"close not receipt");adapter.Show(Snapshot(new string('c',32)),_=>count++);Need(!adapter.Current!.CanExecute&&adapter.Current.OutcomeUnknown,"read not receipt");
 adapter.ConfirmOutcome("wrong",NewQuest1202ViewAction.Accept);Need(!adapter.HasDefinitiveOutcome(display),"wrong receipt");adapter.ConfirmOutcome(source.AcceptCapability!.OpaqueToken,NewQuest1202ViewAction.Accept);adapter.Refresh();Need(adapter.HasDefinitiveOutcome(display)&&adapter.Current!.CanExecute,"exact outcome");
 var expiring=adapter.Current!;clock.Now=10000;adapter.Refresh();Need(!adapter.Current!.CanExecute,"model expiry");adapter.Request(expiring,NewSourceTaskFormAction.Accept);Need(count==1,"stale callback");
 adapter.ResetSession();adapter.Show(Snapshot() with{Mode=NewQuest1202ViewMode.SourceReadOnly},_=>count++);Need(!adapter.Current!.CanExecute,"readonly");
 adapter.Close();adapter.Show(Snapshot(new string('d',32)),_=>count++);var unresolved=adapter.Current!;adapter.Request(unresolved,NewSourceTaskFormAction.Accept);adapter.ResetSession();Need(!adapter.HasDefinitiveOutcome(unresolved),"reset not old receipt");
 Console.WriteLine("PASS projection, exact once-only delegation, timeout, retired callbacks, readonly and unresolved outcome boundaries; no native UI.");
 }
}

using Jianxia2.Client.UI;
sealed class Clock:TimeProvider {public long Now;public override long GetTimestamp()=>Now;public override long TimestampFrequency=>1000;}
static class Checks {
 static void Need(bool v,string why){if(!v)throw new Exception(why);}
 static NewQuest1201ViewSnapshot Snapshot(NewQuest1201ViewPhase phase,string token="aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa",bool receipt=false,long delta=70){
 bool accept=phase==NewQuest1201ViewPhase.NotAccepted,talk=phase==NewQuest1201ViewPhase.Active,submit=phase==NewQuest1201ViewPhase.Ready;
 var scope=new NewQuest1201ViewScope(1,1,1,accept?100013154:100013420,accept?13154u:13420u,accept?1001u:1002u,1,accept?NewQuest1201ViewSource.PublisherRecordSha256:NewQuest1201ViewSource.VerifierRecordSha256,receipt?2:1,new string('b',64));
 var action=accept?NewQuest1201ViewAction.Accept:talk?NewQuest1201ViewAction.BeginTalk:NewQuest1201ViewAction.Submit;
 var cap=new NewQuest1201ViewCapability(action,token,scope,10,NewQuest1201ViewSource.PolicySha256);
 var rec=receipt?new NewQuest1201ViewReceipt(true,2,scope.CheckpointSha256,new string('c',64),NewQuest1201ViewAction.Submit,delta,170):null;
 return new(NewQuest1201ViewMode.NewExecutionCandidate,NewQuest1201ViewSource.PolicySha256,NewQuest1201ViewSource.QuestRowSha256,scope,true,phase,submit||phase==NewQuest1201ViewPhase.Completed?1:0,receipt?170:100,accept,submit,"no accept","no submit",accept?cap:null,submit?cap:null,rec,talk,talk?cap:null);
 }
 static void Main(){
 var clock=new Clock();var a=new NewQuest1201TaskFormAdapter(clock);int sent=0;NewQuest1201ViewIntent? intent=null;
 var accept=Snapshot(NewQuest1201ViewPhase.NotAccepted);a.Show(accept,i=>{sent++;intent=i;});var shown=a.Current!;a.Request(shown,NewSourceTaskFormAction.Accept);a.Request(shown,NewSourceTaskFormAction.Accept);Need(sent==1&&intent?.PolicySha256==NewQuest1201ViewSource.PolicySha256&&intent.Scope==accept.Scope&&a.Current!.Waiting,"exact once");
 a.Close();a.Show(Snapshot(NewQuest1201ViewPhase.Active,new string('d',32)),_=>sent++);Need(a.Current!.OutcomeUnknown&&!a.Current.CanExecute&&!a.HasDefinitiveOutcome(shown),"inspect not receipt");a.ConfirmRead(accept.AcceptCapability!.OpaqueToken);Need(!a.HasDefinitiveOutcome(shown),"read cannot settle mutation");a.ConfirmOutcome(accept.AcceptCapability.OpaqueToken,NewQuest1201ViewAction.Accept);Need(a.HasDefinitiveOutcome(shown)&&a.Current!.CanExecute,"exact mutation outcome");
 var read=a.Current!;a.Request(read,NewSourceTaskFormAction.BeginTalk);a.Close();Need(a.HasDefinitiveOutcome(read),"close retires read only");
 object ack=new();Need(a.TrackAcknowledgement(ack),"ack track");a.Show(Snapshot(NewQuest1201ViewPhase.Ready,new string('e',32)),_=>sent++);Need(!a.Current!.CanExecute&&a.Current.OutcomeUnknown,"ack blocks new inspection");a.ConfirmRead(new string('d',32));a.ConfirmAcknowledgement(new object());Need(!a.HasAcknowledgementOutcome(ack),"wrong ack not settled");a.ConfirmAcknowledgement(ack);Need(a.HasAcknowledgementOutcome(ack)&&a.Current!.CanExecute,"exact ack outcome");
 var submit=a.Current!;a.Request(submit,NewSourceTaskFormAction.Submit);try{a.Show(Snapshot(NewQuest1201ViewPhase.Completed,receipt:true,delta:200),_=>sent++);throw new Exception("bad 200 accepted");}catch(InvalidDataException){}Need(!a.HasDefinitiveOutcome(submit),"bad receipt not settled");
 a.Show(Snapshot(NewQuest1201ViewPhase.Completed,receipt:true),_=>sent++);Need(a.Current!.OutcomeUnknown,"before settlement");a.ConfirmOutcome(new string('e',32),NewQuest1201ViewAction.Submit);Need(!a.Current!.OutcomeUnknown&&!a.Current.CanExecute&&a.Current.KnownRewardText.Contains("70"),"70 receipt clears uncertainty even no next action");
 a.ResetSession();a.Show(Snapshot(NewQuest1201ViewPhase.Active,new string('f',32)),_=>sent++);clock.Now=10000;a.Refresh();Need(!a.Current!.CanExecute,"original lease expiry");
 a.ResetSession();object oldAck=new();Need(a.TrackAcknowledgement(oldAck),"second ack");a.ResetSession();Need(!a.HasAcknowledgementOutcome(oldAck),"reset not receipt");a.Show(Snapshot(NewQuest1201ViewPhase.Active) with{Mode=NewQuest1201ViewMode.SourceReadOnly},_=>sent++);Need(!a.Current!.CanExecute,"readonly");
 Console.WriteLine("PASS typed capability delegation, read retirement versus ACK mutation, exact outcome, 70XP receipt, expiry and session non-settlement; no native/network.");
 }
}

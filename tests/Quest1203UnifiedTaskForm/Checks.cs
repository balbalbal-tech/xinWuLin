using Jianxia2.Client.UI;
static class Checks {
 static void Need(bool x,string reason){if(!x)throw new Exception(reason);}
 static NewQuest1203ViewSnapshot Explore(string token)=>new(NewQuest1203ViewMode.NewExecutionCandidate,NewQuest1203ViewSource.PolicyId,NewQuest1203ViewSource.QuestRowSha256,new(1,1,1,1,1,1,new string('a',64),NewQuest1203TargetKind.GuideLandmark,0,0,0,0,2,NewQuest1203ViewSource.GuideRowSha256),true,NewQuest1203ViewPhase.Active,0,200,true,"",new(NewQuest1203ViewAction.Explore,token,new(1,1,1,1,1,1,new string('a',64),NewQuest1203TargetKind.GuideLandmark,0,0,0,0,2,NewQuest1203ViewSource.GuideRowSha256),10));
 static void Main(){
 Need((int)NewSourceTaskFormAction.Inspect==3&&(int)NewSourceTaskFormAction.Explore==4,"stable ordinals");
 var a=new NewQuest1203TaskFormAdapter();int sends=0;NewQuest1203ViewIntent? intent=null;Action<NewQuest1203ViewIntent> send=i=>{sends++;intent=i;};
 var s=Explore(new string('a',32));a.Show(s,send);var old=a.Current!;Need(old.Action==NewSourceTaskFormAction.Explore&&old.CanExecute,"explicit explore");
 a.Request(old,NewSourceTaskFormAction.Accept);Need(sends==0,"not accept");a.Request(old,NewSourceTaskFormAction.Explore);a.Request(old,NewSourceTaskFormAction.Explore);Need(sends==1&&intent?.Action==NewQuest1203ViewAction.Explore&&!a.HasDefinitiveOutcome(old),"unique original model intent");
 a.Close();a.Show(Explore(new string('b',32)),send);Need(!a.Current!.CanExecute&&a.Current.OutcomeUnknown,"close and fresh read preserve unknown");
 a.ConfirmOutcome(new string('b',32),NewQuest1203ViewAction.Explore);a.ConfirmOutcome(new string('a',32),NewQuest1203ViewAction.Accept);Need(!a.HasDefinitiveOutcome(old),"exact token and action");
 a.ConfirmOutcome(new string('a',32),NewQuest1203ViewAction.Explore);Need(a.HasDefinitiveOutcome(old)&&a.Current!.CanExecute&&!a.Current.OutcomeUnknown,"admitted exact outcome");
 var next=a.Current!;a.Request(next,NewSourceTaskFormAction.Explore);a.ResetSession();Need(!a.HasDefinitiveOutcome(next),"reset not old outcome proof");
 a.Show(s with{Mode=NewQuest1203ViewMode.SourceReadOnly},send);Need(!a.Current!.CanExecute,"readonly remains blocked");
 var m=new NewQuest1203ViewModel();bool rejected=false;try{m.Show(s with{Phase=NewQuest1203ViewPhase.Ready,ServerConditionProgress=1,Receipt=new(true,1,s.Scope.AggregateSha256,Guid.NewGuid(),NewQuest1203ViewAction.Explore,650,200)},true);}catch(InvalidDataException){rejected=true;}Need(rejected,"explore cannot reward650");
 Console.WriteLine("PASS: explicit Explore; unique typed capability; exact outcome; close/read/reset uncertainty; readonly; original receipt guard. Pure adapter only; no native or network.");
 }
}

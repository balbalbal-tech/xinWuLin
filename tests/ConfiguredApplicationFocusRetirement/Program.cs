using Godot;using Jianxia2.Client.Business;
static class Program
{
 static int count;static void Check(bool ok,string name){count++;if(!ok)throw new Exception(name);}
 static void Main()
 {
  Check(Node.NotificationApplicationFocusOut!=Node.NotificationWMWindowFocusOut,"distinct actual Godot notification constants");
  foreach(bool motion in new[]{false,true})
  foreach(int notification in new[]{Node.NotificationApplicationFocusOut,Node.NotificationWMWindowFocusOut,Node.NotificationWMCloseRequest})
  {
   var main=new NewConfiguredWorldMain(motion);var target=main.SelectedTarget;var request=main.AcceptedRequest;
   main._Notification(notification);
   Check(!main.AttackActive&&!main.ApproachActive&&!main.All31MotionActive,"existing three cancellation routes retire local activity");
   Check(main.AttackCancels==1&&main.ApproachCancels==1&&main.MotionCancels==1,"each route called once");
   Check(main.SourceCancels==(motion?1:0),"source display respects existing opt-in gate");
   main._Notification(Node.NotificationApplicationFocusOut);
   Check(!main.AttackActive&&!main.ApproachActive&&!main.All31MotionActive,"duplicate deactivation stays retired");
   Check(ReferenceEquals(main.SelectedTarget,target)&&ReferenceEquals(main.AcceptedRequest,request)&&main.Sends==0,"routing does not clear selection or send new command");
  }
  var untouched=new NewConfiguredWorldMain(true);untouched._Notification(-123);
  Check(untouched.AttackCancels==0&&untouched.ApproachCancels==0&&untouched.MotionCancels==0,"unrelated notification has no cancellation");
  Console.WriteLine($"PASS {count} actual SourceMotion partial notification routing checks; Godot/owner adapters, not OS delivery or real Main scene");
 }
}

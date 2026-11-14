using Godot;using Jianxia2.Client.UI;
static class Program{
 static void A(bool x,string s){if(!x)throw new Exception(s);}static InputEventKey K()=>new(){Keycode=Key.Key1};
 static void Main(){
 {var u=new GameUi();u.CombatTestSkillsInput(K());A(u.Sent==1&&u.Reasons==0,"success does not overwrite");u.CombatTestSkillsInput(K());A(u.Sent==1&&u.Reasons==1,"pending reason no second cast");}
 {var u=new GameUi();u.Book.UpdateGates(1,2,new[]{new Jianxia2.Client.Business.CombatTestSkillGate(1,false,"weapon")},10);u.Sender(0).Disabled=true;u.CombatTestSkillsInput(K());A(u.Sent==0&&u.Reasons==1,"disabled gate keyboard reason");u.Mouse();A(u.Reasons==1&&!u.LastDispatch,"mouse silent");}
 {var u=new GameUi();u.DropSubscriber();u.Mouse();A(!u.LastDispatch&&!u.Book.Pending,"no subscriber not dispatched");u.CombatTestSkillsInput(K());A(u.Reasons==0&&u.Sent==0&&!u.Book.Pending,"no false rejection");}
 foreach(Action<GameUi> change in new Action<GameUi>[]{u=>u._ordinarySkillBar=new(),u=>u._combatTestHudOwner!.Queued=true,u=>u._combatTestHudGroup!.Visible=false,u=>u.TextFocused=true,u=>u.ModalOpen=true}){var u=new GameUi();u.Book.Suspend();change(u);A(!u.CombatTestSkillsInput(K())&&u.Sent==0&&u.Reasons==0,"invalid owner hidden focus no stale reason");}
 {var u=new GameUi();u.Book.Suspend();u.StaleMouse();A(u.Sent==0&&u.Reasons==0,"old epoch silent");}
 Console.WriteLine("PASS actual input/dispatch: success quiet, current gate explanation, no duplicate intent, absent handler unlatches, invalid HUD silent");}
}

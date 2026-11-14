using Godot;using Jianxia2.Client.UI;
static class Program{
 static void Assert(bool v,string s){if(!v)throw new Exception(s);}
 static InputEventKey KeyEvent(int slot=0)=>new(){Keycode=Key.Key1+slot};
 static void Main(){
 for(int i=0;i<9;i++){var u=new GameUi();Assert(u.CombatTestSkillsInput(KeyEvent(i))&&u.Sent==1&&u.Last?.Level==1,"digit");u.Mouse();u.CombatTestSkillsInput(KeyEvent(i));Assert(u.Sent==1,"shared pending");}
 foreach(Action<InputEventKey> modify in new Action<InputEventKey>[]{k=>k.Pressed=false,k=>k.Echo=true,k=>k.CtrlPressed=true,k=>k.AltPressed=true,k=>k.ShiftPressed=true,k=>k.MetaPressed=true,k=>k.Keycode=Key.Other}){var u=new GameUi();var k=KeyEvent();modify(k);Assert(!u.CombatTestSkillsInput(k)&&u.Sent==0,"key exclusion");}
 foreach(Action<GameUi> modify in new Action<GameUi>[]{u=>u.TextFocused=true,u=>u.ModalOpen=true,u=>u.Page="world",u=>u.CombatTestSkillsAvailable=false,u=>u._ordinarySkillBar=new(),u=>u._combatTestHudGroup!.Visible=false,u=>u._combatTestSlots[0]!.Visible=false,u=>u._combatTestHudOwner!.Queued=true,u=>u.Queued=true}){var u=new GameUi();modify(u);Assert(!u.CombatTestSkillsInput(KeyEvent())&&u.Sent==0,"current gate");}
 {var u=new GameUi();u.StaleMouse();Assert(u.Sent==0,"old epoch");u.Sender(0).Disabled=true;Assert(u.CombatTestSkillsInput(KeyEvent())&&u.Sent==0,"sender disabled");}
 {var u=new GameUi();u.Book.Suspend();u.CombatTestSkillsInput(KeyEvent());Assert(u.Sent==0,"stale gates");}
 {var u=new GameUi();u.Book.Select(1,2);u.Book.Bind(0);u.CombatTestSkillsInput(KeyEvent());Assert(u.Last?.Level==2,"current binding");}
 Console.WriteLine("PASS shared dispatch, 1-9, pending, focus/modifiers, HUD lifetime and current binding; controlled facades only");}
}

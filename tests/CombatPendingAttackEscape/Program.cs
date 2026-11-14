using System;
using Godot;
namespace Godot {
 public class InputEvent { }
 public enum Key { Escape, Other }
 public class InputEventKey : InputEvent { public bool Pressed {get;set;} public bool Echo {get;set;} public Key Keycode {get;set;} public bool CtrlPressed {get;set;} public bool AltPressed {get;set;} public bool MetaPressed {get;set;} public bool ShiftPressed {get;set;} }
}
namespace Jianxia2.Client.Business {
 public partial class BusinessMain {
  bool CombatTestUiAlive=true; readonly Ui _ui=new(); readonly Intent _combatTestClickAttack=new(); object? _combatTestSkillApproachOwner; readonly Window window=new(); readonly Viewport viewport=new(); int cancelled;
  sealed class Ui { public string Page="adventure"; public bool ModalOpen; public bool TextFocused; public string Notice=""; public void SetAdventureNotice(string text)=>Notice=text; }
  sealed class Intent { public bool PendingAttack; }
  sealed class Window { public bool Focus=true; public bool HasFocus()=>Focus; }
  sealed class Viewport { public int Handled; public void SetInputAsHandled()=>Handled++; }
  Window GetWindow()=>window; Viewport GetViewport()=>viewport;
  // Explicit cancel-chain double; no server/transport, no engine input dispatch.
  void CancelCombatTestClickAttack(string reason) { if(reason!="explicit_escape_cancel")throw new Exception(reason);cancelled++;_combatTestClickAttack.PendingAttack=false;_combatTestSkillApproachOwner=null; }
  static InputEventKey Escape()=>new(){Pressed=true,Keycode=Key.Escape};
  static void Require(bool v,string label){if(!v)throw new Exception(label);}
  static void Main() {
   var b=new BusinessMain(); Require(!b.CancelPendingCombatTestAttackInput(Escape()),"idle");
   b._combatTestClickAttack.PendingAttack=true; Require(b.CancelPendingCombatTestAttackInput(Escape())&&b.cancelled==1&&b.viewport.Handled==1,"click continuation");
   var repeat=Escape();repeat.Echo=true;Require(b.CancelPendingCombatTestAttackInput(repeat)&&b.cancelled==1,"held repeat cannot fall through to leave");
   var release=Escape();release.Pressed=false;Require(!b.CancelPendingCombatTestAttackInput(release),"release clears latch");
   Require(!b.CancelPendingCombatTestAttackInput(Escape())&&b.cancelled==1,"new press keeps old idle behavior");
   b._combatTestSkillApproachOwner=new(); Require(b.CancelPendingCombatTestAttackInput(Escape())&&b.cancelled==2,"explicit skill continuation");
   foreach(Action<InputEventKey> change in new Action<InputEventKey>[] {k=>k.Pressed=false,k=>k.Echo=true,k=>k.Keycode=Key.Other,k=>k.CtrlPressed=true,k=>k.AltPressed=true,k=>k.MetaPressed=true,k=>k.ShiftPressed=true}) {
    b._combatTestSkillApproachOwner=new();var key=Escape();change(key);Require(!b.CancelPendingCombatTestAttackInput(key)&&b.cancelled==2,"key exclusion");
   }
   Require(!b.CancelPendingCombatTestAttackInput(new InputEvent()),"nonkey");
   foreach(Action<BusinessMain> change in new Action<BusinessMain>[] {x=>x.CombatTestUiAlive=false,x=>x._ui.Page="business",x=>x._ui.ModalOpen=true,x=>x._ui.TextFocused=true,x=>x.window.Focus=false}) {
    var x=new BusinessMain();x._combatTestSkillApproachOwner=new();change(x);Require(!x.CancelPendingCombatTestAttackInput(Escape())&&x.cancelled==0&&x.viewport.Handled==0,"context exclusion");
   }
   Console.WriteLine("PASS: real Escape helper; idle/repeated/continuation/key/context cases. UI/cancel chain are doubles; no native or server acceptance.");
  }
 }
}

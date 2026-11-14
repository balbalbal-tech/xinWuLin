using System;
using Godot;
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
  static void Main() {}
 }
}

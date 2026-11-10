using Godot;
using Jianxia2.Client.Business;
public partial class HintProbe:Node
{
 private int checks;private void Check(bool b,string message){if(!b)throw new Exception(message);GD.Print($"PASS {++checks} {message}");}
 private void TruthTable()
 {
  for(int mask=0;mask<4096;mask++)
  {
   bool B(int bit)=>(mask&(1<<bit))!=0;
   var gate=new NewConfiguredBasicAttackGate(B(0),B(1),B(2),B(3),B(4),B(5),B(6),B(7),B(8),B(9),B(10),B(11));
   bool original=B(0)&&B(1)&&B(2)&&B(3)&&B(4)&&B(5)&&B(6)&&!B(7)&&!B(8)&&!B(9)&&!B(10)&&B(11);
   if(gate.Allows!=original||(gate.Reason==NewConfiguredBasicAttackUnavailableReason.None)!=original)throw new Exception("truth table "+mask);
   var fails=new[]{(!B(0),NewConfiguredBasicAttackUnavailableReason.Disabled),(!B(1),NewConfiguredBasicAttackUnavailableReason.Disconnected),(!B(2),NewConfiguredBasicAttackUnavailableReason.EntryNotReady),(!B(4),NewConfiguredBasicAttackUnavailableReason.WorldNotCurrent),(!B(3),NewConfiguredBasicAttackUnavailableReason.PlayerCannotAct),(!B(5),NewConfiguredBasicAttackUnavailableReason.TargetNotAdmitted),(B(9),NewConfiguredBasicAttackUnavailableReason.ModalOpen),(B(7),NewConfiguredBasicAttackUnavailableReason.TextFocused),(B(10),NewConfiguredBasicAttackUnavailableReason.NpcPending),(B(8),NewConfiguredBasicAttackUnavailableReason.MovingOrTraveling),(!B(6),NewConfiguredBasicAttackUnavailableReason.CombatNotReady),(!B(11),NewConfiguredBasicAttackUnavailableReason.PoseNotCurrent)};
   if(gate.Reason!=fails.FirstOrDefault(x=>x.Item1).Item2)throw new Exception("priority "+mask);
  }
  Check(true,"4096 original Allows / Reason None equivalence and deterministic multi-failure priorities");
 }
 public override async void _Ready()
 {
  try
  {
   TruthTable();var m=new NewConfiguredWorldMain();AddChild(m);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);m.Initialize();Check(!m.Button.Disabled&&m.Notice.Contains("气血"),"actual created selected target bar ready");
   m.Button.EmitSignal(Button.SignalName.Pressed);Check(m.Sent==1,"actual connected Pressed callback reaches final-entry spy once");var stale=m.CaptureCallback();
   var line=new LineEdit{Position=new(10,10),CustomMinimumSize=new(200,30)};AddChild(line);line.GrabFocus();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);m.Refresh();Check(m.Button.Disabled&&m.Notice.Contains("文字输入")&&m.Button.TooltipText.Contains("文字输入"),"real LineEdit focus explains disabled bar and tooltip");stale();Check(m.Sent==1,"captured actual callback rechecks real focus and does not reach final entry");line.ReleaseFocus();
   var text=new TextEdit{Position=new(10,50),CustomMinimumSize=new(200,80)};AddChild(text);text.GrabFocus();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);m.Refresh();Check(m.Button.Disabled&&m.Notice.Contains("文字输入"),"real TextEdit focus gate");text.ReleaseFocus();
   m.Move(true);Check(m.Button.Disabled&&m.Notice.Contains("等待移动"),"queued movement spy has non-inferred waiting explanation");stale();Check(m.Sent==1,"movement callback not queued/sent");m.Move(false);
   m.NpcWait(true);Check(m.Notice.Contains("NPC"),"NPC pending explanation");m.Pose(false);Check(m.Notice.Contains("NPC"),"multiple failures use deterministic priority");m.NpcWait(false);Check(m.Notice.Contains("位置状态"),"target pose reason revealed when higher reason clears");m.Pose(true);
   m.Modal(true);stale();Check(m.Sent==1&&m.Button.TooltipText.Contains("关闭"),"aggregate modal spy explains and suppresses old callback");m.Modal(false);
   m.CombatPending();Check(m.Button.Disabled&&m.Notice.Contains("服务器确认"),"actual All31 pending state gives known confirmation hint not cooldown");stale();Check(m.Sent==1,"pending actual state still gates callback");
   m.RetireOwner();stale();Check(m.Sent==1&&m.Message.Contains("没有当前生命"),"captured callback after owner retirement sends nothing and clears selection");
   GD.Print($"PASS {checks} native basic attack reason/bar checks plus4096 exhaustive gates; peripheral owner and final-entry spies, no full Main/TCP");GetTree().Quit();
  }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
}

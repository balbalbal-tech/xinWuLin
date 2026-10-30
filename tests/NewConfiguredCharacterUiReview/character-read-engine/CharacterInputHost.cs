using Godot;
using Jianxia2.Client.Business;
// Only suppress automatic connection/startup/teardown. The tested input method
// and modal predicates are inherited from the actual full product Main assembly.
public partial class CharacterInputHost:NewConfiguredWorldMain
{
 public override void _Ready(){}
 public override void _Process(double delta){}
 public override void _Input(InputEvent input){}
 public override void _Notification(int what){}
 public override void _ExitTree(){}
}

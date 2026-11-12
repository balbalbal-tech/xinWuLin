using Probe;
static void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("CHECK "+label);}
var absent=new Subject();Check(!absent.Invoke(new InputEventKey())&&absent.Canceled==0&&absent.Cleared==0&&absent.viewport.Calls==0&&absent.status.Text=="","absent_view_no_mutation");
var valid=new Subject{presentation=new View()};Check(valid.Invoke(new InputEventKey())&&valid.Canceled==1&&valid.Cleared==1&&valid.presentation.Calls==1&&valid.presentation.Target==0&&valid.viewport.Calls==1,"escape_cancels_once");
var wrong=new Subject{presentation=new View()};Check(!wrong.Invoke(new InputEventKey{Keycode=Key.Other})&&wrong.Canceled==0&&wrong.presentation.Calls==0,"non_escape_no_mutation");
var modal=new Subject{presentation=new View(),BasicAttackModalOpen=true};Check(!modal.Invoke(new InputEventKey())&&modal.Canceled==0&&modal.presentation.Calls==0,"modal_keeps_selection");
Console.WriteLine("PASS 4");

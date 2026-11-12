using Godot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
public partial class StopPendingProbe : Node
{
 readonly List<string> checks=new();
 void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);checks.Add(label);GD.Print("CHECK "+label);}
 public override async void _Ready()
 {
  SubViewport? viewport=null;Button? button=null;Button? freed=null;Button? disposing=null;bool success=false;
  try
  {
   viewport=new SubViewport{Size=new Vector2I(960,540),OwnWorld3D=true};AddChild(viewport);
   var root=new Control{Size=new Vector2(960,540)};viewport.AddChild(root);
   var flow=new HFlowContainer{Position=new Vector2(444,12),Size=new Vector2(504,100)};root.AddChild(flow);
   button=new Button{Text="停止步行"};flow.AddChild(button);flow.AddChild(new Button{Text="重新连接"});flow.AddChild(new Button{Text="退出"});
   var f=new ControlledStopSlice(button);
   f.Supply(true,true,false);f.Refresh(0);Check(button.Text=="停止步行"&&!button.Disabled&&button.Visible&&!f.Pending,"ready_label");
   f.Supply(true,false,true);f.Refresh(0);Check(button.Text=="等待停止确认…"&&button.Disabled&&button.Visible&&f.Pending,"pending_label_disabled");
   f.Retire();Check(button.Text=="停止步行"&&!f.Pending&&f.Seconds==0&&button.Disabled,"direct_retire_same_frame");
   f.Supply(true,false,true,10);f.Refresh(0);Check(f.Pending&&f.FailCalls==0&&button.Text=="等待停止确认…","exact_ten_not_timeout");
   f.Refresh(.001);Check(!f.Pending&&f.Seconds==0&&button.Text=="停止步行"&&f.FailCalls==1&&f.FailReason=="停止步行未获确认；请重新连接核对服务器位置，不自动重试","timeout_same_frame");
   f.Supply(false,false,true);f.Refresh(0);f.Retire();Check(!button.Visible&&button.Disabled&&button.Text=="停止步行"&&!f.Pending,"excluded_stays_hidden");
   freed=new Button();var dead=new ControlledStopSlice(freed);freed.Free();dead.Supply(true,false,true,10);dead.Refresh(.001);dead.Retire();Check(!GodotObject.IsInstanceValid(freed)&&!dead.Pending&&dead.Seconds==0&&dead.FailCalls==1,"freed_button_safe");
   var empty=new ControlledStopSlice(null);empty.Supply(true,false,true,10);empty.Refresh(.001);empty.Retire();Check(!empty.Pending&&empty.Seconds==0&&empty.FailCalls==1,"null_button_safe");
   disposing=new Button();root.AddChild(disposing);var retiring=new ControlledStopSlice(disposing);retiring.Supply(true,false,true);retiring.Refresh(0);bool callback=false;
   disposing.TreeExiting+=()=>{retiring.Retire();callback=!retiring.Pending&&disposing.Text=="停止步行";};disposing.Free();Check(callback&&!GodotObject.IsInstanceValid(disposing),"tree_exit_retire_safe");
   foreach(var size in new[]{new Vector2I(960,540),new Vector2I(1280,720)})
   {
    viewport.Size=size;root.Size=size;flow.Position=new Vector2(size.X*.45f+12,12);flow.Size=new Vector2(size.X*.55f-24,100);
    f.Supply(true,false,true);f.Refresh(0);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
    var font=button.GetThemeFont("font");int fontSize=button.GetThemeFontSize("font_size");var style=button.GetThemeStylebox("disabled");float textWidth=font.GetStringSize(button.Text,HorizontalAlignment.Left,-1,fontSize).X;
    var rect=button.GetGlobalRect();Check(button.Visible&&button.Size.X>=textWidth+style.GetMinimumSize().X&&rect.Position.X>=0&&rect.End.X<=size.X&&rect.Position.Y>=0&&rect.End.Y<=size.Y,"local_layout_"+size.X);
   }
   success=true;
  }
  catch(Exception e){GD.PushError(e.ToString());}
  finally
  {
   if(viewport is not null&&GodotObject.IsInstanceValid(viewport))viewport.Free();
   if(success)
   {
    if(button is null||GodotObject.IsInstanceValid(button)){GD.PushError("owned_button_cleanup");GetTree().Quit(1);}
    else{GD.Print("PASS EXPLORER STOP PENDING 11");GetTree().Quit(0);}
   }
   else GetTree().Quit(1);
  }
 }
}

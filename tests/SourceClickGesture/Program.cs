using Godot;
using Jianxia2.Client.World;
int checks=0;void Check(bool ok,string message){if(!ok)throw new Exception(message);checks++;}
bool Click(Transform2D metric,Vector2 start,Vector2 physicalDelta,bool returnToStart=false)
{
    var gesture=new SourceClickGesture();var logicalStart=metric.AffineInverse()*start;var logicalEnd=metric.AffineInverse()*(start+physicalDelta);
    gesture.ObserveButton(MouseButton.Left,true,metric);gesture.Begin(MouseButton.Left,true,logicalStart,metric);gesture.ObserveMotion(logicalEnd,metric);
    if(returnToStart)gesture.ObserveMotion(logicalStart,metric);gesture.ObserveButton(MouseButton.Left,false,metric);bool click=gesture.TryRelease(MouseButton.Left,false);Check(!gesture.TryRelease(MouseButton.Left,false),"release is single use");return click;
}
var metrics=new[]{Transform2D.Identity,new Transform2D(new(1180f/1440,0),new(0,737f/900),new(42,77)),new Transform2D(new(2,0),new(0,2),new(0,0)),new Transform2D(new(.5f,0),new(0,1.5f),new(90,100)),new Transform2D(.3f,new Vector2(2,3))};
foreach(var metric in metrics)foreach(var start in new[]{Vector2.Zero,new Vector2(100,100),new Vector2(899,601)})foreach(var axis in new[]{Vector2.Right,Vector2.Down})
{
 Check(Click(metric,start,axis*15),"15 physical px click across scaling");Check(Click(metric,start,axis*16),"16 physical px source boundary click across scaling");Check(!Click(metric,start,axis*17),"17 physical px drag across scaling");Check(!Click(metric,start,axis*17,true),"drag-back stays drag across scaling");
}
var g=new SourceClickGesture();g.Begin(MouseButton.Left,true,Vector2.Zero,Transform2D.Identity);g.ObserveButton(MouseButton.Left,false,Transform2D.Identity);Check(g.TryRelease(MouseButton.Left,false),"source release with no held-motion observation clicks");
g.Begin(MouseButton.Left,true,Vector2.Zero,Transform2D.Identity);g.ObserveMotion(new(1,0),metrics[1]);g.ObserveButton(MouseButton.Left,false,metrics[1]);Check(!g.TryRelease(MouseButton.Left,false),"metric resize during motion cancels");
g.Begin(MouseButton.Left,true,Vector2.Zero,Transform2D.Identity);g.ObserveButton(MouseButton.Left,false,metrics[1]);Check(!g.TryRelease(MouseButton.Left,false),"metric resize at release cancels");
var translated=Transform2D.Identity;translated.Origin=new(1000,-1000);g.Begin(MouseButton.Left,true,new(100,100),Transform2D.Identity);g.ObserveMotion(new(115,100),translated);g.ObserveButton(MouseButton.Left,false,translated);Check(g.TryRelease(MouseButton.Left,false),"desktop window translation ignored in distance metric");
g.Begin(MouseButton.Left,true,Vector2.Zero,Transform2D.Identity);g.ObserveMotion(new(float.NaN,0),Transform2D.Identity);g.ObserveButton(MouseButton.Left,false,Transform2D.Identity);Check(!g.TryRelease(MouseButton.Left,false),"nonfinite motion cannot click");
g.Begin(MouseButton.Left,true,Vector2.Zero,Transform2D.Identity);g.Cancel();g.ObserveButton(MouseButton.Left,false,Transform2D.Identity);Check(!g.TryRelease(MouseButton.Left,false),"focus/UI cancel prevents orphan click");
Check(!Click(Transform2D.Identity,Vector2.Zero,new(16.01f,0)),"above tolerance is still drag");
Console.WriteLine($"SOURCE_CLICK_METRIC PASS checks={checks} metrics={metrics.Length} physical_boundary=15,16,17 source_release_recheck=false engine_started=false");

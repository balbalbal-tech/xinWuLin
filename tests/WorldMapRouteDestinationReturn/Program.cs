global using System;
global using System.Collections.Generic;
global using System.Linq;
namespace Godot {
 public class GodotObject {public bool Valid=true;public static bool IsInstanceValid(GodotObject o)=>o.Valid;}
 public class Control:GodotObject {
  public enum FocusModeEnum{None,All} public FocusModeEnum FocusMode; public string Name="";
  public bool Queued=false,Inside=true,Visible=true;public Control? Parent;public List<Control> Children=new();
  public void AddChild(Control c){Children.Add(c);c.Parent=this;}public Control? GetParent()=>Parent;public void MoveChild(Control child,int index){}
  public bool IsQueuedForDeletion()=>Queued;public bool IsInsideTree()=>Inside;public bool IsVisibleInTree()=>Visible;
  public bool IsAncestorOf(Control c){for(var p=c.Parent;p!=null;p=p.Parent)if(ReferenceEquals(p,this))return true;return false;}
 }
 public class Container:Control{}
 public class Button:Control {public string Text="",TooltipText="";public bool Disabled;public event Action? Pressed;public void Fire()=>Pressed?.Invoke();}
}
namespace Checks {
 static class Program {
 static void Check(bool v,string name){if(!v)throw new Exception(name);Console.WriteLine("PASS "+name);}
 static Jianxia2.Client.UI.ConfiguredWorldMapView New(){var v=new Jianxia2.Client.UI.ConfiguredWorldMapView();v.Setup();return v;}
 static Godot.Button Button(Jianxia2.Client.UI.ConfiguredWorldMapView v)=>(Godot.Button)v._content!.Children[0];
 static void Main(){
 var v=New();Button(v).Fire();Check(v._state.SelectedMapId==2&&v._npcQuery=="目标"&&v._npcPage==3&&v._npcKind==Jianxia2.Client.UI.WorldMapEntityKind.Npc&&v.Builds==1,"restore target/filter/page");Button(v).Fire();Check(v.Builds==1,"single use");
 v=New();v.Fresh=false;Button(v).Fire();Check(v.Builds==0,"old generation");
 v=New();v._state.OwnerEpoch++;Button(v).Fire();Check(v.Builds==0,"changed owner");
 v=New();v._state.CurrentMapId=3;Button(v).Fire();Check(v.Builds==0,"changed current map");
 v=New();v._state.Catalog=new();Button(v).Fire();Check(v.Builds==0,"changed catalog");
 v=New();v.Allowed=false;Button(v).Fire();Check(v.Builds==0,"restricted map");
 v=New();v._content!.Visible=false;Button(v).Fire();Check(v.Builds==0,"hidden content");
 v=New();Button(v).Parent=null;Button(v).Fire();Check(v.Builds==0,"detached button");
 }
 }
}

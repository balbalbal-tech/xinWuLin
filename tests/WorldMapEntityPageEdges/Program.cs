global using System;
global using System.Collections.Generic;
global using System.Linq;
namespace Godot {
 public class GodotObject {public bool Valid=true;public static bool IsInstanceValid(GodotObject o)=>o.Valid;}
 public class Control:GodotObject {
  public enum FocusModeEnum{None,All} public FocusModeEnum FocusMode; public string Name="";
  public bool Queued=false,Inside=true,Visible=true;public Control? Parent;public List<Control> Children=new();
  public void AddChild(Control c){Children.Add(c);c.Parent=this;}public Control? GetParent()=>Parent;
  public bool IsQueuedForDeletion()=>Queued;public bool IsInsideTree()=>Inside;public bool IsVisibleInTree()=>Visible;
  public bool IsAncestorOf(Control c){for(var p=c.Parent;p!=null;p=p.Parent)if(ReferenceEquals(p,this))return true;return false;}
 }
 public class Container:Control{}
 public class Button:Control {public string Text="",TooltipText="";public bool Disabled;public event Action? Pressed;public void Fire()=>Pressed?.Invoke();}
}
namespace Jianxia2.Client.UI {
 public partial class ConfiguredWorldMapView:Godot.Control {
  public Godot.Container Pages=new();public bool Current=true;public int Selected=-1;
  public void Build(int count,int page){AddChild(Pages);AddEntityPageEdges(Pages,count,page,()=>Current,i=>Selected=i);}
 }
 static class Program {
  static void Check(bool value,string label){if(!value)throw new Exception(label);Console.WriteLine("PASS "+label);}
  static void Main(){
   var two=new ConfiguredWorldMapView();two.Build(2,0);Check(two.Pages.Children.Count==0,"two pages unchanged");
   var v=new ConfiguredWorldMapView();v.Build(4,0);var first=(Godot.Button)v.Pages.Children[0];var last=(Godot.Button)v.Pages.Children[1];
   first.Fire();Check(first.Disabled&&!last.Disabled&&v.Selected==-1,"first page disabled");last.Fire();Check(v.Selected==3,"last page index");
   var end=new ConfiguredWorldMapView();end.Build(4,3);((Godot.Button)end.Pages.Children[1]).Fire();Check(end.Selected==-1,"last page disabled");((Godot.Button)end.Pages.Children[0]).Fire();Check(end.Selected==0,"first page index");
   v.Selected=-1;v.Current=false;last.Fire();Check(v.Selected==-1,"retired rows ignored");v.Current=true;
   v.Pages.Visible=false;last.Fire();Check(v.Selected==-1,"hidden pages ignored");v.Pages.Visible=true;
   last.Queued=true;last.Fire();Check(v.Selected==-1,"queued button ignored");last.Queued=false;
   last.Parent=null;last.Fire();Check(v.Selected==-1,"detached button ignored");
  }
 }
}

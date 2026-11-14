global using System;
global using System.Collections.Generic;
// Explicit Godot/owner doubles; only the new production focus helper is executed.
namespace Godot {
 public class GodotObject {public bool Valid=true;public static bool IsInstanceValid(GodotObject x)=>x.Valid;}
 public class Viewport {public Control? Focus;public Control? GuiGetFocusOwner()=>Focus;}
 public class Control:GodotObject {
  public Control? Parent;public bool Queued,Visible=true,Inside=true;public List<Control> Children=new();public static Viewport View=new();
  public bool IsQueuedForDeletion()=>Queued;public bool IsInsideTree()=>Inside;public bool IsVisibleInTree()=>Visible;
  public Control? GetParent()=>Parent;public Viewport GetViewport()=>View;
  public bool IsAncestorOf(Control c){for(var p=c.Parent;p!=null;p=p.Parent)if(ReferenceEquals(p,this))return true;return false;}
  public T? GetNodeOrNull<T>(string name) where T:Control {foreach(var c in Children)if(c is T t)return t;return null;}
 }
 public class Button:Control {public bool Disabled;public int FocusCalls;public void GrabFocus(){FocusCalls++;View.Focus=this;}}
 public class Callable {static readonly Queue<Action> Queue=new();readonly Action action;Callable(Action a)=>action=a;public static Callable From(Action a)=>new(a);public void CallDeferred()=>Queue.Enqueue(action);public static void Flush(){while(Queue.Count>0)Queue.Dequeue()();}}
}
namespace Jianxia2.Client.UI {
 using Godot;
 sealed class WorldMapCatalog {}
 sealed class State {public uint SelectedMapId=168,CurrentMapId=25;public long ViewGeneration=1,OwnerEpoch=2;public WorldMapCatalog Catalog=new();}
 public partial class ConfiguredWorldMapView:Control {
  private bool _detail=true;private readonly State _state=new();private Control? _content;
  private (WorldMapCatalog Catalog,uint Origin,uint Destination,uint CurrentMap,long Epoch)? _portalDetailOrigin;
  public readonly Button ReturnButton=new();
  public ConfiguredWorldMapView(){View.Focus=null;_content=new(){Parent=this};Children.Add(_content);ReturnButton.Parent=_content;_content.Children.Add(ReturnButton);_portalDetailOrigin=(_state.Catalog,25,168,25,2);}
  private bool Current(long g)=>g==_state.ViewGeneration;
  public void Queue()=>FocusPortalReturnAfterBrowse(25,168);public void Retire()=>_state.ViewGeneration++;
  public void ChangeOwner()=>_state.OwnerEpoch++;
  public void RejectBrowse()=>_state.SelectedMapId=25;
 }
 static class Program {
  static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS "+s);}
  static void Main(){
   var good=new ConfiguredWorldMapView();good.Queue();Check(good.ReturnButton.FocusCalls==0,"focus deferred");Callable.Flush();Check(good.ReturnButton.FocusCalls==1,"successful browse restores return focus");
   var newer=new ConfiguredWorldMapView();newer.Queue();Control.View.Focus=new Control();Callable.Flush();Check(newer.ReturnButton.FocusCalls==0,"newer focus not stolen");
   var retired=new ConfiguredWorldMapView();retired.Queue();retired.Retire();Callable.Flush();Check(retired.ReturnButton.FocusCalls==0,"old generation ignored");
   var owner=new ConfiguredWorldMapView();owner.Queue();owner.ChangeOwner();Callable.Flush();Check(owner.ReturnButton.FocusCalls==0,"changed owner ignored");
   var disabled=new ConfiguredWorldMapView();disabled.Queue();disabled.ReturnButton.Disabled=true;Callable.Flush();Check(disabled.ReturnButton.FocusCalls==0,"disabled return ignored");
   var hidden=new ConfiguredWorldMapView();hidden.Queue();hidden.ReturnButton.Visible=false;Callable.Flush();Check(hidden.ReturnButton.FocusCalls==0,"hidden return ignored");
   var rejected=new ConfiguredWorldMapView();rejected.RejectBrowse();rejected.Queue();Callable.Flush();Check(rejected.ReturnButton.FocusCalls==0,"unsuccessful browse does not schedule focus");
  }
 }
}

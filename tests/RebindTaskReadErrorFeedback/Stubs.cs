// Minimal non-rendering scene doubles; no native Godot or asset acceptance claim.
namespace Godot
{
 public static class TextServer{public enum AutowrapMode{WordSmart}}
 public class Control
 {
  public enum MouseFilterEnum{Ignore}public MouseFilterEnum MouseFilter{get;set;}public string Name{get;set;}="";
  public bool Visible{get;set;}=true;public bool Inside=true;public float OffsetLeft,OffsetTop,OffsetRight,OffsetBottom;
  public List<Control> Children=new();public void AddChild(Control child)=>Children.Add(child);public bool IsInsideTree()=>Inside;public void Hide()=>Visible=false;
  public virtual void _Ready(){}public virtual void _ExitTree(){}
 }
 public class Label:Control{public string Text{get;set;}="";public TextServer.AutowrapMode AutowrapMode{get;set;}}
}
namespace Jianxia2.Client.UI
{
 public static class Ui{public static void Fill(Godot.Control c){}}
 public class NewSourceTaskFormView:Godot.Control{public int Closes,Shows;public void Close()=>Closes++;public bool Show(INewSourceTaskFormAdapter owner){Shows++;return true;}}
}

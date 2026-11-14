global using System;
global using System.Linq;
global using System.Collections.Generic;
// Explicit Godot and catalog doubles. The View partial and paging helper are real fixed source.
namespace Godot {
 public class GodotObject { public bool Valid=true; public static bool IsInstanceValid(GodotObject o)=>o.Valid; }
 public class Control:GodotObject {
  public string Name=""; public bool Queued,Inside=true,Visible=true; public Control? Parent;
  public List<Control> Children=new(); public void AddChild(Control c){Children.Add(c);c.Parent=this;}
  public bool IsQueuedForDeletion()=>Queued; public bool IsInsideTree()=>Inside; public bool IsVisibleInTree()=>Visible;
  public bool IsAncestorOf(Control c){for(var p=c.Parent;p!=null;p=p.Parent)if(ReferenceEquals(p,this))return true;return false;}
 }
 public class VBoxContainer:Control {} public class HFlowContainer:Control {}
 public class Label:Control {public string Text="";}
 public class Button:Control {public string Text="",TooltipText="";public bool Disabled;public event Action? Pressed;public void Fire()=>Pressed?.Invoke();}
}
namespace Jianxia2.Client.UI {
 using Godot;
 static class Ui {public static int Muted=0;public static Label Wrap(string t,int size,int color)=>new(){Text=t};}
 public sealed record WorldMapCatalogPortal(uint SourceMapId,uint TargetMapId,uint SpawnId,string Key,string Name,double X=0,double Z=0,string Provenance="test",bool AvailabilityKnown=false,bool Available=false,string AvailabilityCode="");
 public sealed record Map(uint Id,string Name);
 public sealed class WorldMapCatalog {public List<WorldMapCatalogPortal> Portals=new();public Map? Find(uint id)=>id is 25 or 168?new(id,"test"):null;}
 sealed class State {public long OwnerEpoch=7;public uint SelectedMapId=25;public WorldMapCatalog? Catalog;}
 public partial class ConfiguredWorldMapView:Control {
  private VBoxContainer? _content;private readonly State _state=new();private bool _detail=true,_experimentalPortalWalk=true;
  private HashSet<uint>? _experimentalMapSet;private long generation=1;
  private bool Current(long g)=>g==generation;private bool ExperimentalMapAllowed(uint id)=>_experimentalMapSet is null||_experimentalMapSet.Contains(id);
  public void Open(int count){_content=new();AddChild(_content);var c=new WorldMapCatalog();for(int i=0;i<count;i++)c.Portals.Add(new(168,25,(uint)i,"k"+i,"p"+i));_state.Catalog=c;AddIncomingPortalPages(c,25,generation);}
  public Control? Find(string name){Control? F(Control c)=>c.Name==name?c:c.Children.Select(F).FirstOrDefault(x=>x!=null);return F(this);}
  public void Retire()=>generation++;
 }
 static class Program {
  static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS "+s);}
  static void Main(){
   var two=new ConfiguredWorldMapView();two.Open(8);Check(two.Find("WorldMapIncomingFirst")==null&&two.Find("WorldMapIncomingLast")==null,"two pages keep original controls");
   var v=new ConfiguredWorldMapView();v.Open(9);var first=(Button)v.Find("WorldMapIncomingFirst")!;var last=(Button)v.Find("WorldMapIncomingLast")!;
   var label=(Label)v.Find("WorldMapIncomingPortals")!;var next=(Button)v.Find("WorldMapIncomingNext")!;var prev=(Button)v.Find("WorldMapIncomingPrevious")!;
   Check(first is not null&&last is not null&&first.Disabled&&!last.Disabled,"initial edge state");last.Fire();Check(label.Text.Contains("第 3/3 页")&&last.Disabled&&next.Disabled&&!first.Disabled,"last page jumps and disables forward edges");
   first.Fire();Check(label.Text.Contains("第 1/3 页")&&first.Disabled&&prev.Disabled&&!last.Disabled,"first page jumps and disables backward edges");
   next.Fire();Check(label.Text.Contains("第 2/3 页")&&!first.Disabled&&!last.Disabled,"middle page re-enables both edges");
   var saved=label.Text;last.Visible=false;last.Fire();Check(label.Text==saved,"hidden edge ignored");last.Visible=true;
   last.Queued=true;last.Fire();Check(label.Text==saved,"queued edge ignored");last.Queued=false;
   last.Parent=null;last.Fire();Check(label.Text==saved,"detached edge ignored");last.Parent=next.Parent;
   v.Retire();last.Fire();Check(label.Text==saved,"retired generation edge ignored");
  }
 }
}

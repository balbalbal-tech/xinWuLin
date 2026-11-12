using Godot;
using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.World;
public partial class RetirementProbe : Node
{
 readonly List<string> checks=new();
 void Check(bool b,string label){if(!b)throw new InvalidDataException(label);checks.Add(label);GD.Print("CHECK "+label);}
 static ulong[] EntryIds()
 {
  // Read-only observation. Never remove/clear/change private bookkeeping via reflection.
  var field=typeof(SourceRenderOrder).GetField("Entries",BindingFlags.Static|BindingFlags.NonPublic)??throw new InvalidDataException("entries_field");
  var entries=(IDictionary)(field.GetValue(null)??throw new InvalidDataException("entries_null"));
  return entries.Keys.Cast<ulong>().Order().ToArray();
 }
 public override void _Ready()
 {
  SubViewport? viewport=null;Node3D? root=null;MapLoader? loader=null;Node3D? successor=null;
  SourceRenderOrder? oldSorter=null;SourceRenderOrder? nextSorter=null;
  MeshInstance3D? oldA=null,oldB=null,nextA=null,nextB=null;
  bool completed=false;
  try
  {
   if(typeof(MapLoader).Assembly!=typeof(SourceRenderOrder).Assembly||typeof(MapLoader).Assembly.ManifestModule.ModuleVersionId.ToString()!="3bbb23be-f568-40b0-a9fe-2abece979213")throw new InvalidDataException("production_module");
   GD.Print("RETIREMENT MODULE 3bbb23be-f568-40b0-a9fe-2abece979213");
   if(EntryIds().Length!=0)throw new InvalidDataException("foreign_initial_entries");
   viewport=new SubViewport{OwnWorld3D=true,Size=new Vector2I(32,32),RenderTargetUpdateMode=SubViewport.UpdateMode.Disabled};AddChild(viewport);
   root=new Node3D();viewport.AddChild(root);loader=new MapLoader();successor=new Node3D();root.AddChild(loader);root.AddChild(successor);
   oldA=new MeshInstance3D();oldB=new MeshInstance3D();oldSorter=new SourceRenderOrder();loader.AddChild(oldA);loader.AddChild(oldB);loader.AddChild(oldSorter);
   nextA=new MeshInstance3D();nextB=new MeshInstance3D();successor.AddChild(nextA);successor.AddChild(nextB);
   ulong[] oldIds={oldA.GetInstanceId(),oldB.GetInstanceId()};ulong[] nextIds={nextA.GetInstanceId(),nextB.GetInstanceId()};
   SourceRenderOrder.Track(oldA,0,0,3000,0);SourceRenderOrder.Track(oldB,0,1,3000,0);
   SourceRenderOrder.Track(nextA,0,2,3000,0);SourceRenderOrder.Track(nextB,0,3,3000,0);
   oldSorter._Process(0);
   Check(oldA.SortingOffset==0&&oldB.SortingOffset==2048&&nextA.SortingOffset==4096&&nextB.SortingOffset==6144&&EntryIds().SequenceEqual(oldIds.Concat(nextIds).Order()),"nonempty_old_and_successor_tracked");
   loader.UnloadMap(); // No Load and no Forget before or during this step.
   Check(loader.GetChildCount()==0&&!GodotObject.IsInstanceValid(oldA)&&!GodotObject.IsInstanceValid(oldB)&&!GodotObject.IsInstanceValid(oldSorter)&&GodotObject.IsInstanceValid(nextA)&&GodotObject.IsInstanceValid(nextB),"real_unload_frees_only_old_owner_children");
   Check(EntryIds().SequenceEqual(oldIds.Concat(nextIds).Order()),"unload_leaves_lazy_static_entries");
   nextSorter=new SourceRenderOrder();successor.AddChild(nextSorter);nextSorter._Process(0);
   Check(EntryIds().SequenceEqual(nextIds.Order())&&nextA.SortingOffset==0&&nextB.SortingOffset==2048,"successor_process_prunes_retired_ids_and_reranks");
   nextSorter._Process(0);Check(EntryIds().SequenceEqual(nextIds.Order())&&nextA.SortingOffset==0&&nextB.SortingOffset==2048,"successor_cache_stable_after_retirement");
   completed=true;
  }
  catch(Exception e){GD.PushError(e.ToString());}
  finally
  {
   try
   {
    // Public Forget only for surviving fixture nodes, after retirement observations.
    foreach(var node in new[]{nextA,nextB})if(node is not null&&GodotObject.IsInstanceValid(node))SourceRenderOrder.Forget(node);
    if(viewport is not null&&GodotObject.IsInstanceValid(viewport))viewport.Free();
    if(completed)
    {
     Check(new GodotObject?[]{viewport,root,loader,successor,oldSorter,nextSorter,oldA,oldB,nextA,nextB}.All(x=>x is not null&&!GodotObject.IsInstanceValid(x))&&EntryIds().Length==0,"owned_nodes_released_after_checks");
     string report=System.Environment.GetEnvironmentVariable("RETIREMENT_REPORT")??"";
     if(!Path.IsPathRooted(report)||Path.GetFullPath(report)!=report)throw new InvalidDataException("explicit_report_path");
     File.WriteAllText(report,JsonSerializer.Serialize(new{checks,loaded_production_mvid=typeof(MapLoader).Assembly.ManifestModule.ModuleVersionId.ToString(),synthetic_empty_nodes=true,map_load_called=false,png_decoded=false,mesh_resources_created=false,global_resource_release_proven=false,main_executed=false}));
     GD.Print("PASS LOADER SORTER RETIREMENT 6");GetTree().Quit(0);
    }
    else GetTree().Quit(1);
   }
   catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
  }
 }
}

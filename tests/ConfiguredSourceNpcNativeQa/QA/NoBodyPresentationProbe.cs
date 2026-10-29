using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.Business.ConfiguredWorld;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
// Component for a future exact-assembly probe. Synthetic presentation rows only,
// never appended to population, registered on a server, or claimed as source spawns.
public static class NoBodyPresentationProbe
{
 static IEnumerable<Node> Walk(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var x in Walk(c))yield return x;}
 public static int Run(Node parent)
 {
  int checks=0;void Check(bool ok,string id){if(!ok)throw new InvalidDataException(id);checks++;GD.Print("NO_BODY_CHECK "+id);}
  using var source=JsonDocument.Parse(Godot.FileAccess.GetFileAsString("res://source-prototype900.json"));var proto=source.RootElement;
  Check(proto.GetProperty("charTypeId").GetUInt32()==900&&proto.GetProperty("modelId").GetUInt32()==0&&proto.GetProperty("modelScale").GetDouble()==0,"original_source900_zero_body_and_scale");
  foreach(uint mapId in new uint[]{1,170})
  {
   MapLoader? map=null;NewConfiguredWorldPresentation? presentation=null;Camera3D? camera=null;
   try
   {
    map=new MapLoader();parent.AddChild(map);presentation=new NewConfiguredWorldPresentation();parent.AddChild(presentation);camera=new Camera3D();parent.AddChild(camera);camera.Position=new Vector3(0,2,6);camera.LookAt(Vector3.Zero);camera.MakeCurrent();
    bool current=true;var row=new NewConfiguredEntityPresentation(100000900,mapId,900,0,"Source900 NoBody visual fixture","Npc",0,0,0,0,"",true,false,900,1,true);
    presentation.Mount(map,mapId,19,new[]{row},Array.Empty<NewConfiguredPortalPresentation>(),e=>current&&e==19);
    Check(presentation.Current&&presentation.EntityCount==1,mapId+":logical_display_row_retained");
    Check(presentation.FallbackCount==0,mapId+":no_wulai_fallback");
    var actor=Walk(presentation).OfType<ActorView>().Single();
    Check(actor.EntityId==row.EntityId&&actor.ModelPath==""&&actor.HasMeta("original_nonrenderable_source"),mapId+":source_only_actor_identity");
    Check(!actor.Visible&&!actor.IsVisibleInTree()&&!Walk(actor).Any(n=>n is MeshInstance3D or CollisionObject3D or CollisionShape3D or Label3D),mapId+":no_body_collision_or_nameplate");
    var screen=parent.GetViewport().GetVisibleRect().GetCenter();Check(!presentation.TryPickNpc(camera,screen,out _),mapId+":not_pickable");
    current=false;Check(!presentation.Current&&!presentation.TryPickNpc(camera,screen,out _),mapId+":stale_not_pickable");current=true;
    presentation.Clear();Check(!presentation.Current&&presentation.EntityCount==0&&!actor.IsInsideTree()&&!presentation.TryPickNpc(camera,screen,out _),mapId+":clear_no_resurrection");
   }
   finally
   {
    foreach(var n in new Node?[]{presentation,map,camera})if(n is not null&&GodotObject.IsInstanceValid(n))n.Free();
   }
  }
  if(checks!=15)throw new InvalidDataException("nobody_exact15");return checks;
 }
}

using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.Business.ConfiguredWorld;
using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using System.Threading;
public static class MultiSkinOwnerProbe
{
 static readonly BindingFlags Hidden=BindingFlags.Instance|BindingFlags.NonPublic;
 static IEnumerable<Node> Walk(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var x in Walk(c))yield return x;}
 static object? Call(ActorView a,string method,params object[] args){try{return typeof(ActorView).GetMethod(method,Hidden)!.Invoke(a,args);}catch(TargetInvocationException e){throw e.InnerException!;}}
 static bool Has(ActorView a,bool npc)=>(bool)Call(a,npc?"HasConfiguredNpcIdleBody":"HasConfiguredRetainedBody")!;
 static object Closure(NewConfiguredEntityPresentation row,bool npc)
 {
  var t=typeof(ActorView).Assembly.GetType("Jianxia2.Client.Business.MobileBootstrapAssets",true)!;
  try{return t.GetMethod(npc?"VerifyConfiguredNpcIdle":"VerifyConfiguredCatalogBody",BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,new object[]{ProjectSettings.GlobalizePath("res://"),row,CancellationToken.None})!;}
  catch(TargetInvocationException e){throw e.InnerException!;}
 }
 public static int Run(Node parent)
 {
  int checks=0;void Check(bool ok,string id){if(!ok)throw new InvalidDataException(id);checks++;GD.Print("MULTISKIN_OWNER_CHECK "+id);}
  using var doc=JsonDocument.Parse(Godot.FileAccess.GetFileAsString("res://owner-source-rows.json"));var rows=doc.RootElement.EnumerateArray().ToArray();
  Check(rows.Length==9&&rows.Select(x=>x.GetProperty("resourceName").GetString()).Distinct().Count()==9,"nine_actual_source_body_rows");
  Check(rows.Count(x=>x.GetProperty("row").GetProperty("role").GetString()=="Npc")==6,"six_npc_three_monster_roles");
  foreach(var m in rows)
  {
   ActorView? actor=null;
   try
   {
    var r=m.GetProperty("row");string name=m.GetProperty("resourceName").GetString()!,role=r.GetProperty("role").GetString()!;bool npc=role=="Npc",epoch=true;float scale=m.GetProperty("sourceScale").GetSingle();
    var row=new NewConfiguredEntityPresentation(r.GetProperty("entityId").GetUInt32(),r.GetProperty("clientMapId").GetUInt32(),r.GetProperty("prototypeId").GetUInt32(),r.GetProperty("modelId").GetUInt32(),r.GetProperty("name").GetString()!,role,r.GetProperty("x").GetDouble(),r.GetProperty("y").GetDouble(),r.GetProperty("z").GetDouble(),r.GetProperty("heading").GetDouble(),name,true,false,r.GetProperty("sourceId").GetUInt32(),1,true);
    object closure=Closure(row,npc);Check(((IEnumerable)closure).Cast<object>().Count()==1,name+":real_product_source_closure");
    actor=new ActorView();parent.AddChild(actor);actor.Initialize(row.EntityId,row.Name,"res://assets/characters/"+name+".gltf",Colors.White,true);actor.SetProcess(false);actor.SetSourceScale(scale);
    if(npc)Call(actor,"BindConfiguredNpcIdleBody",row,closure,31L,(Func<bool>)(()=>epoch));else Call(actor,"BindConfiguredCatalogBody",row,closure);
    Check(Has(actor,npc),name+":real_product_bound_owner");
    Check(!Has(actor,!npc),name+":role_owner_isolation");
    var meshes=Walk(actor).OfType<MeshInstance3D>().ToArray();Check(meshes.Count(x=>x.Skin is not null)==m.GetProperty("skinnedMeshes").GetInt32()&&meshes.Count(x=>x.Skin is null)==m.GetProperty("rigidMeshes").GetInt32(),name+":full_original_multi_and_rigid_topology");
    var facing=(Node3D)typeof(ActorView).GetField("_facing",Hidden)!.GetValue(actor)!;Check(actor.SourceModelScale==scale&&facing.Scale==Vector3.One*scale,name+":source_scale_bound");
    var player=Walk(actor).OfType<AnimationPlayer>().Single();Check(player.GetAnimationList().Select(x=>x.ToString()).Order().SequenceEqual(m.GetProperty("roleNames").EnumerateArray().Select(x=>x.GetString()!).Order()),name+":all_original_clips_preserved");
    Call(actor,"Play","idle");Check(player.IsPlaying()&&player.CurrentAnimation.ToString()=="idle"&&Has(actor,npc),name+":owner_idle_live");
    player.Advance(.05);Check(Has(actor,npc)&&meshes.All(x=>x.GlobalTransform.IsFinite()),name+":owner_after_native_idle_sample");
    if(npc)
    {
     Call(actor,"Play","attack");Check(!player.IsPlaying()&&Has(actor,true),name+":npc_cannot_play_attack_even_if_original_clip_exists");
     Call(actor,"Play","idle");Check(player.IsPlaying()&&player.CurrentAnimation.ToString()=="idle"&&Has(actor,true),name+":npc_idle_resumed");
     epoch=false;Check(!Has(actor,true)&&!player.IsPlaying(),name+":npc_stale_epoch_retires");epoch=true;Call(actor,"Play","idle");Check(!Has(actor,true)&&!player.IsPlaying(),name+":npc_no_resurrection");
    }
   }
   finally{if(actor is not null&&GodotObject.IsInstanceValid(actor))actor.Free();}
  }
  Check(checks==98,"exact_owner99_total");return checks;
 }
}

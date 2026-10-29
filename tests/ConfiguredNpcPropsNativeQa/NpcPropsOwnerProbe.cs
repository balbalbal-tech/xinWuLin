using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Shared;
using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using System.Threading;
// Cold fixture: final combined Client API and source assets must be bound before compilation/run.
public static class NpcPropsOwnerProbe
{
 static readonly BindingFlags Hidden=BindingFlags.Instance|BindingFlags.NonPublic;
 static object? Call(ActorView actor,string name,params object[] args)
 {try{return typeof(ActorView).GetMethod(name,Hidden)!.Invoke(actor,args);}catch(TargetInvocationException e){throw e.InnerException!;}}
 static bool Has(ActorView actor)=>(bool)Call(actor,"HasConfiguredNpcIdleBody")!;
 static IEnumerable<Node> Walk(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var x in Walk(c))yield return x;}
 static object Closure(NewConfiguredEntityPresentation row)
 {var t=typeof(ActorView).Assembly.GetType("Jianxia2.Client.Business.MobileBootstrapAssets",true)!;
  try{return t.GetMethod("VerifyConfiguredNpcIdle",BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,new object[]{ProjectSettings.GlobalizePath("res://"),row,CancellationToken.None})!;}catch(TargetInvocationException e){throw e.InnerException!;}}
 static Node3D Prop(ActorView a,string hand)
 {var d=(IDictionary)typeof(ActorView).GetField("_nativeProps",Hidden)!.GetValue(a)!;object v=d[hand]!;return (Node3D)v.GetType().GetField("Item2")!.GetValue(v)!;}
 static Dictionary<string,Transform3D> Transforms(Node3D n)=>Walk(n).OfType<Node3D>().ToDictionary(x=>n.GetPathTo(x).ToString(),x=>x.Transform);
 public static int Run(Node parent)
 {
  int checks=0;void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);checks++;GD.Print("NPC_PROPS_CHECK "+label);}
  using var doc=JsonDocument.Parse(Godot.FileAccess.GetFileAsString("res://npc-props-rows.json"));var rows=doc.RootElement.EnumerateArray().ToArray();
  Check(rows.Length==3&&rows.Count(x=>x.GetProperty("props").GetArrayLength()>0)==2,"two_source_prop_npcs_and_zero_prop_control");
  foreach(var item in rows)
  {
   var r=item.GetProperty("row");string name=item.GetProperty("resourceName").GetString()!;var props=item.GetProperty("props").EnumerateArray().ToArray();
   var row=new NewConfiguredEntityPresentation(r.GetProperty("entityId").GetUInt32(),r.GetProperty("clientMapId").GetUInt32(),r.GetProperty("prototypeId").GetUInt32(),r.GetProperty("modelId").GetUInt32(),r.GetProperty("name").GetString()!,"Npc",r.GetProperty("x").GetDouble(),r.GetProperty("y").GetDouble(),r.GetProperty("z").GetDouble(),r.GetProperty("heading").GetDouble(),name,true,false,r.GetProperty("sourceId").GetUInt32(),1,true);
   object closure=Closure(row);Check(((IEnumerable)closure).Cast<object>().Count()==1+props.Length,name+":source_closure");
   // Every negative gets a fresh real owner, never manually restoring a private owner field.
   foreach(string scenario in new[]{"positive","reparent","inner_trs","epoch"})
   {
    if(props.Length==0&&scenario is "reparent" or "inner_trs")continue;
    ActorView? a=null;Node3D? detached=null;Node? originalParent=null;Node3D? changed=null;Transform3D oldTransform=Transform3D.Identity;bool epoch=true;
    try
    {
     a=new ActorView();parent.AddChild(a);a.Initialize(row.EntityId,row.Name,"res://assets/characters/"+name+".gltf",Colors.White,true);a.SetProcess(false);a.SetSourceScale(item.GetProperty("sourceScale").GetSingle());
     // Preserve full source internal TRS using independently loaded instances as the pre-attachment reference.
     var references=new Dictionary<string,Dictionary<string,Transform3D>>();
     foreach(var p in props){Node3D? original=null;try{original=SourceModelLoader.Instantiate("res://assets/characters/"+p.GetProperty("resourceName").GetString()+".gltf")??throw new InvalidDataException("prop_source_load");references.Add(p.GetProperty("hand").GetString()!,Transforms(original));}finally{original?.Free();}}
     NativeModelState? State(string hand){var p=props.FirstOrDefault(x=>x.GetProperty("hand").GetString()==hand);return p.ValueKind==JsonValueKind.Undefined?null:new NativeModelState{ModelId=p.GetProperty("modelId").GetUInt32(),ResourceName=p.GetProperty("resourceName").GetString()!,ModelPath="res://assets/characters/"+p.GetProperty("resourceName").GetString()+".gltf"};}
     a.SetSourcePropsPreservingRootScale(State("$zuoshou"),State("$youshou"));
     Call(a,"BindConfiguredNpcIdleBody",row,closure,41L,(Func<bool>)(()=>epoch));
     Check(Has(a)&&!(bool)Call(a,"HasConfiguredRetainedBody")!,name+":"+scenario+":passive_owner");
     var player=Walk(a).OfType<AnimationPlayer>().Single(x=>x.GetAnimationList().Length>0);Call(a,"Play","idle");player.Advance(.05);
     Check(Has(a)&&player.IsPlaying(),name+":"+scenario+":native_idle");
     if(scenario=="positive")
     {
      foreach(var p in props){string hand=p.GetProperty("hand").GetString()!;var prop=Prop(a,hand);var reference=references[hand];var current=Transforms(prop);
       Check(current.Count==reference.Count&&current.All(kv=>kv.Key=="."?prop.Position==Vector3.Zero&&prop.Rotation==Vector3.Zero&&prop.Scale==reference[kv.Key].Basis.Scale:reference.TryGetValue(kv.Key,out var original)&&original==kv.Value),name+":"+hand+":source_root_scale_and_inner_trs");
       Check(prop.GetParent() is Node3D socket&&socket.Name.ToString()==hand&&prop.GlobalTransform.IsFinite(),name+":"+hand+":source_socket");}
      Call(a,"Play","attack");Check(!player.IsPlaying()&&Has(a),name+":attack_denied");continue;
     }
     if(scenario=="epoch")epoch=false;
     else if(scenario=="reparent"){detached=Prop(a,props[0].GetProperty("hand").GetString()!);originalParent=detached.GetParent();detached.Reparent(parent,false);}
     else{changed=Walk(Prop(a,props[0].GetProperty("hand").GetString()!)).OfType<MeshInstance3D>().First();oldTransform=changed.Transform;changed.Position+=Vector3.Right;}
     Check(!Has(a)&&!player.IsPlaying(),name+":"+scenario+":retired");
     epoch=true;if(changed is not null)changed.Transform=oldTransform;if(detached is not null){detached.Reparent(originalParent!,false);detached=null;}
     Call(a,"Play","idle");Check(!Has(a)&&!player.IsPlaying(),name+":"+scenario+":no_resurrection");
    }
    finally{if(detached is not null&&GodotObject.IsInstanceValid(detached))detached.Free();if(a is not null&&GodotObject.IsInstanceValid(a))a.Free();}
   }
  }
  Check(checks==47,"exact48_total");return checks;
 }
}

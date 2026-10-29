// Cold source. References the final actual Client assembly; never injects product source.
using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.Business.ConfiguredWorld;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using Jianxia2.Shared;
public partial class NpcIdleOwnerProbe : Node
{
 int checks;
 static object ReadLoadedEvidence(Assembly assembly)
 {
  var name=assembly.GetName();string path=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/"+name.Name+".dll");
  using var stream=File.OpenRead(path);using var pe=new PEReader(stream);var md=pe.GetMetadataReader();var def=md.GetAssemblyDefinition();var diskMvid=md.GetGuid(md.GetModuleDefinition().Mvid);
  if(md.GetString(def.Name)!=name.Name||def.Version!=name.Version||diskMvid!=assembly.ManifestModule.ModuleVersionId)throw new InvalidDataException("actual_loaded_disk_PE_identity_mismatch");
  using var pins=JsonDocument.Parse(Godot.FileAccess.GetFileAsString("res://assembly-pins.json"));var pin=pins.RootElement.EnumerateArray().Single(p=>p.GetProperty("name").GetString()==name.Name);
  string hash=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();if(hash!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("actual_product_assembly_mismatch");
  return new{name=name.Name,loadedLocation=assembly.Location,diskPath=path,sha256=hash,mvid=diskMvid.ToString(),version=def.Version.ToString()};
 }

 static readonly BindingFlags Hidden=BindingFlags.Instance|BindingFlags.NonPublic;
 static object? Call(ActorView a,string method,params object[] args)
 { try{return typeof(ActorView).GetMethod(method,Hidden)!.Invoke(a,args);}catch(TargetInvocationException e){throw e.InnerException!;} }
 static bool Owned(ActorView a)=>(bool)Call(a,"HasConfiguredNpcIdleBody")!;
 static IEnumerable<Node> Walk(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var x in Walk(c))yield return x;}
 void Check(bool yes,string id){if(!yes)throw new InvalidOperationException(id);checks++;GD.Print("NPC_OWNER_CHECK "+id);}
 void Reject(Action action,string id){bool rejected=false;try{action();}catch(InvalidDataException){rejected=true;}Check(rejected,id);}
 static object Closure(NewConfiguredEntityPresentation row)
 {
  var t=typeof(ActorView).Assembly.GetType("Jianxia2.Client.Business.MobileBootstrapAssets",true)!;
  try{return t.GetMethod("VerifyConfiguredNpcIdle",BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,new object[]{ProjectSettings.GlobalizePath("res://"),row,CancellationToken.None})!;}
  catch(TargetInvocationException e){throw e.InnerException!;}
 }
 ActorView Create(NewConfiguredEntityPresentation row)
 {var a=new ActorView();try{AddChild(a);a.Initialize(row.EntityId,row.Name,"res://assets/characters/"+row.ResourceName+".gltf",Colors.White,true);a.SetSourceScale(1);return a;}catch{if(GodotObject.IsInstanceValid(a))a.Free();throw;}}
 public override async void _Ready()
 {
  ActorView? a=null; NewConfiguredWorldPresentation? presentation=null;MapLoader? map=null;Camera3D? camera=null;
  try
  {
   GD.Print("NPC_OWNER_ASSEMBLIES "+JsonSerializer.Serialize(new[]{ReadLoadedEvidence(typeof(ActorView).Assembly),ReadLoadedEvidence(typeof(NativeModelState).Assembly)}));
   using var doc=JsonDocument.Parse(Godot.FileAccess.GetFileAsString("res://npc-owner-source-rows.json"));
   using var shapeDoc=JsonDocument.Parse(Godot.FileAccess.GetFileAsString("res://npc-source-shapes.json"));
   var shapes=shapeDoc.RootElement.GetProperty("models").EnumerateArray().ToDictionary(x=>x.GetProperty("resourceName").GetString()!);
   var groups=doc.RootElement.EnumerateArray().ToArray();
   Check(groups.Length==15&&groups.Select(x=>x.GetProperty("resourceName").GetString()).Distinct().Count()==15,"distinct_source15");
   Check(groups.Sum(x=>x.GetProperty("netFallbackInstances").GetInt32())==198,"source_policy_coverage198_not_live_count");
   foreach(var g in groups)
   {
    var r=g.GetProperty("row");string name=g.GetProperty("resourceName").GetString()!;
    var row=new NewConfiguredEntityPresentation(r.GetProperty("entityId").GetUInt32(),r.GetProperty("clientMapId").GetUInt32(),r.GetProperty("prototypeId").GetUInt32(),r.GetProperty("modelId").GetUInt32(),r.GetProperty("name").GetString()!,"Npc",r.GetProperty("x").GetDouble(),r.GetProperty("y").GetDouble(),r.GetProperty("z").GetDouble(),r.GetProperty("heading").GetDouble(),name,true,false,r.GetProperty("sourceId").GetUInt32(),1,true);
    object closure=Closure(row);bool epoch=true;Func<bool> current=()=>epoch;
    a=Create(row);Call(a,"BindConfiguredNpcIdleBody",row,closure,7L,current);
    Check(Owned(a),name+":actual_owner");
    Check(!(bool)Call(a,"HasConfiguredRetainedBody")!,name+":not_monster_owner");
    var meshes=Walk(a).OfType<MeshInstance3D>().ToArray();var shape=shapes[name];
    Check(meshes.Count(x=>x.Skin is not null)==shape.GetProperty("skinnedMeshNodes").GetInt32()&&meshes.Count(x=>x.Skin is null)==shape.GetProperty("rigidMeshNodes").GetInt32(),name+":original_mixed_topology");
    var player=Walk(a).OfType<AnimationPlayer>().Single();
    Check(player.IsPlaying()&&player.CurrentAnimation.ToString().EndsWith("idle",StringComparison.Ordinal),name+":owned_idle");
    Call(a,"Play","attack");Check(!player.IsPlaying(),name+":nonidle_stopped");Call(a,"Play","idle");
    Check(player.IsPlaying()&&Owned(a),name+":idle_restarted");
    void Tamper(string suffix,Func<ActorView,Action> mutate)
    {
     var target=Create(row);Action? restore=null;
     try
     {
      Call(target,"BindConfiguredNpcIdleBody",row,closure,7L,current);
      var p=Walk(target).OfType<AnimationPlayer>().Single();restore=mutate(target);
      Check(!Owned(target),name+":"+suffix+"_invalidates");Call(target,"Play","idle");
      Check(!p.IsPlaying(),name+":"+suffix+"_stops");restore();restore=null;
      Check(!Owned(target),name+":"+suffix+"_cannot_resurrect");
     }
     finally {try{restore?.Invoke();}finally{if(GodotObject.IsInstanceValid(target))target.Free();}}
    }
    Tamper("scale",t=>{t.SetSourceScale(2);return ()=>t.SetSourceScale(1);});
    Tamper("extra_mesh",t=>{var b=(Node3D)typeof(ActorView).GetField("_model",Hidden)!.GetValue(t)!;var x=new MeshInstance3D{Mesh=new BoxMesh()};b.AddChild(x);return ()=>{b.RemoveChild(x);x.Free();};});
    Tamper("extra_player",t=>{var b=(Node3D)typeof(ActorView).GetField("_model",Hidden)!.GetValue(t)!;var x=new AnimationPlayer();b.AddChild(x);return ()=>{b.RemoveChild(x);x.Free();};});
    Tamper("detached_player",t=>{var x=Walk(t).OfType<AnimationPlayer>().Single();var b=x.GetParent();b.RemoveChild(x);return ()=>b.AddChild(x);});
    Tamper("epoch",t=>{epoch=false;return ()=>epoch=true;});
    Call(a,"ReleaseConfiguredNpcIdleBody");Check(!Owned(a),name+":released");
    Call(a,"Play","idle");Check(!player.IsPlaying(),name+":no_generic_downgrade");
    var bound=a;Reject(()=>Call(bound,"BindConfiguredNpcIdleBody",row,closure,7L,current),name+":no_rebind");a.Free();a=null;
    a=Create(row);var fresh=a;
    Reject(()=>Call(fresh,"BindConfiguredNpcIdleBody",row with{Role="Monster"},closure,7L,current),name+":wrong_role");
    Reject(()=>Call(fresh,"BindConfiguredNpcIdleBody",row with{ModelId=uint.MaxValue},closure,7L,current),name+":wrong_model_source");
    Reject(()=>Call(fresh,"BindConfiguredNpcIdleBody",row with{Generation=0},closure,7L,current),name+":zero_generation");a.Free();a=null;
    void CallbackCase(string suffix,bool initial,bool throws)
    {
     var target=Create(row);bool armed=initial;
     try
     {
      var p=Walk(target).OfType<AnimationPlayer>().Single();
      Func<bool> observe=()=>{if(armed){if(throws)throw new InvalidOperationException("intentional_epoch_callback_fault");Call(target,"ReleaseConfiguredNpcIdleBody");}return true;};
      if(initial)Reject(()=>Call(target,"BindConfiguredNpcIdleBody",row,closure,7L,observe),name+":"+suffix+"_bind_rejected");
      else {Call(target,"BindConfiguredNpcIdleBody",row,closure,7L,observe);armed=true;}
      Check(!Owned(target),name+":"+suffix+"_not_owned");
      Check(!p.IsPlaying(),name+":"+suffix+"_stopped");armed=false;Call(target,"Play","idle");
      Check(!Owned(target)&&!p.IsPlaying(),name+":"+suffix+"_no_resurrection");
     }
     finally {if(GodotObject.IsInstanceValid(target))target.Free();}
    }
    CallbackCase("bound_callback_release",false,false);
    CallbackCase("initial_callback_release",true,false);
    CallbackCase("bound_callback_throw",false,true);
    // Actual presentation path, with UNLOADED MapLoader: coordinate projection only, no map/nav proof.
    map=new MapLoader();AddChild(map);presentation=new NewConfiguredWorldPresentation();AddChild(presentation);
    presentation.Mount(map,row.ClientMapId,8,new[]{row},Array.Empty<NewConfiguredPortalPresentation>(),e=>epoch&&e==8);
    Check(presentation.Current&&presentation.EntityCount==1&&presentation.FallbackCount==0,name+":production_mount_source_owner");
    var mounted=Walk(presentation).OfType<ActorView>().Single();Check(Owned(mounted),name+":mounted_owner");
    camera=new Camera3D();AddChild(camera);camera.Position=mounted.GlobalPosition+new Vector3(0,2,6);camera.LookAt(mounted.GlobalPosition+Vector3.Up);camera.MakeCurrent();
    await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
    var label=mounted.GetChildren().OfType<Label3D>().Single(x=>x.Name=="SourceIdentityName");
    var screen=camera.UnprojectPosition(label.GlobalPosition);
    Check(presentation.TryPickNpc(camera,screen,out uint id)&&id==row.EntityId,name+":production_pick_exact_source");
    epoch=false;Check(!presentation.TryPickNpc(camera,screen,out _),name+":stale_pick_rejected");epoch=true;
    presentation.Clear();Check(!presentation.Current&&presentation.EntityCount==0&&!presentation.TryPickNpc(camera,screen,out _),name+":clear_invalidates_pick");
    camera.Free();camera=null;presentation.Free();presentation=null;map.Free();map=null;
   }
   Check(checks==632,"exact_633_including_final");
   int noBodyChecks=NoBodyPresentationProbe.Run(this);GD.Print("NO_BODY_RESULT "+JsonSerializer.Serialize(new{status="PASS_SOURCE_NOBODY_PROJECTION_ONLY",checks=noBodyChecks}));
   GD.Print(JsonSerializer.Serialize(new{status="PASS_NPC_OWNER_AND_PROJECTION_ONLY_MOUNT",checks}));GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e.ToString());GetTree().Quit(1);}
  finally{foreach(var n in new Node?[]{a,presentation,map,camera})if(n is not null&&GodotObject.IsInstanceValid(n))n.Free();SourceModelLoader.Clear();}
 }
}

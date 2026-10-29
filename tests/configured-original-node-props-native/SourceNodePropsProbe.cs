using Godot;
using System.Reflection;
using System.Text.Json;
using System.Collections;
using Jianxia2.Client.World;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Shared;
using XinWuLin.All31SourceMonsters;

// Cold: requires the newly compiled body-source-props product, never336bd.
public partial class SourceNodePropsProbe : Node
{
 const BindingFlags Hidden=BindingFlags.Instance|BindingFlags.NonPublic;
 const BindingFlags StaticHidden=BindingFlags.Static|BindingFlags.NonPublic;
 readonly List<string> checks=[];
 void Check(bool value,string label){if(!value)throw new InvalidDataException(label);checks.Add(label);}
 static object Field(ActorView a,string n)=>typeof(ActorView).GetField(n,Hidden)!.GetValue(a)!;
 static object Get(object o,string n)=>o.GetType().GetProperty(n,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)!.GetValue(o)!;
 static object Call(ActorView a,string n,params object[] args)
 {try{return typeof(ActorView).GetMethod(n,Hidden)!.Invoke(a,args)!;}catch(TargetInvocationException e){throw e.InnerException!;}}
 static IEnumerable<Node> Walk(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var x in Walk(c))yield return x;}
 static bool Owned(ActorView a)=>(bool)Call(a,"HasConfiguredRetainedBody");
 static object Closure(NewConfiguredEntityPresentation row,string method="VerifyConfiguredCatalogBody")
 {
  var t=typeof(ActorView).Assembly.GetType("Jianxia2.Client.Business.MobileBootstrapAssets",true)!;
  try{return t.GetMethod(method,StaticHidden)!.Invoke(null,new object[]{ProjectSettings.GlobalizePath("res://"),row,CancellationToken.None})!;}
  catch(TargetInvocationException e){throw e.InnerException!;}
 }
 static object Binding(NewConfiguredEntityPresentation row)=>typeof(NewConfiguredPresentationPolicy).GetMethod("ConfiguredCatalogBinding",StaticHidden)!.Invoke(null,new object[]{row})!;
 static Node3D Prop(ActorView a)
 {var d=(IDictionary)Field(a,"_nativeProps");return (Node3D)d["$youshou"]!.GetType().GetField("Item2")!.GetValue(d["$youshou"])!;}
 static NativeModelState PropState(JsonElement item)=>new(){ModelId=item.GetProperty("modelId").GetUInt32(),ResourceName=item.GetProperty("resourceName").GetString()!,ModelPath="res://assets/characters/"+item.GetProperty("resourceName").GetString()+".gltf"};
 async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
 async Task OriginalRoleProgress(ActorView actor,AnimationPlayer player,string role,Func<bool> owner)
 {
  string exact=player.GetAnimationList().Single(n=>n==role||n.EndsWith("/"+role,StringComparison.Ordinal));
  actor.Action(role,.5);long start=System.Environment.TickCount64;
  while(player.CurrentAnimationPosition<=0)
  {
   if(actor.CurrentClip!=role||player.CurrentAnimation!=exact||!player.IsPlaying()||!player.Active||!owner()||(double)Field(actor,"_actionTime")<=0||System.Environment.TickCount64-start>=500)
    throw new InvalidDataException("real_role_progress_window_"+role);
   await Frame();
  }
  if(actor.CurrentClip!=role||player.CurrentAnimation!=exact||!player.IsPlaying()||!owner())throw new InvalidDataException("real_role_owner_"+role);
 }
 ActorView Create(NewConfiguredEntityPresentation row,JsonElement right,object closure,string path,float scale)
 {
  var a=new ActorView();AddChild(a);a.Initialize(row.EntityId,row.Name,path,Colors.White,true);a.SetSourceScale(scale);
  a.SetSourceHeading((float)row.Heading);a.UpdateState(new Vector3((float)row.X,(float)row.Y,-(float)row.Z),false,false,true);
  a.SetSourcePropsPreservingRootScale(null,PropState(right));Call(a,"BindConfiguredCatalogBody",row,closure);return a;
 }
 public override async void _Ready()
 {
  int exit=1;
  try
  {
   await Frame();string project=ProjectSettings.GlobalizePath("res://");
   var loaded=new[]{typeof(ActorView).Assembly,typeof(NativeModelState).Assembly}.Select(ActualProductIdentity.ReadLoadedEvidence).ToArray();
   using var pins=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(project,"assembly-pins.json")));
   foreach(var p in pins.RootElement.EnumerateArray())if(loaded.Single(x=>x.name==p.GetProperty("name").GetString()).sha256!=p.GetProperty("sha256").GetString())throw new InvalidDataException("actual_new_product_required");
   var registry=All31Registry.LoadFile(Path.Combine(project,"all31-monster-registry.v1.json"));
   using var specs=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(project,"source-specs.json")));
   using var keys=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(project,"source-key-review.json")));
   foreach(var spec in specs.RootElement.EnumerateArray())
   {
    var original=spec.GetProperty("source");uint map=original.GetProperty("mapId").GetUInt32(),id=original.GetProperty("entityId").GetUInt32();
    var source=registry.ForMap(map).Single(x=>x.EntityId==id);string resource=spec.GetProperty("resourceName").GetString()!;
    Check(source.SpawnId==original.GetProperty("spawnId").GetUInt32()&&source.PrototypeId==original.GetProperty("prototypeId").GetUInt32()&&source.ModelId==original.GetProperty("modelId").GetUInt32(),resource+":actual_registry_identity");
    var row=new NewConfiguredEntityPresentation(id,map,source.PrototypeId,source.ModelId,resource,"Monster",source.X,source.Y,source.Z,source.Heading,resource,true,false,source.SpawnId);
    object binding=Binding(row),closure=Closure(row);var choice=NewConfiguredPresentationPolicy.Resolve(row);float scale=spec.GetProperty("sourceScale").GetSingle();
    Check(!choice.IsFallback&&(string)Get(binding,"Contract")=="body-source-props"&&choice.ModelPath=="res://assets/characters/"+resource+".gltf",resource+":original_generic_contract");
    Check(((IEnumerable)closure).Cast<object>().Count()==2,resource+":two_original_source_closures");
    Node3D originalProp=SourceModelLoader.Instantiate(PropState(spec.GetProperty("right")).ModelPath)??throw new InvalidDataException("original_prop_reference");
    var originalTransforms=Walk(originalProp).OfType<Node3D>().ToDictionary(n=>originalProp.GetPathTo(n).ToString(),n=>n.Transform);originalProp.Free();
    using var cleanup=new ActorCleanup(Create(row,spec.GetProperty("right"),closure,choice.ModelPath,scale));var a=cleanup.Actor;
    var body=(Node3D)Field(a,"_model");var player=(AnimationPlayer)Field(a,"_anim");var prop=Prop(a);var socket=a.ResolveSourceSocket("$youshou")!;var parent=(Node3D)socket.GetParent();
    Check(Owned(a)&&a.NativePresentation&&a.SourceMeshCount>0,resource+":actual_generic_owner");
    Check(a.SourceModelScale==scale&&((Node3D)Field(a,"_facing")).Scale==Vector3.One*scale,resource+":original_scale");
    Check(socket.GetClass()=="Node3D"&&parent.GetClass()=="Node3D"&&parent.Name.ToString()=="Bip001"&&body.IsAncestorOf(parent)&&Walk(body).Count(n=>n.Name.ToString()=="$youshou")==1&&!Walk(body).OfType<Skeleton3D>().Any(s=>s.FindBone("$youshou")>=0),resource+":original_plain_hand_and_parent");
    Check(prop.GetParent()==socket&&prop.Position==Vector3.Zero&&prop.Rotation==Vector3.Zero,resource+":owned_prop_root");
    var actualTransforms=Walk(prop).OfType<Node3D>().ToDictionary(n=>prop.GetPathTo(n).ToString(),n=>n.Transform);
    Check(actualTransforms.Count==originalTransforms.Count&&actualTransforms.All(x=>x.Key=="."?prop.Position==Vector3.Zero&&prop.Rotation==Vector3.Zero&&prop.Scale==originalTransforms[x.Key].Basis.Scale:originalTransforms.TryGetValue(x.Key,out var t)&&t==x.Value),resource+":original_prop_root_scale_and_inner_trs");
    var propRoot=prop.Transform;
    foreach(var roleSpec in spec.GetProperty("roles").EnumerateArray())
    {
     string role=roleSpec.GetProperty("name").GetString()!;string exact=player.GetAnimationList().Single(n=>n==role||n.EndsWith("/"+role,StringComparison.Ordinal));
     Check(player.GetAnimation(exact).LoopMode==(roleSpec.GetProperty("loop").GetBoolean()?Animation.LoopModeEnum.Linear:Animation.LoopModeEnum.None),resource+":"+role+":original_loop");
     SourceNodeKeySampler.CheckOriginalKeys(keys.RootElement.GetProperty("channels"),resource,role,player,socket,prop,propRoot,Check);
     await OriginalRoleProgress(a,player,role,()=>Owned(a));
     Check(Owned(a)&&prop.GetParent()==socket&&prop.Transform==propRoot,resource+":"+role+":real_action_progress_and_prop");
    }
    Node oldParent=parent.GetParent();parent.Reparent(a,false);
    Check(!Owned(a)&&!player.IsPlaying(),resource+":plain_parent_reparent_retires");
    parent.Reparent(oldParent,false);a.Action("idle",.5);
    Check(!Owned(a)&&!player.IsPlaying(),resource+":restored_tree_does_not_restore_owner");
   }
   // Explicit synthetic visual placement:2503 has source scale2 but no
   // current31 registry instance. This is not a join/roster/combat assertion.
   var scaleSpec=specs.RootElement.EnumerateArray().Single(x=>x.GetProperty("source").GetProperty("modelId").GetUInt32()==4299);
   var scaleRow=new NewConfiguredEntityPresentation(190002503,36,2503,4299,"synthetic-source-scale2","Monster",0,0,0,0,"monster_10080",true,false,90002503);
   object scaleBinding=Binding(scaleRow),scaleClosure=Closure(scaleRow);
   Check((float)Get(scaleBinding,"SourceScale")==2f&&(string)Get(scaleBinding,"Contract")=="body-source-props","2503:source_only_scale2_contract_not_registry");
   using(var scaleCleanup=new ActorCleanup(Create(scaleRow,scaleSpec.GetProperty("right"),scaleClosure,(string)Get(scaleBinding,"ModelPath"),2f)))
   {
    var a=scaleCleanup.Actor;var player=(AnimationPlayer)Field(a,"_anim");
    Check(Owned(a)&&a.SourceModelScale==2f&&((Node3D)Field(a,"_facing")).Scale==Vector3.One*2f,"2503:actual_component_scale2_owner");
    await OriginalRoleProgress(a,player,"idle",()=>Owned(a));Check(Owned(a)&&Prop(a).GetParent()==a.ResolveSourceSocket("$youshou"),"2503:real_idle_source_prop");
    a.SetSourceScale(1);Check(!Owned(a)&&!player.IsPlaying(),"2503:scale_corruption_retires");
    a.SetSourceScale(2);Check(!Owned(a),"2503:scale_restore_does_not_restore_owner");
   }
   using var npcDocument=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(project,"joint-parent-control.json")));
   var npc=npcDocument.RootElement;var nr=npc.GetProperty("row");string npcResource=npc.GetProperty("resourceName").GetString()!;
   var npcRow=new NewConfiguredEntityPresentation(nr.GetProperty("entityId").GetUInt32(),nr.GetProperty("clientMapId").GetUInt32(),nr.GetProperty("prototypeId").GetUInt32(),nr.GetProperty("modelId").GetUInt32(),nr.GetProperty("name").GetString()!,"Npc",nr.GetProperty("x").GetDouble(),nr.GetProperty("y").GetDouble(),nr.GetProperty("z").GetDouble(),nr.GetProperty("heading").GetDouble(),npcResource,true,false,nr.GetProperty("sourceId").GetUInt32());
   object npcClosure=Closure(npcRow,"VerifyConfiguredNpcIdle");var npcParts=((IEnumerable)npcClosure).Cast<object>().ToArray();
   var sourceSockets=((IEnumerable)Get(npcParts[0],"NpcPropSockets")).Cast<object>().ToArray();
   Check(npcParts.Length==2&&sourceSockets.Length==1&&(bool)Get(sourceSockets[0],"Joint")&&(bool)Get(sourceSockets[0],"ParentJoint"),"1667:original_joint_parent_closure");
   var npcActor=new ActorView();using(var npcCleanup=new ActorCleanup(npcActor))
   {
    AddChild(npcActor);npcActor.Initialize(npcRow.EntityId,npcRow.Name,"res://assets/characters/"+npcResource+".gltf",Colors.White,true);npcActor.SetSourceScale(1);
    npcActor.SetSourcePropsPreservingRootScale(null,PropState(npc.GetProperty("props")[0]));
    Call(npcActor,"BindConfiguredNpcIdleBody",npcRow,npcClosure,41L,(Func<bool>)(()=>true));
    bool NpcOwned()=>(bool)Call(npcActor,"HasConfiguredNpcIdleBody");var player=(AnimationPlayer)Field(npcActor,"_anim");
    Check(NpcOwned()&&!Owned(npcActor),"1667:passive_old_joint_owner_not_monster");
    await OriginalRoleProgress(npcActor,player,"idle",NpcOwned);Check(NpcOwned(),"1667:real_old_joint_idle");
    npcActor.Action("attack",.5);Check(NpcOwned()&&!player.IsPlaying(),"1667:passive_attack_denied");
   }
   var expected=JsonSerializer.Deserialize<string[]>(File.ReadAllBytes(Path.Combine(project,"expected.json")))!;
   if(!checks.SequenceEqual(expected))throw new InvalidDataException("exact_source_node_prop_checks");
   GD.Print(JsonSerializer.Serialize(new{status="PASS",checks,loaded,scope="source_node_prop_components_not_Host_Main_or_680_live_instances"}));exit=0;
  }
  catch(Exception e){GD.PrintErr(e.ToString());}
  GetTree().Quit(exit);
 }
 sealed class ActorCleanup(ActorView actor):IDisposable
 {public ActorView Actor{get;}=actor;public void Dispose(){if(GodotObject.IsInstanceValid(Actor))Actor.Free();}}
}

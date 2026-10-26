using Godot;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Client.World;
static class Program {
 static int passed;static readonly List<string> failed=[];
 static void Check(bool b,string name){if(b){passed++;Console.WriteLine("PASS "+name);}else{failed.Add(name);Console.WriteLine("FAIL "+name);}}
 static void Reject(Action a,string name){try{a();Check(false,name);}catch(InvalidDataException){Check(true,name);}}
 static IEnumerable<Node> All(Node n){foreach(var c in n.GetChildren()){yield return c;foreach(var d in All(c))yield return d;}}
 static NewConfiguredEntityPresentation Entity(uint id,uint prototype=999,uint model=999,string resource="",bool verified=false,bool alive=true)=>new(id,25,prototype,model,"真实名称"+id,id==2?"Monster":"Npc",id,0,3,270,resource,verified,id==2,100+id,7,alive);
 static NewConfiguredPortalPresentation Portal(uint id,string name="原空模型传送点",bool available=true)=>new("NEW-source-portal:25:"+id,25,id,1091,name,0,0,0,0,available?8u:0,available,available?"":"target_map_unknown");
 public static int Main(string[] args){
  var root=new Node3D{Root=true};var map=new MapLoader();var camera=new Camera3D();var view=new NewConfiguredWorldPresentation();root.AddChild(map);root.AddChild(camera);root.AddChild(view);long epoch=1;
  var source=Entity(1);var monster=Entity(2,alive:false);var known=Entity(3,1438,4115,"npc_10069",true);
  var portal=Portal(115);var blocked=Portal(116,"缺失目标传送点",false) with { X=10 };
  var guide=portal with {Key="NEW-guide:25:8",SpawnId=0xE0000000u+25,PrototypeId=0,Name="四海传送使",X=3};var guide2=guide with {Key="NEW-guide:25:9",TargetClientMapId=9};
  void Mount(IEnumerable<NewConfiguredEntityPresentation>? e=null,IEnumerable<NewConfiguredPortalPresentation>? p=null)=>view.Mount(map,25,epoch,e??[source,monster,known],p??[portal,blocked,guide,guide2],own=>own==epoch);
  Mount();
  Check(view.Current&&view.Visible&&view.EntityCount==3,"actual-mount-publishes-entity-graph");
  Check(view.PortalCount==3&&view.PortalOptionCount==4,"guide-alternatives-one-carrier-many-options");
  var carriers=All(view).OfType<NewConfiguredPortalCarrier>().ToArray();
  var original=carriers.Single(c=>c.Name=="PortalNpc_115");
  Check(original.IsVisibleInTree()&&!All(original).OfType<ActorView>().Any(),"original-zero-model-carrier-visible-without-human");
  Check(All(original).OfType<MeshInstance3D>().Count()==3&&original.EffectClassification.StartsWith("NEW-")&&original.OriginalEffectStatus.StartsWith("unresolved"),"visible-new-pulse-not-original-fx-claim");
  Check(carriers.Single(c=>c.Name=="PortalNpc_116").IsVisibleInTree()&&view.CurrentPortal(blocked.Key)?.TravelAvailable==false,"missing-target-portal-visible-but-unavailable");
  var actors=All(view).OfType<ActorView>().ToArray();
  Check(actors.Length==4&&actors.Single(a=>a.EntityId==guide.SpawnId).Title=="四海传送使","one-new-guide-actor-identity");
  Check(actors.Single(a=>a.EntityId==1).ModelPath==NewConfiguredPresentationPolicy.WulaiModelPath&&actors.Single(a=>a.EntityId==3).ModelPath.EndsWith("npc_10069.gltf"),"unknown-fallback-known-resource-preserved");
  Check(view.CurrentEntity(2)==monster&&actors.Single(a=>a.EntityId==2).Dead,"dead-state-keeps-real-identity-and-death-pose");
  Check(actors.Single(a=>a.EntityId==1).Position==new Vector3(1,0,-3)&&actors.Single(a=>a.EntityId==1).Heading==270,"coordinates-flip-z-once-heading-preserved");
  Check(actors.All(a=>All(a).OfType<Label3D>().Any(l=>l.Text==a.Title&&l.Font is not null&&l.IsVisibleInTree())),"all-entity-and-guide-real-names-visible-with-source-font");
  Check(view.TryPickPortal(camera,camera.UnprojectPosition(original.GlobalPosition),out var key)&&key==portal.Key,"portal-ground-marker-click");
  Check(Enumerable.Range(0,20).All(_=>view.TryPickPortal(camera,camera.UnprojectPosition(original.GlobalPosition),out var repeated)&&repeated==portal.Key),"repeated-picks-preserve-carrier-identity");
  Check(!view.TryPickPortal(camera,new(float.NaN,100),out _)&&!view.TryPickPortal(camera,new(100,float.PositiveInfinity),out _),"nonfinite-pointer-rejected");
  camera.Invalid=true;Check(!view.TryPickPortal(camera,new(800,450),out _),"invalid-camera-rejected");camera.Invalid=false;
  Check(!view.TryPickPortal(new Camera3D(),new(800,450),out _),"detached-camera-rejected");
  original.Visible=false;Check(!view.TryPickPortal(camera,camera.UnprojectPosition(original.GlobalPosition),out _),"hidden-carrier-not-pickable");original.Visible=true;
  var label=All(original).OfType<Label3D>().Single();var labelPoint=camera.UnprojectPosition(label.GlobalPosition);
  Check(Math.Abs(labelPoint.Y-camera.UnprojectPosition(original.GlobalPosition).Y)>35,"regression-label-outside-old-ground-hitbox");
  Check(view.TryPickPortal(camera,labelPoint,out key)&&key==portal.Key,"portal-visible-label-click");
  label.Visible=false;Check(!view.TryPickPortal(camera,labelPoint,out _),"hidden-label-does-not-enlarge-target");label.Visible=true;
  var guideActor=actors.Single(a=>a.EntityId==guide.SpawnId);var guideLabel=All(guideActor).OfType<Label3D>().Single();
  Check(view.TryPickPortal(camera,camera.UnprojectPosition(guideLabel.GlobalPosition),out key)&&(key==guide.Key||key==guide2.Key),"guide-visible-name-click");
  ActorView.MeshHit=true;ActorView.MeshChecks=0;
  Check(view.TryPickPortal(camera,new Vector2(100,100),out key)&&(key==guide.Key||key==guide2.Key)&&ActorView.MeshChecks==1,"guide-body-source-mesh-click-once-per-carrier");
  ActorView.MeshChecks=0;guideActor.Visible=false;Check(!view.TryPickPortal(camera,new Vector2(100,100),out _)&&ActorView.MeshChecks==0,"hidden-guide-body-not-pickable");guideActor.Visible=true;
  ActorView.MeshChecks=0;guideActor.Dead=true;Check(!view.TryPickPortal(camera,new Vector2(100,100),out _)&&ActorView.MeshChecks==0,"dead-guide-body-not-pickable");guideActor.Dead=false;ActorView.MeshHit=false;
  Check(!view.TryPickPortal(camera,new(-1,100),out _),"offscreen-click-rejected");camera.Behind=true;Check(!view.TryPickPortal(camera,labelPoint,out _),"behind-camera-click-rejected");camera.Behind=false;
  epoch++;Check(!view.TryPickPortal(camera,labelPoint,out _)&&view.CurrentPortal(portal.Key) is null,"old-epoch-cannot-select");view._Process(.01);Check(!view.Visible&&view.GetChildren().Length==0&&view.EntityCount==0&&view.PortalCount==0,"epoch-retirement-clears-all-children-immediately");
  Mount();var retired=All(view).OfType<Node3D>().ToArray();view.Clear();Check(!view.Visible&&view.GetChildren().Length==0&&retired.All(n=>!n.IsInsideTree()),"clear-detaches-actor-and-fx-lifetimes");
  Mount([source with{Alive=true,Generation=8}],[]);Check(view.EntityCount==1&&!All(view).OfType<ActorView>().Single().Dead&&view.CurrentEntity(1)?.Generation==8,"new-generation-replaces-dead-state-no-ghosts");
  Reject(()=>Mount([source,source],[]),"duplicate-roster-rejected");Check(view.GetChildren().Length==0&&!view.Current,"invalid-roster-no-partial-visible-graph");
  ActorView.FailPaths.Add("res://assets/characters/npc_10069.gltf");Mount([known],[]);Check(view.FallbackCount==1&&All(view).OfType<ActorView>().Single().ModelPath==NewConfiguredPresentationPolicy.WulaiModelPath,"missing-known-model-retries-fallback-no-failed-candidate");ActorView.FailPaths.Clear();
  ActorView.FailPaths.Add(NewConfiguredPresentationPolicy.WulaiModelPath);Reject(()=>Mount([source],[]),"missing-fallback-reported-not-fake-human");Check(view.GetChildren().Length==0&&!view.Visible,"failed-fallback-no-partial-graph");ActorView.FailPaths.Clear();
  Reject(()=>Mount([], [portal,portal with {Key="other",X=1}]),"same-spawn-conflicting-position-rejected");Check(view.GetChildren().Length==0&&!view.Visible,"carrier-conflict-cleanup");
  var clearHarness=new MainClearHarness{Root=true};var oldWorld=clearHarness.Setup();clearHarness.RunClear();Check(!oldWorld.Visible&&oldWorld.GetParent() is null&&oldWorld.IsQueuedForDeletion(),"controller-clear-hides-and-detaches-world-before-deferred-free");
  Check(clearHarness.Reset,"controller-clear-resets-live-references");
  clearHarness.RunClear();Check(clearHarness.Reset&&clearHarness.GetChildren().Length==0,"controller-clear-repeated-is-idempotent");
  Mount([], [portal,portal with{Key="nearby",SpawnId=117,X=.2}]);Check(view.TryPickPortal(camera,camera.UnprojectPosition(new Vector3(.2f,0,0)),out key)&&key=="nearby","overlapping-ground-targets-pick-nearest-anchor");view.Clear();
  Check(!view.TryPickPortal(camera,new(800,450),out _)&&view.CurrentPortal(portal.Key)is null,"clear-invalidates-selection-immediately");
  var config=JsonSerializer.Deserialize<NewConfiguredPopulationConfiguration>(File.ReadAllBytes(args.Single()),new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
  int totalEntities=0,totalPortals=0,totalMaps=0,totalFallback=0;
  foreach(var group in config.Entities.GroupBy(e=>e.ClientMapId)){
   epoch++;var states=group.Select(e=>new NewConfiguredEntityState(e,1,true)).ToArray();
   var entityRows=InputProjection.Project(states).ToArray();
   var portalRows=states.Where(s=>s.Entity.IsPortal).Select(s=>{var e=s.Entity;return new NewConfiguredPortalPresentation("NEW-source-portal:"+e.ClientMapId+":"+e.SourceId,e.ClientMapId,e.SourceId,e.PrototypeId,e.Name,e.X,e.Y,e.Z,e.Heading,e.DestinationMapId??0,false,"pure-test-display-only");}).ToArray();
   view.Mount(map,group.Key,epoch,entityRows,portalRows,e=>e==epoch);
   if(view.EntityCount!=entityRows.Length||view.PortalCount!=portalRows.Length||entityRows.Any(e=>view.CurrentEntity(e.EntityId)!=e)||All(view).OfType<Label3D>().Any(l=>l.Font is null||!l.IsVisibleInTree()))throw new Exception("actual-config-projection-map:"+group.Key);
   totalEntities+=view.EntityCount;totalPortals+=view.PortalCount;totalFallback+=view.FallbackCount;totalMaps++;view.Clear();
  }
  Check(totalEntities+totalPortals==config.Entities.Length&&totalPortals==295,"all-configured-rows-instantiated-or-empty-portal-carried");
  Console.WriteLine($"ACTUAL_CONFIG_PROJECTION maps={totalMaps} entities={totalEntities} portals={totalPortals} fallback={totalFallback}");
  Console.WriteLine($"ACTUAL_SOURCE_GRAPH_CHECKS passed={passed} failed={failed.Count}");return failed.Count==0?0:1;
 }
}

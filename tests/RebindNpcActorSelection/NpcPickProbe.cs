using Godot;
using Jianxia2.Client.World;
using System.Reflection;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using Jianxia2.Client.Business;

internal static class NpcPickProbe
{
    static int checks;
    static void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
    static void Adapter(SubViewport viewport,Camera3D camera,SourceModelLoader loader)
    {
        using(var pdb=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Release/ActorViewThinBaseline.pdb"))))
        {
            var reader=pdb.GetMetadataReader();var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Where(d=>Path.GetFileName(reader.GetString(d.Name))=="NewRebindNpcActorSelection.cs").ToArray();
            Check(docs.Length==1&&SHA256.HashData(File.ReadAllBytes(reader.GetString(docs[0].Name))).SequenceEqual(reader.GetBlobBytes(docs[0].Hash)),"exact_adapter_pdb_source");
            Check(typeof(NewRebindNpcActorSelection).Assembly==typeof(ActorView).Assembly,"adapter_actual_local_type");
        }
        var rows=new[]{new object(),new object(),new object()};bool current=true;int calls=0;object? selected=null;
        var pending=new TaskCompletionSource<bool>();bool wait=false;
        var display=new NewRebindNpcActorSelection{ProcessMode=Node.ProcessModeEnum.Disabled};viewport.AddChild(display);
        var entries=new[]{
            new NewRebindNpcActorSelection.Entry(rows[0],9001,1067,4024,"first",new Vector3(0,0,0),0),
            new NewRebindNpcActorSelection.Entry(rows[1],9002,1068,4066,"second",new Vector3(0,0,3),0),
            new NewRebindNpcActorSelection.Entry(rows[2],9003,1069,4067,"third",new Vector3(4,0,0),90)};
        display.Mount(entries,r=>current&&rows.Any(x=>ReferenceEquals(x,r)),r=>{calls++;selected=r;return wait?pending.Task:Task.FromResult(true);},loader);
        var actors=display.GetChildren().OfType<ActorView>().ToArray();Check(actors.Length==3,"adapter_actual_three_models");
        for(int i=0;i<3;i++)Check(actors[i].SourceHeadingDegrees==entries[i].Heading&&actors[i].EntityId==entries[i].EntityId&&actors[i].GlobalPosition==new Vector3(entries[i].SourcePosition.X,entries[i].SourcePosition.Y,-entries[i].SourcePosition.Z),"adapter_source_pose_identity");
        var mesh=((Dictionary<ulong,MeshInstance3D>)typeof(ActorView).GetField("_sourceMeshes",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(actors[0])!).Values.First(m=>m.Skin!=null);
        Check(ActorView.TryCurrentSourceBounds(mesh,out var tr,out var box),"adapter_real_skin");
        Vector3 center=tr*box.GetCenter();camera.Position=center+new Vector3(0,0,10);camera.LookAt(center);var screen=camera.UnprojectPosition(center);
        var rayOrigin=camera.ProjectRayOrigin(screen);var rayDirection=camera.ProjectRayNormal(screen);
        Check(actors[0].TrySourceMeshHit(rayOrigin,rayDirection,100,out float near)&&actors[1].TrySourceMeshHit(rayOrigin,rayDirection,100,out float far)&&near<far,"two_real_hits_ordered");
        Check(display.TryPick(camera,screen,out var picked)&&ReferenceEquals(picked,rows[0]),"nearest_original_row");
        Check(!display.TryPick(camera,new Vector2(-1,-1),out _),"offviewport_reject");
        display.Hide();Check(!display.TryPick(camera,screen,out _),"display_hidden_reject");display.Show();
        current=false;Check(!display.TryPick(camera,screen,out _),"owner_expired_reject");current=true;
        actors[0].UpdateState(actors[0].GlobalPosition,false,true,true);actors[1].Hide();actors[2].Hide();Check(!display.TryPick(camera,screen,out _),"dead_actor_reject");actors[0].UpdateState(actors[0].GlobalPosition,false,false,true);
        camera.LookAt(camera.Position+Vector3.Back);Check(!display.TryPick(camera,screen,out _),"behind_camera_reject");camera.LookAt(center);
        Check(display.SelectAtAsync(camera,screen).GetAwaiter().GetResult()&&calls==1&&ReferenceEquals(selected,rows[0]),"select_returns_original_row");
        display._UnhandledInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=true,Position=screen});Check(calls==2&&display.Failure==null,"actual_unhandled_input_callback");
        display.ProcessMode=Node.ProcessModeEnum.Inherit;
        viewport.PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=true,Position=screen},true);
        Check(calls==3&&display.Failure==null,"viewport_pushinput_dispatch");
        wait=true;var task=display.SelectAtAsync(camera,screen);Check(!task.IsCompleted&&calls==4,"async_selection_pending");
        Check(!display.SelectAtAsync(camera,screen).GetAwaiter().GetResult()&&calls==4,"pending_duplicate_rejected");
        display.Retire();Check(!display.TryPick(camera,screen,out _),"retired_reject");pending.SetResult(true);
        display.Free();
    }
    internal static void Run(Node parent)
    {
        using var loader=new SourceModelLoader(4,16*1024*1024,"/workspace/scratch/82170c2f696a/npc-skill-slot-audit-publication-20261108/client/assets/characters");
        var viewport=new SubViewport{Size=new Vector2I(640,480),OwnWorld3D=true};parent.AddChild(viewport);
        var camera=new Camera3D{Current=true};viewport.AddChild(camera);
        foreach(var item in new[]{(4024u,"npc_10019"),(4066u,"npc_10036"),(4067u,"npc_10037")})
        {
            var actor=new ActorView{ProcessMode=Node.ProcessModeEnum.Disabled};viewport.AddChild(actor);
            string path="res://assets/characters/"+item.Item2+".gltf";
            actor.Initialize(item.Item1,item.Item2,path,Colors.White,true,loader);
            Check(actor.NativePresentation&&actor.ModelPath==path&&actor.SourceMeshCount>0,"actual_model");
            var anim=(AnimationPlayer)typeof(ActorView).GetField("_anim",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(actor)!;
            Check(anim!=null&&actor.IsAncestorOf(anim),"real_animation_player");
            var meshes=(Dictionary<ulong,MeshInstance3D>)typeof(ActorView).GetField("_sourceMeshes",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(actor)!;
            foreach(double phase in new[]{0.0,0.37})
            {
                anim!.Advance(phase);
                var mesh=meshes.Values.First(m=>m.Skin!=null);
                Check(ActorView.TryCurrentSourceBounds(mesh,out var transform,out var bounds),"actual_cpu_skin_bounds");
                Check(bounds.Size.LengthSquared()>0,"nonempty_skin_bounds");
                Vector3 center=transform*bounds.GetCenter();
                camera.Position=center+new Vector3(0,0,10);camera.LookAt(center);
                Vector2 screen=camera.UnprojectPosition(center);
                Check(new Rect2(Vector2.Zero,new Vector2(640,480)).HasPoint(screen),"projected_inside");
                var origin=camera.ProjectRayOrigin(screen);var direction=camera.ProjectRayNormal(screen);
                Check(actor.TrySourceMeshHit(origin,direction,100,out float distance)&&distance>=0&&distance<100,"camera_actual_skin_hit");
                Check(!actor.TrySourceMeshHit(origin,-direction,100,out _),"reverse_ray_miss");
                actor.Visible=false;Check(!actor.TrySourceMeshHit(origin,direction,100,out _),"hidden_actor_miss");actor.Visible=true;
                Check(!actor.TrySourceMeshHit(origin,direction,0,out _),"zero_maximum_miss");
                GD.Print($"NPC model={item.Item1}/{item.Item2} phase={phase} distance={distance} bounds={bounds}");
            }
            actor.Free();
        }
        Adapter(viewport,camera,loader);
        viewport.Free();
        GD.Print($"PASS actual NPC Actor camera CPU-skinned picking checks={checks}; independent models, NOT candidate owner/root/TLS/pixel acceptance");
    }
}

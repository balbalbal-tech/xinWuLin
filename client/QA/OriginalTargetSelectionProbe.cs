using Godot;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;
// Real Actor/Adventure selection display with explicitly synthetic snapshots.
// Optional pixel mode is a separate required branch, never inferred from nodes.
public partial class OriginalTargetSelectionProbe:Node3D
{
    private readonly List<string> _checks=[];
    private readonly List<object> _observations=[];
    private readonly List<object> _images=[];
    private AdventureView? _view;
    private string _output="";private bool _outputOwned,_pixels;
    private async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
    private async Task Wait(double seconds){ulong until=Time.GetTicksMsec()+(ulong)(seconds*1000);while(Time.GetTicksMsec()<until)await Frame();}
    private void Check(bool value,string label){if(!value)throw new InvalidDataException(label);_checks.Add(label);GD.Print("PASS ORIGINAL_SELECTION "+label);}
    private CombatTestState Initial()
    {
        var monsters=Enumerable.Range(1,40).Select(i=>
        {
            long id=105000+i; if(!CombatTestDeployment.TryBinding(CombatTestDeployment.HumanoidField,id,out var template,out var source,out var model))throw new InvalidDataException("field_source_binding");
            return new CombatTestMonsterSnapshot{EntityId=id,Generation=1,Revision=1,TemplateKey=template,SourceKey=source,Name=template,
                ModelResource=model,Level=9,Hp=144,MaxHp=144,Position=new(40+(i%8)*1.6f,0,48+(i/8)*1.6f)};
        }).ToArray();
        return new(){CharacterId=1,Generation=1,ActorRevision=1,PlayerRevision=1,Revision=1,Enabled=true,Map=105,Hp=3000,MaxHp=3000,
            Mana=70,MaxMana=70,Stamina=100,MaxStamina=100,EquippedWeaponType=2,LearnedSkillCount=1,
            SkillCatalogSha256=new string('a',64),LearnedSkillsSha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("78:1"))).ToLowerInvariant(),
            Combat=new(){DeploymentId=CombatTestDeployment.HumanoidField,Epoch=new string('b',32),RulesSha256=new string('c',64),SourceCatalogSha256=new string('d',64),
                GsMap=105,ClientMap=10008,ServerTimeMs=1000,Monsters=monsters}};
    }
    private static int VertexCount(Mesh mesh){using var arrays=mesh.SurfaceGetArrays(0);return arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array().Length;}
    private static Vector2 ProjectedExtent(MeshInstance3D mesh,Camera3D camera)
    {
        using var arrays=mesh.Mesh!.SurfaceGetArrays(0);
        var points=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array()
            .Select(vertex=>camera.UnprojectPosition(mesh.GlobalTransform*vertex)).ToArray();
        return new(points.Max(p=>p.X)-points.Min(p=>p.X),points.Max(p=>p.Y)-points.Min(p=>p.Y));
    }
    private static Action Exit(OriginalTargetSelection marker)=>(Action)(typeof(OriginalTargetSelection).GetField("_exit",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(marker)??throw new InvalidDataException("owner_exit_delegate_missing"));
    private static CombatTestState Life(CombatTestState state,long id,bool alive,bool nextGeneration=false)=>state with{
        Revision=state.Revision+1,Combat=state.Combat! with{Monsters=state.Combat.Monsters.Select(m=>m.EntityId==id?m with{
            Revision=m.Revision+1,Generation=m.Generation+(nextGeneration?1:0),Hp=alive?m.MaxHp:0,Lifecycle=alive?"alive":"dead"}:m).ToArray()}};
    public override async void _Ready()
    {
        bool passed=false;string? error=null;CombatTestRuntimeProducer.Evidence? producer=null;
        try
        {
            _output=OS.GetEnvironment("JIANXIA_SELECTION_OUTPUT");_pixels=OS.GetEnvironment("JIANXIA_SELECTION_PIXELS")=="1";
            if(string.IsNullOrWhiteSpace(_output)||Directory.Exists(_output)||File.Exists(_output))throw new InvalidDataException("fresh_output_required");
            Directory.CreateDirectory(_output);_outputOwned=true;producer=CombatTestRuntimeProducer.Capture(GetType().Assembly);AddChild(new SourceRenderOrder());
            var profile=AdventureMapProfiles.Find(105,10008)??throw new InvalidDataException("map_profile");
            var movement=new AdventureMovementState{CharacterId=1,CharacterGeneration=1,Session="selection-native-session",Saved=true,GsMap=105,ClientMap=10008,
                PolicyId=profile.Policy,PolicyVersion=profile.Version,NavigationSha256=profile.NavigationHash,Position=new(40,0,50),Destination=new(40,0,50)};
            var view=_view=new AdventureView();AddChild(view);view.QaBeginCombatVisual(movement,1,"selection-native-map");
            var state=Initial();bool Apply(CombatTestState value)=>view.ApplyCombatTest(value,movement,1,"selection-native-map",view.LoadEpoch);
            Check(Apply(state)&&view.CombatTestActorsReady,"actual_forty_actor_publication");
            Check(view.SelectedCombatTestTarget is null&&view.QaOriginalTargetSelection is null,"no_selection_no_effect_allocation");
            var camera=GetViewport().GetCamera3D()??throw new InvalidDataException("camera_missing");
            var first=view.QaSelectionReference(105004)??throw new InvalidDataException("target_missing");var firstActor=view.QaVisualTarget(105004);
            Check(view.QaSelectionReferenceApply(first),"select_original_humanoid");
            var marker=view.QaOriginalTargetSelection??throw new InvalidDataException("marker_not_created");ulong markerId=marker.GetInstanceId();
            await Wait(.15);
            Check(marker.Current?.EntityId==105004&&marker.TargetInstanceId==firstActor.GetInstanceId()&&marker.MeshCount==2&&marker.VisibleMeshCount==2,"original_two_layers_visible_after_emission");
            Check(marker.GlobalTransform.IsEqualApprox(firstActor.GlobalTransform),"original_controller_root_attachment_without_added_rotation");
            var geometry=marker.GetChildren().OfType<MeshInstance3D>().ToArray();
            Check(geometry.Length==2&&VertexCount(geometry[0].Mesh!)==72&&
                VertexCount(geometry[1].Mesh!)==4,"original_mesh_and_local_billboard_distinct");
            var footprint=ProjectedExtent(geometry[0],camera);
            var halo=ProjectedExtent(geometry[1],camera);
            Check(footprint.X>0&&Math.Abs(footprint.Y/footprint.X-.5667804f)<.002f&&
                halo.X>0&&Math.Abs(halo.Y/halo.X-.5f)<.002f,"authored_oblique_mesh_and_halo_project_without_camera_facing_rotation");
            _observations.Add(new{kind="current_camera_projected_geometry_not_pixel_acceptance",
                meshHeightWidth=footprint.Y/footprint.X,haloHeightWidth=halo.Y/halo.X});
            Check(OriginalTargetSelection.ShaderCode.Contains("depth_draw_never")&&!OriginalTargetSelection.ShaderCode.Contains("depth_test_disabled")&&
                OriginalTargetSelection.ShaderCode.Contains("blend_mix")&&OriginalTargetSelection.ShaderCode.Contains("cull_disabled"),"source_alpha_depth_test_material_configuration");
            float size0=geometry[0].Scale.X;await Wait(.35);float size1=geometry[0].Scale.X;
            Check(Math.Abs(size0-size1)>.0001f&&marker.Age>.45,"original_weighted_size_curve_advances_naturally");
            var pulsed=ProjectedExtent(geometry[0],camera);
            Check(Math.Abs(pulsed.Y/pulsed.X-footprint.Y/footprint.X)<.002f,"source_pulse_preserves_oblique_projection");
            double switchAge=marker.Age;var oldExit=Exit(marker);var second=view.QaSelectionReference(105006)!;
            Check(view.QaSelectionReferenceApply(second),"switch_target_selection");await Wait(.15);
            Check(marker.GetInstanceId()==markerId&&marker.Current?.EntityId==105006&&marker.MeshCount==2&&marker.Age>=switchAge,"switch_reuses_one_effect_two_meshes");
            oldExit();Check(marker.Current?.EntityId==105006&&marker.VisibleMeshCount==2,"old_target_exit_callback_cannot_clear_new_owner");
            double age=marker.Age;Check(Apply(state)&&marker.Age==age,"identical_saved_poll_does_not_restart_pulse");
            state=Life(state,105006,false);Check(Apply(state),"death_snapshot_applied");
            Check(view.SelectedCombatTestTarget is null&&marker.Current is null&&marker.VisibleMeshCount==0,"death_clears_original_marker_immediately");
            Check(!view.QaSelectionReferenceApply(second)&&marker.Current is null,"dead_or_stale_target_cannot_reselect");
            var dead=view.QaVisualTarget(105006);ulong deadId=dead.GetInstanceId();state=Life(state,105006,true,true);Check(Apply(state),"respawn_generation_snapshot_applied");
            Check(view.QaVisualTarget(105006).GetInstanceId()!=deadId&&view.SelectedCombatTestTarget is null&&marker.Current is null,"new_generation_is_not_implicitly_selected");
            Check(!view.QaSelectionReferenceApply(second),"old_generation_reference_rejected");
            Check(view.QaSelectionReferenceApply(view.QaSelectionReference(105006)),"new_generation_explicit_selection");await Wait(.15);
            Check(marker.Current?.Generation==2&&marker.TargetInstanceId==view.QaVisualTarget(105006).GetInstanceId(),"new_generation_marker_binds_new_actor");
            Check(view.QaSelectionReferenceApply(null)&&marker.Current is null&&marker.VisibleMeshCount==0,"explicit_cancel_clears_marker_and_projection");
            for(int i=1;i<=40;i++)
            {
                Check(view.QaSelectionReferenceApply(view.QaSelectionReference(105000+i))&&marker.GetInstanceId()==markerId&&marker.MeshCount==2&&
                    marker.Current?.EntityId==105000+i,"forty_selection_switch_"+i);
            }
            view.QaSelectionReferenceApply(view.QaSelectionReference(105004));await Wait(.15);
            firstActor.Visible=false;await Frame();await Frame();Check(marker.VisibleMeshCount==0,"hidden_target_hides_marker");
            firstActor.Visible=true;await Frame();await Frame();Check(marker.VisibleMeshCount==2,"visible_target_restores_current_marker");
            if(_pixels)await CheckPixels(view,marker,camera,firstActor);
            var exitedCallback=Exit(marker);view.ClearCombatTestActors();
            Check(marker.Current is null&&marker.VisibleMeshCount==0,"scene_clear_hides_marker_before_actor_free");
            exitedCallback();Check(marker.Current is null,"retired_scene_callback_does_not_reactivate");
            _observations.Add(new{kind="bounded_selection",actors=40,meshes=marker.MeshCount,markerInstance=markerId,sourceEffect="sfx_ty1003",pixelChecksExecuted=_pixels});
            passed=true;
        }
        catch(Exception e){error=e.ToString();}
        finally
        {
            try{if(_view is not null&&GodotObject.IsInstanceValid(_view)){_view.QaClearCombatVisual();_view.QueueFree();}await Frame();await Frame();Check(_view is null||!GodotObject.IsInstanceValid(_view),"whole_view_and_selection_released");}
            catch(Exception e){passed=false;error??=e.ToString();}
            var result=new{schema="original-target-selection-native-v1",passed,error,checks=_checks.Count,assertions=_checks,observations=_observations,images=_images,producer,
                syntheticSnapshots=true,network=false,renderedPixelsCaptured=_pixels&&_images.Count==4,occlusionPixelsVerified=_pixels&&_checks.Contains("opaque_occlusion_blocks_selection_pixels")};
            var raw=JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true});if(_outputOwned)File.WriteAllText(Path.Combine(_output,"result.json"),raw);GD.Print(raw);GetTree().Quit(passed?0:1);
        }
    }
    private async Task CheckPixels(AdventureView view,OriginalTargetSelection marker,Camera3D camera,ActorView target)
    {
        view.QaSelectionHideMeshesForPixels();camera.GlobalPosition=target.GlobalPosition+new Vector3(0,14,0);camera.Size=2;
        marker.SetProcess(false);var visibleNodes=marker.GetChildren().OfType<MeshInstance3D>().ToArray();
        async Task<byte[]> Capture(string name)
        {
            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            using var image=GetViewport().GetTexture().GetImage();if(image.IsEmpty()||image.GetWidth()!=1280||image.GetHeight()!=800)throw new InvalidDataException("real_1280x800_pixels_required");
            image.Convert(Image.Format.Rgba8);byte[] pixels=image.GetData();var png=image.SavePngToBuffer();string path=Path.Combine(_output,name+".png");File.WriteAllBytes(path,png);
            _images.Add(new{name,path=Path.GetFileName(path),bytes=png.Length,sha256=Convert.ToHexString(SHA256.HashData(png)).ToLowerInvariant()});return pixels;
        }
        int Difference(byte[] a,byte[] b){if(a.Length!=b.Length)throw new InvalidDataException("pixel_shape_mismatch");int n=0;for(int i=0;i<a.Length;i+=4)if(Math.Abs(a[i]-b[i])+Math.Abs(a[i+1]-b[i+1])+Math.Abs(a[i+2]-b[i+2])>12)n++;return n;}
        marker.Visible=false;var plain=await Capture("unselected");marker.Visible=true;foreach(var n in visibleNodes)n.Visible=true;var selected=await Capture("selected");
        int selectedPixels=Difference(plain,selected);Check(selectedPixels>=80,"original_selection_changes_actual_pixels");
        var wall=new MeshInstance3D{Mesh=new BoxMesh{Size=new(2,.2f,2)},Position=target.GlobalPosition+Vector3.Up,
            MaterialOverride=new StandardMaterial3D{AlbedoColor=new(.2f,.3f,.4f),ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded}};AddChild(wall);
        marker.Visible=false;var wallPlain=await Capture("occluder_without_selection");marker.Visible=true;var wallSelected=await Capture("occluder_with_selection");
        int occludedPixels=Difference(wallPlain,wallSelected);Check(occludedPixels==0,"opaque_occlusion_blocks_selection_pixels");
        _observations.Add(new{kind="real_pixel_difference",selectedPixels,occludedPixels});wall.QueueFree();marker.SetProcess(true);
    }
}

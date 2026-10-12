using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using System.Text.Json;
namespace Jianxia2.Client.QA;

// Diagnostic only. Exercises unchanged published ActorView; exit 0 means captured, not geometrically correct.
public partial class EquipmentDeformationProbe : Node
{
    private readonly List<object> _samples=new();
    private static IEnumerable<Node> Nodes(Node node)
    {yield return node;foreach(Node child in node.GetChildren())foreach(var descendant in Nodes(child))yield return descendant;}
    private static float[] V(Vector3 v)=>new[]{v.X,v.Y,v.Z};
    private static float[][] T(Transform3D t)=>new[]{V(t.Basis.X),V(t.Basis.Y),V(t.Basis.Z),V(t.Origin)};
    private async Task Frames(int count){for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private static object Bounds(Vector3[] vertices,Transform3D world)
    {
        if(vertices.Length==0)return new{count=0};
        var min=world*vertices[0];var max=min;var sum=Vector3.Zero;
        foreach(var vertex in vertices){var p=world*vertex;min=min.Min(p);max=max.Max(p);sum+=p;}
        return new{count=vertices.Length,min=V(min),max=V(max),centroid=V(sum/vertices.Length)};
    }
    private object CaptureMesh(MeshInstance3D mesh)
    {
        var skeleton=mesh.GetNodeOrNull<Skeleton3D>(mesh.Skeleton);
        var skin=mesh.Skin;var surfaces=new List<object>();var binds=new List<object>();
        if(skeleton is not null && skin is not null)
            for(int i=0;i<skin.GetBindCount();i++)
            {
                string name=skin.GetBindName(i);int bone=name.Length>0?skeleton.FindBone(name):skin.GetBindBone(i);
                binds.Add(new{index=i,name,bone,pose=T(skin.GetBindPose(i)),globalRest=bone>=0?T(skeleton.GetBoneGlobalRest(bone)):null,globalPose=bone>=0?T(skeleton.GetBoneGlobalPose(bone)):null});
            }
        ArrayMesh? baked=null;string bakeStatus="unskinned";
        var reference=mesh.GetSkinReference();
        if(reference is not null && RenderingServer.SkeletonGetBoneCount(reference.GetSkeleton())>0)
        {baked=mesh.BakeMeshFromCurrentSkeletonPose();bakeStatus=baked is null?"engine_returned_null":"engine_registered_palette";}
        else if(skin is not null)bakeStatus="renderer_has_no_palette";
        if(mesh.Mesh is { } geometry)
            for(int s=0;s<geometry.GetSurfaceCount();s++)
            {
                var arrays=geometry.SurfaceGetArrays(s);var vertices=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                var cpu=(Vector3[])vertices.Clone();
                if(skin is not null && skeleton is not null)
                {
                    var indices=arrays[(int)Mesh.ArrayType.Bones].AsInt32Array();var weights=arrays[(int)Mesh.ArrayType.Weights].AsFloat32Array();
                    int stride=vertices.Length==0?0:indices.Length/vertices.Length;
                    for(int v=0;v<vertices.Length;v++)for(int k=0;k<stride;k++)
                    {
                        int index=v*stride+k;float weight=weights[index];if(weight<=0)continue;
                        int bind=indices[index];string name=skin.GetBindName(bind);int bone=name.Length>0?skeleton.FindBone(name):skin.GetBindBone(bind);
                        if(bone<0)throw new InvalidDataException("Unresolved weighted bind");
                        var palette=skeleton.GetBoneGlobalPose(bone)*skin.GetBindPose(bind);
                        cpu[v]+=(palette*vertices[v]-vertices[v])*weight;
                    }
                }
                Vector3[]? actual=baked is not null && s<baked.GetSurfaceCount()?baked.SurfaceGetArrays(s)[(int)Mesh.ArrayType.Vertex].AsVector3Array():null;
                float? error=actual is not null && actual.Length==cpu.Length?actual.Select((p,i)=>p.DistanceTo(cpu[i])).DefaultIfEmpty().Max():null;
                surfaces.Add(new{surface=s,rawBounds=Bounds(vertices,mesh.GlobalTransform),cpuMeshSpaceBounds=Bounds(cpu,mesh.GlobalTransform),cpuSkeletonSpaceBounds=skeleton is null?null:Bounds(cpu,skeleton.GlobalTransform),engineBakeBounds=actual is null?null:Bounds(actual,mesh.GlobalTransform),cpuBakeMaxError=error,vertices=cpu.Select(V).ToArray(),bakedVertices=actual?.Select(V).ToArray()});
            }
        baked?.Dispose();
        return new{path=mesh.GetPath().ToString(),visible=mesh.Visible,local=T(mesh.Transform),global=T(mesh.GlobalTransform),skeletonPath=mesh.Skeleton.ToString(),skeletonGlobal=skeleton is null?null:T(skeleton.GlobalTransform),bakeStatus,binds,surfaces};
    }
    private void Capture(ActorView actor,string phase,int frame)
    {
        var nodes=Nodes(actor).ToArray();var skeleton=nodes.OfType<Skeleton3D>().Single();var animation=nodes.OfType<AnimationPlayer>().Single();
        int hand=skeleton.FindBone("Bip001 R Hand");
        var sockets=nodes.OfType<Node3D>().Where(n=>n.Name.ToString().Contains("youshou",StringComparison.Ordinal)).Select(n=>new{path=n.GetPath().ToString(),type=n.GetClass().ToString(),local=T(n.Transform),global=T(n.GlobalTransform)}).ToArray();
        var tracks=new List<object>();var clip=animation.GetAnimation(animation.CurrentAnimation);
        if(clip is not null)for(int i=0;i<clip.GetTrackCount();i++){string path=clip.TrackGetPath(i);if(path.Contains("youshou",StringComparison.Ordinal)||path.Contains("R Hand",StringComparison.Ordinal))tracks.Add(new{index=i,path,type=clip.TrackGetType(i).ToString()});}
        _samples.Add(new{phase,frame,animation=animation.CurrentAnimation.ToString(),time=animation.CurrentAnimationPosition,actor=T(actor.GlobalTransform),handWorld=hand<0?null:T(skeleton.GlobalTransform*skeleton.GetBoneGlobalPose(hand)),sockets,tracks,meshes=nodes.OfType<MeshInstance3D>().Select(CaptureMesh).ToArray()});
        GD.Print($"DEFORMATION_CAPTURE {phase} {frame} {animation.CurrentAnimation} {animation.CurrentAnimationPosition}");
    }
    public override async void _Ready()
    {
        int exit=1;
        try
        {
            string output=System.Environment.GetEnvironmentVariable("JIANXIA_DEFORMATION_OUTPUT")??throw new InvalidOperationException("Missing fresh output path");
            if(System.IO.File.Exists(output))throw new InvalidOperationException("Refuse overwrite");
            var actor=new ActorView();AddChild(actor);actor.Initialize(1,"",TrainingAssets.Model,Colors.White,true);actor.ConfigureSnapshotMotion(4);actor.UpdateState(Vector3.Zero,false,false,true);
            await Frames(3);Capture(actor,"base_idle",3);
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.OriginalSword);
            await Frames(3);Capture(actor,"sword_idle",3);
            actor.SetCombatTestClothingAppearance(CombatTestClothingAppearance.BlueWhale);
            foreach(int frames in new[]{1,5,20}){await Frames(frames);Capture(actor,"sword_blue_idle",frames);}
            actor.UpdateState(new Vector3(30,0,0),true,false);
            foreach(int frames in new[]{1,5,20}){await Frames(frames);Capture(actor,"sword_blue_run",frames);}
            actor.SetCombatTestClothingAppearance(null);await Frames(3);Capture(actor,"sword_base_run",3);
            System.IO.File.WriteAllText(output,JsonSerializer.Serialize(new{schema="equipment-deformation-observations-v1",scope="actual imported ActorView matrices and engine palette bake where supported; CPU fallback is not pixels",samples=_samples}));
            actor.QueueFree();await Frames(2);SourceModelLoader.Clear();GD.Print("DEFORMATION_CAPTURE_COMPLETE samples="+_samples.Count);exit=0;
        }
        catch(Exception exception){GD.PushError("DEFORMATION_CAPTURE_FAILED "+exception);}
        finally{GetTree().Quit(exit);}
    }
}

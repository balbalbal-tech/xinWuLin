using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.QA;
public partial class SourceRenderWorldIsolation : Node
{
    public override async void _Ready()
    {
        int checks=0;
        void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);checks++;GD.Print("RENDER_WORLD_ISOLATION_CHECK "+name);}
        try
        {
            var worldSorter=new SourceRenderOrder();AddChild(worldSorter);worldSorter.SetProcess(false);
            var worldMesh=new MeshInstance3D{Mesh=new BoxMesh()};AddChild(worldMesh);
            var preview=new SubViewport{OwnWorld3D=true};AddChild(preview);
            var previewSorter=new SourceRenderOrder();preview.AddChild(previewSorter);previewSorter.SetProcess(false);
            var previewMesh=new MeshInstance3D{Mesh=new BoxMesh()};preview.AddChild(previewMesh);
            var previewSecond=new MeshInstance3D{Mesh=new BoxMesh()};preview.AddChild(previewSecond);
            Check(worldMesh.GetWorld3D()!=previewMesh.GetWorld3D(),"effective_worlds_distinct");
            SourceRenderOrder.Track(worldMesh,0,0,3000,0);SourceRenderOrder.Track(previewMesh,0,0,3000,100);SourceRenderOrder.Track(previewSecond,0,1,3000,100);
            worldMesh.SortingOffset=-1;previewMesh.SortingOffset=-2;previewSecond.SortingOffset=-3;
            worldSorter._Process(0);Check(worldMesh.SortingOffset==0,"world_ranks_own_mesh");Check(previewMesh.SortingOffset==-2&&previewSecond.SortingOffset==-3,"world_sorter_never_writes_preview_meshes");
            previewSorter._Process(0);Check(worldMesh.SortingOffset==0,"preview_sorter_preserves_world_offset");Check(previewMesh.SortingOffset==0&&previewSecond.SortingOffset==2048,"preview_sorter_ranks_own_meshes");
            SourceRenderOrder.Track(previewMesh,0,-20,3000,900);previewSorter._Process(0);worldSorter._Process(0);Check(worldMesh.SortingOffset==0,"preview_reorder_does_not_shift_world_rank");
            SourceRenderOrder.Forget(previewMesh);SourceRenderOrder.Forget(previewSecond);preview.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);worldSorter._Process(0);Check(worldMesh.SortingOffset==0,"preview_cleanup_preserves_world_rank");
            SourceRenderOrder.Forget(worldMesh);worldMesh.QueueFree();worldSorter.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            var entries=(System.Collections.IDictionary)typeof(SourceRenderOrder).GetField("Entries",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic)!.GetValue(null)!;Check(entries.Count==0,"no_retained_registry_entries");
            GD.Print("RENDER_WORLD_ISOLATION_PASS checks="+checks);GetTree().Quit();
        }
        catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
    }
}

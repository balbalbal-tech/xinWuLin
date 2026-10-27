using Godot;
namespace Jianxia2.Client.World;

/// <summary>Unity's discrete renderer keys, separate from actual mesh geometry.
/// Actors use their feet/root Z for every mesh, including equipment and mounts.</summary>
public partial class SourceRenderOrder : Node
{
    private sealed record Entry(MeshInstance3D Mesh,int Layer,int Order,int Queue,float WorldZ,Node3D? Feet,bool BoundsCenter,long Stable);
    private static readonly Dictionary<ulong,Entry> Entries=new();
    private static long _serial;
    private readonly List<(Entry Item,int Order,float Z)> _sorted=new();
    private readonly List<(Entry Item,int Order,float Z)> _scan=new(),_observed=new();
    private bool _hasSnapshot;
    private ulong _snapshotWorld;
    public static int DynamicOrder(float worldZ)=>-(int)(worldZ*10f);
    public static void Track(MeshInstance3D mesh,int layer,int order,int queue,float worldZ,Node3D? feet=null,bool boundsCenter=false)
    {
        mesh.SortingUseAabbCenter=false;
        Entries[mesh.GetInstanceId()]=new(mesh,layer,order,queue,worldZ,feet,boundsCenter,++_serial);
    }
    public static void Forget(MeshInstance3D mesh)=>Entries.Remove(mesh.GetInstanceId());
    public override void _Ready()=>ProcessPriority=100; // after interpolated actor roots
    private static float Z(Entry e)
    {
        if(e.Feet is { } root&&GodotObject.IsInstanceValid(root))return -root.GlobalPosition.Z;
        if(e.BoundsCenter&&e.Mesh.Mesh is { } mesh){var bounds=mesh.GetAabb();return -(e.Mesh.GlobalTransform*(bounds.Position+bounds.Size*.5f)).Z;}
        return e.WorldZ;
    }
    public override void _Process(double delta)
    {
        _scan.Clear();
        // A preview owns a separate rendering world. Its sorter must not rank
        // or rewrite the live map's meshes (or vice versa).
        var renderingWorld = GetViewport().FindWorld3D();
        foreach(var pair in Entries.ToArray())
        {
            var mesh=pair.Value.Mesh;
            if(!GodotObject.IsInstanceValid(mesh)||!mesh.IsInsideTree()){Entries.Remove(pair.Key);continue;}
            if(mesh.GetWorld3D()!=renderingWorld)continue;
            // Authored order is a primary key. Feet only select the source-axis distance.
            var item=pair.Value;float z=Z(item);_scan.Add((item,item.Order,z));
        }
        ulong worldId=renderingWorld.GetInstanceId();
        bool changed=!_hasSnapshot||_snapshotWorld!=worldId||_scan.Count!=_observed.Count;
        if(!changed)for(int i=0;i<_scan.Count;i++)
        {
            var a=_scan[i];var b=_observed[i];
            // Entry identity includes immutable layer/order/queue/stable/owner metadata.
            if(!ReferenceEquals(a.Item,b.Item)||a.Order!=b.Order||!a.Z.Equals(b.Z)){changed=true;break;}
        }
        if(changed)
        {
            _observed.Clear();_observed.AddRange(_scan);
            _snapshotWorld=worldId;_hasSnapshot=true;
            _sorted.Clear();_sorted.AddRange(_scan);
            _sorted.Sort((a,b)=>
        {
            int c=a.Item.Layer.CompareTo(b.Item.Layer);if(c!=0)return c;
            c=a.Order.CompareTo(b.Order);if(c!=0)return c;
            c=a.Item.Queue.CompareTo(b.Item.Queue);if(c!=0)return c;
            c=b.Z.CompareTo(a.Z);if(c!=0)return c;
            return a.Item.Stable.CompareTo(b.Item.Stable);
        });
        }
        // Godot SortingOffset changes transparent sorting only, not position,
        // collision, culling bounds, camera framing or vertex height. A spacing
        // larger than these maps' full world extent dominates their actual depth.
        // Unlike Material.RenderPriority, this has no 256-value priority ceiling.
        for(int i=0;i<_sorted.Count;i++)
        {
            var mesh=_sorted[i].Item.Mesh;float desired=i*2048f;
            // Native state is authoritative: repair outside writes even on a cache hit.
            if(mesh.SortingOffset!=desired){mesh.SortingOffset=desired;}
        }
    }
}
